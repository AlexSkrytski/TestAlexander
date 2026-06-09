namespace Test1Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Order order = null;

            while (true)
            {
                Console.WriteLine("\n=============================");
                Console.WriteLine("📌 МЕНЮ ЗАКАЗА");
                Console.WriteLine("1. Создать заказ");
                Console.WriteLine("2. Оплатить заказ");
                Console.WriteLine("3. Отменить заказ");
                Console.WriteLine("4. Выйти");
                Console.WriteLine("=============================");
                Console.Write("Выберите действие (1-4): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введите номер заказа: ");
                        int number = int.Parse(Console.ReadLine());
                        Console.Write("Введите название товара: ");
                        string item = Console.ReadLine();
                        Console.Write("Введите цену: ");
                        decimal price = decimal.Parse(Console.ReadLine());

                        order = new Order(number, item, price);
                        Console.WriteLine(" Заказ создан!");
                        break;

                    case "2":
                        if (order == null)
                        {
                            Console.WriteLine("⚠️ Сначала создайте заказ (пункт 1).");
                            break;
                        }
                        order.Pay();
                        break;

                    case "3":
                        if (order == null)
                        {
                            Console.WriteLine("⚠️ Сначала создайте заказ (пункт 1).");
                            break;
                        }
                        order.Cancel();
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("❌ Неверный ввод, попробуйте снова.");
                        continue;
                }

                // Вывод заказа после каждого шага
                if (order != null)
                {
                    Console.WriteLine("\n📄 Текущее состояние заказа:");
                    Console.WriteLine(order); // Автоматически вызывает переопределенный ToString()
                }

            }
        }
    }
}
