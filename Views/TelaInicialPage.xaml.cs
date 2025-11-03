using ControleArquivosApp.ViewModels;
using Microsoft.Maui.Graphics.Text;
using System.Diagnostics;
using System.Text.Json;

namespace ControleArquivosApp.Views;

public partial class TelaInicialPage : ContentPage
{
    bool isDark = true;

    public TelaInicialPage()
    {
        InitializeComponent();

        Loaded += async (s, e) => await VerificarAtualizacaoAsync();

        NavigationPage.SetHasNavigationBar(this, false);

        // Configuração do tema atual
        isDark = App.Current.UserAppTheme == AppTheme.Dark;
        ToggleCircle.TranslationX = isDark ? -15 : 15;
        ToggleIcon.Source = isDark ? "sun_icon.png" : "moon_icon.png";

        var tapGesture = new TapGestureRecognizer();
        tapGesture.Tapped += async (s, e) => await ToggleThemeAnimated();
        ThemeToggle.GestureRecognizers.Add(tapGesture);

        UpdateGradientColors();
        UpdateLogo();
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

            var versaoAtual = "1.0.2";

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

        await ToggleIcon.RotateTo(180, 180); // Gira ícone
        await ToggleCircle.TranslateTo(target, 0, 180, Easing.CubicInOut);
        ToggleIcon.Source = isDark ? "moon_icon.png" : "sun_icon.png";
        await ToggleIcon.RotateTo(0, 0); // Reseta rotação

        isDark = !isDark;
        App.Current.UserAppTheme = isDark ? AppTheme.Dark : AppTheme.Light;

        UpdateGradientColors();
        UpdateLogo();
    }


    private void UpdateGradientColors()
    {
        if (App.Current.UserAppTheme == AppTheme.Dark)
        {
            MeuGradientStop1.Color = Colors.White;
            MeuGradientStop2.Color = Color.FromArgb("#a8a8a8");
            MeuGradientStop3.Color = Color.FromArgb("#808080");
            Titulo.TextColor = Color.FromArgb("#1f1e1e");
            Subtitulo.TextColor = Color.FromArgb("#1f1e1e");
            RodapeEmpresa.TextColor = Color.FromArgb("#1f1e1e");
            RodapeSetor.TextColor = Color.FromArgb("#1f1e1e");
            RodapeVersao.TextColor = Color.FromArgb("#1f1e1e");
        }
        else
        {
            MeuGradientStop1.Color = Color.FromArgb("#000000");
            MeuGradientStop2.Color = Color.FromArgb("#212020");
            MeuGradientStop3.Color = Color.FromArgb("#4f4d4d");
            Titulo.TextColor = Colors.White;
            Subtitulo.TextColor = Colors.White;
            RodapeEmpresa.TextColor = Colors.White;
            RodapeSetor.TextColor = Colors.White;
            RodapeVersao.TextColor = Colors.White;
        }
    }

    private void UpdateLogo()
    {
        LogoImage.Source = App.Current.UserAppTheme == AppTheme.Dark ? "logowithe.png" : "logodark.png";
    }

    private async void OnEdificacoesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MainPageEdificacoes());
    }

    private async void OnInfraestruturaClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MainPageInfraestrutura());
    }
}
