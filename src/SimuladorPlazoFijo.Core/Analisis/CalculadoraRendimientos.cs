using SimuladorPlazoFijo.Core.Modelos;

namespace SimuladorPlazoFijo.Core.Analisis;

/// <summary>
/// Analítica predictiva: proyecta la ganancia de un plazo fijo a un año,
/// usando la tasa promedio histórica como estimación de la tasa futura.
/// </summary>
public static class CalculadoraRendimientos
{
    /// <summary>Cantidad de renovaciones en un año con plazo fijo anual.</summary>
    public const int PeriodosAnual = 1;

    /// <summary>Cantidad de renovaciones en un año con plazo fijo trimestral.</summary>
    public const int PeriodosTrimestral = 4;

    /// <summary>Cantidad de renovaciones en un año con plazo fijo mensual.</summary>
    public const int PeriodosMensual = 12;


    /// <summary>
    /// Calcula la ganancia de un año renovando el plazo fijo <paramref name="periodosPorAnio"/> veces
    /// y reinvirtiendo en cada renovación el capital más el interés obtenido (interés compuesto).
    /// </summary>
    /// <param name="capital">Capital inicial, en pesos.</param>
    /// <param name="tasaAnual">TNA en porcentaje (80 = 80%).</param>
    /// <param name="periodosPorAnio">Renovaciones en el año: 1 (anual), 4 (trimestral) o 12 (mensual).</param>
    /// <returns>La ganancia obtenida, sin incluir el capital invertido.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Si algún valor es menor o igual a cero.</exception>
    public static decimal CalcularRendimiento(decimal capital, decimal tasaAnual, int periodosPorAnio)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capital);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tasaAnual);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(periodosPorAnio);


        //La TNA se reparte en partes iguales entre los periodos del año
        decimal tasaPorPeriodo = tasaAnual / 100m / periodosPorAnio;

        //En cada renovacion se suma el interes del periodo y se reinvierte todo
        decimal montoAcumulado = capital;
        for (int periodo = 0; periodo < periodosPorAnio; periodo++)
        {
            montoAcumulado += montoAcumulado * tasaPorPeriodo;
        }

        //El rendimiento es la ganancia. Lo acumulado menos lo invertido.
        return montoAcumulado - capital;
    }

    /// <summary>
    /// Calcula la ganancia de un año en las tres modalidades: anual, trimestral y mensual.
    /// </summary>
    /// <param name="capital">Capital inicial, en pesos.</param>
    /// <param name="tasaAnual">TNA en porcentaje (80 = 80%).</param>
    /// <returns>Los rendimientos de cada modalidad.</returns>
    public static Rendimientos CalcularRendimientos(decimal capital, decimal tasaAnual) =>
        new(
            Anual: CalcularRendimiento(capital, tasaAnual, PeriodosAnual),
            Trimestral: CalcularRendimiento(capital, tasaAnual, PeriodosTrimestral),
            Mensual: CalcularRendimiento(capital, tasaAnual, PeriodosMensual));
}