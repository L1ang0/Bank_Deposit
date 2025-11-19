using BankDepositConsoleApp.Models;

namespace BankDepositConsoleApp.Extensions
{
    public static class TransactionExtensions
    {
        public static void PrintTransactions(this IEnumerable<Transaction> transactions)
        {
            if (transactions == null) return;

            int index = 1;
            foreach (var t in transactions)
            {
                string typeSymbol = t.Type switch
                {
                    TransactionType.Deposit => "[+]",
                    TransactionType.Withdraw => "[-]",
                    TransactionType.Interest => "[%]",
                    _ => "[ ]"
                };

                ConsoleColor color = t.Type switch
                {
                    TransactionType.Deposit => ConsoleColor.Green,
                    TransactionType.Withdraw => ConsoleColor.Red,
                    TransactionType.Interest => ConsoleColor.Yellow,
                    _ => ConsoleColor.White
                };

                Console.ForegroundColor = color;
                Console.Write($"{index,3}. {typeSymbol} ");
                Console.Write($"{t.Date:dd.MM.yyyy HH:mm} ");
                Console.Write($"{t.Type,-10} ");
                Console.Write($"{t.Amount,10:C} ");
                Console.Write($"- {t.Description}");
                Console.WriteLine();
                Console.ResetColor();
                index++;
            }
        }

        public static string ToRubles(this decimal value) => $"{value:N2} ₽";
    }
}