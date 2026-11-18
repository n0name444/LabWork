namespace WinFormsApp1
{
    partial class WinForm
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
            TestClampButton = new Button();
            ExtensionsButton = new Button();
            TestTextBox = new TextBox();
            TestEmptyButton = new Button();
            SuspendLayout();
            // 
            // TestClampButton
            // 
            TestClampButton.Location = new Point(41, 41);
            TestClampButton.Name = "TestClampButton";
            TestClampButton.Size = new Size(75, 23);
            TestClampButton.TabIndex = 0;
            TestClampButton.Text = "Тест 5.2";
            TestClampButton.UseVisualStyleBackColor = true;
            TestClampButton.Click += TestClampButton_Click;
            // 
            // ExtensionsButton
            // 
            ExtensionsButton.Location = new Point(41, 92);
            ExtensionsButton.Name = "ExtensionsButton";
            ExtensionsButton.Size = new Size(75, 23);
            ExtensionsButton.TabIndex = 1;
            ExtensionsButton.Text = "Тест 5.3";
            ExtensionsButton.UseVisualStyleBackColor = true;
            ExtensionsButton.Click += ExtensionsButton_Click;
            // 
            // TestTextBox
            // 
            TestTextBox.Location = new Point(41, 149);
            TestTextBox.Name = "TestTextBox";
            TestTextBox.Size = new Size(100, 23);
            TestTextBox.TabIndex = 2;
            // 
            // TestEmptyButton
            // 
            TestEmptyButton.Location = new Point(41, 199);
            TestEmptyButton.Name = "TestEmptyButton";
            TestEmptyButton.Size = new Size(114, 23);
            TestEmptyButton.TabIndex = 3;
            TestEmptyButton.Text = "Проверка текста";
            TestEmptyButton.UseVisualStyleBackColor = true;
            TestEmptyButton.Click += TestEmptyButton_Click;
            // 
            // WinForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(TestEmptyButton);
            Controls.Add(TestTextBox);
            Controls.Add(ExtensionsButton);
            Controls.Add(TestClampButton);
            Name = "WinForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button TestClampButton;
        private Button ExtensionsButton;
        private TextBox TestTextBox;
        private Button TestEmptyButton;
    }
}
