using BankDepositConsoleApp.Services;
using BankDepositConsoleApp.Models;
using BankDepositConsoleApp.Extensions;

namespace BankDepositConsoleApp
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "Банковская система депозитов";

            try
            {
                var xmlPath = Path.Combine(AppContext.BaseDirectory, "Data", "Deposits.xml");
                var bank = new BankService(xmlPath);

                ShowWelcomeScreen();
                MainMenu(bank);
            }
            catch (Exception ex)
            {
                PrintError($"Критическая ошибка при запуске: {ex.Message}");
                Console.WriteLine("\nНажмите любую клавишу для выхода...");
                Console.ReadKey();
            }
        }

        static void ShowWelcomeScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                                                              ║");
            Console.WriteLine("║                   БАНКОВСКАЯ СИСТЕМА                         ║");
            Console.WriteLine("║                  УПРАВЛЕНИЕ ДЕПОЗИТАМИ                       ║");
            Console.WriteLine("║                                                              ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine("\nДобро пожаловать в систему управления банковскими депозитами!\n");
            Thread.Sleep(1000);
        }

        static void MainMenu(BankService bank)
        {
            while (true)
            {
                Console.Clear();
                PrintHeader("ГЛАВНОЕ МЕНЮ");

                var menuItems = new[]
                {
                    "Выход",
                    "Показать доступные депозиты",
                    "Выбрать депозит (по ID) и работать с ним",
                    "Экспорт выписки по всем операциям (файл)",
                    
                };

                PrintMenu(menuItems);

                var choice = GetUserChoice("Выберите пункт меню", 0, menuItems.Length - 1);

                switch (choice)
                {
                    case 1:
                        Console.Clear();
                        PrintHeader("ДОСТУПНЫЕ ДЕПОЗИТЫ");
                        bank.PrintAvailableDeposits();
                        PressAnyKey();
                        break;
                    case 2:
                        SelectDepositMenu(bank);
                        break;
                    case 3:
                        ExportAllOperationsMenu(bank);
                        break;
                    case 0:
                        ShowExitScreen();
                        return;
                }
            }
        }

        static void SelectDepositMenu(BankService bank)
        {
            Console.Clear();
            PrintHeader("ВЫБОР ДЕПОЗИТА");
            bank.PrintAvailableDeposits();
            Console.WriteLine();

            var input = GetUserInput("Введите ID депозита");
            if (!int.TryParse(input, out int id))
            {
                PrintError("Неверный формат ID. Должно быть целое число.");
                PressAnyKey();
                return;
            }

            var acc = bank.GetDepositById(id);
            if (acc == null)
            {
                PrintError("Депозит не найден.");
                PressAnyKey();
                return;
            }

            InteractWithDeposit(bank, acc);
        }

        static void ExportAllOperationsMenu(BankService bank)
        {
            Console.Clear();
            PrintHeader("ЭКСПОРТ ВСЕХ ОПЕРАЦИЙ");

            var defaultPath = Path.Combine(AppContext.BaseDirectory, "Data", $"AllOperations_{DateTime.Now:yyyyMMddHHmmss}.txt");
            var path = GetUserInput($"Путь файла для экспорта\n[по умолчанию: {Path.GetFileName(defaultPath)}]", true);

            if (string.IsNullOrWhiteSpace(path))
            {
                path = defaultPath;
                PrintSuccess($"Используется путь по умолчанию: {path}");
            }

            try
            {
                Console.WriteLine();
                ShowLoading("Экспорт операций...");
                bank.ExportAllOperationsToText(path);
                PrintSuccess($"Успешно экспортировано в файл: {path}");
            }
            catch (Exception ex)
            {
                PrintError($"Ошибка при экспорте: {ex.Message}");
            }

            PressAnyKey();
        }

        static void InteractWithDeposit(BankService bank, DepositAccount acc)
        {
            while (true)
            {
                Console.Clear();
                PrintAccountHeader(acc);

                var menuItems = new[]
                {
                    "Назад в главное меню",
                    "Показать текущий баланс",
                    "Остаток на дату",
                    "Рассчитать проценты за период",
                    "Снять начисленные проценты",
                    "Пополнить счет",
                    "Посмотреть историю операций",
                    "Сохранить выписку по счету (файл)",

                };

                PrintMenu(menuItems);

                var choice = GetUserChoice("Выберите операцию", 0, menuItems.Length - 1);

                switch (choice)
                {
                    case 1:
                        ShowCurrentBalance(acc);
                        break;
                    case 2:
                        ShowBalanceAtDate(bank, acc);
                        break;
                    case 3:
                        CalculateInterestForPeriod(acc);
                        break;
                    case 4:
                        WithdrawInterest(acc);
                        break;
                    case 5:
                        DepositMoney(acc);
                        break;
                    case 6:
                        ShowTransactionHistory(acc);
                        break;
                    case 7:
                        ExportAccountStatement(bank, acc);
                        break;
                    case 0:
                        return;
                }
            }
        }

        static void ShowCurrentBalance(DepositAccount acc)
        {
            Console.Clear();
            PrintHeader("ТЕКУЩИЙ БАЛАНС");
            PrintAccountInfo(acc);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n┌─────────────────────────────────────┐");
            Console.WriteLine($"  ТЕКУЩИЙ БАЛАНС: {acc.Balance,12:C}  ");
            Console.WriteLine($"└─────────────────────────────────────┘");
            Console.ResetColor();

            PressAnyKey();
        }

        static void ShowBalanceAtDate(BankService bank, DepositAccount acc)
        {
            Console.Clear();
            PrintHeader("ОСТАТОК НА ДАТУ");
            PrintAccountInfo(acc);

            var dateInput = GetUserInput("Введите дату (yyyy-MM-dd)");
            if (!DateTime.TryParse(dateInput, out DateTime date))
            {
                PrintError("Неверный формат даты. Используйте формат yyyy-MM-dd.");
                PressAnyKey();
                return;
            }

            var balance = bank.GetBalanceAtDate(acc, date);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n┌─────────────────────────────────────┐");
            Console.WriteLine($"  ОСТАТОК НА {date:yyyy-MM-dd}: {balance,12:C}  ");
            Console.WriteLine($"└─────────────────────────────────────┘");
            Console.ResetColor();

            PressAnyKey();
        }

        static void CalculateInterestForPeriod(DepositAccount acc)
        {
            Console.Clear();
            PrintHeader("РАСЧЕТ ПРОЦЕНТОВ");
            PrintAccountInfo(acc);

            Console.WriteLine("Введите период для расчета процентов:\n");

            var fromInput = GetUserInput("Начальная дата (yyyy-MM-dd)");
            if (!DateTime.TryParse(fromInput, out DateTime from))
            {
                PrintError("Неверный формат начальной даты.");
                PressAnyKey();
                return;
            }

            var toInput = GetUserInput("Конечная дата (yyyy-MM-dd)");
            if (!DateTime.TryParse(toInput, out DateTime to))
            {
                PrintError("Неверный формат конечной даты.");
                PressAnyKey();
                return;
            }

            if (to <= from)
            {
                PrintError("Конечная дата должна быть позже начальной.");
                PressAnyKey();
                return;
            }

            var interest = acc.CalculateInterest(from, to);

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\n┌─────────────────────────────────────┐");
            Console.WriteLine($"  ПРОЦЕНТЫ ЗА ПЕРИОД: {interest,12:C}  ");
            Console.WriteLine($"  Период: {from:dd.MM.yyyy} - {to:dd.MM.yyyy}");
            Console.WriteLine($"  Ставка: {acc.AnnualRate}% годовых");
            Console.WriteLine($"└─────────────────────────────────────┘");
            Console.ResetColor();

            PressAnyKey();
        }

        static void WithdrawInterest(DepositAccount acc)
        {
            Console.Clear();
            PrintHeader("СНЯТИЕ ПРОЦЕНТОВ");
            PrintAccountInfo(acc);

            try
            {
                Console.WriteLine();
                ShowLoading("Расчет процентов...");
                var withdrawn = acc.WithdrawInterest();

                if (withdrawn > 0)
                {
                    PrintSuccess($"Успешно снято процентов: {withdrawn:C}");
                    Console.WriteLine($"Новый баланс: {acc.Balance:C}");
                }
                else
                {
                    PrintInfo("Нет начисленных процентов для снятия.");
                }
            }
            catch (Exception ex)
            {
                PrintError($"Ошибка при снятии процентов: {ex.Message}");
            }

            PressAnyKey();
        }

        static void DepositMoney(DepositAccount acc)
        {
            Console.Clear();
            PrintHeader("ПОПОЛНЕНИЕ СЧЕТА");
            PrintAccountInfo(acc);

            var sumInput = GetUserInput("Сумма пополнения");
            if (!decimal.TryParse(sumInput, out decimal sum))
            {
                PrintError("Неверный формат суммы.");
                PressAnyKey();
                return;
            }

            try
            {
                acc.Deposit(sum);
                PrintSuccess($"Пополнение на {sum:C} успешно выполнено!");
                Console.WriteLine($"Новый баланс: {acc.Balance:C}");
            }
            catch (Exception ex)
            {
                PrintError($"Ошибка при пополнении: {ex.Message}");
            }

            PressAnyKey();
        }

        static void ShowTransactionHistory(DepositAccount acc)
        {
            Console.Clear();
            PrintHeader("ИСТОРИЯ ОПЕРАЦИЙ");
            PrintAccountInfo(acc);

            if (acc.Transactions.Count == 0)
            {
                PrintInfo("История операций пуста.");
            }
            else
            {
                Console.WriteLine($"\nВсего операций: {acc.Transactions.Count}\n");
                acc.Transactions.PrintTransactions();
            }

            PressAnyKey();
        }

        static void ExportAccountStatement(BankService bank, DepositAccount acc)
        {
            Console.Clear();
            PrintHeader("ЭКСПОРТ ВЫПИСКИ");
            PrintAccountInfo(acc);

            var defaultPath = Path.Combine(AppContext.BaseDirectory, "Data", $"report_{acc.Id}_{DateTime.Now:yyyyMMddHHmmss}.txt");
            var filePath = GetUserInput($"Файл для выписки\n[по умолчанию: {Path.GetFileName(defaultPath)}]", true);

            if (string.IsNullOrWhiteSpace(filePath))
            {
                filePath = defaultPath;
                PrintInfo($"Используется путь по умолчанию: {Path.GetFileName(filePath)}");
            }

            Console.WriteLine("\nВведите период для выписки:");
            var fromInput = GetUserInput("Начальная дата (yyyy-MM-dd)");
            if (!DateTime.TryParse(fromInput, out DateTime fromDate))
            {
                PrintError("Неверный формат начальной даты.");
                PressAnyKey();
                return;
            }

            var toInput = GetUserInput("Конечная дата (yyyy-MM-dd)");
            if (!DateTime.TryParse(toInput, out DateTime toDate))
            {
                PrintError("Неверный формат конечной даты.");
                PressAnyKey();
                return;
            }

            if (toDate < fromDate)
            {
                PrintError("Конечная дата не может быть раньше начальной.");
                PressAnyKey();
                return;
            }

            try
            {
                Console.WriteLine();
                ShowLoading("Формирование выписки...");
                bank.ExportAccountOperationsToText(acc, fromDate, toDate, filePath);
                PrintSuccess($"Выписка успешно сохранена в файл: {Path.GetFileName(filePath)}");
                Console.WriteLine($"Период: {fromDate:dd.MM.yyyy} - {toDate:dd.MM.yyyy}");
            }
            catch (Exception ex)
            {
                PrintError($"Ошибка при сохранении выписки: {ex.Message}");
            }

            PressAnyKey();
        }

        #region UI Helper Methods

        static void PrintHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"╔{'═',-60}╗");
            Console.WriteLine($"║ {title,-58} ║");
            Console.WriteLine($"╚{'═',-60}╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        static void PrintAccountHeader(DepositAccount acc)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"╔{'═',-60}╗");
            Console.WriteLine($"║ {acc.Title,-58} ║");
            Console.WriteLine($"║ ID: {acc.Id,-52} ║");
            Console.WriteLine($"╚{'═',-60}╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        static void PrintAccountInfo(DepositAccount acc)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"Счет: {acc.Title}");
            Console.WriteLine($"ID: {acc.Id} | Баланс: {acc.Balance:C} | Ставка: {acc.AnnualRate}%");
            Console.WriteLine($"Открыт: {acc.OpenedOn:dd.MM.yyyy}");
            Console.ResetColor();
        }

        static void PrintMenu(string[] menuItems)
        {
            for (int i = 0; i < menuItems.Length; i++)
            {
                if (i == 0)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.White;
                }

                Console.WriteLine($"  {i}. {menuItems[i]}");
            }
            Console.ResetColor();
            Console.WriteLine();
        }

        static int GetUserChoice(string prompt, int min, int max)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"\n{prompt} [{min}-{max}]: ");
                Console.ResetColor();

                var input = Console.ReadLine();
                if (int.TryParse(input, out int choice) && choice >= min && choice <= max)
                {
                    return choice;
                }

                PrintError($"Неверный выбор. Введите число от {min} до {max}.");
            }
        }

        static string GetUserInput(string prompt, bool allowEmpty = false)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"\n{prompt}: ");
            Console.ResetColor();

            var input = Console.ReadLine()?.Trim();

            if (!allowEmpty && string.IsNullOrWhiteSpace(input))
            {
                PrintError("Это поле не может быть пустым.");
                return GetUserInput(prompt, allowEmpty);
            }

            return input ?? "";
        }

        static void ShowLoading(string message)
        {
            Console.Write($"\n{message}");
            for (int i = 0; i < 3; i++)
            {
                Console.Write(".");
                Thread.Sleep(300);
            }
            Console.WriteLine();
        }

        static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[УСПЕХ] {message}");
            Console.ResetColor();
        }

        static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ОШИБКА] {message}");
            Console.ResetColor();
        }

        static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\n[ИНФО] {message}");
            Console.ResetColor();
        }

        static void PressAnyKey()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n\nНажмите любую клавишу для продолжения...");
            Console.ResetColor();
            Console.ReadKey();
        }

        static void ShowExitScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                                                              ║");
            Console.WriteLine("║                      ДО СВИДАНИЯ!                            ║");
            Console.WriteLine("║          Благодарим за использование нашей системы           ║");
            Console.WriteLine("║                                                              ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Thread.Sleep(1500);

        }

        #endregion
    }
}