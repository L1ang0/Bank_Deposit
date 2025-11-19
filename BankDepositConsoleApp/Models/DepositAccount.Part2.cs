namespace BankDepositConsoleApp.Models
{
    // partial – часть 2: методы, константы, readonly, static
    public partial class DepositAccount
    {
        // константа минимальной суммы пополнения
        public const decimal MinDeposit = 100m;

        // read-only поле
        public readonly Guid AccountGuid = Guid.NewGuid();

        // статическое поле (счетчик)
        public static int InstancesCreated = 0;

        // дополнительный конструктор (без даты открытия)
        public DepositAccount(int id, string title, decimal initial, decimal annualRate)
            : this(id, title, initial, annualRate, DateTime.Now)
        {
            InstancesCreated++;
        }

        // Реализация абстрактного метода расчёта процентов
        public override decimal CalculateInterest(DateTime from, DateTime to)
        {
            if (to <= from) return 0m;
            var days = (to - from).Days;
            if (days <= 0) return 0m;
            decimal dailyRate = annualRate / 365m / 100m; 
            decimal interest = Balance * dailyRate * days;
            return Math.Round(interest, 2);
        }

        // метод снятия процентов: создаёт транзакцию типа Interest и уменьшает баланс
        public decimal WithdrawInterest()
        {
            var now = DateTime.Now;
            DateTime from = Transactions.Count == 0 ? openedOn : Transactions[^1].Date;
            var interest = CalculateInterest(from, now);
            if (interest <= 0) return 0m;
            Balance -= interest;
            var t = new Transaction(TransactionType.Interest, interest, now, "Выплата процентов");
            Transactions.Add(t);
            RaiseTransaction(t);
            return interest;
        }

        // Переопределение Deposit с проверкой минимальной суммы
        public override void Deposit(decimal amount)
        {
            if (amount < MinDeposit) throw new ArgumentException($"Минимальная сумма пополнения {MinDeposit:C}.");
            base.Deposit(amount);
        }
    }
}
