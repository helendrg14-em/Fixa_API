namespace Fixa.Api.Seguridad;

public static class CabecerasSeguridad
{
    public static IApplicationBuilder UseCabecerasSeguridad(this IApplicationBuilder app) =>
        app.Use(async (contexto, siguiente) =>
        {
            var cabeceras = contexto.Response.Headers;
            cabeceras.XContentTypeOptions = "nosniff";
            cabeceras.XFrameOptions = "DENY";
            cabeceras["Referrer-Policy"] = "no-referrer";
            var esPaginaDePruebas = contexto.Request.Path.StartsWithSegments("/scalar")
                                    || contexto.Request.Path.StartsWithSegments("/swagger");
            if (!esPaginaDePruebas)
                cabeceras.ContentSecurityPolicy = "default-src 'none'; frame-ancestors 'none'";
            await siguiente();
        });
}
