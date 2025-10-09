namespace SimpleShop
{
    internal class MenuService
    {
        private AuthService _authService;

        public MenuService(AuthService authService)
        {
            _authService = authService;
        }

        // Main menu display and navigation
        public void DisplayMainMenu()
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("\n*** Welcome to the Simple Shop! ***\n");
                Console.WriteLine("1. Register new customer");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Exit");
                Console.Write("Please select an option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RegisterCustomer();
                        break;
                    case "2":
                        LoginCustomer();
                        break;
                    case "3":
                        Console.WriteLine("Thank you for visiting Simple Shop. Goodbye!");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        Console.ReadKey();
                        break;
                }
            }

            
        }

        // Login an existing customer
        private void LoginCustomer()
        {
            Console.Clear();
            Console.Write("Enter your username: ");
            string? userName = Console.ReadLine();
            Console.Write("Enter your password: ");
            string? password = Console.ReadLine();

            if (_authService.LoginCustomer(userName, password) && userName != null)
            {
                Console.WriteLine($"Login successful! Welcome back, {userName}.");
                Console.ReadKey();
                ShowCustomerMenu(userName);
            }
            else
            {
                Console.WriteLine("Login failed! Please check your username and password.");
                Console.ReadKey();
            }
        }

        // Show customer-specific menu after login
        private void ShowCustomerMenu(string userName)
        {
            bool logout = false;

            while (!logout)
            {
                Console.Clear();
                Console.WriteLine($"\n*** Customer Menu - {userName} ***\n");
                Console.WriteLine("1. View Products");
                Console.WriteLine("2. View Cart");
                Console.WriteLine("3. Checkout");
                Console.WriteLine("4. Logout\n");
                Console.Write("Please select an option: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Viewing products... (Feature not implemented yet)");
                        Console.ReadKey();
                        break;
                    case "2":
                        Console.WriteLine("Viewing cart... (Feature not implemented yet)");
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.WriteLine("Checking out... (Feature not implemented yet)");
                        Console.ReadKey();
                        break;
                    case "4":
                        Console.WriteLine("Logging out...");
                        Console.ReadKey();
                        logout = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        Console.ReadKey();
                        break;
                }
            }

           
        }

        // Register a new customer
        private void RegisterCustomer()
        {
            Console.Write("Enter username: ");
            string? userName = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(userName))
            {
                Console.Write("Username cannot be empty. Please enter a valid username: ");
                userName = Console.ReadLine();
            }

            // Check if username already exists
            if (_authService.UserExists(userName))
            {
                Console.WriteLine("Username already exists. Please choose a different username.");
                Console.ReadKey();
                return;
            }

            Console.Write("Enter password: ");
            string? password = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(password))
            {                
                Console.Write("Password cannot be empty. Please enter a valid password: ");
                password = Console.ReadLine();
            }

            bool validResponse = false;
            string? customerType = string.Empty;

            while (!validResponse)
            {
                Console.WriteLine("Choose customer type:\n");
                Console.WriteLine("1. Regular");
                Console.WriteLine("2. Bronze");
                Console.WriteLine("3. Silver");
                Console.WriteLine("4. Gold");
                Console.Write("\nPlease select an option: ");
                string? typeChoice = Console.ReadLine();
                customerType = typeChoice switch
                {
                    "1" => "Regular",
                    "2" => "Bronze",
                    "3" => "Silver",
                    "4" => "Gold",
                    _ => null
                };

                if (customerType != null)
                {
                    validResponse = true;
                }
                else
                {
                    Console.WriteLine("\nInvalid choice. Please try again.\n");
                    Console.ReadKey();
                }
            }

            _authService.RegisterCustomer(userName, password, customerType ?? "Bronze");
            Console.WriteLine($"Customer '{userName}' registered successfully as '{customerType}'!");
            Console.ReadKey();
            ShowCustomerMenu(userName);
        }
    }
}
