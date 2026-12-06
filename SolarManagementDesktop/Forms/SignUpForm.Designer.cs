using System.Drawing;
using System.Windows.Forms;

namespace SolarManagement
{
    partial class SignUpForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel cardPanel;
        private Label headingLabel;
        private Label subHeadingLabel;
        private Label fullNameLabel;
        private TextBox fullNameBox;
        private Label phoneLabel;
        private TextBox phoneBox;
        private Label emailLabel;
        private TextBox emailBox;
        private Label usernameLabel;
        private TextBox usernameBox;
        private Label passwordLabel;
        private TextBox passwordBox;
        private Label errorLabel;
        private Button cancelButton;
        private Button createAccountButton;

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
            this.cardPanel = new Panel();
            this.headingLabel = new Label();
            this.subHeadingLabel = new Label();
            this.fullNameLabel = new Label();
            this.fullNameBox = new TextBox();
            this.phoneLabel = new Label();
            this.phoneBox = new TextBox();
            this.emailLabel = new Label();
            this.emailBox = new TextBox();
            this.usernameLabel = new Label();
            this.usernameBox = new TextBox();
            this.passwordLabel = new Label();
            this.passwordBox = new TextBox();
            this.errorLabel = new Label();
            this.cancelButton = new Button();
            this.createAccountButton = new Button();

            this.cardPanel.SuspendLayout();
            this.SuspendLayout();

            // cardPanel
            this.cardPanel.BackColor = Color.White;
            this.cardPanel.BorderStyle = BorderStyle.FixedSingle;
            this.cardPanel.Location = new Point(24, 20);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new Size(456, 500);
            this.cardPanel.TabIndex = 0;
            this.cardPanel.Controls.Add(this.createAccountButton);
            this.cardPanel.Controls.Add(this.cancelButton);
            this.cardPanel.Controls.Add(this.errorLabel);
            this.cardPanel.Controls.Add(this.passwordBox);
            this.cardPanel.Controls.Add(this.passwordLabel);
            this.cardPanel.Controls.Add(this.usernameBox);
            this.cardPanel.Controls.Add(this.usernameLabel);
            this.cardPanel.Controls.Add(this.emailBox);
            this.cardPanel.Controls.Add(this.emailLabel);
            this.cardPanel.Controls.Add(this.phoneBox);
            this.cardPanel.Controls.Add(this.phoneLabel);
            this.cardPanel.Controls.Add(this.fullNameBox);
            this.cardPanel.Controls.Add(this.fullNameLabel);
            this.cardPanel.Controls.Add(this.subHeadingLabel);
            this.cardPanel.Controls.Add(this.headingLabel);

            // headingLabel
            this.headingLabel.AutoSize = true;
            this.headingLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.headingLabel.ForeColor = Color.FromArgb(27, 42, 74);
            this.headingLabel.Location = new Point(28, 22);
            this.headingLabel.Name = "headingLabel";
            this.headingLabel.Text = "Create Customer Account";

            // subHeadingLabel
            this.subHeadingLabel.AutoSize = true;
            this.subHeadingLabel.Font = new Font("Segoe UI", 9F);
            this.subHeadingLabel.ForeColor = Color.FromArgb(100, 116, 139);
            this.subHeadingLabel.Location = new Point(30, 54);
            this.subHeadingLabel.Name = "subHeadingLabel";
            this.subHeadingLabel.Text = "Register to estimate solar prices and track your orders.";

            // fullNameLabel
            this.fullNameLabel.AutoSize = true;
            this.fullNameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.fullNameLabel.Location = new Point(30, 88);
            this.fullNameLabel.Name = "fullNameLabel";
            this.fullNameLabel.Text = "Full Name";

            // fullNameBox
            this.fullNameBox.BorderStyle = BorderStyle.FixedSingle;
            this.fullNameBox.Font = new Font("Segoe UI", 10F);
            this.fullNameBox.Location = new Point(30, 108);
            this.fullNameBox.Name = "fullNameBox";
            this.fullNameBox.PlaceholderText = "Enter customer full name";
            this.fullNameBox.Size = new Size(394, 27);
            this.fullNameBox.TabIndex = 0;

            // phoneLabel
            this.phoneLabel.AutoSize = true;
            this.phoneLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.phoneLabel.Location = new Point(30, 144);
            this.phoneLabel.Name = "phoneLabel";
            this.phoneLabel.Text = "Phone Number";

            // phoneBox
            this.phoneBox.BorderStyle = BorderStyle.FixedSingle;
            this.phoneBox.Font = new Font("Segoe UI", 10F);
            this.phoneBox.Location = new Point(30, 164);
            this.phoneBox.Name = "phoneBox";
            this.phoneBox.PlaceholderText = "11 digits e.g. 03001234567";
            this.phoneBox.Size = new Size(394, 27);
            this.phoneBox.TabIndex = 1;

            // emailLabel
            this.emailLabel.AutoSize = true;
            this.emailLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.emailLabel.Location = new Point(30, 200);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Text = "Email Address";

            // emailBox
            this.emailBox.BorderStyle = BorderStyle.FixedSingle;
            this.emailBox.Font = new Font("Segoe UI", 10F);
            this.emailBox.Location = new Point(30, 220);
            this.emailBox.Name = "emailBox";
            this.emailBox.PlaceholderText = "customer@domain.com";
            this.emailBox.Size = new Size(394, 27);
            this.emailBox.TabIndex = 2;

            // usernameLabel
            this.usernameLabel.AutoSize = true;
            this.usernameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.usernameLabel.Location = new Point(30, 256);
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.Text = "Username";

            // usernameBox
            this.usernameBox.BorderStyle = BorderStyle.FixedSingle;
            this.usernameBox.Font = new Font("Segoe UI", 10F);
            this.usernameBox.Location = new Point(30, 276);
            this.usernameBox.Name = "usernameBox";
            this.usernameBox.PlaceholderText = "Choose a username";
            this.usernameBox.Size = new Size(394, 27);
            this.usernameBox.TabIndex = 3;

            // passwordLabel
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.passwordLabel.Location = new Point(30, 312);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Text = "Password";

            // passwordBox
            this.passwordBox.BorderStyle = BorderStyle.FixedSingle;
            this.passwordBox.Font = new Font("Segoe UI", 10F);
            this.passwordBox.Location = new Point(30, 332);
            this.passwordBox.Name = "passwordBox";
            this.passwordBox.PlaceholderText = "Min 3 characters";
            this.passwordBox.Size = new Size(394, 27);
            this.passwordBox.TabIndex = 4;
            this.passwordBox.UseSystemPasswordChar = true;

            // errorLabel
            this.errorLabel.Font = new Font("Segoe UI", 9F);
            this.errorLabel.ForeColor = Color.FromArgb(220, 38, 38);
            this.errorLabel.Location = new Point(30, 370);
            this.errorLabel.Name = "errorLabel";
            this.errorLabel.Size = new Size(394, 42);
            this.errorLabel.Text = "";

            // cancelButton
            this.cancelButton.BackColor = Color.FromArgb(71, 85, 105);
            this.cancelButton.FlatAppearance.BorderSize = 0;
            this.cancelButton.FlatStyle = FlatStyle.Flat;
            this.cancelButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.cancelButton.ForeColor = Color.White;
            this.cancelButton.Location = new Point(162, 428);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new Size(116, 40);
            this.cancelButton.TabIndex = 6;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = false;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);

            // createAccountButton
            this.createAccountButton.BackColor = Color.FromArgb(230, 126, 34);
            this.createAccountButton.FlatAppearance.BorderSize = 0;
            this.createAccountButton.FlatStyle = FlatStyle.Flat;
            this.createAccountButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.createAccountButton.ForeColor = Color.White;
            this.createAccountButton.Location = new Point(288, 428);
            this.createAccountButton.Name = "createAccountButton";
            this.createAccountButton.Size = new Size(136, 40);
            this.createAccountButton.TabIndex = 5;
            this.createAccountButton.Text = "Create Account";
            this.createAccountButton.UseVisualStyleBackColor = false;
            this.createAccountButton.Click += new System.EventHandler(this.createAccountButton_Click);

            // SignUpForm
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ClientSize = new Size(504, 541);
            this.Controls.Add(this.cardPanel);
            this.Font = new Font("Segoe UI", 9.5F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SignUpForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Create Customer Account — Sign Up";

            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
