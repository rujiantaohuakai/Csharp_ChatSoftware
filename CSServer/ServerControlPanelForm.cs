using System.Net;
using System.ComponentModel;
using System.Windows.Forms;
using ChatSoftware.Server.Services;

namespace ChatSoftware.Server
{

public partial class ServerControlPanelForm : Form
{
    private ChatServer? _server;
    private CancellationTokenSource? _serverCts;
    private Task? _serverTask;

    public ServerControlPanelForm()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        _startButton.Click += (_, _) => StartServer();
        _stopButton.Click += (_, _) => StopServer();
        LoadIpv4Addresses();
    }

    private void LoadIpv4Addresses()
    {
        _ipComboBox.Items.Clear();
        _ipComboBox.Items.Add("0.0.0.0");
        _ipComboBox.Items.Add("127.0.0.1");

        foreach (IPAddress address in Dns.GetHostAddresses(Dns.GetHostName()).Where(x => x.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork))
        {
            string text = address.ToString();
            if (!_ipComboBox.Items.Contains(text))
            {
                _ipComboBox.Items.Add(text);
            }
        }

        _ipComboBox.SelectedIndex = 0;
    }

    private void StartServer()
    {
        if (_serverTask is { IsCompleted: false })
        {
            return;
        }

        if (!IPAddress.TryParse(_ipComboBox.Text, out IPAddress? address))
        {
            MessageBox.Show(this, "请选择有效的 IPv4 地址。", "启动失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string dataDir = ResolveDataDirectory();
        string databasePath = Path.Combine(dataDir, "Server.mdf");
        _server = new ChatServer(databasePath);
        _server.OnlineUsersChanged += users => BeginInvoke(new Action(() => UpdateOnlineUsers(users)));
        _server.LogWritten += message => BeginInvoke(new Action(() => AppendLog(message)));

        _serverCts = new CancellationTokenSource();
        _serverTask = Task.Run(async () =>
        {
            try
            {
                await _server.RunAsync(address, (int)_portBox.Value, _serverCts.Token);
            }
            catch (Exception ex)
            {
                BeginInvoke(new Action(() =>
                {
                    AppendLog($"[{DateTime.Now:HH:mm:ss}] Server error: {ex.Message}");
                    SetRunningState(false);
                }));
            }
        });

        SetRunningState(true);
        AppendLog($"[{DateTime.Now:HH:mm:ss}] Starting server...");
        AppendLog($"[{DateTime.Now:HH:mm:ss}] Database target: {_server.DatabaseDescription}");
    }

    private static string ResolveDataDirectory()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "CSServer.csproj")))
            {
                return Path.Combine(directory.FullName, "Data");
            }

            directory = directory.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "Data");
    }

    private void StopServer()
    {
        _serverCts?.Cancel();
        _server?.Stop();
        SetRunningState(false);
        UpdateOnlineUsers(new List<OnlineUserInfo>());
        AppendLog($"[{DateTime.Now:HH:mm:ss}] Stop requested.");
    }

    private void SetRunningState(bool running)
    {
        _ipComboBox.Enabled = !running;
        _portBox.Enabled = !running;
        _startButton.Enabled = !running;
        _stopButton.Enabled = running;
        _statusLabel.Text = running ? $"监听中：{_ipComboBox.Text}:{_portBox.Value}" : "未启动";
    }

    private void UpdateOnlineUsers(IReadOnlyList<OnlineUserInfo> users)
    {
        _onlineUsersView.BeginUpdate();
        _onlineUsersView.Items.Clear();
        foreach (OnlineUserInfo user in users)
        {
            var item = new ListViewItem(user.UserId.ToString());
            item.SubItems.Add(user.Account);
            item.SubItems.Add(user.NickName);
            item.SubItems.Add(user.RemoteEndPoint);
            _onlineUsersView.Items.Add(item);
        }

        _onlineUsersView.EndUpdate();
        _statusLabel.Text = _stopButton.Enabled
            ? $"监听中：{_ipComboBox.Text}:{_portBox.Value}，在线 {users.Count} 人"
            : "未启动";
    }

    private void AppendLog(string message)
    {
        _logTextBox.AppendText(message + Environment.NewLine);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        StopServer();
        base.OnFormClosing(e);
    }
}
}

