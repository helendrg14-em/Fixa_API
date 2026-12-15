using Fixa.Api.Configuracion;
using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Seguridad;
using Fixa.Api.Servicios;
using Fixa.Api.Servicios.Auth;
using Fixa.Api.Servicios.Casos;
using Fixa.Api.Servicios.Cuadrillas;
using Fixa.Api.Servicios.Indicadores;
using Fixa.Api.Servicios.Fotos;
using Fixa.Api.Servicios.Reportes;
using Fixa.Api.Servicios.Notificaciones;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(kestrel => kestrel.Limits.MaxRequestBodySize = 10 * 1024 * 1024);

builder.Services.AddDbContextPool<FixaDbContext>(opciones => opciones
    .UseNpgsql(builder.Configuration.GetConnectionString("Fixa"), npgsql => npgsql.UseNetTopologySuite())
    // Es lo buscado: lo que depende de un reporte o caso eliminado también se oculta.
    .ConfigureWarnings(avisos => avisos.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning))
    .AddInterceptors(new ZonaHorariaBolivia()));

JwtOptions.Registrar(builder.Services, builder.Configuration);
SeguridadOptions.Registrar(builder.Services, builder.Configuration);
builder.Services.AddSingleton<VerificadorClave>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.MapInboundClaims = true;
        opciones.TokenValidationParameters = ServicioAutenticacion.Instancia.ParametrosValidacion();
        opciones.Events = new JwtBearerEvents
        {
            OnTokenValidated = async contexto =>
            {
                var autenticacion = ServicioAutenticacion.Instancia;
                if (!autenticacion.TryIdUsuario(contexto.Principal, out var id))
                {
                    contexto.Fail("Identidad del token no válida.");
                    return;
                }

                var db = contexto.HttpContext.RequestServices.GetRequiredService<FixaDbContext>();
                var usuario = await db.Usuarios.AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == id, contexto.HttpContext.RequestAborted);
                if (usuario is null || !autenticacion.PuedeEntrar(usuario))
                {
                    contexto.Fail("Cuenta sin acceso.");
                    return;
                }
                if (!autenticacion.RolVigente(contexto.Principal!, usuario))
                    contexto.Fail("El rol del token ya no es válido.");
            },
        };
    });

builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

builder.Services.AddCorsFixa(builder.Configuration);
PaginacionOptions.Registrar(builder.Services, builder.Configuration);
ReglasOptions.Registrar(builder.Services, builder.Configuration);
CuadrillasOptions.Registrar(builder.Services, builder.Configuration);
builder.Services.AddSingleton<ValidadorFoto>();

builder.Services.AddServiciosExternos();
builder.Services.AddScoped<PlazoAtencion>();
builder.Services.AddScoped<GestorCasos>();
builder.Services.AddScoped<ConsultaDuplicados>();
builder.Services.AddScoped<ConsultaCasosCercanos>();
builder.Services.AddScoped<GestorCuadrillas>();
builder.Services.AddScoped<ControlVencimientos>();
builder.Services.AddScoped<ConsultaIndicadores>();
builder.Services.AddScoped<GestorPlantillas>();
builder.Services.AddHostedService<VigilanteVencimientos>();
builder.Services.AddLimitesDePeticiones(builder.Configuration);
builder.Services.AddProxyDeConfianza(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorErrores>();
ValidacionEnEspanol.AddControllersEnEspanol(builder.Services);
builder.Services.AddOpenApi(openApi =>
{
    openApi.AddDocumentTransformer<TokenEnOpenApi>();
    openApi.AddOperationTransformer<TokenEnOpenApi>();
});

var app = builder.Build();

// Valida la configuración antes de que la API aplique migraciones.
var jwt = app.Services.GetRequiredService<IOptions<JwtOptions>>().Value;
var verificador = app.Services.GetRequiredService<VerificadorClave>();
_ = app.Services.GetRequiredService<IOptions<PaginacionOptions>>().Value;
_ = app.Services.GetRequiredService<IOptions<LimitesOptions>>().Value;
_ = app.Services.GetRequiredService<IOptions<ReglasOptions>>().Value;
_ = app.Services.GetRequiredService<IOptions<CuadrillasOptions>>().Value;
ServicioAutenticacion.Instancia.Configurar(app.Configuration["Jwt:Clave"], jwt, verificador);
verificador.PrepararRellenos();

using (var alcance = app.Services.CreateScope())
    alcance.ServiceProvider.GetRequiredService<FixaDbContext>().Database.Migrate();

app.UseProxyDeConfianza();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCabecerasSeguridad();

app.MapOpenApi().AllowAnonymous();
app.UseSwaggerUI(swagger =>
{
    swagger.SwaggerEndpoint("/openapi/v1.json", "FIXA API v1");
    swagger.DocumentTitle = "FIXA API";
});
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription().AllowAnonymous();

if (app.Environment.IsDevelopment())
    app.MapScalarApiReference().AllowAnonymous();
else
    app.UseHsts();

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapGet("/salud", async (FixaDbContext db, CancellationToken cancelacion) =>
    await db.Database.CanConnectAsync(cancelacion) ? Results.Ok(new EstadoSalud("ok")) : Results.StatusCode(StatusCodes.Status503ServiceUnavailable))
    .AllowAnonymous().ExcludeFromDescription();

app.MapControllers();

app.Run();

public partial class Program;
