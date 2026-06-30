using ChatSoftware.Client.Networking;
using ChatSoftware.Shared.Protocol;

namespace ChatSoftware.Client;

public partial class MainForm : Form
{
    private readonly ChatClient _client;
    private readonly Dictionary<int, ChatForm> _privateChats = new Dictionary<int, ChatForm>();
    private readonly Dictionary<int, ChatForm> _groupChats = new Dictionary<int, ChatForm>();
    private AppSnapshot _snapshot;

    public MainForm()
    {
        _client = new ChatClient();
        _snapshot = new AppSnapshot(
            new List<UserSummary>(),
            new List<FriendDto>(),
            new List<GroupDto>(),
            new List<FriendRequestDto>());
        InitializeComponent();
        WireUiEvents();
        ApplySnapshot();
    }

    public MainForm(ChatClient client, LoginResponse login)
    {
        _client = client;
        _snapshot = login.Snapshot;
        InitializeComponent();
        WireUiEvents();
        WireClientEvents();
        _profileLabel.Text = $"{login.NickName} ({login.Account})";
        ApplySnapshot();
    }

    private void WireUiEvents()
    {
        _openFriendButton.Click += (_, _) => RunUiAsync(OpenSelectedFriendChatAsync);
        _friendsList.DoubleClick += (_, _) => RunUiAsync(OpenSelectedFriendChatAsync);
        _addFriendButton.Click += (_, _) => RunUiAsync(AddSelectedUserAsFriendAsync);
        _onlineList.DoubleClick += (_, _) => RunUiAsync(AddSelectedUserAsFriendAsync);
        _openGroupButton.Click += (_, _) => RunUiAsync(OpenSelectedGroupChatAsync);
        _groupsList.DoubleClick += (_, _) => RunUiAsync(OpenSelectedGroupChatAsync);
        _createGroupButton.Click += (_, _) => RunUiAsync(CreateGroupAsync);
        _inviteMemberButton.Click += (_, _) => RunUiAsync(InviteMemberAsync);
        _acceptRequestButton.Click += (_, _) => RunUiAsync(() => HandleFriendRequestAsync(true));
        _rejectRequestButton.Click += (_, _) => RunUiAsync(() => HandleFriendRequestAsync(false));
        _refreshRequestsButton.Click += (_, _) => RunUiAsync(RefreshSnapshotAsync);
    }

    private void WireClientEvents()
    {
        _client.MessageReceived += message => OnUiAsync(async () =>
        {
            ChatForm? form = FindOpenChat(message);
            if (form is not null)
            {
                form.ReceiveMessage(message);
            }
            else
            {
                _statusLabel.Text = $"收到 {message.SenderName} 的新消息";
            }

            await RefreshSnapshotAsync();
        });

        _client.FriendRequestReceived += request => OnUiAsync(async () =>
        {
            _statusLabel.Text = $"收到 {request.SenderName} 的好友申请";
            await RefreshSnapshotAsync();
        });

        _client.SnapshotChanged += notice => OnUiAsync(async () =>
        {
            _statusLabel.Text = notice.Message;
            await RefreshSnapshotAsync();
        });

        _client.Disconnected += () => _ = OnUiAsync(() =>
        {
            _statusLabel.Text = "连接已断开";
            return Task.CompletedTask;
        });
    }

    private ChatForm? FindOpenChat(ChatMessageDto message)
    {
        if (message.IsGroupMessage)
        {
            return _groupChats.TryGetValue(message.TargetId, out ChatForm? groupForm) ? groupForm : null;
        }

        int otherUserId = message.SenderId == _client.CurrentUserId ? message.TargetId : message.SenderId;
        return _privateChats.TryGetValue(otherUserId, out ChatForm? privateForm) ? privateForm : null;
    }

    private void ApplySnapshot()
    {
        FillList(_friendsList, _snapshot.Friends.Select(x => new FriendListItem(x)));
        FillList(_onlineList, _snapshot.Users.Where(x => x.IsOnline).Select(x => new UserListItem(x)));
        FillList(_groupsList, _snapshot.Groups.Select(x => new GroupListItem(x)));
        FillList(_requestsList, _snapshot.PendingFriendRequests.Select(x => new FriendRequestListItem(x)));
    }

    private static void FillList<T>(ListBox listBox, IEnumerable<T> items)
    {
        string? selectedText = listBox.SelectedItem?.ToString();
        listBox.BeginUpdate();
        listBox.Items.Clear();
        foreach (T item in items)
        {
            listBox.Items.Add(item!);
        }

        if (selectedText is not null)
        {
            for (int i = 0; i < listBox.Items.Count; i++)
            {
                if (listBox.Items[i]?.ToString() == selectedText)
                {
                    listBox.SelectedIndex = i;
                    break;
                }
            }
        }

        listBox.EndUpdate();
    }

    private async Task RefreshSnapshotAsync()
    {
        if (_client.CurrentUserId == 0)
        {
            return;
        }

        _snapshot = await _client.RefreshAsync();
        ApplySnapshot();
    }

    private Task OpenSelectedFriendChatAsync()
    {
        if (_friendsList.SelectedItem is not FriendListItem item)
        {
            MessageBox.Show(this, "请先选择一个好友。");
            return Task.CompletedTask;
        }

        OpenChat(item.Friend.UserId, false, item.Friend.NickName);
        return Task.CompletedTask;
    }

    private Task OpenSelectedGroupChatAsync()
    {
        if (_groupsList.SelectedItem is not GroupListItem item)
        {
            MessageBox.Show(this, "请先选择一个群聊。");
            return Task.CompletedTask;
        }

        OpenChat(item.Group.GroupId, true, item.Group.GroupName);
        return Task.CompletedTask;
    }

    private void OpenChat(int targetId, bool isGroup, string targetName)
    {
        Dictionary<int, ChatForm> map = isGroup ? _groupChats : _privateChats;
        if (map.TryGetValue(targetId, out ChatForm? existing))
        {
            existing.Activate();
            return;
        }

        var form = new ChatForm(_client, targetId, isGroup, targetName);
        form.FormClosed += (_, _) => map.Remove(targetId);
        map[targetId] = form;
        form.Show(this);
    }

    private async Task AddSelectedUserAsFriendAsync()
    {
        if (_onlineList.SelectedItem is not UserListItem item)
        {
            MessageBox.Show(this, "请先在在线列表中选择一个用户。");
            return;
        }

        string result = await _client.AddFriendAsync(item.User.UserId);
        _statusLabel.Text = result;
    }

    private async Task HandleFriendRequestAsync(bool accept)
    {
        if (_requestsList.SelectedItem is not FriendRequestListItem item)
        {
            MessageBox.Show(this, "请先选择一个好友申请。");
            return;
        }

        string result = await _client.HandleFriendRequestAsync(item.Request.RequestId, accept);
        _statusLabel.Text = result;
        await RefreshSnapshotAsync();
    }

    private async Task CreateGroupAsync()
    {
        using var form = new CreateGroupForm(_snapshot.Friends);
        if (form.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        GroupDto group = await _client.CreateGroupAsync(form.GroupName, form.MemberUserIds);
        _statusLabel.Text = $"已创建群聊：{group.GroupName}";
        await RefreshSnapshotAsync();
    }

    private async Task InviteMemberAsync()
    {
        if (_groupsList.SelectedItem is not GroupListItem groupItem)
        {
            MessageBox.Show(this, "请先选择一个群聊。");
            return;
        }

        List<UserSummary> friendUsers = _snapshot.Friends
            .Where(friend => !groupItem.Group.Members.Any(member => member.UserId == friend.UserId))
            .Select(friend => new UserSummary(friend.UserId, friend.Account, friend.NickName, friend.IsOnline))
            .ToList();

        if (friendUsers.Count == 0)
        {
            MessageBox.Show(this, "没有可以邀请的好友。");
            return;
        }

        using var form = new SelectUserForm(friendUsers, "邀请好友入群");
        if (form.ShowDialog(this) != DialogResult.OK || form.SelectedUser is null)
        {
            return;
        }

        string result = await _client.InviteGroupMemberAsync(groupItem.Group.GroupId, form.SelectedUser.UserId);
        _statusLabel.Text = result;
        await RefreshSnapshotAsync();
    }

    private void RunUiAsync(Func<Task> action)
    {
        _ = RunUiAsyncCore(action);
    }

    private async Task RunUiAsyncCore(Func<Task> action)
    {
        try
        {
            UseWaitCursor = true;
            await action();
        }
        catch (Exception ex)
        {
            _statusLabel.Text = ex.Message;
            MessageBox.Show(this, ex.Message, "操作失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private Task OnUiAsync(Func<Task> action)
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return Task.CompletedTask;
        }

        if (!InvokeRequired)
        {
            return action();
        }

        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        BeginInvoke(new Action(async () =>
        {
            try
            {
                await action();
                tcs.SetResult();
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        }));
        return tcs.Task;
    }

    protected override async void OnFormClosed(FormClosedEventArgs e)
    {
        foreach (ChatForm form in _privateChats.Values.Concat(_groupChats.Values).ToList())
        {
            form.Close();
        }

        await _client.DisposeAsync();
        base.OnFormClosed(e);
    }
}

