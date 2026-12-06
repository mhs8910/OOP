using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SolarManagement
{
    public partial class OrdersInvoiceControl : UserControl
    {
        private readonly CustomerService _customerService;
        private readonly ProductService _productService;
        private readonly OrderService _orderService;

        private List<Customer> _customers = new List<Customer>();
        private Product _selectedProduct;
        private bool _customerLocked;

        public OrdersInvoiceControl()
        {
            InitializeComponent();
            _customerService = new CustomerService();
            _productService = new ProductService();
            _orderService = new OrderService();

            Theme.StyleButton(lockCustomerBtn, Theme.Navy);
            Theme.StyleButton(addItemBtn, Theme.Amber);
            Theme.StyleButton(removeItemBtn, Theme.Slate);
            Theme.StyleButton(clearBillBtn, Theme.Slate);
            Theme.StyleButton(confirmOrderBtn, Theme.Green);
            Theme.StyleButton(refreshHistoryBtn, Theme.Slate);

            Theme.StyleGrid(productsGrid);
            Theme.StyleGrid(billGrid);
            Theme.StyleGrid(ordersHistoryGrid);

            LoadCustomers();
            LoadProducts();
            LoadOrdersHistory();
        }

        private void LoadCustomers()
        {
            try
            {
                _customers = _customerService.GetAllCustomers();
                customerCombo.Items.Clear();
                foreach (Customer c in _customers)
                {
                    customerCombo.Items.Add(c.Name);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        private void LoadProducts()
        {
            try
            {
                productsGrid.Rows.Clear();
                List<Product> products = _productService.GetAllProducts();
                foreach (Product p in products)
                {
                    productsGrid.Rows.Add(p.Name, p.Price, p.Quantity);
                }
                if (productsGrid.Rows.Count > 0)
                {
                    productsGrid.Rows[0].Selected = true;
                    productsGrid.CurrentCell = productsGrid.Rows[0].Cells[0];
                    TableToField();
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        private void LoadOrdersHistory()
        {
            try
            {
                ordersHistoryGrid.Rows.Clear();
                List<Order> orders = _orderService.GetAllOrders();
                historyHeadingLabel.Text = $"All Orders History ({orders.Count} Invoices)";

                for (int i = 0; i < orders.Count; i++)
                {
                    Order o = orders[i];
                    int rowIdx = ordersHistoryGrid.Rows.Add(
                        $"INV-{i + 1:000}",
                        o.CustomerName,
                        o.CustomerPhone,
                        o.ProductName,
                        o.Quantity,
                        o.TotalPrice.ToString("N0"),
                        o.Status);

                    ordersHistoryGrid.Rows[rowIdx].Cells[6].Style.ForeColor = Theme.WarningAmber;
                    ordersHistoryGrid.Rows[rowIdx].Cells[6].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        private void customerCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = customerCombo.SelectedIndex;
            if (idx >= 0 && idx < _customers.Count)
            {
                custPhoneBox.Text = _customers[idx].Phone;
            }
        }

        private void lockCustomerBtn_Click(object sender, EventArgs e)
        {
            if (!_customerLocked)
            {
                string name = customerCombo.Text.Trim();
                string phone = custPhoneBox.Text.Trim();

                if (string.IsNullOrEmpty(name) || Validator.HasSeparator(name))
                {
                    MessageBox.Show("Enter a valid customer name (no '|').", "Customer Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!Validator.IsValidPhone(phone))
                {
                    MessageBox.Show("Customer phone must be exactly 11 digits.", "Invalid Phone",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _customerLocked = true;
                customerCombo.Enabled = false;
                custPhoneBox.Enabled = false;
                lockCustomerBtn.Text = "Unlock Customer";
                Theme.StyleButton(lockCustomerBtn, Theme.Slate);
                productsGrid.Focus();
            }
            else
            {
                _customerLocked = false;
                customerCombo.Enabled = true;
                custPhoneBox.Enabled = true;
                lockCustomerBtn.Text = "Lock Customer";
                Theme.StyleButton(lockCustomerBtn, Theme.Navy);
            }
        }

        private void TableToField()
        {
            try
            {
                if (productsGrid.CurrentCell == null || productsGrid.CurrentCell.RowIndex < 0)
                    return;

                int rowIndex = productsGrid.CurrentCell.RowIndex;
                string prodName = productsGrid.Rows[rowIndex].Cells[0].Value?.ToString() ?? "";
                _selectedProduct = _productService.FindProductByName(prodName);

                if (_selectedProduct != null)
                {
                    int remaining = GetRemainingStock(_selectedProduct);
                    selectedProductLabel.Text = _selectedProduct.Name;
                    unitPriceLabel.Text = _selectedProduct.Price.ToString("N0");
                    stockLabel.Text = remaining.ToString();
                    stockLabel.ForeColor = remaining <= 5 ? Theme.Red : Theme.Green;
                    CalculateSingleTotal();
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
            }
        }

        private int GetRemainingStock(Product product)
        {
            int inCart = 0;
            foreach (DataGridViewRow row in billGrid.Rows)
            {
                if (string.Equals(row.Cells[0].Value?.ToString(), product.Name, StringComparison.OrdinalIgnoreCase))
                {
                    if (int.TryParse(row.Cells[2].Value?.ToString(), out int q))
                        inCart += q;
                }
            }
            return product.Quantity - inCart;
        }

        private void CalculateSingleTotal()
        {
            if (_selectedProduct == null)
            {
                lineTotalLabel.Text = "0 PKR";
                itemErrorLabel.Text = "";
                return;
            }

            try
            {
                string raw = qtyBox.Text.Trim();
                if (string.IsNullOrEmpty(raw))
                {
                    qtyBox.ForeColor = Theme.TextDark;
                    lineTotalLabel.Text = "0 PKR";
                    itemErrorLabel.Text = "";
                    return;
                }

                int qty = int.Parse(raw);
                int remaining = GetRemainingStock(_selectedProduct);

                if (qty < 1)
                {
                    qtyBox.ForeColor = Theme.Red;
                    lineTotalLabel.Text = "0 PKR";
                    itemErrorLabel.Text = "Quantity must be at least 1.";
                    return;
                }

                if (qty > remaining)
                {
                    qtyBox.ForeColor = Theme.Red;
                    lineTotalLabel.Text = "0 PKR";
                    itemErrorLabel.Text = $"Insufficient stock! Available: {remaining}";
                    return;
                }

                long total = (long)qty * _selectedProduct.Price;
                if (total > int.MaxValue)
                {
                    qtyBox.ForeColor = Theme.Red;
                    lineTotalLabel.Text = "0 PKR";
                    itemErrorLabel.Text = "Line total exceeds maximum limit.";
                    return;
                }

                qtyBox.ForeColor = Theme.TextDark;
                itemErrorLabel.Text = "";
                lineTotalLabel.Text = $"{total:N0} PKR";
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                qtyBox.ForeColor = Theme.Red;
                lineTotalLabel.Text = "0 PKR";
                itemErrorLabel.Text = "Enter a valid whole number.";
            }
        }

        private void productsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                TableToField();
            }
        }

        private void productsGrid_KeyUp(object sender, KeyEventArgs e)
        {
            TableToField();
        }

        private void productsGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                TableToField();
                qtyBox.Focus();
                qtyBox.SelectAll();
            }
        }

        private void qtyBox_TextChanged(object sender, EventArgs e)
        {
            CalculateSingleTotal();
        }

        private void qtyBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AddBillItemToTable();
            }
        }

        private void addItemBtn_Click(object sender, EventArgs e)
        {
            AddBillItemToTable();
        }

        private void AddBillItemToTable()
        {
            if (_selectedProduct == null)
            {
                itemErrorLabel.Text = "Select a product from the left table first.";
                return;
            }

            try
            {
                if (!int.TryParse(qtyBox.Text.Trim(), out int qty) || qty < 1)
                {
                    qtyBox.ForeColor = Theme.Red;
                    itemErrorLabel.Text = "Quantity must be a whole number >= 1.";
                    return;
                }

                int remaining = GetRemainingStock(_selectedProduct);
                if (qty > remaining)
                {
                    qtyBox.ForeColor = Theme.Red;
                    itemErrorLabel.Text = $"Insufficient stock! Available: {remaining}";
                    return;
                }

                long total = (long)qty * _selectedProduct.Price;
                if (total > int.MaxValue)
                {
                    itemErrorLabel.Text = "Line total is too large.";
                    return;
                }

                billGrid.Rows.Add(
                    _selectedProduct.Name,
                    _selectedProduct.Price,
                    qty,
                    (int)total,
                    "Pending");

                UpdateGrandTotal();
                qtyBox.Text = "1";
                itemErrorLabel.Text = "";
                TableToField();
                productsGrid.Focus();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                itemErrorLabel.Text = "Could not add item to bill.";
            }
        }

        private void UpdateGrandTotal()
        {
            long grand = 0;
            foreach (DataGridViewRow row in billGrid.Rows)
            {
                if (int.TryParse(row.Cells[3].Value?.ToString(), out int lineTotal))
                {
                    grand += lineTotal;
                }
            }
            grandTotalLabel.Text = $"Grand Total: {grand:N0} PKR";
        }

        private void removeItemBtn_Click(object sender, EventArgs e)
        {
            if (billGrid.CurrentCell != null && billGrid.CurrentCell.RowIndex >= 0)
            {
                billGrid.Rows.RemoveAt(billGrid.CurrentCell.RowIndex);
                UpdateGrandTotal();
                TableToField();
            }
        }

        private void clearBillBtn_Click(object sender, EventArgs e)
        {
            billGrid.Rows.Clear();
            UpdateGrandTotal();
            TableToField();
        }

        private void confirmOrderBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (billGrid.Rows.Count == 0)
                {
                    MessageBox.Show("Add at least one item to the order first.", "Empty Order",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string custName = customerCombo.Text.Trim();
                string custPhone = custPhoneBox.Text.Trim();

                if (string.IsNullOrEmpty(custName) || Validator.HasSeparator(custName))
                {
                    MessageBox.Show("Please enter a valid Customer Name.", "Customer Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!Validator.IsValidPhone(custPhone))
                {
                    MessageBox.Show("Customer Phone must be exactly 11 digits.", "Invalid Phone",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int savedCount = 0;
                foreach (DataGridViewRow row in billGrid.Rows)
                {
                    string prodName = row.Cells[0].Value?.ToString() ?? "";
                    int qty = int.Parse(row.Cells[2].Value?.ToString() ?? "0");

                    Order order = new Order(custName, custPhone, prodName, qty, 0, "");
                    string result = _orderService.CreateOrder(order);
                    if (result == "Success")
                    {
                        savedCount++;
                    }
                    else
                    {
                        MessageBox.Show($"Failed on '{prodName}': {result}", "Order Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                }

                if (savedCount > 0)
                {
                    MessageBox.Show($"{savedCount} order item(s) saved successfully!", "Order Confirmed",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    billGrid.Rows.Clear();
                    UpdateGrandTotal();

                    _customerLocked = false;
                    customerCombo.Enabled = true;
                    custPhoneBox.Enabled = true;
                    lockCustomerBtn.Text = "Lock Customer";
                    Theme.StyleButton(lockCustomerBtn, Theme.Navy);

                    LoadProducts();
                    LoadOrdersHistory();
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Failed to save order. See log file.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void refreshHistoryBtn_Click(object sender, EventArgs e)
        {
            LoadOrdersHistory();
        }
    }
}
