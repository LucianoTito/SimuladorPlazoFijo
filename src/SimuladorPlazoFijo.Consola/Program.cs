using System.Text;
using SimuladorPlazoFijo.Consola.Captura;
using SimuladorPlazoFijo.Consola.Visualizacion;
using SimuladorPlazoFijo.Core.Analisis;
using SimuladorPlazoFijo.Core.Modelos;
using Spectre.Console;

Console.OutputEncoding = Encoding.UTF8;

try
{
    ReporteConsola.MostrarBienvenida();

    // 1. Captura de datos y 2. Pre-procesamiento: cada dato se valida en el momento en que se ingresa
    IReadOnlyList<DatosBanco> datosBancos = EntradaDatos.PedirDatosBancos();

    do
    {
        AnsiConsole.WriteLine();
        decimal capital = EntradaDatos.PedirCapital();

        // 3. Análisis: descriptivo, diagnóstico y predictivo y prescrpitivo
        IReadOnlyList<ResultadoBanco> resultados = AnalizadorBancos.AnalizarTodos(datosBancos, capital);
        ResultadoBanco mejorBanco = Recomendador.ElegirMejorBanco(resultados);

        // 4. Visualización: tablero de resultados
        ReporteConsola.MostrarResultados(capital, resultados, mejorBanco);

    } while (EntradaDatos.PreguntarOtraSimulacion());

    ReporteConsola.MostrarDespedida();
    return 0;

}
catch (Exception ex)
{
    AnsiConsole.WriteLine();
    AnsiConsole.MarkupLine("[red]Ocurrió un error inesperado y el programa debe cerrarse.[/]");
    AnsiConsole.WriteException(ex, ExceptionFormats.ShortenEverything);
    return 1;
}
