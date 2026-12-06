using System.Drawing;
using System.Windows.Forms;

namespace SolarManagement
{
    partial class DashboardControl
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel kpiLayout;
        private Panel cardCustomers;
        private Panel stripCustomers;
        private Label lblCustomersTitle;
        private Label lblTotalCustomers;
        private Panel cardProducts;
        private Panel stripProducts;
        private Label lblProductsTitle;
        private Label lblTotalProducts;
        private Panel cardOrders;
        private Panel stripOrders;
        private Label lblOrdersTitle;
        private Label lblTotalOrders;
        private Panel cardRevenue;
        private Panel stripRevenue;
        private Label lblRevenueTitle;
        private Label lblTotalRevenue;
        private GroupBox lowStockGroup;
        private Panel lowStockToolbar;
        private Button refreshBtn;
        private DataGridView lowStockGrid;
        private DataGridViewTextBoxColumn colProdName;
        private DataGridViewTextBoxColumn colDesc;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colStatus;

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
            this.kpiLayout = new TableLayoutPanel();
            this.cardCustomers = new Panel();
            this.stripCustomers = new Panel();
            this.lblCustomersTitle = new Label();
            this.lblTotalCustomers = new Label();
            this.cardProducts = new Panel();
            this.stripProducts = new Panel();
            this.lblProductsTitle = new Label();
            this.lblTotalProducts = new Label();
            this.cardOrders = new Panel();
            this.stripOrders = new Panel();
            this.lblOrdersTitle = new Label();
            this.lblTotalOrders = new Label();
            this.cardRevenue = new Panel();
            this.stripRevenue = new Panel();
            this.lblRevenueTitle = new Label();
            this.lblTotalRevenue = new Label();
            this.lowStockGroup = new GroupBox();
            this.lowStockToolbar = new Panel();
            this.refreshBtn = new Button();
            this.lowStockGrid = new DataGridView();
            this.colProdName = new DataGridViewTextBoxColumn();
            this.colDesc = new DataGridViewTextBoxColumn();
            this.colQty = new DataGridViewTextBoxColumn();
            this.colPrice = new DataGridViewTextBoxColumn();
            this.colStatus = new DataGridViewTextBoxColumn();

            this.kpiLayout.SuspendLayout();
            this.cardCustomers.SuspendLayout();
            this.cardProducts.SuspendLayout();
            this.cardOrders.SuspendLayout();
            this.cardRevenue.SuspendLayout();
            this.lowStockGroup.SuspendLayout();
            this.lowStockToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lowStockGrid)).BeginInit();
            this.SuspendLayout();

            // kpiLayout
            this.kpiLayout.ColumnCount = 4;
            this.kpiLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.kpiLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.kpiLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.kpiLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.kpiLayout.Dock = DockStyle.Top;
            this.kpiLayout.Location = new Point(0, 0);
            this.kpiLayout.Name = "kpiLayout";
            this.kpiLayout.RowCount = 1;
            this.kpiLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.kpiLayout.Size = new Size(1012, 118);
            this.kpiLayout.Controls.Add(this.cardCustomers, 0, 0);
            this.kpiLayout.Controls.Add(this.cardProducts, 1, 0);
            this.kpiLayout.Controls.Add(this.cardOrders, 2, 0);
            this.kpiLayout.Controls.Add(this.cardRevenue, 3, 0);

            // cardCustomers
            this.cardCustomers.BackColor = Color.White;
            this.cardCustomers.BorderStyle = BorderStyle.FixedSingle;
            this.cardCustomers.Dock = DockStyle.Fill;
            this.cardCustomers.Margin = new Padding(0, 0, 10, 12);
            this.cardCustomers.Controls.Add(this.lblTotalCustomers);
            this.cardCustomers.Controls.Add(this.lblCustomersTitle);
            this.cardCustomers.Controls.Add(this.stripCustomers);

            this.stripCustomers.BackColor = Color.FromArgb(27, 42, 74);
            this.stripCustomers.Dock = DockStyle.Left;
            this.stripCustomers.Width = 5;

            this.lblCustomersTitle.AutoSize = true;
            this.lblCustomersTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblCustomersTitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblCustomersTitle.Location = new Point(18, 16);
            this.lblCustomersTitle.Text = "Total Customers";

            this.lblTotalCustomers.AutoSize = true;
            this.lblTotalCustomers.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblTotalCustomers.ForeColor = Color.FromArgb(31, 41, 55);
            this.lblTotalCustomers.Location = new Point(16, 44);
            this.lblTotalCustomers.Text = "0";

            // cardProducts
            this.cardProducts.BackColor = Color.White;
            this.cardProducts.BorderStyle = BorderStyle.FixedSingle;
            this.cardProducts.Dock = DockStyle.Fill;
            this.cardProducts.Margin = new Padding(5, 0, 10, 12);
            this.cardProducts.Controls.Add(this.lblTotalProducts);
            this.cardProducts.Controls.Add(this.lblProductsTitle);
            this.cardProducts.Controls.Add(this.stripProducts);

            this.stripProducts.BackColor = Color.FromArgb(230, 126, 34);
            this.stripProducts.Dock = DockStyle.Left;
            this.stripProducts.Width = 5;

            this.lblProductsTitle.AutoSize = true;
            this.lblProductsTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblProductsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblProductsTitle.Location = new Point(18, 16);
            this.lblProductsTitle.Text = "Total Products";

            this.lblTotalProducts.AutoSize = true;
            this.lblTotalProducts.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblTotalProducts.ForeColor = Color.FromArgb(31, 41, 55);
            this.lblTotalProducts.Location = new Point(16, 44);
            this.lblTotalProducts.Text = "0";

            // cardOrders
            this.cardOrders.BackColor = Color.White;
            this.cardOrders.BorderStyle = BorderStyle.FixedSingle;
            this.cardOrders.Dock = DockStyle.Fill;
            this.cardOrders.Margin = new Padding(5, 0, 10, 12);
            this.cardOrders.Controls.Add(this.lblTotalOrders);
            this.cardOrders.Controls.Add(this.lblOrdersTitle);
            this.cardOrders.Controls.Add(this.stripOrders);

            this.stripOrders.BackColor = Color.FromArgb(22, 163, 74);
            this.stripOrders.Dock = DockStyle.Left;
            this.stripOrders.Width = 5;

            this.lblOrdersTitle.AutoSize = true;
            this.lblOrdersTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblOrdersTitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblOrdersTitle.Location = new Point(18, 16);
            this.lblOrdersTitle.Text = "Total Orders";

            this.lblTotalOrders.AutoSize = true;
            this.lblTotalOrders.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblTotalOrders.ForeColor = Color.FromArgb(31, 41, 55);
            this.lblTotalOrders.Location = new Point(16, 44);
            this.lblTotalOrders.Text = "0";

            // cardRevenue
            this.cardRevenue.BackColor = Color.White;
            this.cardRevenue.BorderStyle = BorderStyle.FixedSingle;
            this.cardRevenue.Dock = DockStyle.Fill;
            this.cardRevenue.Margin = new Padding(5, 0, 0, 12);
            this.cardRevenue.Controls.Add(this.lblTotalRevenue);
            this.cardRevenue.Controls.Add(this.lblRevenueTitle);
            this.cardRevenue.Controls.Add(this.stripRevenue);

            this.stripRevenue.BackColor = Color.FromArgb(217, 119, 6);
            this.stripRevenue.Dock = DockStyle.Left;
            this.stripRevenue.Width = 5;

            this.lblRevenueTitle.AutoSize = true;
            this.lblRevenueTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblRevenueTitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblRevenueTitle.Location = new Point(18, 16);
            this.lblRevenueTitle.Text = "Total Revenue (PKR)";

            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = Color.FromArgb(31, 41, 55);
            this.lblTotalRevenue.Location = new Point(16, 46);
            this.lblTotalRevenue.Text = "0 PKR";

            // lowStockGroup
            this.lowStockGroup.BackColor = Color.White;
            this.lowStockGroup.Dock = DockStyle.Fill;
            this.lowStockGroup.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lowStockGroup.ForeColor = Color.FromArgb(27, 42, 74);
            this.lowStockGroup.Padding = new Padding(12);
            this.lowStockGroup.Text = "Low Stock Alert (Quantity <= 5)";
            this.lowStockGroup.Controls.Add(this.lowStockGrid);
            this.lowStockGroup.Controls.Add(this.lowStockToolbar);

            // lowStockToolbar
            this.lowStockToolbar.Dock = DockStyle.Top;
            this.lowStockToolbar.Height = 42;
            this.lowStockToolbar.Controls.Add(this.refreshBtn);

            // refreshBtn
            this.refreshBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.refreshBtn.Location = new Point(880, 4);
            this.refreshBtn.Name = "refreshBtn";
            this.refreshBtn.Size = new Size(106, 32);
            this.refreshBtn.Text = "Refresh";
            this.refreshBtn.Click += new System.EventHandler(this.refreshBtn_Click);

            // lowStockGrid
            this.lowStockGrid.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colProdName,
                this.colDesc,
                this.colQty,
                this.colPrice,
                this.colStatus
            });
            this.lowStockGrid.Dock = DockStyle.Fill;
            this.lowStockGrid.Name = "lowStockGrid";

            this.colProdName.HeaderText = "Product Name";
            this.colProdName.FillWeight = 130;
            this.colDesc.HeaderText = "Description";
            this.colDesc.FillWeight = 180;
            this.colQty.HeaderText = "Quantity";
            this.colQty.FillWeight = 70;
            this.colPrice.HeaderText = "Price (PKR)";
            this.colPrice.FillWeight = 90;
            this.colStatus.HeaderText = "Status";
            this.colStatus.FillWeight = 90;

            // DashboardControl
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.Controls.Add(this.lowStockGroup);
            this.Controls.Add(this.kpiLayout);
            this.Name = "DashboardControl";
            this.Size = new Size(1012, 647);

            this.kpiLayout.ResumeLayout(false);
            this.cardCustomers.ResumeLayout(false);
            this.cardCustomers.PerformLayout();
            this.cardProducts.ResumeLayout(false);
            this.cardProducts.PerformLayout();
            this.cardOrders.ResumeLayout(false);
            this.cardOrders.PerformLayout();
            this.cardRevenue.ResumeLayout(false);
            this.cardRevenue.PerformLayout();
            this.lowStockGroup.ResumeLayout(false);
            this.lowStockToolbar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lowStockGrid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
