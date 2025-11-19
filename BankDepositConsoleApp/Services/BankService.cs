using System.Xml.Linq;
using BankDepositConsoleApp.Models;
using System.Linq;

namespace BankDepositConsoleApp.Services
{

    /// Сервис загрузки депозитов из XML, управление коллекцией депозитов,

    public class BankService
    {
        private readonly List<DepositAccount> deposits = new();

        private readonly string xmlPath;
        private readonly string transactionsLogPath;

        public BankService(string xmlPath)
        {
            this.xmlPath = xmlPath;
            transactionsLogPath = Path.Combine(AppContext.BaseDirectory, "Data", "transactions.log");
            LoadDepositsFromXml();
        }

        // LINQ to XML: загрузка депозитов
        private void LoadDepositsFromXml()
        {
            if (!File.Exists(xmlPath))
            {
                Console.WriteLine($"XML-файл не найден: {xmlPath}");
                return;
            }

            XElement root = XElement.Load(xmlPath);

            var items = root.Elements("Deposit")
                .Select(el => new
                {
                    Id = (int?)el.Attribute("Id") ?? 0,
                    Title = (string?)el.Element("Title") ?? "Без имени",
                    Initial = (decimal?)el.Element("Initial") ?? 0m,
                    AnnualRate = (decimal?)el.Element("AnnualRate") ?? 0m,
                    Opened = (DateTime?)el.Element("Opened") ?? DateTime.Now
                });

            foreach (var it in items)
            {
                var acc = new DepositAccount(it.Id, it.Title, it.Initial, it.AnnualRate, it.Opened);
                acc.OnTransaction += HandleTransaction;
                deposits.Add(acc);
            }

            Console.WriteLine($"Загружено депозитов: {deposits.Count}");
        }

        // Обработчик транзакции: логирование в файл
        private void HandleTransaction(Transaction t)
        {
            var line = $"{t.Date:yyyy-MM-dd HH:mm}\t{t.Type}\t{t.Amount}\t{t.Description}{Environment.NewLine}";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(transactionsLogPath) ?? "./Data");
                File.AppendAllText(transactionsLogPath, line);
            }
            catch
            {
            }
        }

        // Показать доступные депозиты
        public void PrintAvailableDeposits()
        {
            foreach (var d in deposits)
            {
                Console.WriteLine($"ID={d.Id} | {d.Title} | Баланс: {d.Balance:C} | Ставка: {d.AnnualRate}% | Открыт: {d.OpenedOn:yyyy-MM-dd}");
            }
        }

        // Получить депозит по ID
        public DepositAccount? GetDepositById(int id) => deposits.FirstOrDefault(d => d.Id == id);

        // Получить баланс на определённую дату (пересчет по операциям)
        public decimal GetBalanceAtDate(DepositAccount account, DateTime date)
        {
            // начнём с текущего баланса и «откатим» операции после заданной даты
            decimal b = account.Balance;
            var after = account.Transactions.Where(t => t.Date > date);
            foreach (var t in after)
            {
                if (t.Type == TransactionType.Deposit) b -= t.Amount;
                else b += t.Amount;
            }
            return b;
        }

        // Экспорт всех операций всех депозитов в текстовый файл с применением LINQ to Objects
        public void ExportAllOperationsToText(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Путь к файлу не может быть пустым", nameof(path));

            try
            {
                var directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var lines = deposits
                    .SelectMany(d => d.Transactions.Select(t => new { d.Id, d.Title, t.Date, t.Type, t.Amount, t.Description }))
                    .OrderBy(x => x.Date)
                    .Select(x => $"{x.Date:yyyy-MM-dd HH:mm}\tAcc:{x.Id}\t{x.Title}\t{x.Type}\t{x.Amount:C}\t{x.Description}")
                    .ToArray();

                if (lines.Length == 0)
                {
                    lines = new[] { "Нет операций для экспорта" };
                }

                var header = new[]
                {
            "Выписка по всем операциям всех счетов",
            $"Дата экспорта: {DateTime.Now:yyyy-MM-dd HH:mm}",
            "Дата и время\tСчёт\tНазвание\tТип\tСумма\tОписание",
            new string('-', 80)
        };

                File.WriteAllLines(path, header.Concat(lines));
                Console.WriteLine($"Экспортировано {lines.Length} записей в {path}");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ошибка при экспорте всех операций: {ex.Message}", ex);
            }
        }

        // Экспорт выписки по одному аккаунту за заданный интервал
        public void ExportAccountOperationsToText(DepositAccount account, DateTime from, DateTime to, string path)
        {
            if (account == null)
                throw new ArgumentNullException(nameof(account), "Счёт не может быть null");

            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Путь к файлу не может быть пустым", nameof(path));

            if (to < from)
                throw new ArgumentException("Конечная дата не может быть раньше начальной");

            try
            {
                // Создаем директорию, если её нет
                var directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var lines = account.Transactions
                    .Where(t => t.Date >= from && t.Date <= to)
                    .OrderBy(t => t.Date)
                    .Select(t => $"{t.Date:yyyy-MM-dd HH:mm}\t{t.Type}\t{t.Amount:C}\t{t.Description}")
                    .ToArray();

                if (lines.Length == 0)
                {
                    lines = new[] { "Нет операций за указанный период" };
                }

                // Добавляем заголовок
                var header = new[]
                {
            $"Выписка по счёту: {account.Title} (ID: {account.Id})",
            $"Период: с {from:yyyy-MM-dd} по {to:yyyy-MM-dd}",
            $"Текущий баланс: {account.Balance:C}",
            "Дата и время\tТип операции\tСумма\tОписание",
            new string('-', 60)
        };

                File.WriteAllLines(path, header.Concat(lines));
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ошибка при сохранении выписки: {ex.Message}", ex);
            }
        }
    }
}
