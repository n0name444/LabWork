namespace WinFormsApp1
{
    partial class AuthorizationForm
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
            AuthorizationButton = new Button();
            PasswordCheckBox = new CheckBox();
            CalculationButton = new Button();
            LoginLabel = new Label();
            PasswordLabel = new Label();
            DateButton = new Button();
            SuspendLayout();
            // 
            // LoginTextBox
            // 
            LoginTextBox.Location = new Point(26, 72);
            LoginTextBox.Name = "LoginTextBox";
            LoginTextBox.Size = new Size(100, 23);
            LoginTextBox.TabIndex = 0;
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Location = new Point(26, 130);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.Size = new Size(100, 23);
            PasswordTextBox.TabIndex = 1;
            PasswordTextBox.UseSystemPasswordChar = true;
            // 
            // AuthorizationButton
            // 
            AuthorizationButton.Location = new Point(26, 173);
            AuthorizationButton.Name = "AuthorizationButton";
            AuthorizationButton.RightToLeft = RightToLeft.No;
            AuthorizationButton.Size = new Size(118, 23);
            AuthorizationButton.TabIndex = 2;
            AuthorizationButton.Text = "Авторизоваться";
            AuthorizationButton.UseVisualStyleBackColor = true;
            // 
            // PasswordCheckBox
            // 
            PasswordCheckBox.AutoSize = true;
            PasswordCheckBox.Location = new Point(132, 134);
            PasswordCheckBox.Name = "PasswordCheckBox";
            PasswordCheckBox.Size = new Size(119, 19);
            PasswordCheckBox.TabIndex = 3;
            PasswordCheckBox.Text = "Показать пароль";
            PasswordCheckBox.UseVisualStyleBackColor = true;
            PasswordCheckBox.CheckedChanged += PasswordCheckBox_CheckedChanged;
            // 
            // CalculationButton
            // 
            CalculationButton.Location = new Point(12, 415);
            CalculationButton.Name = "CalculationButton";
            CalculationButton.Size = new Size(114, 23);
            CalculationButton.TabIndex = 4;
            CalculationButton.Text = "Вычисления";
            CalculationButton.UseVisualStyleBackColor = true;
            CalculationButton.Click += CalculationButton_Click;
            // 
            // LoginLabel
            // 
            LoginLabel.AutoSize = true;
            LoginLabel.Location = new Point(26, 54);
            LoginLabel.Name = "LoginLabel";
            LoginLabel.Size = new Size(41, 15);
            LoginLabel.TabIndex = 5;
            LoginLabel.Text = "Логин";
            // 
            // PasswordLabel
            // 
            PasswordLabel.AutoSize = true;
            PasswordLabel.Location = new Point(26, 112);
            PasswordLabel.Name = "PasswordLabel";
            PasswordLabel.Size = new Size(49, 15);
            PasswordLabel.TabIndex = 6;
            PasswordLabel.Text = "Пароль";
            // 
            // DateButton
            // 
            DateButton.Location = new Point(132, 415);
            DateButton.Name = "DateButton";
            DateButton.Size = new Size(112, 23);
            DateButton.TabIndex = 7;
            DateButton.Text = "Купить билеты";
            DateButton.UseVisualStyleBackColor = true;
            DateButton.Click += DateButton_Click;
            // 
            // AuthorizationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DateButton);
            Controls.Add(PasswordLabel);
            Controls.Add(LoginLabel);
            Controls.Add(CalculationButton);
            Controls.Add(PasswordCheckBox);
            Controls.Add(AuthorizationButton);
            Controls.Add(PasswordTextBox);
            Controls.Add(LoginTextBox);
            Name = "AuthorizationForm";
            Text = "Авторизация";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox LoginTextBox;
        private TextBox PasswordTextBox;
        private Button AuthorizationButton;
        private CheckBox PasswordCheckBox;
        private Button CalculationButton;
        private Label LoginLabel;
        private Label PasswordLabel;
        private Button DateButton;
    }
}
