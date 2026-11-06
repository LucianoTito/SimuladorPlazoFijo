namespace SimuladorPlazoFijo.Core.Analisis;


/// <summary>
/// Analítica descriptiva: resume lo que ocurrió con las tasas ("que paso?")
/// </summary>
public static class AnalisisDescriptivo
{

    /// <summary>
    /// Calcula el promedio de las TNA históricas de un banco.
    /// </summary>
    /// <param name="tasas">TNA ya validadas, en porcentaje.</param>
    /// <returns>El promedio, en porcentaje, sin redondear.</returns>
    /// <exception cref="ArgumentNullException">Si <paramref name="tasas"/> es null.</exception>
    /// <exception cref="ArgumentException">Si <paramref name="tasas"/> está vacía.</exception>
    public static decimal CalcularPromedio(IReadOnlyList<decimal>tasas)
    {
        ArgumentNullException.ThrowIfNull(tasas);

        if(tasas.Count == 0)
        {
            throw new ArgumentException("Se necesita al menos una tasa para calcular el promedio.", nameof(tasas));
        }

        return tasas.Average(); 
    }

}