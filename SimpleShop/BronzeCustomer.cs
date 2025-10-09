namespace SimpleShop
{
    internal class BronzeCustomer : Customer
    {
        public const double DiscountRate = 0.05;

        public BronzeCustomer(string name, string hashedPassword) : base(name, hashedPassword)
        {
        }
    }
}