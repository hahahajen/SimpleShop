using BCrypt.Net;

namespace SimpleShop
{
    internal class AuthService
    {
        private string _filePath = "customers.txt";

        // Hashing and salting passwords using BCrypt and storing them in a text file
        public void RegisterCustomer(string userName, string password, string customerType)
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            using (StreamWriter sw = new StreamWriter(_filePath, true))
            {
                sw.WriteLine($"{userName},{hashedPassword},{customerType}");
            }
        }

    }
}
