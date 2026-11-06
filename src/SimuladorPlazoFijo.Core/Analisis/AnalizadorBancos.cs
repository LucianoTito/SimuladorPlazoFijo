using SimuladorPlazoFijo.Core.Modelos;

namespace SimuladorPlazoFijo.Core.Analisis;

/// <summary>
/// Aplica las etapas de análisis (descriptiva, diagnóstica y predictiva)
/// a los datos de cada banco.
/// </summary>

public static class AnalizadorBancos
{
    /// <summary>
    /// Analiza un banco: calcula su tasa promedio, su tendencia y los rendimientos proyectados.
    /// </summary>
    /// <param name="banco">Datos del banco, ya validados.</param>
    /// <param name="capital">Capital a invertir, en pesos.</param>
    /// <returns>El resultado del análisis del banco.</returns>
    /// <exception cref="ArgumentNullException">Si <paramref name="banco"/> es null.</exception>

    public static ResultadoBanco Analizar (DatosBanco banco, decimal capital)
    {
        ArgumentNullException.ThrowIfNull(banco);

        decimal  promedio = AnalisisDescriptivo.CalcularPromedio(banco.TasasAnuales);
        decimal tendencia = AnalisisDiagnostico.CalcularTendencia(banco.TasasAnuales);
        Rendimientos rendimientos = CalculadoraRendimientos.CalcularRendimientos(capital, promedio);

        return new ResultadoBanco(
            banco.Nombre,
            promedio,
            tendencia,
            rendimientos
        );
    }


    /// <summary>
    /// Analiza todos los bancos con el mismo capital.
    /// </summary>
    /// <param name="bancos">Datos de los bancos, ya validados.</param>
    /// <param name="capital">Capital a invertir, en pesos.</param>
    /// <returns>Un resultado por banco, en el mismo orden en que se recibieron.</returns>
    /// <exception cref="ArgumentNullException">Si <paramref name="bancos"/> es null.</exception>
    public static IReadOnlyList<ResultadoBanco> AnalizarTodos(IEnumerable<DatosBanco> bancos, decimal capital)
    {
        ArgumentNullException.ThrowIfNull(bancos);

        return bancos.Select(banco => Analizar(banco, capital)).ToList();
        
    }
}