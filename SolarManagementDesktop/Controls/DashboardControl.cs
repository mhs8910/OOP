using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SolarManagement
{
    public partial class DashboardControl : UserControl
    {
        private readonly ReportService _reportService;

        public DashboardControl()
        {
            InitializeComponent();
            _reportService = new ReportService();

            Theme.StyleButton(refreshBtn, Theme.Slate);
            Theme.StyleGrid(lowStockGrid);

            LoadReports();
        }

        private void LoadReports()
        {
            try
            {
                lblTotalCustomers.Text = _reportService.GetTotalCustomers().ToString("N0");
                lblTotalProducts.Text = _reportService.GetTotalProducts().ToString("N0");
                lblTotalOrders.Text = _reportService.GetTotalOrders().ToString("N0");
                lblTotalRevenue.Text = _reportService.GetTotalRevenue().ToString("N0") + " PKR";

                lowStockGrid.Rows.Clear();
                List<Product> lowStock = _reportService.GetLowStockProducts();

                foreach (Product p in lowStock)
                {
                    int rowIdx = lowStockGrid.Rows.Add(
                        p.Name,
                        p.Description,
                        p.Quantity,
                        p.Price.ToString("N0"),
                        "LOW STOCK");

                    DataGridViewRow row = lowStockGrid.Rows[rowIdx];
                    row.DefaultCellStyle.BackColor = Theme.LowStockBg;
                    row.Cells[4].Style.ForeColor = Theme.Red;
                    row.Cells[4].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("Failed to load dashboard reports.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void refreshBtn_Click(object sender, EventArgs e)
        {
            LoadReports();
        }
    }
}
