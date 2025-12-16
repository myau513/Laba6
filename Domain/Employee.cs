namespace Domain
{
    public abstract class Employee
    {
        private static int _nextId = 1;

        public int Id { get; protected set; }

        public string Name { get; set; }

        public decimal BaseSalary { get; set; }

        public IBankService BankService { get; set; }

        public Employee(string name, decimal salary)
        {
            Id = _nextId++;
            Name = name;
            BaseSalary = salary;
            BankService = new SberbankService();
        }

        /// <summary>
        /// Возвращает информацию о сотруднике (должность)
        /// </summary>
        /// <returns>Строка с информацией о сотруднике</returns>
        public virtual string GetInfo()
        {
            return "Сотрудник";
        }

        /// <summary>
        /// Рассчитывает итоговую зарплату с учетом комиссии банка
        /// </summary>
        /// <returns>Зарплата после вычета банковской комиссии</returns>
        public decimal CalculateSalary()
        {
            return BankService?.CalculateSalary(BaseSalary) ?? BaseSalary;
        }
    }
}