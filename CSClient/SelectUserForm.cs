using ChatSoftware.Shared.Protocol;

namespace ChatSoftware.Client;

public partial class SelectUserForm : Form
{
    public SelectUserForm()
    {
        InitializeComponent();
    }

    public SelectUserForm(IReadOnlyList<UserSummary> users, string title)
    {
        InitializeComponent();
        Text = title;
        LoadUsers(users);
    }

    public UserSummary? SelectedUser => (_usersList.SelectedItem as UserListItem)?.User;

    private void LoadUsers(IReadOnlyList<UserSummary> users)
    {
        _usersList.Items.Clear();
        foreach (UserSummary user in users.OrderByDescending(x => x.IsOnline).ThenBy(x => x.NickName))
        {
            _usersList.Items.Add(new UserListItem(user));
        }
    }
}

