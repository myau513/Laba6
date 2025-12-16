using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class GazprombankService : BankService
    {
        /// <summary>
        /// Рассчитывает зарплату с учетом комиссии 15%
        /// </summary>
        /// <param name="baseSalary">Базовая зарплата сотрудника</param>
        /// <returns>Базовая зарплата минус 15% комиссии</returns>
        public override decimal CalculateSalary(decimal baseSalary) => baseSalary * 0.85m;

        /// <summary>
        /// Возвращает название банковского сервиса
        /// </summary>
        /// <returns>"Газпромбанк"</returns>
        public override string GetName() => "Газпромбанк";
    }
}
