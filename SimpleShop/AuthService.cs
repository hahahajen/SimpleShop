
using System.Text.Json;

namespace SimpleShop
{
    internal class AuthService
    {
        private string _filePath = "customers.json";

        // Hashing and salting passwords using BCrypt and storing them in a text file
        public void RegisterCustomer(string userName, string password, string customerType)
        {
            var customers = LoadCustomers();

            // Check if username already exists
            if (customers.Any(c => c.Name == userName))
            {
                Console.WriteLine("Username already exists. Please choose a different username.");
                return;
            }

            // Hash the password
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            Customer newCustomer;

            switch (customerType)
            {
                case "Bronze":
                    newCustomer = new BronzeCustomer(userName, hashedPassword);
                    break;
                case "Silver":
                    newCustomer = new SilverCustomer(userName, hashedPassword);
                    break;
                case "Gold":
                    newCustomer = new GoldCustomer(userName, hashedPassword);
                    break;
                default:
                    newCustomer = new BronzeCustomer(userName, hashedPassword);
                    break;
            }
                        
            customers.Add(newCustomer);
            SaveCustomers(customers);
         }

        private void SaveCustomers(List<Customer> customers)
        {
            
            string json = JsonSerializer.Serialize(customers, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        // Loading customers from the file
        private List<Customer> LoadCustomers()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Customer>();
            }

            string json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Customer>();
            }
            
            try
            {
                return JsonSerializer.Deserialize<List<Customer>>(json) ?? new List<Customer>();
            }
            catch (JsonException)
            {
                Console.WriteLine("Error reading customer data. The data might be corrupted.");
                return new List<Customer>();
            }

        }

        // Verifying user credentials
        public bool LoginCustomer(string? userName, string? password)
        {
            var customers = LoadCustomers();
            var customer = customers.FirstOrDefault(c => c.Name == userName);

            if (customer == null)
            {
                return false; // User not found
            }

            return BCrypt.Net.BCrypt.Verify(password, customer.HashedPassword);
        }

        // Check if a user exists
        internal bool UserExists(string userName)
        {
            var customers = LoadCustomers();

            return customers.Any(c => c.Name == userName);
        }
    }
}
