using System;
using System.Windows.Forms;

namespace SolarManagement
{
    public partial class AdminMainForm : Form
    {
        private readonly User _admin;
        private readonly Form _loginForm;
        private bool _isLoggingOut;

        public AdminMainForm(User admin, Form loginForm)
        {
            InitializeComponent();
            _admin = admin;
            _loginForm = loginForm;
            _isLoggingOut = false;

            userInfoLabel.Text = $"Logged in as: {_admin.Name} ({_admin.Role})";
            statusLabel.Text = $"Ready | Storage: SQL Server ({DatabaseHelper.DatabaseName}) | Role: {_admin.Role}";

            Theme.StyleNavButton(navLogoutBtn, false);
            navLogoutBtn.ForeColor = System.Drawing.Color.FromArgb(252, 165, 165);

            LoadView(new DashboardControl(), "Business Reports & Overview", navDashboardBtn);
        }

        private void LoadView(UserControl control, string title, Button activeBtn)
        {
            try
            {
                pageTitleLabel.Text = title;

                Theme.StyleNavButton(navDashboardBtn, activeBtn == navDashboardBtn);
                Theme.StyleNavButton(navCustomersBtn, activeBtn == navCustomersBtn);
                Theme.StyleNavButton(navInventoryBtn, activeBtn == navInventoryBtn);
                Theme.StyleNavButton(navOrdersBtn, activeBtn == navOrdersBtn);
                Theme.StyleNavButton(navCalculatorBtn, activeBtn == navCalculatorBtn);

                foreach (Control old in contentPanel.Controls)
                {
                    old.Dispose();
                }
                contentPanel.Controls.Clear();

                control.Dock = DockStyle.Fill;
                contentPanel.Controls.Add(control);
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Unable to load screen: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void navDashboardBtn_Click(object sender, EventArgs e)
        {
            LoadView(new DashboardControl(), "Business Reports & Overview", navDashboardBtn);
        }

        private void navCustomersBtn_Click(object sender, EventArgs e)
        {
            LoadView(new CustomerControl(), "Customer Management", navCustomersBtn);
        }

        private void navInventoryBtn_Click(object sender, EventArgs e)
        {
            LoadView(new InventoryControl(), "Inventory Management", navInventoryBtn);
        }

        private void navOrdersBtn_Click(object sender, EventArgs e)
        {
            LoadView(new OrdersInvoiceControl(), "Orders & Invoice", navOrdersBtn);
        }

        private void navCalculatorBtn_Click(object sender, EventArgs e)
        {
            LoadView(new SolarCalculatorControl(), "Solar Setup Calculator", navCalculatorBtn);
        }

        private void navLogoutBtn_Click(object sender, EventArgs e)
        {
            _isLoggingOut = true;
            _loginForm.Show();
            this.Close();
        }

        private void AdminMainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_isLoggingOut)
            {
                Application.Exit();
            }
        }
    }
}
