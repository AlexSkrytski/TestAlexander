namespace Test1Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount(0); // Начальный баланс 0
            bool inMainMenu = true;

            while (inMainMenu)
            {
                Console.Clear();
                Console.WriteLine("=== БАНКОВСКОЕ МЕНЮ ===");
                Console.WriteLine("1. Пополнить счет");
                Console.WriteLine("2. Снять со счета");
                Console.WriteLine("3. Показать баланс");
                Console.WriteLine("4. Выход");
                Console.Write("\nВыберите пункт меню (1-4): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PerformDeposit(account);
                        break;
                    case "2":
                        PerformWithdraw(account);
                        break;
                    case "3":
                        ShowBalance(account);
                        break;
                    case "4":
                        inMainMenu = false;
                        Console.WriteLine("До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный ввод. Нажмите любую клавишу, чтобы попробовать снова...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void PerformDeposit(BankAccount account)
        {
            Console.Clear();
            Console.WriteLine("=== ПОПОЛНЕНИЕ СЧЕТА ===");
            Console.Write("Введите сумму для пополнения (или '0' для возврата): ");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                account.Deposit(amount);
                Console.WriteLine($"Успешно! Ваш новый баланс: {account.GetBalance():F2} руб.");
            }
            else if (amount == 0)
            {
                return; // Возврат в главное меню
            }
            else
            {
                Console.WriteLine("Ошибка: сумма должна быть больше нуля.");
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        static void PerformWithdraw(BankAccount account)
        {
            Console.Clear();
            Console.WriteLine("=== СНЯТИЕ СО СЧЕТА ===");
            Console.Write("Введите сумму для снятия (или '0' для возврата): ");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                if (account.Withdraw(amount))
                {
                    Console.WriteLine($"Успешно! Снято: {amount:F2} руб. Ваш остаток: {account.GetBalance():F2} руб.");
                }
                else
                {
                    Console.WriteLine("Ошибка: недостаточно средств или сумма указана неверно.");
                }
            }
            else if (amount == 0)
            {
                return; // Возврат в главное меню
            }
            else
            {
                Console.WriteLine("Ошибка: введите корректное число.");
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата возврата в меню...");
            Console.ReadKey();
        }

        static void ShowBalance(BankAccount account)
        {
            Console.Clear();
            Console.WriteLine("=== БАЛАНС ===");
            Console.WriteLine($"Текущий баланс: {account.GetBalance():F2} руб.");
            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

    }
}