using System.Drawing;
using System.Windows.Forms;

namespace ChatSoftware.Client;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label _profileLabel = null!;
    private TabControl _tabs = null!;
    private TabPage _friendsPage = null!;
    private TabPage _onlinePage = null!;
    private TabPage _groupsPage = null!;
    private TabPage _requestsPage = null!;
    private ListBox _friendsList = null!;
    private ListBox _onlineList = null!;
    private ListBox _groupsList = null!;
    private ListBox _requestsList = null!;
    private Button _openFriendButton = null!;
    private Button _addFriendButton = null!;
    private Button _openGroupButton = null!;
    private Button _createGroupButton = null!;
    private Button _inviteMemberButton = null!;
    private Button _acceptRequestButton = null!;
    private Button _rejectRequestButton = null!;
    private Button _refreshRequestsButton = null!;
    private StatusStrip _statusStrip = null!;
    private ToolStripStatusLabel _statusLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _profileLabel = new Label();
        _tabs = new TabControl();
        _friendsPage = new TabPage();
        _friendsList = new ListBox();
        _openFriendButton = new Button();
        _onlinePage = new TabPage();
        _onlineList = new ListBox();
        _addFriendButton = new Button();
        _groupsPage = new TabPage();
        _groupsList = new ListBox();
        _openGroupButton = new Button();
        _createGroupButton = new Button();
        _inviteMemberButton = new Button();
        _requestsPage = new TabPage();
        _requestsList = new ListBox();
        _acceptRequestButton = new Button();
        _rejectRequestButton = new Button();
        _refreshRequestsButton = new Button();
        _statusStrip = new StatusStrip();
        _statusLabel = new ToolStripStatusLabel();
        _tabs.SuspendLayout();
        _friendsPage.SuspendLayout();
        _onlinePage.SuspendLayout();
        _groupsPage.SuspendLayout();
        _requestsPage.SuspendLayout();
        _statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // _profileLabel
        // 
        _profileLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _profileLabel.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
        _profileLabel.Location = new Point(0, 0);
        _profileLabel.Name = "_profileLabel";
        _profileLabel.Padding = new Padding(12, 0, 0, 0);
        _profileLabel.Size = new Size(327, 60);
        _profileLabel.TabIndex = 0;
        _profileLabel.Text = "未登录用户";
        _profileLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _tabs
        // 
        _tabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _tabs.Controls.Add(_friendsPage);
        _tabs.Controls.Add(_onlinePage);
        _tabs.Controls.Add(_groupsPage);
        _tabs.Controls.Add(_requestsPage);
        _tabs.Location = new Point(8, 64);
        _tabs.Name = "_tabs";
        _tabs.SelectedIndex = 0;
        _tabs.Size = new Size(311, 500);
        _tabs.TabIndex = 1;
        // 
        // _friendsPage
        // 
        _friendsPage.Controls.Add(_openFriendButton);
        _friendsPage.Controls.Add(_friendsList);
        _friendsPage.Location = new Point(4, 26);
        _friendsPage.Name = "_friendsPage";
        _friendsPage.Padding = new Padding(8);
        _friendsPage.Size = new Size(303, 470);
        _friendsPage.TabIndex = 0;
        _friendsPage.Text = "好友";
        _friendsPage.UseVisualStyleBackColor = true;
        // 
        // _friendsList
        // 
        _friendsList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _friendsList.HorizontalScrollbar = true;
        _friendsList.ItemHeight = 17;
        _friendsList.Location = new Point(8, 8);
        _friendsList.Name = "_friendsList";
        _friendsList.Size = new Size(287, 412);
        _friendsList.TabIndex = 0;
        // 
        // _openFriendButton
        // 
        _openFriendButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _openFriendButton.Location = new Point(8, 429);
        _openFriendButton.Name = "_openFriendButton";
        _openFriendButton.Size = new Size(287, 31);
        _openFriendButton.TabIndex = 1;
        _openFriendButton.Text = "打开聊天";
        _openFriendButton.UseVisualStyleBackColor = true;
        // 
        // _onlinePage
        // 
        _onlinePage.Controls.Add(_addFriendButton);
        _onlinePage.Controls.Add(_onlineList);
        _onlinePage.Location = new Point(4, 26);
        _onlinePage.Name = "_onlinePage";
        _onlinePage.Padding = new Padding(8);
        _onlinePage.Size = new Size(303, 470);
        _onlinePage.TabIndex = 1;
        _onlinePage.Text = "在线";
        _onlinePage.UseVisualStyleBackColor = true;
        // 
        // _onlineList
        // 
        _onlineList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _onlineList.HorizontalScrollbar = true;
        _onlineList.ItemHeight = 17;
        _onlineList.Location = new Point(8, 8);
        _onlineList.Name = "_onlineList";
        _onlineList.Size = new Size(287, 412);
        _onlineList.TabIndex = 0;
        // 
        // _addFriendButton
        // 
        _addFriendButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _addFriendButton.Location = new Point(8, 429);
        _addFriendButton.Name = "_addFriendButton";
        _addFriendButton.Size = new Size(287, 31);
        _addFriendButton.TabIndex = 1;
        _addFriendButton.Text = "添加为好友";
        _addFriendButton.UseVisualStyleBackColor = true;
        // 
        // _groupsPage
        // 
        _groupsPage.Controls.Add(_inviteMemberButton);
        _groupsPage.Controls.Add(_createGroupButton);
        _groupsPage.Controls.Add(_openGroupButton);
        _groupsPage.Controls.Add(_groupsList);
        _groupsPage.Location = new Point(4, 26);
        _groupsPage.Name = "_groupsPage";
        _groupsPage.Padding = new Padding(8);
        _groupsPage.Size = new Size(303, 470);
        _groupsPage.TabIndex = 2;
        _groupsPage.Text = "群聊";
        _groupsPage.UseVisualStyleBackColor = true;
        // 
        // _groupsList
        // 
        _groupsList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _groupsList.HorizontalScrollbar = true;
        _groupsList.ItemHeight = 17;
        _groupsList.Location = new Point(8, 8);
        _groupsList.Name = "_groupsList";
        _groupsList.Size = new Size(287, 412);
        _groupsList.TabIndex = 0;
        // 
        // _openGroupButton
        // 
        _openGroupButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        _openGroupButton.Location = new Point(8, 429);
        _openGroupButton.Name = "_openGroupButton";
        _openGroupButton.Size = new Size(80, 31);
        _openGroupButton.TabIndex = 1;
        _openGroupButton.Text = "打开群聊";
        _openGroupButton.UseVisualStyleBackColor = true;
        // 
        // _createGroupButton
        // 
        _createGroupButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        _createGroupButton.Location = new Point(94, 429);
        _createGroupButton.Name = "_createGroupButton";
        _createGroupButton.Size = new Size(80, 31);
        _createGroupButton.TabIndex = 2;
        _createGroupButton.Text = "创建群聊";
        _createGroupButton.UseVisualStyleBackColor = true;
        // 
        // _inviteMemberButton
        // 
        _inviteMemberButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        _inviteMemberButton.Location = new Point(180, 429);
        _inviteMemberButton.Name = "_inviteMemberButton";
        _inviteMemberButton.Size = new Size(80, 31);
        _inviteMemberButton.TabIndex = 3;
        _inviteMemberButton.Text = "邀请成员";
        _inviteMemberButton.UseVisualStyleBackColor = true;
        // 
        // _requestsPage
        // 
        _requestsPage.Controls.Add(_refreshRequestsButton);
        _requestsPage.Controls.Add(_rejectRequestButton);
        _requestsPage.Controls.Add(_acceptRequestButton);
        _requestsPage.Controls.Add(_requestsList);
        _requestsPage.Location = new Point(4, 26);
        _requestsPage.Name = "_requestsPage";
        _requestsPage.Padding = new Padding(8);
        _requestsPage.Size = new Size(303, 470);
        _requestsPage.TabIndex = 3;
        _requestsPage.Text = "申请";
        _requestsPage.UseVisualStyleBackColor = true;
        // 
        // _requestsList
        // 
        _requestsList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _requestsList.HorizontalScrollbar = true;
        _requestsList.ItemHeight = 17;
        _requestsList.Location = new Point(8, 8);
        _requestsList.Name = "_requestsList";
        _requestsList.Size = new Size(287, 412);
        _requestsList.TabIndex = 0;
        // 
        // _acceptRequestButton
        // 
        _acceptRequestButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        _acceptRequestButton.Location = new Point(8, 429);
        _acceptRequestButton.Name = "_acceptRequestButton";
        _acceptRequestButton.Size = new Size(80, 31);
        _acceptRequestButton.TabIndex = 1;
        _acceptRequestButton.Text = "同意";
        _acceptRequestButton.UseVisualStyleBackColor = true;
        // 
        // _rejectRequestButton
        // 
        _rejectRequestButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        _rejectRequestButton.Location = new Point(94, 429);
        _rejectRequestButton.Name = "_rejectRequestButton";
        _rejectRequestButton.Size = new Size(80, 31);
        _rejectRequestButton.TabIndex = 2;
        _rejectRequestButton.Text = "拒绝";
        _rejectRequestButton.UseVisualStyleBackColor = true;
        // 
        // _refreshRequestsButton
        // 
        _refreshRequestsButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        _refreshRequestsButton.Location = new Point(180, 429);
        _refreshRequestsButton.Name = "_refreshRequestsButton";
        _refreshRequestsButton.Size = new Size(80, 31);
        _refreshRequestsButton.TabIndex = 3;
        _refreshRequestsButton.Text = "刷新";
        _refreshRequestsButton.UseVisualStyleBackColor = true;
        // 
        // _statusStrip
        // 
        _statusStrip.Dock = DockStyle.Bottom;
        _statusStrip.Items.AddRange(new ToolStripItem[] { _statusLabel });
        _statusStrip.Location = new Point(0, 573);
        _statusStrip.Name = "_statusStrip";
        _statusStrip.Padding = new Padding(1, 0, 11, 0);
        _statusStrip.Size = new Size(327, 22);
        _statusStrip.TabIndex = 2;
        _statusStrip.Text = "_statusStrip";
        // 
        // _statusLabel
        // 
        _statusLabel.Name = "_statusLabel";
        _statusLabel.Size = new Size(44, 17);
        _statusLabel.Text = "已登录";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(327, 595);
        Controls.Add(_statusStrip);
        Controls.Add(_tabs);
        Controls.Add(_profileLabel);
        Margin = new Padding(2, 3, 2, 3);
        MinimumSize = new Size(299, 533);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ChatSoftware 好友列表";
        _tabs.ResumeLayout(false);
        _friendsPage.ResumeLayout(false);
        _onlinePage.ResumeLayout(false);
        _groupsPage.ResumeLayout(false);
        _requestsPage.ResumeLayout(false);
        _statusStrip.ResumeLayout(false);
        _statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
