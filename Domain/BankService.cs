using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public abstract class BankService : IBankService
    {
        /// <summary>
        /// Рассчитывает зарплату с учетом комиссии банка
        /// </summary>
        /// <param name="baseSalary">Базовая зарплата сотрудника</param>
        /// <returns>Зарплата после вычета комиссии банка</returns>
        public abstract decimal CalculateSalary(decimal baseSalary);

        /// <summary>
        /// Возвращает название банковского сервиса
        /// </summary>
        /// <returns>Название банка</returns>
        public abstract string GetName();
    }
}
