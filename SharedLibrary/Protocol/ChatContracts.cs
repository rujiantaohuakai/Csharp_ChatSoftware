using System.Net;
using System.Net.Sockets;
using System.Runtime.Serialization;

namespace ChatSoftware.Shared.Protocol;

public static class ChatPacketTypes
{
    public const string Register = "auth.register";
    public const string Login = "auth.login";
    public const string Refresh = "app.refresh";
    public const string AddFriend = "friend.add";
    public const string HandleFriendRequest = "friend.handle-request";
    public const string CreateGroup = "group.create";
    public const string InviteGroupMember = "group.invite";
    public const string SendMessage = "message.send";
    public const string GetHistory = "message.history";
    public const string DownloadFile = "file.download";

    public const string MessageReceived = "push.message-received";
    public const string FriendRequestReceived = "push.friend-request-received";
    public const string SnapshotChanged = "push.snapshot-changed";
    public const string SystemNotice = "push.system-notice";
}

public static class ChatPacketResultTypes
{
    public const string Ok = "OK";
    public const string Error = "ERR";
}

[DataContract]
[KnownType(typeof(string))]
[KnownType(typeof(EmptyRequest))]
[KnownType(typeof(RegisterRequest))]
[KnownType(typeof(LoginRequest))]
[KnownType(typeof(LoginResponse))]
[KnownType(typeof(UserSummary))]
[KnownType(typeof(FriendDto))]
[KnownType(typeof(FriendRequestDto))]
[KnownType(typeof(GroupDto))]
[KnownType(typeof(AppSnapshot))]
[KnownType(typeof(AddFriendRequest))]
[KnownType(typeof(FriendRequestActionRequest))]
[KnownType(typeof(CreateGroupRequest))]
[KnownType(typeof(InviteGroupMemberRequest))]
[KnownType(typeof(SendMessageRequest))]
[KnownType(typeof(HistoryRequest))]
[KnownType(typeof(DownloadFileRequest))]
[KnownType(typeof(FileUploadDto))]
[KnownType(typeof(FileAttachmentDto))]
[KnownType(typeof(DownloadFileResponse))]
[KnownType(typeof(ChatMessageDto))]
[KnownType(typeof(SystemNoticeDto))]
[KnownType(typeof(List<int>))]
[KnownType(typeof(List<UserSummary>))]
[KnownType(typeof(List<FriendDto>))]
[KnownType(typeof(List<FriendRequestDto>))]
[KnownType(typeof(List<GroupDto>))]
[KnownType(typeof(List<ChatMessageDto>))]
public class ChatPacket
{
    [DataMember(Order = 1)]
    public string Type { get; set; } = string.Empty;

    [DataMember(Order = 2)]
    public object? Payload { get; set; }

    [DataMember(Order = 3)]
    public string Error { get; set; } = string.Empty;

    public static ChatPacket Create(string type, object? payload = null)
    {
        return new ChatPacket { Type = type, Payload = payload };
    }

    public static ChatPacket Ok(object? payload)
    {
        return new ChatPacket { Type = ChatPacketResultTypes.Ok, Payload = payload };
    }

    public static ChatPacket Fail(string error)
    {
        return new ChatPacket { Type = ChatPacketResultTypes.Error, Error = error };
    }
}

public static class ChatBinaryProtocol
{
    private const int MaxPacketSize = 64 * 1024 * 1024;

    public static async Task SendAsync(NetworkStream stream, ChatPacket packet, CancellationToken cancellationToken = default)
    {
        byte[] body = Serialize(packet);
        if (body.Length > MaxPacketSize)
        {
            throw new InvalidOperationException("发送的数据过大。");
        }

        int networkLength = IPAddress.HostToNetworkOrder(body.Length);
        byte[] lengthBytes = BitConverter.GetBytes(networkLength);

        await stream.WriteAsync(lengthBytes, cancellationToken);
        await stream.WriteAsync(body, cancellationToken);
        await stream.FlushAsync(cancellationToken);
    }

    public static async Task<ChatPacket?> ReceiveAsync(NetworkStream stream, CancellationToken cancellationToken = default)
    {
        byte[] lengthBytes = new byte[4];
        try
        {
            await stream.ReadExactlyAsync(lengthBytes, cancellationToken);
        }
        catch (EndOfStreamException)
        {
            return null;
        }
        catch (IOException) when (!stream.CanRead)
        {
            return null;
        }

        int length = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(lengthBytes, 0));
        if (length <= 0 || length > MaxPacketSize)
        {
            throw new InvalidOperationException("接收到的数据长度不合法。");
        }

        byte[] body = new byte[length];
        await stream.ReadExactlyAsync(body, cancellationToken);
        return Deserialize(body);
    }

    private static byte[] Serialize(ChatPacket packet)
    {
        var serializer = new DataContractSerializer(typeof(ChatPacket));
        using var memoryStream = new MemoryStream();
        serializer.WriteObject(memoryStream, packet);
        return memoryStream.ToArray();
    }

    private static ChatPacket Deserialize(byte[] body)
    {
        var serializer = new DataContractSerializer(typeof(ChatPacket));
        using var memoryStream = new MemoryStream(body);
        return (ChatPacket)(serializer.ReadObject(memoryStream)
            ?? throw new InvalidOperationException("无法解析收到的数据。"));
    }
}

[DataContract]
public class EmptyRequest
{
}

[DataContract]
public class RegisterRequest
{
    public RegisterRequest()
    {
    }

    public RegisterRequest(string account, string password, string nickName)
    {
        Account = account;
        Password = password;
        NickName = nickName;
    }

    [DataMember(Order = 1)]
    public string Account { get; set; } = string.Empty;

    [DataMember(Order = 2)]
    public string Password { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public string NickName { get; set; } = string.Empty;
}

[DataContract]
public class LoginRequest
{
    public LoginRequest()
    {
    }

    public LoginRequest(string account, string password)
    {
        Account = account;
        Password = password;
    }

    [DataMember(Order = 1)]
    public string Account { get; set; } = string.Empty;

    [DataMember(Order = 2)]
    public string Password { get; set; } = string.Empty;
}

[DataContract]
public class LoginResponse
{
    public LoginResponse()
    {
    }

    public LoginResponse(int userId, string account, string nickName, AppSnapshot snapshot)
    {
        UserId = userId;
        Account = account;
        NickName = nickName;
        Snapshot = snapshot;
    }

    [DataMember(Order = 1)]
    public int UserId { get; set; }

    [DataMember(Order = 2)]
    public string Account { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public string NickName { get; set; } = string.Empty;

    [DataMember(Order = 4)]
    public AppSnapshot Snapshot { get; set; } = new AppSnapshot();
}

[DataContract]
public class UserSummary
{
    public UserSummary()
    {
    }

    public UserSummary(int userId, string account, string nickName, bool isOnline)
    {
        UserId = userId;
        Account = account;
        NickName = nickName;
        IsOnline = isOnline;
    }

    [DataMember(Order = 1)]
    public int UserId { get; set; }

    [DataMember(Order = 2)]
    public string Account { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public string NickName { get; set; } = string.Empty;

    [DataMember(Order = 4)]
    public bool IsOnline { get; set; }
}

[DataContract]
public class FriendDto
{
    public FriendDto()
    {
    }

    public FriendDto(int userId, string account, string nickName, bool isOnline, DateTime addTime)
    {
        UserId = userId;
        Account = account;
        NickName = nickName;
        IsOnline = isOnline;
        AddTime = addTime;
    }

    [DataMember(Order = 1)]
    public int UserId { get; set; }

    [DataMember(Order = 2)]
    public string Account { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public string NickName { get; set; } = string.Empty;

    [DataMember(Order = 4)]
    public bool IsOnline { get; set; }

    [DataMember(Order = 5)]
    public DateTime AddTime { get; set; }
}

[DataContract]
public class FriendRequestDto
{
    public FriendRequestDto()
    {
    }

    public FriendRequestDto(
        int requestId,
        int senderId,
        string senderName,
        int receiverId,
        string receiverName,
        string status,
        DateTime requestTime)
    {
        RequestId = requestId;
        SenderId = senderId;
        SenderName = senderName;
        ReceiverId = receiverId;
        ReceiverName = receiverName;
        Status = status;
        RequestTime = requestTime;
    }

    [DataMember(Order = 1)]
    public int RequestId { get; set; }

    [DataMember(Order = 2)]
    public int SenderId { get; set; }

    [DataMember(Order = 3)]
    public string SenderName { get; set; } = string.Empty;

    [DataMember(Order = 4)]
    public int ReceiverId { get; set; }

    [DataMember(Order = 5)]
    public string ReceiverName { get; set; } = string.Empty;

    [DataMember(Order = 6)]
    public string Status { get; set; } = string.Empty;

    [DataMember(Order = 7)]
    public DateTime RequestTime { get; set; }
}

[DataContract]
public class GroupDto
{
    public GroupDto()
    {
    }

    public GroupDto(
        int groupId,
        string groupName,
        int creatorId,
        string creatorName,
        string status,
        DateTime createTime,
        IReadOnlyList<UserSummary> members)
    {
        GroupId = groupId;
        GroupName = groupName;
        CreatorId = creatorId;
        CreatorName = creatorName;
        Status = status;
        CreateTime = createTime;
        Members = members.ToList();
    }

    [DataMember(Order = 1)]
    public int GroupId { get; set; }

    [DataMember(Order = 2)]
    public string GroupName { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public int CreatorId { get; set; }

    [DataMember(Order = 4)]
    public string CreatorName { get; set; } = string.Empty;

    [DataMember(Order = 5)]
    public string Status { get; set; } = string.Empty;

    [DataMember(Order = 6)]
    public DateTime CreateTime { get; set; }

    [DataMember(Order = 7)]
    public List<UserSummary> Members { get; set; } = new List<UserSummary>();
}

[DataContract]
public class AppSnapshot
{
    public AppSnapshot()
    {
    }

    public AppSnapshot(
        IReadOnlyList<UserSummary> users,
        IReadOnlyList<FriendDto> friends,
        IReadOnlyList<GroupDto> groups,
        IReadOnlyList<FriendRequestDto> pendingFriendRequests)
    {
        Users = users.ToList();
        Friends = friends.ToList();
        Groups = groups.ToList();
        PendingFriendRequests = pendingFriendRequests.ToList();
    }

    [DataMember(Order = 1)]
    public List<UserSummary> Users { get; set; } = new List<UserSummary>();

    [DataMember(Order = 2)]
    public List<FriendDto> Friends { get; set; } = new List<FriendDto>();

    [DataMember(Order = 3)]
    public List<GroupDto> Groups { get; set; } = new List<GroupDto>();

    [DataMember(Order = 4)]
    public List<FriendRequestDto> PendingFriendRequests { get; set; } = new List<FriendRequestDto>();
}

[DataContract]
public class AddFriendRequest
{
    public AddFriendRequest()
    {
    }

    public AddFriendRequest(int friendUserId)
    {
        FriendUserId = friendUserId;
    }

    [DataMember(Order = 1)]
    public int FriendUserId { get; set; }
}

[DataContract]
public class FriendRequestActionRequest
{
    public FriendRequestActionRequest()
    {
    }

    public FriendRequestActionRequest(int requestId, bool accept)
    {
        RequestId = requestId;
        Accept = accept;
    }

    [DataMember(Order = 1)]
    public int RequestId { get; set; }

    [DataMember(Order = 2)]
    public bool Accept { get; set; }
}

[DataContract]
public class CreateGroupRequest
{
    public CreateGroupRequest()
    {
    }

    public CreateGroupRequest(string groupName, IReadOnlyList<int> memberUserIds)
    {
        GroupName = groupName;
        MemberUserIds = memberUserIds.ToList();
    }

    [DataMember(Order = 1)]
    public string GroupName { get; set; } = string.Empty;

    [DataMember(Order = 2)]
    public List<int> MemberUserIds { get; set; } = new List<int>();
}

[DataContract]
public class InviteGroupMemberRequest
{
    public InviteGroupMemberRequest()
    {
    }

    public InviteGroupMemberRequest(int groupId, int userId)
    {
        GroupId = groupId;
        UserId = userId;
    }

    [DataMember(Order = 1)]
    public int GroupId { get; set; }

    [DataMember(Order = 2)]
    public int UserId { get; set; }
}

[DataContract]
public class SendMessageRequest
{
    public SendMessageRequest()
    {
    }

    public SendMessageRequest(
        int targetId,
        bool isGroupMessage,
        string messageType,
        string content,
        FileUploadDto? file)
    {
        TargetId = targetId;
        IsGroupMessage = isGroupMessage;
        MessageType = messageType;
        Content = content;
        File = file;
    }

    [DataMember(Order = 1)]
    public int TargetId { get; set; }

    [DataMember(Order = 2)]
    public bool IsGroupMessage { get; set; }

    [DataMember(Order = 3)]
    public string MessageType { get; set; } = string.Empty;

    [DataMember(Order = 4)]
    public string Content { get; set; } = string.Empty;

    [DataMember(Order = 5)]
    public FileUploadDto? File { get; set; }
}

[DataContract]
public class HistoryRequest
{
    public HistoryRequest()
    {
    }

    public HistoryRequest(int targetId, bool isGroupMessage, int take)
    {
        TargetId = targetId;
        IsGroupMessage = isGroupMessage;
        Take = take;
    }

    [DataMember(Order = 1)]
    public int TargetId { get; set; }

    [DataMember(Order = 2)]
    public bool IsGroupMessage { get; set; }

    [DataMember(Order = 3)]
    public int Take { get; set; }
}

[DataContract]
public class DownloadFileRequest
{
    public DownloadFileRequest()
    {
    }

    public DownloadFileRequest(int fileRecordId)
    {
        FileRecordId = fileRecordId;
    }

    [DataMember(Order = 1)]
    public int FileRecordId { get; set; }
}

[DataContract]
public class FileUploadDto
{
    public FileUploadDto()
    {
    }

    public FileUploadDto(string fileName, string fileType, long fileSize, string base64Content)
    {
        FileName = fileName;
        FileType = fileType;
        FileSize = fileSize;
        Base64Content = base64Content;
    }

    [DataMember(Order = 1)]
    public string FileName { get; set; } = string.Empty;

    [DataMember(Order = 2)]
    public string FileType { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public long FileSize { get; set; }

    [DataMember(Order = 4)]
    public string Base64Content { get; set; } = string.Empty;
}

[DataContract]
public class FileAttachmentDto
{
    public FileAttachmentDto()
    {
    }

    public FileAttachmentDto(int fileRecordId, string fileName, string fileType, long fileSize, string filePath)
    {
        FileRecordId = fileRecordId;
        FileName = fileName;
        FileType = fileType;
        FileSize = fileSize;
        FilePath = filePath;
    }

    [DataMember(Order = 1)]
    public int FileRecordId { get; set; }

    [DataMember(Order = 2)]
    public string FileName { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public string FileType { get; set; } = string.Empty;

    [DataMember(Order = 4)]
    public long FileSize { get; set; }

    [DataMember(Order = 5)]
    public string FilePath { get; set; } = string.Empty;
}

[DataContract]
public class DownloadFileResponse
{
    public DownloadFileResponse()
    {
    }

    public DownloadFileResponse(string fileName, string fileType, long fileSize, string base64Content)
    {
        FileName = fileName;
        FileType = fileType;
        FileSize = fileSize;
        Base64Content = base64Content;
    }

    [DataMember(Order = 1)]
    public string FileName { get; set; } = string.Empty;

    [DataMember(Order = 2)]
    public string FileType { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public long FileSize { get; set; }

    [DataMember(Order = 4)]
    public string Base64Content { get; set; } = string.Empty;
}

[DataContract]
public class ChatMessageDto
{
    public ChatMessageDto()
    {
    }

    public ChatMessageDto(
        int messageId,
        int senderId,
        string senderName,
        int targetId,
        string targetName,
        bool isGroupMessage,
        string messageType,
        string content,
        DateTime sendTime,
        string status,
        FileAttachmentDto? file)
    {
        MessageId = messageId;
        SenderId = senderId;
        SenderName = senderName;
        TargetId = targetId;
        TargetName = targetName;
        IsGroupMessage = isGroupMessage;
        MessageType = messageType;
        Content = content;
        SendTime = sendTime;
        Status = status;
        File = file;
    }

    [DataMember(Order = 1)]
    public int MessageId { get; set; }

    [DataMember(Order = 2)]
    public int SenderId { get; set; }

    [DataMember(Order = 3)]
    public string SenderName { get; set; } = string.Empty;

    [DataMember(Order = 4)]
    public int TargetId { get; set; }

    [DataMember(Order = 5)]
    public string TargetName { get; set; } = string.Empty;

    [DataMember(Order = 6)]
    public bool IsGroupMessage { get; set; }

    [DataMember(Order = 7)]
    public string MessageType { get; set; } = string.Empty;

    [DataMember(Order = 8)]
    public string Content { get; set; } = string.Empty;

    [DataMember(Order = 9)]
    public DateTime SendTime { get; set; }

    [DataMember(Order = 10)]
    public string Status { get; set; } = string.Empty;

    [DataMember(Order = 11)]
    public FileAttachmentDto? File { get; set; }
}

[DataContract]
public class SystemNoticeDto
{
    public SystemNoticeDto()
    {
    }

    public SystemNoticeDto(string message, DateTime time)
    {
        Message = message;
        Time = time;
    }

    [DataMember(Order = 1)]
    public string Message { get; set; } = string.Empty;

    [DataMember(Order = 2)]
    public DateTime Time { get; set; }
}

