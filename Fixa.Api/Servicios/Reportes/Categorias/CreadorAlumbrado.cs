namespace Fixa.Api.Servicios.Reportes.Categorias;

public class CreadorAlumbrado : CreadorCategoria
{
    protected override IDefinicionCategoria CrearDefinicion() => new DefinicionAlumbrado();
}