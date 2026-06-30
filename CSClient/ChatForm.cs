using System.Drawing.Drawing2D;
using ChatSoftware.Client.Networking;
using ChatSoftware.Shared.Protocol;

namespace ChatSoftware.Client;

public partial class ChatForm : Form
{
    private const int MessagePadding = 8;
    private const int PreviewSpacing = 6;
    private const int PreviewMaxWidth = 240;
    private const int PreviewMaxHeight = 180;
    private const int PreviewReservedHeight = PreviewMaxHeight;
    private const TextFormatFlags MessageTextFlags =
        TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl;

    private static readonly HashSet<string> ImageFileTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "bmp",
        "gif",
        "jpeg",
        "jpg",
        "png",
        "tif",
        "tiff"
    };

    private readonly ChatClient _client;
    private readonly int _targetId;
    private readonly bool _isGroup;

    public ChatForm()
    {
        _client = new ChatClient();
        InitializeComponent();
        WireUiEvents();
    }

    public ChatForm(ChatClient client, int targetId, bool isGroup, string targetName)
    {
        _client = client;
        _targetId = targetId;
        _isGroup = isGroup;
        InitializeComponent();
        WireUiEvents();
        _chatTitleLabel.Text = targetName;
        Text = $"{(isGroup ? "群聊" : "私聊")} - {targetName}";
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (_targetId > 0)
        {
            await RunUiAsyncCore(LoadHistoryAsync);
        }
    }

    private void WireUiEvents()
    {
        _messagesList.DoubleClick += (_, _) => RunUiAsync(HandleSelectedAttachmentDoubleClickAsync);
        _messagesList.MeasureItem += (_, e) => MeasureMessageItem(e);
        _messagesList.DrawItem += (_, e) => DrawMessageItem(e);
        _messagesList.Resize += (_, _) => _messagesList.Invalidate();
        _sendButton.Click += (_, _) => RunUiAsync(SendTextAsync);
        _emojiButton.Click += (_, _) => RunUiAsync(SendEmojiAsync);
        _fileButton.Click += (_, _) => RunUiAsync(SendFileAsync);
    }

    public bool Handles(ChatMessageDto message)
    {
        if (_isGroup)
        {
            return message.IsGroupMessage && message.TargetId == _targetId;
        }

        return !message.IsGroupMessage &&
               (message.SenderId == _targetId || message.TargetId == _targetId);
    }

    public void ReceiveMessage(ChatMessageDto message)
    {
        if (!Handles(message))
        {
            return;
        }

        AddMessage(message);
        _statusLabel.Text = $"收到 {message.SenderName} 的新消息";
    }

    private async Task LoadHistoryAsync()
    {
        ClearMessages();
        IReadOnlyList<ChatMessageDto> history = await _client.GetHistoryAsync(_targetId, _isGroup, 100);
        foreach (ChatMessageDto message in history)
        {
            AddMessage(message);
        }

        _statusLabel.Text = "历史记录已加载";
    }

    private async Task SendTextAsync()
    {
        string content = _inputTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(content))
        {
            return;
        }

        ChatMessageDto message = await _client.SendMessageAsync(_targetId, _isGroup, "Text", content, null);
        AddMessage(message);
        _inputTextBox.Clear();
        _statusLabel.Text = "文本消息已发送";
    }

    private async Task SendFileAsync()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "所有文件|*.*",
            Multiselect = false,
            Title = "选择要发送的文件"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        FileInfo fileInfo = new(dialog.FileName);
        await SendAttachmentAsync(fileInfo.FullName, null, null);
        bool isImage = IsImageFileType(fileInfo.Extension.TrimStart('.'));
        _statusLabel.Text = $"{(isImage ? "图片" : "文件")}已发送";
    }

    private async Task SendEmojiAsync()
    {
        using var picker = new EmojiPickerForm(GetEmojiDirectory());
        if (picker.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(picker.SelectedEmojiPath))
        {
            return;
        }

        await SendAttachmentAsync(picker.SelectedEmojiPath, "Emoji", "表情");
        _statusLabel.Text = "表情已发送";
    }

    private async Task<byte[]> SendAttachmentAsync(string filePath, string? messageTypeOverride, string? labelOverride)
    {
        FileInfo fileInfo = new(filePath);
        byte[] bytes = await File.ReadAllBytesAsync(filePath);
        string fileType = fileInfo.Extension.TrimStart('.').ToLowerInvariant();
        bool isImage = IsImageFileType(fileType);
        string messageType = messageTypeOverride ?? (isImage ? "Image" : "File");
        string label = labelOverride ?? (isImage ? "图片" : "文件");
        var upload = new FileUploadDto(
            fileInfo.Name,
            fileType,
            fileInfo.Length,
            Convert.ToBase64String(bytes));

        ChatMessageDto message = await _client.SendMessageAsync(
            _targetId,
            _isGroup,
            messageType,
            IsEmojiMessageType(messageType) ? "[表情]" : $"{label}: {fileInfo.Name}",
            upload);
        AddMessage(message, isImage ? bytes : null);
        return bytes;
    }

    private async Task HandleSelectedAttachmentDoubleClickAsync()
    {
        if (_messagesList.SelectedItem is not MessageListItem item || item.Message.File is null)
        {
            return;
        }

        if (IsEmojiMessage(item.Message))
        {
            await SaveEmojiToCollectionAsync(item.Message.File.FileRecordId);
            return;
        }

        await DownloadSelectedFileAsync(item.Message.File.FileRecordId);
    }

    private async Task SaveEmojiToCollectionAsync(int fileRecordId)
    {
        DownloadFileResponse file = await _client.DownloadFileAsync(fileRecordId);
        byte[] bytes = Convert.FromBase64String(file.Base64Content);
        if (!TryCreatePreviewImage(bytes, out Image? previewImage) || previewImage is null)
        {
            MessageBox.Show(this, "该文件不是有效的表情图片。", "保存表情失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        previewImage.Dispose();
        string emojiDirectory = GetEmojiDirectory();
        Directory.CreateDirectory(emojiDirectory);
        string emojiPath = GetUniqueFilePath(emojiDirectory, file.FileName);
        await File.WriteAllBytesAsync(emojiPath, bytes);
        _statusLabel.Text = $"表情已保存到表情列表：{Path.GetFileName(emojiPath)}";
    }

    private async Task DownloadSelectedFileAsync(int fileRecordId)
    {
        DownloadFileResponse file = await _client.DownloadFileAsync(fileRecordId);
        using var dialog = new SaveFileDialog
        {
            FileName = file.FileName,
            Filter = "所有文件|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        byte[] bytes = Convert.FromBase64String(file.Base64Content);
        await File.WriteAllBytesAsync(dialog.FileName, bytes);
        _statusLabel.Text = $"文件已保存：{dialog.FileName}";
    }

    private void AddMessage(ChatMessageDto message, byte[]? localFileBytes = null)
    {
        var item = new MessageListItem(message, FormatMessage(message));
        if (IsImageMessage(message))
        {
            item.PreviewStatus = "图片预览加载中...";
            if (localFileBytes is not null)
            {
                if (TryCreatePreviewImage(localFileBytes, out Image? previewImage) && previewImage is not null)
                {
                    item.SetPreviewImage(previewImage);
                }
                else
                {
                    item.PreviewStatus = GetImagePreviewFailureText(message);
                }
            }
        }

        _messagesList.Items.Add(item);
        _messagesList.TopIndex = Math.Max(0, _messagesList.Items.Count - 1);

        if (IsImageMessage(message) && item.PreviewImage is null && localFileBytes is null)
        {
            _ = LoadImagePreviewAsync(item);
        }
    }

    private string FormatMessage(ChatMessageDto message)
    {
        string sender = message.SenderId == _client.CurrentUserId ? "我" : message.SenderName;
        if (IsEmojiMessage(message))
        {
            return $"{message.SendTime:HH:mm:ss} {sender}: [表情] 双击加入表情列表";
        }

        string fileSuffix = message.File is null
            ? string.Empty
            : $" [文件: {message.File.FileName}, {message.File.FileSize} bytes, 双击下载]";
        return $"{message.SendTime:HH:mm:ss} {sender} ({message.MessageType}): {message.Content}{fileSuffix}";
    }

    private async Task LoadImagePreviewAsync(MessageListItem item)
    {
        if (item.Message.File is null)
        {
            return;
        }

        try
        {
            DownloadFileResponse file = await _client.DownloadFileAsync(item.Message.File.FileRecordId);
            if (item.IsDisposed)
            {
                return;
            }

            byte[] bytes = Convert.FromBase64String(file.Base64Content);
            item.PreviewStatus = TryCreatePreviewImage(bytes, out Image? previewImage)
                ? null
                : GetImagePreviewFailureText(item.Message);

            if (previewImage is not null)
            {
                item.SetPreviewImage(previewImage);
            }
        }
        catch
        {
            item.PreviewStatus = IsEmojiMessage(item.Message) ? "表情预览加载失败" : "图片预览加载失败，双击可下载";
        }
        finally
        {
            RefreshMessageItem(item);
        }
    }

    private void MeasureMessageItem(MeasureItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= _messagesList.Items.Count ||
            _messagesList.Items[e.Index] is not MessageListItem item)
        {
            e.ItemHeight = _messagesList.ItemHeight;
            return;
        }

        int contentWidth = GetMessageContentWidth();
        Size textSize = MeasureMessageText(e.Graphics, item.Text, contentWidth);
        int height = MessagePadding + textSize.Height + MessagePadding;

        if (IsImageMessage(item.Message))
        {
            height += PreviewSpacing;
            height += PreviewReservedHeight;
            height += MessagePadding;
        }

        e.ItemHeight = Math.Max(40, height);
        e.ItemWidth = _messagesList.ClientSize.Width;
    }

    private void DrawMessageItem(DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= _messagesList.Items.Count ||
            _messagesList.Items[e.Index] is not MessageListItem item)
        {
            return;
        }

        e.DrawBackground();
        Color textColor = (e.State & DrawItemState.Selected) == DrawItemState.Selected
            ? SystemColors.HighlightText
            : _messagesList.ForeColor;

        int contentWidth = GetMessageContentWidth();
        int x = e.Bounds.Left + MessagePadding;
        int y = e.Bounds.Top + MessagePadding;
        Size textSize = MeasureMessageText(e.Graphics, item.Text, contentWidth);
        var textBounds = new Rectangle(x, y, contentWidth, textSize.Height);
        TextRenderer.DrawText(e.Graphics, item.Text, _messagesList.Font, textBounds, textColor, MessageTextFlags);

        if (IsImageMessage(item.Message))
        {
            y = textBounds.Bottom + PreviewSpacing;
            if (item.PreviewImage is not null)
            {
                Size previewSize = GetPreviewSize(item.PreviewImage.Size, contentWidth);
                var imageBounds = new Rectangle(x, y, previewSize.Width, previewSize.Height);
                if (previewSize == item.PreviewImage.Size)
                {
                    e.Graphics.DrawImageUnscaled(item.PreviewImage, imageBounds.Location);
                }
                else
                {
                    InterpolationMode oldMode = e.Graphics.InterpolationMode;
                    e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                    e.Graphics.DrawImage(item.PreviewImage, imageBounds);
                    e.Graphics.InterpolationMode = oldMode;
                }

                ControlPaint.DrawBorder(e.Graphics, imageBounds, SystemColors.ControlDark, ButtonBorderStyle.Solid);
            }
            else
            {
                string status = item.PreviewStatus ?? "图片预览加载中...";
                var statusBounds = new Rectangle(x, y, Math.Min(PreviewMaxWidth, contentWidth), PreviewReservedHeight);
                ControlPaint.DrawBorder(e.Graphics, statusBounds, SystemColors.ControlDark, ButtonBorderStyle.Dashed);
                TextRenderer.DrawText(e.Graphics, status, _messagesList.Font, statusBounds, textColor, MessageTextFlags);
            }
        }

        e.DrawFocusRectangle();
    }

    private void RefreshMessageItem(MessageListItem item)
    {
        if (IsDisposed || !IsHandleCreated || item.IsDisposed)
        {
            return;
        }

        int index = _messagesList.Items.IndexOf(item);
        if (index < 0)
        {
            return;
        }

        _messagesList.Invalidate(_messagesList.GetItemRectangle(index));
    }

    private void ClearMessages()
    {
        DisposeMessageItems();
        _messagesList.Items.Clear();
    }

    private void DisposeMessageItems()
    {
        if (_messagesList is null)
        {
            return;
        }

        foreach (MessageListItem item in _messagesList.Items.OfType<MessageListItem>().ToList())
        {
            item.Dispose();
        }
    }

    private int GetMessageContentWidth()
    {
        return Math.Max(120, _messagesList.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - MessagePadding * 2);
    }

    private Size MeasureMessageText(Graphics graphics, string text, int width)
    {
        return TextRenderer.MeasureText(graphics, text, _messagesList.Font, new Size(width, int.MaxValue), MessageTextFlags);
    }

    private static Size GetPreviewSize(Size originalSize, int availableWidth)
    {
        if (originalSize.Width <= 0 || originalSize.Height <= 0)
        {
            return new Size(1, 1);
        }

        int maxWidth = Math.Max(1, Math.Min(PreviewMaxWidth, availableWidth));
        int maxHeight = PreviewMaxHeight;
        double scale = Math.Min((double)maxWidth / originalSize.Width, (double)maxHeight / originalSize.Height);
        scale = Math.Min(1d, scale);

        return new Size(
            Math.Max(1, (int)Math.Round(originalSize.Width * scale)),
            Math.Max(1, (int)Math.Round(originalSize.Height * scale)));
    }

    private static bool TryCreatePreviewImage(byte[] bytes, out Image? previewImage)
    {
        previewImage = null;
        try
        {
            using var stream = new MemoryStream(bytes);
            using Image sourceImage = Image.FromStream(stream);
            previewImage = CreatePreviewBitmap(sourceImage);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static Bitmap CreatePreviewBitmap(Image sourceImage)
    {
        Size previewSize = GetPreviewSize(sourceImage.Size, PreviewMaxWidth);
        var preview = new Bitmap(previewSize.Width, previewSize.Height);
        using Graphics graphics = Graphics.FromImage(preview);
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.SmoothingMode = SmoothingMode.HighQuality;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        graphics.DrawImage(sourceImage, new Rectangle(Point.Empty, previewSize));
        return preview;
    }

    private static bool IsImageMessage(ChatMessageDto message)
    {
        if (message.File is null)
        {
            return false;
        }

        return string.Equals(message.MessageType, "Image", StringComparison.OrdinalIgnoreCase) ||
               IsImageFileType(message.File.FileType) ||
               IsImageFileType(Path.GetExtension(message.File.FileName).TrimStart('.'));
    }

    private static bool IsEmojiMessage(ChatMessageDto message)
    {
        return message.File is not null && IsEmojiMessageType(message.MessageType);
    }

    private static bool IsEmojiMessageType(string messageType)
    {
        return string.Equals(messageType, "Emoji", StringComparison.OrdinalIgnoreCase);
    }

    private static string GetImagePreviewFailureText(ChatMessageDto message)
    {
        return IsEmojiMessage(message) ? "无法显示表情预览" : "无法显示图片预览，双击可下载";
    }

    private static bool IsImageFileType(string fileType)
    {
        return ImageFileTypes.Contains(fileType.TrimStart('.'));
    }

    private static string GetEmojiDirectory()
    {
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ChatSoftware",
            "Emojis");
    }

    private static string GetUniqueFilePath(string directory, string fileName)
    {
        string safeFileName = Path.GetFileName(fileName);
        if (string.IsNullOrWhiteSpace(safeFileName))
        {
            safeFileName = $"emoji_{DateTime.Now:yyyyMMddHHmmss}.png";
        }

        string extension = Path.GetExtension(safeFileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = ".png";
        }

        string baseName = Path.GetFileNameWithoutExtension(safeFileName);
        string destinationPath = Path.Combine(directory, $"{baseName}{extension}");
        int suffix = 1;
        while (File.Exists(destinationPath))
        {
            destinationPath = Path.Combine(directory, $"{baseName}_{suffix}{extension}");
            suffix++;
        }

        return destinationPath;
    }

    private class BufferedListBox : ListBox
    {
        public BufferedListBox()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }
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
            MessageBox.Show(this, ex.Message, "操作失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }
}

