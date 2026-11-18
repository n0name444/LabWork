namespace WinFormsApp1
{
    public partial class AuthorizationForm : Form
    {
        public AuthorizationForm()
        {
            InitializeComponent();
        }

        private void PasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            PasswordTextBox.UseSystemPasswordChar = !PasswordCheckBox.Checked;
        }

        private void CalculationButton_Click(object sender, EventArgs e)
        {
            CalculationForm calculationForm = new CalculationForm();
            calculationForm.ShowDialog();
        }

        private void DateButton_Click(object sender, EventArgs e)
        {
            DateForm dateForm = new DateForm();
            dateForm.ShowDialog();
        }
    }
}
