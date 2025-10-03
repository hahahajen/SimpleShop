namespace SimpleShop
{
    internal class Customer
    {
        public string Name { get; private set; }
        public string Password { get; private set; }
        private List<Product> _cart;
        public List<Product> Cart { get { return _cart; } }

        public Customer(string name, string password)
        {
            Name = name;
            Password = password;
            _cart = new List<Product>();
        }

        public bool CheckPassword(string password)
        {
            return Password == password;
        }

        public void AddToCart(Product product)
        {
            _cart.Add(product);
        }

        public int CalculateTotal()
        {
            return _cart.Sum(p => (int)p.PriceSEK);
        }

        public int CalculateTotalItems()
        {
            return _cart.Count;
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
