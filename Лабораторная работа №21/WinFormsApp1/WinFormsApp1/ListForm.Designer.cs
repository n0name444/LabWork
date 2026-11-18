namespace LabWork21
{
    partial class ListForm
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
            ListBox1 = new ListBox();
            ListBox2 = new ListBox();
            ListButton = new Button();
            ListTextBox = new TextBox();
            ListRightButton = new Button();
            ListLeftButton = new Button();
            ListRightAllButton = new Button();
            ListLeftAllButton = new Button();
            SuspendLayout();
            // 
            // ListBox1
            // 
            ListBox1.FormattingEnabled = true;
            ListBox1.Location = new Point(55, 54);
            ListBox1.Name = "ListBox1";
            ListBox1.Size = new Size(120, 94);
            ListBox1.TabIndex = 0;
            // 
            // ListBox2
            // 
            ListBox2.FormattingEnabled = true;
            ListBox2.Location = new Point(208, 54);
            ListBox2.Name = "ListBox2";
            ListBox2.Size = new Size(120, 94);
            ListBox2.TabIndex = 1;
            // 
            // ListButton
            // 
            ListButton.Location = new Point(55, 266);
            ListButton.Name = "ListButton";
            ListButton.Size = new Size(75, 23);
            ListButton.TabIndex = 2;
            ListButton.Text = "Добавить";
            ListButton.UseVisualStyleBackColor = true;
            ListButton.Click += ListButton_Click;
            // 
            // ListTextBox
            // 
            ListTextBox.Location = new Point(55, 237);
            ListTextBox.Name = "ListTextBox";
            ListTextBox.Size = new Size(100, 23);
            ListTextBox.TabIndex = 3;
            // 
            // ListRightButton
            // 
            ListRightButton.Location = new Point(55, 154);
            ListRightButton.Name = "ListRightButton";
            ListRightButton.Size = new Size(55, 23);
            ListRightButton.TabIndex = 4;
            ListRightButton.Text = ">";
            ListRightButton.UseVisualStyleBackColor = true;
            ListRightButton.Click += ListRightButton_Click;
            // 
            // ListLeftButton
            // 
            ListLeftButton.Location = new Point(269, 154);
            ListLeftButton.Name = "ListLeftButton";
            ListLeftButton.Size = new Size(59, 23);
            ListLeftButton.TabIndex = 5;
            ListLeftButton.Text = "<";
            ListLeftButton.UseVisualStyleBackColor = true;
            ListLeftButton.Click += ListLeftButton_Click;
            // 
            // ListRightAllButton
            // 
            ListRightAllButton.Location = new Point(116, 154);
            ListRightAllButton.Name = "ListRightAllButton";
            ListRightAllButton.Size = new Size(59, 23);
            ListRightAllButton.TabIndex = 6;
            ListRightAllButton.Text = ">>";
            ListRightAllButton.UseVisualStyleBackColor = true;
            ListRightAllButton.Click += ListRightAllButton_Click;
            // 
            // ListLeftAllButton
            // 
            ListLeftAllButton.Location = new Point(208, 154);
            ListLeftAllButton.Name = "ListLeftAllButton";
            ListLeftAllButton.Size = new Size(55, 23);
            ListLeftAllButton.TabIndex = 7;
            ListLeftAllButton.Text = "<<";
            ListLeftAllButton.UseVisualStyleBackColor = true;
            ListLeftAllButton.Click += ListLeftAllButton_Click;
            // 
            // ListForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ListLeftAllButton);
            Controls.Add(ListRightAllButton);
            Controls.Add(ListLeftButton);
            Controls.Add(ListRightButton);
            Controls.Add(ListTextBox);
            Controls.Add(ListButton);
            Controls.Add(ListBox2);
            Controls.Add(ListBox1);
            Name = "ListForm";
            Text = "Списки";
            Load += ListForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox ListBox1;
        private ListBox ListBox2;
        private Button ListButton;
        private TextBox ListTextBox;
        private Button ListRightButton;
        private Button ListLeftButton;
        private Button ListRightAllButton;
        private Button ListLeftAllButton;
    }
}