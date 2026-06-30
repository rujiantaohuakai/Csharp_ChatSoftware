using System.Drawing;
using System.Windows.Forms;

namespace ChatSoftware.Client;

partial class RegisterForm
{
    private System.ComponentModel.IContainer components = null!;
    private TextBox _accountTextBox = null!;
    private TextBox _passwordTextBox = null!;
    private TextBox _confirmTextBox = null!;
    private TextBox _nickNameTextBox = null!;
    private Button _registerButton = null!;
    private Label _statusLabel = null!;
    private Label _accountLabel = null!;
    private Label _passwordLabel = null!;
    private Label _confirmLabel = null!;
    private Label _nickNameLabel = null!;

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
        _accountLabel = new Label();
        _accountTextBox = new TextBox();
        _passwordLabel = new Label();
        _passwordTextBox = new TextBox();
        _confirmLabel = new Label();
        _confirmTextBox = new TextBox();
        _nickNameLabel = new Label();
        _nickNameTextBox = new TextBox();
        _registerButton = new Button();
        _statusLabel = new Label();
        SuspendLayout();
        // 
        // _accountLabel
        // 
        _accountLabel.Location = new Point(22, 24);
        _accountLabel.Name = "_accountLabel";
        _accountLabel.Size = new Size(65, 23);
        _accountLabel.TabIndex = 0;
        _accountLabel.Text = "账号";
        _accountLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _accountTextBox
        // 
        _accountTextBox.Location = new Point(89, 23);
        _accountTextBox.Name = "_accountTextBox";
        _accountTextBox.Size = new Size(190, 23);
        _accountTextBox.TabIndex = 1;
        // 
        // _passwordLabel
        // 
        _passwordLabel.Location = new Point(22, 64);
        _passwordLabel.Name = "_passwordLabel";
        _passwordLabel.Size = new Size(65, 23);
        _passwordLabel.TabIndex = 2;
        _passwordLabel.Text = "密码";
        _passwordLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _passwordTextBox
        // 
        _passwordTextBox.Location = new Point(89, 63);
        _passwordTextBox.Name = "_passwordTextBox";
        _passwordTextBox.Size = new Size(190, 23);
        _passwordTextBox.TabIndex = 3;
        _passwordTextBox.UseSystemPasswordChar = true;
        // 
        // _confirmLabel
        // 
        _confirmLabel.Location = new Point(22, 104);
        _confirmLabel.Name = "_confirmLabel";
        _confirmLabel.Size = new Size(65, 23);
        _confirmLabel.TabIndex = 4;
        _confirmLabel.Text = "确认密码";
        _confirmLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _confirmTextBox
        // 
        _confirmTextBox.Location = new Point(89, 103);
        _confirmTextBox.Name = "_confirmTextBox";
        _confirmTextBox.Size = new Size(190, 23);
        _confirmTextBox.TabIndex = 5;
        _confirmTextBox.UseSystemPasswordChar = true;
        // 
        // _nickNameLabel
        // 
        _nickNameLabel.Location = new Point(22, 144);
        _nickNameLabel.Name = "_nickNameLabel";
        _nickNameLabel.Size = new Size(65, 23);
        _nickNameLabel.TabIndex = 6;
        _nickNameLabel.Text = "昵称";
        _nickNameLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _nickNameTextBox
        // 
        _nickNameTextBox.Location = new Point(89, 143);
        _nickNameTextBox.Name = "_nickNameTextBox";
        _nickNameTextBox.Size = new Size(190, 23);
        _nickNameTextBox.TabIndex = 7;
        // 
        // _registerButton
        // 
        _registerButton.Location = new Point(22, 190);
        _registerButton.Name = "_registerButton";
        _registerButton.Size = new Size(257, 30);
        _registerButton.TabIndex = 8;
        _registerButton.Text = "注册";
        _registerButton.UseVisualStyleBackColor = true;
        // 
        // _statusLabel
        // 
        _statusLabel.Location = new Point(22, 228);
        _statusLabel.Name = "_statusLabel";
        _statusLabel.Size = new Size(257, 23);
        _statusLabel.TabIndex = 9;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // RegisterForm
        // 
        AcceptButton = _registerButton;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(303, 268);
        Controls.Add(_statusLabel);
        Controls.Add(_registerButton);
        Controls.Add(_nickNameTextBox);
        Controls.Add(_nickNameLabel);
        Controls.Add(_confirmTextBox);
        Controls.Add(_confirmLabel);
        Controls.Add(_passwordTextBox);
        Controls.Add(_passwordLabel);
        Controls.Add(_accountTextBox);
        Controls.Add(_accountLabel);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Margin = new Padding(2, 3, 2, 3);
        MaximizeBox = false;
        Name = "RegisterForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "注册账号";
        ResumeLayout(false);
        PerformLayout();
    }
}
