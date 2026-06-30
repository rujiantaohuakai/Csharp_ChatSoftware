using ChatSoftware.Client.Networking;

namespace ChatSoftware.Client;

public partial class RegisterForm : Form
{
    private readonly string _host;
    private readonly int _port;

    public RegisterForm() : this("127.0.0.1", 9000)
    {
    }

    public RegisterForm(string host, int port)
    {
        _host = host;
        _port = port;
        InitializeComponent();
        _registerButton.Click += (_, _) => RunUiAsync(RegisterAsync);
    }

    private async Task RegisterAsync()
    {
        if (_passwordTextBox.Text != _confirmTextBox.Text)
        {
            throw new InvalidOperationException("两次输入的密码不一致。");
        }

        await using var client = new ChatClient();
        _statusLabel.Text = "正在连接服务器...";
        await client.ConnectAsync(_host, _port);
        _statusLabel.Text = "正在注册...";
        string result = await client.RegisterAsync(_accountTextBox.Text.Trim(), _passwordTextBox.Text, _nickNameTextBox.Text.Trim());
        MessageBox.Show(this, result, "注册成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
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
            MessageBox.Show(this, ex.Message, "注册失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }
}

