using System.Drawing;
using System.Windows.Forms;

namespace SolarManagement
{
    partial class CustomerPortalForm
    {
        private System.ComponentModel.IContainer components = null;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private Panel sidebarPanel;
        private Label sidebarTitleLabel;
        private Button navEstimatorBtn;
        private Button navOrdersBtn;
        private Button navLogoutBtn;
        private Panel headerPanel;
        private Panel headerBorder;
        private Label welcomeLabel;
        private Label userMetaLabel;
        private Panel contentPanel;
        private GroupBox estimatorGroup;
        private Label capacityLabel;
        private TextBox capacityBox;
        private Button estimateBtn;
        private Label errorLabel;
        private TableLayoutPanel cardsLayout;
        private Panel cardPanels;
        private Label lblPanelsTitle;
        private Label lblPanels;
        private Panel cardInverters;
        private Label lblInvertersTitle;
        private Label lblInverters;
        private Panel cardBatteries;
        private Label lblBatteriesTitle;
        private Label lblBatteries;
        private Panel cardPrice;
        private Label lblPriceTitle;
        private Label lblPrice;
        private GroupBox myOrdersGroup;
        private DataGridView myOrdersGrid;
        private DataGridViewTextBoxColumn colOrderNum;
        private DataGridViewTextBoxColumn colProduct;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colTotal;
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
            this.statusStrip = new StatusStrip();
            this.statusLabel = new ToolStripStatusLabel();
            this.sidebarPanel = new Panel();
            this.sidebarTitleLabel = new Label();
            this.navEstimatorBtn = new Button();
            this.navOrdersBtn = new Button();
            this.navLogoutBtn = new Button();
            this.headerPanel = new Panel();
            this.headerBorder = new Panel();
            this.welcomeLabel = new Label();
            this.userMetaLabel = new Label();
            this.contentPanel = new Panel();
            this.estimatorGroup = new GroupBox();
            this.capacityLabel = new Label();
            this.capacityBox = new TextBox();
            this.estimateBtn = new Button();
            this.errorLabel = new Label();
            this.cardsLayout = new TableLayoutPanel();
            this.cardPanels = new Panel();
            this.lblPanelsTitle = new Label();
            this.lblPanels = new Label();
            this.cardInverters = new Panel();
            this.lblInvertersTitle = new Label();
            this.lblInverters = new Label();
            this.cardBatteries = new Panel();
            this.lblBatteriesTitle = new Label();
            this.lblBatteries = new Label();
            this.cardPrice = new Panel();
            this.lblPriceTitle = new Label();
            this.lblPrice = new Label();
            this.myOrdersGroup = new GroupBox();
            this.myOrdersGrid = new DataGridView();
            this.colOrderNum = new DataGridViewTextBoxColumn();
            this.colProduct = new DataGridViewTextBoxColumn();
            this.colQuantity = new DataGridViewTextBoxColumn();
            this.colTotal = new DataGridViewTextBoxColumn();
            this.colStatus = new DataGridViewTextBoxColumn();

            this.statusStrip.SuspendLayout();
            this.sidebarPanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.estimatorGroup.SuspendLayout();
            this.cardsLayout.SuspendLayout();
            this.cardPanels.SuspendLayout();
            this.cardInverters.SuspendLayout();
            this.cardBatteries.SuspendLayout();
            this.cardPrice.SuspendLayout();
            this.myOrdersGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.myOrdersGrid)).BeginInit();
            this.SuspendLayout();

            // statusStrip
            this.statusStrip.BackColor = Color.White;
            this.statusStrip.Items.AddRange(new ToolStripItem[] { this.statusLabel });
            this.statusStrip.Dock = DockStyle.Bottom;
            this.statusStrip.SizingGrip = false;
            this.statusLabel.ForeColor = Color.FromArgb(100, 116, 139);
            this.statusLabel.Text = "Ready | SQL Server (SolarManagementDB) | Role: Customer";

            // sidebarTitleLabel
            this.sidebarTitleLabel.Dock = DockStyle.Top;
            this.sidebarTitleLabel.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            this.sidebarTitleLabel.ForeColor = Color.White;
            this.sidebarTitleLabel.Height = 76;
            this.sidebarTitleLabel.Padding = new Padding(16, 18, 8, 8);
            this.sidebarTitleLabel.Text = "SOLAR\r\nCUSTOMER PORTAL";

            // navEstimatorBtn
            this.navEstimatorBtn.Dock = DockStyle.Top;
            this.navEstimatorBtn.Height = 46;
            this.navEstimatorBtn.Text = "Solar Price Estimator";
            this.navEstimatorBtn.Click += new System.EventHandler(this.navEstimatorBtn_Click);

            // navOrdersBtn
            this.navOrdersBtn.Dock = DockStyle.Top;
            this.navOrdersBtn.Height = 46;
            this.navOrdersBtn.Text = "My Orders";
            this.navOrdersBtn.Click += new System.EventHandler(this.navOrdersBtn_Click);

            // navLogoutBtn
            this.navLogoutBtn.Dock = DockStyle.Bottom;
            this.navLogoutBtn.Height = 46;
            this.navLogoutBtn.Text = "Logout";
            this.navLogoutBtn.Click += new System.EventHandler(this.navLogoutBtn_Click);

            // sidebarPanel
            this.sidebarPanel.BackColor = Color.FromArgb(27, 42, 74);
            this.sidebarPanel.Dock = DockStyle.Left;
            this.sidebarPanel.Width = 200;
            this.sidebarPanel.Controls.Add(this.navOrdersBtn);
            this.sidebarPanel.Controls.Add(this.navEstimatorBtn);
            this.sidebarPanel.Controls.Add(this.sidebarTitleLabel);
            this.sidebarPanel.Controls.Add(this.navLogoutBtn);

            // headerPanel
            this.headerPanel.BackColor = Color.White;
            this.headerPanel.Dock = DockStyle.Top;
            this.headerPanel.Height = 60;
            this.headerPanel.Controls.Add(this.userMetaLabel);
            this.headerPanel.Controls.Add(this.welcomeLabel);
            this.headerPanel.Controls.Add(this.headerBorder);

            this.headerBorder.BackColor = Color.FromArgb(217, 226, 236);
            this.headerBorder.Dock = DockStyle.Bottom;
            this.headerBorder.Height = 1;

            this.welcomeLabel.AutoSize = true;
            this.welcomeLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.welcomeLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.welcomeLabel.Location = new Point(20, 15);
            this.welcomeLabel.Text = "Welcome!";

            this.userMetaLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.userMetaLabel.AutoSize = false;
            this.userMetaLabel.Font = new Font("Segoe UI", 9.5F);
            this.userMetaLabel.ForeColor = Color.FromArgb(100, 116, 139);
            this.userMetaLabel.Location = new Point(660, 19);
            this.userMetaLabel.Size = new Size(380, 24);
            this.userMetaLabel.TextAlign = ContentAlignment.MiddleRight;

            // contentPanel
            this.contentPanel.BackColor = Color.FromArgb(244, 246, 249);
            this.contentPanel.Dock = DockStyle.Fill;
            this.contentPanel.Padding = new Padding(16);
            this.contentPanel.Controls.Add(this.myOrdersGroup);
            this.contentPanel.Controls.Add(this.estimatorGroup);

            // estimatorGroup
            this.estimatorGroup.BackColor = Color.White;
            this.estimatorGroup.Dock = DockStyle.Top;
            this.estimatorGroup.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.estimatorGroup.ForeColor = Color.FromArgb(27, 42, 74);
            this.estimatorGroup.Height = 235;
            this.estimatorGroup.Padding = new Padding(12);
            this.estimatorGroup.Text = "Solar Price Estimator";
            this.estimatorGroup.Controls.Add(this.cardsLayout);
            this.estimatorGroup.Controls.Add(this.errorLabel);
            this.estimatorGroup.Controls.Add(this.estimateBtn);
            this.estimatorGroup.Controls.Add(this.capacityBox);
            this.estimatorGroup.Controls.Add(this.capacityLabel);

            this.capacityLabel.AutoSize = true;
            this.capacityLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.capacityLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.capacityLabel.Location = new Point(16, 30);
            this.capacityLabel.Text = "System Capacity (1 - 100 KW):";

            this.capacityBox.BorderStyle = BorderStyle.FixedSingle;
            this.capacityBox.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.capacityBox.Location = new Point(220, 26);
            this.capacityBox.Size = new Size(130, 29);
            this.capacityBox.Text = "5";
            this.capacityBox.KeyUp += new KeyEventHandler(this.capacityBox_KeyUp);
            this.capacityBox.TextChanged += new System.EventHandler(this.capacityBox_TextChanged);

            this.estimateBtn.Location = new Point(362, 26);
            this.estimateBtn.Size = new Size(116, 29);
            this.estimateBtn.Text = "Estimate";
            this.estimateBtn.Click += new System.EventHandler(this.estimateBtn_Click);

            this.errorLabel.AutoSize = true;
            this.errorLabel.Font = new Font("Segoe UI", 9F);
            this.errorLabel.ForeColor = Color.FromArgb(220, 38, 38);
            this.errorLabel.Location = new Point(492, 31);
            this.errorLabel.Text = "";

            // cardsLayout
            this.cardsLayout.ColumnCount = 4;
            this.cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.cardsLayout.Location = new Point(16, 72);
            this.cardsLayout.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cardsLayout.RowCount = 1;
            this.cardsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.cardsLayout.Size = new Size(998, 138);
            this.cardsLayout.Controls.Add(this.cardPanels, 0, 0);
            this.cardsLayout.Controls.Add(this.cardInverters, 1, 0);
            this.cardsLayout.Controls.Add(this.cardBatteries, 2, 0);
            this.cardsLayout.Controls.Add(this.cardPrice, 3, 0);

            this.cardPanels.BackColor = Color.FromArgb(248, 250, 252);
            this.cardPanels.BorderStyle = BorderStyle.FixedSingle;
            this.cardPanels.Dock = DockStyle.Fill;
            this.cardPanels.Margin = new Padding(0, 0, 8, 0);
            this.cardPanels.Controls.Add(this.lblPanels);
            this.cardPanels.Controls.Add(this.lblPanelsTitle);
            this.lblPanelsTitle.AutoSize = true;
            this.lblPanelsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblPanelsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblPanelsTitle.Location = new Point(14, 18);
            this.lblPanelsTitle.Text = "Solar Panels (550W)";
            this.lblPanels.AutoSize = true;
            this.lblPanels.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblPanels.ForeColor = Color.FromArgb(27, 42, 74);
            this.lblPanels.Location = new Point(12, 52);
            this.lblPanels.Text = "0";

            this.cardInverters.BackColor = Color.FromArgb(248, 250, 252);
            this.cardInverters.BorderStyle = BorderStyle.FixedSingle;
            this.cardInverters.Dock = DockStyle.Fill;
            this.cardInverters.Margin = new Padding(4, 0, 8, 0);
            this.cardInverters.Controls.Add(this.lblInverters);
            this.cardInverters.Controls.Add(this.lblInvertersTitle);
            this.lblInvertersTitle.AutoSize = true;
            this.lblInvertersTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblInvertersTitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblInvertersTitle.Location = new Point(14, 18);
            this.lblInvertersTitle.Text = "Inverters (5KW)";
            this.lblInverters.AutoSize = true;
            this.lblInverters.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblInverters.ForeColor = Color.FromArgb(27, 42, 74);
            this.lblInverters.Location = new Point(12, 52);
            this.lblInverters.Text = "0";

            this.cardBatteries.BackColor = Color.FromArgb(248, 250, 252);
            this.cardBatteries.BorderStyle = BorderStyle.FixedSingle;
            this.cardBatteries.Dock = DockStyle.Fill;
            this.cardBatteries.Margin = new Padding(4, 0, 8, 0);
            this.cardBatteries.Controls.Add(this.lblBatteries);
            this.cardBatteries.Controls.Add(this.lblBatteriesTitle);
            this.lblBatteriesTitle.AutoSize = true;
            this.lblBatteriesTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblBatteriesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblBatteriesTitle.Location = new Point(14, 18);
            this.lblBatteriesTitle.Text = "Batteries (1 per KW)";
            this.lblBatteries.AutoSize = true;
            this.lblBatteries.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblBatteries.ForeColor = Color.FromArgb(27, 42, 74);
            this.lblBatteries.Location = new Point(12, 52);
            this.lblBatteries.Text = "0";

            this.cardPrice.BackColor = Color.FromArgb(27, 42, 74);
            this.cardPrice.BorderStyle = BorderStyle.FixedSingle;
            this.cardPrice.Dock = DockStyle.Fill;
            this.cardPrice.Margin = new Padding(4, 0, 0, 0);
            this.cardPrice.Controls.Add(this.lblPrice);
            this.cardPrice.Controls.Add(this.lblPriceTitle);
            this.lblPriceTitle.AutoSize = true;
            this.lblPriceTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblPriceTitle.ForeColor = Color.FromArgb(230, 126, 34);
            this.lblPriceTitle.Location = new Point(14, 18);
            this.lblPriceTitle.Text = "Estimated Price (PKR)";
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.lblPrice.ForeColor = Color.White;
            this.lblPrice.Location = new Point(12, 54);
            this.lblPrice.Text = "0 PKR";

            // myOrdersGroup
            this.myOrdersGroup.BackColor = Color.White;
            this.myOrdersGroup.Dock = DockStyle.Fill;
            this.myOrdersGroup.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.myOrdersGroup.ForeColor = Color.FromArgb(27, 42, 74);
            this.myOrdersGroup.Padding = new Padding(12);
            this.myOrdersGroup.Text = "My Orders";
            this.myOrdersGroup.Controls.Add(this.myOrdersGrid);

            this.myOrdersGrid.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colOrderNum,
                this.colProduct,
                this.colQuantity,
                this.colTotal,
                this.colStatus
            });
            this.myOrdersGrid.Dock = DockStyle.Fill;

            this.colOrderNum.HeaderText = "Order #";
            this.colOrderNum.FillWeight = 70;
            this.colProduct.HeaderText = "Product";
            this.colProduct.FillWeight = 160;
            this.colQuantity.HeaderText = "Quantity";
            this.colQuantity.FillWeight = 70;
            this.colTotal.HeaderText = "Total Price (PKR)";
            this.colTotal.FillWeight = 100;
            this.colStatus.HeaderText = "Status";
            this.colStatus.FillWeight = 80;

            // CustomerPortalForm
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ClientSize = new Size(1264, 761);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.sidebarPanel);
            this.Controls.Add(this.statusStrip);
            this.Font = new Font("Segoe UI", 9.5F);
            this.MinimumSize = new Size(1000, 650);
            this.Name = "CustomerPortalForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Solar Business Management System - Customer Portal";
            this.FormClosed += new FormClosedEventHandler(this.CustomerPortalForm_FormClosed);

            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.sidebarPanel.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.estimatorGroup.ResumeLayout(false);
            this.estimatorGroup.PerformLayout();
            this.cardsLayout.ResumeLayout(false);
            this.cardPanels.ResumeLayout(false);
            this.cardPanels.PerformLayout();
            this.cardInverters.ResumeLayout(false);
            this.cardInverters.PerformLayout();
            this.cardBatteries.ResumeLayout(false);
            this.cardBatteries.PerformLayout();
            this.cardPrice.ResumeLayout(false);
            this.cardPrice.PerformLayout();
            this.myOrdersGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.myOrdersGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
