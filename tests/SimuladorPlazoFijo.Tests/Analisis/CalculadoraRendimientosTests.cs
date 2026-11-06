using SimuladorPlazoFijo.Core.Analisis;
using SimuladorPlazoFijo.Core.Modelos;

namespace SimuladorPlazoFijo.Tests.Analisis;

public class CalculadoraRendimientosTests
{
    public static TheoryData<decimal, decimal, int, decimal> CasosRendimiento => new()
    {
        // capital, TNA, períodos, ganancia esperada
        { 850000m, 80m, 1, 680000m },        // anual = interés simple: 850.000 × 80%
        { 850000m, 80m, 4, 912560m },        // trimestral: 850.000 × (1,20⁴ − 1)
        { 850000m, 80m, 12, 994011.43m },    // mensual (ejemplo del profe, Hipotecario)
        { 1000m, 100m, 1, 1000m },           // números redondos para verificar a mano
        { 1000m, 100m, 4, 1441.41m },        // 1000 × (1,25⁴ − 1) = 1441,40625
        { 1000m, 100m, 12, 1613.04m },
        { 2435000m, 80m, 12, 2847550.39m },  // el segundo capital que pidió el profe
    };

    [Theory]
    [MemberData(nameof(CasosRendimiento))]
    public void CalcularRendimiento_DatosValidos_DevuelveGanancia(
        decimal capital, decimal tasaAnual, int periodosPorAnio, decimal esperado)
    {
        decimal rendimiento = CalculadoraRendimientos.CalcularRendimiento(capital, tasaAnual, periodosPorAnio);
        Assert.Equal(esperado, rendimiento, 2);
    }

    [Fact]
    public void CalcularRendimientos_EjemploDelProfe_DevuelveLasTresModalidades()
    {
        Rendimientos rendimientos = CalculadoraRendimientos.CalcularRendimientos(850000m, 80m);

        Assert.Equal(680000m, rendimientos.Anual);
        Assert.Equal(912560m, rendimientos.Trimestral, 2);
        Assert.Equal(994011.43m, rendimientos.Mensual, 2);
    }

    [Theory]
    [InlineData(850000, 80)]
    [InlineData(1000, 1)]
    [InlineData(100, 500)]

    public void CalcularRendimientos_CualquierDato_MensualSuperaTrimestralYTrimestralSuperaAnual(decimal capital, decimal tasaAnual)
    {
        Rendimientos rendimientos = CalculadoraRendimientos.CalcularRendimientos(capital, tasaAnual);
        
        Assert.True(rendimientos.Mensual > rendimientos.Trimestral, "El mensual debe superar al trimestral.");
        Assert.True(rendimientos.Trimestral > rendimientos.Anual, "El trimestral debe superar al anual.");
       
    }

    [Theory]
    [InlineData(0, 80, 12)] //capital cero
    [InlineData(-1000, 80, 12)] //capital negativo
    [InlineData(850000, 0, 12)] //tasa cero
    [InlineData(850000, 80, 0)] //cero periodos

    public void CalcularRendimiento_DatosInvalidos_LanzaArgumentOutOfRangeException(
        decimal capital, double tasaAnual, int periodosPorAnio)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => CalculadoraRendimientos.CalcularRendimiento((decimal)capital, (decimal)tasaAnual, periodosPorAnio));
    }

}