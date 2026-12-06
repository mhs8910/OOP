using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SolarManagement
{
    public partial class InventoryControl : UserControl
    {
        private readonly ProductService _productService;
        private string _activeFilter = "ALL";

        public InventoryControl()
        {
            InitializeComponent();
            _productService = new ProductService();

            Theme.StyleButton(addProductBtn, Theme.Amber);
            Theme.StyleButton(clearBtn, Theme.Slate);
            Theme.StyleGrid(inventoryGrid);

            ApplyFilter("ALL");
        }

        private void ApplyFilter(string filter)
        {
            _activeFilter = filter;
            Theme.StyleButton(filterAllBtn, filter == "ALL" ? Theme.Amber : Theme.Slate);
            Theme.StyleButton(filterHighBtn, filter == "HIGH" ? Theme.Amber : Theme.Slate);
            Theme.StyleButton(filterLowBtn, filter == "LOW" ? Theme.Amber : Theme.Slate);

            try
            {
                List<Product> items = filter switch
                {
                    "HIGH" => _productService.GetProductsAbove(20),
                    "LOW" => _productService.GetLowStockProducts(5),
                    _ => _productService.GetAllProducts()
                };

                inventoryGrid.Rows.Clear();
                foreach (Product p in items)
                {
                    string level = p.Quantity <= 5 ? "Low Stock"
                                 : p.Quantity > 20 ? "High Stock"
                                 : "In Stock";

                    int idx = inventoryGrid.Rows.Add(
                        p.Name,
                        p.Description,
                        p.Quantity,
                        p.Price.ToString("N0"),
                        level);

                    DataGridViewRow row = inventoryGrid.Rows[idx];
                    if (p.Quantity <= 5)
                    {
                        row.DefaultCellStyle.BackColor = Theme.LowStockBg;
                        row.Cells[4].Style.ForeColor = Theme.Red;
                        row.Cells[4].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    }
                    else if (p.Quantity > 20)
                    {
                        row.Cells[4].Style.ForeColor = Theme.Green;
                        row.Cells[4].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Failed to load inventory.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NumericBox_TextChanged(object sender, EventArgs e)
        {
            if (sender is TextBox tb)
            {
                if (string.IsNullOrEmpty(tb.Text))
                {
                    tb.ForeColor = Theme.TextDark;
                    return;
                }

                tb.ForeColor = int.TryParse(tb.Text.Trim(), out int val) && val >= 1
                    ? Theme.TextDark
                    : Theme.Red;
            }
        }

        private void addProductBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string name = prodNameBox.Text.Trim();
                string desc = prodDescBox.Text.Trim();
                string qtyText = prodQtyBox.Text.Trim();
                string priceText = prodPriceBox.Text.Trim();

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(desc) ||
                    string.IsNullOrEmpty(qtyText) || string.IsNullOrEmpty(priceText))
                {
                    errorLabel.Text = "All fields are required.";
                    return;
                }

                if (Validator.HasSeparator(name) || Validator.HasSeparator(desc))
                {
                    errorLabel.Text = "Fields cannot contain the '|' symbol.";
                    return;
                }

                if (!int.TryParse(qtyText, out int qty) || qty < 1)
                {
                    errorLabel.Text = "Quantity must be a whole number >= 1.";
                    return;
                }

                if (!int.TryParse(priceText, out int price) || price < 1)
                {
                    errorLabel.Text = "Price must be a whole number >= 1.";
                    return;
                }

                Product product = new Product(name, desc, qty, price);
                if (_productService.AddProduct(product))
                {
                    errorLabel.Text = "";
                    ClearForm();
                    ApplyFilter(_activeFilter);
                    MessageBox.Show("Product added to inventory!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    errorLabel.Text = "Product name already exists or inventory is full (1000).";
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                errorLabel.Text = "Unable to add product. See log file.";
            }
        }

        private void ClearForm()
        {
            prodNameBox.Clear();
            prodDescBox.Clear();
            prodQtyBox.Clear();
            prodPriceBox.Clear();
            errorLabel.Text = "";
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void filterAllBtn_Click(object sender, EventArgs e) => ApplyFilter("ALL");
        private void filterHighBtn_Click(object sender, EventArgs e) => ApplyFilter("HIGH");
        private void filterLowBtn_Click(object sender, EventArgs e) => ApplyFilter("LOW");
    }
}
