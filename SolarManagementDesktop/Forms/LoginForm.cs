using System;
using System.Windows.Forms;

namespace SolarManagement
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;
        private int _attempts;

        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthService();
            _attempts = 0;

            Theme.StyleButton(signInButton, Theme.Amber);
            signUpButton.Cursor = Cursors.Hand;
        }

        private void signInButton_Click(object sender, EventArgs e)
        {
            AttemptSignIn();
        }

        private void usernameBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                passwordBox.Focus();
            }
        }

        private void passwordBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AttemptSignIn();
            }
        }

        private void AttemptSignIn()
        {
            try
            {
                string username = usernameBox.Text.Trim();
                string password = passwordBox.Text;

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    errorLabel.Text = "Please enter both username and password.";
                    return;
                }

                if (Validator.HasSeparator(username) || Validator.HasSeparator(password))
                {
                    errorLabel.Text = "Input cannot contain the '|' character.";
                    return;
                }

                User user = _authService.SignIn(username, password);
                if (user != null)
                {
                    _attempts = 0;
                    errorLabel.Text = "";
                    passwordBox.Clear();
                    this.Hide();

                    Form nextForm = user.Role == "Admin"
                        ? (Form)new AdminMainForm(user, this)
                        : new CustomerPortalForm(user, this);

                    nextForm.Show();
                }
                else
                {
                    _attempts++;
                    int remaining = 3 - _attempts;
                    if (remaining <= 0)
                    {
                        MessageBox.Show(
                            "Too many failed sign-in attempts. The application will now close.",
                            "Access Locked",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        Application.Exit();
                        return;
                    }
                    errorLabel.Text = $"Invalid Username or Password! Attempts left: {remaining}";
                    passwordBox.SelectAll();
                    passwordBox.Focus();
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                errorLabel.Text = "An error occurred while signing in. Please try again.";
            }
        }

        private void signUpButton_Click(object sender, EventArgs e)
        {
            using (SignUpForm signUpForm = new SignUpForm())
            {
                signUpForm.ShowDialog(this);
            }
        }
    }
}
