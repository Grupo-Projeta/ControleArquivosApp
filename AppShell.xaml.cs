using ControleArquivosApp.Views;

namespace ControleArquivosApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(MainPageEdificacoes), typeof(MainPageEdificacoes));
        Routing.RegisterRoute(nameof(MainPageInfraestrutura), typeof(MainPageInfraestrutura));
    }
}
