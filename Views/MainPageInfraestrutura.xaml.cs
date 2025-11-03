using ControleArquivosApp.ViewModels;
using System.Text.Json;
using System.Diagnostics;
using System.Net.Http;

namespace ControleArquivosApp.Views;

public partial class MainPageInfraestrutura : ContentPage
{
    private MainViewModel _viewModel;
    bool isDark = true;

    public MainPageInfraestrutura()
    {
        InitializeComponent();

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

    private void OnTarefaCompleted(object sender, EventArgs e)
    {
        if (BindingContext is MainViewModelEdificacoes vm)
            vm.MostrarSugestoes = false;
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
            ListaAbaixo.BackgroundColor = (Color)App.Current.Resources["Gray300"]; ListaAbaixo.TextColor = Color.FromArgb("#000000");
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
            ListaAbaixo.BackgroundColor = (Color)App.Current.Resources["Gray600"]; ListaAbaixo.TextColor = Colors.White;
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
