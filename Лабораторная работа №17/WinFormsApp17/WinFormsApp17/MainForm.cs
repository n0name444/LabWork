namespace WinFormsApp17
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void RegisterButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginTextBox.Text))
            {
                MessageBox.Show("Логин не должен быть пустым или состоящим из пробельных символов");
                LoginTextBox.BackColor = Color.Red;
                return;
            }
            if (PasswordTextBox.Text != ConfirmTextBox.Text)
            {
                MessageBox.Show("Пароль и подтверждение пароля должны совпадать");
                ConfirmTextBox.BackColor = Color.Red;
                return;
            }
            int age = DateTime.Now.Year - BirthdateTimePicker.Value.Year;
            if (age < 18)
            {
                MessageBox.Show("Указанный возраст пользователя должен быть не менее 18 лет");
                return;
            }
            MessageBox.Show($"{LoginTextBox.Text}, вы успешно зарегистрированы");
        }

        private void LoginTextBox_TextChanged(object sender, EventArgs e)
        {
            LoginTextBox.BackColor = Color.White;
        }

        private void ConfirmTextBox_TextChanged(object sender, EventArgs e)
        {
            ConfirmTextBox.BackColor = Color.White;
        }

        private void RadiusButton_Click(object sender, EventArgs e)
        {
            NewForm newForm = new NewForm();
            newForm.Show();
        }
    }
}
