namespace SimpleShop
{
    internal class Customer
    {
        public string Name { get; private set; }
        public string HashedPassword { get; set; }
        private List<Product> _cart;
        public List<Product> Cart { get { return _cart; } }

        public Customer(string name, string hashedPassword)
        {
            Name = name;
            HashedPassword = hashedPassword;
            _cart = new List<Product>();
        }

        public void AddToCart(Product product)
        {
            _cart.Add(product);
        }

        public decimal CalculateTotal()
        {
            return _cart.Sum(p => (decimal)p.PriceSEK);
        }

        public int CalculateTotalItems()
        {
            return _cart.Count;
        }

        public override string ToString()
        {
            return $"{Name}, {CalculateTotalItems()} items, Total: {CalculateTotal():C}"; ;
        }
    }
}
