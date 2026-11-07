using System.Text;
using SimuladorPlazoFijo.Consola.Captura;
using SimuladorPlazoFijo.Core.Modelos;
using Spectre.Console;

Console.OutputEncoding = Encoding.UTF8;

decimal capital = EntradaDatos.PedirCapital();
IReadOnlyList<DatosBanco> bancos = EntradaDatos.PedirDatosBancos();

//Prueba provisoria: mostrar lo capturado

AnsiConsole.WriteLine();
AnsiConsole.MarkupLine($"[green]Capital capturado:[/] {capital}");

foreach (DatosBanco banco in bancos)
{
    AnsiConsole.MarkupLine($"[green]{banco.Nombre}:[/] {string.Join(" | ", banco.TasasAnuales)}");
}