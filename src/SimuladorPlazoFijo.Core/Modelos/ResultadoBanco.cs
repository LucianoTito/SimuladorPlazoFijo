
namespace SimuladorPlazoFijo.Core.Modelos;


/// <summary>
///     Resultado de los cálculos realizados para un banco: lo que el programa calcula a partir de sus datos.
/// </summary>
/// <param name="Nombre">Nombre del banco.</param>
/// <param name="TasaPromedio">Promedio de las TNA históricas, en porcentaje</param>
/// <param name="Tendencia">última TNA menos la primera, en puntos porcentuales</param>
/// <param name="Rendimientos">Ganancias proyectadas a un año  (analítica predictiva)</param>
public sealed record ResultadoBanco(
    string Nombre,
    decimal TasaPromedio,
    decimal Tendencia,
    Rendimientos Rendimientos);

