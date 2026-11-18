namespace LabWork21
{
    partial class TicketForm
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
            TicketComboBox = new ComboBox();
            TicketLabel = new Label();
            TicketButton = new Button();
            SuspendLayout();
            // 
            // TicketComboBox
            // 
            TicketComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            TicketComboBox.Items.AddRange(new object[] { "Москва", "Санкт-Питербург", "Милан" });
            TicketComboBox.Location = new Point(68, 94);
            TicketComboBox.Name = "TicketComboBox";
            TicketComboBox.Size = new Size(121, 23);
            TicketComboBox.TabIndex = 0;
            // 
            // TicketLabel
            // 
            TicketLabel.AutoSize = true;
            TicketLabel.Location = new Point(68, 76);
            TicketLabel.Name = "TicketLabel";
            TicketLabel.Size = new Size(107, 15);
            TicketLabel.TabIndex = 1;
            TicketLabel.Text = "Пункт назначения";
            // 
            // TicketButton
            // 
            TicketButton.Location = new Point(68, 191);
            TicketButton.Name = "TicketButton";
            TicketButton.Size = new Size(75, 23);
            TicketButton.TabIndex = 2;
            TicketButton.Text = "Заказать";
            TicketButton.UseVisualStyleBackColor = true;
            TicketButton.Click += TicketButton_Click;
            // 
            // TicketForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(TicketButton);
            Controls.Add(TicketLabel);
            Controls.Add(TicketComboBox);
            Name = "TicketForm";
            Text = "Авиасейлс";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox TicketComboBox;
        private Label TicketLabel;
        private Button TicketButton;
    }
}