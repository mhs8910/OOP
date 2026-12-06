using System.Drawing;
using System.Windows.Forms;

namespace SolarManagement
{
    partial class OrdersInvoiceControl
    {
        private System.ComponentModel.IContainer components = null;

        private TabControl tabControl;
        private TabPage tabCreateOrder;
        private TabPage tabOrdersHistory;

        private GroupBox customerGroup;
        private Label custNameLabel;
        private ComboBox customerCombo;
        private Label custPhoneLabel;
        private TextBox custPhoneBox;
        private Button lockCustomerBtn;

        private TableLayoutPanel middleSplitLayout;
        private GroupBox availableProductsGroup;
        private DataGridView productsGrid;
        private DataGridViewTextBoxColumn colAvailName;
        private DataGridViewTextBoxColumn colAvailPrice;
        private DataGridViewTextBoxColumn colAvailStock;

        private GroupBox itemEntryGroup;
        private Label selProdTitleLabel;
        private Label selectedProductLabel;
        private Label unitPriceTitleLabel;
        private Label unitPriceLabel;
        private Label stockTitleLabel;
        private Label stockLabel;
        private Label qtyTitleLabel;
        private TextBox qtyBox;
        private Label lineTotalTitleLabel;
        private Label lineTotalLabel;
        private Label itemErrorLabel;
        private Button addItemBtn;

        private GroupBox billGroup;
        private DataGridView billGrid;
        private DataGridViewTextBoxColumn colBillProd;
        private DataGridViewTextBoxColumn colBillPrice;
        private DataGridViewTextBoxColumn colBillQty;
        private DataGridViewTextBoxColumn colBillTotal;
        private DataGridViewTextBoxColumn colBillStatus;

        private Panel footerPanel;
        private Label grandTotalLabel;
        private Button removeItemBtn;
        private Button clearBillBtn;
        private Button confirmOrderBtn;

        private Panel historyToolbar;
        private Label historyHeadingLabel;
        private Button refreshHistoryBtn;
        private DataGridView ordersHistoryGrid;
        private DataGridViewTextBoxColumn colHistInvoice;
        private DataGridViewTextBoxColumn colHistCustomer;
        private DataGridViewTextBoxColumn colHistPhone;
        private DataGridViewTextBoxColumn colHistProduct;
        private DataGridViewTextBoxColumn colHistQty;
        private DataGridViewTextBoxColumn colHistTotal;
        private DataGridViewTextBoxColumn colHistStatus;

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
            this.tabControl = new TabControl();
            this.tabCreateOrder = new TabPage();
            this.tabOrdersHistory = new TabPage();

            this.customerGroup = new GroupBox();
            this.custNameLabel = new Label();
            this.customerCombo = new ComboBox();
            this.custPhoneLabel = new Label();
            this.custPhoneBox = new TextBox();
            this.lockCustomerBtn = new Button();

            this.middleSplitLayout = new TableLayoutPanel();
            this.availableProductsGroup = new GroupBox();
            this.productsGrid = new DataGridView();
            this.colAvailName = new DataGridViewTextBoxColumn();
            this.colAvailPrice = new DataGridViewTextBoxColumn();
            this.colAvailStock = new DataGridViewTextBoxColumn();

            this.itemEntryGroup = new GroupBox();
            this.selProdTitleLabel = new Label();
            this.selectedProductLabel = new Label();
            this.unitPriceTitleLabel = new Label();
            this.unitPriceLabel = new Label();
            this.stockTitleLabel = new Label();
            this.stockLabel = new Label();
            this.qtyTitleLabel = new Label();
            this.qtyBox = new TextBox();
            this.lineTotalTitleLabel = new Label();
            this.lineTotalLabel = new Label();
            this.itemErrorLabel = new Label();
            this.addItemBtn = new Button();

            this.billGroup = new GroupBox();
            this.billGrid = new DataGridView();
            this.colBillProd = new DataGridViewTextBoxColumn();
            this.colBillPrice = new DataGridViewTextBoxColumn();
            this.colBillQty = new DataGridViewTextBoxColumn();
            this.colBillTotal = new DataGridViewTextBoxColumn();
            this.colBillStatus = new DataGridViewTextBoxColumn();

            this.footerPanel = new Panel();
            this.grandTotalLabel = new Label();
            this.removeItemBtn = new Button();
            this.clearBillBtn = new Button();
            this.confirmOrderBtn = new Button();

            this.historyToolbar = new Panel();
            this.historyHeadingLabel = new Label();
            this.refreshHistoryBtn = new Button();
            this.ordersHistoryGrid = new DataGridView();
            this.colHistInvoice = new DataGridViewTextBoxColumn();
            this.colHistCustomer = new DataGridViewTextBoxColumn();
            this.colHistPhone = new DataGridViewTextBoxColumn();
            this.colHistProduct = new DataGridViewTextBoxColumn();
            this.colHistQty = new DataGridViewTextBoxColumn();
            this.colHistTotal = new DataGridViewTextBoxColumn();
            this.colHistStatus = new DataGridViewTextBoxColumn();

            this.tabControl.SuspendLayout();
            this.tabCreateOrder.SuspendLayout();
            this.tabOrdersHistory.SuspendLayout();
            this.customerGroup.SuspendLayout();
            this.middleSplitLayout.SuspendLayout();
            this.availableProductsGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.productsGrid)).BeginInit();
            this.itemEntryGroup.SuspendLayout();
            this.billGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.billGrid)).BeginInit();
            this.footerPanel.SuspendLayout();
            this.historyToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ordersHistoryGrid)).BeginInit();
            this.SuspendLayout();

            // tabControl
            this.tabControl.Dock = DockStyle.Fill;
            this.tabControl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.tabControl.Controls.Add(this.tabCreateOrder);
            this.tabControl.Controls.Add(this.tabOrdersHistory);

            // tabCreateOrder
            this.tabCreateOrder.BackColor = Color.FromArgb(244, 246, 249);
            this.tabCreateOrder.Padding = new Padding(8);
            this.tabCreateOrder.Text = "Create Order / Invoice";
            this.tabCreateOrder.Controls.Add(this.billGroup);
            this.tabCreateOrder.Controls.Add(this.footerPanel);
            this.tabCreateOrder.Controls.Add(this.middleSplitLayout);
            this.tabCreateOrder.Controls.Add(this.customerGroup);

            // customerGroup
            this.customerGroup.BackColor = Color.White;
            this.customerGroup.Dock = DockStyle.Top;
            this.customerGroup.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.customerGroup.ForeColor = Color.FromArgb(27, 42, 74);
            this.customerGroup.Height = 76;
            this.customerGroup.Text = "Customer Information";
            this.customerGroup.Controls.Add(this.lockCustomerBtn);
            this.customerGroup.Controls.Add(this.custPhoneBox);
            this.customerGroup.Controls.Add(this.custPhoneLabel);
            this.customerGroup.Controls.Add(this.customerCombo);
            this.customerGroup.Controls.Add(this.custNameLabel);

            this.custNameLabel.AutoSize = true;
            this.custNameLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.custNameLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.custNameLabel.Location = new Point(14, 22);
            this.custNameLabel.Text = "Customer Name";

            this.customerCombo.DropDownStyle = ComboBoxStyle.DropDown;
            this.customerCombo.Font = new Font("Segoe UI", 9.5F);
            this.customerCombo.Location = new Point(14, 40);
            this.customerCombo.Size = new Size(300, 24);
            this.customerCombo.SelectedIndexChanged += new System.EventHandler(this.customerCombo_SelectedIndexChanged);

            this.custPhoneLabel.AutoSize = true;
            this.custPhoneLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.custPhoneLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.custPhoneLabel.Location = new Point(332, 22);
            this.custPhoneLabel.Text = "Customer Phone (11 digits)";

            this.custPhoneBox.BorderStyle = BorderStyle.FixedSingle;
            this.custPhoneBox.Font = new Font("Segoe UI", 9.5F);
            this.custPhoneBox.Location = new Point(332, 40);
            this.custPhoneBox.PlaceholderText = "03001234567";
            this.custPhoneBox.Size = new Size(220, 26);

            this.lockCustomerBtn.Location = new Point(570, 36);
            this.lockCustomerBtn.Size = new Size(146, 32);
            this.lockCustomerBtn.Text = "Lock Customer";
            this.lockCustomerBtn.Click += new System.EventHandler(this.lockCustomerBtn_Click);

            // middleSplitLayout
            this.middleSplitLayout.ColumnCount = 2;
            this.middleSplitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            this.middleSplitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            this.middleSplitLayout.Dock = DockStyle.Top;
            this.middleSplitLayout.Height = 250;
            this.middleSplitLayout.Padding = new Padding(0, 8, 0, 8);
            this.middleSplitLayout.RowCount = 1;
            this.middleSplitLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.middleSplitLayout.Controls.Add(this.availableProductsGroup, 0, 0);
            this.middleSplitLayout.Controls.Add(this.itemEntryGroup, 1, 0);

            // availableProductsGroup
            this.availableProductsGroup.BackColor = Color.White;
            this.availableProductsGroup.Dock = DockStyle.Fill;
            this.availableProductsGroup.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.availableProductsGroup.ForeColor = Color.FromArgb(27, 42, 74);
            this.availableProductsGroup.Margin = new Padding(0, 0, 6, 0);
            this.availableProductsGroup.Padding = new Padding(10);
            this.availableProductsGroup.Text = "Available Products (Click or Enter to Select)";
            this.availableProductsGroup.Controls.Add(this.productsGrid);

            this.productsGrid.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colAvailName,
                this.colAvailPrice,
                this.colAvailStock
            });
            this.productsGrid.Dock = DockStyle.Fill;
            this.productsGrid.CellClick += new DataGridViewCellEventHandler(this.productsGrid_CellClick);
            this.productsGrid.KeyDown += new KeyEventHandler(this.productsGrid_KeyDown);
            this.productsGrid.KeyUp += new KeyEventHandler(this.productsGrid_KeyUp);

            this.colAvailName.HeaderText = "Product Name";
            this.colAvailName.FillWeight = 160;
            this.colAvailPrice.HeaderText = "Price (PKR)";
            this.colAvailPrice.FillWeight = 85;
            this.colAvailStock.HeaderText = "Stock";
            this.colAvailStock.FillWeight = 65;

            // itemEntryGroup
            this.itemEntryGroup.BackColor = Color.White;
            this.itemEntryGroup.Dock = DockStyle.Fill;
            this.itemEntryGroup.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.itemEntryGroup.ForeColor = Color.FromArgb(27, 42, 74);
            this.itemEntryGroup.Margin = new Padding(6, 0, 0, 0);
            this.itemEntryGroup.Text = "Selected Item Entry";
            this.itemEntryGroup.Controls.Add(this.addItemBtn);
            this.itemEntryGroup.Controls.Add(this.itemErrorLabel);
            this.itemEntryGroup.Controls.Add(this.lineTotalLabel);
            this.itemEntryGroup.Controls.Add(this.lineTotalTitleLabel);
            this.itemEntryGroup.Controls.Add(this.qtyBox);
            this.itemEntryGroup.Controls.Add(this.qtyTitleLabel);
            this.itemEntryGroup.Controls.Add(this.stockLabel);
            this.itemEntryGroup.Controls.Add(this.stockTitleLabel);
            this.itemEntryGroup.Controls.Add(this.unitPriceLabel);
            this.itemEntryGroup.Controls.Add(this.unitPriceTitleLabel);
            this.itemEntryGroup.Controls.Add(this.selectedProductLabel);
            this.itemEntryGroup.Controls.Add(this.selProdTitleLabel);

            this.selProdTitleLabel.AutoSize = true;
            this.selProdTitleLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.selProdTitleLabel.ForeColor = Color.FromArgb(100, 116, 139);
            this.selProdTitleLabel.Location = new Point(16, 26);
            this.selProdTitleLabel.Text = "Selected Product";

            this.selectedProductLabel.AutoSize = true;
            this.selectedProductLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.selectedProductLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.selectedProductLabel.Location = new Point(16, 46);
            this.selectedProductLabel.Text = "-- Select a product --";

            this.unitPriceTitleLabel.AutoSize = true;
            this.unitPriceTitleLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.unitPriceTitleLabel.ForeColor = Color.FromArgb(100, 116, 139);
            this.unitPriceTitleLabel.Location = new Point(16, 80);
            this.unitPriceTitleLabel.Text = "Unit Price (PKR)";

            this.unitPriceLabel.AutoSize = true;
            this.unitPriceLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.unitPriceLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.unitPriceLabel.Location = new Point(16, 100);
            this.unitPriceLabel.Text = "0";

            this.stockTitleLabel.AutoSize = true;
            this.stockTitleLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.stockTitleLabel.ForeColor = Color.FromArgb(100, 116, 139);
            this.stockTitleLabel.Location = new Point(190, 80);
            this.stockTitleLabel.Text = "Available Stock";

            this.stockLabel.AutoSize = true;
            this.stockLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.stockLabel.ForeColor = Color.FromArgb(22, 163, 74);
            this.stockLabel.Location = new Point(190, 100);
            this.stockLabel.Text = "0";

            this.qtyTitleLabel.AutoSize = true;
            this.qtyTitleLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.qtyTitleLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.qtyTitleLabel.Location = new Point(16, 134);
            this.qtyTitleLabel.Text = "Quantity";

            this.qtyBox.BorderStyle = BorderStyle.FixedSingle;
            this.qtyBox.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.qtyBox.Location = new Point(16, 154);
            this.qtyBox.Size = new Size(140, 29);
            this.qtyBox.Text = "1";
            this.qtyBox.TextChanged += new System.EventHandler(this.qtyBox_TextChanged);
            this.qtyBox.KeyUp += new KeyEventHandler(this.qtyBox_KeyUp);

            this.lineTotalTitleLabel.AutoSize = true;
            this.lineTotalTitleLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lineTotalTitleLabel.ForeColor = Color.FromArgb(100, 116, 139);
            this.lineTotalTitleLabel.Location = new Point(190, 134);
            this.lineTotalTitleLabel.Text = "Line Total (PKR)";

            this.lineTotalLabel.AutoSize = true;
            this.lineTotalLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lineTotalLabel.ForeColor = Color.FromArgb(230, 126, 34);
            this.lineTotalLabel.Location = new Point(190, 154);
            this.lineTotalLabel.Text = "0 PKR";

            this.itemErrorLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.itemErrorLabel.ForeColor = Color.FromArgb(220, 38, 38);
            this.itemErrorLabel.Location = new Point(16, 190);
            this.itemErrorLabel.Size = new Size(300, 32);
            this.itemErrorLabel.Text = "";

            this.addItemBtn.Location = new Point(328, 184);
            this.addItemBtn.Size = new Size(156, 38);
            this.addItemBtn.Text = "Add Item [Enter]";
            this.addItemBtn.Click += new System.EventHandler(this.addItemBtn_Click);

            // footerPanel
            this.footerPanel.BackColor = Color.White;
            this.footerPanel.BorderStyle = BorderStyle.FixedSingle;
            this.footerPanel.Dock = DockStyle.Bottom;
            this.footerPanel.Height = 56;
            this.footerPanel.Controls.Add(this.confirmOrderBtn);
            this.footerPanel.Controls.Add(this.clearBillBtn);
            this.footerPanel.Controls.Add(this.removeItemBtn);
            this.footerPanel.Controls.Add(this.grandTotalLabel);

            this.grandTotalLabel.AutoSize = true;
            this.grandTotalLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.grandTotalLabel.ForeColor = Color.FromArgb(27, 42, 74);
            this.grandTotalLabel.Location = new Point(14, 14);
            this.grandTotalLabel.Text = "Grand Total: 0 PKR";

            this.removeItemBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.removeItemBtn.Location = new Point(544, 10);
            this.removeItemBtn.Size = new Size(134, 34);
            this.removeItemBtn.Text = "Remove Item";
            this.removeItemBtn.Click += new System.EventHandler(this.removeItemBtn_Click);

            this.clearBillBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.clearBillBtn.Location = new Point(686, 10);
            this.clearBillBtn.Size = new Size(92, 34);
            this.clearBillBtn.Text = "Clear";
            this.clearBillBtn.Click += new System.EventHandler(this.clearBillBtn_Click);

            this.confirmOrderBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.confirmOrderBtn.Location = new Point(786, 10);
            this.confirmOrderBtn.Size = new Size(192, 34);
            this.confirmOrderBtn.Text = "Confirm && Save Order";
            this.confirmOrderBtn.Click += new System.EventHandler(this.confirmOrderBtn_Click);

            // billGroup
            this.billGroup.BackColor = Color.White;
            this.billGroup.Dock = DockStyle.Fill;
            this.billGroup.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.billGroup.ForeColor = Color.FromArgb(27, 42, 74);
            this.billGroup.Padding = new Padding(10);
            this.billGroup.Text = "Current Order Items";
            this.billGroup.Controls.Add(this.billGrid);

            this.billGrid.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colBillProd,
                this.colBillPrice,
                this.colBillQty,
                this.colBillTotal,
                this.colBillStatus
            });
            this.billGrid.Dock = DockStyle.Fill;

            this.colBillProd.HeaderText = "Product Name";
            this.colBillProd.FillWeight = 160;
            this.colBillPrice.HeaderText = "Unit Price";
            this.colBillQty.HeaderText = "Quantity";
            this.colBillTotal.HeaderText = "Line Total (PKR)";
            this.colBillStatus.HeaderText = "Status";

            // tabOrdersHistory
            this.tabOrdersHistory.BackColor = Color.White;
            this.tabOrdersHistory.Padding = new Padding(12);
            this.tabOrdersHistory.Text = "All Orders History";
            this.tabOrdersHistory.Controls.Add(this.ordersHistoryGrid);
            this.tabOrdersHistory.Controls.Add(this.historyToolbar);

            this.historyToolbar.Dock = DockStyle.Top;
            this.historyToolbar.Height = 46;
            this.historyToolbar.Controls.Add(this.refreshHistoryBtn);
            this.historyToolbar.Controls.Add(this.historyHeadingLabel);

            this.historyHeadingLabel.AutoSize = true;
            this.historyHeadingLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.historyHeadingLabel.ForeColor = Color.FromArgb(27, 42, 74);
            this.historyHeadingLabel.Location = new Point(0, 10);
            this.historyHeadingLabel.Text = "All Orders History (0 Invoices)";

            this.refreshHistoryBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.refreshHistoryBtn.Location = new Point(868, 6);
            this.refreshHistoryBtn.Size = new Size(110, 32);
            this.refreshHistoryBtn.Text = "Refresh";
            this.refreshHistoryBtn.Click += new System.EventHandler(this.refreshHistoryBtn_Click);

            this.ordersHistoryGrid.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colHistInvoice,
                this.colHistCustomer,
                this.colHistPhone,
                this.colHistProduct,
                this.colHistQty,
                this.colHistTotal,
                this.colHistStatus
            });
            this.ordersHistoryGrid.Dock = DockStyle.Fill;

            this.colHistInvoice.HeaderText = "Invoice #";
            this.colHistInvoice.FillWeight = 70;
            this.colHistCustomer.HeaderText = "Customer";
            this.colHistPhone.HeaderText = "Phone";
            this.colHistProduct.HeaderText = "Product";
            this.colHistProduct.FillWeight = 140;
            this.colHistQty.HeaderText = "Quantity";
            this.colHistQty.FillWeight = 70;
            this.colHistTotal.HeaderText = "Total (PKR)";
            this.colHistStatus.HeaderText = "Status";
            this.colHistStatus.FillWeight = 80;

            // OrdersInvoiceControl
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.Controls.Add(this.tabControl);
            this.Name = "OrdersInvoiceControl";
            this.Size = new Size(1012, 647);

            this.tabControl.ResumeLayout(false);
            this.tabCreateOrder.ResumeLayout(false);
            this.tabOrdersHistory.ResumeLayout(false);
            this.customerGroup.ResumeLayout(false);
            this.customerGroup.PerformLayout();
            this.middleSplitLayout.ResumeLayout(false);
            this.availableProductsGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.productsGrid)).EndInit();
            this.itemEntryGroup.ResumeLayout(false);
            this.itemEntryGroup.PerformLayout();
            this.billGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.billGrid)).EndInit();
            this.footerPanel.ResumeLayout(false);
            this.footerPanel.PerformLayout();
            this.historyToolbar.ResumeLayout(false);
            this.historyToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ordersHistoryGrid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
