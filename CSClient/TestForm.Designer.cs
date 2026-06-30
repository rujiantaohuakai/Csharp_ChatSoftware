using System.Drawing;
using System.Windows.Forms;

namespace ChatSoftware.Client;

partial class TestForm
{
    private System.ComponentModel.IContainer components = null!;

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
        _openOneLoginForm = new Button();
        SuspendLayout();
        // 
        // _openOneLoginForm
        // 
        _openOneLoginForm.Location = new Point(68, 52);
        _openOneLoginForm.Name = "_openOneLoginForm";
        _openOneLoginForm.Size = new Size(119, 43);
        _openOneLoginForm.TabIndex = 1;
        _openOneLoginForm.Text = "打开一个登录窗体";
        _openOneLoginForm.UseVisualStyleBackColor = true;
        // 
        // TestForm
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(268, 154);
        Controls.Add(_openOneLoginForm);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Margin = new Padding(2, 3, 2, 3);
        MaximizeBox = false;
        Name = "TestForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "本地测试";
        ResumeLayout(false);
    }
    private Button _openOneLoginForm;
}

