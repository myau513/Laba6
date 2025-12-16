namespace CompanyUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            panelControl = new Panel();
            pictureBox1 = new PictureBox();
            lblNetSalary = new Label();
            btnCalculate = new Button();
            txtBaseSalary = new TextBox();
            lblSelectedInfo = new Label();
            btnApplyBank = new Button();
            groupBoxBank = new GroupBox();
            radioGazprombank = new RadioButton();
            radioSberbank = new RadioButton();
            btnAddDegree = new Button();
            btnAddEnglish = new Button();
            btnAddEmployee = new Button();
            dataGridViewEmployees = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colPosition = new DataGridViewTextBoxColumn();
            colBank = new DataGridViewTextBoxColumn();
            panelControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBoxBank.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("MingLiU_HKSCS-ExtB", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(252, 17);
            label1.Name = "label1";
            label1.Size = new Size(311, 27);
            label1.TabIndex = 0;
            label1.Text = "Управление сотрудниками";
            // 
            // panelControl
            // 
            panelControl.Controls.Add(pictureBox1);
            panelControl.Controls.Add(lblNetSalary);
            panelControl.Controls.Add(btnCalculate);
            panelControl.Controls.Add(txtBaseSalary);
            panelControl.Controls.Add(lblSelectedInfo);
            panelControl.Controls.Add(btnApplyBank);
            panelControl.Controls.Add(groupBoxBank);
            panelControl.Controls.Add(btnAddDegree);
            panelControl.Controls.Add(btnAddEnglish);
            panelControl.Controls.Add(btnAddEmployee);
            panelControl.Dock = DockStyle.Left;
            panelControl.Location = new Point(0, 0);
            panelControl.Name = "panelControl";
            panelControl.Size = new Size(246, 450);
            panelControl.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 26);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(50, 63);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // lblNetSalary
            // 
            lblNetSalary.AutoSize = true;
            lblNetSalary.Location = new Point(85, 392);
            lblNetSalary.Name = "lblNetSalary";
            lblNetSalary.Size = new Size(75, 15);
            lblNetSalary.TabIndex = 8;
            lblNetSalary.Text = "К выплате: 0";
            // 
            // btnCalculate
            // 
            btnCalculate.Enabled = false;
            btnCalculate.Location = new Point(59, 356);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(135, 23);
            btnCalculate.TabIndex = 7;
            btnCalculate.Text = "Рассчитать";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // txtBaseSalary
            // 
            txtBaseSalary.Location = new Point(74, 327);
            txtBaseSalary.Name = "txtBaseSalary";
            txtBaseSalary.PlaceholderText = "Введите зарплату";
            txtBaseSalary.Size = new Size(110, 23);
            txtBaseSalary.TabIndex = 6;
            // 
            // lblSelectedInfo
            // 
            lblSelectedInfo.AutoSize = true;
            lblSelectedInfo.Location = new Point(78, 278);
            lblSelectedInfo.Name = "lblSelectedInfo";
            lblSelectedInfo.Size = new Size(74, 15);
            lblSelectedInfo.TabIndex = 5;
            lblSelectedInfo.Text = "Выбран: нет";
            // 
            // btnApplyBank
            // 
            btnApplyBank.Location = new Point(48, 252);
            btnApplyBank.Name = "btnApplyBank";
            btnApplyBank.Size = new Size(152, 23);
            btnApplyBank.TabIndex = 4;
            btnApplyBank.Text = "Применить банк";
            btnApplyBank.UseVisualStyleBackColor = true;
            btnApplyBank.Click += btnApplyBank_Click;
            // 
            // groupBoxBank
            // 
            groupBoxBank.Controls.Add(radioGazprombank);
            groupBoxBank.Controls.Add(radioSberbank);
            groupBoxBank.Location = new Point(59, 131);
            groupBoxBank.Name = "groupBoxBank";
            groupBoxBank.Size = new Size(144, 115);
            groupBoxBank.TabIndex = 3;
            groupBoxBank.TabStop = false;
            groupBoxBank.Text = "Банковский сервис";
            // 
            // radioGazprombank
            // 
            radioGazprombank.AutoSize = true;
            radioGazprombank.Location = new Point(12, 64);
            radioGazprombank.Name = "radioGazprombank";
            radioGazprombank.Size = new Size(131, 19);
            radioGazprombank.TabIndex = 1;
            radioGazprombank.Text = "Газпромбанк (15%)";
            radioGazprombank.UseVisualStyleBackColor = true;
            // 
            // radioSberbank
            // 
            radioSberbank.AutoSize = true;
            radioSberbank.Checked = true;
            radioSberbank.Location = new Point(12, 22);
            radioSberbank.Name = "radioSberbank";
            radioSberbank.Size = new Size(106, 19);
            radioSberbank.TabIndex = 0;
            radioSberbank.TabStop = true;
            radioSberbank.Text = "Сбербанк (1%)";
            radioSberbank.UseVisualStyleBackColor = true;
            radioSberbank.CheckedChanged += radioSberbank_CheckedChanged;
            // 
            // btnAddDegree
            // 
            btnAddDegree.Enabled = false;
            btnAddDegree.Location = new Point(71, 75);
            btnAddDegree.Name = "btnAddDegree";
            btnAddDegree.Size = new Size(159, 23);
            btnAddDegree.TabIndex = 2;
            btnAddDegree.Text = "Добавить ученую степень";
            btnAddDegree.UseVisualStyleBackColor = true;
            btnAddDegree.Click += btnAddDegree_Click;
            // 
            // btnAddEnglish
            // 
            btnAddEnglish.Enabled = false;
            btnAddEnglish.Location = new Point(71, 46);
            btnAddEnglish.Name = "btnAddEnglish";
            btnAddEnglish.Size = new Size(159, 23);
            btnAddEnglish.TabIndex = 1;
            btnAddEnglish.Text = "Добавить английский";
            btnAddEnglish.UseVisualStyleBackColor = true;
            btnAddEnglish.Click += btnAddEnglish_Click;
            // 
            // btnAddEmployee
            // 
            btnAddEmployee.Location = new Point(71, 17);
            btnAddEmployee.Name = "btnAddEmployee";
            btnAddEmployee.Size = new Size(159, 23);
            btnAddEmployee.TabIndex = 0;
            btnAddEmployee.Text = "Добавить сотрудника";
            btnAddEmployee.UseVisualStyleBackColor = true;
            btnAddEmployee.Click += btnAddEmployee_Click;
            // 
            // dataGridViewEmployees
            // 
            dataGridViewEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEmployees.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colPosition, colBank });
            dataGridViewEmployees.Dock = DockStyle.Fill;
            dataGridViewEmployees.Location = new Point(246, 0);
            dataGridViewEmployees.Name = "dataGridViewEmployees";
            dataGridViewEmployees.Size = new Size(554, 450);
            dataGridViewEmployees.TabIndex = 2;
            dataGridViewEmployees.CellContentClick += dataGridViewEmployees_CellContentClick;
            dataGridViewEmployees.SelectionChanged += dataGridViewEmployees_SelectionChanged;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colName
            // 
            colName.HeaderText = "Имя";
            colName.Name = "colName";
            // 
            // colPosition
            // 
            colPosition.HeaderText = "Должность(ДопСведения)";
            colPosition.Name = "colPosition";
            colPosition.Width = 200;
            // 
            // colBank
            // 
            colBank.HeaderText = "Банк";
            colBank.Name = "colBank";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewEmployees);
            Controls.Add(panelControl);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            panelControl.ResumeLayout(false);
            panelControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBoxBank.ResumeLayout(false);
            groupBoxBank.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panelControl;
        private GroupBox groupBoxBank;
        private RadioButton radioGazprombank;
        private RadioButton radioSberbank;
        private Button btnAddDegree;
        private Button btnAddEnglish;
        private Button btnAddEmployee;
        private Label lblNetSalary;
        private Button btnCalculate;
        private TextBox txtBaseSalary;
        private Label lblSelectedInfo;
        private Button btnApplyBank;
        private DataGridView dataGridViewEmployees;
        private PictureBox pictureBox1;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPosition;
        private DataGridViewTextBoxColumn colBank;
    }
}
