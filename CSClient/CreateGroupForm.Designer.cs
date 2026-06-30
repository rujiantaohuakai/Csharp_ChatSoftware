using System.Drawing;
using System.Windows.Forms;

namespace ChatSoftware.Client;

partial class CreateGroupForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label _nameLabel = null!;
    private TextBox _nameTextBox = null!;
    private CheckedListBox _membersList = null!;
    private Button _okButton = null!;
    private Button _cancelButton = null!;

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
        _nameLabel = new Label();
        _nameTextBox = new TextBox();
        _membersList = new CheckedListBox();
        _okButton = new Button();
        _cancelButton = new Button();
        SuspendLayout();
        // 
        // _nameLabel
        // 
        _nameLabel.Location = new Point(14, 14);
        _nameLabel.Name = "_nameLabel";
        _nameLabel.Size = new Size(250, 20);
        _nameLabel.TabIndex = 0;
        _nameLabel.Text = "群聊名称";
        // 
        // _nameTextBox
        // 
        _nameTextBox.Location = new Point(14, 37);
        _nameTextBox.Name = "_nameTextBox";
        _nameTextBox.Size = new Size(250, 23);
        _nameTextBox.TabIndex = 1;
        // 
        // _membersList
        // 
        _membersList.CheckOnClick = true;
        _membersList.FormattingEnabled = true;
        _membersList.Location = new Point(14, 72);
        _membersList.Name = "_membersList";
        _membersList.Size = new Size(250, 244);
        _membersList.TabIndex = 2;
        // 
        // _okButton
        // 
        _okButton.DialogResult = DialogResult.OK;
        _okButton.Location = new Point(142, 331);
        _okButton.Name = "_okButton";
        _okButton.Size = new Size(58, 26);
        _okButton.TabIndex = 3;
        _okButton.Text = "创建";
        _okButton.UseVisualStyleBackColor = true;
        // 
        // _cancelButton
        // 
        _cancelButton.DialogResult = DialogResult.Cancel;
        _cancelButton.Location = new Point(206, 331);
        _cancelButton.Name = "_cancelButton";
        _cancelButton.Size = new Size(58, 26);
        _cancelButton.TabIndex = 4;
        _cancelButton.Text = "取消";
        _cancelButton.UseVisualStyleBackColor = true;
        // 
        // CreateGroupForm
        // 
        AcceptButton = _okButton;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = _cancelButton;
        ClientSize = new Size(280, 374);
        Controls.Add(_cancelButton);
        Controls.Add(_okButton);
        Controls.Add(_membersList);
        Controls.Add(_nameTextBox);
        Controls.Add(_nameLabel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Margin = new Padding(2, 3, 2, 3);
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CreateGroupForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "创建群聊";
        ResumeLayout(false);
        PerformLayout();
    }
}
