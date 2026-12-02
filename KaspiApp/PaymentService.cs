
namespace KaspiApp
{
    public class PaymentService
    {
        private readonly IAccountRepository account;
        private readonly IPaymentGateway gateway;

        // Жаңа конструктор: интерфейстер арқылы тәуелділікті беру
        public PaymentService(
            IAccountRepository account,
            IPaymentGateway gateway)
        {
            this.account = account;
            this.gateway = gateway;
        }

        // Бұрынғы тесттермен үйлесімділікті сақтау
        public PaymentService(AccountService account)
            : this(account, new SuccessfulPaymentGateway())
        {
        }

        public bool Pay(decimal amount)
        {
            return Pay("87001234567", "Kaspi төлем", amount);
        }

        public bool Pay(
            string phone,
            string receiver,
            decimal amount)
        {
            if (amount <= 0)
                return false;

            if (account.GetBalance(phone) < amount)
                return false;

            try
            {
                bool result = gateway.ProcessPayment(
                    receiver, amount);

                if (!result)
                    return false;

                account.Withdraw(phone, amount);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }

    // Бұрынғы PaymentService тесттеріне арналған қарапайым gateway
    public class SuccessfulPaymentGateway : IPaymentGateway
    {
        public bool ProcessPayment(
            string receiver, decimal amount)
        {
            return true;
        }
    }
}
