namespace SimpleShop
{
    internal class Product
    {
        public string Name { get; private set; }
        public decimal PriceSEK { get; private set; } // Price in SEK

        public Product(string name, decimal price)
        {
            Name = name;
            PriceSEK = price;
        }

    }
}
