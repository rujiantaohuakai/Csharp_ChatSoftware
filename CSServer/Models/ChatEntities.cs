namespace ChatSoftware.Server.Models;

public class UserInfo
{
    public int UserId { get; set; }
    public string Account { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public string NickName { get; set; } = string.Empty;
    public string? AvatarPath { get; set; }
    public bool IsOnline { get; set; }
    public DateTime RegisterTime { get; set; } = DateTime.Now;
}

public class FriendRelation
{
    public int RelationId { get; set; }
    public int UserId { get; set; }
    public int FriendUserId { get; set; }
    public string Status { get; set; } = "Accepted";
    public DateTime AddTime { get; set; } = DateTime.Now;
}

public class FriendRequest
{
    public int RequestId { get; set; }
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime RequestTime { get; set; } = DateTime.Now;
}

public class GroupInfo
{
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int CreatorId { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.Now;
    public string Status { get; set; } = "Active";
}

public class GroupMember
{
    public int GroupMemberId { get; set; }
    public int GroupId { get; set; }
    public int UserId { get; set; }
    public string Role { get; set; } = "Member";
    public DateTime JoinTime { get; set; } = DateTime.Now;
}

public class ChatMessage
{
    public int MessageId { get; set; }
    public int SenderId { get; set; }
    public int TargetId { get; set; }
    public string MessageType { get; set; } = "Text";
    public string Content { get; set; } = string.Empty;
    public bool IsGroupMessage { get; set; }
    public DateTime SendTime { get; set; } = DateTime.Now;
    public string Status { get; set; } = "Sent";
}

public class FileRecord
{
    public int FileRecordId { get; set; }
    public int ChatMessageId { get; set; }
    public int SenderId { get; set; }
    public int TargetId { get; set; }
    public bool IsGroupMessage { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public DateTime SendTime { get; set; } = DateTime.Now;
}

public class OfflineMessage
{
    public int OfflineMessageId { get; set; }
    public int ReceiverId { get; set; }
    public int MessageId { get; set; }
    public bool IsPushed { get; set; }
    public DateTime SaveTime { get; set; } = DateTime.Now;
}

