using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Fixa.Api.Seguridad;

/// <summary>Interpreta las coordenadas de los formularios sin depender de la cultura del servidor.</summary>
public sealed class CoordenadaModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext contexto)
    {
        var valor = contexto.ValueProvider.GetValue(contexto.ModelName);
        if (valor == ValueProviderResult.None)
            return Task.CompletedTask;

        contexto.ModelState.SetModelValue(contexto.ModelName, valor);
        if (valor.Values.Count != 1)
        {
            contexto.ModelState.TryAddModelError(contexto.ModelName, "Envía una sola coordenada por campo.");
            return Task.CompletedTask;
        }

        var texto = valor.FirstValue;
        if (string.IsNullOrWhiteSpace(texto))
        {
            contexto.Result = ModelBindingResult.Success(null);
            return Task.CompletedTask;
        }

        // El punto es el separador canónico de la API; se conserva la coma decimal de entradas locales.
        // No se interpretan separadores de miles, porque alterarían silenciosamente la ubicación.
        if (!texto.Contains('.') && texto.Count(caracter => caracter == ',') == 1)
            texto = texto.Replace(',', '.');

        if (double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out var coordenada))
            contexto.Result = ModelBindingResult.Success(coordenada);
        else
            contexto.ModelState.TryAddModelError(contexto.ModelName, "La coordenada debe ser un número decimal sin separadores de miles.");

        return Task.CompletedTask;
    }
}

// Conserva la fuente del contrato HTTP en ApiExplorer: las coordenadas son campos del formulario.
[AttributeUsage(AttributeTargets.Property)]
public sealed class CoordenadaFormularioAttribute : ModelBinderAttribute
{
    public CoordenadaFormularioAttribute() : base(typeof(CoordenadaModelBinder))
    {
        BindingSource = Microsoft.AspNetCore.Mvc.ModelBinding.BindingSource.Form;
    }
}
