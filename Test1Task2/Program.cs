namespace Test1Task2
{
    internal class Test1Task2
    {
        public static class AppLogic
        {
            public static double? Calc(char op, double a, double b)
            {
                if ((op == '/' || op == '%') && b == 0) return null;
                return op switch
                {
                    '+' => a + b,
                    '-' => a - b,
                    '*' => a * b,
                    '/' => a / b,
                    '%' => a % b,
                    _ => null
                };
            }

            public static bool IsAdult(int age) => age >= 18;

            public static double SalaryWithKpi(double salary, double kpi)
            {
                if (kpi >= 90) return salary * 1.20;
                if (kpi >= 75) return salary * 1.10;
                return salary;
            }
        }

        class Program
        {
            static void Main()
            {
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("1. Калькулятор\n2. IsAdult\n3. SalaryWithKpi\n0. Выход\nВыбор: ");
                    string choice = Console.ReadLine();
                    if (choice == "0") break;

                    switch (choice)
                    {
                        case "1": RunCalc(); break;
                        case "2": RunIsAdult(); break;
                        case "3": RunKpi(); break;
                    }
                }
            }

            static void RunCalc()
            {
                Console.Write("Введите операцию (+,-,*,/), (q-выход): ");
                string op = Console.ReadLine();
                if (op == "q") return;
                Console.Write("a, b: ");
                if (double.TryParse(Console.ReadLine(), out double a) && double.TryParse(Console.ReadLine(), out double b))
                    Console.WriteLine($"Результат: {AppLogic.Calc(op[0], a, b) ?? (object)"null"}");
                Console.ReadKey();
            }

            static void RunIsAdult()
            {
                Console.Write("Введите возраст (q-выход): ");
                string input = Console.ReadLine();
                if (input == "q") return;
                if (int.TryParse(input, out int age))
                    Console.WriteLine(AppLogic.IsAdult(age) ? "Совершеннолетний." : "Несовершеннолетний.");
                Console.ReadKey();
            }

            static void RunKpi()
            {
                Console.Write("Введите зарплату, KPI (q-выход): ");
                string input = Console.ReadLine();
                if (input == "q") return;
                if (double.TryParse(input, out double sal) && double.TryParse(Console.ReadLine(), out double kpi))
                    Console.WriteLine($"Итог: {AppLogic.SalaryWithKpi(sal, kpi)}");
                Console.ReadKey();
            }
        }
    }
}