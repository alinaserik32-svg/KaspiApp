namespace KaspiApp
{
    public class TransactionService
    {
        public string CreateTransaction(decimal amount)
        {
            return $"Төлем сәтті орындалды: {amount} ₸";
        }
    }
}
