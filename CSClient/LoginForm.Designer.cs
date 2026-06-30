using System.Drawing;
using System.Windows.Forms;

namespace ChatSoftware.Client;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label _titleLabel = null!;
    private Label _serverLabel = null!;
    private Label _portLabel = null!;
    private Label _accountLabel = null!;
    private Label _passwordLabel = null!;
    private TextBox _hostTextBox = null!;
    private NumericUpDown _portBox = null!;
    private TextBox _accountTextBox = null!;
    private TextBox _passwordTextBox = null!;
    private Button _loginButton = null!;
    private LinkLabel _registerLink = null!;
    private Label _statusLabel = null!;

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
        _titleLabel = new System.Windows.Forms.Label();
        _serverLabel = new System.Windows.Forms.Label();
        _hostTextBox = new System.Windows.Forms.TextBox();
        _portLabel = new System.Windows.Forms.Label();
        _portBox = new System.Windows.Forms.NumericUpDown();
        _accountLabel = new System.Windows.Forms.Label();
        _accountTextBox = new System.Windows.Forms.TextBox();
        _passwordLabel = new System.Windows.Forms.Label();
        _passwordTextBox = new System.Windows.Forms.TextBox();
        _loginButton = new System.Windows.Forms.Button();
        _registerLink = new System.Windows.Forms.LinkLabel();
        _statusLabel = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)_portBox).BeginInit();
        this.SuspendLayout();
        // 
        // _titleLabel
        // 
        _titleLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Bold);
        _titleLabel.Location = new System.Drawing.Point(24, 18);
        _titleLabel.Name = "_titleLabel";
        _titleLabel.Size = new System.Drawing.Size(271, 40);
        _titleLabel.TabIndex = 0;
        _titleLabel.Text = "ChatSoftware";
        _titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // _serverLabel
        // 
        _serverLabel.Location = new System.Drawing.Point(24, 68);
        _serverLabel.Name = "_serverLabel";
        _serverLabel.Size = new System.Drawing.Size(50, 23);
        _serverLabel.TabIndex = 1;
        _serverLabel.Text = "服务器";
        _serverLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // _hostTextBox
        // 
        _hostTextBox.Location = new System.Drawing.Point(76, 66);
        _hostTextBox.Name = "_hostTextBox";
        _hostTextBox.Size = new System.Drawing.Size(111, 23);
        _hostTextBox.TabIndex = 2;
        _hostTextBox.Text = "127.0.0.1";
        // 
        // _portLabel
        // 
        _portLabel.Location = new System.Drawing.Point(193, 68);
        _portLabel.Name = "_portLabel";
        _portLabel.Size = new System.Drawing.Size(34, 23);
        _portLabel.TabIndex = 3;
        _portLabel.Text = "端口";
        _portLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // _portBox
        // 
        _portBox.Location = new System.Drawing.Point(231, 66);
        _portBox.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        _portBox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _portBox.Name = "_portBox";
        _portBox.Size = new System.Drawing.Size(64, 23);
        _portBox.TabIndex = 4;
        _portBox.Value = new decimal(new int[] { 9000, 0, 0, 0 });
        // 
        // _accountLabel
        // 
        _accountLabel.Location = new System.Drawing.Point(24, 107);
        _accountLabel.Name = "_accountLabel";
        _accountLabel.Size = new System.Drawing.Size(50, 23);
        _accountLabel.TabIndex = 5;
        _accountLabel.Text = "账号";
        _accountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // _accountTextBox
        // 
        _accountTextBox.Location = new System.Drawing.Point(76, 105);
        _accountTextBox.Name = "_accountTextBox";
        _accountTextBox.Size = new System.Drawing.Size(219, 23);
        _accountTextBox.TabIndex = 6;
        // 
        // _passwordLabel
        // 
        _passwordLabel.Location = new System.Drawing.Point(24, 146);
        _passwordLabel.Name = "_passwordLabel";
        _passwordLabel.Size = new System.Drawing.Size(50, 23);
        _passwordLabel.TabIndex = 7;
        _passwordLabel.Text = "密码";
        _passwordLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // _passwordTextBox
        // 
        _passwordTextBox.Location = new System.Drawing.Point(76, 144);
        _passwordTextBox.Name = "_passwordTextBox";
        _passwordTextBox.Size = new System.Drawing.Size(219, 23);
        _passwordTextBox.TabIndex = 8;
        _passwordTextBox.UseSystemPasswordChar = true;
        // 
        // _loginButton
        // 
        _loginButton.Location = new System.Drawing.Point(24, 188);
        _loginButton.Name = "_loginButton";
        _loginButton.Size = new System.Drawing.Size(271, 30);
        _loginButton.TabIndex = 9;
        _loginButton.Text = "登录";
        _loginButton.UseVisualStyleBackColor = true;
        // 
        // _registerLink
        // 
        _registerLink.Location = new System.Drawing.Point(24, 226);
        _registerLink.Name = "_registerLink";
        _registerLink.Size = new System.Drawing.Size(271, 24);
        _registerLink.TabIndex = 10;
        _registerLink.TabStop = true;
        _registerLink.Text = "还没有账号？点击注册";
        _registerLink.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // _statusLabel
        // 
        _statusLabel.Location = new System.Drawing.Point(24, 255);
        _statusLabel.Name = "_statusLabel";
        _statusLabel.Size = new System.Drawing.Size(271, 20);
        _statusLabel.TabIndex = 11;
        _statusLabel.Text = "请输入账号和密码";
        _statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // LoginForm
        // 
        this.AcceptButton = _loginButton;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(319, 292);
        this.Controls.Add(_statusLabel);
        this.Controls.Add(_registerLink);
        this.Controls.Add(_loginButton);
        this.Controls.Add(_passwordTextBox);
        this.Controls.Add(_passwordLabel);
        this.Controls.Add(_accountTextBox);
        this.Controls.Add(_accountLabel);
        this.Controls.Add(_portBox);
        this.Controls.Add(_portLabel);
        this.Controls.Add(_hostTextBox);
        this.Controls.Add(_serverLabel);
        this.Controls.Add(_titleLabel);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
        this.MaximizeBox = false;
        this.Name = "LoginForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "ChatSoftware 登录";
        ((System.ComponentModel.ISupportInitialize)_portBox).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
