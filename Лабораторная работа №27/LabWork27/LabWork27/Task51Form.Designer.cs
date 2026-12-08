namespace LabWork27
{
    partial class Task51Form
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
            task51DataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)task51DataGridView).BeginInit();
            SuspendLayout();
            // 
            // task51DataGridView
            // 
            task51DataGridView.AllowUserToAddRows = false;
            task51DataGridView.AllowUserToDeleteRows = false;
            task51DataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            task51DataGridView.BackgroundColor = SystemColors.ControlLightLight;
            task51DataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            task51DataGridView.Dock = DockStyle.Fill;
            task51DataGridView.Location = new Point(0, 0);
            task51DataGridView.Name = "task51DataGridView";
            task51DataGridView.ReadOnly = true;
            task51DataGridView.Size = new Size(800, 450);
            task51DataGridView.TabIndex = 0;
            task51DataGridView.CellClick += task51DataGridView_CellClick;
            // 
            // Task51Form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(task51DataGridView);
            Name = "Task51Form";
            Text = "Задание 5.1";
            Load += Task51Form_Load;
            ((System.ComponentModel.ISupportInitialize)task51DataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView task51DataGridView;
    }
}