using System;
using System.Windows.Forms;
using Domain;

namespace CompanyUI
{
    public partial class AddEmployeeForm : Form
    {
        public Employee SelectedEmployee { get; private set; }

        public AddEmployeeForm()
        {
            InitializeComponent();

            comboPosition.Items.AddRange(new string[] { "Ученый", "Лаборант", "Менеджер проекта" });
            comboPosition.SelectedIndex = 0;
        }

        /// <summary>
        /// Обработчик нажатия кнопки OK для создания нового сотрудника
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события</param>

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeName.Text))
            {
                MessageBox.Show("Введите имя сотрудника");
                return;
            }

            decimal salary = numGrossSalary.Value;
            string name = txtEmployeeName.Text;

            SelectedEmployee = comboPosition.SelectedIndex switch
            {
                0 => new Scientist(name, salary),
                1 => new LabAssistant(name, salary),
                2 => new ProjectManager(name, salary),
                _ => new LabAssistant(name, salary)
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// Обработчик нажатия кнопки Cancel
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события</param>

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void AddEmployeeForm_Load(object sender, EventArgs e)
        {

        }
    }
}