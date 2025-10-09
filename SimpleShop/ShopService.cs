namespace SimpleShop
{
    internal class ShopService
    {
        private List<Customer> _customers;
        private List<Product> _products = new List<Product>
        {
            new Product("Hot dog", 25.0m),
            new Product("Soda", 20.0m),
            new Product("Apple", 6.5m),
            new Product("Crisps", 15.0m),


        };
        private Customer? _currentCustomer;
        private Currency _currency = Currency.SEK;

        public ShopService()
        {
            _customers = new List<Customer>();
            _currentCustomer = null;
        }

        public enum Currency
        {
            USD,
            EUR,
            SEK
        }
    }
}
