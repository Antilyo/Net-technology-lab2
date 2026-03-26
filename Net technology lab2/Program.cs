using System.Text;

namespace Net_technology_lab2
{
    public class BankAccount
    {
        private decimal balance;

        public delegate void AccountHandler(decimal newBalance);

        public event AccountHandler BalanceChangedDeposit;
        public event AccountHandler BalanceChangedWithdraw;

        public void Deposit(decimal amount)
        {
            balance += amount;
            Console.WriteLine($"Виконано поповнення на суму {amount} грн");

            BalanceChangedDeposit?.Invoke(balance);
        }

        public void Withdraw(decimal amount)
        {
            if (balance >= amount)
            {
                balance -= amount;
                Console.WriteLine($"Виконано зняття коштів на суму {amount} грн");
                BalanceChangedWithdraw?.Invoke(balance);
            }
            else
            {
                Console.WriteLine($"Помилка! Недостатньо коштів для зняття {amount} грн \n");
            }
        }
    }

    public class AccountMonitor
    {
        public void OnBalanceChanged(decimal currentBalance)
        {
            Console.WriteLine($"Поточний баланс: {currentBalance} грн \n");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            BankAccount account = new BankAccount();
            AccountMonitor monitor = new AccountMonitor();

            account.BalanceChangedDeposit += monitor.OnBalanceChanged;
            account.BalanceChangedWithdraw += monitor.OnBalanceChanged;

            Console.WriteLine("Початок роботи\n");

            account.Deposit(1500);
            account.Withdraw(1000);
            account.Withdraw(600);
            account.Deposit(400);

            Console.WriteLine("Програму завершено. Натисніть Enter для виходу");
            Console.ReadLine();
        }
    }
}