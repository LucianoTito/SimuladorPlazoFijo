using SimuladorPlazoFijo.Core.Analisis;
using SimuladorPlazoFijo.Core.Modelos;

namespace SimuladorPlazoFijo.Tests.Analisis;

public class AnalisisDiagnosticoTests
{
    public static TheoryData<decimal[], decimal> CasosTendencia => new()
    {
        { new[] { 120m, 90m, 26m }, -94m },   // Banco Nación (ejemplo del profe)
        { new[] { 110m, 95m, 24m }, -86m },   // Banco Provincia
        { new[] { 125m, 88m, 27m }, -98m },   // Banco Hipotecario
        { new[] { 30m, 40m, 50m }, 20m },     // tasas en suba
        { new[] { 50m, 80m, 50m }, 0m },      // límite del modelo: ignora la volatilidad
        { new[] { 10m, 20m }, 10m },          // mínimo: dos tasas
    };

    [Theory]
    [MemberData(nameof(CasosTendencia))]
    public void CalcularTendencia_TasasValidas_DevuelveUltimaMenosPrimera(decimal[] tasas, decimal esperado)
    {
        decimal tendencia = AnalisisDiagnostico.CalcularTendencia(tasas);

        Assert.Equal(esperado, tendencia);
    }

    [Fact]
    public void CalcularTendencia_UnaSolaTasa_LanzaArgumentException()
    {
        Assert.Throws<ArgumentException>(() => AnalisisDiagnostico.CalcularTendencia([100m]));
    }

    [Fact]
    public void CalcularTendencia_ListaVacia_LanzaArgumentException()
    {
        Assert.Throws<ArgumentException>(() => AnalisisDiagnostico.CalcularTendencia([]));
    }

    [Fact]
    public void CalcularTendencia_Null_LanzaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => AnalisisDiagnostico.CalcularTendencia(null!));
    }

    public static TheoryData<decimal, DireccionTendencia> CasosClasificacion => new()
    {
        { -94m, DireccionTendencia.Baja },
        { -1m, DireccionTendencia.Baja },        // borde: justo en el umbral
        { -0.99m, DireccionTendencia.Estable },  // borde: apenas adentro
        { 0m, DireccionTendencia.Estable },
        { 0.99m, DireccionTendencia.Estable },   // borde: apenas adentro
        { 1m, DireccionTendencia.Suba },         // borde: justo en el umbral
        { 20m, DireccionTendencia.Suba },
    };

    [Theory]
    [MemberData(nameof(CasosClasificacion))]
    public void ClasificarTendencia_SegunVariacion_DevuelveDireccionCorrecta(decimal tendencia, DireccionTendencia esperada)
    {
        DireccionTendencia direccion = AnalisisDiagnostico.ClasificarTendencia(tendencia);

        Assert.Equal(esperada, direccion);
    }
}