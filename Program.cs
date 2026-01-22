namespace Gestion_Portefeuil;

static class Program
{
    public static bool ReloginRequested { get; set; }

    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        Database.Initialize();
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        while (true)
        {
            ReloginRequested = false;

            using (var loginForm = new LoginForm())
            {
                var result = loginForm.ShowDialog();
                if (result != DialogResult.OK)
                {
                    break;
                }

                using (var mainForm = new Form1(loginForm.UtilisateurId, loginForm.UtilisateurNom))
                {
                    Application.Run(mainForm);
                }

                if (!ReloginRequested)
                {
                    break;
                }
            }
        }
    }    
}