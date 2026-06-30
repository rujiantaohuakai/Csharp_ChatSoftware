using System.Net.Sockets;
using System.Threading.Channels;
using ChatSoftware.Shared.Protocol;

namespace ChatSoftware.Client.Networking;

public class ChatClient : IAsyncDisposable
{
    private readonly SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);
    private readonly SemaphoreSlim _requestLock = new SemaphoreSlim(1, 1);
    private readonly Channel<ChatPacket> _responses = Channel.CreateUnbounded<ChatPacket>();

    private TcpClient? _tcpClient;
    private NetworkStream? _stream;
    private CancellationTokenSource? _receiveCts;
    private Task? _receiveTask;

    public event Func<ChatMessageDto, Task>? MessageReceived;
    public event Func<FriendRequestDto, Task>? FriendRequestReceived;
    public event Func<SystemNoticeDto, Task>? SnapshotChanged;
    public event Func<SystemNoticeDto, Task>? SystemNoticeReceived;
    public event Action? Disconnected;

    public int CurrentUserId { get; private set; }
    public string CurrentNickName { get; private set; } = string.Empty;
    public bool IsConnected => _tcpClient?.Connected == true && _stream is not null;

    public async Task ConnectAsync(string host, int port, CancellationToken cancellationToken = default)
    {
        if (IsConnected)
        {
            return;
        }

        _tcpClient = new TcpClient();
        await _tcpClient.ConnectAsync(host, port, cancellationToken);

        _stream = _tcpClient.GetStream();

        _receiveCts = new CancellationTokenSource();
        _receiveTask = Task.Run(() => ReceiveLoopAsync(_receiveCts.Token), _receiveCts.Token);
    }

    public Task<string> RegisterAsync(string account, string password, string nickName, CancellationToken cancellationToken = default)
    {
        return SendRequestAsync<RegisterRequest, string>(
            ChatPacketTypes.Register,
            new RegisterRequest(account, password, nickName),
            cancellationToken);
    }

    public async Task<LoginResponse> LoginAsync(string account, string password, CancellationToken cancellationToken = default)
    {
        LoginResponse response = await SendRequestAsync<LoginRequest, LoginResponse>(
            ChatPacketTypes.Login,
            new LoginRequest(account, password),
            cancellationToken);

        CurrentUserId = response.UserId;
        CurrentNickName = response.NickName;
        return response;
    }

    public Task<AppSnapshot> RefreshAsync(CancellationToken cancellationToken = default)
    {
        return SendRequestAsync<EmptyRequest, AppSnapshot>(ChatPacketTypes.Refresh, new EmptyRequest(), cancellationToken);
    }

    public Task<string> AddFriendAsync(int friendUserId, CancellationToken cancellationToken = default)
    {
        return SendRequestAsync<AddFriendRequest, string>(
            ChatPacketTypes.AddFriend,
            new AddFriendRequest(friendUserId),
            cancellationToken);
    }

    public Task<string> HandleFriendRequestAsync(int requestId, bool accept, CancellationToken cancellationToken = default)
    {
        return SendRequestAsync<FriendRequestActionRequest, string>(
            ChatPacketTypes.HandleFriendRequest,
            new FriendRequestActionRequest(requestId, accept),
            cancellationToken);
    }

    public Task<GroupDto> CreateGroupAsync(string groupName, IReadOnlyList<int> memberUserIds, CancellationToken cancellationToken = default)
    {
        return SendRequestAsync<CreateGroupRequest, GroupDto>(
            ChatPacketTypes.CreateGroup,
            new CreateGroupRequest(groupName, memberUserIds),
            cancellationToken);
    }

    public Task<string> InviteGroupMemberAsync(int groupId, int userId, CancellationToken cancellationToken = default)
    {
        return SendRequestAsync<InviteGroupMemberRequest, string>(
            ChatPacketTypes.InviteGroupMember,
            new InviteGroupMemberRequest(groupId, userId),
            cancellationToken);
    }

    public Task<ChatMessageDto> SendMessageAsync(
        int targetId,
        bool isGroupMessage,
        string messageType,
        string content,
        FileUploadDto? file,
        CancellationToken cancellationToken = default)
    {
        return SendRequestAsync<SendMessageRequest, ChatMessageDto>(
            ChatPacketTypes.SendMessage,
            new SendMessageRequest(targetId, isGroupMessage, messageType, content, file),
            cancellationToken);
    }

    public Task<IReadOnlyList<ChatMessageDto>> GetHistoryAsync(int targetId, bool isGroupMessage, int take = 100, CancellationToken cancellationToken = default)
    {
        return SendRequestAsync<HistoryRequest, IReadOnlyList<ChatMessageDto>>(
            ChatPacketTypes.GetHistory,
            new HistoryRequest(targetId, isGroupMessage, take),
            cancellationToken);
    }

    public Task<DownloadFileResponse> DownloadFileAsync(int fileRecordId, CancellationToken cancellationToken = default)
    {
        return SendRequestAsync<DownloadFileRequest, DownloadFileResponse>(
            ChatPacketTypes.DownloadFile,
            new DownloadFileRequest(fileRecordId),
            cancellationToken);
    }

    private async Task<TResponse> SendRequestAsync<TRequest, TResponse>(string command, TRequest request, CancellationToken cancellationToken)
    {
        await _requestLock.WaitAsync(cancellationToken);
        try
        {
            await SendPacketAsync(command, request, cancellationToken);

            ChatPacket response = await _responses.Reader.ReadAsync(cancellationToken);
            if (response.Type == ChatPacketResultTypes.Error)
            {
                throw new InvalidOperationException(response.Error);
            }

            if (response.Type != ChatPacketResultTypes.Ok)
            {
                throw new InvalidOperationException($"服务器响应类型错误：{response.Type}");
            }

            return ReadPayload<TResponse>(response);
        }
        finally
        {
            _requestLock.Release();
        }
    }

    private async Task SendPacketAsync<TPayload>(string type, TPayload payload, CancellationToken cancellationToken)
    {
        NetworkStream stream = _stream ?? throw new InvalidOperationException("尚未连接服务器。");
        ChatPacket packet = ChatPacket.Create(type, payload);

        await _sendLock.WaitAsync(cancellationToken);
        try
        {
            await ChatBinaryProtocol.SendAsync(stream, packet, cancellationToken);
        }
        finally
        {
            _sendLock.Release();
        }
    }

    private async Task ReceiveLoopAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested && _stream is not null)
            {
                ChatPacket? packet = await ChatBinaryProtocol.ReceiveAsync(_stream, cancellationToken);
                if (packet is null)
                {
                    break;
                }

                if (packet.Type.StartsWith("push.", StringComparison.OrdinalIgnoreCase))
                {
                    DispatchPush(packet);
                }
                else
                {
                    await _responses.Writer.WriteAsync(packet, cancellationToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            _responses.Writer.TryWrite(ChatPacket.Fail(ex.Message));
        }
        finally
        {
            Disconnected?.Invoke();
        }
    }

    private void DispatchPush(ChatPacket packet)
    {
        switch (packet.Type)
        {
            case ChatPacketTypes.MessageReceived:
                FireAndForget(MessageReceived, ReadPayload<ChatMessageDto>(packet));
                break;
            case ChatPacketTypes.FriendRequestReceived:
                FireAndForget(FriendRequestReceived, ReadPayload<FriendRequestDto>(packet));
                break;
            case ChatPacketTypes.SnapshotChanged:
                FireAndForget(SnapshotChanged, ReadPayload<SystemNoticeDto>(packet));
                break;
            case ChatPacketTypes.SystemNotice:
                FireAndForget(SystemNoticeReceived, ReadPayload<SystemNoticeDto>(packet));
                break;
        }
    }

    private static TPayload ReadPayload<TPayload>(ChatPacket packet)
    {
        if (packet.Payload is TPayload payload)
        {
            return payload;
        }

        throw new InvalidOperationException($"收到的数据类型不正确：{packet.Type}");
    }

    private static void FireAndForget<TPayload>(Func<TPayload, Task>? handler, TPayload payload)
    {
        if (handler is null)
        {
            return;
        }

        foreach (Func<TPayload, Task> subscriber in handler.GetInvocationList().Cast<Func<TPayload, Task>>())
        {
            _ = ObservePushHandlerAsync(subscriber, payload);
        }
    }

    private static async Task ObservePushHandlerAsync<TPayload>(Func<TPayload, Task> subscriber, TPayload payload)
    {
        try
        {
            await subscriber(payload);
        }
        catch
        {
        }
    }

    public async ValueTask DisposeAsync()
    {
        _receiveCts?.Cancel();

        if (_receiveTask is not null)
        {
            try
            {
                await _receiveTask;
            }
            catch
            {
            }
        }

        _stream?.Dispose();
        _receiveCts?.Dispose();
        _tcpClient?.Dispose();
        _sendLock.Dispose();
        _requestLock.Dispose();
    }
}

