using ControleArquivosApp.Services;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ControleArquivosApp.ViewModels;

public class MainViewModelEdificacoes : INotifyPropertyChanged
{
    private readonly GoogleSheetsHelper _sheets;

    private readonly Dictionary<string, string> _planilhasPorDisciplina = new()
{
    { "SAA", "1qzHTQXM9rPOz73ay3dCZttbpkFATADt13ymyNl6Zzro" }, 
    { "CFV", "1f1GkDJGf34lclHhMU93E2mdcJ7AjQnfl1cJmNkHroSk" },
    { "ARQ", "11OFSxvTX0-5AsGNhLOst-8Z2BxDjYSWkE4C0B2vi_7Q" },
    { "CBM", "1nYoFYz5QCpwAWpdAR8O2R5f4u-qz4qninQ5038a6yu0" },
    { "CLM", "1faCd2bVhyQJ9leiHfHn77enQxhb7opKkNkjh7KQC_BE" },
    { "CMV", "14IEV6xo1iIfbV1gL8IHRmE3nWP6JXRIIHwEoKA7DuQc" },
    { "DRE", "1zs5vqOlTMF9Vjepx0uHbMGGBgEOkYwToYtZLC3R6PBM" },
    { "ELE", "1mc3XyRJ4UPgLdy5k8orB0szFS5Zk8_uolXQLeiOhHGw" },
    { "EFV", "1hACitwOny4FcQALZDkY6gwWdRMZ7fFbqfzjm5BPZD-c" },
    { "SES", "1Z0gUkh7u7fitoa0M1JllQBNBkeCYynYRhl04q4YP110" },
    { "EST", "1YukxVaohtSNyDarqufuxlmsma6eSSXXhlDuKNUL4Vbw" },
    { "GAS", "1uxz897dKAUONUmAPI7xJLfOxr3cNR2oL5teLI_F7EoY" },
    { "GSM", "1PQ_Oltn9obLKWF4jb8zreWo2JGuG12yHhHvxIMgae_s" },
    { "GEO", "1usv0tY6xrSqjd15kUQLouBBXKZ5PoOdSEF5BbtHf6j8" },
    { "HDS", "1SAtUegWPFJlzT92i-8Nb-Xs91fcK3QDgx4mIB7AOS6Q" },
    { "ORC", "1VEN_UpcuNc5IE1H2NPLMq10ZioJUiCFRy-B_Vqg2vwg" },
    { "PSG", "1rJmvU9Qe_oTorPZC1FOnfes9FDsLoKUWINDk38PHdj8" },
    { "PAV", "1FTsAJqF0uf9_etauRwoVCUeGL54ae1b2jr8828AYYdM" },
    { "PCI", "19ozhCV31ap3QnA2Ic6yqL7ifIW32zVmoY5GTg5UE6uI" },
    { "R3D", "1EfFo0tqABtojw5uHpXIOnSo1stVS9p_IWCi00r2aTcg" },
    { "RST", "1vTEX1ght90b9jOCpKeXZK63R3h0MgUmFRdS4TZfyIjU" },
    { "SND", "1j0heRua6wZjrGRggToSBVVnLC4zdTpqaqhfdr6sZn7I" },
    { "SNL", "1BoWIYbe-JAn4N2SDle2rOQ1idv3rSMxSxDgHNxtBmWk" },
    { "SON", "1V8tkLsqZCTSPO7luqVLDhdJ90HDXRzC3untvNSl4nk0" },
    { "SPD", "1NJ1GdqJM303soLJ_nXZzdn2nrfcqt10JC94t4IJeWn4" },
    { "TOP", "1Ers64A4JGGy4BbyFkD2sSyoDNHsioL92jRnjWZIT7_I" },
    { "TRP", "1Chg8lfdpBmh_BbXx0HzbxpMvqFt4UaDP0hvckfTQCj8" },
    { "URB", "1c13z6CDFtBe6Ku8Qj6exA5A7NfPeypcmJ_7brA9ufDM" },

};

    public MainViewModelEdificacoes() : this("credentials_edificacoes.json") { }
    public MainViewModelEdificacoes(string credentialsFileName)
    {
        _sheets = new GoogleSheetsHelper(credentialsFileName);
    }

    private string _responsavel;
    private string _opcaoSelecionadaArquivo;
    private string _opcaoSelecionadaFase;

    public string Responsavel
    {
        get => _responsavel;
        set => SetProperty(ref _responsavel, value);
    }

    public ObservableCollection<string> TipoArquivo { get; } = new()
    {
        "ATA - Ata de Reunião","DGN - Diagnóstico","EST - Estudo","GPKG - GeoPackage","LAU - Laudo","LAYOUT - Layout",
        "MANUAL - Manual","MIN - Minuta","MMD - Memorial Descritivo","OFI - Oficio","PLN - Planilha","PPT - Apresentação",
        "PRJ - Projeto","RLT - Relatório","TRF - Termo de Referência"
    };

    public string OpcaoSelecionadaArquivo
    {
        get => _opcaoSelecionadaArquivo;
        set => SetProperty(ref _opcaoSelecionadaArquivo, value);
    }

    public ObservableCollection<string> TipoFase { get; } = new()
    {
        "ATP – Nível de Anteprojeto",
        "BSC – Nível Básico",
        "EXE – Nível Executivo"
    };

    public string OpcaoSelecionadaFase
    {
        get => _opcaoSelecionadaFase;
        set => SetProperty(ref _opcaoSelecionadaFase, value);
    }

    private Tarefa _opcaoSelecionadaTarefa;
    public Tarefa OpcaoSelecionadaTarefa
    {
        get => _opcaoSelecionadaTarefa;
        set => SetProperty(ref _opcaoSelecionadaTarefa, value);
    }

    // Sugestões filtradas
    public ObservableCollection<Tarefa> TarefasFiltradas { get; } = new();

    // Texto digitado no campo de tarefa
    private string _tarefaSearchText;
    public string TarefaSearchText
    {
        get => _tarefaSearchText;
        set
        {
            if (SetProperty(ref _tarefaSearchText, value))
                FiltrarTarefas(); // filtra a cada tecla
        }
    }

    // Controla a visibilidade do drop-down
    private bool _mostrarSugestoes;
    public bool MostrarSugestoes
    {
        get => _mostrarSugestoes;
        set => SetProperty(ref _mostrarSugestoes, value);
    }

    // Comando para selecionar item da lista
    public ICommand SelecionarTarefaCommand => new Command<Tarefa>(SelecionarTarefa);

    // Filtro "contém" (case-insensitive)
    private void FiltrarTarefas()
    {
        TarefasFiltradas.Clear();

        var termo = TarefaSearchText?.Trim();
        if (string.IsNullOrWhiteSpace(termo))
        {
            MostrarSugestoes = false;
            return;
        }

        foreach (var t in Tarefas
                 .Where(t => (t.NomeTarefa ?? "")
                     .Contains(termo, StringComparison.InvariantCultureIgnoreCase))
                 .Take(30)) // limita para não ficar gigante
        {
            TarefasFiltradas.Add(t);
        }

        MostrarSugestoes = TarefasFiltradas.Count > 0;
    }

    private void SelecionarTarefa(Tarefa tarefa)
    {
        if (tarefa is null) return;

        OpcaoSelecionadaTarefa = tarefa;             // sua propriedade já existente
        TarefaSearchText = tarefa.NomeTarefa;        // preenche o texto
        MostrarSugestoes = false;                    // fecha a lista
    }


    private Descricao _opcaoSelecionadaDescricao;
    public Descricao OpcaoSelecionadaDescricao
    {
        get => _opcaoSelecionadaDescricao;
        set => SetProperty(ref _opcaoSelecionadaDescricao, value);
    }

    public class TipoDisciplina
    {
        public string SiglaDisciplina { get; set; }
        public string DescricaoDisciplina { get; set; }

        
        public string Display => $"{SiglaDisciplina} - {DescricaoDisciplina}";

        public override string ToString() => DescricaoDisciplina; 
    }


    public ObservableCollection<TipoDisciplina> TiposDisciplinas { get; } = new()
    {
        new() { SiglaDisciplina = "SAA", DescricaoDisciplina = "Abastecimento de Água" },
        new() { SiglaDisciplina = "CFV", DescricaoDisciplina = "Alarme e CFTV" },
        new() { SiglaDisciplina = "ARQ", DescricaoDisciplina = "Arquitetônico" },
        new() { SiglaDisciplina = "CBM", DescricaoDisciplina = "Cabeamento Estruturado" },
        new() { SiglaDisciplina = "CLM", DescricaoDisciplina = "Climatização" },
        new() { SiglaDisciplina = "CMV", DescricaoDisciplina = "Comunicação Visual" },
        new() { SiglaDisciplina = "DRE", DescricaoDisciplina = "Drenagem Pluvial" },
        new() { SiglaDisciplina = "ELE", DescricaoDisciplina = "Elétrica" },
        new() { SiglaDisciplina = "EFV", DescricaoDisciplina = "Energia Fotovoltaica" },
        new() { SiglaDisciplina = "SES", DescricaoDisciplina = "Esgoto Sanitário" },
        new() { SiglaDisciplina = "EST", DescricaoDisciplina = "Estrutural" },
        new() { SiglaDisciplina = "GAS", DescricaoDisciplina = "Gás" },
        new() { SiglaDisciplina = "GSM", DescricaoDisciplina = "Gases Medicinais" },
        new() { SiglaDisciplina = "GEO", DescricaoDisciplina = "Geométrico" },
        new() { SiglaDisciplina = "HDS", DescricaoDisciplina = "Hidrossanitário" },
        new() { SiglaDisciplina = "ORC", DescricaoDisciplina = "Orçamento" },
        new() { SiglaDisciplina = "PSG", DescricaoDisciplina = "Paisagismo" },
        new() { SiglaDisciplina = "PAV", DescricaoDisciplina = "Pavimentação" },
        new() { SiglaDisciplina = "PCI", DescricaoDisciplina = "Prevenção e Combate a Incêndio" },
        new() { SiglaDisciplina = "R3D", DescricaoDisciplina = "Representação Tridimensional" },
        new() { SiglaDisciplina = "RST", DescricaoDisciplina = "Restauro" },
        new() { SiglaDisciplina = "SND", DescricaoDisciplina = "Sondagem" },
        new() { SiglaDisciplina = "SNL", DescricaoDisciplina = "Sinalização" },
        new() { SiglaDisciplina = "SON", DescricaoDisciplina = "Sonorização" },
        new() { SiglaDisciplina = "SPD", DescricaoDisciplina = "SPDA" },
        new() { SiglaDisciplina = "TOP", DescricaoDisciplina = "Topográfico" },
        new() { SiglaDisciplina = "TRP", DescricaoDisciplina = "Terraplenagem" },
        new() { SiglaDisciplina = "URB", DescricaoDisciplina = "Urbanização" }

    };

    private TipoDisciplina _opcaoSelecionadaDisciplina;
    public TipoDisciplina OpcaoSelecionadaDisciplina
    {
        get => _opcaoSelecionadaDisciplina;
        set => SetProperty(ref _opcaoSelecionadaDisciplina, value);
    }

    private string _numeroVersao;
    public string NumeroVersao
    {
        get => _numeroVersao;
        set
        {
            if (!string.IsNullOrEmpty(value) && !value.All(char.IsDigit)) { OnPropertyChanged(nameof(NumeroVersao)); return; }
            _numeroVersao = value; OnPropertyChanged(nameof(NumeroVersao));
        }
    }

    private string _numeroArquivo;
    public string NumeroArquivo
    {
        get => _numeroArquivo;
        set
        {
            if (!string.IsNullOrEmpty(value) && !value.All(char.IsDigit)) { OnPropertyChanged(nameof(NumeroArquivo)); return; }
            _numeroArquivo = value; OnPropertyChanged(nameof(NumeroArquivo));
        }
    }

    public class Tarefa { public string SiglaTarefa { get; set; } public string NomeTarefa { get; set; } public override string ToString() => NomeTarefa; }
    public class Descricao { public string SiglaDescricao { get; set; } public string NomeDescricao { get; set; } public override string ToString() => NomeDescricao; }

    public ObservableCollection<Tarefa> Tarefas { get; } = new();
    public ObservableCollection<Descricao> Descricoes { get; } = new();
    public ObservableCollection<string> ArquivosSelecionados { get; } = new();

    public void LoadGoogleSheets(string sheetId)
    {
        Tarefas.Clear();
        Descricoes.Clear();

        var tarefasRaw = _sheets.ReadRange(sheetId, "Tarefas!A2:B") ?? new List<IList<object>>();
        foreach (var row in tarefasRaw)
        {
            if (row == null || row.Count < 2) continue;
            Tarefas.Add(new Tarefa { SiglaTarefa = row[1]?.ToString(), NomeTarefa = row[0]?.ToString() });
        }

        var descRaw = _sheets.ReadRange(sheetId, "Descricoes!A2:B") ?? new List<IList<object>>();
        foreach (var row in descRaw)
        {
            if (row == null || row.Count < 2) continue;
            Descricoes.Add(new Descricao { SiglaDescricao = row[1]?.ToString(), NomeDescricao = row[0]?.ToString() });
        }
    }

    public async Task SelecionarArquivosAsync()
    {
        try
        {
            var resultados = await FilePicker.Default.PickMultipleAsync(new PickOptions { PickerTitle = "Selecione os arquivos a serem renomeados" });
            if (resultados != null && resultados.Any())
            {
                ArquivosSelecionados.Clear();
                foreach (var file in resultados) ArquivosSelecionados.Add(file.FullPath);
                await Shell.Current.DisplayAlert("Arquivos Selecionados", string.Join("\n", resultados.Select(r => Path.GetFileName(r.FullPath))), "OK");
                CorBotaoSelecionar = (Color)Application.Current.Resources["Primaryseg"];
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro ao selecionar arquivos: {ex.Message}", "OK");
        }
    }

    private Color _corBotaoSelecionar = (Color)Application.Current.Resources["Gray600"];
    public Color CorBotaoSelecionar { get => _corBotaoSelecionar; set => SetProperty(ref _corBotaoSelecionar, value); }

    private string _diretorioDestino;
    public string DiretorioDestino { get => _diretorioDestino; set => SetProperty(ref _diretorioDestino, value); }

    private Color _corBotaoSelecionarPasta = (Color)Application.Current.Resources["Gray600"];
    public Color CorBotaoSelecionarPasta { get => _corBotaoSelecionarPasta; set => SetProperty(ref _corBotaoSelecionarPasta, value); }

    private Color _corBotaoSelecionarTexto = Colors.White;
    public Color CorBotaoSelecionarTexto { get => _corBotaoSelecionarTexto; set => SetProperty(ref _corBotaoSelecionarTexto, value); }

    private Color _corBotaoSelecionarPastaTexto = Colors.White;
    public Color CorBotaoSelecionarPastaTexto { get => _corBotaoSelecionarPastaTexto; set => SetProperty(ref _corBotaoSelecionarPastaTexto, value); }

    public async Task SelecionarDiretorioAsync()
    {
#if WINDOWS
        var folderPicker = new Windows.Storage.Pickers.FolderPicker();
        var hwnd = ((MauiWinUIWindow)App.Current.Windows[0].Handler.PlatformView).WindowHandle;
        WinRT.Interop.InitializeWithWindow.Initialize(folderPicker, hwnd);
        folderPicker.FileTypeFilter.Add("*");
        var pasta = await folderPicker.PickSingleFolderAsync();
        if (pasta != null)
        {
            DiretorioDestino = pasta.Path;
            CorBotaoSelecionarPasta = (Color)Application.Current.Resources["Primaryseg"];
        }
#endif
    }

    private string ExtrairSiglaFase(string faseComDescricao)
        => string.IsNullOrWhiteSpace(faseComDescricao) ? "" : faseComDescricao.Split('–')[0].Trim(); // atenção: EN DASH

    public async Task RenomearArquivosAsync()
    {
        string primeiroArquivoRenomeado = null;

        try
        {
            if (ArquivosSelecionados.Count == 0) throw new InvalidOperationException("Nenhum arquivo selecionado.");
            if (string.IsNullOrWhiteSpace(OpcaoSelecionadaArquivo)) throw new InvalidOperationException("Tipo de arquivo não selecionado.");
            if (OpcaoSelecionadaTarefa == null) throw new InvalidOperationException("Tarefa não selecionada.");
            if (string.IsNullOrWhiteSpace(OpcaoSelecionadaFase)) throw new InvalidOperationException("Fase não selecionada.");
            if (OpcaoSelecionadaDisciplina == null) throw new InvalidOperationException("Disciplina não selecionada.");
            if (string.IsNullOrWhiteSpace(NumeroArquivo) || !int.TryParse(NumeroArquivo, out int qtdArquivos)) throw new InvalidOperationException("Número de arquivos inválido.");
            if (ArquivosSelecionados.Count != qtdArquivos) throw new InvalidOperationException($"Foram selecionados {ArquivosSelecionados.Count} arquivos, mas o campo indica {qtdArquivos}.");
            if (string.IsNullOrWhiteSpace(NumeroVersao)) throw new InvalidOperationException("Número da revisão não informado.");
            if (string.IsNullOrWhiteSpace(DiretorioDestino)) throw new InvalidOperationException("Diretório de destino não selecionado.");

            string siglaArquivo = OpcaoSelecionadaArquivo.Split(" - ")[0];
            string siglaTarefa = OpcaoSelecionadaTarefa.SiglaTarefa;
            string siglaFase = ExtrairSiglaFase(OpcaoSelecionadaFase); // ATP/BSC/EXE
            string siglaDisc = OpcaoSelecionadaDisciplina.SiglaDisciplina;
            string versao = NumeroVersao.PadLeft(2, '0');
            int total = ArquivosSelecionados.Count;

            for (int i = 0; i < total; i++)
            {
                string original = ArquivosSelecionados[i];
                string ext = Path.GetExtension(original);
                string sequencia = $"{(i + 1):D2}{total:D2}";
                string descricao = string.IsNullOrWhiteSpace(OpcaoSelecionadaDescricao?.SiglaDescricao) ? "" : $"-{OpcaoSelecionadaDescricao.SiglaDescricao}";

                // Edificações: SEMPRE com fase + REV
                string novoNome = $"{siglaArquivo}-{siglaTarefa}-{siglaFase}-{siglaDisc}-{sequencia}-REV{versao}{descricao}{ext}";
                string destino = Path.Combine(DiretorioDestino, novoNome);

                File.Copy(original, destino, true);
                if (i == 0) primeiroArquivoRenomeado = novoNome;
            }

            await Shell.Current.DisplayAlert("Sucesso", $"{total} arquivos renomeados com sucesso!", "OK");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro ao renomear", ex.Message, "OK");
            return;
        }

        try
        {
            if (!_planilhasPorDisciplina.TryGetValue(OpcaoSelecionadaDisciplina.SiglaDisciplina, out var sheetId))
            {
                await Shell.Current.DisplayAlert("Erro", "Nenhuma planilha configurada para essa disciplina.", "OK");
                return;
            }

            var helper = new GoogleSheetsHelper("credentials_edificacoes.json");

            helper.AppendRow(
                spreadsheetId: sheetId,
                range: "Historico!A:E", 
                values: new List<object>
                {
            Responsavel,
            DiretorioDestino,
            primeiroArquivoRenomeado ?? "",
            NumeroArquivo,
            DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss")
                }
            );
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro ao registrar histórico", ex.Message, "OK");
        }
    }

    private static readonly Color CorSelecionado = Colors.LimeGreen;
    public void AtualizarCoresBotoesTema()
    {
        if (ArquivosSelecionados == null || !ArquivosSelecionados.Any())
        {
            CorBotaoSelecionar = (Color)App.Current.Resources[App.Current.UserAppTheme == AppTheme.Dark ? "Gray300" : "Gray600"];
            CorBotaoSelecionarTexto = App.Current.UserAppTheme == AppTheme.Dark ? Colors.Black : Colors.White;
        }
        if (string.IsNullOrEmpty(DiretorioDestino))
        {
            CorBotaoSelecionarPasta = (Color)App.Current.Resources[App.Current.UserAppTheme == AppTheme.Dark ? "Gray300" : "Gray600"];
            CorBotaoSelecionarPastaTexto = App.Current.UserAppTheme == AppTheme.Dark ? Colors.Black : Colors.White;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
    {
        if (EqualityComparer<T>.Default.Equals(backingStore, value)) return false;
        backingStore = value; OnPropertyChanged(propertyName); return true;
    }
    protected void OnPropertyChanged([CallerMemberName] string propertyName = "") =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
