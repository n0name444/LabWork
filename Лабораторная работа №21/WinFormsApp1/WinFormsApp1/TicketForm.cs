using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LabWork21
{
    public partial class TicketForm : Form
    {
        public TicketForm()
        {
            InitializeComponent();
        }
        private void TicketButton_Click(object sender, EventArgs e)
        {
            if (TicketComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите пункт назначения");
                return;
            }
            MessageBox.Show($"Билет: Архангельск – {TicketComboBox.SelectedItem}");
        }
    }
}
