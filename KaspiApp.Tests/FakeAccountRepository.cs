
using KaspiApp;

namespace KaspiApp.Tests
{
    public class FakeAccountRepository : IAccountRepository
    {
        private decimal balance = 100000m;

        public decimal GetBalance(string phone)
        {
            return balance;
        }

        public void Withdraw(string phone, decimal amount)
        {
            if (balance >= amount)
            {
                balance -= amount;
            }
        }
    }
}
