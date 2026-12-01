using Fixa.Api.Servicios.Notificaciones;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Fixa.Api.Tests.Notificaciones;

public sealed class MailgunPruebas
{
    private sealed class Servidor : HttpMessageHandler
    {
        public Uri? Pedido { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage solicitud, CancellationToken cancelacion)
        {
            Pedido = solicitud.RequestUri;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }

    private sealed class Rechazo : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage solicitud, CancellationToken cancelacion) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("{\"message\":\"to 'vecino@pruebas.fixa': from parameter is not a valid address\"}"),
            });
    }

    private sealed class Registro : ILogger<MailgunAdapter>
    {
        public string Texto { get; private set; } = "";
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Texto += formatter(state, exception);
    }

    [Fact]
    public async Task El_rechazo_registra_el_motivo_sin_el_correo_del_vecino()
    {
        var configuracion = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Mailgun:Dominio"] = "fixa.lat",
            ["Mailgun:ApiKey"] = "clave-de-prueba",
            ["Mailgun:Remitente"] = "FIXA",
        }).Build();
        var registro = new Registro();
        var canal = new MailgunAdapter(new HttpClient(new Rechazo()), configuracion, registro);

        Assert.False(await canal.EnviarAsync("vecino@pruebas.fixa", new Aviso("Título", "Mensaje"), CancellationToken.None));

        Assert.Contains("from parameter is not a valid address", registro.Texto);
        Assert.DoesNotContain("vecino@pruebas.fixa", registro.Texto);
    }

    [Theory]
    [InlineData(null, "https://api.mailgun.net/v3/fixa.lat/messages")]
    [InlineData("", "https://api.mailgun.net/v3/fixa.lat/messages")]
    [InlineData("api.mailgun.net", "https://api.mailgun.net/v3/fixa.lat/messages")]
    [InlineData(" https://api.eu.mailgun.net/ ", "https://api.eu.mailgun.net/v3/fixa.lat/messages")]
    [InlineData("https://api.mailgun.net/v3", "https://api.mailgun.net/v3/fixa.lat/messages")]
    public async Task La_direccion_de_Mailgun_se_arma_bien_aunque_la_variable_venga_incompleta(string? urlBase, string esperada)
    {
        var configuracion = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Mailgun:Dominio"] = "fixa.lat",
            ["Mailgun:ApiKey"] = "clave-de-prueba",
            ["Mailgun:Remitente"] = "FIXA <no-reply@fixa.lat>",
            ["Mailgun:UrlBase"] = urlBase,
        }).Build();
        var servidor = new Servidor();
        var canal = new MailgunAdapter(new HttpClient(servidor), configuracion, NullLogger<MailgunAdapter>.Instance);

        var entregado = await canal.EnviarAsync("vecino@pruebas.fixa", new Aviso("Título", "Mensaje"), CancellationToken.None);

        Assert.True(entregado);
        Assert.Equal(esperada, servidor.Pedido?.ToString());
    }
}
