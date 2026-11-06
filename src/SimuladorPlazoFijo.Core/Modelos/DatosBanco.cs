namespace SimuladorPlazoFijo.Core.Modelos;


/// <summary>
/// Datos capturados de un banco: su nombre y las TNA históricas ingresadas por el usuario.
/// </summary>
/// <param name="nombre">Nombre del banco (ej. "Banco de la Nación")</param>
/// <param name="tasasAnuales"></param>
public sealed record DatosBanco(string Nombre, IReadOnlyList<decimal> TasasAnuales);
