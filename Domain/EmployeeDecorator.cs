using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public abstract class EmployeeDecorator : Employee
    {
        /// <summary>
        /// Обернутый сотрудник
        /// </summary>
        protected Employee _employee;

        /// <summary>
        /// Конструктор декоратора
        /// </summary>
        /// <param name="employee">Сотрудник для декорирования</param>
        public EmployeeDecorator(Employee employee)
            : base(employee.Name, employee.BaseSalary)
        {
            _employee = employee;
            this.Id = employee.Id;
            this.BankService = employee.BankService;
        }

        /// <summary>
        /// Возвращает информацию о сотруднике
        /// </summary>
        /// <returns>Строка с информацией о сотруднике</returns>
        public override string GetInfo() => _employee.GetInfo();
    }
}