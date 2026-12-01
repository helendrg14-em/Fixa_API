using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using Fixa.Api.Modelos;

namespace Fixa.Api.Servicios.Notificaciones;

public sealed partial class MailgunAdapter(HttpClient http, IConfiguration configuracion, ILogger<MailgunAdapter> log) : ICanalNotificacion
{
    public CanalNotificacion Canal => CanalNotificacion.Correo;

    public async Task<bool> EnviarAsync(string destino, Aviso aviso, CancellationToken cancelacion)
    {
        var dominio = configuracion["Mailgun:Dominio"];
        var clave = configuracion["Mailgun:ApiKey"];
        var remitente = configuracion["Mailgun:Remitente"];
        if (string.IsNullOrWhiteSpace(dominio) || string.IsNullOrWhiteSpace(clave) || string.IsNullOrWhiteSpace(remitente))
        {
            log.LogWarning("Mailgun no está configurado; el aviso por correo no se envió.");
            return false;
        }

        using var solicitud = new HttpRequestMessage(HttpMethod.Post, $"{UrlBase()}/v3/{Uri.EscapeDataString(dominio)}/messages")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["from"] = remitente,
                ["to"] = destino,
                ["subject"] = aviso.Titulo,
                ["text"] = aviso.Mensaje,
            }),
        };
        solicitud.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.ASCII.GetBytes($"api:{clave}")));

        using var respuesta = await http.SendAsync(solicitud, cancelacion);
        if (!respuesta.IsSuccessStatusCode)
            log.LogWarning("Mailgun rechazó el correo: {Estado} {Motivo}", (int)respuesta.StatusCode,
                SinCorreos(await respuesta.Content.ReadAsStringAsync(cancelacion)));
        return respuesta.IsSuccessStatusCode;
    }

    // El motivo ayuda a corregir la configuración, pero el correo del vecino no va al registro (RNF01).
    private static string SinCorreos(string texto) =>
        Correo().Replace(texto.Length > 300 ? texto[..300] : texto, "[correo]");

    [GeneratedRegex(@"[^\s""'<>]+@[^\s""'<>]+")]
    private static partial Regex Correo();

    // Acepta la variable vacía, sin https:// o con /v3 al final, como la muestra el panel de Mailgun.
    private string UrlBase()
    {
        var valor = configuracion["Mailgun:UrlBase"]?.Trim().TrimEnd('/');
        if (string.IsNullOrEmpty(valor))
            return "https://api.mailgun.net";
        if (valor.EndsWith("/v3", StringComparison.OrdinalIgnoreCase))
            valor = valor[..^3];
        return valor.Contains("://", StringComparison.Ordinal) ? valor : $"https://{valor}";
    }
}
