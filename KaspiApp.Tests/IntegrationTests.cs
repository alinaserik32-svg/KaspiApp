using NUnit.Framework;
using KaspiApp;

namespace KaspiApp.Tests
{
    public class IntegrationTests
    {

        private static string Classify(int a, int b)
        {
            if (a < 0 || b < 0)
                return "error";

            if (a > b)
                return "a";
            else if (a < b)
                return "b";

            return "equal";
        }

        [Test]
        public void CalculateCyclomaticComplexity()
        {
            int decisions = 4;
            int complexity = decisions + 1;

            Console.WriteLine("Шарттар саны: " + decisions);
            Console.WriteLine("V(G) = " + complexity);

            Assert.That(complexity, Is.EqualTo(5));
        }

        [TestCase(-1, 0, "error")]
        [TestCase(0, -1, "error")]
        [TestCase(8, 3, "a")]
        [TestCase(3, 8, "b")]
        [TestCase(5, 5, "equal")]
        public void Classify_ShouldReturnExpectedResult(
            int a, int b, string expected)
        {
            string result = Classify(a, b);

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase("87001234567", "1234", true)]
        [TestCase("87001234567", "wrongpassword", false)]
        [TestCase("87009999999", "1234", false)]
        [TestCase("", "1234", false)]
        [TestCase("87001234567", "", false)]
        public void UserLogin_ShouldReturnExpectedResult(
            string phone, string password, bool expected)
        {
            var user = new UserService();

            bool result = user.Login(phone, password);

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(10000, true, 90000)]
        [TestCase(5000, true, 95000)]
        [TestCase(150000, false, 100000)]
        [TestCase(100000, true, 0)]
        public void Payment_ShouldReturnExpectedResult(
            decimal amount, bool expected, decimal expectedBalance)
        {
            var account = new AccountService();
            var payment = new PaymentService(account);

            bool result = payment.Pay(amount);

            Assert.That(result, Is.EqualTo(expected));
            Assert.That(account.Balance,
                Is.EqualTo(expectedBalance));
        }

        [TestCase(0)]
        [TestCase(-1000)]
        public void Payment_ShouldFail_ForInvalidAmount(
            decimal amount)
        {
            var account = new AccountService();
            var payment = new PaymentService(account);

            decimal oldBalance = account.Balance;

            bool result = payment.Pay(amount);

            Assert.That(result, Is.False);
            Assert.That(account.Balance, Is.EqualTo(oldBalance));
        }

        [Test]
        public void Transaction_ShouldContainPaymentAmount()
        {
            var account = new AccountService();
            var payment = new PaymentService(account);
            var transaction = new TransactionService();

            bool paymentResult = payment.Pay(5000);

            Assert.That(paymentResult, Is.True);

            string result = transaction.CreateTransaction(5000);

            Assert.That(result, Does.Contain("5000"));
        }

        [Test]
        public void Payment_ShouldKeepBalance_WhenPaymentFails()
        {
            var account = new AccountService();
            var payment = new PaymentService(account);

            decimal oldBalance = account.Balance;

            bool result = payment.Pay(150000);

            Assert.That(result, Is.False);
            Assert.That(account.Balance, Is.EqualTo(oldBalance));
        }

        // AccountService тесттері
        [Test]
        public void Withdraw_DecreasesBalance_WhenEnoughMoney()
        {
            var account = new AccountService();

            account.Withdraw(20000);

            Assert.That(account.Balance, Is.EqualTo(80000));
        }

        [Test]
        public void Withdraw_KeepsBalance_WhenNotEnoughMoney()
        {
            var account = new AccountService();

            account.Withdraw(150000);

            Assert.That(account.Balance, Is.EqualTo(100000));
        }


    }
}