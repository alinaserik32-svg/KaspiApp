
namespace KaspiApp
{
    public interface IAccountRepository
    {
        decimal GetBalance(string phone);

        void Withdraw(string phone, decimal amount);
    }
}
