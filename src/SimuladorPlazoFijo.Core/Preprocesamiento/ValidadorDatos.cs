using System.Globalization;
using System.Text.RegularExpressions;

namespace SimuladorPlazoFijo.Core.Preprocesamiento;

/// <summary>
/// Etapa de pre-procesamiento del ciclo de vida del dato:
/// limpia, normaliza y valida lo que ingresa el usuario (calidad de datos).
/// </summary>
public static partial class ValidadorDatos
{
    /// <summary>
    /// TNA máxima aceptada, en porcentaje. Evita errores de tipeo (ej. 1200 en vez de 120).
    /// </summary>

    public const decimal TasaMaxima = 500m;
    /// <summary>
    /// Capital máximo aceptado, en pesos. Evita errores de tipeo (ej. 1200000 en vez de 12000).

    /// </summary>
    public const decimal CapitalMaximo = 100_000_000_000m;
    /// <summary>
    /// Intenta convertir el texto ingresado en una TNA válida.
    /// Acepta "120", "120%", "120,5" y "120.5".
    /// </summary>
    /// <param name="entrada">Texto tal cual lo escribió el usuario.</param>
    /// <param name="tasa">La tasa normalizada, si la entrada es válida; 0 si no.</param>
    /// <param name="error">Mensaje para el usuario si la entrada no es válida; vacío si lo es.</param>
    /// <returns><c>true</c> si la entrada es una tasa válida.</returns>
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

    /// <summary>
    /// Intenta convertir el texto ingresado en un capital válido, en formato argentino.
    /// Acepta "850000", "850.000", "$ 850.000" y "850.000,50".
    /// </summary>
    /// <param name="entrada">Texto tal cual lo escribió el usuario.</param>
    /// <param name="capital">El capital normalizado, si la entrada es válida; 0 si no.</param>
    /// <param name="error">Mensaje para el usuario si la entrada no es válida; vacío si lo es.</param>
    /// <returns><c>true</c> si la entrada es un capital válido.</returns>

    public static bool TryParseCapital(string? entrada, out decimal capital, out string error)
    {
        capital = 0m;
        error = string.Empty;

        //1.Completitud: no puede estar vacío
        if (string.IsNullOrWhiteSpace(entrada))
        {
            error = "El capital no puede estar vacío.";
            return false;
        }

        //2. Normalización: quitar el símbolo de pesos y los espacios
        string normalizada = entrada.Replace("$", "").Replace(" ", "");

        //3a. Exactitud: tiene que ser un número no negativo
        if (normalizada.StartsWith('-'))
        {
            error = $"El capital '{entrada}' debe ser mayor a 0.";
            return false;
        }

        //3b. Validez: el formato tiene que ser inequívoco
        if (!FormatoCapital().IsMatch(normalizada))
        {
            error = $"\"{entrada}\" no tiene un formato válido. Ejemplos: 850000, 850.000 o 850.000,50.";
            return false;
        }

        //Pasar a formato invariante: sin puntos de miles y con punto decimal
        string invariante = normalizada.Replace(".", "").Replace(',', '.');

        if (!decimal.TryParse(invariante, NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out decimal valor))
        {
            error = $"\"{entrada}\" es un número demasiado grande.";
            return false;
        }

        //4. Exactitud: tiene que estar en el rango aceptable
        if (valor <= 0m || valor > CapitalMaximo)
        {
            error = $"El capital '{entrada}' debe ser mayor a 0 y menor o igual a {CapitalMaximo:N0}.";
            return false;
        }

        capital = valor;
        return true;

    }
    /// <summary>
    /// Formato argentino de montos: miles con punto (opcional) y hasta 2 decimales con coma.
    /// </summary>
    [GeneratedRegex(@"^([0-9]{1,3}(\.[0-9]{3})+|[0-9]+)(,[0-9]{1,2})?$")]
    private static partial Regex FormatoCapital();
}
