using BellissimiVini.model;
using BellissimiVini.Models;
using BellissimiVini.viewmodel;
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

            // Modèles
            var userModel = new UserModel();
            var bouteilleModel = new BouteilleModel();
            var statistiqueModel = new StatistiqueModel();
            var emplacementModel = new EmplacementModel();
            var zoneModel = new ZoneModel();

            // ViewModels
            var loginViewModel = new LoginViewModel(userModel);
            var stockViewModel = new StockViewModel(bouteilleModel);
            var statistiqueViewModel = new StatistiqueViewModel(statistiqueModel);
            var emplacementViewModel = new EmplacementViewModel(emplacementModel, zoneModel);
            var bouteilleViewModel = new BouteilleViewModel(bouteilleModel, emplacementModel, zoneModel);

            // Lancement de l'application
            Application.Run(new View(loginViewModel, stockViewModel, statistiqueViewModel, emplacementViewModel, bouteilleViewModel));
        }
    }
}
