using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace ChatSoftware.Client;

internal partial class EmojiPickerForm : Form
{
    private const int EmojiButtonSize = 72;
    private const int EmojiThumbSize = 56;

    private static readonly HashSet<string> SupportedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        ".bmp",
        ".gif",
        ".jpeg",
        ".jpg",
        ".png",
        ".tif",
        ".tiff"
    };

    private readonly string _emojiDirectory;
    private bool _deleteMode;

    public EmojiPickerForm() : this(GetDefaultEmojiDirectory())
    {
    }

    public EmojiPickerForm(string emojiDirectory)
    {
        _emojiDirectory = emojiDirectory;
        InitializeComponent();
        WireUiEvents();

        if (!IsInDesigner())
        {
            LoadEmojiButtons();
        }
    }

    public string? SelectedEmojiPath { get; private set; }

    private void WireUiEvents()
    {
        _addButton.Click += AddButtonClick;
        _deleteButton.Click += DeleteButtonClick;
    }

    private void AddButtonClick(object? sender, EventArgs e)
    {
        AddEmojiImages();
    }

    private void DeleteButtonClick(object? sender, EventArgs e)
    {
        SetDeleteMode(!_deleteMode);
    }

    private void LoadEmojiButtons()
    {
        ClearEmojiButtons();
        Directory.CreateDirectory(_emojiDirectory);

        List<string> emojiFiles = Directory.EnumerateFiles(_emojiDirectory)
            .Where(IsSupportedImagePath)
            .OrderBy(Path.GetFileName)
            .ToList();

        if (emojiFiles.Count == 0)
        {
            SetDeleteMode(false);
            _deleteButton.Enabled = false;
            _emojiPanel.Controls.Add(_emptyLabel);
            return;
        }

        _deleteButton.Enabled = true;

        foreach (string emojiPath in emojiFiles)
        {
            Image? thumbnail = TryCreateThumbnail(emojiPath);
            if (thumbnail is null)
            {
                continue;
            }

            var button = new Button
            {
                Image = thumbnail,
                ImageAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(4),
                Size = new Size(EmojiButtonSize, EmojiButtonSize),
                Tag = emojiPath,
                UseVisualStyleBackColor = true
            };
            button.Click += EmojiButtonClick;

            _emojiPanel.Controls.Add(button);
        }

        if (_emojiPanel.Controls.Count == 0)
        {
            SetDeleteMode(false);
            _deleteButton.Enabled = false;
            _emojiPanel.Controls.Add(_emptyLabel);
        }
    }

    private void EmojiButtonClick(object? sender, EventArgs e)
    {
        if (sender is not Button { Tag: string emojiPath })
        {
            return;
        }

        if (_deleteMode)
        {
            DeleteEmojiImage(emojiPath);
            return;
        }

        SelectedEmojiPath = emojiPath;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void AddEmojiImages()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "图片文件|*.png;*.jpg;*.jpeg;*.gif;*.bmp;*.tif;*.tiff|所有文件|*.*",
            Multiselect = true,
            Title = "添加表情图片"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        Directory.CreateDirectory(_emojiDirectory);
        foreach (string sourcePath in dialog.FileNames.Where(IsSupportedImagePath))
        {
            string destinationPath = GetUniqueEmojiPath(sourcePath);
            File.Copy(sourcePath, destinationPath);
        }

        LoadEmojiButtons();
    }

    private void DeleteEmojiImage(string emojiPath)
    {
        DialogResult result = MessageBox.Show(
            this,
            "确定删除这个表情吗？",
            "删除表情",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Question);
        if (result != DialogResult.OK)
        {
            return;
        }

        try
        {
            File.Delete(emojiPath);
            LoadEmojiButtons();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "删除表情失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void SetDeleteMode(bool enabled)
    {
        _deleteMode = enabled;
        _deleteButton.Text = enabled ? "取消删除" : "删除表情";
        _deleteButton.UseVisualStyleBackColor = !enabled;
        _deleteButton.BackColor = enabled ? Color.MistyRose : SystemColors.Control;
        Cursor = enabled ? Cursors.Hand : Cursors.Default;
    }

    private string GetUniqueEmojiPath(string sourcePath)
    {
        string extension = Path.GetExtension(sourcePath).ToLowerInvariant();
        string baseName = Path.GetFileNameWithoutExtension(sourcePath);
        string destinationPath = Path.Combine(_emojiDirectory, $"{baseName}{extension}");
        int suffix = 1;
        while (File.Exists(destinationPath))
        {
            destinationPath = Path.Combine(_emojiDirectory, $"{baseName}_{suffix}{extension}");
            suffix++;
        }

        return destinationPath;
    }

    private void ClearEmojiButtons()
    {
        foreach (Control control in _emojiPanel.Controls)
        {
            if (control is Button button)
            {
                button.Click -= EmojiButtonClick;
                button.Image?.Dispose();
                button.Image = null;
            }
        }

        _emojiPanel.Controls.Clear();
    }

    private static bool IsSupportedImagePath(string path)
    {
        return SupportedExtensions.Contains(Path.GetExtension(path));
    }

    private static Image? TryCreateThumbnail(string path)
    {
        try
        {
            byte[] bytes = File.ReadAllBytes(path);
            using var stream = new MemoryStream(bytes);
            using Image sourceImage = Image.FromStream(stream);
            Size imageSize = GetScaledSize(sourceImage.Size, EmojiThumbSize, EmojiThumbSize);
            var thumbnail = new Bitmap(EmojiThumbSize, EmojiThumbSize, PixelFormat.Format32bppArgb);
            using Graphics graphics = Graphics.FromImage(thumbnail);
            graphics.Clear(Color.Transparent);
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.SmoothingMode = SmoothingMode.HighQuality;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var imageBounds = new Rectangle(
                (EmojiThumbSize - imageSize.Width) / 2,
                (EmojiThumbSize - imageSize.Height) / 2,
                imageSize.Width,
                imageSize.Height);
            graphics.DrawImage(sourceImage, imageBounds);
            return thumbnail;
        }
        catch
        {
            return null;
        }
    }

    private static Size GetScaledSize(Size originalSize, int maxWidth, int maxHeight)
    {
        if (originalSize.Width <= 0 || originalSize.Height <= 0)
        {
            return new Size(1, 1);
        }

        double scale = Math.Min((double)maxWidth / originalSize.Width, (double)maxHeight / originalSize.Height);
        scale = Math.Min(1d, scale);
        return new Size(
            Math.Max(1, (int)Math.Round(originalSize.Width * scale)),
            Math.Max(1, (int)Math.Round(originalSize.Height * scale)));
    }

    private static string GetDefaultEmojiDirectory()
    {
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ChatSoftware",
            "Emojis");
    }

    private static bool IsInDesigner()
    {
        return LicenseManager.UsageMode == LicenseUsageMode.Designtime;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ClearEmojiButtons();
            components?.Dispose();
        }

        base.Dispose(disposing);
    }
}
