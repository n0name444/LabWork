namespace LabWork21
{
    partial class CourseForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            CourseCheckedListBox = new CheckedListBox();
            CourseButton = new Button();
            CourseLabel = new Label();
            SuspendLayout();
            // 
            // CourseCheckedListBox
            // 
            CourseCheckedListBox.FormattingEnabled = true;
            CourseCheckedListBox.Items.AddRange(new object[] { "Анализ данных ", "Работа в таблица ", "Работа с базами данных ", "Финансовая безопастнсть ", "Нейросеть для учебы ", "Как нормально учиться ", "Как сдать экзамены ", "Как не умереть в нищите ", "Как откосить от армии ", "Как выжить на стипендию " });
            CourseCheckedListBox.Location = new Point(88, 53);
            CourseCheckedListBox.Name = "CourseCheckedListBox";
            CourseCheckedListBox.Size = new Size(202, 94);
            CourseCheckedListBox.TabIndex = 0;
            // 
            // CourseButton
            // 
            CourseButton.Location = new Point(88, 243);
            CourseButton.Name = "CourseButton";
            CourseButton.Size = new Size(90, 23);
            CourseButton.TabIndex = 1;
            CourseButton.Text = "Записаться";
            CourseButton.UseVisualStyleBackColor = true;
            CourseButton.Click += CourseButton_Click;
            // 
            // CourseLabel
            // 
            CourseLabel.AutoSize = true;
            CourseLabel.Location = new Point(88, 35);
            CourseLabel.Name = "CourseLabel";
            CourseLabel.Size = new Size(106, 15);
            CourseLabel.TabIndex = 2;
            CourseLabel.Text = "Выберите курс(ы)";
            // 
            // CourseForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(CourseLabel);
            Controls.Add(CourseButton);
            Controls.Add(CourseCheckedListBox);
            Name = "CourseForm";
            Text = "Курсы";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckedListBox CourseCheckedListBox;
        private Button CourseButton;
        private Label CourseLabel;
    }
}