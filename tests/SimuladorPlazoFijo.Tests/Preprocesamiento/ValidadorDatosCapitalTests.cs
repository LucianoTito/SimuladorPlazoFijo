using SimuladorPlazoFijo.Core.Preprocesamiento;

namespace SimuladorPlazoFijo.Tests.Preprocesamiento;

public class ValidadorDatosCapitalTests
{

    [Theory]
    [InlineData("850000", 850000)]
    [InlineData("850.000", 850000)]
    [InlineData("$ 850.000", 850000)]
    [InlineData("$850.000,50", 850000.50)]
    [InlineData("850000,5", 850000.5)]
    [InlineData("2.435.000", 2435000)]
    [InlineData("1", 1)]

    public void TryParseCapital_EntradaValida_DevuelveCapitalNormalizado(string entrada, double esperado)
    {
        bool esValido = ValidadorDatos.TryParseCapital(entrada, out decimal capital, out string error);

        Assert.True(esValido);
        Assert.Equal((decimal)esperado, capital);
        Assert.Empty(error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("-850000")]
    [InlineData("0")]
    [InlineData("850000.50")]                          // ambiguo: la trampa
    [InlineData("85.0000")]                            // grupo de miles mal formado
    [InlineData("850.000,505")]                        // más de 2 decimales
    [InlineData("1.000.000.000.000")]                  // supera CapitalMaximo
    [InlineData("99999999999999999999999999999999")]   // supera el máximo de decimal

    public void TryParseCapital_EntradaInvalida_DevuelveFalseYMensaje(string? entrada)
    {
        bool esValido = ValidadorDatos.TryParseCapital(entrada, out decimal capital, out string error);
        Assert.False(esValido);
        Assert.Equal(0m, capital);
        Assert.NotEmpty(error);
    }
}