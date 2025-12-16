using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class SberbankService : BankService
    {
        /// <summary>
        /// Рассчитывает зарплату с учетом комиссии 1%
        /// </summary>
        /// <param name="baseSalary">Базовая зарплата сотрудника</param>
        /// <returns>Базовая зарплата минус 1% комиссии</returns>
        public override decimal CalculateSalary(decimal baseSalary) => baseSalary * 0.99m;

        /// <summary>
        /// Возвращает название банковского сервиса
        /// </summary>
        /// <returns>"Сбербанк"</returns>
        public override string GetName() => "Сбербанк";
    }
}
