namespace WinFormsApp17
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LoginTextBox = new TextBox();
            PasswordTextBox = new TextBox();
            ConfirmTextBox = new TextBox();
            AboutTextBox = new TextBox();
            BirthdateTimePicker = new DateTimePicker();
            BirthdateLabel = new Label();
            RegisterButton = new Button();
            CancelButton = new Button();
            RadiusButton = new Button();
            SuspendLayout();
            // 
            // LoginTextBox
            // 
            LoginTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            LoginTextBox.Location = new Point(36, 23);
            LoginTextBox.Name = "LoginTextBox";
            LoginTextBox.PlaceholderText = "Логин";
            LoginTextBox.Size = new Size(100, 23);
            LoginTextBox.TabIndex = 0;
            LoginTextBox.TextChanged += LoginTextBox_TextChanged;
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            PasswordTextBox.Location = new Point(36, 73);
            PasswordTextBox.MaxLength = 8;
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.PlaceholderText = "Пароль";
            PasswordTextBox.Size = new Size(151, 23);
            PasswordTextBox.TabIndex = 1;
            PasswordTextBox.UseSystemPasswordChar = true;
            // 
            // ConfirmTextBox
            // 
            ConfirmTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ConfirmTextBox.Location = new Point(36, 124);
            ConfirmTextBox.MaxLength = 8;
            ConfirmTextBox.Name = "ConfirmTextBox";
            ConfirmTextBox.PlaceholderText = "Подтверждение пароля";
            ConfirmTextBox.Size = new Size(151, 23);
            ConfirmTextBox.TabIndex = 2;
            ConfirmTextBox.UseSystemPasswordChar = true;
            ConfirmTextBox.TextChanged += ConfirmTextBox_TextChanged;
            // 
            // AboutTextBox
            // 
            AboutTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            AboutTextBox.Location = new Point(36, 225);
            AboutTextBox.Multiline = true;
            AboutTextBox.Name = "AboutTextBox";
            AboutTextBox.PlaceholderText = "О себе";
            AboutTextBox.Size = new Size(180, 69);
            AboutTextBox.TabIndex = 4;
            // 
            // BirthdateTimePicker
            // 
            BirthdateTimePicker.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            BirthdateTimePicker.Location = new Point(132, 176);
            BirthdateTimePicker.MaxDate = new DateTime(2026, 11, 5, 0, 0, 0, 0);
            BirthdateTimePicker.Name = "BirthdateTimePicker";
            BirthdateTimePicker.Size = new Size(200, 23);
            BirthdateTimePicker.TabIndex = 5;
            BirthdateTimePicker.Value = new DateTime(2026, 11, 5, 0, 0, 0, 0);
            // 
            // BirthdateLabel
            // 
            BirthdateLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            BirthdateLabel.AutoSize = true;
            BirthdateLabel.Location = new Point(36, 182);
            BirthdateLabel.Name = "BirthdateLabel";
            BirthdateLabel.Size = new Size(90, 15);
            BirthdateLabel.TabIndex = 6;
            BirthdateLabel.Text = "Дата рождения";
            // 
            // RegisterButton
            // 
            RegisterButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            RegisterButton.Location = new Point(379, 331);
            RegisterButton.Name = "RegisterButton";
            RegisterButton.Size = new Size(131, 23);
            RegisterButton.TabIndex = 7;
            RegisterButton.Text = "Зарегистрироваться";
            RegisterButton.UseVisualStyleBackColor = true;
            RegisterButton.Click += RegisterButton_Click;
            // 
            // CancelButton
            // 
            CancelButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            CancelButton.Location = new Point(516, 331);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(75, 23);
            CancelButton.TabIndex = 8;
            CancelButton.Text = "Отмена";
            CancelButton.UseVisualStyleBackColor = true;
            CancelButton.Click += CancelButton_Click;
            // 
            // RadiusButton
            // 
            RadiusButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            RadiusButton.Location = new Point(475, 360);
            RadiusButton.Name = "RadiusButton";
            RadiusButton.Size = new Size(116, 23);
            RadiusButton.TabIndex = 9;
            RadiusButton.Text = "Расчёт радиуса";
            RadiusButton.UseVisualStyleBackColor = true;
            RadiusButton.Click += RadiusButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(675, 464);
            Controls.Add(RadiusButton);
            Controls.Add(CancelButton);
            Controls.Add(RegisterButton);
            Controls.Add(BirthdateLabel);
            Controls.Add(BirthdateTimePicker);
            Controls.Add(AboutTextBox);
            Controls.Add(ConfirmTextBox);
            Controls.Add(PasswordTextBox);
            Controls.Add(LoginTextBox);
            Name = "MainForm";
            Text = "Register";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox LoginTextBox;
        private TextBox PasswordTextBox;
        private TextBox ConfirmTextBox;
        private TextBox AboutTextBox;
        private DateTimePicker BirthdateTimePicker;
        private Label BirthdateLabel;
        private Button RegisterButton;
        private Button CancelButton;
        private Button RadiusButton;
    }
}
