using System.Drawing;
using System.Windows.Forms;

namespace ChatSoftware.Client;

partial class EmojiPickerForm
{
    private System.ComponentModel.IContainer components = null!;
    private FlowLayoutPanel _emojiPanel = null!;
    private Button _addButton = null!;
    private Button _deleteButton = null!;
    private Label _emptyLabel = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        _addButton = new Button();
        _deleteButton = new Button();
        _emojiPanel = new FlowLayoutPanel();
        _emptyLabel = new Label();
        SuspendLayout();
        // 
        // _addButton
        // 
        _addButton.Location = new Point(12, 10);
        _addButton.Name = "_addButton";
        _addButton.Size = new Size(96, 30);
        _addButton.TabIndex = 0;
        _addButton.Text = "添加表情";
        _addButton.UseVisualStyleBackColor = true;
        // 
        // _deleteButton
        // 
        _deleteButton.Location = new Point(116, 10);
        _deleteButton.Name = "_deleteButton";
        _deleteButton.Size = new Size(96, 30);
        _deleteButton.TabIndex = 1;
        _deleteButton.Text = "删除表情";
        _deleteButton.UseVisualStyleBackColor = true;
        // 
        // _emojiPanel
        // 
        _emojiPanel.AutoScroll = true;
        _emojiPanel.Location = new Point(0, 48);
        _emojiPanel.Name = "_emojiPanel";
        _emojiPanel.Padding = new Padding(8);
        _emojiPanel.Size = new Size(380, 272);
        _emojiPanel.TabIndex = 2;
        // 
        // _emptyLabel
        // 
        _emptyLabel.AutoSize = false;
        _emptyLabel.ForeColor = SystemColors.GrayText;
        _emptyLabel.Location = new Point(8, 8);
        _emptyLabel.Margin = new Padding(8);
        _emptyLabel.Name = "_emptyLabel";
        _emptyLabel.Size = new Size(300, 36);
        _emptyLabel.TabIndex = 0;
        _emptyLabel.Text = "暂无表情";
        _emptyLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // EmojiPickerForm
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(380, 320);
        Controls.Add(_emojiPanel);
        Controls.Add(_deleteButton);
        Controls.Add(_addButton);
        FormBorderStyle = FormBorderStyle.FixedToolWindow;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "EmojiPickerForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "表情";
        ResumeLayout(false);
    }
}
