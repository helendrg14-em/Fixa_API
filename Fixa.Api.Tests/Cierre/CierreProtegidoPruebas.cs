using System.Net.Http.Headers;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Tests.Infraestructura;

namespace Fixa.Api.Tests.Cierre;

public sealed class CierreProtegidoPruebas(EntornoPruebas entorno) : PruebaApi(entorno)
{
    [Fact]
    public async Task Supervisor_no_puede_aprobar_una_intervencion_sin_evidencia()
    {
        var caso = await CasoEnAsync(EstadoCaso.PendienteValidacion);
        var intervencion = await IntervencionPendienteAsync(caso);
        var antes = await Entorno.EscalarAsync<long>("SELECT count(*) FROM eventos_historial WHERE caso_id = $1", caso);
        var url = await Entorno.EscalarAsync<string>("SELECT url FROM evidencias WHERE intervencion_id = $1", intervencion);
        using var supervisor = await ComoAsync(Usuarios.SupervisorVialidad);
        await Entorno.EjecutarAsync("DELETE FROM evidencias WHERE intervencion_id = $1", intervencion);

        try
        {
            var respuesta = await supervisor.PostAsJsonAsync(
                $"/api/v1/panel/casos/intervenciones/{intervencion}/validacion", new { aprobar = true });

            Assert.Equal(HttpStatusCode.UnprocessableEntity, respuesta.StatusCode);
            Assert.Equal("pendiente_validacion", await EstadoAsync(caso));
            Assert.Equal("pendiente", await Entorno.EscalarAsync<string>("SELECT estado_validacion FROM intervenciones WHERE id = $1", intervencion));
            Assert.Equal(antes, await Entorno.EscalarAsync<long>("SELECT count(*) FROM eventos_historial WHERE caso_id = $1", caso));
        }
        finally
        {
            await Entorno.EjecutarAsync("INSERT INTO evidencias (intervencion_id, tipo, url) VALUES ($1, 'fotografia', $2)", intervencion, url!);
        }
    }

    [Fact]
    public async Task Funcionario_ascendido_no_valida_su_propia_intervencion_anterior()
    {
        var correo = $"ascendido.{Guid.NewGuid():N}@pruebas.fixa";
        var tecnicoId = await Entorno.CrearUsuarioAsync(correo, Roles.Tecnico, unidad: null, cuadrilla: 1);
        var caso = await CasoEnAsync(EstadoCaso.EnAtencion);
        using var tecnico = await ComoAsync(correo);
        var registrada = await tecnico.PostAsync($"/api/v1/panel/ordenes/{caso}/intervenciones", Multipart(new()
        {
            ["trabajoRealizado"] = "Se reparó el bache.",
            ["tipoEvidencia"] = "fotografia",
        }, FotoJpg));
        Assert.Equal(HttpStatusCode.NoContent, registrada.StatusCode);
        var intervencion = await IntervencionPendienteAsync(caso);
        var antes = await Entorno.EscalarAsync<long>("SELECT count(*) FROM eventos_historial WHERE caso_id = $1", caso);
        await Entorno.EjecutarAsync("UPDATE usuarios SET rol = 'supervisor', unidad_id = 1, cuadrilla_id = NULL WHERE id = $1", tecnicoId);

        using var nuevo = Anonimo();
        var login = await nuevo.PostAsJsonAsync("/api/v1/panel/auth/login",
            new { correo, password = EntornoPruebas.Password });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        nuevo.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
            (await login.Content.ReadFromJsonAsync<RespuestaLogin>())!.Token);
        var ruta = $"/api/v1/panel/casos/intervenciones/{intervencion}/validacion";

        Assert.Equal(HttpStatusCode.Forbidden, (await nuevo.PostAsJsonAsync(ruta, new { aprobar = true })).StatusCode);
        Assert.Equal("pendiente_validacion", await EstadoAsync(caso));
        Assert.Equal(antes, await Entorno.EscalarAsync<long>("SELECT count(*) FROM eventos_historial WHERE caso_id = $1", caso));

        using var otro = await ComoAsync(Usuarios.SupervisorVialidad);
        Assert.Equal(HttpStatusCode.NoContent, (await otro.PostAsJsonAsync(ruta, new { aprobar = true })).StatusCode);
        Assert.Equal("cerrada", await EstadoAsync(caso));
    }
}
