using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SolarManagement
{
    public partial class CustomerPortalForm : Form
    {
        private readonly User _user;
        private readonly Form _loginForm;
        private readonly SolarCalculatorService _calculator;
        private readonly OrderService _orderService;
        private bool _isLoggingOut;

        public CustomerPortalForm(User user, Form loginForm)
        {
            InitializeComponent();
            _user = user;
            _loginForm = loginForm;
            _calculator = new SolarCalculatorService();
            _orderService = new OrderService();
            _isLoggingOut = false;

            welcomeLabel.Text = $"Welcome, {_user.Name}!";
            userMetaLabel.Text = $"Phone: {_user.Phone}  |  Role: {_user.Role}";
            statusLabel.Text = $"Ready | SQL Server ({DatabaseHelper.DatabaseName}) | Logged in as Customer ({_user.Username})";
            myOrdersGroup.Text = $"My Orders (Phone: {_user.Phone})";

            Theme.StyleNavButton(navEstimatorBtn, true);
            Theme.StyleNavButton(navOrdersBtn, false);
            Theme.StyleNavButton(navLogoutBtn, false);
            navLogoutBtn.ForeColor = Color.FromArgb(252, 165, 165);

            Theme.StyleButton(estimateBtn, Theme.Amber);
            Theme.StyleGrid(myOrdersGrid);

            RunEstimate();
            LoadMyOrders();
        }

        private void RunEstimate()
        {
            try
            {
                string raw = capacityBox.Text.Trim();
                if (string.IsNullOrEmpty(raw))
                {
                    capacityBox.ForeColor = Theme.TextDark;
                    errorLabel.Text = "";
                    ResetCards();
                    return;
                }

                int kw = int.Parse(raw);
                if (!Validator.IsValidCapacity(kw))
                {
                    capacityBox.ForeColor = Theme.Red;
                    errorLabel.Text = "Capacity must be between 1 and 100 KW.";
                    ResetCards();
                    return;
                }

                capacityBox.ForeColor = Theme.TextDark;
                errorLabel.Text = "";
                lblPanels.Text = _calculator.CalculatePanels(kw).ToString();
                lblInverters.Text = _calculator.CalculateInverters(kw).ToString();
                lblBatteries.Text = _calculator.CalculateBatteries(kw).ToString();
                lblPrice.Text = $"{_calculator.CalculatePrice(kw):N0} PKR";
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                capacityBox.ForeColor = Theme.Red;
                errorLabel.Text = "Enter a valid whole number (1-100).";
                ResetCards();
            }
        }

        private void ResetCards()
        {
            lblPanels.Text = "0";
            lblInverters.Text = "0";
            lblBatteries.Text = "0";
            lblPrice.Text = "0 PKR";
        }

        private void LoadMyOrders()
        {
            try
            {
                myOrdersGrid.Rows.Clear();
                List<Order> orders = _orderService.GetOrdersByPhone(_user.Phone);
                for (int i = 0; i < orders.Count; i++)
                {
                    Order o = orders[i];
                    int rowIdx = myOrdersGrid.Rows.Add(
                        $"#{i + 1}",
                        o.ProductName,
                        o.Quantity,
                        o.TotalPrice.ToString("N0"),
                        o.Status);

                    myOrdersGrid.Rows[rowIdx].Cells[4].Style.ForeColor = Theme.WarningAmber;
                    myOrdersGrid.Rows[rowIdx].Cells[4].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Failed to load your orders.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void capacityBox_KeyUp(object sender, KeyEventArgs e)
        {
            RunEstimate();
        }

        private void capacityBox_TextChanged(object sender, EventArgs e)
        {
            RunEstimate();
        }

        private void estimateBtn_Click(object sender, EventArgs e)
        {
            RunEstimate();
        }

        private void navEstimatorBtn_Click(object sender, EventArgs e)
        {
            Theme.StyleNavButton(navEstimatorBtn, true);
            Theme.StyleNavButton(navOrdersBtn, false);
            capacityBox.Focus();
            capacityBox.SelectAll();
        }

        private void navOrdersBtn_Click(object sender, EventArgs e)
        {
            Theme.StyleNavButton(navEstimatorBtn, false);
            Theme.StyleNavButton(navOrdersBtn, true);
            LoadMyOrders();
            myOrdersGrid.Focus();
        }

        private void navLogoutBtn_Click(object sender, EventArgs e)
        {
            _isLoggingOut = true;
            _loginForm.Show();
            this.Close();
        }

        private void CustomerPortalForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_isLoggingOut)
            {
                Application.Exit();
            }
        }
    }
}
