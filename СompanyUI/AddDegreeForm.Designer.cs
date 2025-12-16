namespace CompanyUI
{
    partial class AddDegreeForm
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
            lblField = new Label();
            lblTopic = new Label();
            lblYear = new Label();
            txtField = new TextBox();
            txtTopic = new TextBox();
            numYear = new NumericUpDown();
            btnOK = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            SuspendLayout();
            // 
            // lblField
            // 
            lblField.AutoSize = true;
            lblField.Location = new Point(80, 65);
            lblField.Name = "lblField";
            lblField.Size = new Size(84, 15);
            lblField.TabIndex = 0;
            lblField.Text = "Область наук:";
            // 
            // lblTopic
            // 
            lblTopic.AutoSize = true;
            lblTopic.Location = new Point(70, 135);
            lblTopic.Name = "lblTopic";
            lblTopic.Size = new Size(111, 15);
            lblTopic.TabIndex = 1;
            lblTopic.Text = "Тема диссертации:";
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(89, 215);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(75, 15);
            lblYear.TabIndex = 2;
            lblYear.Text = "Год защиты:";
            // 
            // txtField
            // 
            txtField.Location = new Point(59, 83);
            txtField.Name = "txtField";
            txtField.PlaceholderText = "например, Физика";
            txtField.Size = new Size(137, 23);
            txtField.TabIndex = 3;
            txtField.TextChanged += txtField_TextChanged;
            // 
            // txtTopic
            // 
            txtTopic.Location = new Point(59, 153);
            txtTopic.Multiline = true;
            txtTopic.Name = "txtTopic";
            txtTopic.Size = new Size(137, 23);
            txtTopic.TabIndex = 4;
            txtTopic.TextChanged += textBox2_TextChanged;
            // 
            // numYear
            // 
            numYear.Location = new Point(61, 233);
            numYear.Maximum = new decimal(new int[] { 2025, 0, 0, 0 });
            numYear.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numYear.Name = "numYear";
            numYear.Size = new Size(135, 23);
            numYear.TabIndex = 5;
            numYear.Value = new decimal(new int[] { 2023, 0, 0, 0 });
            numYear.ValueChanged += numYear_ValueChanged;
            // 
            // btnOK
            // 
            btnOK.BackColor = Color.Lime;
            btnOK.Location = new Point(89, 315);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 6;
            btnOK.Text = "Добавить";
            btnOK.UseVisualStyleBackColor = false;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Red;
            btnCancel.Location = new Point(89, 354);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // AddDegreeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(250, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(numYear);
            Controls.Add(txtTopic);
            Controls.Add(txtField);
            Controls.Add(lblYear);
            Controls.Add(lblTopic);
            Controls.Add(lblField);
            Name = "AddDegreeForm";
            Text = "Добавить ученую степень";
            Load += AddDegreeForm_Load;
            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblField;
        private Label lblTopic;
        private Label lblYear;
        private TextBox txtField;
        private TextBox txtTopic;
        private NumericUpDown numYear;
        private Button btnOK;
        private Button btnCancel;
    }
}