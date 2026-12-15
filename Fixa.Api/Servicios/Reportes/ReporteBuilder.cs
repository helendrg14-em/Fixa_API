using Fixa.Api.Datos;
using Fixa.Api.Modelos;
using Fixa.Api.Modelos.Entidades;
using Fixa.Api.Seguridad;
using Fixa.Api.Servicios.Fotos;
using Fixa.Api.Servicios.Reportes.Categorias;
using Fixa.Api.Servicios.Reportes.Validacion;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using Npgsql;

namespace Fixa.Api.Servicios.Reportes;

public record ReporteRegistrado(string Codigo, string? Clave, bool YaExistia);

public sealed class ReporteBuilder(FixaDbContext db, CargaFotos carga, VerificadorClave claves, ValidadorFoto validador, Categoria categoria, CanalOrigen canal)
{
    private double? latitud, longitud;
    private int? numeroLuminarias;
    private string? tipo, descripcion, direccion, referencia, avisoCobranza, correo, tokenDispositivo, claveIdempotencia, motivoSinFoto;
    private long? funcionarioId;
    private IReadOnlyCollection<IFormFile> fotos = [];

    public ReporteBuilder EnUbicacion(double? lat, double? lon) { latitud = lat; longitud = lon; return this; }
    public ReporteBuilder ConTipo(string? valor) { tipo = valor; return this; }
    public ReporteBuilder ConDescripcion(string? valor) { descripcion = valor?.Trim(); return this; }
    public ReporteBuilder ConDireccion(string? valor, string? referenciaLugar) { direccion = Limpiar(valor); referencia = Limpiar(referenciaLugar); return this; }
    public ReporteBuilder ConLuminarias(int? numero) { numeroLuminarias = numero; return this; }
    public ReporteBuilder ConAvisoCobranza(string? codigo) { avisoCobranza = Limpiar(codigo); return this; }
    public ReporteBuilder ConContacto(string? correoContacto, string? token) { correo = Limpiar(correoContacto)?.ToLowerInvariant(); tokenDispositivo = Limpiar(token); return this; }
    public ReporteBuilder ConFotos(IReadOnlyCollection<IFormFile> archivos) { fotos = archivos; return this; }
    public ReporteBuilder ConClaveIdempotencia(string? clave) { claveIdempotencia = clave; return this; }

    public ReporteBuilder RegistradoPor(long funcionario, string? motivoSinFotos)
    {
        funcionarioId = funcionario;
        motivoSinFoto = Limpiar(motivoSinFotos);
        return this;
    }

    public async Task<ReporteRegistrado> RegistrarAsync(CancellationToken cancelacion)
    {
        Validar();

        if (await BuscarExistenteAsync(cancelacion) is { } existente)
            return existente;

        var punto = new Point(longitud!.Value, latitud!.Value) { SRID = 4326 };
        var distritoId = await db.Distritos.Where(d => d.Limite.Contains(punto)).Select(d => (long?)d.Id).FirstOrDefaultAsync(cancelacion)
            ?? throw new ReglaNegocioException("La ubicación está fuera de los distritos que atiende FIXA.");

        var guardadas = await carga.GuardarAsync(fotos, cancelacion);

        try
        {
            return await GuardarAsync(punto, distritoId, guardadas, cancelacion);
        }
        catch (DbUpdateException error)
        {
            // SaveChanges falló antes del commit: estas fotos no quedaron vinculadas al reporte.
            await carga.DescartarAsync(guardadas);
            db.ChangeTracker.Clear();
            if (error.InnerException is PostgresException
                { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "reportes_clave_idempotencia_unique" })
                return await BuscarExistenteAsync(cancelacion) ?? throw new InvalidOperationException("No se pudo registrar el reporte.", error);
            throw;
        }
    }

    private void Validar()
    {
        CadenasDeValidacion.ParaReporteNuevo().Exigir(new DatosAValidar(
            Reporte: new DatosReporte(latitud, longitud, tipo, descripcion, numeroLuminarias, avisoCobranza),
            Categoria: ValoresBd.DesdeBd<CodigoCategoria>(categoria.Codigo),
            ClaveIdempotencia: claveIdempotencia,
            Direccion: direccion,
            Referencia: referencia,
            CorreoContacto: correo,
            TokenDispositivo: tokenDispositivo));

        var asistido = canal is CanalOrigen.Telefono or CanalOrigen.Presencial;
        validador.Validar(fotos, obligatoria: !asistido);
        if (asistido && funcionarioId is null)
            throw new ReglaNegocioException("El registro por teléfono o en ventanilla lo hace un funcionario.");
        if (asistido && fotos.Count == 0 && (motivoSinFoto is null || motivoSinFoto.Length < 5))
            throw new ReglaNegocioException("Indica por qué el reporte no tiene foto.");
        if (motivoSinFoto is { Length: > 200 })
            throw new ReglaNegocioException("El motivo sin foto no puede pasar de 200 caracteres.");
    }

    private Task<ReporteRegistrado?> BuscarExistenteAsync(CancellationToken cancelacion) =>
        CodigoSeguimiento.YaRegistradoAsync(db, claves, claveIdempotencia, cancelacion);

    private async Task<ReporteRegistrado> GuardarAsync(Point punto, long distritoId, List<FotoGuardada> guardadas, CancellationToken cancelacion)
    {
        await using var transaccion = await db.Database.BeginTransactionAsync(cancelacion);

        var caso = new Caso
        {
            CategoriaId = categoria.Id,
            UnidadId = categoria.UnidadId,
            Estado = EstadoCaso.Recibida.ABd(),
            RequiereVerificacionCampo = guardadas.Count == 0,
        };
        var clave = CodigoSeguimiento.NuevaClave();
        var reporte = new Reporte
        {
            Caso = caso,
            DistritoId = distritoId,
            Codigo = await CodigoSeguimiento.SiguienteAsync(db, cancelacion),
            ClaveHash = claves.HashVecino(clave),
            Descripcion = descripcion!,
            CanalOrigen = canal.ABd(),
            TipoIncidencia = tipo!,
            Ubicacion = punto,
            Direccion = direccion,
            Referencia = referencia,
            NumeroLuminarias = numeroLuminarias,
            CodigoAvisoCobranza = avisoCobranza,
            CorreoContacto = correo,
            TokenDispositivo = tokenDispositivo,
            ClaveIdempotencia = claveIdempotencia!,
            OperadorId = funcionarioId,
            MotivoSinFoto = fotos.Count == 0 ? motivoSinFoto : null,
            FotosReporte = guardadas.Select(f => new FotoReporte { Url = f.Url, PublicId = f.PublicId }).ToList(),
        };
        db.Reportes.Add(reporte);
        db.EventosHistorial.Add(new EventoHistorial
        {
            Caso = caso,
            Tipo = TipoEvento.Registro.ABd(),
            EstadoNuevo = EstadoCaso.Recibida.ABd(),
            Detalle = $"Reporte {reporte.Codigo} registrado por {canal.ABd()}.",
            UsuarioId = funcionarioId,
        });

        await db.SaveChangesAsync(cancelacion);
        await transaccion.CommitAsync(cancelacion);
        return new ReporteRegistrado(reporte.Codigo, clave, YaExistia: false);
    }

    private static string? Limpiar(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
