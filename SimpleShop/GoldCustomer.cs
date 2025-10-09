
namespace SimpleShop
{
    internal class GoldCustomer : Customer
    {
        public const double DiscountRate = 0.15;

        public GoldCustomer(string name, string hashedPassword) : base(name, hashedPassword)
        {
        }
    }
}
