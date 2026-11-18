using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class DateForm : Form
    {
        public DateForm()
        {
            InitializeComponent();
        }

        private void OrderButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(CityBox1.Text) || string.IsNullOrEmpty(CityBox2.Text))
            {
                MessageBox.Show("Введите названия городов");
                return;
            }
            string dataTo = DateTimePickerTo.Value.ToString("dd.MM.yyyy");
            string dataBack = DateTimePickerBack.Value.ToString("dd.MM.yyyy");
            string result = $"Билет: {dataTo} {CityBox1.Text} - {CityBox2.Text}";
            if (DateTimePickerBack.ShowCheckBox)
            {
                if (DateTimePickerBack.Value < DateTimePickerTo.Value)
                {
                    MessageBox.Show("Нет, прошлое не вернуть");
                    return;
                }
                result += $"\nОбратный билет: {dataBack} {CityBox2.Text} - {CityBox1.Text}";
            }
            MessageBox.Show(result);
        }
    }
}
