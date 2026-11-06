
namespace SimuladorPlazoFijo.Core.Modelos;

/// <summary>
/// Ganancia obtenida en un año (sin incluir el capital invertido)
/// </summary>
/// <param name="Anual">Plazo fijo a 12 meses, sin reinversión</param>
/// <param name="Trimestral">Plazo fijo a 3 meses, reinvirtiendo capital + interes</param>
/// <param name="Mensual">Plazo fijo a 1 mes, reinvirtiendo capital + interes</param>
public sealed record Rendimientos(decimal Anual, decimal Trimestral, decimal Mensual);

