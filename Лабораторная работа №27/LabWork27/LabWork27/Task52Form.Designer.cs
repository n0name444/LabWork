namespace LabWork27
{
    partial class Task52Form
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
            task52DataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)task52DataGridView).BeginInit();
            SuspendLayout();
            // 
            // task52DataGridView
            // 
            task52DataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            task52DataGridView.BackgroundColor = SystemColors.ControlLightLight;
            task52DataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            task52DataGridView.Dock = DockStyle.Fill;
            task52DataGridView.Location = new Point(0, 0);
            task52DataGridView.Name = "task52DataGridView";
            task52DataGridView.Size = new Size(800, 450);
            task52DataGridView.TabIndex = 0;
            // 
            // Task52Form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(task52DataGridView);
            Name = "Task52Form";
            Text = "Задание 5.2";
            ((System.ComponentModel.ISupportInitialize)task52DataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView task52DataGridView;
    }
}