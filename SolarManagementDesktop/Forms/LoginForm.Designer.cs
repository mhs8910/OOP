using System.Drawing;
using System.Windows.Forms;

namespace SolarManagement
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel brandPanel;
        private Label brandTitleLabel;
        private Label brandSubtitleLabel;
        private Label brandHintLabel;
        private Panel accentBar;
        private Panel rightPanel;
        private Label signInHeadingLabel;
        private Label signInSubLabel;
        private Label usernameLabel;
        private TextBox usernameBox;
        private Label passwordLabel;
        private TextBox passwordBox;
        private Label errorLabel;
        private Button signInButton;
        private Button signUpButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.brandPanel = new Panel();
            this.accentBar = new Panel();
            this.brandTitleLabel = new Label();
            this.brandSubtitleLabel = new Label();
            this.brandHintLabel = new Label();
            this.rightPanel = new Panel();
            this.signInHeadingLabel = new Label();
            this.signInSubLabel = new Label();
            this.usernameLabel = new Label();
            this.usernameBox = new TextBox();
            this.passwordLabel = new Label();
            this.passwordBox = new TextBox();
            this.errorLabel = new Label();
            this.signInButton = new Button();
            this.signUpButton = new Button();

            this.brandPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.SuspendLayout();

            // brandPanel
            this.brandPanel.BackColor = Color.FromArgb(27, 42, 74);
            this.brandPanel.Dock = DockStyle.Left;
            this.brandPanel.Location = new Point(0, 0);
            this.brandPanel.Name = "brandPanel";
            this.brandPanel.Size = new Size(320, 461);
            this.brandPanel.TabIndex = 0;
            this.brandPanel.Controls.Add(this.brandHintLabel);
            this.brandPanel.Controls.Add(this.brandSubtitleLabel);
            this.brandPanel.Controls.Add(this.accentBar);
            this.brandPanel.Controls.Add(this.brandTitleLabel);

            // brandTitleLabel
            this.brandTitleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.brandTitleLabel.ForeColor = Color.White;
            this.brandTitleLabel.Location = new Point(28, 118);
            this.brandTitleLabel.Name = "brandTitleLabel";
            this.brandTitleLabel.Size = new Size(264, 102);
            this.brandTitleLabel.Text = "SOLAR BUSINESS\r\nMANAGEMENT\r\nSYSTEM";

            // accentBar
            this.accentBar.BackColor = Color.FromArgb(230, 126, 34);
            this.accentBar.Location = new Point(30, 232);
            this.accentBar.Name = "accentBar";
            this.accentBar.Size = new Size(64, 4);

            // brandSubtitleLabel
            this.brandSubtitleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.brandSubtitleLabel.ForeColor = Color.FromArgb(217, 226, 236);
            this.brandSubtitleLabel.Location = new Point(28, 250);
            this.brandSubtitleLabel.Name = "brandSubtitleLabel";
            this.brandSubtitleLabel.Size = new Size(264, 52);
            this.brandSubtitleLabel.Text = "Admin & Customer Desktop Portal\r\nInventory, Customers, Orders & Estimator";

            // brandHintLabel
            this.brandHintLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.brandHintLabel.ForeColor = Color.FromArgb(148, 163, 184);
            this.brandHintLabel.Location = new Point(28, 416);
            this.brandHintLabel.Name = "brandHintLabel";
            this.brandHintLabel.Size = new Size(264, 24);
            this.brandHintLabel.Text = "Default Admin: admin / 123";

            // rightPanel
            this.rightPanel.BackColor = Color.White;
            this.rightPanel.Dock = DockStyle.Fill;
            this.rightPanel.Location = new Point(320, 0);
            this.rightPanel.Name = "rightPanel";
            this.rightPanel.Size = new Size(464, 461);
            this.rightPanel.TabIndex = 1;
            this.rightPanel.Controls.Add(this.signUpButton);
            this.rightPanel.Controls.Add(this.signInButton);
            this.rightPanel.Controls.Add(this.errorLabel);
            this.rightPanel.Controls.Add(this.passwordBox);
            this.rightPanel.Controls.Add(this.passwordLabel);
            this.rightPanel.Controls.Add(this.usernameBox);
            this.rightPanel.Controls.Add(this.usernameLabel);
            this.rightPanel.Controls.Add(this.signInSubLabel);
            this.rightPanel.Controls.Add(this.signInHeadingLabel);

            // signInHeadingLabel
            this.signInHeadingLabel.AutoSize = true;
            this.signInHeadingLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.signInHeadingLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.signInHeadingLabel.Location = new Point(52, 52);
            this.signInHeadingLabel.Name = "signInHeadingLabel";
            this.signInHeadingLabel.Text = "Sign In";

            // signInSubLabel
            this.signInSubLabel.AutoSize = true;
            this.signInSubLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.signInSubLabel.ForeColor = Color.FromArgb(100, 116, 139);
            this.signInSubLabel.Location = new Point(55, 92);
            this.signInSubLabel.Name = "signInSubLabel";
            this.signInSubLabel.Text = "Enter your credentials to access your portal.";

            // usernameLabel
            this.usernameLabel.AutoSize = true;
            this.usernameLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.usernameLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.usernameLabel.Location = new Point(55, 136);
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.Text = "Username";

            // usernameBox
            this.usernameBox.BorderStyle = BorderStyle.FixedSingle;
            this.usernameBox.Font = new Font("Segoe UI", 10.5F);
            this.usernameBox.Location = new Point(55, 160);
            this.usernameBox.Name = "usernameBox";
            this.usernameBox.PlaceholderText = "Enter username";
            this.usernameBox.Size = new Size(354, 28);
            this.usernameBox.TabIndex = 0;
            this.usernameBox.KeyUp += new KeyEventHandler(this.usernameBox_KeyUp);

            // passwordLabel
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.passwordLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.passwordLabel.Location = new Point(55, 206);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Text = "Password";

            // passwordBox
            this.passwordBox.BorderStyle = BorderStyle.FixedSingle;
            this.passwordBox.Font = new Font("Segoe UI", 10.5F);
            this.passwordBox.Location = new Point(55, 230);
            this.passwordBox.Name = "passwordBox";
            this.passwordBox.PlaceholderText = "Enter password";
            this.passwordBox.Size = new Size(354, 28);
            this.passwordBox.TabIndex = 1;
            this.passwordBox.UseSystemPasswordChar = true;
            this.passwordBox.KeyUp += new KeyEventHandler(this.passwordBox_KeyUp);

            // errorLabel
            this.errorLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.errorLabel.ForeColor = Color.FromArgb(220, 38, 38);
            this.errorLabel.Location = new Point(55, 268);
            this.errorLabel.Name = "errorLabel";
            this.errorLabel.Size = new Size(354, 34);
            this.errorLabel.Text = "";

            // signInButton
            this.signInButton.BackColor = Color.FromArgb(230, 126, 34);
            this.signInButton.FlatAppearance.BorderSize = 0;
            this.signInButton.FlatStyle = FlatStyle.Flat;
            this.signInButton.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.signInButton.ForeColor = Color.White;
            this.signInButton.Location = new Point(55, 312);
            this.signInButton.Name = "signInButton";
            this.signInButton.Size = new Size(354, 42);
            this.signInButton.TabIndex = 2;
            this.signInButton.Text = "Sign In";
            this.signInButton.UseVisualStyleBackColor = false;
            this.signInButton.Click += new System.EventHandler(this.signInButton_Click);

            // signUpButton
            this.signUpButton.BackColor = Color.White;
            this.signUpButton.FlatAppearance.BorderColor = Color.FromArgb(217, 226, 236);
            this.signUpButton.FlatAppearance.BorderSize = 1;
            this.signUpButton.FlatStyle = FlatStyle.Flat;
            this.signUpButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.signUpButton.ForeColor = Color.FromArgb(27, 42, 74);
            this.signUpButton.Location = new Point(55, 368);
            this.signUpButton.Name = "signUpButton";
            this.signUpButton.Size = new Size(354, 38);
            this.signUpButton.TabIndex = 3;
            this.signUpButton.Text = "Don't have an account? Sign Up";
            this.signUpButton.UseVisualStyleBackColor = false;
            this.signUpButton.Click += new System.EventHandler(this.signUpButton_Click);

            // LoginForm
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(784, 461);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.brandPanel);
            this.Font = new Font("Segoe UI", 9.5F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Solar Business Management System - Sign In";

            this.brandPanel.ResumeLayout(false);
            this.rightPanel.ResumeLayout(false);
            this.rightPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
