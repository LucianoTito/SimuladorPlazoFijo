using SimuladorPlazoFijo.Core.Analisis;

namespace SimuladorPlazoFijo.Tests.Analisis;

public class AnalisisDescriptivoTests
{
    public static TheoryData<decimal[], decimal> CasosPromedio => new()
    {
        { new[] { 120m, 90m, 26m }, 78.67m },   // Banco Nación (ejemplo del profe)
        { new[] { 110m, 95m, 24m }, 76.33m },   // Banco Provincia
        { new[] { 125m, 88m, 27m }, 80.00m },   // Banco Hipotecario
        { new[] { 50m, 50m, 50m }, 50m },       // tasas iguales
        { new[] { 100m }, 100m },               // una sola tasa
    };

    [Theory]
    [MemberData(nameof(CasosPromedio))]
    public void CalcularPromedio_TasasValidas_DevuelvePromedio(decimal[] tasas, decimal esperado)
    {
        decimal promedio = AnalisisDescriptivo.CalcularPromedio(tasas);

        Assert.Equal(esperado, promedio, 2);
    }

    [Fact]
    public void CalcularPromedio_ListaVacia_LanzarArgumentException()
    {
        Assert.Throws<ArgumentException>(() => AnalisisDescriptivo.CalcularPromedio([]));
    }

    [Fact]
    public void CalcularPromedio_Null_LanzarArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => AnalisisDescriptivo.CalcularPromedio(null!));
    }
}
