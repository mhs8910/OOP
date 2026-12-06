using System;
using System.Windows.Forms;

namespace SolarManagement
{
    public partial class SolarCalculatorControl : UserControl
    {
        private readonly SolarCalculatorService _calculator;

        public SolarCalculatorControl()
        {
            InitializeComponent();
            _calculator = new SolarCalculatorService();

            Theme.StyleButton(calculateBtn, Theme.Amber);
            RunCalculation();
        }

        private void RunCalculation()
        {
            try
            {
                string raw = capacityBox.Text.Trim();
                if (string.IsNullOrEmpty(raw))
                {
                    capacityBox.ForeColor = Theme.TextDark;
                    errorLabel.Text = "";
                    ResetOutputs();
                    return;
                }

                int kw = int.Parse(raw);
                if (!Validator.IsValidCapacity(kw))
                {
                    capacityBox.ForeColor = Theme.Red;
                    errorLabel.Text = "Please enter a capacity between 1 and 100 KW.";
                    ResetOutputs();
                    return;
                }

                capacityBox.ForeColor = Theme.TextDark;
                errorLabel.Text = "";
                lblPanels.Text = $"{_calculator.CalculatePanels(kw)} Panels";
                lblInverters.Text = $"{_calculator.CalculateInverters(kw)} Inverters";
                lblBatteries.Text = $"{_calculator.CalculateBatteries(kw)} Batteries";
                lblPrice.Text = $"{_calculator.CalculatePrice(kw):N0} PKR";
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                capacityBox.ForeColor = Theme.Red;
                errorLabel.Text = "Invalid input. Enter a whole number from 1 to 100.";
                ResetOutputs();
            }
        }

        private void ResetOutputs()
        {
            lblPanels.Text = "0 Panels";
            lblInverters.Text = "0 Inverters";
            lblBatteries.Text = "0 Batteries";
            lblPrice.Text = "0 PKR";
        }

        private void capacityBox_KeyUp(object sender, KeyEventArgs e)
        {
            RunCalculation();
        }

        private void capacityBox_TextChanged(object sender, EventArgs e)
        {
            RunCalculation();
        }

        private void calculateBtn_Click(object sender, EventArgs e)
        {
            RunCalculation();
        }
    }
}
