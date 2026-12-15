namespace Fixa.Api.Seguridad;

public static class CorsFixa
{
    private static readonly string[] MetodosApi = ["GET", "POST", "PUT", "PATCH", "DELETE"];

    public static IServiceCollection AddCorsFixa(this IServiceCollection servicios, IConfiguration configuracion)
    {
        var origenes = configuracion.GetSection("Cors:Origenes").Get<string[]>() ?? [];
        var metodos = configuracion.GetSection("Cors:Metodos").Get<string[]>() ?? MetodosApi;
        if (metodos.Length != MetodosApi.Length || !MetodosApi.All(m => metodos.Contains(m, StringComparer.Ordinal)))
            throw new InvalidOperationException("Cors:Metodos debe contener GET, POST, PUT, PATCH y DELETE.");
        if (origenes.Any(o => !EsOrigen(o)))
            throw new InvalidOperationException("Cors:Origenes debe contener orígenes HTTP o HTTPS explícitos.");

        return servicios.AddCors(cors => cors.AddDefaultPolicy(politica => politica
            .WithOrigins(origenes)
            .WithMethods(metodos)
            .WithHeaders("Authorization", "Content-Type")));
    }

    private static bool EsOrigen(string origen) =>
        Uri.TryCreate(origen, UriKind.Absolute, out var uri)
        && uri.Scheme is "https" or "http"
        && uri.HostNameType is not UriHostNameType.Unknown
        && string.IsNullOrEmpty(uri.UserInfo)
        && string.IsNullOrEmpty(uri.Query) && string.IsNullOrEmpty(uri.Fragment)
        && uri.AbsolutePath == "/";
}
