using System;
using System.IO;
using System.Text.Json;

namespace SP500Desktop.Services;

/// <summary>Lee y guarda config.json (fuente de la lista y URL de Apps Script para el historial).</summary>
public class Configuracion
{
    public string Fuente { get; set; } = "datos_ejemplo.json";
    public string HistorialUrl { get; set; } = "";

    /// <summary>Si no se puso una URL de historial pero la fuente ya es la URL /exec de Apps Script, se usa esa.</summary>
    public string HistorialUrlEfectivo =>
        !string.IsNullOrWhiteSpace(HistorialUrl) ? HistorialUrl.Trim()
        : Fuente.Contains("/exec", StringComparison.OrdinalIgnoreCase) ? Fuente.Trim() : "";

    public static Configuracion Cargar(string ruta)
    {
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(ruta));
            var r = doc.RootElement;
            return new Configuracion
            {
                Fuente = r.TryGetProperty("fuente", out var f) ? f.GetString() ?? "datos_ejemplo.json" : "datos_ejemplo.json",
                HistorialUrl = r.TryGetProperty("historialUrl", out var h) ? h.GetString() ?? "" : ""
            };
        }
        catch { return new Configuracion(); }
    }

    public void Guardar(string ruta) =>
        File.WriteAllText(ruta, JsonSerializer.Serialize(new { fuente = Fuente, historialUrl = HistorialUrl },
                                                          new JsonSerializerOptions { WriteIndented = true }));
}
