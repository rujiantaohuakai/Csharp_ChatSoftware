namespace ChatSoftware.Client;

public partial class TestForm : Form
{
    public TestForm()
    {
        InitializeComponent();
        _openOneLoginForm.Click += (_, _) => OpenOneLoginForms();
    }

    private void OpenOneLoginForms()
    {
        var loginForm = new LoginForm
        {
            StartPosition = FormStartPosition.Manual,
            Location = new Point(Location.X + 200, Location.Y + 80)
        };
        loginForm.Show(this);
    }
}

