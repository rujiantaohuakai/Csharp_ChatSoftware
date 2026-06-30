using ChatSoftware.Client.Networking;
using ChatSoftware.Shared.Protocol;

namespace ChatSoftware.Client;

public partial class LoginForm : Form
{
    private ChatClient? _client;

    public LoginForm()
    {
        InitializeComponent();
        _loginButton.Click += (_, _) => RunUiAsync(LoginAsync);
        _registerLink.LinkClicked += (_, _) => OpenRegisterForm();
    }

    private void OpenRegisterForm()
    {
        using var form = new RegisterForm(_hostTextBox.Text.Trim(), (int)_portBox.Value);
        form.ShowDialog(this);
    }

    private async Task LoginAsync()
    {
        _statusLabel.Text = "正在连接服务器...";
        _client = new ChatClient();
        await _client.ConnectAsync(_hostTextBox.Text.Trim(), (int)_portBox.Value);

        _statusLabel.Text = "正在登录...";
        LoginResponse login = await _client.LoginAsync(_accountTextBox.Text.Trim(), _passwordTextBox.Text);

        var mainForm = new MainForm(_client, login);
        mainForm.FormClosed += (_, _) => Close();
        Hide();
        mainForm.Show();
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
            if (_client is not null)
            {
                await _client.DisposeAsync();
                _client = null;
            }

            _statusLabel.Text = ex.Message;
            MessageBox.Show(this, ex.Message, "登录失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }
}

