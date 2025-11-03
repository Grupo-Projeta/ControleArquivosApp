namespace ControleArquivosApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Tratamento global de exceções
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                Exception ex = e.ExceptionObject as Exception;
                System.Diagnostics.Debug.WriteLine($"Exceção global: {ex?.Message}");
            };

            MainPage = new AppShell();
        }
    }
}
