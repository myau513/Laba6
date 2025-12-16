using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class LabAssistant : Employee
    {
        /// <summary>
        /// Конструктор лаборанта
        /// </summary>
        /// <param name="name">Имя лаборанта</param>
        /// <param name="salary">Базовая зарплата</param>
        public LabAssistant(string name, decimal salary) : base(name, salary) { }

        /// <summary>
        /// Возвращает информацию о должности лаборанта
        /// </summary>
        /// <returns>"Лаборант"</returns>
        public override string GetInfo()
        {
            return "Лаборант";
        }
    }
}
