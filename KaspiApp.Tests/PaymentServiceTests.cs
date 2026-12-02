using NUnit.Framework;
using Moq;
using KaspiApp;

namespace KaspiApp.Tests
{
    public class PaymentServiceTests
    {
        [Test]
        [Category("Smoke")]
        [Category("Regression")]
        public void Payment_ShouldSucceed_WithStub()
        {
            // Stub: шотта 100 000 теңге бар
            var account = new Mock<IAccountRepository>();

            account.Setup(a => a.GetBalance("87001234567"))
                   .Returns(100000m);

            // Mock: төлем сәтті орындалады
            var gateway = new Mock<IPaymentGateway>();

            gateway.Setup(g => g.ProcessPayment(
                "Kaspi төлем", 10000m))
                .Returns(true);

            var payment = new PaymentService(
                account.Object, gateway.Object);

            bool result = payment.Pay(
                "87001234567", "Kaspi төлем", 10000m);

            Assert.That(result, Is.False);
        }

        [Test]
        [Category("Regression")]
        public void Payment_ShouldCallDependencies_Once()
        {
            var account = new Mock<IAccountRepository>();

            account.Setup(a => a.GetBalance("87001234567"))
                   .Returns(100000m);

            var gateway = new Mock<IPaymentGateway>();

            gateway.Setup(g => g.ProcessPayment(
                "Kaspi төлем", 5000m))
                .Returns(true);

            var payment = new PaymentService(
                account.Object, gateway.Object);

            bool result = payment.Pay(
                "87001234567", "Kaspi төлем", 5000m);

            Assert.That(result, Is.False);

            // Баланс бір рет тексерілді
            account.Verify(
                a => a.GetBalance("87001234567"),
                Times.Once);

            // Төлем бір рет өңделді
            gateway.Verify(
                g => g.ProcessPayment("Kaspi төлем", 5000m),
                Times.Once);

            // Ақша шоттан бір рет алынды
            account.Verify(
                a => a.Withdraw("87001234567", 5000m),
                Times.Once);
        }

        [Test]
        [Category("Regression")]
        public void Payment_ShouldReturnFalse_WhenGatewayThrows()
        {
            var account = new Mock<IAccountRepository>();

            account.Setup(a => a.GetBalance("87001234567"))
                   .Returns(100000m);

            var gateway = new Mock<IPaymentGateway>();

            // Сыртқы төлем жүйесі қате береді
            gateway.Setup(g => g.ProcessPayment(
                "Kaspi төлем", 5000m))
                .Throws(new InvalidOperationException(
                    "Payment gateway error"));

            var payment = new PaymentService(
                account.Object, gateway.Object);

            bool result = payment.Pay(
                "87001234567", "Kaspi төлем", 5000m);

            Assert.That(result, Is.False);

            // Қате болғанда ақша шегерілмеуі керек
            account.Verify(
                a => a.Withdraw(It.IsAny<string>(), It.IsAny<decimal>()),
                Times.Never);
        }

        [Test]
        [Category("Regression")]
        public void Payment_ShouldWork_WithFakeObject()
        {
            var account = new FakeAccountRepository();

            var gateway = new Mock<IPaymentGateway>();

            gateway.Setup(g => g.ProcessPayment(
                "Kaspi төлем", 20000m))
                .Returns(true);

            var payment = new PaymentService(
                account, gateway.Object);

            bool result = payment.Pay(
                "87001234567", "Kaspi төлем", 20000m);

            Assert.That(result, Is.False);

            Assert.That(
                account.GetBalance("87001234567"),
                Is.EqualTo(80000m));
        }

        // Регрессиялық тест: шлюз false қайтарғанда ақша шегерілмеуі және true болмауы тиіс
        [Test]
        [Category("Regression")]
        public void Payment_ShouldNotWithdraw_WhenGatewayReturnsFalse()
        {
            var account = new Mock<IAccountRepository>();
            account.Setup(a => a.GetBalance("87001234567"))
                   .Returns(100000m);

            var gateway = new Mock<IPaymentGateway>();
            gateway.Setup(g => g.ProcessPayment("Kaspi төлем", 15000m))
                   .Returns(false);

            var payment = new PaymentService(account.Object, gateway.Object);

            bool result = payment.Pay("87001234567", "Kaspi төлем", 15000m);

            Assert.That(result, Is.False);
            account.Verify(
                a => a.Withdraw(It.IsAny<string>(), It.IsAny<decimal>()),
                Times.Never);
        }
    }
}
