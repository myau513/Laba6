using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class ProjectManager : Employee
    {
        public ProjectManager(string name, decimal salary) : base(name, salary) { }

        /// <summary>
        /// Возвращает информацию о должности менеджера проекта
        /// </summary>
        /// <returns>"Менеджер проекта"</returns>
        public override string GetInfo()
        {
            return "Менеджер проекта";
        }
    }
}
