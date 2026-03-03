using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DIAZ_IT202WMT_Lesson4Activity
{
    public partial class txtHonorariumHours : Form
    {
        public txtHonorariumHours()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void grpRegularDeductions_Enter(object sender, EventArgs e)
        {

        }

        private void grpOtherDeductions_Enter(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
          
            try
            {
                double ratePerHour = Convert.ToDouble(txtRatePerHour.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input. Please enter numbers only in Rate per hour.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtRatePerHour.Focus();
                {
                    try
                    {
                        double otherRate = Convert.ToDouble(txtOtherRate.Text);
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Invalid input. Please enter numbers only in Other Income rate per hour.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtOtherRate.Focus();
                        {
                            if (string.IsNullOrWhiteSpace(txtRatePerHour.Text) ||
                            string.IsNullOrWhiteSpace(txtNoOfHours.Text) ||
                            string.IsNullOrWhiteSpace(txtOtherRate.Text))
                            {
                                MessageBox.Show("Please fill in all required fields before calculating.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                        }
                    }
                }
            }

        }
    }
}
