using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class EnglishDecorator : EmployeeDecorator
    {
        public string Level { get; set; }
        public string CertificateName { get; set; }
        public DateTime? CertificateDate { get; set; }

        public EnglishDecorator(Employee employee, string level,
            string certName = null, DateTime? certDate = null)
            : base(employee)
        {
            Level = level;
            CertificateName = certName;
            CertificateDate = certDate;
            this.BankService = employee.BankService;
        }

        /// Возвращает информацию о сотруднике с указанием знания английского
        /// </summary>
        /// <returns>Строка с информацией о сотруднике и знании английского</returns>
        public override string GetInfo()
        {
            string baseInfo = _employee.GetInfo();
            if (!string.IsNullOrEmpty(CertificateName))
                return $"{baseInfo}, знает английский ({Level}, сертификат: {CertificateName})";
            else
                return $"{baseInfo}, знает английский ({Level})";
        }
    }
}
