namespace Fixa.Api.Servicios.Reportes.Categorias;

public class CreadorBache : CreadorCategoria
{
    protected override IDefinicionCategoria CrearDefinicion() => new DefinicionBache();
}