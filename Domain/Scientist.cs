using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Scientist : Employee
    {
        public Scientist(string name, decimal salary) : base(name, salary) { }

        /// <summary>
        /// Возвращает информацию о должности ученого
        /// </summary>
        /// <returns>"Ученый"</returns>
        public override string GetInfo()
        {
            return "Ученый";
        }
    }
}
