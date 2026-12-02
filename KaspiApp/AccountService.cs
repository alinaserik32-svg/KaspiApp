
namespace KaspiApp
{
    public class AccountService : IAccountRepository
    {
        public decimal Balance { get; private set; } = 100000;

        public decimal GetBalance(string phone)
        {
            return Balance;
        }

        public bool HasEnoughMoney(decimal amount)
        {
            return Balance >= amount;
        }

        public void Withdraw(decimal amount)
        {
            if (HasEnoughMoney(amount))
                Balance -= amount;
        }

        public void Withdraw(string phone, decimal amount)
        {
            Withdraw(amount);
        }
    }
}
