
namespace SimuladorPlazoFijo.Core.Modelos;

public sealed record ResultadoBanco(
    string Nombre,
    decimal TasaPromedio,
    decimal Tendencia,
    Rendimientos Rendimientos);

