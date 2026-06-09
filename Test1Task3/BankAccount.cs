using System;
using System.Collections.Generic;
using System.Text;

namespace Test1Task3
{
    public class BankAccount
    {

        // Приватный баланс, защищенный от прямого изменения
        private decimal balance;

        public BankAccount(decimal initialBalance = 0)
        {
            if (initialBalance > 0)
                balance = initialBalance;
        }

        // Метод для пополнения
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Сумма пополнения должна быть больше нуля.");
            }
            balance += amount;
        }

        // Метод для снятия
        public bool Withdraw(decimal amount)
        {
            if (amount <= 0 || amount > balance)
            {
                return false; // Нельзя снять (сумма <= 0 или превышает баланс)
            }
            balance -= amount;
            return true;
        }

        // Метод для получения текущего баланса
        public decimal GetBalance()
        {
            return balance;
        }

    }
}
