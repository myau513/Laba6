using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class AcademicDegreeDecorator : EmployeeDecorator
    {
        public string Field { get; set; }
        public string ThesisTopic { get; set; }
        public int Year { get; set; }

        public AcademicDegreeDecorator(Employee employee, string field,
            string topic, int year) : base(employee)
        {
            Field = field;
            ThesisTopic = topic;
            Year = year;
            this.BankService = employee.BankService;
        }

        /// <summary>
        /// Возвращает информацию о сотруднике с указанием ученой степени
        /// </summary>
        /// <returns>Строка с информацией о сотруднике и ученой степени</returns>
        public override string GetInfo()
        {
            string baseInfo = _employee.GetInfo();
            return $"{baseInfo}, ученая степень по {Field} ({Year})";
        }
    }
}
