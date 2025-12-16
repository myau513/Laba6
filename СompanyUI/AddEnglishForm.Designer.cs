namespace CompanyUI
{
    partial class AddEnglishForm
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
            lblLevel = new Label();
            comboEnglishLevel = new ComboBox();
            checkHasCertificate = new CheckBox();
            groupCertificate = new GroupBox();
            lblCertDate = new Label();
            lblCertName = new Label();
            dateCertificate = new DateTimePicker();
            txtCertificateName = new TextBox();
            btnOK = new Button();
            btnCancel = new Button();
            groupCertificate.SuspendLayout();
            SuspendLayout();
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Location = new Point(103, 22);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(56, 15);
            lblLevel.TabIndex = 0;
            lblLevel.Text = "Уровень:";
            // 
            // comboEnglishLevel
            // 
            comboEnglishLevel.FormattingEnabled = true;
            comboEnglishLevel.Items.AddRange(new object[] { "Intermediate", "Advanced", "Fluent" });
            comboEnglishLevel.Location = new Point(73, 40);
            comboEnglishLevel.Name = "comboEnglishLevel";
            comboEnglishLevel.Size = new Size(121, 23);
            comboEnglishLevel.TabIndex = 1;
            comboEnglishLevel.SelectedIndexChanged += comboEnglishLevel_SelectedIndexChanged;
            // 
            // checkHasCertificate
            // 
            checkHasCertificate.AutoSize = true;
            checkHasCertificate.Location = new Point(78, 95);
            checkHasCertificate.Name = "checkHasCertificate";
            checkHasCertificate.Size = new Size(116, 19);
            checkHasCertificate.TabIndex = 2;
            checkHasCertificate.Text = "Есть сертификат";
            checkHasCertificate.UseVisualStyleBackColor = true;
            checkHasCertificate.CheckedChanged += checkHasCertificate_CheckedChanged;
            // 
            // groupCertificate
            // 
            groupCertificate.Controls.Add(lblCertDate);
            groupCertificate.Controls.Add(lblCertName);
            groupCertificate.Controls.Add(dateCertificate);
            groupCertificate.Controls.Add(txtCertificateName);
            groupCertificate.Enabled = false;
            groupCertificate.Location = new Point(28, 135);
            groupCertificate.Name = "groupCertificate";
            groupCertificate.Size = new Size(213, 138);
            groupCertificate.TabIndex = 3;
            groupCertificate.TabStop = false;
            groupCertificate.Text = "Данные сертификата";
            // 
            // lblCertDate
            // 
            lblCertDate.AutoSize = true;
            lblCertDate.Location = new Point(13, 77);
            lblCertDate.Name = "lblCertDate";
            lblCertDate.Size = new Size(98, 15);
            lblCertDate.TabIndex = 5;
            lblCertDate.Text = "Дата получения:";
            // 
            // lblCertName
            // 
            lblCertName.AutoSize = true;
            lblCertName.Location = new Point(6, 28);
            lblCertName.Name = "lblCertName";
            lblCertName.Size = new Size(62, 15);
            lblCertName.TabIndex = 4;
            lblCertName.Text = "Название:";
            lblCertName.Click += lblCertName_Click;
            // 
            // dateCertificate
            // 
            dateCertificate.Format = DateTimePickerFormat.Short;
            dateCertificate.Location = new Point(6, 109);
            dateCertificate.Name = "dateCertificate";
            dateCertificate.Size = new Size(200, 23);
            dateCertificate.TabIndex = 4;
            dateCertificate.ValueChanged += dateCertificate_ValueChanged;
            // 
            // txtCertificateName
            // 
            txtCertificateName.Location = new Point(6, 46);
            txtCertificateName.Name = "txtCertificateName";
            txtCertificateName.Size = new Size(100, 23);
            txtCertificateName.TabIndex = 0;
            txtCertificateName.TextChanged += txtCertificateName_TextChanged;
            // 
            // btnOK
            // 
            btnOK.BackColor = Color.Lime;
            btnOK.Location = new Point(103, 321);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 5;
            btnOK.Text = "Добавить";
            btnOK.UseVisualStyleBackColor = false;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Red;
            btnCancel.Location = new Point(104, 359);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // AddEnglishForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(263, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(groupCertificate);
            Controls.Add(checkHasCertificate);
            Controls.Add(comboEnglishLevel);
            Controls.Add(lblLevel);
            Name = "AddEnglishForm";
            Text = "Добавить знание английского";
            Load += AddEnglishForm_Load;
            groupCertificate.ResumeLayout(false);
            groupCertificate.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLevel;
        private ComboBox comboEnglishLevel;
        private CheckBox checkHasCertificate;
        private GroupBox groupCertificate;
        private Label lblCertName;
        private TextBox txtCertificateName;
        private Label lblCertDate;
        private DateTimePicker dateCertificate;
        private Button btnOK;
        private Button btnCancel;
    }
}