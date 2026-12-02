
namespace KaspiApp
{
    public interface IPaymentGateway
    {
        bool ProcessPayment(string receiver, decimal amount);
    }
}
