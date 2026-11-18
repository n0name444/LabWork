namespace WinFormsApp17
{
    partial class NewForm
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
            ResultLabel = new Label();
            RadiusNumeric = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)RadiusNumeric).BeginInit();
            SuspendLayout();
            // 
            // ResultLabel
            // 
            ResultLabel.AutoSize = true;
            ResultLabel.Location = new Point(56, 162);
            ResultLabel.Name = "ResultLabel";
            ResultLabel.RightToLeft = RightToLeft.Yes;
            ResultLabel.Size = new Size(88, 15);
            ResultLabel.TabIndex = 1;
            ResultLabel.Text = ":Объём сферы";
            // 
            // RadiusNumeric
            // 
            RadiusNumeric.BackColor = SystemColors.Window;
            RadiusNumeric.Location = new Point(56, 74);
            RadiusNumeric.Name = "RadiusNumeric";
            RadiusNumeric.Size = new Size(120, 23);
            RadiusNumeric.TabIndex = 2;
            RadiusNumeric.ValueChanged += RadiusNumeric_ValueChanged;
            // 
            // NewForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(800, 450);
            Controls.Add(RadiusNumeric);
            Controls.Add(ResultLabel);
            Name = "NewForm";
            Text = "Volume";
            ((System.ComponentModel.ISupportInitialize)RadiusNumeric).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label ResultLabel;
        private NumericUpDown RadiusNumeric;
    }
}