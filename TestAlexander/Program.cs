namespace TestAlexander
{
    internal class Program
    {

        static void Main(string[] args)
        {
            //Task0(); //Task0 если раскомментить.

            StringInfo stringInfo = null;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ГЛАВНОЕ МЕНЮ ===");
                Console.WriteLine("1. Создать новую строку");
                Console.WriteLine("2. Выполнить валидацию");
                Console.WriteLine("3. Подсчитать количество букв");
                Console.WriteLine("4. Посмотреть текущую строку (ToString)");
                Console.WriteLine("5. Выход");
                Console.Write("Выберите пункт меню (1-5): ");

                string choice = Console.ReadLine();

                if (choice == "5") break;

                switch (choice)
                {
                    case "1":
                        Console.Write("\nВведите строку или символы: ");
                        string input = Console.ReadLine();
                        stringInfo = new StringInfo(input);
                        Console.WriteLine("\nСтрока успешно сохранена! Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;

                    case "2":
                        if (CheckStringCreated(stringInfo))
                        {
                            string error = stringInfo.Validate();
                            if (string.IsNullOrEmpty(error))
                            {
                                Console.WriteLine("\nВалидация пройдена успешно! Ошибок нет.");
                            }
                            else
                            {
                                Console.WriteLine($"\nОшибка валидации: {error}");
                            }
                            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
                            Console.ReadKey();
                        }
                        break;

                    case "3":
                        if (CheckStringCreated(stringInfo))
                        {
                            Console.Write("\nКакую букву посчитать? ");
                            char letter = Console.ReadKey().KeyChar;
                            int count = stringInfo.CountLetter(letter);
                            Console.WriteLine($"\n\nБуква '{letter}' встречается в строке: {count} раз(а).");
                            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
                            Console.ReadKey();
                        }
                        break;

                    case "4":
                        if (CheckStringCreated(stringInfo))
                        {
                            Console.WriteLine($"\nТекущая строка: {stringInfo.ToString()}");
                            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
                            Console.ReadKey();
                        }
                        break;

                    default:
                        Console.WriteLine("\nНеверный выбор. Попробуйте снова.");
                        System.Threading.Thread.Sleep(1000);
                        break;
                }
            }
        }

        // Вспомогательный метод для проверки, создана ли строка
        static bool CheckStringCreated(StringInfo info)
        {
            if (info == null)
            {
                Console.WriteLine("\nСначала создайте строку (Пункт 1)! Нажмите любую клавишу...");
                Console.ReadKey();
                return false;
            }
            return true;


        }


        static void Task0()
        {
            // 1. Задаем логин и пароль
            string correctLogin = "admin";
            string correctPassword = "password123";
            bool isAuthorized = false;

            // Блок ввода (не больше 3 попыток)
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                Console.Clear();
                Console.WriteLine($"Попытка {attempt} из 3");

                Console.Write("Введите логин: ");
                string inputLogin = Console.ReadLine();

                Console.Write("Введите пароль: ");
                string inputPassword = Console.ReadLine();

                if (inputLogin == correctLogin && inputPassword == correctPassword)
                {
                    isAuthorized = true;
                    break;
                }

                Console.WriteLine("Неверный логин или пароль.");

            }

            // 2. Если вход не удался — завершение программы
            if (!isAuthorized)
            {
                Console.WriteLine("\nПревышено количество попыток. Программа завершена.");
                return;
            }

            // 3. Если вход удался — главное меню (do-while + switch)
            int menuChoice;
            do
            {
                Console.Clear();
                Console.WriteLine("=== ГЛАВНОЕ МЕНЮ ===");
                Console.WriteLine("1. Профиль");
                Console.WriteLine("2. Настройки");
                Console.WriteLine("3. Баланс");
                Console.WriteLine("4. О приложении");
                Console.WriteLine("5. Выход");
                Console.Write("\nВыберите пункт меню (1-5): ");

                // Безопасный ввод с помощью TryParse
                string input = Console.ReadLine();
                bool isValidInput = int.TryParse(input, out menuChoice);

                if (!isValidInput)
                {
                    Console.WriteLine("\nОшибка: введено не число. Нажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                    continue;
                }

                switch (menuChoice)
                {
                    case 1:
                        Console.WriteLine("\nВы выбрали: 1. Профиль");
                        // Здесь может быть ваш блок кода для пункта 1
                        break;
                    case 2:
                        Console.WriteLine("\nВы выбрали: 2. Настройки");
                        // Здесь может быть ваш блок кода для пункта 2
                        break;
                    case 3:
                        Console.WriteLine("\nВы выбрали: 3. Баланс");
                        // Здесь может быть ваш блок кода для пункта 3
                        break;
                    case 4:
                        Console.WriteLine("\nВы выбрали: 4. О приложении");
                        // Здесь может быть ваш блок кода для пункта 4
                        break;
                    case 5:
                        Console.WriteLine("\nВыход из программы. До свидания!");
                        break;
                    default:
                        Console.WriteLine("\nОшибка: пункт меню должен быть от 1 до 5.");
                        break;
                }

                if (menuChoice != 5)
                {
                    Console.WriteLine("\nНажмите любую клавишу, чтобы вернуться в меню...");
                    Console.ReadKey();
                }

            } while (menuChoice != 5);
        }
    }

}