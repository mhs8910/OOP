using System.Drawing;
using System.Windows.Forms;

namespace SolarManagement
{
    partial class SolarCalculatorControl
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox inputGroup;
        private Label capacityPromptLabel;
        private TextBox capacityBox;
        private Label hintLabel;
        private Button calculateBtn;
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
        private Label unitRatesLabel;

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
            this.inputGroup = new GroupBox();
            this.capacityPromptLabel = new Label();
            this.capacityBox = new TextBox();
            this.hintLabel = new Label();
            this.calculateBtn = new Button();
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
            this.unitRatesLabel = new Label();

            this.inputGroup.SuspendLayout();
            this.cardsLayout.SuspendLayout();
            this.cardPanels.SuspendLayout();
            this.cardInverters.SuspendLayout();
            this.cardBatteries.SuspendLayout();
            this.cardPrice.SuspendLayout();
            this.SuspendLayout();

            // inputGroup
            this.inputGroup.BackColor = Color.White;
            this.inputGroup.Dock = DockStyle.Top;
            this.inputGroup.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.inputGroup.ForeColor = Color.FromArgb(27, 42, 74);
            this.inputGroup.Height = 128;
            this.inputGroup.Text = "Enter Required Solar Capacity";
            this.inputGroup.Controls.Add(this.errorLabel);
            this.inputGroup.Controls.Add(this.calculateBtn);
            this.inputGroup.Controls.Add(this.hintLabel);
            this.inputGroup.Controls.Add(this.capacityBox);
            this.inputGroup.Controls.Add(this.capacityPromptLabel);

            this.capacityPromptLabel.AutoSize = true;
            this.capacityPromptLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.capacityPromptLabel.ForeColor = Color.FromArgb(31, 41, 55);
            this.capacityPromptLabel.Location = new Point(20, 32);
            this.capacityPromptLabel.Text = "System Capacity (1 - 100 KW)";

            this.capacityBox.BorderStyle = BorderStyle.FixedSingle;
            this.capacityBox.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.capacityBox.Location = new Point(20, 56);
            this.capacityBox.PlaceholderText = "10";
            this.capacityBox.Size = new Size(220, 34);
            this.capacityBox.Text = "10";
            this.capacityBox.KeyUp += new KeyEventHandler(this.capacityBox_KeyUp);
            this.capacityBox.TextChanged += new System.EventHandler(this.capacityBox_TextChanged);

            this.calculateBtn.Location = new Point(256, 56);
            this.calculateBtn.Size = new Size(140, 34);
            this.calculateBtn.Text = "Calculate";
            this.calculateBtn.Click += new System.EventHandler(this.calculateBtn_Click);

            this.hintLabel.AutoSize = true;
            this.hintLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.hintLabel.ForeColor = Color.FromArgb(100, 116, 139);
            this.hintLabel.Location = new Point(416, 65);
            this.hintLabel.Text = "Results update automatically as you type";

            this.errorLabel.AutoSize = true;
            this.errorLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.errorLabel.ForeColor = Color.FromArgb(220, 38, 38);
            this.errorLabel.Location = new Point(20, 98);
            this.errorLabel.Text = "";

            // cardsLayout
            this.cardsLayout.ColumnCount = 2;
            this.cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.cardsLayout.Dock = DockStyle.Fill;
            this.cardsLayout.Padding = new Padding(0, 16, 0, 12);
            this.cardsLayout.RowCount = 2;
            this.cardsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.cardsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.cardsLayout.Controls.Add(this.cardPanels, 0, 0);
            this.cardsLayout.Controls.Add(this.cardInverters, 1, 0);
            this.cardsLayout.Controls.Add(this.cardBatteries, 0, 1);
            this.cardsLayout.Controls.Add(this.cardPrice, 1, 1);

            // cardPanels
            this.cardPanels.BackColor = Color.White;
            this.cardPanels.BorderStyle = BorderStyle.FixedSingle;
            this.cardPanels.Dock = DockStyle.Fill;
            this.cardPanels.Margin = new Padding(0, 0, 8, 8);
            this.cardPanels.Controls.Add(this.lblPanels);
            this.cardPanels.Controls.Add(this.lblPanelsTitle);

            this.lblPanelsTitle.AutoSize = true;
            this.lblPanelsTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblPanelsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblPanelsTitle.Location = new Point(24, 24);
            this.lblPanelsTitle.Text = "Solar Panels Needed (550W)";

            this.lblPanels.AutoSize = true;
            this.lblPanels.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            this.lblPanels.ForeColor = Color.FromArgb(27, 42, 74);
            this.lblPanels.Location = new Point(22, 66);
            this.lblPanels.Text = "19 Panels";

            // cardInverters
            this.cardInverters.BackColor = Color.White;
            this.cardInverters.BorderStyle = BorderStyle.FixedSingle;
            this.cardInverters.Dock = DockStyle.Fill;
            this.cardInverters.Margin = new Padding(8, 0, 0, 8);
            this.cardInverters.Controls.Add(this.lblInverters);
            this.cardInverters.Controls.Add(this.lblInvertersTitle);

            this.lblInvertersTitle.AutoSize = true;
            this.lblInvertersTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblInvertersTitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblInvertersTitle.Location = new Point(24, 24);
            this.lblInvertersTitle.Text = "Inverters Needed (5KW)";

            this.lblInverters.AutoSize = true;
            this.lblInverters.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            this.lblInverters.ForeColor = Color.FromArgb(27, 42, 74);
            this.lblInverters.Location = new Point(22, 66);
            this.lblInverters.Text = "2 Inverters";

            // cardBatteries
            this.cardBatteries.BackColor = Color.White;
            this.cardBatteries.BorderStyle = BorderStyle.FixedSingle;
            this.cardBatteries.Dock = DockStyle.Fill;
            this.cardBatteries.Margin = new Padding(0, 8, 8, 0);
            this.cardBatteries.Controls.Add(this.lblBatteries);
            this.cardBatteries.Controls.Add(this.lblBatteriesTitle);

            this.lblBatteriesTitle.AutoSize = true;
            this.lblBatteriesTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblBatteriesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblBatteriesTitle.Location = new Point(24, 24);
            this.lblBatteriesTitle.Text = "Batteries Needed (1 per KW)";

            this.lblBatteries.AutoSize = true;
            this.lblBatteries.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            this.lblBatteries.ForeColor = Color.FromArgb(27, 42, 74);
            this.lblBatteries.Location = new Point(22, 66);
            this.lblBatteries.Text = "10 Batteries";

            // cardPrice
            this.cardPrice.BackColor = Color.FromArgb(27, 42, 74);
            this.cardPrice.BorderStyle = BorderStyle.FixedSingle;
            this.cardPrice.Dock = DockStyle.Fill;
            this.cardPrice.Margin = new Padding(8, 8, 0, 0);
            this.cardPrice.Controls.Add(this.lblPrice);
            this.cardPrice.Controls.Add(this.lblPriceTitle);

            this.lblPriceTitle.AutoSize = true;
            this.lblPriceTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblPriceTitle.ForeColor = Color.FromArgb(230, 126, 34);
            this.lblPriceTitle.Location = new Point(24, 24);
            this.lblPriceTitle.Text = "Estimated Project Price";

            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            this.lblPrice.ForeColor = Color.White;
            this.lblPrice.Location = new Point(22, 66);
            this.lblPrice.Text = "120,450 PKR";

            // unitRatesLabel
            this.unitRatesLabel.BackColor = Color.White;
            this.unitRatesLabel.BorderStyle = BorderStyle.FixedSingle;
            this.unitRatesLabel.Dock = DockStyle.Bottom;
            this.unitRatesLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.unitRatesLabel.ForeColor = Color.FromArgb(100, 116, 139);
            this.unitRatesLabel.Height = 38;
            this.unitRatesLabel.Text = "Unit Rates:  Panel = 550 PKR   |   Inverter = 5,000 PKR   |   Battery = 10,000 PKR";
            this.unitRatesLabel.TextAlign = ContentAlignment.MiddleCenter;

            // SolarCalculatorControl
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.Controls.Add(this.cardsLayout);
            this.Controls.Add(this.unitRatesLabel);
            this.Controls.Add(this.inputGroup);
            this.Name = "SolarCalculatorControl";
            this.Size = new Size(1012, 647);

            this.inputGroup.ResumeLayout(false);
            this.inputGroup.PerformLayout();
            this.cardsLayout.ResumeLayout(false);
            this.cardPanels.ResumeLayout(false);
            this.cardPanels.PerformLayout();
            this.cardInverters.ResumeLayout(false);
            this.cardInverters.PerformLayout();
            this.cardBatteries.ResumeLayout(false);
            this.cardBatteries.PerformLayout();
            this.cardPrice.ResumeLayout(false);
            this.cardPrice.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
