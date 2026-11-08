using SimuladorPlazoFijo.Core.Modelos;
using SimuladorPlazoFijo.Core.Preprocesamiento;
using Spectre.Console;

namespace SimuladorPlazoFijo.Consola.Captura;

/// <summary>
/// Etapa de captura del ciclo de vida del dato: pide al usuario el capital y las tasas
/// históricas, y vuelve a preguntar hasta que cada valor sea válido.
/// </summary>
public static class EntradaDatos
{
    /// <summary>
    /// Bancos que se comparan en la simulacón
    /// </summary>
    public static readonly IReadOnlyList<string> Bancos =
    [   "Banco Nación",
        "Banco Provincia",
        "Banco Hipotecario",
    ];

    /// <summary>Años de los que se piden las tasas, del más antiguo al más reciente.</summary>
    public static readonly IReadOnlyList<int> Anios = [2022, 2023, 2024];


    /// <summary>
    /// Firma común de los métodos de validación (<c>TryParseTasa</c> y <c>TryParseCapital</c>).
    /// </summary>
    private delegate bool Validacion(string? entrada, out decimal valor, out string error);


    /// <summary>
    /// Pide el capital a invertir hasta que el usuario ingrese un valor válido.
    /// </summary>
    /// <returns>El capital validado, en pesos.</returns>
    public static decimal PedirCapital() =>
        PedirValor("Capital a invertir [grey](ej. 850.000)[/]:", ValidadorDatos.TryParseCapital);

    /// <summary>
    /// Pide las TNA históricas de cada banco, año por año, hasta que cada valor sea válido.
    /// </summary>
    /// <returns>Los datos de cada banco, en el orden de <see cref="Bancos"/>.</returns>
    public static IReadOnlyList<DatosBanco> PedirDatosBancos()
    {
        var bancos = new List<DatosBanco>();

        foreach (string nombre in Bancos)
        {
            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine($"[bold underline]{nombre}[/]");

            var tasas = new decimal[Anios.Count];
            for (int i = 0; i < Anios.Count; i++)
            {
                tasas[i] = PedirValor($"  TNA {Anios[i]} [grey](%)[/]:", ValidadorDatos.TryParseTasa);
            }

            bancos.Add(new DatosBanco(nombre, tasas));
        }

        return bancos;
    }

    /// <summary>
    /// Pregunta si el usuario quiere repetir la simulación con otro capital.
    /// </summary>
    /// <returns><c>true</c> si responde que sí.</returns>
    public static bool PreguntarOtraSimulacion()
    {
        AnsiConsole.WriteLine();

        var pregunta = new ConfirmationPrompt("¿Desea simular con otro capital?")
        {
            Yes = 's',
            No = 'n',
            DefaultValue = false,
            InvalidChoiceMessage = "[red]Responda 's' o 'n'.[/]"
        };

        return AnsiConsole.Prompt(pregunta);
    }

    /// <summary>
    /// Muestra la pregunta, lee la respuesta y la valida. Si no es válida,
    /// muestra el motivo y vuelve a preguntar.
    /// </summary>
    /// <param name="pregunta">Texto de la pregunta (admite formato de Spectre.Console).</param>
    /// <param name="validar">Método que valida y convierte la respuesta.</param>
    /// <returns>El valor validado.</returns>
    private static decimal PedirValor(string pregunta, Validacion validar)
    {
        while (true)
        {
            string entrada = AnsiConsole.Prompt(new TextPrompt<string>(pregunta).AllowEmpty());

            if (validar(entrada, out decimal valor, out string error))
            {
                return valor;
            }

            AnsiConsole.MarkupLine($"  [red]✗ {Markup.Escape(error)}[/]");
        }
    }
}