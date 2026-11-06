using SimuladorPlazoFijo.Core.Analisis;
using SimuladorPlazoFijo.Core.Modelos;

namespace SimuladorPlazoFijo.Tests.Analisis;

public class AnalizadorBancosTests
{
    private static readonly DatosBanco[] BancosDelProfe =
        [
        new("Banco Nación", [120m, 90m, 26m]),
        new("Banco Provincia", [110m, 95m, 24m]),
        new("Banco Hipotecario", [125m, 88m, 27m]),
        ];

    [Fact]
    public void Analizar_BancoNacion_CalculaPromedioTendenciaYRendimientos()
    {
        ResultadoBanco resultado = AnalizadorBancos.Analizar(BancosDelProfe[0], 850000m);
        Assert.Equal("Banco Nación", resultado.Nombre);
        Assert.Equal(78.67m, resultado.TasaPromedio, 2);
        Assert.Equal(-94m, resultado.Tendencia);
        Assert.Equal(668666.67m, resultado.Rendimientos.Anual, 2);
        Assert.Equal(893057.45m, resultado.Rendimientos.Trimestral, 2);
        Assert.Equal(971092.89m, resultado.Rendimientos.Mensual, 2);
    }

    [Fact]
    public void AnalizarTodos_BancosDelProfe_DevuelveResultadosEnMismoOrden()
    {
        IReadOnlyList<ResultadoBanco> resultados = AnalizadorBancos.AnalizarTodos(BancosDelProfe, 850000m);
        
        Assert.Equal(3, resultados.Count);
        Assert.Equal("Banco Nación", resultados[0].Nombre);
        Assert.Equal("Banco Provincia", resultados[1].Nombre);
        Assert.Equal("Banco Hipotecario", resultados[2].Nombre);
    }

    [Fact]
    public void Analizar_Null_LanzarArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => AnalizadorBancos.Analizar(null!, 850000m));
    }
}