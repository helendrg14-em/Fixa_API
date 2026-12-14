using Fixa.Api.Configuracion;
using Fixa.Api.Seguridad;
using Npgsql;

namespace Fixa.Api.Tests.Infraestructura;

public sealed class EntornoPruebas : IAsyncLifetime
{
    public const string Password = "Prueba-12345";

    private readonly NpgsqlConnectionStringBuilder servidor;
    private readonly Dictionary<string, string> tokens = [];
    private bool baseCreada;

    public EntornoPruebas()
    {
        var conexion = Environment.GetEnvironmentVariable("FIXA_PRUEBAS_DB");
        if (string.IsNullOrWhiteSpace(conexion))
            throw new InvalidOperationException("Define FIXA_PRUEBAS_DB con una instancia descartable de PostgreSQL/PostGIS; no uses producción.");
        servidor = new NpgsqlConnectionStringBuilder(conexion);
        BaseDatos = $"fixa_pruebas_{Guid.NewGuid():N}"[..21];
    }

    public string BaseDatos { get; }

    public string Conexion => new NpgsqlConnectionStringBuilder(servidor.ConnectionString) { Database = BaseDatos }.ConnectionString;

    public FabricaApi Api { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await EjecutarEnServidorAsync($"CREATE DATABASE {BaseDatos}");
        baseCreada = true;
        await EjecutarAsync(await LeerAsync("schema.sql"));
        await EjecutarAsync(await LeerAsync("datos_base.sql"));
        await CrearUsuariosAsync();
        Api = new FabricaApi(Conexion);
    }

    public async Task DisposeAsync()
    {
        try
        {
            if (Api is not null)
                await Api.DisposeAsync();
        }
        finally
        {
            if (baseCreada)
            {
                NpgsqlConnection.ClearAllPools();
                await EjecutarEnServidorAsync($"DROP DATABASE IF EXISTS {BaseDatos} WITH (FORCE)");
                baseCreada = false;
            }
        }
    }

    public async Task<string> TokenAsync(string correo)
    {
        if (tokens.TryGetValue(correo, out var token))
            return token;
        using var cliente = Api.CreateClient();
        var respuesta = await cliente.PostAsJsonAsync("/api/v1/panel/auth/login", new { correo, password = Password });
        respuesta.EnsureSuccessStatusCode();
        token = (await respuesta.Content.ReadFromJsonAsync<RespuestaLogin>())!.Token;
        return tokens[correo] = token;
    }

    public async Task<T?> EscalarAsync<T>(string sql, params object[] valores)
    {
        await using var conexion = new NpgsqlConnection(Conexion);
        await conexion.OpenAsync();
        await using var comando = Comando(conexion, sql, valores);
        var resultado = await comando.ExecuteScalarAsync();
        return resultado is null or DBNull ? default : (T)resultado;
    }

    public async Task EjecutarAsync(string sql, params object[] valores)
    {
        await using var conexion = new NpgsqlConnection(Conexion);
        await conexion.OpenAsync();
        await using var comando = Comando(conexion, sql, valores);
        await comando.ExecuteNonQueryAsync();
    }

    public async Task<long> CrearUsuarioAsync(string correo, string rol, long? unidad, long? cuadrilla, bool activo = true) =>
        await EscalarAsync<long>(
            """
            INSERT INTO usuarios (rol, nombres, apellidos, correo, password_hash, activo, debe_registrar_password, unidad_id, cuadrilla_id)
            VALUES ($1, 'Prueba', $2, $3, $4, $5, false, $6, $7) RETURNING id
            """,
            rol, rol, correo, VerificadorClave.Hash(Password, new SeguridadOptions().CostoBcrypt), activo, (object?)unidad ?? DBNull.Value, (object?)cuadrilla ?? DBNull.Value);

    private async Task CrearUsuariosAsync()
    {
        await CrearUsuarioAsync(Usuarios.SupervisorVialidad, "supervisor", unidad: 1, cuadrilla: null);
        await CrearUsuarioAsync(Usuarios.SupervisorAlumbrado, "supervisor", unidad: 2, cuadrilla: null);
        await CrearUsuarioAsync(Usuarios.TecnicoCuadrillaA, "tecnico", unidad: 1, cuadrilla: 1);
        await CrearUsuarioAsync(Usuarios.TecnicoCuadrillaB, "tecnico", unidad: 1, cuadrilla: 2);
        await CrearUsuarioAsync(Usuarios.Administrador, "administrador", unidad: null, cuadrilla: null);
    }

    private static NpgsqlCommand Comando(NpgsqlConnection conexion, string sql, object[] valores)
    {
        var comando = new NpgsqlCommand(sql, conexion);
        foreach (var valor in valores)
            comando.Parameters.Add(new NpgsqlParameter { Value = valor });
        return comando;
    }

    private async Task EjecutarEnServidorAsync(string sql)
    {
        var conexion = new NpgsqlConnectionStringBuilder(servidor.ConnectionString) { Database = "postgres", Pooling = false };
        await using var conectado = new NpgsqlConnection(conexion.ConnectionString);
        await conectado.OpenAsync();
        await using var comando = new NpgsqlCommand(sql, conectado);
        await comando.ExecuteNonQueryAsync();
    }

    private static Task<string> LeerAsync(string archivo) =>
        File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Datos", archivo));

    private sealed record RespuestaLogin(string Token);
}
