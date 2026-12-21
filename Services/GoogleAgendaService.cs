using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using agpsi_backend.Models;
using Google.Apis.Auth.OAuth2;

namespace agpsi_backend.Services;

public class GoogleAgendaService : IGoogleAgendaService
{
    private readonly IHttpClientFactory _clientes;
    private readonly ILogger<GoogleAgendaService> _logger;
    private readonly Lazy<ICredential> _credencial;
    private readonly string _eventos;
    public bool Configurado { get; }

    public GoogleAgendaService(IConfiguration config, IHttpClientFactory clientes,
        ILogger<GoogleAgendaService> logger)
    {
        _clientes = clientes;
        _logger = logger;
        var calendario = config["GoogleAgenda:CalendarioId"];
        var arquivo = config["GoogleAgenda:ArquivoCredencial"];
        Configurado = !string.IsNullOrWhiteSpace(calendario) && !string.IsNullOrWhiteSpace(arquivo);
        _eventos = $"calendars/{Uri.EscapeDataString(calendario ?? "")}/events";
        _credencial = new Lazy<ICredential>(() =>
            CredentialFactory.FromFile<ServiceAccountCredential>(arquivo!)
                .ToGoogleCredential().CreateScoped("https://www.googleapis.com/auth/calendar.events"));
    }

    public Task<bool> Enviar(Agendamento agendamento, bool novo) => Executar(async (cliente, ct) =>
    {
        var id = agendamento.GoogleEventId!;
        var inicio = Agendamento.ParaBahia(agendamento.DataHora);
        var evento = new
        {
            id,
            summary = "Atendimento",
            visibility = "private",
            start = new { dateTime = inicio, timeZone = "America/Bahia" },
            end = new { dateTime = inicio.AddMinutes(50), timeZone = "America/Bahia" }
        };

        // O identificador já está no banco. Uma nova tentativa usa o mesmo evento.
        if (!novo)
        {
            var url = $"{_eventos}/{Uri.EscapeDataString(id)}";
            using var atualizacao = await cliente.PutAsJsonAsync(url, evento, ct);
            if (atualizacao.StatusCode != HttpStatusCode.NotFound)
                return atualizacao.EnsureSuccessStatusCode().IsSuccessStatusCode;
        }

        using var criacao = await cliente.PostAsJsonAsync(_eventos, evento, ct);
        return criacao.EnsureSuccessStatusCode().IsSuccessStatusCode;
    });

    public Task<bool> Remover(string idEvento) => Executar(async (cliente, ct) =>
    {
        using var resposta = await cliente.DeleteAsync($"{_eventos}/{Uri.EscapeDataString(idEvento)}", ct);
        if (resposta.StatusCode == HttpStatusCode.Gone) return true;
        if (resposta.StatusCode == HttpStatusCode.NotFound)
        {
            // Diferencia evento ausente de uma agenda inteira sem acesso.
            using var agenda = await cliente.GetAsync($"{_eventos}?maxResults=1&fields=kind", ct);
            return agenda.EnsureSuccessStatusCode().IsSuccessStatusCode;
        }
        return resposta.EnsureSuccessStatusCode().IsSuccessStatusCode;
    });

    private async Task<bool> Executar(Func<HttpClient, CancellationToken, Task<bool>> operacao)
    {
        if (!Configurado) return false;

        try
        {
            using var prazo = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            using var cliente = _clientes.CreateClient("GoogleAgenda");
            var token = await _credencial.Value.GetAccessTokenForRequestAsync(cancellationToken: prazo.Token);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return await operacao(cliente, prazo.Token);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Falha ao acessar o Google Agenda ({Tipo}, HTTP {Status}).",
                ex.GetType().Name, (int?)(ex as HttpRequestException)?.StatusCode);
            return false;
        }
    }
}
