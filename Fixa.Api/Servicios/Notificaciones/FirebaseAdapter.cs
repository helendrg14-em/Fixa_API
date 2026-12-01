using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Fixa.Api.Modelos;
using Google.Apis.Auth.OAuth2;

namespace Fixa.Api.Servicios.Notificaciones;

public sealed class FirebaseAdapter(IConfiguration configuracion, ILogger<FirebaseAdapter> log) : ICanalNotificacion
{
    private readonly Lazy<FirebaseMessaging?> mensajeria = new(() =>
    {
        var credenciales = configuracion["Firebase:CredencialesJson"];
        if (string.IsNullOrWhiteSpace(credenciales))
            return null;
        var app = FirebaseApp.DefaultInstance ?? FirebaseApp.Create(new AppOptions
        {
            Credential = CredentialFactory.FromJson<ServiceAccountCredential>(credenciales).ToGoogleCredential(),
        });
        return FirebaseMessaging.GetMessaging(app);
    });

    public CanalNotificacion Canal => CanalNotificacion.Push;

    public async Task<bool> EnviarAsync(string destino, Aviso aviso, CancellationToken cancelacion)
    {
        if (mensajeria.Value is null)
        {
            log.LogWarning("Firebase no está configurado; el aviso push no se envió.");
            return false;
        }
        try
        {
#pragma warning disable CS0618
            await mensajeria.Value.SendAsync(new Message
            {
                Token = destino,
#pragma warning restore CS0618
                Data = new Dictionary<string, string> { ["titulo"] = aviso.Titulo, ["cuerpo"] = aviso.Mensaje },
                Android = new AndroidConfig { Priority = Priority.High },
            }, cancelacion);
            return true;
        }
        catch (FirebaseMessagingException error)
        {
            log.LogWarning("Firebase rechazó el aviso push: {Codigo}", error.MessagingErrorCode);
            return false;
        }
    }
}
