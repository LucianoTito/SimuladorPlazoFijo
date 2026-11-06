using SimuladorPlazoFijo.Core.Modelos;

namespace SimuladorPlazoFijo.Core.Analisis;

/// <summary>
/// Analítica diagnóstica: muestra cómo evolucionaron las tasas ("¿por qué pasó?").
/// </summary>
public static class  AnalisisDiagnostico
{
    public const decimal UmbralEstabilidad = 1m;


    /// <summary>
    /// Calcula la variación entre la primera y la última tasa del período.
    /// </summary>
    /// <param name="tasas">TNA ya validadas, en porcentaje, del año más antiguo al más reciente.</param>
    /// <returns>Última tasa menos la primera, en puntos porcentuales. Negativo significa que bajó.</returns>
    /// <exception cref="ArgumentNullException">Si <paramref name="tasas"/> es null.</exception>
    /// <exception cref="ArgumentException">Si hay menos de dos tasas.</exception>
    public static decimal CalcularTendencia(IReadOnlyList<decimal> tasas)
    {
        ArgumentNullException.ThrowIfNull(tasas);

        if(tasas.Count < 2)
        {
            throw new ArgumentException("Se necesitan al menos dos tasas para calcular la tendencia.", nameof(tasas));
        }

        return tasas[^1] - tasas[0];
    }

    /// <summary>
    /// Clasifica una variación de tasas como baja, estable o suba.
    /// </summary>
    /// <param name="tendencia">Variación en puntos porcentuales (resultado de <see cref="CalcularTendencia"/>).</param>
    /// <returns>La dirección de la tendencia.</returns>
    public static DireccionTendencia ClasificarTendencia(decimal tendencia) => tendencia switch
    {
        <= -UmbralEstabilidad => DireccionTendencia.Baja,
        >= UmbralEstabilidad => DireccionTendencia.Suba,
        _ => DireccionTendencia.Estable
    };
}