namespace SimuladorPlazoFijo.Core.Modelos;

/// <summary>
/// Sentido en que evolucionaron las tasas de un banco.
/// </summary>
public enum DireccionTendencia
{
    /// <summary>Las tasas bajaron.</summary>
    Baja,

    /// <summary>Las tasas se mantuvieron prácticamente iguales.</summary>
    Estable,

    /// <summary>Las tasas subieron.</summary>
    Suba
}