namespace Test1Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            UniqueStringList list = new UniqueStringList();
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1. Добавить позицию");
                Console.WriteLine("2. Удалить позицию");
                Console.WriteLine("3. Показать количество (Count)");
                Console.WriteLine("4. Вывести список (Print)");
                Console.WriteLine("5. Выход");
                Console.Write("Выберите пункт (1-5): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введите текст для добавления: ");
                        string input = Console.ReadLine();
                        list.Add(input);
                        break;
                    case "2":
                        Console.Write("Введите текст для удаления: ");
                        string nameToRemove = Console.ReadLine();
                        list.Remove(nameToRemove);
                        break;
                    case "3":
                        Console.WriteLine($"Количество элементов: {list.Count}");
                        break;
                    case "4":
                        list.Print();
                        break;
                    case "5":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }

            }
        }
    }
}
