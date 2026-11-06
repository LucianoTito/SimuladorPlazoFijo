using SimuladorPlazoFijo.Core.Analisis;
using SimuladorPlazoFijo.Core.Modelos;

namespace SimuladorPlazoFijo.Tests.Analisis;

public class RecomendadorTests
{
    private static readonly Rendimientos SinRendimientos = new(0m, 0m, 0m);

    [Fact]
    public void ElegirMejorBanco_EjemploDelProfe_EligeHipotecario()
    {
        DatosBanco[] bancos =
        [
            new("Banco Nación", [120m, 90m, 26m]),
            new("Banco Provincia", [110m, 95m, 24m]),
            new("Banco Hipotecario", [125m, 88m, 27m]),
        ];
        IReadOnlyList<ResultadoBanco> resultados = AnalizadorBancos.AnalizarTodos(bancos, 850000m);

        ResultadoBanco mejorBanco = Recomendador.ElegirMejorBanco(resultados);

        Assert.Equal("Banco Hipotecario", mejorBanco.Nombre);
        Assert.Equal(994011.43m, mejorBanco.Rendimientos.Mensual, 2);
    }

    [Fact]

    public void ElegirMejorBanco_Empate_DevuelvePrimerBanco()
    {
        ResultadoBanco[] resultados =
            [
            new("Banco A", 80m, 0m, SinRendimientos),
            new("Banco B", 80m, 0m, SinRendimientos),
        ];

        ResultadoBanco mejorBanco = Recomendador.ElegirMejorBanco(resultados);

        Assert.Equal("Banco A", mejorBanco.Nombre);
    }

    [Fact]
    public void ElegirMejorBanco_Null_LanzaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => Recomendador.ElegirMejorBanco(null!));
    }

    [Fact]
    public void ElegirMejorBanco_ListaVacia_LanzaArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Recomendador.ElegirMejorBanco([]));
    }
}