using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LabWork21
{
    public partial class ListForm : Form
    {
        public ListForm()
        {
            InitializeComponent();
        }

        private void ListForm_Load(object sender, EventArgs e)
        {
            ListBox1.Items.Add("Элемент - A1");
            ListBox1.Items.Add("Элемент - A2");
            ListBox1.Items.Add("Элемент - A3");
            ListBox1.Items.Add("Элемент - A4");
            ListBox1.Items.Add("Элемент - A5");
            ListBox2.Items.Add("Элемент - Б1");
            ListBox2.Items.Add("Элемент - Б2");
            ListBox2.Items.Add("Элемент - Б3");
            ListBox2.Items.Add("Элемент - Б4");
            ListBox2.Items.Add("Элемент - Б5");
        }

        private void ListButton_Click(object sender, EventArgs e)
        {
            string text = ListTextBox.Text;
            if (text != "")
            {
                ListBox1.Items.Add(text);
                ListTextBox.Clear();
            }
            else
            {
                MessageBox.Show("Поле ввода не должно быть пустым");
            }
        }

        private void ListRightButton_Click(object sender, EventArgs e)
        {
            if (ListBox1.SelectedIndex != -1)
            {
                ListBox2.Items.Add(ListBox1.SelectedItem);
                ListBox1.Items.Remove(ListBox1.SelectedItem);
            }
        }

        private void ListLeftButton_Click(object sender, EventArgs e)
        {
            if (ListBox2.SelectedIndex != -1)
            {
                ListBox1.Items.Add(ListBox2.SelectedItem);
                ListBox2.Items.Remove(ListBox2.SelectedItem);
            }
        }

        private void ListRightAllButton_Click(object sender, EventArgs e)
        {
            while (ListBox1.Items.Count > 0)
            {
                var item = ListBox1.Items[0];
                ListBox2.Items.Add(item);
                ListBox1.Items.RemoveAt(0);
            }
        }

        private void ListLeftAllButton_Click(object sender, EventArgs e)
        {
            while (ListBox2.Items.Count > 0)
            {
                var item = ListBox2.Items[0];
                ListBox1.Items.Add(item);
                ListBox2.Items.RemoveAt(0);
            }
        }
    }
}
