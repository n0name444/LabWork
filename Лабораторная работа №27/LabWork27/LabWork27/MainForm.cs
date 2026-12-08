namespace LabWork27
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void task51Button_Click(object sender, EventArgs e)
        {
            Task51Form task51Form = new Task51Form();
            task51Form.Show();
        }

        private void task52Button_Click(object sender, EventArgs e)
        {
            Task52Form task52Form = new Task52Form();
            task52Form.Show();
        }
    }
}
