namespace LabWork27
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
            task51Button = new Button();
            task52Button = new Button();
            SuspendLayout();
            // 
            // task51Button
            // 
            task51Button.Location = new Point(98, 158);
            task51Button.Name = "task51Button";
            task51Button.Size = new Size(86, 23);
            task51Button.TabIndex = 0;
            task51Button.Text = "Задание 5.1";
            task51Button.UseVisualStyleBackColor = true;
            task51Button.Click += task51Button_Click;
            // 
            // task52Button
            // 
            task52Button.Location = new Point(222, 158);
            task52Button.Name = "task52Button";
            task52Button.Size = new Size(78, 23);
            task52Button.TabIndex = 1;
            task52Button.Text = "Задание 5.2";
            task52Button.UseVisualStyleBackColor = true;
            task52Button.Click += task52Button_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(task52Button);
            Controls.Add(task51Button);
            Name = "MainForm";
            Text = "Главная форма";
            ResumeLayout(false);
        }

        #endregion

        private Button task51Button;
        private Button task52Button;
    }
}
