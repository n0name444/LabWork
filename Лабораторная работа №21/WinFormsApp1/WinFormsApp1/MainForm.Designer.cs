namespace WinFormsApp1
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
            TicketButton = new Button();
            CourseButton = new Button();
            ListButton = new Button();
            SuspendLayout();
            // 
            // TicketButton
            // 
            TicketButton.Location = new Point(37, 53);
            TicketButton.Name = "TicketButton";
            TicketButton.Size = new Size(105, 23);
            TicketButton.TabIndex = 0;
            TicketButton.Text = "Купить билеты";
            TicketButton.UseVisualStyleBackColor = true;
            TicketButton.Click += TicketButton_Click;
            // 
            // CourseButton
            // 
            CourseButton.Location = new Point(37, 101);
            CourseButton.Name = "CourseButton";
            CourseButton.Size = new Size(132, 23);
            CourseButton.TabIndex = 1;
            CourseButton.Text = "Записаться на курсы";
            CourseButton.UseVisualStyleBackColor = true;
            CourseButton.Click += CourseButton_Click;
            // 
            // ListButton
            // 
            ListButton.Location = new Point(37, 148);
            ListButton.Name = "ListButton";
            ListButton.Size = new Size(75, 23);
            ListButton.TabIndex = 2;
            ListButton.Text = "Список";
            ListButton.UseVisualStyleBackColor = true;
            ListButton.Click += ListButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ListButton);
            Controls.Add(CourseButton);
            Controls.Add(TicketButton);
            Name = "MainForm";
            Text = " Главная";
            ResumeLayout(false);
        }

        #endregion

        private Button TicketButton;
        private Button CourseButton;
        private Button ListButton;
    }
}
