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
#if WINDOWS
using Microsoft.Maui.Platform; // MauiWinUIWindow
#endif

namespace ControleArquivosApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly GoogleSheetsHelper _sheets;

    public MainViewModel() : this("credentials.json") { }

    public MainViewModel(string credentialsFileName)
    {
        _sheets = new GoogleSheetsHelper(credentialsFileName);
    }

    private string _responsavel;
    private string _projeto;
    private string _opcaoSelecionadaArquivo;
    private string _opcaoSelecionadaFase;

    private Tarefa _opcaoSelecionadaTarefa;
    public Tarefa OpcaoSelecionadaTarefa
    {
        get => _opcaoSelecionadaTarefa;
        set => SetProperty(ref _opcaoSelecionadaTarefa, value);
    }

    private Descricao _opcaoSelecionadaDescricao;
    public Descricao OpcaoSelecionadaDescricao
    {
        get => _opcaoSelecionadaDescricao;
        set => SetProperty(ref _opcaoSelecionadaDescricao, value);
    }

    public string Responsavel
    {
        get => _responsavel;
        set => SetProperty(ref _responsavel, value);
    }

    public ObservableCollection<string> TipoArquivo { get; } = new()
    {
        "ATA - Ata de Reunião", "DGN - Diagnóstico", "EST - Estudo", "GPKG - GeoPackage", "LAU - Laudo", "LAYOUT - Layout", "MANUAL - Manual",
        "MIN - Minuta", "MMD - Memorial Descritivo", "NTC - Nota Técnica", "OFI - Oficio", "PLN - Planilha", "PPT - Apresentação", "PRJ - Projeto", "RLT - Relatório",
        "SHP - Shapefile", "TRF - Termo de Referência"
    };

    public string OpcaoSelecionadaArquivo
    {
        get => _opcaoSelecionadaArquivo;
        set => SetProperty(ref _opcaoSelecionadaArquivo, value);
    }

    public ObservableCollection<string> TipoFase { get; } = new()
    {
        "FIN - Final",
        "PRE - Preliminar",
        "Em andamento",
        "Interno",
    };

    public string OpcaoSelecionadaFase
    {
        get => _opcaoSelecionadaFase;
        set => SetProperty(ref _opcaoSelecionadaFase, value);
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
        new() { SiglaDisciplina = "PELE", DescricaoDisciplina = "Elétrica" },
        new() { SiglaDisciplina = "PINF", DescricaoDisciplina = "Infraestrutura" },
        new() { SiglaDisciplina = "PLU", DescricaoDisciplina = "Integrado / Gerais do Setor" },
        new() { SiglaDisciplina = "PJUR", DescricaoDisciplina = "Jurídico" },
        new() { SiglaDisciplina = "PMAB", DescricaoDisciplina = "Meio Ambiente" },
        new() { SiglaDisciplina = "PSOC", DescricaoDisciplina = "Social" },
        new() { SiglaDisciplina = "PTOP", DescricaoDisciplina = "Topografia" },
        new() { SiglaDisciplina = "PURB", DescricaoDisciplina = "Urbanismo / Geotecnia" }
    };

    private TipoDisciplina _OpcaoSelecionadaDisciplina;
    public TipoDisciplina OpcaoSelecionadaDisciplina
    {
        get => _OpcaoSelecionadaDisciplina;
        set => SetProperty(ref _OpcaoSelecionadaDisciplina, value);
    }

    private string _numeroVersao;
    public string NumeroVersao
    {
        get => _numeroVersao;
        set
        {
            if (!string.IsNullOrEmpty(value) && !value.All(char.IsDigit))
            {
                OnPropertyChanged(nameof(NumeroVersao));
                return;
            }
            _numeroVersao = value;
            OnPropertyChanged(nameof(NumeroVersao));
        }
    }

    private string _numeroArquivo;
    public string NumeroArquivo
    {
        get => _numeroArquivo;
        set
        {
            if (!string.IsNullOrEmpty(value) && !value.All(char.IsDigit))
            {
                OnPropertyChanged(nameof(NumeroArquivo));
                return;
            }
            _numeroArquivo = value;
            OnPropertyChanged(nameof(NumeroArquivo));
        }
    }

    public class Tarefa
    {
        public string SiglaTarefa { get; set; }
        public string NomeTarefa { get; set; }
        public override string ToString() => NomeTarefa;
    }

    public class Descricao
    {
        public string SiglaDescricao { get; set; }
        public string NomeDescricao { get; set; }
        public override string ToString() => NomeDescricao;
    }

    public ObservableCollection<Tarefa> Tarefas { get; } = new();
    public ObservableCollection<Descricao> Descricoes { get; } = new();
    public ObservableCollection<string> ArquivosSelecionados { get; } = new();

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


    public void LoadGoogleSheets(string sheetId)
    {
        Tarefas.Clear();
        Descricoes.Clear();

        // Tarefas
        var tarefasRaw = _sheets.ReadRange(sheetId, "Tarefas!A2:B") ?? new List<IList<object>>();
        foreach (var row in tarefasRaw)
        {
            if (row == null || row.Count < 2) continue;
            Tarefas.Add(new Tarefa
            {
                NomeTarefa = row[0]?.ToString(),
                SiglaTarefa = row[1]?.ToString()
            });
        }

        // Descrições
        var descRaw = _sheets.ReadRange(sheetId, "Descricoes!A2:B") ?? new List<IList<object>>();
        foreach (var row in descRaw)
        {
            if (row == null || row.Count < 2) continue;
            Descricoes.Add(new Descricao
            {
                NomeDescricao = row[0]?.ToString(),
                SiglaDescricao = row[1]?.ToString()
            });
        }
    }

    public async Task SelecionarArquivosAsync()
    {
        try
        {
            var resultados = await FilePicker.Default.PickMultipleAsync(new PickOptions
            {
                PickerTitle = "Selecione os arquivos a serem renomeados"
            });

            if (resultados is { } && resultados.Any())
            {
                ArquivosSelecionados.Clear();
                foreach (var file in resultados)
                    ArquivosSelecionados.Add(file.FullPath);

                string arquivos = string.Join("\n", resultados.Select(r => Path.GetFileName(r.FullPath)));
                await Shell.Current.DisplayAlert("Arquivos Selecionados", arquivos, "OK");

                CorBotaoSelecionar = (Color)Application.Current.Resources["Primaryseg"];
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro ao selecionar arquivos: {ex.Message}", "OK");
        }
    }

    private Color _corBotaoSelecionar = (Color)Application.Current.Resources["Gray600"];
    public Color CorBotaoSelecionar
    {
        get => _corBotaoSelecionar;
        set => SetProperty(ref _corBotaoSelecionar, value);
    }

    private string _diretorioDestino;
    public string DiretorioDestino
    {
        get => _diretorioDestino;
        set => SetProperty(ref _diretorioDestino, value);
    }

    private Color _corBotaoSelecionarPasta = (Color)Application.Current.Resources["Gray600"];
    public Color CorBotaoSelecionarPasta
    {
        get => _corBotaoSelecionarPasta;
        set => SetProperty(ref _corBotaoSelecionarPasta, value);
    }

    private Color _corBotaoSelecionarTexto = Colors.White;
    public Color CorBotaoSelecionarTexto
    {
        get => _corBotaoSelecionarTexto;
        set => SetProperty(ref _corBotaoSelecionarTexto, value);
    }

    private Color _corBotaoSelecionarPastaTexto = Colors.White;
    public Color CorBotaoSelecionarPastaTexto
    {
        get => _corBotaoSelecionarPastaTexto;
        set => SetProperty(ref _corBotaoSelecionarPastaTexto, value);
    }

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

    public async Task RenomearArquivosAsync()
    {
        string primeiroArquivoRenomeado = null;

        try
        {
            if (ArquivosSelecionados.Count == 0)
                throw new InvalidOperationException("Nenhum arquivo selecionado.");
            if (string.IsNullOrWhiteSpace(OpcaoSelecionadaArquivo))
                throw new InvalidOperationException("Tipo de arquivo não selecionado.");
            if (OpcaoSelecionadaTarefa == null)
                throw new InvalidOperationException("Tarefa não selecionada.");
            if (string.IsNullOrWhiteSpace(OpcaoSelecionadaFase))
                throw new InvalidOperationException("Fase não selecionada.");
            if (OpcaoSelecionadaDisciplina == null)
                throw new InvalidOperationException("Disciplina não selecionada.");
            if (string.IsNullOrWhiteSpace(NumeroArquivo) || !int.TryParse(NumeroArquivo, out int qtdArquivos))
                throw new InvalidOperationException("Número de arquivos inválido.");
            if (ArquivosSelecionados.Count != qtdArquivos)
                throw new InvalidOperationException($"Foram selecionados {ArquivosSelecionados.Count} arquivos, mas o campo indica {qtdArquivos}.");
            if (string.IsNullOrWhiteSpace(NumeroVersao))
                throw new InvalidOperationException("Número da revisão não informado.");
            if (string.IsNullOrWhiteSpace(DiretorioDestino))
                throw new InvalidOperationException("Diretório de destino não selecionado.");

            string siglaArquivo = OpcaoSelecionadaArquivo.Split(" - ")[0];
            string siglaTarefa = OpcaoSelecionadaTarefa.SiglaTarefa;
            string siglaFase = OpcaoSelecionadaFase.Contains(" - ")
                ? OpcaoSelecionadaFase.Split(" - ")[0]
                : OpcaoSelecionadaFase;
            string siglaDisc = OpcaoSelecionadaDisciplina.SiglaDisciplina;
            string versao = NumeroVersao.PadLeft(2, '0');
            int total = ArquivosSelecionados.Count;

            for (int i = 0; i < total; i++)
            {
                string original = ArquivosSelecionados[i];
                string ext = Path.GetExtension(original);
                string sequencia = $"{(i + 1):D2}{total:D2}";
                string descricaoFinal = string.IsNullOrWhiteSpace(OpcaoSelecionadaDescricao?.SiglaDescricao)
                    ? string.Empty
                    : $"-{OpcaoSelecionadaDescricao.SiglaDescricao}";

                string novoNome;
                bool hasDescricao = !string.IsNullOrWhiteSpace(descricaoFinal);

                if (siglaFase == "FIN" || siglaFase == "PRE")
                {
                    novoNome = hasDescricao
                        ? $"{siglaArquivo}-{siglaTarefa}-{siglaFase}-{siglaDisc}-{sequencia}{descricaoFinal}-REV{versao}{ext}"
                        : $"{siglaArquivo}-{siglaTarefa}-{siglaFase}-{siglaDisc}-{sequencia}-REV{versao}{ext}";
                }
                else
                {
                    novoNome = hasDescricao
                        ? $"{siglaArquivo}-{siglaTarefa}-{siglaDisc}-{sequencia}{descricaoFinal}-V{versao}{ext}"
                        : $"{siglaArquivo}-{siglaTarefa}-{siglaDisc}-{sequencia}-V{versao}{ext}";
                }

                string destino = Path.Combine(DiretorioDestino, novoNome);
                File.Copy(original, destino, overwrite: true);

                if (i == 0)
                    primeiroArquivoRenomeado = novoNome;
            }

            await Shell.Current.DisplayAlert("Sucesso", $"{total} arquivos renomeados com sucesso!", "OK");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro ao renomear", ex.Message, "OK");
            return;
        }

        // Registro no histórico — usa o MESMO helper (_sheets) para respeitar as credenciais do módulo
        try
        {
            _sheets.AppendRow(
                spreadsheetId: "1C2VvdNszdLUSVnorR3NTYBNQtgqlKl3-FmM9r6azhT0",
                range: "Historico!A:E",
                values: new List<object> {
                    Responsavel,
                    DiretorioDestino,
                    primeiroArquivoRenomeado ?? "",
                    NumeroArquivo,
                    DateTime.Now.ToString("dd-MM-yyyy HH:mm")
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
            CorBotaoSelecionar = (Color)App.Current.Resources[
                App.Current.UserAppTheme == AppTheme.Dark ? "Gray300" : "Gray600"
            ];
            CorBotaoSelecionarTexto = App.Current.UserAppTheme == AppTheme.Dark ? Colors.Black : Colors.White;
        }
        else if (CorBotaoSelecionar == CorSelecionado)
        {
            CorBotaoSelecionarTexto = Colors.White;
        }

        if (string.IsNullOrEmpty(DiretorioDestino))
        {
            CorBotaoSelecionarPasta = (Color)App.Current.Resources[
                App.Current.UserAppTheme == AppTheme.Dark ? "Gray300" : "Gray600"
            ];
            CorBotaoSelecionarPastaTexto = App.Current.UserAppTheme == AppTheme.Dark ? Colors.Black : Colors.White;
        }
        else if (CorBotaoSelecionarPasta == CorSelecionado)
        {
            CorBotaoSelecionarPastaTexto = Colors.White;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
    {
        if (EqualityComparer<T>.Default.Equals(backingStore, value))
            return false;

        backingStore = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
