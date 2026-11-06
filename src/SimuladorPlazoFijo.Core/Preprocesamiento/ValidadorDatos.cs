using System.Globalization;

namespace SimuladorPlazoFijo.Core.Preprocesamiento;

/// <summary>
/// Etapa de pre-procesamiento del cicllo de vida del dato:
/// limpia, normaliza y valida lo que ingresa el usuario (calidad de datos).
/// </summary>
/// 
public static class ValidadorDatos
{
    /// <summary>
    /// TNA máxima aceptada, en porcentaje. Evita errores de tipeo (ej. 1200 en vez de 120).
    /// </summary>
    /// 
    public const decimal TasaMaxima = 500m;

    /// <summary>
    /// Intenta convertir el texto ingresado en una TNA válida.
    /// Acepta "120", "120%", "120,0" y "120,0%". 
    /// </summary>


    public static bool TryParseTasa(string? entrada, out decimal tasa, out string error)
    {
        tasa = 0m;
        error = string.Empty;

        //1. Completitud: no puede ser nulo ni vacío
        if (string.IsNullOrWhiteSpace(entrada))
        {
            error = "La tasa no puede ser nula ni vacía.";
            return false;
        }

        //2. Normalización: quitar espacios y el símbolo de porcentaje
        string normalizada = entrada.Trim().TrimEnd('%').Trim().Replace(',', '.');

        //3. Validez: tiene que ser un número
        if (!decimal.TryParse(normalizada,
            NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture,
            out decimal valor))

        {
            error = $"La tasa '{entrada}' no es un número válido.";
            return false;

        }

        //4. Exactitud: tiene que estar en el rango aceptable
        if (valor <= 0m || valor > TasaMaxima)
        {
            error = $"La tasa '{entrada}' debe ser mayor a 0 y menor o igual a {TasaMaxima}%.";
            return false;
        }

        tasa = valor;
        return true;
    } 
}
