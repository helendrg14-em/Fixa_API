namespace Fixa.Api.Tests.Infraestructura;

[CollectionDefinition(Nombre)]
public sealed class ColeccionApi : ICollectionFixture<EntornoPruebas>
{
    public const string Nombre = "api";
}
