using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ChatSoftware.Server.Data;
using ChatSoftware.Server.Models;
using ChatSoftware.Shared.Protocol;

namespace ChatSoftware.Server.Services;

public class OnlineUserInfo
{
    public OnlineUserInfo(int userId, string account, string nickName, string remoteEndPoint)
    {
        UserId = userId;
        Account = account;
        NickName = nickName;
        RemoteEndPoint = remoteEndPoint;
    }

    public int UserId { get; set; }
    public string Account { get; set; }
    public string NickName { get; set; }
    public string RemoteEndPoint { get; set; }
}

public class ChatServer
{
    private readonly ConcurrentDictionary<int, ClientSession> _onlineUsers = new ConcurrentDictionary<int, ClientSession>();
    private readonly SemaphoreSlim _dbGate = new SemaphoreSlim(1, 1);
    private readonly string _dataDirectory;
    private DbContextOptions<ChatDbContext> _dbOptions = null!;
    private string _databasePath = string.Empty;
    private TcpListener? _listener;

    public event Action<IReadOnlyList<OnlineUserInfo>>? OnlineUsersChanged;
    public event Action<string>? LogWritten;

    public ChatServer(string databasePath)
    {
        _dataDirectory = Path.GetDirectoryName(databasePath) ?? ".";
        ConfigureLocalDb(databasePath);
    }

    public string DatabaseDescription => $"SQL Server LocalDB: {_databasePath}";

    public async Task RunAsync(IPAddress address, int port, CancellationToken cancellationToken)
    {
        await ResetOnlineStatusAsync(cancellationToken);

        _listener = new TcpListener(address, port);
        _listener.Start();
        WriteLog($"ChatSoftware server started at {address}:{port}");

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                TcpClient client = await _listener.AcceptTcpClientAsync(cancellationToken);
                _ = Task.Run(() => HandleClientAsync(client, cancellationToken), cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (SocketException) when (cancellationToken.IsCancellationRequested)
        {
        }
        finally
        {
            _listener.Stop();
            await NotifyOnlineUsersChangedAsync(CancellationToken.None);
            WriteLog("ChatSoftware server stopped.");
        }
    }

    public void Stop()
    {
        _listener?.Stop();
    }

    private async Task ResetOnlineStatusAsync(CancellationToken cancellationToken)
    {
        await ExecuteDbAsync(async db =>
        {
            await db.Users.ExecuteUpdateAsync(setters => setters.SetProperty(x => x.IsOnline, false), cancellationToken);
            return true;
        }, cancellationToken);
        WriteLog($"Database connected: {DatabaseDescription}");
    }

    private void ConfigureLocalDb(string databasePath)
    {
        Directory.CreateDirectory(_dataDirectory);
        const string databaseName = "ChatSoftwareServer";
        string connectionString =
            $"Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog={databaseName};AttachDbFilename={databasePath};Integrated Security=True;Connect Timeout=30";
        _dbOptions = new DbContextOptionsBuilder<ChatDbContext>()
            .UseSqlServer(connectionString)
            .Options;
        _databasePath = databasePath;
    }

    private async Task HandleClientAsync(TcpClient tcpClient, CancellationToken cancellationToken)
    {
        var session = new ClientSession(tcpClient);
        WriteLog($"Client connected: {tcpClient.Client.RemoteEndPoint}");

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                ChatPacket? packet = await session.ReceiveAsync(cancellationToken);
                if (packet is null)
                {
                    break;
                }

                try
                {
                    object response = await DispatchAsync(session, packet, cancellationToken);
                    await session.SendOkAsync(response, cancellationToken);

                    if (packet.Type == ChatPacketTypes.Login && session.UserId.HasValue)
                    {
                        await PushOfflineMessagesAsync(session.UserId.Value, cancellationToken);
                        await BroadcastSnapshotChangedAsync(cancellationToken);
                        await NotifyOnlineUsersChangedAsync(cancellationToken);
                    }
                }
                catch (Exception ex)
                {
                    await session.SendErrorAsync(ex.Message, cancellationToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            WriteLog($"Client loop error: {ex.Message}");
        }
        finally
        {
            await DisconnectAsync(session, cancellationToken);
        }
    }

    private async Task<object> DispatchAsync(ClientSession session, ChatPacket packet, CancellationToken cancellationToken)
    {
        switch (packet.Type)
        {
            case ChatPacketTypes.Register:
                return await HandleRegisterAsync(
                    ReadPayload<RegisterRequest>(packet),
                    cancellationToken);

            case ChatPacketTypes.Login:
                return await HandleLoginAsync(
                    session,
                    ReadPayload<LoginRequest>(packet),
                    cancellationToken);

            case ChatPacketTypes.Refresh:
                return await HandleRefreshAsync(
                    session,
                    cancellationToken);

            case ChatPacketTypes.AddFriend:
                return await HandleAddFriendAsync(
                    session,
                    ReadPayload<AddFriendRequest>(packet),
                    cancellationToken);

            case ChatPacketTypes.HandleFriendRequest:
                return await HandleFriendRequestAsync(
                    session,
                    ReadPayload<FriendRequestActionRequest>(packet),
                    cancellationToken);

            case ChatPacketTypes.CreateGroup:
                return await HandleCreateGroupAsync(
                    session,
                    ReadPayload<CreateGroupRequest>(packet),
                    cancellationToken);

            case ChatPacketTypes.InviteGroupMember:
                return await HandleInviteGroupMemberAsync(
                    session,
                    ReadPayload<InviteGroupMemberRequest>(packet),
                    cancellationToken);

            case ChatPacketTypes.SendMessage:
                return await HandleSendMessageAsync(
                    session,
                    ReadPayload<SendMessageRequest>(packet),
                    cancellationToken);

            case ChatPacketTypes.GetHistory:
                return await HandleGetHistoryAsync(
                    session,
                    ReadPayload<HistoryRequest>(packet),
                    cancellationToken);

            case ChatPacketTypes.DownloadFile:
                return await HandleDownloadFileAsync(
                    session,
                    ReadPayload<DownloadFileRequest>(packet),
                    cancellationToken);

            default:
                throw new InvalidOperationException($"Unknown packet type: {packet.Type}");
        }
    }

    private async Task<string> HandleRegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        string account = request.Account.Trim();
        string nickName = request.NickName.Trim();
        if (account.Length is < 3 or > 50)
        {
            throw new InvalidOperationException("账号长度需要在 3 到 50 个字符之间。");
        }

        if (request.Password.Length < 6)
        {
            throw new InvalidOperationException("密码至少需要 6 个字符。");
        }

        if (string.IsNullOrWhiteSpace(nickName))
        {
            nickName = account;
        }

        return await ExecuteDbAsync(async db =>
        {
            bool exists = await db.Users.AnyAsync(x => x.Account == account, cancellationToken);
            if (exists)
            {
                throw new InvalidOperationException("账号已存在。");
            }

            db.Users.Add(new UserInfo
            {
                Account = account,
                PasswordHash = HashPassword(request.Password),
                PasswordSalt = string.Empty,
                NickName = nickName,
                RegisterTime = DateTime.Now
            });
            await db.SaveChangesAsync(cancellationToken);
            return "注册成功，请登录。";
        }, cancellationToken);
    }

    private async Task<LoginResponse> HandleLoginAsync(ClientSession session, LoginRequest request, CancellationToken cancellationToken)
    {
        string account = request.Account.Trim();
        return await ExecuteDbAsync(async db =>
        {
            UserInfo user = await db.Users.FirstOrDefaultAsync(x => x.Account == account, cancellationToken)
                ?? throw new InvalidOperationException("账号不存在。");

            if (user.PasswordHash != HashPassword(request.Password))
            {
                throw new InvalidOperationException("密码错误。");
            }

            user.IsOnline = true;
            await db.SaveChangesAsync(cancellationToken);

            session.UserId = user.UserId;
            _onlineUsers[user.UserId] = session;

            AppSnapshot snapshot = await BuildSnapshotAsync(db, user.UserId, cancellationToken);
            return new LoginResponse(user.UserId, user.Account, user.NickName, snapshot);
        }, cancellationToken);
    }

    private async Task<AppSnapshot> HandleRefreshAsync(ClientSession session, CancellationToken cancellationToken)
    {
        int userId = RequireLogin(session);
        return await ExecuteDbAsync(db => BuildSnapshotAsync(db, userId, cancellationToken), cancellationToken);
    }

    private async Task<string> HandleAddFriendAsync(ClientSession session, AddFriendRequest request, CancellationToken cancellationToken)
    {
        int userId = RequireLogin(session);
        if (request.FriendUserId == userId)
        {
            throw new InvalidOperationException("不能添加自己为好友。");
        }

        FriendRequestDto? pushDto = null;
        string result = await ExecuteDbAsync(async db =>
        {
            UserInfo receiver = await db.Users.FindAsync(new object[] { request.FriendUserId }, cancellationToken)
                ?? throw new InvalidOperationException("目标用户不存在。");

            bool alreadyFriends = await db.FriendRelations.AnyAsync(
                x => x.UserId == userId && x.FriendUserId == request.FriendUserId && x.Status == "Accepted",
                cancellationToken);
            if (alreadyFriends)
            {
                return "你们已经是好友。";
            }

            bool pending = await db.FriendRequests.AnyAsync(
                x => x.SenderId == userId && x.ReceiverId == request.FriendUserId && x.Status == "Pending",
                cancellationToken);
            if (pending)
            {
                return "好友申请已发送，等待对方处理。";
            }

            var entity = new FriendRequest
            {
                SenderId = userId,
                ReceiverId = request.FriendUserId,
                Status = "Pending",
                RequestTime = DateTime.Now
            };
            db.FriendRequests.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            UserInfo sender = await db.Users.FindAsync(new object[] { userId }, cancellationToken)
                ?? throw new InvalidOperationException("当前用户不存在。");
            pushDto = new FriendRequestDto(entity.RequestId, sender.UserId, sender.NickName, receiver.UserId, receiver.NickName, entity.Status, entity.RequestTime);
            return "好友申请已发送。";
        }, cancellationToken);

        if (pushDto is not null && _onlineUsers.TryGetValue(request.FriendUserId, out ClientSession? receiverSession))
        {
            await receiverSession.SendPushAsync(ChatPacketTypes.FriendRequestReceived, pushDto, cancellationToken);
        }

        return result;
    }

    private async Task<string> HandleFriendRequestAsync(ClientSession session, FriendRequestActionRequest request, CancellationToken cancellationToken)
    {
        int userId = RequireLogin(session);
        int senderId = 0;

        string result = await ExecuteDbAsync(async db =>
        {
            FriendRequest entity = await db.FriendRequests.FindAsync(new object[] { request.RequestId }, cancellationToken)
                ?? throw new InvalidOperationException("好友申请不存在。");

            if (entity.ReceiverId != userId)
            {
                throw new InvalidOperationException("只能处理发给自己的好友申请。");
            }

            if (entity.Status != "Pending")
            {
                return "该申请已经处理过。";
            }

            senderId = entity.SenderId;
            entity.Status = request.Accept ? "Accepted" : "Rejected";

            if (request.Accept)
            {
                await EnsureFriendRelationAsync(db, userId, senderId, cancellationToken);
                await EnsureFriendRelationAsync(db, senderId, userId, cancellationToken);
            }

            await db.SaveChangesAsync(cancellationToken);
            return request.Accept ? "已同意好友申请。" : "已拒绝好友申请。";
        }, cancellationToken);

        if (senderId > 0)
        {
            await SendSnapshotChangedAsync(senderId, cancellationToken);
        }

        await SendSnapshotChangedAsync(userId, cancellationToken);
        return result;
    }

    private async Task<GroupDto> HandleCreateGroupAsync(ClientSession session, CreateGroupRequest request, CancellationToken cancellationToken)
    {
        int userId = RequireLogin(session);
        string groupName = request.GroupName.Trim();
        if (string.IsNullOrWhiteSpace(groupName))
        {
            throw new InvalidOperationException("群聊名称不能为空。");
        }

        List<int> memberIds = request.MemberUserIds
            .Append(userId)
            .Distinct()
            .ToList();

        GroupDto group = await ExecuteDbAsync(async db =>
        {
            var entity = new GroupInfo
            {
                GroupName = groupName,
                CreatorId = userId,
                CreateTime = DateTime.Now,
                Status = "Active"
            };
            db.Groups.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            foreach (int memberId in memberIds)
            {
                bool exists = await db.Users.AnyAsync(x => x.UserId == memberId, cancellationToken);
                if (!exists)
                {
                    continue;
                }

                db.GroupMembers.Add(new GroupMember
                {
                    GroupId = entity.GroupId,
                    UserId = memberId,
                    Role = memberId == userId ? "Owner" : "Member",
                    JoinTime = DateTime.Now
                });
            }

            await db.SaveChangesAsync(cancellationToken);
            return await ToGroupDtoAsync(db, entity, cancellationToken);
        }, cancellationToken);

        await BroadcastSnapshotChangedAsync(memberIds, cancellationToken);
        return group;
    }

    private async Task<string> HandleInviteGroupMemberAsync(ClientSession session, InviteGroupMemberRequest request, CancellationToken cancellationToken)
    {
        int userId = RequireLogin(session);
        List<int> notifyUsers = new List<int> { userId, request.UserId };

        string result = await ExecuteDbAsync(async db =>
        {
            GroupInfo group = await db.Groups.FindAsync(new object[] { request.GroupId }, cancellationToken)
                ?? throw new InvalidOperationException("群聊不存在。");

            bool inviterInGroup = await db.GroupMembers.AnyAsync(
                x => x.GroupId == request.GroupId && x.UserId == userId,
                cancellationToken);
            if (!inviterInGroup)
            {
                throw new InvalidOperationException("你不是该群成员，不能邀请其他用户。");
            }

            bool targetExists = await db.Users.AnyAsync(x => x.UserId == request.UserId, cancellationToken);
            if (!targetExists)
            {
                throw new InvalidOperationException("目标用户不存在。");
            }

            bool areFriends = await db.FriendRelations.AnyAsync(
                x => x.UserId == userId && x.FriendUserId == request.UserId && x.Status == "Accepted",
                cancellationToken);
            if (!areFriends)
            {
                throw new InvalidOperationException("只能邀请好友加入群聊。");
            }

            bool alreadyInGroup = await db.GroupMembers.AnyAsync(
                x => x.GroupId == request.GroupId && x.UserId == request.UserId,
                cancellationToken);
            if (alreadyInGroup)
            {
                return "该用户已经在群聊中。";
            }

            db.GroupMembers.Add(new GroupMember
            {
                GroupId = group.GroupId,
                UserId = request.UserId,
                Role = "Member",
                JoinTime = DateTime.Now
            });
            await db.SaveChangesAsync(cancellationToken);
            return "邀请成功。";
        }, cancellationToken);

        await BroadcastSnapshotChangedAsync(notifyUsers, cancellationToken);
        return result;
    }

    private async Task<ChatMessageDto> HandleSendMessageAsync(ClientSession session, SendMessageRequest request, CancellationToken cancellationToken)
    {
        int userId = RequireLogin(session);
        if (request.TargetId <= 0)
        {
            throw new InvalidOperationException("请选择接收方。");
        }

        string savedFilePath = string.Empty;
        if (request.File is not null)
        {
            savedFilePath = await SaveUploadedFileAsync(request.File, cancellationToken);
        }

        List<int> recipients = new List<int>();
        ChatMessageDto messageDto = await ExecuteDbAsync(async db =>
        {
            if (request.IsGroupMessage)
            {
                bool senderInGroup = await db.GroupMembers.AnyAsync(
                    x => x.GroupId == request.TargetId && x.UserId == userId,
                    cancellationToken);
                if (!senderInGroup)
                {
                    throw new InvalidOperationException("你不是该群成员。");
                }

                recipients = await db.GroupMembers
                    .Where(x => x.GroupId == request.TargetId && x.UserId != userId)
                    .Select(x => x.UserId)
                    .ToListAsync(cancellationToken);
            }
            else
            {
                bool areFriends = await db.FriendRelations.AnyAsync(
                    x => x.UserId == userId && x.FriendUserId == request.TargetId && x.Status == "Accepted",
                    cancellationToken);
                if (!areFriends)
                {
                    throw new InvalidOperationException("只能给好友发送私聊消息。");
                }

                recipients = new List<int> { request.TargetId };
            }

            var message = new ChatMessage
            {
                SenderId = userId,
                TargetId = request.TargetId,
                IsGroupMessage = request.IsGroupMessage,
                MessageType = request.MessageType,
                Content = request.Content,
                SendTime = DateTime.Now,
                Status = recipients.Any(x => !_onlineUsers.ContainsKey(x)) ? "StoredOffline" : "Sent"
            };
            db.ChatMessages.Add(message);
            await db.SaveChangesAsync(cancellationToken);

            if (request.File is not null)
            {
                db.FileRecords.Add(new FileRecord
                {
                    ChatMessageId = message.MessageId,
                    SenderId = userId,
                    TargetId = request.TargetId,
                    IsGroupMessage = request.IsGroupMessage,
                    FileName = request.File.FileName,
                    FileType = request.File.FileType,
                    FileSize = request.File.FileSize,
                    FilePath = savedFilePath,
                    SendTime = message.SendTime
                });
            }

            foreach (int offlineUserId in recipients.Where(x => !_onlineUsers.ContainsKey(x)))
            {
                db.OfflineMessages.Add(new OfflineMessage
                {
                    ReceiverId = offlineUserId,
                    MessageId = message.MessageId,
                    IsPushed = false,
                    SaveTime = DateTime.Now
                });
            }

            await db.SaveChangesAsync(cancellationToken);
            return await ToMessageDtoAsync(db, message, cancellationToken);
        }, cancellationToken);

        foreach (int recipientId in recipients)
        {
            if (_onlineUsers.TryGetValue(recipientId, out ClientSession? receiverSession))
            {
                await receiverSession.SendPushAsync(ChatPacketTypes.MessageReceived, messageDto, cancellationToken);
            }
        }

        return messageDto;
    }

    private async Task<IReadOnlyList<ChatMessageDto>> HandleGetHistoryAsync(ClientSession session, HistoryRequest request, CancellationToken cancellationToken)
    {
        int userId = RequireLogin(session);
        int take = Math.Clamp(request.Take, 1, 200);

        return await ExecuteDbAsync(async db =>
        {
            IQueryable<ChatMessage> query;
            if (request.IsGroupMessage)
            {
                bool inGroup = await db.GroupMembers.AnyAsync(
                    x => x.GroupId == request.TargetId && x.UserId == userId,
                    cancellationToken);
                if (!inGroup)
                {
                    throw new InvalidOperationException("你不是该群成员。");
                }

                query = db.ChatMessages.Where(x => x.IsGroupMessage && x.TargetId == request.TargetId);
            }
            else
            {
                query = db.ChatMessages.Where(x =>
                    !x.IsGroupMessage &&
                    ((x.SenderId == userId && x.TargetId == request.TargetId) ||
                     (x.SenderId == request.TargetId && x.TargetId == userId)));
            }

            List<ChatMessage> messages = await query
                .OrderByDescending(x => x.SendTime)
                .Take(take)
                .OrderBy(x => x.SendTime)
                .ToListAsync(cancellationToken);

            var result = new List<ChatMessageDto>();
            foreach (ChatMessage message in messages)
            {
                result.Add(await ToMessageDtoAsync(db, message, cancellationToken));
            }

            return result;
        }, cancellationToken);
    }

    private async Task<DownloadFileResponse> HandleDownloadFileAsync(ClientSession session, DownloadFileRequest request, CancellationToken cancellationToken)
    {
        _ = RequireLogin(session);
        FileRecord file = await ExecuteDbAsync(async db =>
        {
            return await db.FileRecords.FindAsync(new object[] { request.FileRecordId }, cancellationToken)
                ?? throw new InvalidOperationException("文件记录不存在。");
        }, cancellationToken);

        if (!File.Exists(file.FilePath))
        {
            throw new InvalidOperationException("服务端文件不存在，可能已被移动或删除。");
        }

        byte[] bytes = await File.ReadAllBytesAsync(file.FilePath, cancellationToken);
        return new DownloadFileResponse(file.FileName, file.FileType, file.FileSize, Convert.ToBase64String(bytes));
    }

    private async Task PushOfflineMessagesAsync(int userId, CancellationToken cancellationToken)
    {
        IReadOnlyList<ChatMessageDto> messages = await ExecuteDbAsync(async db =>
        {
            List<OfflineMessage> offlineMessages = await db.OfflineMessages
                .Where(x => x.ReceiverId == userId && !x.IsPushed)
                .OrderBy(x => x.SaveTime)
                .ToListAsync(cancellationToken);

            var result = new List<ChatMessageDto>();
            foreach (OfflineMessage offline in offlineMessages)
            {
                ChatMessage? message = await db.ChatMessages.FindAsync(new object[] { offline.MessageId }, cancellationToken);
                if (message is null)
                {
                    offline.IsPushed = true;
                    continue;
                }

                result.Add(await ToMessageDtoAsync(db, message, cancellationToken));
                offline.IsPushed = true;
            }

            await db.SaveChangesAsync(cancellationToken);
            return result;
        }, cancellationToken);

        if (!_onlineUsers.TryGetValue(userId, out ClientSession? session))
        {
            return;
        }

        foreach (ChatMessageDto message in messages)
        {
            await session.SendPushAsync(ChatPacketTypes.MessageReceived, message, cancellationToken);
        }
    }

    private async Task DisconnectAsync(ClientSession session, CancellationToken cancellationToken)
    {
        int? userId = session.UserId;
        await session.DisposeAsync();

        if (!userId.HasValue)
        {
            return;
        }

        _onlineUsers.TryRemove(new KeyValuePair<int, ClientSession>(userId.Value, session));

        await ExecuteDbAsync(async db =>
        {
            UserInfo? user = await db.Users.FindAsync(new object[] { userId.Value }, cancellationToken);
            if (user is not null)
            {
                user.IsOnline = false;
                await db.SaveChangesAsync(cancellationToken);
            }

            return true;
        }, cancellationToken);

        await BroadcastSnapshotChangedAsync(cancellationToken);
        await NotifyOnlineUsersChangedAsync(cancellationToken);
        WriteLog($"User {userId.Value} disconnected.");
    }

    private async Task SendSnapshotChangedAsync(int userId, CancellationToken cancellationToken)
    {
        if (_onlineUsers.TryGetValue(userId, out ClientSession? session))
        {
            await session.SendPushAsync(
                ChatPacketTypes.SnapshotChanged,
                new SystemNoticeDto("数据已更新，请刷新。", DateTime.Now),
                cancellationToken);
        }
    }

    private async Task BroadcastSnapshotChangedAsync(CancellationToken cancellationToken)
    {
        await BroadcastSnapshotChangedAsync(_onlineUsers.Keys.ToList(), cancellationToken);
    }

    private async Task BroadcastSnapshotChangedAsync(IEnumerable<int> userIds, CancellationToken cancellationToken)
    {
        foreach (int userId in userIds.Distinct())
        {
            await SendSnapshotChangedAsync(userId, cancellationToken);
        }
    }

    private async Task NotifyOnlineUsersChangedAsync(CancellationToken cancellationToken)
    {
        List<int> onlineIds = _onlineUsers.Keys.ToList();
        IReadOnlyList<OnlineUserInfo> users = await ExecuteDbAsync(async db =>
        {
            List<UserInfo> userEntities = await db.Users
                .Where(x => onlineIds.Contains(x.UserId))
                .OrderBy(x => x.NickName)
                .ToListAsync(cancellationToken);

            return userEntities
                .Select(user =>
                {
                    string remote = _onlineUsers.TryGetValue(user.UserId, out ClientSession? session)
                        ? session.RemoteEndPoint
                        : string.Empty;
                    return new OnlineUserInfo(user.UserId, user.Account, user.NickName, remote);
                })
                .ToList();
        }, cancellationToken);

        OnlineUsersChanged?.Invoke(users);
    }

    private void WriteLog(string message)
    {
        LogWritten?.Invoke($"[{DateTime.Now:HH:mm:ss}] {message}");
    }

    private async Task<AppSnapshot> BuildSnapshotAsync(ChatDbContext db, int userId, CancellationToken cancellationToken)
    {
        List<UserInfo> users = await db.Users
            .OrderBy(x => x.NickName)
            .ToListAsync(cancellationToken);

        List<FriendRelation> relations = await db.FriendRelations
            .Where(x => x.UserId == userId && x.Status == "Accepted")
            .ToListAsync(cancellationToken);

        var friends = relations
            .Join(users, relation => relation.FriendUserId, user => user.UserId, (relation, user) =>
                new FriendDto(user.UserId, user.Account, user.NickName, user.IsOnline, relation.AddTime))
            .OrderByDescending(x => x.IsOnline)
            .ThenBy(x => x.NickName)
            .ToList();

        List<FriendRequest> pendingEntities = await db.FriendRequests
            .Where(x => x.ReceiverId == userId && x.Status == "Pending")
            .OrderByDescending(x => x.RequestTime)
            .ToListAsync(cancellationToken);

        var pending = pendingEntities.Select(request =>
        {
            UserInfo sender = users.First(x => x.UserId == request.SenderId);
            UserInfo receiver = users.First(x => x.UserId == request.ReceiverId);
            return new FriendRequestDto(request.RequestId, sender.UserId, sender.NickName, receiver.UserId, receiver.NickName, request.Status, request.RequestTime);
        }).ToList();

        List<int> groupIds = await db.GroupMembers
            .Where(x => x.UserId == userId)
            .Select(x => x.GroupId)
            .ToListAsync(cancellationToken);

        List<GroupInfo> groupEntities = await db.Groups
            .Where(x => groupIds.Contains(x.GroupId) && x.Status == "Active")
            .OrderBy(x => x.GroupName)
            .ToListAsync(cancellationToken);

        var groups = new List<GroupDto>();
        foreach (GroupInfo group in groupEntities)
        {
            groups.Add(await ToGroupDtoAsync(db, group, cancellationToken));
        }

        var userDtos = users
            .Where(x => x.UserId != userId)
            .Select(x => new UserSummary(x.UserId, x.Account, x.NickName, x.IsOnline))
            .ToList();

        return new AppSnapshot(userDtos, friends, groups, pending);
    }

    private static async Task EnsureFriendRelationAsync(ChatDbContext db, int userId, int friendUserId, CancellationToken cancellationToken)
    {
        FriendRelation? existing = await db.FriendRelations.FirstOrDefaultAsync(
            x => x.UserId == userId && x.FriendUserId == friendUserId,
            cancellationToken);

        if (existing is null)
        {
            db.FriendRelations.Add(new FriendRelation
            {
                UserId = userId,
                FriendUserId = friendUserId,
                Status = "Accepted",
                AddTime = DateTime.Now
            });
        }
        else
        {
            existing.Status = "Accepted";
            existing.AddTime = DateTime.Now;
        }
    }

    private async Task<GroupDto> ToGroupDtoAsync(ChatDbContext db, GroupInfo group, CancellationToken cancellationToken)
    {
        var memberRows = await db.GroupMembers
            .Where(x => x.GroupId == group.GroupId)
            .Join(db.Users, member => member.UserId, user => user.UserId, (_, user) => new
            {
                user.UserId,
                user.Account,
                user.NickName,
                user.IsOnline
            })
            .OrderBy(x => x.NickName)
            .ToListAsync(cancellationToken);

        List<UserSummary> members = memberRows
            .Select(user => new UserSummary(user.UserId, user.Account, user.NickName, user.IsOnline))
            .ToList();

        string creatorName = await db.Users
            .Where(x => x.UserId == group.CreatorId)
            .Select(x => x.NickName)
            .FirstOrDefaultAsync(cancellationToken) ?? "未知用户";

        return new GroupDto(group.GroupId, group.GroupName, group.CreatorId, creatorName, group.Status, group.CreateTime, members);
    }

    private async Task<ChatMessageDto> ToMessageDtoAsync(ChatDbContext db, ChatMessage message, CancellationToken cancellationToken)
    {
        UserInfo sender = await db.Users.FindAsync(new object[] { message.SenderId }, cancellationToken)
            ?? throw new InvalidOperationException("消息发送者不存在。");

        string targetName;
        if (message.IsGroupMessage)
        {
            targetName = await db.Groups
                .Where(x => x.GroupId == message.TargetId)
                .Select(x => x.GroupName)
                .FirstOrDefaultAsync(cancellationToken) ?? "未知群聊";
        }
        else
        {
            targetName = await db.Users
                .Where(x => x.UserId == message.TargetId)
                .Select(x => x.NickName)
                .FirstOrDefaultAsync(cancellationToken) ?? "未知用户";
        }

        FileAttachmentDto? file = await db.FileRecords
            .Where(x => x.ChatMessageId == message.MessageId)
            .Select(x => new FileAttachmentDto(x.FileRecordId, x.FileName, x.FileType, x.FileSize, x.FilePath))
            .FirstOrDefaultAsync(cancellationToken);

        return new ChatMessageDto(
            message.MessageId,
            sender.UserId,
            sender.NickName,
            message.TargetId,
            targetName,
            message.IsGroupMessage,
            message.MessageType,
            message.Content,
            message.SendTime,
            message.Status,
            file);
    }

    private async Task<T> ExecuteDbAsync<T>(Func<ChatDbContext, Task<T>> action, CancellationToken cancellationToken)
    {
        await _dbGate.WaitAsync(cancellationToken);
        try
        {
            await using var db = new ChatDbContext(_dbOptions);
            return await action(db);
        }
        finally
        {
            _dbGate.Release();
        }
    }

    private static T ReadPayload<T>(ChatPacket packet)
    {
        if (packet.Payload is T payload)
        {
            return payload;
        }

        throw new InvalidOperationException($"请求数据类型不正确：{packet.Type}");
    }

    private static int RequireLogin(ClientSession session)
    {
        return session.UserId ?? throw new InvalidOperationException("请先登录。");
    }

    private static string HashPassword(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    private async Task<string> SaveUploadedFileAsync(FileUploadDto upload, CancellationToken cancellationToken)
    {
        string safeFileName = Path.GetFileName(upload.FileName);
        if (string.IsNullOrWhiteSpace(safeFileName))
        {
            safeFileName = "upload.bin";
        }

        byte[] bytes = Convert.FromBase64String(upload.Base64Content);
        string uploadDir = Path.Combine(_dataDirectory, "Uploads", DateTime.Now.ToString("yyyyMMdd"));
        Directory.CreateDirectory(uploadDir);
        string filePath = Path.Combine(uploadDir, $"{Guid.NewGuid():N}_{safeFileName}");
        await File.WriteAllBytesAsync(filePath, bytes, cancellationToken);
        return filePath;
    }

    private class ClientSession : IAsyncDisposable
    {
        private readonly TcpClient _client;
        private readonly NetworkStream _stream;
        private readonly SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);

        public ClientSession(TcpClient client)
        {
            _client = client;
            RemoteEndPoint = client.Client.RemoteEndPoint?.ToString() ?? string.Empty;
            _stream = client.GetStream();
        }

        public int? UserId { get; set; }
        public string RemoteEndPoint { get; }

        public Task<ChatPacket?> ReceiveAsync(CancellationToken cancellationToken)
        {
            return ChatBinaryProtocol.ReceiveAsync(_stream, cancellationToken);
        }

        public Task SendOkAsync<T>(T payload, CancellationToken cancellationToken)
        {
            return SendPacketAsync(ChatPacket.Ok(payload), cancellationToken);
        }

        public Task SendErrorAsync(string error, CancellationToken cancellationToken)
        {
            return SendPacketAsync(ChatPacket.Fail(error), cancellationToken);
        }

        public Task SendPushAsync<T>(string type, T payload, CancellationToken cancellationToken)
        {
            return SendPacketAsync(ChatPacket.Create(type, payload), cancellationToken);
        }

        private async Task SendPacketAsync(ChatPacket packet, CancellationToken cancellationToken)
        {
            await _sendLock.WaitAsync(cancellationToken);
            try
            {
                await ChatBinaryProtocol.SendAsync(_stream, packet, cancellationToken);
            }
            finally
            {
                _sendLock.Release();
            }
        }

        public ValueTask DisposeAsync()
        {
            _sendLock.Dispose();
            _stream.Dispose();
            _client.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}

