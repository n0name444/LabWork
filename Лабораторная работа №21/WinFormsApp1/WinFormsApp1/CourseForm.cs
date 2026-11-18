using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LabWork21
{
    public partial class CourseForm : Form
    {
        public CourseForm()
        {
            InitializeComponent();
        }
        private void CourseButton_Click(object sender, EventArgs e)
        {
            if (CourseCheckedListBox.CheckedItems.Count == 0)
            {
                MessageBox.Show("Данные обязательны для заполнения");
                return;
            }
            string result = $"Вы выбрали следующие курсы:\n";
            foreach (var item in CourseCheckedListBox.CheckedItems)
            {
                result += $"- {item}\n";
            }
            MessageBox.Show(result);
        }
    }
}
