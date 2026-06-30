using ChatSoftware.Shared.Protocol;

namespace ChatSoftware.Client;

internal class FriendListItem
{
    public FriendListItem(FriendDto friend)
    {
        Friend = friend;
    }

    public FriendDto Friend { get; }

    public override string ToString()
    {
        return $"{Friend.NickName} ({Friend.Account}) {(Friend.IsOnline ? "在线" : "离线")}";
    }
}

internal class UserListItem
{
    public UserListItem(UserSummary user)
    {
        User = user;
    }

    public UserSummary User { get; }

    public override string ToString()
    {
        return $"{User.NickName} ({User.Account}) {(User.IsOnline ? "在线" : "离线")}";
    }
}

internal class GroupListItem
{
    public GroupListItem(GroupDto group)
    {
        Group = group;
    }

    public GroupDto Group { get; }

    public override string ToString()
    {
        return $"{Group.GroupName} [{Group.Members.Count}人]";
    }
}

internal class FriendRequestListItem
{
    public FriendRequestListItem(FriendRequestDto request)
    {
        Request = request;
    }

    public FriendRequestDto Request { get; }

    public override string ToString()
    {
        return $"{Request.SenderName} 于 {Request.RequestTime:MM-dd HH:mm} 请求添加好友";
    }
}

internal class MessageListItem : IDisposable
{
    public MessageListItem(ChatMessageDto message, string text)
    {
        Message = message;
        Text = text;
    }

    public ChatMessageDto Message { get; }

    public string Text { get; }

    public Image? PreviewImage { get; private set; }

    public string? PreviewStatus { get; set; }

    public bool IsDisposed { get; private set; }

    public void SetPreviewImage(Image image)
    {
        PreviewImage?.Dispose();
        PreviewImage = image;
        PreviewStatus = null;
    }

    public override string ToString()
    {
        return Text;
    }

    public void Dispose()
    {
        IsDisposed = true;
        PreviewImage?.Dispose();
        PreviewImage = null;
    }
}

