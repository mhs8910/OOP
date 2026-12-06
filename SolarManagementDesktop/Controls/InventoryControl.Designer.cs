using System.Drawing;
using System.Windows.Forms;

namespace SolarManagement
{
    partial class InventoryControl
    {
        private System.ComponentModel.IContainer components = null;

        private Panel filterBar;
        private Button filterAllBtn;
        private Button filterHighBtn;
        private Button filterLowBtn;
        private Panel bodyPanel;
        private GroupBox addProductGroup;
        private Label prodNameLabel;
        private TextBox prodNameBox;
        private Label prodDescLabel;
        private TextBox prodDescBox;
        private Label prodQtyLabel;
        private TextBox prodQtyBox;
        private Label prodPriceLabel;
        private TextBox prodPriceBox;
        private Label errorLabel;
        private Button addProductBtn;
        private Button clearBtn;
        private GroupBox inventoryGroup;
        private DataGridView inventoryGrid;
        private DataGridViewTextBoxColumn colProdName;
        private DataGridViewTextBoxColumn colDesc;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colStockLevel;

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
            this.filterBar = new Panel();
            this.filterAllBtn = new Button();
            this.filterHighBtn = new Button();
            this.filterLowBtn = new Button();
            this.bodyPanel = new Panel();
            this.addProductGroup = new GroupBox();
            this.prodNameLabel = new Label();
            this.prodNameBox = new TextBox();
            this.prodDescLabel = new Label();
            this.prodDescBox = new TextBox();
            this.prodQtyLabel = new Label();
            this.prodQtyBox = new TextBox();
            this.prodPriceLabel = new Label();
            this.prodPriceBox = new TextBox();
            this.errorLabel = new Label();
            this.addProductBtn = new Button();
            this.clearBtn = new Button();
            this.inventoryGroup = new GroupBox();
            this.inventoryGrid = new DataGridView();
            this.colProdName = new DataGridViewTextBoxColumn();
            this.colDesc = new DataGridViewTextBoxColumn();
            this.colQty = new DataGridViewTextBoxColumn();
            this.colPrice = new DataGridViewTextBoxColumn();
            this.colStockLevel = new DataGridViewTextBoxColumn();

            this.filterBar.SuspendLayout();
            this.bodyPanel.SuspendLayout();
            this.addProductGroup.SuspendLayout();
            this.inventoryGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryGrid)).BeginInit();
            this.SuspendLayout();

            // filterBar
            this.filterBar.BackColor = Color.White;
            this.filterBar.BorderStyle = BorderStyle.FixedSingle;
            this.filterBar.Dock = DockStyle.Top;
            this.filterBar.Height = 52;
            this.filterBar.Controls.Add(this.filterLowBtn);
            this.filterBar.Controls.Add(this.filterHighBtn);
            this.filterBar.Controls.Add(this.filterAllBtn);

            this.filterAllBtn.Location = new Point(12, 9);
            this.filterAllBtn.Size = new Size(130, 32);
            this.filterAllBtn.Text = "All Products";
            this.filterAllBtn.Click += new System.EventHandler(this.filterAllBtn_Click);

            this.filterHighBtn.Location = new Point(150, 9);
            this.filterHighBtn.Size = new Size(154, 32);
            this.filterHighBtn.Text = "High Stock (> 20)";
            this.filterHighBtn.Click += new System.EventHandler(this.filterHighBtn_Click);

            this.filterLowBtn.Location = new Point(312, 9);
            this.filterLowBtn.Size = new Size(154, 32);
            this.filterLowBtn.Text = "Low Stock (<= 5)";
            this.filterLowBtn.Click += new System.EventHandler(this.filterLowBtn_Click);

            // bodyPanel
            this.bodyPanel.Dock = DockStyle.Fill;
            this.bodyPanel.Padding = new Padding(0, 12, 0, 0);
            this.bodyPanel.Controls.Add(this.inventoryGroup);
            this.bodyPanel.Controls.Add(this.addProductGroup);

            // addProductGroup
            this.addProductGroup.BackColor = Color.White;
            this.addProductGroup.Dock = DockStyle.Left;
            this.addProductGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.addProductGroup.ForeColor = Color.FromArgb(27, 42, 74);
            this.addProductGroup.Text = "Add New Product";
            this.addProductGroup.Width = 340;
            this.addProductGroup.Controls.Add(this.clearBtn);
            this.addProductGroup.Controls.Add(this.addProductBtn);
            this.addProductGroup.Controls.Add(this.errorLabel);
            this.addProductGroup.Controls.Add(this.prodPriceBox);
            this.addProductGroup.Controls.Add(this.prodPriceLabel);
            this.addProductGroup.Controls.Add(this.prodQtyBox);
            this.addProductGroup.Controls.Add(this.prodQtyLabel);
            this.addProductGroup.Controls.Add(this.prodDescBox);
            this.addProductGroup.Controls.Add(this.prodDescLabel);
            this.addProductGroup.Controls.Add(this.prodNameBox);
            this.addProductGroup.Controls.Add(this.prodNameLabel);

            int fx = 16;
            int fw = 306;

            this.prodNameLabel.AutoSize = true;
            this.prodNameLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.prodNameLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.prodNameLabel.Location = new Point(fx, 32);
            this.prodNameLabel.Text = "Product Name";

            this.prodNameBox.BorderStyle = BorderStyle.FixedSingle;
            this.prodNameBox.Font = new Font("Segoe UI", 9.5F);
            this.prodNameBox.Location = new Point(fx, 52);
            this.prodNameBox.PlaceholderText = "e.g. Jinko 580W Bifacial";
            this.prodNameBox.Size = new Size(fw, 26);

            this.prodDescLabel.AutoSize = true;
            this.prodDescLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.prodDescLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.prodDescLabel.Location = new Point(fx, 90);
            this.prodDescLabel.Text = "Description";

            this.prodDescBox.BorderStyle = BorderStyle.FixedSingle;
            this.prodDescBox.Font = new Font("Segoe UI", 9.5F);
            this.prodDescBox.Location = new Point(fx, 110);
            this.prodDescBox.Multiline = true;
            this.prodDescBox.PlaceholderText = "Technical specifications or model details...";
            this.prodDescBox.Size = new Size(fw, 74);

            this.prodQtyLabel.AutoSize = true;
            this.prodQtyLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.prodQtyLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.prodQtyLabel.Location = new Point(fx, 198);
            this.prodQtyLabel.Text = "Quantity (min 1)";

            this.prodQtyBox.BorderStyle = BorderStyle.FixedSingle;
            this.prodQtyBox.Font = new Font("Segoe UI", 9.5F);
            this.prodQtyBox.Location = new Point(fx, 218);
            this.prodQtyBox.PlaceholderText = "1";
            this.prodQtyBox.Size = new Size(fw, 26);
            this.prodQtyBox.TextChanged += new System.EventHandler(this.NumericBox_TextChanged);

            this.prodPriceLabel.AutoSize = true;
            this.prodPriceLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.prodPriceLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.prodPriceLabel.Location = new Point(fx, 256);
            this.prodPriceLabel.Text = "Price in PKR (min 1)";

            this.prodPriceBox.BorderStyle = BorderStyle.FixedSingle;
            this.prodPriceBox.Font = new Font("Segoe UI", 9.5F);
            this.prodPriceBox.Location = new Point(fx, 276);
            this.prodPriceBox.PlaceholderText = "28500";
            this.prodPriceBox.Size = new Size(fw, 26);
            this.prodPriceBox.TextChanged += new System.EventHandler(this.NumericBox_TextChanged);

            this.errorLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.errorLabel.ForeColor = Color.FromArgb(220, 38, 38);
            this.errorLabel.Location = new Point(fx, 314);
            this.errorLabel.Size = new Size(fw, 38);
            this.errorLabel.Text = "";

            this.addProductBtn.Location = new Point(fx, 360);
            this.addProductBtn.Size = new Size(192, 38);
            this.addProductBtn.Text = "Add Product";
            this.addProductBtn.Click += new System.EventHandler(this.addProductBtn_Click);

            this.clearBtn.Location = new Point(fx + 202, 360);
            this.clearBtn.Size = new Size(104, 38);
            this.clearBtn.Text = "Clear";
            this.clearBtn.Click += new System.EventHandler(this.clearBtn_Click);

            // inventoryGroup
            this.inventoryGroup.BackColor = Color.White;
            this.inventoryGroup.Dock = DockStyle.Fill;
            this.inventoryGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.inventoryGroup.ForeColor = Color.FromArgb(27, 42, 74);
            this.inventoryGroup.Padding = new Padding(12);
            this.inventoryGroup.Text = "Product Inventory";
            this.inventoryGroup.Controls.Add(this.inventoryGrid);

            // inventoryGrid
            this.inventoryGrid.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colProdName,
                this.colDesc,
                this.colQty,
                this.colPrice,
                this.colStockLevel
            });
            this.inventoryGrid.Dock = DockStyle.Fill;

            this.colProdName.HeaderText = "Product Name";
            this.colProdName.FillWeight = 130;
            this.colDesc.HeaderText = "Description";
            this.colDesc.FillWeight = 170;
            this.colQty.HeaderText = "Quantity";
            this.colQty.FillWeight = 70;
            this.colPrice.HeaderText = "Price (PKR)";
            this.colPrice.FillWeight = 90;
            this.colStockLevel.HeaderText = "Stock Level";
            this.colStockLevel.FillWeight = 95;

            // InventoryControl
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.Controls.Add(this.bodyPanel);
            this.Controls.Add(this.filterBar);
            this.Name = "InventoryControl";
            this.Size = new Size(1012, 647);

            this.filterBar.ResumeLayout(false);
            this.bodyPanel.ResumeLayout(false);
            this.addProductGroup.ResumeLayout(false);
            this.addProductGroup.PerformLayout();
            this.inventoryGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.inventoryGrid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
