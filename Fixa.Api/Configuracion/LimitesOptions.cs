namespace Fixa.Api.Configuracion;

public sealed class LimitePeticionOptions
{
    public int Permitidas { get; set; }
    public int VentanaMinutos { get; set; }
}

public sealed class LimitesOptions
{
    public LimitePeticionOptions Login { get; set; } = new() { Permitidas = 5, VentanaMinutos = 1 };
    public LimitePeticionOptions Consulta { get; set; } = new() { Permitidas = 30, VentanaMinutos = 1 };
    public LimitePeticionOptions Mapa { get; set; } = new() { Permitidas = 60, VentanaMinutos = 1 };
    public LimitePeticionOptions Registro { get; set; } = new() { Permitidas = 10, VentanaMinutos = 10 };
    public LimitePeticionOptions Panel { get; set; } = new() { Permitidas = 10, VentanaMinutos = 10 };

    public bool EsValida() =>
        Seguro(Login, 5, 1) && Seguro(Consulta, 30, 1) && Seguro(Mapa, 60, 1)
        && Seguro(Registro, 10, 10) && Seguro(Panel, 10, 10);

    private static bool Seguro(LimitePeticionOptions? limite, int maximo, int ventanaMinima) =>
        limite is not null && limite.Permitidas >= 1 && limite.Permitidas <= maximo
        && limite.VentanaMinutos >= ventanaMinima && limite.VentanaMinutos <= 60;
}
