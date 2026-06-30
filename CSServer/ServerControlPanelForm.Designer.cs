using System.Drawing;
using System.Windows.Forms;

namespace ChatSoftware.Server
{

partial class ServerControlPanelForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label _ipLabel = null!;
    private Label _portLabel = null!;
    private ComboBox _ipComboBox = null!;
    private NumericUpDown _portBox = null!;
    private Button _startButton = null!;
    private Button _stopButton = null!;
    private ListView _onlineUsersView = null!;
    private ColumnHeader _userIdColumn = null!;
    private ColumnHeader _accountColumn = null!;
    private ColumnHeader _nickNameColumn = null!;
    private ColumnHeader _remoteColumn = null!;
    private TextBox _logTextBox = null!;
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
        _ipLabel = new Label();
        _ipComboBox = new ComboBox();
        _portLabel = new Label();
        _portBox = new NumericUpDown();
        _startButton = new Button();
        _stopButton = new Button();
        _onlineUsersView = new ListView();
        _userIdColumn = new ColumnHeader();
        _accountColumn = new ColumnHeader();
        _nickNameColumn = new ColumnHeader();
        _remoteColumn = new ColumnHeader();
        _logTextBox = new TextBox();
        _statusStrip = new StatusStrip();
        _statusLabel = new ToolStripStatusLabel();
        ((System.ComponentModel.ISupportInitialize)_portBox).BeginInit();
        _statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // _ipLabel
        // 
        _ipLabel.Location = new Point(12, 18);
        _ipLabel.Name = "_ipLabel";
        _ipLabel.Size = new Size(66, 23);
        _ipLabel.TabIndex = 0;
        _ipLabel.Text = "IPv4 地址";
        _ipLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _ipComboBox
        // 
        _ipComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _ipComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _ipComboBox.FormattingEnabled = true;
        _ipComboBox.Location = new Point(80, 17);
        _ipComboBox.Name = "_ipComboBox";
        _ipComboBox.Size = new Size(292, 25);
        _ipComboBox.TabIndex = 1;
        // 
        // _portLabel
        // 
        _portLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _portLabel.Location = new Point(377, 18);
        _portLabel.Name = "_portLabel";
        _portLabel.Size = new Size(43, 23);
        _portLabel.TabIndex = 2;
        _portLabel.Text = "端口";
        _portLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // _portBox
        // 
        _portBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _portBox.Location = new Point(424, 17);
        _portBox.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        _portBox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _portBox.Name = "_portBox";
        _portBox.Size = new Size(74, 23);
        _portBox.TabIndex = 3;
        _portBox.Value = new decimal(new int[] { 9000, 0, 0, 0 });
        // 
        // _startButton
        // 
        _startButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _startButton.Location = new Point(504, 14);
        _startButton.Name = "_startButton";
        _startButton.Size = new Size(82, 28);
        _startButton.TabIndex = 4;
        _startButton.Text = "启动监听";
        _startButton.UseVisualStyleBackColor = true;
        // 
        // _stopButton
        // 
        _stopButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _stopButton.Enabled = false;
        _stopButton.Location = new Point(592, 14);
        _stopButton.Name = "_stopButton";
        _stopButton.Size = new Size(66, 28);
        _stopButton.TabIndex = 5;
        _stopButton.Text = "停止";
        _stopButton.UseVisualStyleBackColor = true;
        // 
        // _onlineUsersView
        // 
        _onlineUsersView.Columns.AddRange(new ColumnHeader[] { _userIdColumn, _accountColumn, _nickNameColumn, _remoteColumn });
        _onlineUsersView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _onlineUsersView.FullRowSelect = true;
        _onlineUsersView.Location = new Point(8, 60);
        _onlineUsersView.Name = "_onlineUsersView";
        _onlineUsersView.Size = new Size(653, 205);
        _onlineUsersView.TabIndex = 6;
        _onlineUsersView.UseCompatibleStateImageBehavior = false;
        _onlineUsersView.View = View.Details;
        // 
        // _userIdColumn
        // 
        _userIdColumn.Text = "用户ID";
        _userIdColumn.Width = 80;
        // 
        // _accountColumn
        // 
        _accountColumn.Text = "账号";
        _accountColumn.Width = 150;
        // 
        // _nickNameColumn
        // 
        _nickNameColumn.Text = "昵称";
        _nickNameColumn.Width = 150;
        // 
        // _remoteColumn
        // 
        _remoteColumn.Text = "远程地址";
        _remoteColumn.Width = 220;
        // 
        // _logTextBox
        // 
        _logTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _logTextBox.Location = new Point(8, 276);
        _logTextBox.Multiline = true;
        _logTextBox.Name = "_logTextBox";
        _logTextBox.ReadOnly = true;
        _logTextBox.ScrollBars = ScrollBars.Vertical;
        _logTextBox.Size = new Size(653, 221);
        _logTextBox.TabIndex = 7;
        // 
        // _statusStrip
        // 
        _statusStrip.Dock = DockStyle.Bottom;
        _statusStrip.Items.AddRange(new ToolStripItem[] { _statusLabel });
        _statusStrip.Location = new Point(0, 505);
        _statusStrip.Name = "_statusStrip";
        _statusStrip.Padding = new Padding(1, 0, 11, 0);
        _statusStrip.Size = new Size(669, 22);
        _statusStrip.TabIndex = 8;
        _statusStrip.Text = "_statusStrip";
        // 
        // _statusLabel
        // 
        _statusLabel.Name = "_statusLabel";
        _statusLabel.Size = new Size(44, 17);
        _statusLabel.Text = "未启动";
        // 
        // ServerControlPanelForm
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(669, 527);
        Controls.Add(_statusStrip);
        Controls.Add(_logTextBox);
        Controls.Add(_onlineUsersView);
        Controls.Add(_stopButton);
        Controls.Add(_startButton);
        Controls.Add(_portBox);
        Controls.Add(_portLabel);
        Controls.Add(_ipComboBox);
        Controls.Add(_ipLabel);
        Margin = new Padding(2, 3, 2, 3);
        MinimumSize = new Size(595, 482);
        Name = "ServerControlPanelForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ChatSoftware Server Control Panel";
        ((System.ComponentModel.ISupportInitialize)_portBox).EndInit();
        _statusStrip.ResumeLayout(false);
        _statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
}
