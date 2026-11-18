using System.Security.Cryptography.X509Certificates;
using WinFormsHelpers;

namespace WinFormsApp1
{
    public partial class WinForm : Form
    {
        public WinForm()
        {
            InitializeComponent();
        }

        private void TestClampButton_Click(object sender, EventArgs e)
        {
            int value = 150;
            bool inRange = value.IsInRange(0, 100);
            int clamped = value.ClampValue(0, 100);
            MessageBox.Show($"Число: {value} диапозон 0-100 {inRange}  ограничение {clamped}");
        }

        private void ExtensionsButton_Click(object sender, EventArgs e)
        {
            MessageBox.ShowInfo("Сообщение");
            MessageBox.ShowQuestion("Вопрос?");
            MessageBox.ShowError("Ошибка");
            try
            {
                int a = 0;
                int value = 5 / a;
            }
            catch (Exception ex)
            {
                MessageBox.ShowError(ex);
            }
        }

        private void TestEmptyButton_Click(object sender, EventArgs e)
        {
            if (TestTextBox.IsEmpty())
            {
                TestTextBox.HighlightError();
            }
            else
            {
                TestTextBox.ClearError();
            }
        }
    }
}
