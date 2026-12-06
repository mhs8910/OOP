using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SolarManagement
{
    public partial class CustomerControl : UserControl
    {
        private readonly CustomerService _customerService;
        private readonly SolarCalculatorService _calculator;

        public CustomerControl()
        {
            InitializeComponent();
            _customerService = new CustomerService();
            _calculator = new SolarCalculatorService();

            Theme.StyleButton(searchBtn, Theme.Amber);
            Theme.StyleButton(resetBtn, Theme.Slate);
            Theme.StyleButton(addCustomerBtn, Theme.Amber);
            Theme.StyleButton(clearBtn, Theme.Slate);
            Theme.StyleButton(deleteSelectedBtn, Theme.Red);
            Theme.StyleButton(exportTxtBtn, Theme.Slate);
            Theme.StyleGrid(customersGrid);

            LoadCustomers(_customerService.GetAllCustomers());
        }

        private void LoadCustomers(List<Customer> list)
        {
            try
            {
                customersGrid.Rows.Clear();
                foreach (Customer c in list)
                {
                    customersGrid.Rows.Add(
                        c.Name,
                        c.Phone,
                        c.Email,
                        c.SystemType,
                        c.SystemCapacity,
                        c.InverterCapacity,
                        c.SolarPanels,
                        c.ProjectPrice.ToString("N0"));
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Error loading customers.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateLivePrice()
        {
            string raw = capacityBox.Text.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                capacityBox.ForeColor = Theme.TextDark;
                estimatedPriceLabel.Text = "Estimated Project Price: 0 PKR";
                return;
            }

            if (int.TryParse(raw, out int kw) && Validator.IsValidCapacity(kw))
            {
                capacityBox.ForeColor = Theme.TextDark;
                int price = _calculator.CalculatePrice(kw);
                estimatedPriceLabel.Text = $"Estimated Project Price: {price:N0} PKR";
            }
            else
            {
                capacityBox.ForeColor = Theme.Red;
                estimatedPriceLabel.Text = "Estimated Project Price: 0 PKR";
            }
        }

        private void capacityBox_KeyUp(object sender, KeyEventArgs e)
        {
            UpdateLivePrice();
        }

        private void capacityBox_TextChanged(object sender, EventArgs e)
        {
            UpdateLivePrice();
        }

        private void addCustomerBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string name = nameBox.Text.Trim();
                string phone = phoneBox.Text.Trim();
                string email = emailBox.Text.Trim();
                string address = addressBox.Text.Trim();
                string systemType = systemTypeCombo.SelectedItem?.ToString() ?? "Residential";
                string inverter = inverterBox.Text.Trim();
                string panels = panelsBox.Text.Trim();
                string capText = capacityBox.Text.Trim();

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone) ||
                    string.IsNullOrEmpty(email) || string.IsNullOrEmpty(address) ||
                    string.IsNullOrEmpty(inverter) || string.IsNullOrEmpty(panels) ||
                    string.IsNullOrEmpty(capText))
                {
                    formErrorLabel.Text = "All customer fields are required.";
                    return;
                }

                if (Validator.HasSeparator(name) || Validator.HasSeparator(phone) ||
                    Validator.HasSeparator(email) || Validator.HasSeparator(address) ||
                    Validator.HasSeparator(inverter) || Validator.HasSeparator(panels))
                {
                    formErrorLabel.Text = "Fields cannot contain the '|' symbol.";
                    return;
                }

                if (!Validator.IsValidPhone(phone))
                {
                    formErrorLabel.Text = "Phone number must be exactly 11 digits.";
                    return;
                }

                if (!int.TryParse(capText, out int capacity) || !Validator.IsValidCapacity(capacity))
                {
                    formErrorLabel.Text = "System capacity must be between 1 and 100 KW.";
                    return;
                }

                Customer customer = new Customer(name, phone, email, address,
                    systemType, inverter, panels, capacity, 0);

                if (_customerService.AddCustomer(customer))
                {
                    formErrorLabel.Text = "";
                    ClearForm();
                    LoadCustomers(_customerService.GetAllCustomers());
                    MessageBox.Show(
                        $"Customer added! Estimated Project Price: {customer.ProjectPrice:N0} PKR",
                        "Customer Added",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    formErrorLabel.Text = "Duplicate phone number or storage limit (1000) reached.";
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                formErrorLabel.Text = "Failed to save customer. See log file.";
            }
        }

        private void ClearForm()
        {
            nameBox.Clear();
            phoneBox.Clear();
            emailBox.Clear();
            addressBox.Clear();
            systemTypeCombo.SelectedIndex = 0;
            capacityBox.Clear();
            inverterBox.Clear();
            panelsBox.Clear();
            formErrorLabel.Text = "";
            estimatedPriceLabel.Text = "Estimated Project Price: 0 PKR";
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            try
            {
                int? minKw = null;
                int? maxKw = null;

                if (!string.IsNullOrWhiteSpace(minKwBox.Text))
                {
                    if (!int.TryParse(minKwBox.Text.Trim(), out int minVal))
                    {
                        MessageBox.Show("Min KW must be a whole number.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    minKw = minVal;
                }

                if (!string.IsNullOrWhiteSpace(maxKwBox.Text))
                {
                    if (!int.TryParse(maxKwBox.Text.Trim(), out int maxVal))
                    {
                        MessageBox.Show("Max KW must be a whole number.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    maxKw = maxVal;
                }

                string name = searchNameBox.Text;
                string type = searchTypeCombo.SelectedItem?.ToString() ?? "All";

                List<Customer> matches = _customerService.SearchCustomers(name, type, minKw, maxKw);
                LoadCustomers(matches);
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Search failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void resetBtn_Click(object sender, EventArgs e)
        {
            searchNameBox.Clear();
            searchTypeCombo.SelectedIndex = 0;
            minKwBox.Clear();
            maxKwBox.Clear();
            LoadCustomers(_customerService.GetAllCustomers());
        }

        private void deleteSelectedBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (customersGrid.CurrentCell == null || customersGrid.CurrentCell.RowIndex < 0)
                {
                    MessageBox.Show("Please select a customer row to delete.", "No Selection",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int rowIndex = customersGrid.CurrentCell.RowIndex;
                string name = customersGrid.Rows[rowIndex].Cells[0].Value?.ToString() ?? "";
                string phone = customersGrid.Rows[rowIndex].Cells[1].Value?.ToString() ?? "";

                DialogResult confirm = MessageBox.Show(
                    $"Delete customer '{name}' ({phone})?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (_customerService.DeleteCustomerByPhone(phone))
                    {
                        LoadCustomers(_customerService.GetAllCustomers());
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Unable to delete customer.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exportTxtBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Text Files (*.txt)|*.txt";
                    sfd.FileName = "Customer_List.txt";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        _customerService.ExportCustomers(sfd.FileName);
                        MessageBox.Show("Customers exported to:\n" + sfd.FileName,
                            "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Failed to export customer list.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
