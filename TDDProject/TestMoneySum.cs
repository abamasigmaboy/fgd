namespace TDDProject
{
    [TestClass]
    public class TestMoneySum
    {
        [TestMethod]
        public void Constructor_StoresAmount()
        {
            var money = new MoneySum(1000m);

            Assert.AreEqual(1000m, money.Sum);
        }

        [TestMethod]
        public void Constructor_DefaultAmountIsZero()
        {
            var money = new MoneySum();

            Assert.AreEqual(0m, money.Sum);
        }

        [TestMethod]
        public void Constructor_NegativeAmount_Throws()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new MoneySum(-1m));
        }

        [TestMethod]
        public void ConvertToCurrency_ReturnsConvertedAmount()
        {
            var money = new MoneySum(9000m);

            Assert.AreEqual(100m, money.ConvertToCurrency(90m));
        }

        [TestMethod]
        public void ConvertToCurrency_AnotherRate_ReturnsConvertedAmount()
        {
            var money = new MoneySum(10000m);

            Assert.AreEqual(125m, money.ConvertToCurrency(80m));
        }

        [TestMethod]
        public void ConvertToCurrency_DoesNotChangeStoredSum()
        {
            var money = new MoneySum(9000m);

            money.ConvertToCurrency(90m);

            Assert.AreEqual(9000m, money.Sum);
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(-10)]
        public void ConvertToCurrency_InvalidRate_Throws(double rate)
        {
            var money = new MoneySum(1000m);

            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => money.ConvertToCurrency((decimal)rate));
        }

        [TestMethod]
        public void Pay_EnoughMoney_ReturnsTrueAndReducesSum()
        {
            var money = new MoneySum(1000m);

            bool paid = money.Pay(350m);

            Assert.IsTrue(paid);
            Assert.AreEqual(650m, money.Sum);
        }

        [TestMethod]
        public void Pay_ExactAmount_ReturnsTrueAndLeavesZero()
        {
            var money = new MoneySum(500m);

            bool paid = money.Pay(500m);

            Assert.IsTrue(paid);
            Assert.AreEqual(0m, money.Sum);
        }

        [TestMethod]
        public void Pay_NotEnoughMoney_ReturnsFalseAndKeepsSum()
        {
            var money = new MoneySum(500m);

            bool paid = money.Pay(700m);

            Assert.IsFalse(paid);
            Assert.AreEqual(500m, money.Sum);
        }

        [TestMethod]
        public void Pay_NegativePrice_Throws()
        {
            var money = new MoneySum(500m);

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => money.Pay(-1m));
        }

        [TestMethod]
        public void GetCashback_WithPurchasePrice_AddsCashbackToSum()
        {
            var money = new MoneySum(1000m);

            decimal cashback = money.GetCashback(500m, 10m);

            Assert.AreEqual(50m, cashback);
            Assert.AreEqual(1050m, money.Sum);
        }

        [TestMethod]
        public void GetCashback_AfterPurchase_UsesLastPurchasePrice()
        {
            var money = new MoneySum(1000m);
            money.Pay(400m);

            decimal cashback = money.GetCashback(5m);

            Assert.AreEqual(20m, cashback);
            Assert.AreEqual(620m, money.Sum);
        }

        [TestMethod]
        public void GetCashback_WithoutPurchases_Throws()
        {
            var money = new MoneySum(1000m);

            Assert.ThrowsException<InvalidOperationException>(() => money.GetCashback(5m));
        }

        [TestMethod]
        public void GetCashback_FailedPaymentDoesNotCountAsPurchase()
        {
            var money = new MoneySum(100m);
            money.Pay(500m);

            Assert.ThrowsException<InvalidOperationException>(() => money.GetCashback(5m));
        }

        [DataTestMethod]
        [DataRow(-1)]
        [DataRow(101)]
        public void GetCashback_InvalidPercent_Throws(double percent)
        {
            var money = new MoneySum(1000m);

            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => money.GetCashback(500m, (decimal)percent));
        }

        [TestMethod]
        public void GetCashback_ZeroPercent_ReturnsZeroAndKeepsSum()
        {
            var money = new MoneySum(1000m);

            decimal cashback = money.GetCashback(500m, 0m);

            Assert.AreEqual(0m, cashback);
            Assert.AreEqual(1000m, money.Sum);
        }
    }
}
