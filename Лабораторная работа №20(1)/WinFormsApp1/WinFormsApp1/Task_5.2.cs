using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class CalculationForm : Form
    {
        public CalculationForm()
        {
            InitializeComponent();
        }

        private void CalculationButton_Click(object sender, EventArgs e)
        {
            int a = Convert.ToInt32(numericUpDown1.Text);
            int b = Convert.ToInt32(numericUpDown2.Text);
            int result = a + b;
            if (CalculationRadioButton1.Checked)
            {
                result = a + b;
            }
            else if (CalculationRadioButton2.Checked)
            {
                result = a - b;
            }
            else if (CalculationRadioButton3.Checked)
            {
                result = a * b;
            }
            else if (CalculationRadioButton4.Checked)
            {
                if (b == 0)
                {
                    MessageBox.Show("Ошибка. Деление на ноль невозможно");
                    return;
                }
                else
                {
                    result = a / b;
                }
            }
            ResultLabel.Text = ($"Результат: {result.ToString()}");
        }
    }
}
