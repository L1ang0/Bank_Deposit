using System.Collections.Generic;

namespace BankDepositConsoleApp.Models
{
    /// Базовый абстрактный класс счёта.

    public abstract class Account
    {
        public int Id { get; }
        public string Title { get; }
        public decimal Balance { get; protected set; }

        // Коллекция транзакций (история)
        public List<Transaction> Transactions { get; } = new();

        // Делегат + событие (nullable)
        public delegate void TransactionHandler(Transaction t);
        public event TransactionHandler? OnTransaction;

        protected Account(int id, string title, decimal initial)
        {
            Id = id;
            Title = title ?? string.Empty;
            Balance = initial;
        }

        // Виртуальный метод пополнения
        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Сумма пополнения должна быть положительной.");
            Balance += amount;
            var t = new Transaction(TransactionType.Deposit, amount, DateTime.Now, "Пополнение");
            Transactions.Add(t);
            RaiseTransaction(t);
        }

        // Виртуальный метод снятия
        public virtual void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Сумма снятия должна быть положительной.");
            if (amount > Balance) throw new InvalidOperationException("Недостаточно средств.");
            Balance -= amount;
            var t = new Transaction(TransactionType.Withdraw, amount, DateTime.Now, "Снятие");
            Transactions.Add(t);
            RaiseTransaction(t);
        }

        // Абстрактный метод расчёта процентов
        public abstract decimal CalculateInterest(DateTime from, DateTime to);

        // Защищённый метод для корректного вызова события (чтобы наследники не вызывали событие напрямую)
        protected void RaiseTransaction(Transaction t)
        {
            OnTransaction?.Invoke(t);
        }
    }
}
