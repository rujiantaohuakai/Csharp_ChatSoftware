using System.Drawing;
using System.Windows.Forms;

namespace ChatSoftware.Client;

partial class SelectUserForm
{
    private System.ComponentModel.IContainer components = null!;
    private ListBox _usersList = null!;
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
        _usersList = new ListBox();
        _okButton = new Button();
        _cancelButton = new Button();
        SuspendLayout();
        // 
        // _usersList
        // 
        _usersList.FormattingEnabled = true;
        _usersList.HorizontalScrollbar = true;
        _usersList.ItemHeight = 20;
        _usersList.Location = new Point(16, 16);
        _usersList.Name = "_usersList";
        _usersList.Size = new Size(308, 344);
        _usersList.TabIndex = 0;
        // 
        // _okButton
        // 
        _okButton.DialogResult = DialogResult.OK;
        _okButton.Location = new Point(168, 382);
        _okButton.Name = "_okButton";
        _okButton.Size = new Size(75, 29);
        _okButton.TabIndex = 1;
        _okButton.Text = "确定";
        _okButton.UseVisualStyleBackColor = true;
        // 
        // _cancelButton
        // 
        _cancelButton.DialogResult = DialogResult.Cancel;
        _cancelButton.Location = new Point(249, 382);
        _cancelButton.Name = "_cancelButton";
        _cancelButton.Size = new Size(75, 29);
        _cancelButton.TabIndex = 2;
        _cancelButton.Text = "取消";
        _cancelButton.UseVisualStyleBackColor = true;
        // 
        // SelectUserForm
        // 
        AcceptButton = _okButton;
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = _cancelButton;
        ClientSize = new Size(340, 430);
        Controls.Add(_cancelButton);
        Controls.Add(_okButton);
        Controls.Add(_usersList);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SelectUserForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "选择用户";
        ResumeLayout(false);
    }
}
