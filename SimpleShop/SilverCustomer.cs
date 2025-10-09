namespace SimpleShop
{
    internal class SilverCustomer : Customer
    {
        public const double DiscountRate = 0.10;
        public SilverCustomer(string name, string hashedPassword) : base(name, hashedPassword)
        {
        }
    }
}
