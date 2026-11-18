namespace WinFormsApp1
{
    partial class CalculationForm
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
            numericUpDown1 = new NumericUpDown();
            numericUpDown2 = new NumericUpDown();
            CalculationButton = new Button();
            label1 = new Label();
            label2 = new Label();
            CalculationRadioButton1 = new RadioButton();
            CalculationRadioButton2 = new RadioButton();
            CalculationRadioButton3 = new RadioButton();
            CalculationRadioButton4 = new RadioButton();
            ResultLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            SuspendLayout();
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(41, 90);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(120, 23);
            numericUpDown1.TabIndex = 0;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(41, 151);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(120, 23);
            numericUpDown2.TabIndex = 1;
            // 
            // CalculationButton
            // 
            CalculationButton.Location = new Point(41, 216);
            CalculationButton.Name = "CalculationButton";
            CalculationButton.Size = new Size(95, 23);
            CalculationButton.TabIndex = 2;
            CalculationButton.Text = "Вычислить";
            CalculationButton.UseVisualStyleBackColor = true;
            CalculationButton.Click += CalculationButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 72);
            label1.Name = "label1";
            label1.Size = new Size(85, 15);
            label1.TabIndex = 3;
            label1.Text = "Первое число";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 133);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 4;
            label2.Text = "Второе число";
            // 
            // CalculationRadioButton1
            // 
            CalculationRadioButton1.AutoSize = true;
            CalculationRadioButton1.Location = new Point(189, 90);
            CalculationRadioButton1.Name = "CalculationRadioButton1";
            CalculationRadioButton1.Size = new Size(33, 19);
            CalculationRadioButton1.TabIndex = 5;
            CalculationRadioButton1.Text = "+";
            CalculationRadioButton1.UseMnemonic = false;
            CalculationRadioButton1.UseVisualStyleBackColor = true;
            // 
            // CalculationRadioButton2
            // 
            CalculationRadioButton2.AutoSize = true;
            CalculationRadioButton2.Location = new Point(189, 115);
            CalculationRadioButton2.Name = "CalculationRadioButton2";
            CalculationRadioButton2.Size = new Size(30, 19);
            CalculationRadioButton2.TabIndex = 6;
            CalculationRadioButton2.Text = "-";
            CalculationRadioButton2.UseVisualStyleBackColor = true;
            // 
            // CalculationRadioButton3
            // 
            CalculationRadioButton3.AutoSize = true;
            CalculationRadioButton3.Location = new Point(189, 140);
            CalculationRadioButton3.Name = "CalculationRadioButton3";
            CalculationRadioButton3.Size = new Size(30, 19);
            CalculationRadioButton3.TabIndex = 7;
            CalculationRadioButton3.Text = "*";
            CalculationRadioButton3.UseVisualStyleBackColor = true;
            // 
            // CalculationRadioButton4
            // 
            CalculationRadioButton4.AutoSize = true;
            CalculationRadioButton4.Location = new Point(189, 165);
            CalculationRadioButton4.Name = "CalculationRadioButton4";
            CalculationRadioButton4.Size = new Size(30, 19);
            CalculationRadioButton4.TabIndex = 8;
            CalculationRadioButton4.Text = "/";
            CalculationRadioButton4.UseVisualStyleBackColor = true;
            // 
            // ResultLabel
            // 
            ResultLabel.AutoSize = true;
            ResultLabel.Location = new Point(153, 224);
            ResultLabel.Name = "ResultLabel";
            ResultLabel.Size = new Size(66, 15);
            ResultLabel.TabIndex = 9;
            ResultLabel.Text = "Результат: ";
            // 
            // CalculationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ResultLabel);
            Controls.Add(CalculationRadioButton4);
            Controls.Add(CalculationRadioButton3);
            Controls.Add(CalculationRadioButton2);
            Controls.Add(CalculationRadioButton1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(CalculationButton);
            Controls.Add(numericUpDown2);
            Controls.Add(numericUpDown1);
            Name = "CalculationForm";
            Text = "Вычисления";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numericUpDown1;
        private NumericUpDown numericUpDown2;
        private Button CalculationButton;
        private Label label1;
        private Label label2;
        private RadioButton CalculationRadioButton1;
        private RadioButton CalculationRadioButton2;
        private RadioButton CalculationRadioButton3;
        private RadioButton CalculationRadioButton4;
        private Label ResultLabel;
    }
}