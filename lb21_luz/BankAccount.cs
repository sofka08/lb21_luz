using System;
using System.Windows.Forms;

namespace lb21_luz
{
    public class BankAccount
    {
        public string accountNumber;
        public double balance = 0;

        public void Deposit(double amount)
        {
            balance += amount;
            MessageBox.Show($"Внесено {amount}. Текущий баланс: {balance}", "Пополнение");
        }

        public void Withdraw(double amount)
        {
            if (amount > balance)
            {
                MessageBox.Show("Недостаточно средств", "Ошибка");
            }
            else
            {
                balance -= amount;
                MessageBox.Show($"Снято {amount}. Текущий баланс: {balance}", "Снятие");
            }
        }
    }
}
