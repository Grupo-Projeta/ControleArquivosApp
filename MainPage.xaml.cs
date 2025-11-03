using ControleArquivosApp.ViewModels;
using System.Text.Json;
using System.Diagnostics;
using System.Net.Http;

namespace ControleArquivosApp;

public partial class MainPage : ContentPage
{
    private MainViewModel _viewModel;
    bool isDark = true;

    public MainPage()
    {
        InitializeComponent();

        Loaded += async (s, e) => await VerificarAtualizacaoAsync();

        NavigationPage.SetHasNavigationBar(this, false);
        _viewModel = new MainViewModel();
        BindingContext = _viewModel;

        _viewModel.LoadGoogleSheets("1C2VvdNszdLUSVnorR3NTYBNQtgqlKl3-FmM9r6azhT0");

        UpdateLogo();

        isDark = App.Current.UserAppTheme == AppTheme.Dark;
        ToggleCircle.TranslationX = isDark ? -15 : 15;
        ToggleIcon.Source = isDark ? "sun_icon.png" : "moon_icon.png";

        var tapGesture = new TapGestureRecognizer();
        tapGesture.Tapped += async (s, e) => await ToggleThemeAnimated();
        ThemeToggle.GestureRecognizers.Add(tapGesture);
    }
    private async Task VerificarAtualizacaoAsync()
    {
        try
        {
            Debug.WriteLine("Iniciando verificação de atualização...");

            string jsonUrl = "https://raw.githubusercontent.com/IcaroFeroliv/ControleArquivosAtualizacaoPlanos/refs/heads/main/versaoInstalador.json";
            using HttpClient client = new();

            var response = await client.GetStringAsync(jsonUrl);

            if (string.IsNullOrWhiteSpace(response))
            {
                await DisplayAlert("Erro", "Resposta JSON vazia.", "OK");
                return;
            }

            var info = JsonSerializer.Deserialize<VersaoInfo>(response);
            if (info == null || string.IsNullOrWhiteSpace(info.versao))
            {
                await DisplayAlert("Erro", "Falha ao interpretar os dados de versão.", "OK");
                return;
            }

            var versaoAtual = "1.0.0";

            if (info.versao != versaoAtual)
            {
                bool confirmar = await DisplayAlert(
                    "Atualização disponível",
                    $"Versão {info.versao} disponível. Deseja atualizar?",
                    "Sim", "Não");

                if (confirmar)
                {
                    if (string.IsNullOrWhiteSpace(info.url))
                    {
                        await DisplayAlert("Erro", "URL da atualização inválida.", "OK");
                        return;
                    }

                    // 👉 Mostra a tela de carregamento
                    await Navigation.PushModalAsync(new Views.UpdateLoadingPage());

                    try
                    {
                        string arquivoPath = Path.Combine(FileSystem.CacheDirectory, "update.exe");

                        using (var downloadStream = await client.GetStreamAsync(info.url))
                        using (var fileStream = File.Create(arquivoPath))
                        {
                            await downloadStream.CopyToAsync(fileStream);
                        }

                        await Task.Delay(500); // Tempo para liberar o arquivo

                        if (OperatingSystem.IsWindows())
                        {
                            var startInfo = new ProcessStartInfo
                            {
                                FileName = arquivoPath,
                                UseShellExecute = true
                            };

                            Process.Start(startInfo);

                            await DisplayAlert("Atualização iniciada", "O aplicativo será encerrado para aplicar a atualização.", "OK");

                            await Task.Delay(300);
                            System.Diagnostics.Process.GetCurrentProcess().Kill();
                        }
                        else
                        {
                            await DisplayAlert("Aviso", "Atualização automática só está disponível no Windows.", "OK");
                        }
                    }
                    finally
                    {
                        // 👉 Fecha a tela de carregamento
                        await Navigation.PopModalAsync();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine("Erro no VerificarAtualizacaoAsync: " + ex);
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private async Task ToggleThemeAnimated()
    {
        double target = isDark ? 15 : -15;
        await ToggleCircle.TranslateTo(target, 0, 180, Easing.CubicInOut);

        ToggleIcon.Source = isDark ? "moon_icon.png" : "sun_icon.png";
        isDark = !isDark;

        if (App.Current.UserAppTheme == AppTheme.Dark)
            App.Current.UserAppTheme = AppTheme.Light;
        else
            App.Current.UserAppTheme = AppTheme.Dark;

        UpdateGradientColors();
        UpdateLogo();
        _viewModel.AtualizarCoresBotoesTema();
    }

    private async void OnSelecionarArquivosClicked(object sender, EventArgs e)
    {
        if (BindingContext is MainViewModel vm)
            await vm.SelecionarArquivosAsync();
    }

    private async void OnSelecionarPastaClicked(object sender, EventArgs e)
    {
        if (BindingContext is MainViewModel vm)
            await vm.SelecionarDiretorioAsync();
    }

    private async void OnAvancarClicked(object sender, EventArgs e)
    {
        try
        {
            if (BindingContext is MainViewModel vm)
                await vm.RenomearArquivosAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private void UpdateGradientColors()
    {
        if (App.Current.UserAppTheme == AppTheme.Dark)
        {
            MeuGradientStop1.Color = Colors.White;
            MeuGradientStop2.Color = Color.FromArgb("#a8a8a8");
            MeuGradientStop3.Color = Color.FromArgb("#808080");
            Titulo.TextColor = Color.FromArgb("#1f1e1e");
            TextResponsavel.TextColor = Color.FromArgb("#000000");
            CampoResponsavel.BackgroundColor = (Color)App.Current.Resources["Gray300"]; CampoResponsavel.TextColor = Color.FromArgb("#000000");
            TextArquivo.TextColor = Color.FromArgb("#000000");
            CampoArquivo.BackgroundColor = (Color)App.Current.Resources["Gray300"]; CampoArquivo.TextColor = Color.FromArgb("#000000");
            TextFase.TextColor = Color.FromArgb("#000000");
            ListaFase.BackgroundColor = (Color)App.Current.Resources["Gray300"]; ListaFase.TextColor = Color.FromArgb("#000000");
            TextDisciplina.TextColor = Color.FromArgb("#000000");
            ListaDisciplina.BackgroundColor = (Color)App.Current.Resources["Gray300"]; ListaDisciplina.TextColor = Color.FromArgb("#000000");
            TextRV.TextColor = Color.FromArgb("#000000");
            CampoRV.BackgroundColor = (Color)App.Current.Resources["Gray300"]; CampoRV.TextColor = Color.FromArgb("#000000");
            TextQA.TextColor = Color.FromArgb("#000000");
            CampoQA.BackgroundColor = (Color)App.Current.Resources["Gray300"]; CampoQA.TextColor = Color.FromArgb("#000000");
            TextTarefa.TextColor = Color.FromArgb("#000000");
            ListaTarefa.BackgroundColor = (Color)App.Current.Resources["Gray300"]; ListaTarefa.TextColor = Color.FromArgb("#000000");
            TextDescri.TextColor = Color.FromArgb("#000000");
            ListaDescri.BackgroundColor = (Color)App.Current.Resources["Gray300"]; ListaDescri.TextColor = Color.FromArgb("#000000");
            
        }
        else
        {
            MeuGradientStop1.Color = Color.FromArgb("#000000");
            MeuGradientStop2.Color = Color.FromArgb("#212020");
            MeuGradientStop3.Color = Color.FromArgb("#4f4d4d");
            Titulo.TextColor = Colors.White;
            TextResponsavel.TextColor = Colors.White;
            CampoResponsavel.BackgroundColor = (Color)App.Current.Resources["Gray600"]; CampoResponsavel.TextColor = Colors.White;
            TextArquivo.TextColor = Colors.White;
            CampoArquivo.BackgroundColor = (Color)App.Current.Resources["Gray600"]; CampoArquivo.TextColor = Colors.White;
            TextFase.TextColor = Colors.White;
            ListaFase.BackgroundColor = (Color)App.Current.Resources["Gray600"]; ListaFase.TextColor = Colors.White;
            TextDisciplina.TextColor = Colors.White;
            ListaDisciplina.BackgroundColor = (Color)App.Current.Resources["Gray600"]; ListaDisciplina.TextColor = Colors.White;
            TextRV.TextColor = Colors.White;
            CampoRV.BackgroundColor = (Color)App.Current.Resources["Gray600"]; CampoRV.TextColor = Colors.White;
            TextQA.TextColor = Colors.White;
            CampoQA.BackgroundColor = (Color)App.Current.Resources["Gray600"]; CampoQA.TextColor = Colors.White;
            TextTarefa.TextColor = Colors.White;
            ListaTarefa.BackgroundColor = (Color)App.Current.Resources["Gray600"]; ListaTarefa.TextColor = Colors.White;
            TextDescri.TextColor = Colors.White;
            ListaDescri.BackgroundColor = (Color)App.Current.Resources["Gray600"]; ListaDescri.TextColor = Colors.White;

        }
    }

    private void UpdateLogo()
    {
        var theme = App.Current.UserAppTheme;

        if (LogoImage != null)
        {
            LogoImage.Source = theme == AppTheme.Dark ? "logowithe.png" : "logodark.png";
        }
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        // Não utilizado
    }
}
