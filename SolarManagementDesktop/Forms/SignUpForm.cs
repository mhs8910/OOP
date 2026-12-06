using System;
using System.Windows.Forms;

namespace SolarManagement
{
    public partial class SignUpForm : Form
    {
        private readonly AuthService _authService;

        public SignUpForm()
        {
            InitializeComponent();
            _authService = new AuthService();

            Theme.StyleButton(createAccountButton, Theme.Amber);
            Theme.StyleButton(cancelButton, Theme.Slate);
        }

        private void createAccountButton_Click(object sender, EventArgs e)
        {
            try
            {
                string fullName = fullNameBox.Text.Trim();
                string phone = phoneBox.Text.Trim();
                string email = emailBox.Text.Trim();
                string username = usernameBox.Text.Trim();
                string password = passwordBox.Text;

                if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(phone) ||
                    string.IsNullOrEmpty(email) || string.IsNullOrEmpty(username) ||
                    string.IsNullOrEmpty(password))
                {
                    errorLabel.Text = "All fields are required.";
                    return;
                }

                if (Validator.HasSeparator(fullName) || Validator.HasSeparator(phone) ||
                    Validator.HasSeparator(email) || Validator.HasSeparator(username) ||
                    Validator.HasSeparator(password))
                {
                    errorLabel.Text = "Fields cannot contain the '|' symbol.";
                    return;
                }

                User newUser = new User(fullName, phone, email, username, password, "");
                string error = _authService.SignUp(newUser);

                if (error == "")
                {
                    MessageBox.Show(
                        "Account created successfully! You can now sign in.",
                        "Account Created",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    errorLabel.Text = error;
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                errorLabel.Text = "Unable to create account right now. Check log file for details.";
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
