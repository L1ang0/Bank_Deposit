namespace BankDepositConsoleApp.Models
{
    public enum TransactionType { Deposit, Withdraw, Interest }

    public class Transaction
    {
        public TransactionType Type { get; }
        public decimal Amount { get; }
        public DateTime Date { get; }
        public string Description { get; }

        public Transaction(TransactionType type, decimal amount, DateTime date, string? description)
        {
            Type = type;
            Amount = amount;
            Date = date;
            Description = description ?? string.Empty;
        }

        public override string ToString()
        {
            return $"[{Date:yyyy-MM-dd HH:mm}] {Type} {Amount:C} - {Description}";
        }
    }
}
