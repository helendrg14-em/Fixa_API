namespace Fixa.Api.Servicios.Reportes.Categorias;

public class CreadorResiduos : CreadorCategoria
{
    protected override IDefinicionCategoria CrearDefinicion() => new DefinicionResiduos();
}