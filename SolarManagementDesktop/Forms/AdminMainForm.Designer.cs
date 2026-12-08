using System.Drawing;
using System.Windows.Forms;

namespace SolarManagement
{
    partial class AdminMainForm
    {
        private System.ComponentModel.IContainer components = null;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private Panel sidebarPanel;
        private Panel sidebarTitlePanel;
        private Label sidebarTitleLabel;
        private Button navDashboardBtn;
        private Button navCustomersBtn;
        private Button navInventoryBtn;
        private Button navOrdersBtn;
        private Button navCalculatorBtn;
        private Button navLogoutBtn;
        private Panel headerPanel;
        private Panel headerBorderPanel;
        private Label pageTitleLabel;
        private Label userInfoLabel;
        private Panel contentPanel;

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
            this.sidebarTitlePanel = new Panel();
            this.sidebarTitleLabel = new Label();
            this.navDashboardBtn = new Button();
            this.navCustomersBtn = new Button();
            this.navInventoryBtn = new Button();
            this.navOrdersBtn = new Button();
            this.navCalculatorBtn = new Button();
            this.navLogoutBtn = new Button();
            this.headerPanel = new Panel();
            this.headerBorderPanel = new Panel();
            this.pageTitleLabel = new Label();
            this.userInfoLabel = new Label();
            this.contentPanel = new Panel();

            this.statusStrip.SuspendLayout();
            this.sidebarPanel.SuspendLayout();
            this.sidebarTitlePanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();

            // statusStrip
            this.statusStrip.BackColor = Color.White;
            this.statusStrip.Items.AddRange(new ToolStripItem[] { this.statusLabel });
            this.statusStrip.Location = new Point(0, 739);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new Size(1264, 22);
            this.statusStrip.SizingGrip = false;

            // statusLabel
            this.statusLabel.ForeColor = Color.FromArgb(100, 116, 139);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Text = "Ready | Storage: SQL Server (SolarManagementDB) | Role: Admin";

            // sidebarTitlePanel
            this.sidebarTitlePanel.BackColor = Color.FromArgb(27, 42, 74);
            this.sidebarTitlePanel.Dock = DockStyle.Top;
            this.sidebarTitlePanel.Location = new Point(0, 0);
            this.sidebarTitlePanel.Name = "sidebarTitlePanel";
            this.sidebarTitlePanel.Padding = new Padding(16, 18, 16, 16);
            this.sidebarTitlePanel.Size = new Size(220, 82);
            this.sidebarTitlePanel.Controls.Add(this.sidebarTitleLabel);

            // sidebarTitleLabel
            this.sidebarTitleLabel.Dock = DockStyle.Fill;
            this.sidebarTitleLabel.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            this.sidebarTitleLabel.ForeColor = Color.White;
            this.sidebarTitleLabel.Location = new Point(16, 18);
            this.sidebarTitleLabel.Name = "sidebarTitleLabel";
            this.sidebarTitleLabel.Text = "SOLAR BUSINESS\r\nMANAGEMENT";

            // navDashboardBtn
            this.navDashboardBtn.Dock = DockStyle.Top;
            this.navDashboardBtn.Height = 46;
            this.navDashboardBtn.Name = "navDashboardBtn";
            this.navDashboardBtn.TabIndex = 0;
            this.navDashboardBtn.Text = "Dashboard && Reports";
            this.navDashboardBtn.Click += new System.EventHandler(this.navDashboardBtn_Click);

            // navCustomersBtn
            this.navCustomersBtn.Dock = DockStyle.Top;
            this.navCustomersBtn.Height = 46;
            this.navCustomersBtn.Name = "navCustomersBtn";
            this.navCustomersBtn.TabIndex = 1;
            this.navCustomersBtn.Text = "Customer Management";
            this.navCustomersBtn.Click += new System.EventHandler(this.navCustomersBtn_Click);

            // navInventoryBtn
            this.navInventoryBtn.Dock = DockStyle.Top;
            this.navInventoryBtn.Height = 46;
            this.navInventoryBtn.Name = "navInventoryBtn";
            this.navInventoryBtn.TabIndex = 2;
            this.navInventoryBtn.Text = "Inventory Management";
            this.navInventoryBtn.Click += new System.EventHandler(this.navInventoryBtn_Click);

            // navOrdersBtn
            this.navOrdersBtn.Dock = DockStyle.Top;
            this.navOrdersBtn.Height = 46;
            this.navOrdersBtn.Name = "navOrdersBtn";
            this.navOrdersBtn.TabIndex = 3;
            this.navOrdersBtn.Text = "Orders && Invoice";
            this.navOrdersBtn.Click += new System.EventHandler(this.navOrdersBtn_Click);

            // navCalculatorBtn
            this.navCalculatorBtn.Dock = DockStyle.Top;
            this.navCalculatorBtn.Height = 46;
            this.navCalculatorBtn.Name = "navCalculatorBtn";
            this.navCalculatorBtn.TabIndex = 4;
            this.navCalculatorBtn.Text = "Solar Calculator";
            this.navCalculatorBtn.Click += new System.EventHandler(this.navCalculatorBtn_Click);

            // navLogoutBtn
            this.navLogoutBtn.Dock = DockStyle.Bottom;
            this.navLogoutBtn.Height = 46;
            this.navLogoutBtn.Name = "navLogoutBtn";
            this.navLogoutBtn.TabIndex = 5;
            this.navLogoutBtn.Text = "Logout";
            this.navLogoutBtn.Click += new System.EventHandler(this.navLogoutBtn_Click);

            // sidebarPanel (add Top-docked controls in reverse visual order so Dock=Top stacks cleanly)
            this.sidebarPanel.BackColor = Color.FromArgb(27, 42, 74);
            this.sidebarPanel.Dock = DockStyle.Left;
            this.sidebarPanel.Location = new Point(0, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new Size(220, 739);
            this.sidebarPanel.TabIndex = 0;
            this.sidebarPanel.Controls.Add(this.navCalculatorBtn);
            this.sidebarPanel.Controls.Add(this.navOrdersBtn);
            this.sidebarPanel.Controls.Add(this.navInventoryBtn);
            this.sidebarPanel.Controls.Add(this.navCustomersBtn);
            this.sidebarPanel.Controls.Add(this.navDashboardBtn);
            this.sidebarPanel.Controls.Add(this.sidebarTitlePanel);
            this.sidebarPanel.Controls.Add(this.navLogoutBtn);

            // headerPanel
            this.headerPanel.BackColor = Color.White;
            this.headerPanel.Dock = DockStyle.Top;
            this.headerPanel.Location = new Point(220, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new Size(1044, 60);
            this.headerPanel.TabIndex = 1;
            this.headerPanel.Controls.Add(this.userInfoLabel);
            this.headerPanel.Controls.Add(this.pageTitleLabel);
            this.headerPanel.Controls.Add(this.headerBorderPanel);

            // headerBorderPanel
            this.headerBorderPanel.BackColor = Color.FromArgb(217, 226, 236);
            this.headerBorderPanel.Dock = DockStyle.Bottom;
            this.headerBorderPanel.Height = 1;
            this.headerBorderPanel.Name = "headerBorderPanel";

            // pageTitleLabel
            this.pageTitleLabel.AutoSize = true;
            this.pageTitleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.pageTitleLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.pageTitleLabel.Location = new Point(20, 15);
            this.pageTitleLabel.Name = "pageTitleLabel";
            this.pageTitleLabel.Text = "Business Reports & Overview";

            // userInfoLabel
            this.userInfoLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.userInfoLabel.AutoSize = false;
            this.userInfoLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.userInfoLabel.ForeColor = Color.FromArgb(100, 116, 139);
            this.userInfoLabel.Location = new Point(700, 19);
            this.userInfoLabel.Name = "userInfoLabel";
            this.userInfoLabel.Size = new Size(324, 24);
            this.userInfoLabel.Text = "Logged in as: Administrator (Admin)";
            this.userInfoLabel.TextAlign = ContentAlignment.MiddleRight;

            // contentPanel
            this.contentPanel.BackColor = Color.FromArgb(244, 246, 249);
            this.contentPanel.Dock = DockStyle.Fill;
            this.contentPanel.Location = new Point(220, 60);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new Padding(16);
            this.contentPanel.Size = new Size(1044, 679);
            this.contentPanel.TabIndex = 2;

            // AdminMainForm
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ClientSize = new Size(1264, 761);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.sidebarPanel);
            this.Controls.Add(this.statusStrip);
            this.Font = new Font("Segoe UI", 9.5F);
            this.MinimumSize = new Size(1100, 700);
            this.Name = "AdminMainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Solar Business Management System";
            this.FormClosed += new FormClosedEventHandler(this.AdminMainForm_FormClosed);

            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.sidebarPanel.ResumeLayout(false);
            this.sidebarTitlePanel.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
