namespace TDDProject
{
    public class MoneySum
    {
        private decimal? _lastPurchasePrice;

        public decimal Sum { get; private set; }

        public MoneySum() : this(0m)
        {
        }

        public MoneySum(decimal sum)
        {
            if (sum < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(sum));
            }

            Sum = sum;
        }

        public decimal ConvertToCurrency(decimal rate)
        {
            if (rate <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(rate));
            }

            return Sum / rate;
        }

        public bool Pay(decimal price)
        {
            if (price < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price));
            }

            if (price > Sum)
            {
                return false;
            }

            Sum -= price;
            _lastPurchasePrice = price;
            return true;
        }

        public decimal GetCashback(decimal percent)
        {
            if (_lastPurchasePrice is not decimal purchasePrice)
            {
                throw new InvalidOperationException();
            }

            return GetCashback(purchasePrice, percent);
        }

        public decimal GetCashback(decimal purchasePrice, decimal percent)
        {
            if (purchasePrice < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(purchasePrice));
            }

            if (percent < 0 || percent > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(percent));
            }

            decimal cashback = purchasePrice * percent / 100m;
            Sum += cashback;
            return cashback;
        }
    }
}
