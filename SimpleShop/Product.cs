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

        public override string ToString()
        {
            return $"{Name}: {PriceSEK:C}";
        }

        public decimal GetPriceInCurrency(string currency)
        {
            switch (currency.ToUpper())
            {
                case "USD":
                    return PriceSEK * 0.11m; 
                case "EUR":
                    return PriceSEK * 0.09m; 
                default:
                    return PriceSEK; // SEK is default
            }
        }

        public string GetPriceString(string currency)
        {
            switch (currency.ToUpper())
            {
                case "USD":
                    return $"{GetPriceInCurrency(currency):C} USD";
                case "EUR":
                    return $"{GetPriceInCurrency(currency):C} EUR";
                default:
                    return $"{GetPriceInCurrency(currency):C} SEK"; // SEK is default
            }
        }

        public decimal GetPriceWithDiscount(double discountRate)
        {
            return PriceSEK * (decimal)(1 - discountRate);
        }


    }
}
