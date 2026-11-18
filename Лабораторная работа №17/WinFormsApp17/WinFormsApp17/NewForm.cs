using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp17
{
    public partial class NewForm : Form
    {
        public NewForm()
        {
            InitializeComponent();
        }
        private void RadiusNumeric_ValueChanged(object sender, EventArgs e)
        {
            if (double.TryParse(RadiusNumeric.Text, out double radius))
            {
                double volume = Math.Round((4.0 / 3.0) * Math.PI * Math.Pow(radius, 3), 2);
                ResultLabel.Text = $"Объём сферы: {volume}";
            }
        }
    }
}
