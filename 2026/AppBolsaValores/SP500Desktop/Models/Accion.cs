namespace SP500Desktop.Models;

/// <summary>Una fila de la hoja "Precios" de Google Sheets.</summary>
/// <remarks>CambioPct es una fracción: 0.0125 significa +1.25 %.</remarks>
public record Accion(
    string Symbol,
    string Empresa,
    string Sector,
    double? Precio,
    double? CierreAyer,
    double? CambioPct,
    double? Max52,
    double? Min52,
    double? Volumen = null,
    double? Valor = null);
