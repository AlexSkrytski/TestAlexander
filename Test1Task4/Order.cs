using System;
using System.Collections.Generic;
using System.Text;

namespace Test1Task4
{
    internal class Order
    {

        public int Number { get; }
        public string Item { get; }
        public decimal Price { get; }
        public OrderStatus Status { get; private set; }

        public Order(int number, string item, decimal price)
        {
            Number = number;
            Item = item;
            Price = price;
            Status = OrderStatus.New; // Статус New по умолчанию
        }

        // Метод оплаты
        public void Pay()
        {
            if (Status == OrderStatus.Paid)
            {
                Console.WriteLine("⚠️ Заказ уже оплачен.");
                return;
            }
            if (Status == OrderStatus.Cancelled)
            {
                Console.WriteLine("❌ Невозможно оплатить: заказ отменен.");
                return;
            }

            Status = OrderStatus.Paid;
            Console.WriteLine(" Оплата прошла успешно.");
        }

        // Метод отмены
        public void Cancel()
        {
            if (Status == OrderStatus.Paid)
            {
                Console.WriteLine("❌ Невозможно отменить: заказ уже оплачен.");
                return;
            }
            if (Status == OrderStatus.Cancelled)
            {
                Console.WriteLine("⚠️ Заказ уже отменен.");
                return;
            }

            Status = OrderStatus.Cancelled;
            Console.WriteLine("🛑 Заказ отменен.");
        }

        // Переопределение метода ToString() для красивого вывода
        public override string ToString()
        {
            return $"[Заказ №{Number}] Товар: {Item} | Цена: {Price:C} | Статус: {Status}";
        }

    }

}
