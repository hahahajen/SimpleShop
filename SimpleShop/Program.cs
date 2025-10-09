namespace SimpleShop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string userName = "jonas";
            //string password = "password123";
            //string customerType = "Gold";

            //string loginUserName = "jonas";
            //string loginPassword = " password123";

            //AuthService authService = new AuthService();

            //authService.RegisterCustomer("jonas", "password123", "Gold");

            //bool loginSuccess = authService.LoginCustomer(loginUserName, loginPassword);
            //Console.WriteLine($"Login success: {loginSuccess}");

            var authService = new AuthService();
            var menuService = new MenuService(authService);
            menuService.DisplayMainMenu();
        }
    }
}
