using BellissimiVini.Models;
using BellissimiVini.ViewModels;

namespace BellissimiVini
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            var userModel = new UserModel();
            var loginViewModel = new LoginViewModel(userModel);
            var bouteilleModel = new BouteilleModel();
            var stockViewModel = new StockViewModel(bouteilleModel);
            Func<MainMenuView> mainMenuViewFactory = () => new MainMenuView(stockViewModel);

            Application.Run(new View(loginViewModel, mainMenuViewFactory));
        }
    }
}
