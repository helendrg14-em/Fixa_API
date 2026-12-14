using Fixa.Api.Servicios.Fotos;
using Fixa.Api.Servicios.Notificaciones;

namespace Fixa.Api.Servicios;

public static class ServiciosExternos
{
    public static IServiceCollection AddServiciosExternos(this IServiceCollection servicios)
    {
        servicios.AddSingleton<IAlmacenFotos, CloudinaryAdapter>();
        servicios.AddSingleton<CargaFotos>();
        servicios.AddSingleton<ICanalNotificacion, FirebaseAdapter>();
        servicios.AddHttpClient<ICanalNotificacion, MailgunAdapter>(http => http.Timeout = TimeSpan.FromSeconds(10));
        servicios.AddScoped<ServicioNotificaciones>();
        return servicios;
    }
}
