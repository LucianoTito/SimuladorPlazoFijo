using SimuladorPlazoFijo.Core.Modelos;

namespace SimuladorPlazoFijo.Core.Analisis;

/// <summary>
/// Analítica prescriptiva: recomienda dónde invertir ("¿qué debería hacer?").
/// </summary>
public static class Recomendador
{
    /// <summary>
    /// Elige el banco con la mayor tasa promedio, que es el que más rinde en las tres modalidades.
    /// </summary>
    /// <param name="resultados">Resultados del análisis de cada banco.</param>
    /// <returns>El banco recomendado. Si hay empate, el primero de la lista.</returns>
    /// <exception cref="ArgumentNullException">Si <paramref name="resultados"/> es null.</exception>
    /// <exception cref="ArgumentException">Si no hay resultados.</exception>
    public static ResultadoBanco ElegirMejorBanco(IReadOnlyList<ResultadoBanco> resultados)
    {
        ArgumentNullException.ThrowIfNull(resultados);

        if (resultados.Count == 0)
        {
            throw new ArgumentException("Se necesita al menos un banco para hacer la recomendación.", nameof(resultados));
        }

        return resultados.MaxBy(resultado => resultado.TasaPromedio)!;
    }

}

    
