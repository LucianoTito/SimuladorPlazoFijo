using System.Text;
using SimuladorPlazoFijo.Consola.Visualizacion;
using SimuladorPlazoFijo.Core.Analisis;
using SimuladorPlazoFijo.Core.Modelos;

Console.OutputEncoding = Encoding.UTF8;

// Provisorio: datos fijos del ejemplo del profe, para diseñar el reporte sin cargarlos a mano.
// En la Parte C se reemplazan por la captura real (EntradaDatos).
decimal capital = 850000m;
DatosBanco[] bancos =
[
    new("Banco Nación", [120m, 90m, 26m]),
    new("Banco Provincia", [110m, 95m, 24m]),
    new("Banco Hipotecario", [125m, 88m, 27m]),
];

IReadOnlyList<ResultadoBanco> resultados = AnalizadorBancos.AnalizarTodos(bancos, capital);
ResultadoBanco mejorBanco = Recomendador.ElegirMejorBanco(resultados);

ReporteConsola.MostrarResultados(capital, resultados, mejorBanco);