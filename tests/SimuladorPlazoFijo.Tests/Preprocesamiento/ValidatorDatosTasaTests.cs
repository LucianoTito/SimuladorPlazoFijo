using SimuladorPlazoFijo.Core.Preprocesamiento;

namespace SimuladorPlazoFijo.Tests.Preprocesamiento;

public class ValidatorDatosTasaTests
{
    [Theory]
    [InlineData("120", 120)]
    [InlineData("120%", 120)]
    [InlineData(" 120 % ", 120)]
    [InlineData("120,5", 120.5)]
    [InlineData("120.5", 120.5)]
    [InlineData("500", 500)]
    public void TryParseTasa_EntradaValida_DevuelveTasaNormalizada(string entrada, double esperado)
    {
        bool esValida = ValidadorDatos.TryParseTasa(entrada, out decimal tasa, out string error);
        
        Assert.True(esValida);
        Assert.Equal((decimal)esperado, tasa);
        Assert.Empty(error);
    }
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("12a")]
    [InlineData("-5")]
    [InlineData("0")]
    [InlineData("500.01")]
    [InlineData("1.234.5")]
    public void TryParseTasa_EntradaInvalida_DevuelveFalseYMensaje(string? entrada)
    {
        bool esValida = ValidadorDatos.TryParseTasa(entrada, out decimal tasa, out string error);
        
        Assert.False(esValida);
        Assert.Equal(0m, tasa);
        Assert.NotEmpty(error);

    }
}