# 💰 Simulador de Plazo Fijo

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-14-239120?logo=csharp)
![Tests]([![CI](https://github.com/LucianoTito/SimuladorPlazoFijo/actions/workflows/ci.yml/badge.svg)](https://github.com/LucianoTito/SimuladorPlazoFijo/actions/workflows/ci.yml))
![Licencia](https://img.shields.io/badge/licencia-MIT-blue)

Aplicación de consola que analiza las tasas históricas (TNA) de tres bancos y **recomienda dónde y cómo invertir un capital** en plazo fijo, comparando la renovación anual, trimestral y mensual con interés compuesto.

Proyecto académico de **Introducción al Análisis de Datos** (Tecnicatura Universitaria en Programación, UTN FRGP). Recorre las cuatro etapas de la analítica de datos: **descriptiva, diagnóstica, predictiva y prescriptiva**.

![Tablero de resultados](docs/tablero.png)

## ✨ Qué hace

| Etapa | Pregunta | En el programa |
|---|---|---|
| **Descriptiva** | ¿Qué pasó? | Promedio de las TNA de cada banco |
| **Diagnóstica** | ¿Cómo evolucionó? | Tendencia de las tasas (suba, baja o estable) |
| **Predictiva** | ¿Qué podría pasar? | Ganancia proyectada a un año, con interés compuesto |
| **Prescriptiva** | ¿Qué conviene hacer? | Recomendación del banco con mejor rendimiento |

Además, valida y normaliza cada dato ingresado (calidad de datos) y advierte cuando la proyección puede ser optimista porque las tasas vienen en baja.

## 🏗️ Arquitectura

El código sigue el **ciclo de vida del dato**, con la lógica separada de la interfaz:

```mermaid
flowchart LR
    A[Captura<br/>EntradaDatos] --> B[Pre-procesamiento<br/>ValidadorDatos]
    B --> C[Análisis<br/>descriptivo · diagnóstico · predictivo]
    C --> D[Recomendación<br/>prescriptivo]
    D --> E[Visualización<br/>ReporteConsola]
```

```
SimuladorPlazoFijo/
├── src/
│   ├── SimuladorPlazoFijo.Core/       # Lógica de negocio, sin dependencias de la interfaz
│   │   ├── Modelos/                   # Records inmutables: DatosBanco, ResultadoBanco, Rendimientos
│   │   ├── Preprocesamiento/          # Validación y normalización de entradas
│   │   └── Analisis/                  # Promedio, tendencia, rendimientos y recomendador
│   └── SimuladorPlazoFijo.Consola/    # Interfaz de consola (Spectre.Console)
└── tests/
    └── SimuladorPlazoFijo.Tests/      # 78 tests unitarios y de integración (xUnit)
```

El **Core** no conoce la consola: la misma lógica puede reutilizarse en una API o en una aplicación web sin modificarla.

## 🛠️ Tecnologías

- **.NET 10** y **C# 14**: records, collection expressions, pattern matching y source generators (`[GeneratedRegex]`)
- **xUnit**: tests con `[Theory]`, `TheoryData` y análisis de valores límite
- **Spectre.Console**: tablas, paneles y prompts en la consola

## ▶️ Cómo ejecutarlo

Requisito: [SDK de .NET 10](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/LucianoTito/SimuladorPlazoFijo.git
cd SimuladorPlazoFijo
dotnet run --project src/SimuladorPlazoFijo.Consola
```

Para ejecutar los tests:

```bash
dotnet test
```

## 🧠 Decisiones técnicas

- **`decimal` para todos los montos**, nunca `double`, para evitar errores de redondeo con dinero.
- **Formato argentino inequívoco:** el capital se valida con una expresión regular (`850.000`, `850.000,50`) para evitar que `850000.50` se interprete como 85 millones.
- **`InvariantCulture` para procesar datos y `es-AR` para mostrarlos**, de modo que el resultado no dependa de la configuración regional del equipo.
- **Precisión completa en los cálculos y redondeo solo al mostrar**, para no acumular errores en el interés compuesto.
- **Validación en la capa de dominio:** cualquier interfaz futura (API, web) aplica las mismas reglas.

## ⚠️ Limitaciones del modelo

- La proyección asume que la tasa futura será igual al **promedio histórico**. Si las tasas vienen en baja, el resultado puede ser optimista (el programa lo advierte).
- La tendencia compara el primer y el último año, y no refleja la volatilidad intermedia.

## 👥 Equipo

| Integrante | Rol |
|---|---|
| Luciano Tito | Desarrollo y explicación del código |
| Gabriel Manattini | Datos de control y resultados esperados |
| Norberto Sampietro | Pruebas (QA) |
| Julieta Rodriguez | Demostración del funcionamiento |
| Sebastián Ravenna | Documentación y entrega |

## 📄 Licencia

Distribuido bajo la licencia [MIT](LICENSE).