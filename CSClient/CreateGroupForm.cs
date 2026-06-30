using ChatSoftware.Shared.Protocol;

namespace ChatSoftware.Client;

public partial class CreateGroupForm : Form
{
    public CreateGroupForm()
    {
        InitializeComponent();
    }

    public CreateGroupForm(IReadOnlyList<FriendDto> friends)
    {
        InitializeComponent();
        LoadFriends(friends);
    }

    public string GroupName => _nameTextBox.Text.Trim();

    public IReadOnlyList<int> MemberUserIds => _membersList.CheckedItems
        .OfType<FriendListItem>()
        .Select(x => x.Friend.UserId)
        .ToList();

    private void LoadFriends(IReadOnlyList<FriendDto> friends)
    {
        _membersList.Items.Clear();
        foreach (FriendDto friend in friends)
        {
            _membersList.Items.Add(new FriendListItem(friend));
        }
    }
}

