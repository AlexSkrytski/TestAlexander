using System;
using System.Collections.Generic;
using System.Text;

namespace Test1Task5
{
    internal class UniqueStringList
    {

        private List<string> _items = new List<string>();

        // Получение количества элементов
        public int Count => _items.Count;

        // Добавление без пустых и дублей
        public void Add(string item)
        {
            if (string.IsNullOrWhiteSpace(item))
            {
                Console.WriteLine("Ошибка: Пустая строка не может быть добавлена.");
                return;
            }

            if (_items.Contains(item))
            {
                Console.WriteLine($"Ошибка: Элемент '{item}' уже существует в списке.");
            }
            else
            {
                _items.Add(item);
                Console.WriteLine($"Элемент '{item}' успешно добавлен.");
            }
        }

        // Удаление по имени
        public void Remove(string item)
        {
            bool isRemoved = _items.Remove(item);
            if (isRemoved)
            {
                Console.WriteLine($"Элемент '{item}' успешно удален.");
            }
            else
            {
                Console.WriteLine($"Элемент '{item}' не найден в списке.");
            }
        }

        // Вывод — нумерованный список
        public void Print()
        {
            if (_items.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            Console.WriteLine("\nТекущий список:");
            for (int i = 0; i < _items.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_items[i]}");
            }

        }
    }
}
