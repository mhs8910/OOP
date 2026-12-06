using System.Drawing;
using System.Windows.Forms;

namespace SolarManagement
{
    partial class CustomerControl
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox searchGroup;
        private Label searchNameLabel;
        private TextBox searchNameBox;
        private Label searchTypeLabel;
        private ComboBox searchTypeCombo;
        private Label minKwLabel;
        private TextBox minKwBox;
        private Label maxKwLabel;
        private TextBox maxKwBox;
        private Button searchBtn;
        private Button resetBtn;
        private Panel bodyPanel;
        private GroupBox addCustomerGroup;
        private Panel addCustomerScrollPanel;
        private Label nameLabel;
        private TextBox nameBox;
        private Label phoneLabel;
        private TextBox phoneBox;
        private Label emailLabel;
        private TextBox emailBox;
        private Label addressLabel;
        private TextBox addressBox;
        private Label systemTypeLabel;
        private ComboBox systemTypeCombo;
        private Label capacityLabel;
        private TextBox capacityBox;
        private Label inverterLabel;
        private TextBox inverterBox;
        private Label panelsLabel;
        private TextBox panelsBox;
        private Label estimatedPriceLabel;
        private Label formErrorLabel;
        private Button addCustomerBtn;
        private Button clearBtn;
        private GroupBox listGroup;
        private Panel listToolbar;
        private Button deleteSelectedBtn;
        private Button exportTxtBtn;
        private DataGridView customersGrid;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colSystemType;
        private DataGridViewTextBoxColumn colCapacity;
        private DataGridViewTextBoxColumn colInverter;
        private DataGridViewTextBoxColumn colPanels;
        private DataGridViewTextBoxColumn colPrice;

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
            this.searchGroup = new GroupBox();
            this.searchNameLabel = new Label();
            this.searchNameBox = new TextBox();
            this.searchTypeLabel = new Label();
            this.searchTypeCombo = new ComboBox();
            this.minKwLabel = new Label();
            this.minKwBox = new TextBox();
            this.maxKwLabel = new Label();
            this.maxKwBox = new TextBox();
            this.searchBtn = new Button();
            this.resetBtn = new Button();
            this.bodyPanel = new Panel();
            this.addCustomerGroup = new GroupBox();
            this.addCustomerScrollPanel = new Panel();
            this.nameLabel = new Label();
            this.nameBox = new TextBox();
            this.phoneLabel = new Label();
            this.phoneBox = new TextBox();
            this.emailLabel = new Label();
            this.emailBox = new TextBox();
            this.addressLabel = new Label();
            this.addressBox = new TextBox();
            this.systemTypeLabel = new Label();
            this.systemTypeCombo = new ComboBox();
            this.capacityLabel = new Label();
            this.capacityBox = new TextBox();
            this.inverterLabel = new Label();
            this.inverterBox = new TextBox();
            this.panelsLabel = new Label();
            this.panelsBox = new TextBox();
            this.estimatedPriceLabel = new Label();
            this.formErrorLabel = new Label();
            this.addCustomerBtn = new Button();
            this.clearBtn = new Button();
            this.listGroup = new GroupBox();
            this.listToolbar = new Panel();
            this.deleteSelectedBtn = new Button();
            this.exportTxtBtn = new Button();
            this.customersGrid = new DataGridView();
            this.colName = new DataGridViewTextBoxColumn();
            this.colPhone = new DataGridViewTextBoxColumn();
            this.colEmail = new DataGridViewTextBoxColumn();
            this.colSystemType = new DataGridViewTextBoxColumn();
            this.colCapacity = new DataGridViewTextBoxColumn();
            this.colInverter = new DataGridViewTextBoxColumn();
            this.colPanels = new DataGridViewTextBoxColumn();
            this.colPrice = new DataGridViewTextBoxColumn();

            this.searchGroup.SuspendLayout();
            this.bodyPanel.SuspendLayout();
            this.addCustomerGroup.SuspendLayout();
            this.addCustomerScrollPanel.SuspendLayout();
            this.listGroup.SuspendLayout();
            this.listToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.customersGrid)).BeginInit();
            this.SuspendLayout();

            // searchGroup
            this.searchGroup.BackColor = Color.White;
            this.searchGroup.Dock = DockStyle.Top;
            this.searchGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.searchGroup.ForeColor = Color.FromArgb(27, 42, 74);
            this.searchGroup.Height = 82;
            this.searchGroup.Name = "searchGroup";
            this.searchGroup.Text = "Search & Filter Customers";
            this.searchGroup.Controls.Add(this.resetBtn);
            this.searchGroup.Controls.Add(this.searchBtn);
            this.searchGroup.Controls.Add(this.maxKwBox);
            this.searchGroup.Controls.Add(this.maxKwLabel);
            this.searchGroup.Controls.Add(this.minKwBox);
            this.searchGroup.Controls.Add(this.minKwLabel);
            this.searchGroup.Controls.Add(this.searchTypeCombo);
            this.searchGroup.Controls.Add(this.searchTypeLabel);
            this.searchGroup.Controls.Add(this.searchNameBox);
            this.searchGroup.Controls.Add(this.searchNameLabel);

            this.searchNameLabel.AutoSize = true;
            this.searchNameLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.searchNameLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.searchNameLabel.Location = new Point(14, 24);
            this.searchNameLabel.Text = "Search by Name";

            this.searchNameBox.BorderStyle = BorderStyle.FixedSingle;
            this.searchNameBox.Font = new Font("Segoe UI", 9.5F);
            this.searchNameBox.Location = new Point(14, 44);
            this.searchNameBox.PlaceholderText = "Enter customer name...";
            this.searchNameBox.Size = new Size(220, 26);

            this.searchTypeLabel.AutoSize = true;
            this.searchTypeLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.searchTypeLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.searchTypeLabel.Location = new Point(248, 24);
            this.searchTypeLabel.Text = "System Type";

            this.searchTypeCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.searchTypeCombo.Font = new Font("Segoe UI", 9.5F);
            this.searchTypeCombo.Items.AddRange(new object[] { "All", "Residential", "Commercial", "Industrial" });
            this.searchTypeCombo.Location = new Point(248, 44);
            this.searchTypeCombo.Size = new Size(150, 24);
            this.searchTypeCombo.SelectedIndex = 0;

            this.minKwLabel.AutoSize = true;
            this.minKwLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.minKwLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.minKwLabel.Location = new Point(412, 24);
            this.minKwLabel.Text = "Min KW";

            this.minKwBox.BorderStyle = BorderStyle.FixedSingle;
            this.minKwBox.Font = new Font("Segoe UI", 9.5F);
            this.minKwBox.Location = new Point(412, 44);
            this.minKwBox.PlaceholderText = "1";
            this.minKwBox.Size = new Size(80, 26);

            this.maxKwLabel.AutoSize = true;
            this.maxKwLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.maxKwLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.maxKwLabel.Location = new Point(504, 24);
            this.maxKwLabel.Text = "Max KW";

            this.maxKwBox.BorderStyle = BorderStyle.FixedSingle;
            this.maxKwBox.Font = new Font("Segoe UI", 9.5F);
            this.maxKwBox.Location = new Point(504, 44);
            this.maxKwBox.PlaceholderText = "100";
            this.maxKwBox.Size = new Size(80, 26);

            this.searchBtn.Location = new Point(600, 40);
            this.searchBtn.Name = "searchBtn";
            this.searchBtn.Size = new Size(100, 32);
            this.searchBtn.Text = "Search";
            this.searchBtn.Click += new System.EventHandler(this.searchBtn_Click);

            this.resetBtn.Location = new Point(710, 40);
            this.resetBtn.Name = "resetBtn";
            this.resetBtn.Size = new Size(92, 32);
            this.resetBtn.Text = "Reset";
            this.resetBtn.Click += new System.EventHandler(this.resetBtn_Click);

            // bodyPanel
            this.bodyPanel.Dock = DockStyle.Fill;
            this.bodyPanel.Padding = new Padding(0, 12, 0, 0);
            this.bodyPanel.Controls.Add(this.listGroup);
            this.bodyPanel.Controls.Add(this.addCustomerGroup);

            // addCustomerGroup
            this.addCustomerGroup.BackColor = Color.White;
            this.addCustomerGroup.Dock = DockStyle.Left;
            this.addCustomerGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.addCustomerGroup.ForeColor = Color.FromArgb(27, 42, 74);
            this.addCustomerGroup.Text = "Add Customer";
            this.addCustomerGroup.Width = 365;
            this.addCustomerGroup.Controls.Add(this.addCustomerScrollPanel);

            // addCustomerScrollPanel
            this.addCustomerScrollPanel.AutoScroll = true;
            this.addCustomerScrollPanel.BackColor = Color.White;
            this.addCustomerScrollPanel.Dock = DockStyle.Fill;
            this.addCustomerScrollPanel.Controls.Add(this.clearBtn);
            this.addCustomerScrollPanel.Controls.Add(this.addCustomerBtn);
            this.addCustomerScrollPanel.Controls.Add(this.formErrorLabel);
            this.addCustomerScrollPanel.Controls.Add(this.estimatedPriceLabel);
            this.addCustomerScrollPanel.Controls.Add(this.panelsBox);
            this.addCustomerScrollPanel.Controls.Add(this.panelsLabel);
            this.addCustomerScrollPanel.Controls.Add(this.inverterBox);
            this.addCustomerScrollPanel.Controls.Add(this.inverterLabel);
            this.addCustomerScrollPanel.Controls.Add(this.capacityBox);
            this.addCustomerScrollPanel.Controls.Add(this.capacityLabel);
            this.addCustomerScrollPanel.Controls.Add(this.systemTypeCombo);
            this.addCustomerScrollPanel.Controls.Add(this.systemTypeLabel);
            this.addCustomerScrollPanel.Controls.Add(this.addressBox);
            this.addCustomerScrollPanel.Controls.Add(this.addressLabel);
            this.addCustomerScrollPanel.Controls.Add(this.emailBox);
            this.addCustomerScrollPanel.Controls.Add(this.emailLabel);
            this.addCustomerScrollPanel.Controls.Add(this.phoneBox);
            this.addCustomerScrollPanel.Controls.Add(this.phoneLabel);
            this.addCustomerScrollPanel.Controls.Add(this.nameBox);
            this.addCustomerScrollPanel.Controls.Add(this.nameLabel);

            int fx = 14;
            int fw = 315;

            this.nameLabel.AutoSize = true;
            this.nameLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.nameLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.nameLabel.Location = new Point(fx, 8);
            this.nameLabel.Text = "Name";

            this.nameBox.BorderStyle = BorderStyle.FixedSingle;
            this.nameBox.Font = new Font("Segoe UI", 9.5F);
            this.nameBox.Location = new Point(fx, 26);
            this.nameBox.PlaceholderText = "Full name";
            this.nameBox.Size = new Size(fw, 26);

            this.phoneLabel.AutoSize = true;
            this.phoneLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.phoneLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.phoneLabel.Location = new Point(fx, 58);
            this.phoneLabel.Text = "Phone (11 digits)";

            this.phoneBox.BorderStyle = BorderStyle.FixedSingle;
            this.phoneBox.Font = new Font("Segoe UI", 9.5F);
            this.phoneBox.Location = new Point(fx, 76);
            this.phoneBox.PlaceholderText = "03001234567";
            this.phoneBox.Size = new Size(fw, 26);

            this.emailLabel.AutoSize = true;
            this.emailLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.emailLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.emailLabel.Location = new Point(fx, 108);
            this.emailLabel.Text = "Email";

            this.emailBox.BorderStyle = BorderStyle.FixedSingle;
            this.emailBox.Font = new Font("Segoe UI", 9.5F);
            this.emailBox.Location = new Point(fx, 126);
            this.emailBox.PlaceholderText = "name@domain.pk";
            this.emailBox.Size = new Size(fw, 26);

            this.addressLabel.AutoSize = true;
            this.addressLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.addressLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.addressLabel.Location = new Point(fx, 158);
            this.addressLabel.Text = "Address";

            this.addressBox.BorderStyle = BorderStyle.FixedSingle;
            this.addressBox.Font = new Font("Segoe UI", 9.5F);
            this.addressBox.Location = new Point(fx, 176);
            this.addressBox.PlaceholderText = "Street, Sector, City";
            this.addressBox.Size = new Size(fw, 26);

            this.systemTypeLabel.AutoSize = true;
            this.systemTypeLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.systemTypeLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.systemTypeLabel.Location = new Point(fx, 208);
            this.systemTypeLabel.Text = "System Type";

            this.systemTypeCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.systemTypeCombo.Font = new Font("Segoe UI", 9.5F);
            this.systemTypeCombo.Items.AddRange(new object[] { "Residential", "Commercial", "Industrial" });
            this.systemTypeCombo.Location = new Point(fx, 226);
            this.systemTypeCombo.Size = new Size(fw, 24);
            this.systemTypeCombo.SelectedIndex = 0;

            this.capacityLabel.AutoSize = true;
            this.capacityLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.capacityLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.capacityLabel.Location = new Point(fx, 256);
            this.capacityLabel.Text = "Capacity (1-100 KW)";

            this.capacityBox.BorderStyle = BorderStyle.FixedSingle;
            this.capacityBox.Font = new Font("Segoe UI", 9.5F);
            this.capacityBox.Location = new Point(fx, 274);
            this.capacityBox.PlaceholderText = "e.g. 5";
            this.capacityBox.Size = new Size(fw, 26);
            this.capacityBox.KeyUp += new KeyEventHandler(this.capacityBox_KeyUp);
            this.capacityBox.TextChanged += new System.EventHandler(this.capacityBox_TextChanged);

            this.inverterLabel.AutoSize = true;
            this.inverterLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.inverterLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.inverterLabel.Location = new Point(fx, 306);
            this.inverterLabel.Text = "Inverter Capacity";

            this.inverterBox.BorderStyle = BorderStyle.FixedSingle;
            this.inverterBox.Font = new Font("Segoe UI", 9.5F);
            this.inverterBox.Location = new Point(fx, 324);
            this.inverterBox.PlaceholderText = "e.g. 5KW";
            this.inverterBox.Size = new Size(fw, 26);

            this.panelsLabel.AutoSize = true;
            this.panelsLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.panelsLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.panelsLabel.Location = new Point(fx, 356);
            this.panelsLabel.Text = "Solar Panels Model";

            this.panelsBox.BorderStyle = BorderStyle.FixedSingle;
            this.panelsBox.Font = new Font("Segoe UI", 9.5F);
            this.panelsBox.Location = new Point(fx, 374);
            this.panelsBox.PlaceholderText = "e.g. Longi 550W";
            this.panelsBox.Size = new Size(fw, 26);

            this.estimatedPriceLabel.BackColor = Color.FromArgb(248, 250, 252);
            this.estimatedPriceLabel.BorderStyle = BorderStyle.FixedSingle;
            this.estimatedPriceLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.estimatedPriceLabel.ForeColor = Color.FromArgb(230, 126, 34);
            this.estimatedPriceLabel.Location = new Point(fx, 408);
            this.estimatedPriceLabel.Size = new Size(fw, 32);
            this.estimatedPriceLabel.Text = "Estimated Project Price: 0 PKR";
            this.estimatedPriceLabel.TextAlign = ContentAlignment.MiddleLeft;
            this.estimatedPriceLabel.Padding = new Padding(8, 0, 8, 0);

            this.formErrorLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.formErrorLabel.ForeColor = Color.FromArgb(220, 38, 38);
            this.formErrorLabel.Location = new Point(fx, 446);
            this.formErrorLabel.Size = new Size(fw, 30);
            this.formErrorLabel.Text = "";

            this.addCustomerBtn.Location = new Point(fx, 480);
            this.addCustomerBtn.Size = new Size(200, 36);
            this.addCustomerBtn.Text = "Add Customer";
            this.addCustomerBtn.Click += new System.EventHandler(this.addCustomerBtn_Click);

            this.clearBtn.Location = new Point(fx + 210, 480);
            this.clearBtn.Size = new Size(105, 36);
            this.clearBtn.Text = "Clear";
            this.clearBtn.Click += new System.EventHandler(this.clearBtn_Click);

            // listGroup
            this.listGroup.BackColor = Color.White;
            this.listGroup.Dock = DockStyle.Fill;
            this.listGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.listGroup.ForeColor = Color.FromArgb(27, 42, 74);
            this.listGroup.Padding = new Padding(12);
            this.listGroup.Text = "All Customers";
            this.listGroup.Controls.Add(this.customersGrid);
            this.listGroup.Controls.Add(this.listToolbar);

            // listToolbar
            this.listToolbar.Dock = DockStyle.Top;
            this.listToolbar.Height = 44;
            this.listToolbar.Controls.Add(this.exportTxtBtn);
            this.listToolbar.Controls.Add(this.deleteSelectedBtn);

            this.deleteSelectedBtn.Location = new Point(0, 4);
            this.deleteSelectedBtn.Size = new Size(140, 34);
            this.deleteSelectedBtn.Text = "Delete Selected";
            this.deleteSelectedBtn.Click += new System.EventHandler(this.deleteSelectedBtn_Click);

            this.exportTxtBtn.Location = new Point(150, 4);
            this.exportTxtBtn.Size = new Size(134, 34);
            this.exportTxtBtn.Text = "Export to TXT";
            this.exportTxtBtn.Click += new System.EventHandler(this.exportTxtBtn_Click);

            // customersGrid
            this.customersGrid.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colName,
                this.colPhone,
                this.colEmail,
                this.colSystemType,
                this.colCapacity,
                this.colInverter,
                this.colPanels,
                this.colPrice
            });
            this.customersGrid.Dock = DockStyle.Fill;

            this.colName.HeaderText = "Name";
            this.colPhone.HeaderText = "Phone";
            this.colEmail.HeaderText = "Email";
            this.colSystemType.HeaderText = "System Type";
            this.colCapacity.HeaderText = "Capacity (KW)";
            this.colCapacity.FillWeight = 80;
            this.colInverter.HeaderText = "Inverter";
            this.colInverter.FillWeight = 75;
            this.colPanels.HeaderText = "Solar Panels";
            this.colPrice.HeaderText = "Project Price (PKR)";

            // CustomerControl
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.Controls.Add(this.bodyPanel);
            this.Controls.Add(this.searchGroup);
            this.Name = "CustomerControl";
            this.Size = new Size(1012, 647);

            this.searchGroup.ResumeLayout(false);
            this.searchGroup.PerformLayout();
            this.bodyPanel.ResumeLayout(false);
            this.addCustomerScrollPanel.ResumeLayout(false);
            this.addCustomerScrollPanel.PerformLayout();
            this.addCustomerGroup.ResumeLayout(false);
            this.listGroup.ResumeLayout(false);
            this.listToolbar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.customersGrid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
