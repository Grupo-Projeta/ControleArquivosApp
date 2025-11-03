using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;
using System.Diagnostics;

namespace ControleArquivosApp.Services
{
    public class GoogleSheetsHelper
    {
        private readonly SheetsService _sheetService;
        private readonly ServiceAccountCredential? _serviceAccount;

        /// <summary>
        /// E-mail da Service Account em uso (útil para compartilhar a planilha certa).
        /// </summary>
        public string? ServiceAccountEmail => _serviceAccount?.Id;

        /// <param name="credentialsFileName">
        /// Nome do JSON na pasta "GoogleServiceAccounts" (ex.: "credentials.json" ou "credentials_edificacoes.json").
        /// </param>
        public GoogleSheetsHelper(string credentialsFileName = "credentials.json")
        {
            var credentialsPath = Path.Combine(
                AppContext.BaseDirectory, "GoogleServiceAccounts", credentialsFileName);

            if (!File.Exists(credentialsPath))
                throw new FileNotFoundException($"Arquivo de credenciais não encontrado: {credentialsPath}");

            var credential = GoogleCredential
                .FromFile(credentialsPath)
                .CreateScoped(SheetsService.Scope.Spreadsheets); // permite leitura e escrita

            _serviceAccount = credential.UnderlyingCredential as ServiceAccountCredential;

            _sheetService = new SheetsService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "ControleArquivosProjeta"
            });

            Debug.WriteLine($"[Sheets] Service Account em uso: {ServiceAccountEmail}");
        }

        public IList<IList<object>> ReadRange(string spreadsheetId, string range)
        {
            try
            {
                var req = _sheetService.Spreadsheets.Values.Get(spreadsheetId, range);
                var resp = req.Execute();
                return resp.Values ?? new List<IList<object>>();
            }
            catch (Google.GoogleApiException ex)
            {
                HandleGoogleException("ReadRange", ex, spreadsheetId, range);
                throw;
            }
        }

        public void AppendRow(string spreadsheetId, string range, IList<object> values)
        {
            try
            {
                var valueRange = new ValueRange { Values = new List<IList<object>> { values } };
                var req = _sheetService.Spreadsheets.Values.Append(valueRange, spreadsheetId, range);
                req.ValueInputOption = SpreadsheetsResource.ValuesResource.AppendRequest.ValueInputOptionEnum.USERENTERED;
                req.InsertDataOption = SpreadsheetsResource.ValuesResource.AppendRequest.InsertDataOptionEnum.INSERTROWS;

                var result = req.Execute();
                Debug.WriteLine($"[Sheets] AppendRow OK. UpdatedCells={result?.Updates?.UpdatedCells} (SA: {ServiceAccountEmail})");
            }
            catch (Google.GoogleApiException ex)
            {
                HandleGoogleException("AppendRow", ex, spreadsheetId, range);
                throw;
            }
        }

        private static void HandleGoogleException(string op, Google.GoogleApiException ex, string spreadsheetId, string range)
        {
            Debug.WriteLine($"[Sheets] {op} erro: {ex.HttpStatusCode} - {ex.Message}");

            var detail = ex.Error?.Errors?.FirstOrDefault()?.Message ?? ex.Message;
            var code = (int)ex.HttpStatusCode;

            if (code == 401 || code == 403)
            {
                throw new UnauthorizedAccessException(
                    $"Sem permissão para acessar a planilha (ID: {spreadsheetId}, Range: {range}). " +
                    $"Compartilhe a planilha com o e‑mail da Service Account usada por este módulo e dê permissão de Editor. " +
                    $"Detalhe: {detail}");
            }

            throw new InvalidOperationException(
                $"Falha ao acessar Google Sheets ({op}). Planilha: {spreadsheetId}, Range: {range}. Detalhe: {detail}", ex);
        }
    }
}
