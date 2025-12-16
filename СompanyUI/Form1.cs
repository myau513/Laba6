using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Domain;

namespace CompanyUI
{
    public partial class Form1 : Form
    {
        private List<Employee> _employees = new List<Employee>();
        private Employee _selectedEmployee;

        public Form1()
        {
            InitializeComponent();
            SetupDataGridView();
            _employees.Add(new LabAssistant("Ванюша", 50000));
            RefreshEmployeeList();
        }

        /// <summary>
        /// Настраивает DataGridView при запуске
        /// </summary>
        
        private void SetupDataGridView()
        {
            dataGridViewEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEmployees.MultiSelect = false;
            dataGridViewEmployees.ReadOnly = true;
            dataGridViewEmployees.AutoGenerateColumns = false;
            dataGridViewEmployees.SelectionChanged += dataGridViewEmployees_SelectionChanged;
        }

        /// <summary>
        /// Обновляет список сотрудников в DataGridView
        /// </summary>
        
        private void RefreshEmployeeList()
        {
            dataGridViewEmployees.Rows.Clear();
            foreach (var emp in _employees)
            {
                dataGridViewEmployees.Rows.Add(
                    emp.Id,
                    emp.Name,
                    emp.GetInfo(),
                    emp.BankService?.GetName() ?? "Не указан"
                );
            }
            UpdateButtonsState();
        }

        /// <summary>
        /// Обновляет состояние кнопок в зависимости от выбора
        /// </summary>
        
        private void UpdateButtonsState()
        {
            bool hasSelection = (_selectedEmployee != null);
            this.Text = $"Управление сотрудниками (Выбран: {_selectedEmployee?.Name ?? "нет"})";
            btnAddEnglish.Enabled = hasSelection;
            btnAddDegree.Enabled = hasSelection;
            btnApplyBank.Enabled = hasSelection;

            decimal dummy;
            bool canCalculate = hasSelection && decimal.TryParse(txtBaseSalary.Text, out dummy);
            btnCalculate.Enabled = canCalculate;
            txtBaseSalary.Enabled = hasSelection;
        }

        /// <summary>
        /// Обработчик изменения выбора строки в DataGridView
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события</param>
        
        private void dataGridViewEmployees_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewEmployees.SelectedRows.Count > 0)
            {
                var row = dataGridViewEmployees.SelectedRows[0];
                if (row.Cells["colId"].Value != null)
                {
                    int id = Convert.ToInt32(row.Cells["colId"].Value);
                    _selectedEmployee = _employees.Find(emp => emp.Id == id);

                    if (_selectedEmployee != null)
                    {
                        if (_selectedEmployee.BankService is GazprombankService)
                            radioGazprombank.Checked = true;
                        else
                            radioSberbank.Checked = true;

                        lblSelectedInfo.Text = $"Выбран: {_selectedEmployee.Name}";
                        txtBaseSalary.Text = _selectedEmployee.BaseSalary.ToString("F2");
                    }
                }
            }
            else
            {
                _selectedEmployee = null;
                lblSelectedInfo.Text = "Выбран: нет";
                txtBaseSalary.Text = "";
            }
            UpdateButtonsState();
        }

        /// <summary>
        /// Обработчик нажатия кнопки добавления сотрудника
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события</param>
        
        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            using (var form = new AddEmployeeForm())
            {
                if (form.ShowDialog() == DialogResult.OK && form.SelectedEmployee != null)
                {
                    _employees.Add(form.SelectedEmployee);
                    RefreshEmployeeList();

                    dataGridViewEmployees.ClearSelection();
                    if (dataGridViewEmployees.Rows.Count > 0)
                        dataGridViewEmployees.Rows[dataGridViewEmployees.Rows.Count - 1].Selected = true;
                }
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки добавления знания английского
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события</param>
        private void btnAddEnglish_Click(object sender, EventArgs e)
        {
            if (_selectedEmployee == null)
            {
                MessageBox.Show("Сначала выберите сотрудника!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var form = new AddEnglishForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var currentBankService = _selectedEmployee.BankService;

                    Employee employeeToDecorate = _selectedEmployee;
                    EnglishDecorator existingEnglishDecorator = null;

                    Employee current = _selectedEmployee;
                    while (current is EmployeeDecorator decorator)
                    {
                        if (current is EnglishDecorator englishDecorator)
                        {
                            existingEnglishDecorator = englishDecorator;
                            break;
                        }

                        var field = typeof(EmployeeDecorator).GetField("_employee",
                            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        if (field != null)
                        {
                            current = field.GetValue(current) as Employee;
                        }
                        else
                        {
                            break;
                        }
                    }

                    Employee decoratedEmployee;

                    if (existingEnglishDecorator != null)
                    {
                        existingEnglishDecorator.Level = form.Level;
                        existingEnglishDecorator.CertificateName = form.CertificateName;
                        existingEnglishDecorator.CertificateDate = form.CertificateDate;
                        decoratedEmployee = _selectedEmployee;
                    }
                    else
                    {
                        decoratedEmployee = new EnglishDecorator(
                            _selectedEmployee,
                            form.Level,
                            form.CertificateName,
                            form.CertificateDate
                        );

                        decoratedEmployee.BankService = currentBankService;

                        int index = _employees.IndexOf(_selectedEmployee);
                        _employees[index] = decoratedEmployee;
                        _selectedEmployee = decoratedEmployee;
                    }

                    RefreshEmployeeList();
                    MessageBox.Show("Английский " + (existingEnglishDecorator != null ? "обновлен" : "добавлен") + "!",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки добавления ученой степени
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события</param>

        private void btnAddDegree_Click(object sender, EventArgs e)
        {
            if (_selectedEmployee == null)
            {
                MessageBox.Show("Сначала выберите сотрудника!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var form = new AddDegreeForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var currentBankService = _selectedEmployee.BankService;

                    var decoratedEmployee = new AcademicDegreeDecorator(
                        _selectedEmployee,
                        form.Field,
                        form.Topic,
                        form.Year
                    );

                    decoratedEmployee.BankService = currentBankService;

                    int index = _employees.IndexOf(_selectedEmployee);
                    _employees[index] = decoratedEmployee;
                    _selectedEmployee = decoratedEmployee;

                    RefreshEmployeeList();
                    MessageBox.Show("Ученая степень добавлена!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        /// <summary>
        /// Обработчик нажатия кнопки применения банковского сервиса
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события</param>

        private void btnApplyBank_Click(object sender, EventArgs e)
        {
            if (_selectedEmployee == null)
            {
                MessageBox.Show("Сначала выберите сотрудника!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            IBankService bankService = radioSberbank.Checked
                ? new SberbankService()
                : new GazprombankService();

            _selectedEmployee.BankService = bankService;
            RefreshEmployeeList();

            MessageBox.Show($"Банк изменен на: {bankService.GetName()}", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Обработчик нажатия кнопки расчета зарплаты
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события</param>

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (_selectedEmployee == null)
            {
                MessageBox.Show("Сначала выберите сотрудника!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtBaseSalary.Text, out decimal baseSalary) || baseSalary <= 0)
            {
                MessageBox.Show("Введите корректную сумму зарплаты (больше 0)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _selectedEmployee.BaseSalary = baseSalary;
            decimal calculatedSalary = _selectedEmployee.CalculateSalary(); 
            lblNetSalary.Text = $"К выплате: {calculatedSalary:C2}";
            RefreshEmployeeList();

            MessageBox.Show($"Зарплата пересчитана!\nБазовая: {baseSalary:C2}\nВыплата: {calculatedSalary:C2}",
                "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Обработчик изменения текста в поле базовой зарплаты
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события</param>

        private void txtBaseSalary_TextChanged(object sender, EventArgs e)
        {
            UpdateButtonsState();
        }

        private void dataGridViewEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void radioSberbank_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}