using System.Drawing;
using System.Windows.Forms;

namespace ChatSoftware.Client;

partial class ChatForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label _chatTitleLabel = null!;
    private ListBox _messagesList = null!;
    private TextBox _inputTextBox = null!;
    private Button _sendButton = null!;
    private Button _emojiButton = null!;
    private Button _fileButton = null!;
    private StatusStrip _statusStrip = null!;
    private ToolStripStatusLabel _statusLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            DisposeMessageItems();
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        _chatTitleLabel = new Label();
        _messagesList = new BufferedListBox();
        _inputTextBox = new TextBox();
        _sendButton = new Button();
        _emojiButton = new Button();
        _fileButton = new Button();
        _statusStrip = new StatusStrip();
        _statusLabel = new ToolStripStatusLabel();
        _statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // _chatTitleLabel
        // 
        _chatTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _chatTitleLabel.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
        _chatTitleLabel.Location = new Point(8, 0);
        _chatTitleLabel.Name = "_chatTitleLabel";
        _chatTitleLabel.Padding = new Padding(8, 0, 0, 0);
        _chatTitleLabel.Size = new Size(744, 44);
        _chatTitleLabel.TabIndex = 0;
        _chatTitleLabel.Text = "聊天窗口";
        _chatTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _messagesList
        // 
        _messagesList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _messagesList.DrawMode = DrawMode.OwnerDrawVariable;
        _messagesList.HorizontalScrollbar = false;
        _messagesList.IntegralHeight = false;
        _messagesList.ItemHeight = 40;
        _messagesList.Location = new Point(8, 47);
        _messagesList.Name = "_messagesList";
        _messagesList.Size = new Size(744, 372);
        _messagesList.TabIndex = 1;
        // 
        // _inputTextBox
        // 
        _inputTextBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _inputTextBox.Location = new Point(8, 428);
        _inputTextBox.Multiline = true;
        _inputTextBox.Name = "_inputTextBox";
        _inputTextBox.ScrollBars = ScrollBars.Vertical;
        _inputTextBox.Size = new Size(744, 56);
        _inputTextBox.TabIndex = 2;
        // 
        // _sendButton
        // 
        _sendButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        _sendButton.Location = new Point(676, 493);
        _sendButton.Name = "_sendButton";
        _sendButton.Size = new Size(76, 30);
        _sendButton.TabIndex = 3;
        _sendButton.Text = "发送";
        _sendButton.UseVisualStyleBackColor = true;
        // 
        // _emojiButton
        // 
        _emojiButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        _emojiButton.Location = new Point(594, 493);
        _emojiButton.Name = "_emojiButton";
        _emojiButton.Size = new Size(76, 30);
        _emojiButton.TabIndex = 4;
        _emojiButton.Text = "表情";
        _emojiButton.UseVisualStyleBackColor = true;
        // 
        // _fileButton
        // 
        _fileButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        _fileButton.Location = new Point(512, 493);
        _fileButton.Name = "_fileButton";
        _fileButton.Size = new Size(76, 30);
        _fileButton.TabIndex = 5;
        _fileButton.Text = "文件";
        _fileButton.UseVisualStyleBackColor = true;
        // 
        // _statusStrip
        // 
        _statusStrip.Dock = DockStyle.Bottom;
        _statusStrip.Items.AddRange(new ToolStripItem[] { _statusLabel });
        _statusStrip.Location = new Point(0, 534);
        _statusStrip.Name = "_statusStrip";
        _statusStrip.Size = new Size(760, 26);
        _statusStrip.TabIndex = 6;
        _statusStrip.Text = "_statusStrip";
        // 
        // _statusLabel
        // 
        _statusLabel.Name = "_statusLabel";
        _statusLabel.Size = new Size(39, 20);
        _statusLabel.Text = "就绪";
        // 
        // ChatForm
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 560);
        Controls.Add(_statusStrip);
        Controls.Add(_fileButton);
        Controls.Add(_emojiButton);
        Controls.Add(_sendButton);
        Controls.Add(_inputTextBox);
        Controls.Add(_messagesList);
        Controls.Add(_chatTitleLabel);
        MinimumSize = new Size(660, 520);
        Name = "ChatForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "聊天窗口";
        _statusStrip.ResumeLayout(false);
        _statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
