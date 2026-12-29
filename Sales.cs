using System;

namespace HoangsBistro
{
    public sealed class Sales
    {
        public int Sold { get; private set; }
        public int Revenue { get; private set; }

        public void Sell(int price)
        {
            if (price <= 0)
                throw new ArgumentOutOfRangeException(nameof(price));

            Revenue = checked(Revenue + price);
            Sold++;
        }
    }
}
