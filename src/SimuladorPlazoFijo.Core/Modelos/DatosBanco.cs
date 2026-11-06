namespace SimuladorPlazoFijo.Core.Modelos;


/// <summary>
/// Datos capturados de un banco: su nombre y las TNA históricas ingresadas por el usuario.
/// </summary>
/// <param name="Nombre">Nombre del banco (ej. "Banco de la Nación").</param>
/// <param name="TasasAnuales">TNA en porcentaje (120 = 120%), del año más antiguo al más reciente.</param>
public sealed record DatosBanco(string Nombre, IReadOnlyList<decimal> TasasAnuales);
