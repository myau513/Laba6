namespace CompanyUI
{
    partial class AddEmployeeForm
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
            lblName = new Label();
            txtEmployeeName = new TextBox();
            lblPosition = new Label();
            comboPosition = new ComboBox();
            groupBoxSalary = new GroupBox();
            numGrossSalary = new NumericUpDown();
            btnOK = new Button();
            btnCancel = new Button();
            groupBoxSalary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGrossSalary).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(68, 48);
            lblName.Name = "lblName";
            lblName.Size = new Size(100, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Имя сотрудника:";
            // 
            // txtEmployeeName
            // 
            txtEmployeeName.Location = new Point(68, 76);
            txtEmployeeName.Name = "txtEmployeeName";
            txtEmployeeName.PlaceholderText = "Введите имя";
            txtEmployeeName.Size = new Size(100, 23);
            txtEmployeeName.TabIndex = 1;
            // 
            // lblPosition
            // 
            lblPosition.AutoSize = true;
            lblPosition.Location = new Point(84, 117);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(72, 15);
            lblPosition.TabIndex = 2;
            lblPosition.Text = "Должность:";
            // 
            // comboPosition
            // 
            comboPosition.DropDownStyle = ComboBoxStyle.DropDownList;
            comboPosition.FormattingEnabled = true;
            comboPosition.Location = new Point(58, 144);
            comboPosition.Name = "comboPosition";
            comboPosition.Size = new Size(121, 23);
            comboPosition.TabIndex = 3;
            // 
            // groupBoxSalary
            // 
            groupBoxSalary.Controls.Add(numGrossSalary);
            groupBoxSalary.Location = new Point(42, 183);
            groupBoxSalary.Name = "groupBoxSalary";
            groupBoxSalary.Size = new Size(137, 100);
            groupBoxSalary.TabIndex = 4;
            groupBoxSalary.TabStop = false;
            groupBoxSalary.Text = "Начальная зарплата";
            // 
            // numGrossSalary
            // 
            numGrossSalary.Location = new Point(11, 41);
            numGrossSalary.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numGrossSalary.Name = "numGrossSalary";
            numGrossSalary.Size = new Size(120, 23);
            numGrossSalary.TabIndex = 5;
            numGrossSalary.Value = new decimal(new int[] { 50000, 0, 0, 0 });
            // 
            // btnOK
            // 
            btnOK.BackColor = Color.LightGreen;
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Location = new Point(73, 310);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 5;
            btnOK.Text = "Добавить";
            btnOK.UseVisualStyleBackColor = false;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.OrangeRed;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(73, 350);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // AddEmployeeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(237, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(groupBoxSalary);
            Controls.Add(comboPosition);
            Controls.Add(lblPosition);
            Controls.Add(txtEmployeeName);
            Controls.Add(lblName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "AddEmployeeForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавить сотрудника";
            Load += AddEmployeeForm_Load;
            groupBoxSalary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numGrossSalary).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtEmployeeName;
        private Label lblPosition;
        private ComboBox comboPosition;
        private GroupBox groupBoxSalary;
        private NumericUpDown numGrossSalary;
        private Button btnOK;
        private Button btnCancel;
    }
}