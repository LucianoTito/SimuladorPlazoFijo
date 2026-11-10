using System.Globalization;
using SimuladorPlazoFijo.Core.Analisis;
using SimuladorPlazoFijo.Core.Modelos;
using Spectre.Console;

namespace SimuladorPlazoFijo.Consola.Visualizacion;

/// <summary>
/// Etapa de visualización del ciclo de vida del dato: presenta los resultados
/// del análisis como un tablero en la consola.
/// </summary>
public static class ReporteConsola
{
    /// <summary>
    /// Cultura usada para mostrar montos y porcentajes en formato argentino ($ 1.234,56).
    /// </summary>
    private static readonly CultureInfo CulturaArgentina = CultureInfo.GetCultureInfo("es-AR");


    /// <summary>
    /// Muestra el título del programa y una breve explicación de su uso.
    /// </summary>
    public static void MostrarBienvenida()
    {
        AnsiConsole.Write(new FigletText("Plazo Fijo").Color(Color.Green));
        AnsiConsole.MarkupLine("[bold]Simulador de inversión en plazo fijo[/] · Introducción al Análisis de Datos · UTN");
        AnsiConsole.MarkupLine("[grey]Grupo: Luciano Tito, Sebastián Ravenna, Gabriel Manattini, Julieta Rodriguez y Norberto Sampietro[/]");
        AnsiConsole.MarkupLine("[grey]Ingrese la TNA de cada banco en los últimos 3 años y luego el capital a invertir.[/]");
    }


    /// <summary>
    /// Muestra el mensaje de cierre del programa.
    /// </summary>
    public static void MostrarDespedida()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[green]¡Gracias por usar el simulador![/]");

    }

    /// <summary>
    /// Muestra el tablero completo: capital, tabla comparativa, recomendación y avisos.
    /// </summary>
    /// <param name="capital">Capital invertido, en pesos.</param>
    /// <param name="resultados">Resultado del análisis de cada banco.</param>
    /// <param name="mejorBanco">Banco recomendado.</param>
    public static void MostrarResultados(
        decimal capital, IReadOnlyList<ResultadoBanco> resultados, ResultadoBanco mejorBanco)
    {
        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Rule("[bold]Resultados de la simulación[/]"));
        AnsiConsole.MarkupLine($"Capital invertido: [bold]{FormatearPesos(capital)}[/]");
        AnsiConsole.Write(CrearTabla(resultados, mejorBanco));
        AnsiConsole.Write(CrearPanelRecomendacion(mejorBanco));
        MostrarAvisos(mejorBanco);
    }

    /// <summary>
    /// Arma la tabla comparativa, con el banco recomendado destacado.
    /// </summary>
    private static Table CrearTabla(IReadOnlyList<ResultadoBanco> resultados, ResultadoBanco mejorBanco)
    {
        var tabla = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("Banco")
            .AddColumn(new TableColumn("Promedio").RightAligned())
            .AddColumn(new TableColumn("Tendencia").RightAligned())
            .AddColumn(new TableColumn("Anual").RightAligned())
            .AddColumn(new TableColumn("Trimestral").RightAligned())
            .AddColumn(new TableColumn("Mensual").RightAligned());

        foreach (ResultadoBanco resultado in resultados)
        {
            bool esMejor = resultado == mejorBanco;
            string nombre = Markup.Escape(resultado.Nombre);

            tabla.AddRow(
                esMejor ? $"[bold green]★ {nombre}[/]" : nombre,
                FormatearPorcentaje(resultado.TasaPromedio),
                FormatearTendencia(resultado.Tendencia),
                FormatearPesos(resultado.Rendimientos.Anual),
                FormatearPesos(resultado.Rendimientos.Trimestral),
                FormatearPesos(resultado.Rendimientos.Mensual));
        }

        return tabla;
    }

    /// <summary>
    /// Arma el recuadro con la recomendación (analítica prescriptiva).
    /// </summary>
    private static Panel CrearPanelRecomendacion(ResultadoBanco mejorBanco)
    {
        Rendimientos rendimientos = mejorBanco.Rendimientos;


        var texto = new Markup(
        $"La opción más rentable es la [bold green]renovación mensual[/] en [bold green]{Markup.Escape(mejorBanco.Nombre)}[/].\n" +
        $"Reinvirtiendo mes a mes ganaría [bold green]{FormatearPesos(rendimientos.Mensual)}[/] en un año.\n" +
        $"[grey]En el mismo banco: trimestral {FormatearPesos(rendimientos.Trimestral)} · anual {FormatearPesos(rendimientos.Anual)}[/]");

        return new Panel(texto)
            .Header("★ Recomendación")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Green);
    }

    /// <summary>
    /// Muestra el aviso de tendencia (si corresponde) y el aviso sobre el alcance de la proyección.
    /// </summary>
    private static void MostrarAvisos(ResultadoBanco mejorBanco)
    {
        if (AnalisisDiagnostico.ClasificarTendencia(mejorBanco.Tendencia) == DireccionTendencia.Baja)
        {
            AnsiConsole.MarkupLine(
                "[yellow]⚠  Las tasas de este banco vienen en baja: la proyección, basada en el promedio histórico, puede ser optimista.[/]");
        }

        AnsiConsole.MarkupLine(
            "[grey]ℹ  Proyección basada en datos históricos. La decisión final depende de su situación personal.[/]");
    }

    /// <summary>Formatea un monto como pesos argentinos: $ 994.011,43.</summary>
    private static string FormatearPesos(decimal monto) =>
        monto.ToString("C2", CulturaArgentina);

    /// <summary>Formatea un porcentaje con dos decimales: 78,67 %.</summary>
    private static string FormatearPorcentaje(decimal porcentaje) =>
        $"{porcentaje.ToString("N2", CulturaArgentina)} %";

    /// <summary>Formatea la tendencia con flecha y color según su dirección: ↓ -94 pts.</summary>
    private static string FormatearTendencia(decimal tendencia)
    {
        string puntos = tendencia.ToString("+#,0.##;-#,0.##;0", CulturaArgentina);

        return AnalisisDiagnostico.ClasificarTendencia(tendencia) switch
        {
            DireccionTendencia.Baja => $"[red]↓ {puntos} pts[/]",
            DireccionTendencia.Suba => $"[green]↑ {puntos} pts[/]",
            _ => $"[grey]→ {puntos} pts[/]"
        };
    }
}