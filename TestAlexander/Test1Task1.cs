namespace TestAlexander
{
    public class StringInfo
    {
        // Приватное поле, доступное только для чтения
        private readonly string _text;

        // Конструктор из string
        public StringInfo(string text)
        {
            _text = text ?? string.Empty;
        }

        // Конструктор из char[]
        public StringInfo(char[] chars)
        {
            _text = chars != null ? new string(chars) : string.Empty;
        }

        // Метод валидации
        public string Validate()
        {
            if (string.IsNullOrEmpty(_text))
            {
                return "Строка не должна быть пустой.";
            }
            if (_text.Length < 3)
            {
                return "Длина строки должна быть не менее 3 символов.";
            }
            if (_text.Any(char.IsDigit))
            {
                return "Строка не должна содержать цифры.";
            }

            return string.Empty; // Если всё ок
        }

        // Метод подсчёта заданной буквы
        public int CountLetter(char letter)
        {
            return _text.Count(c => char.ToLower(c) == char.ToLower(letter));
        }

        // Переопределение ToString
        public override string ToString()
        {
            return _text;
        }
    }
}


