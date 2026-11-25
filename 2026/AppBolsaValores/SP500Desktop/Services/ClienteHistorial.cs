using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using SP500Desktop.Models;

namespace SP500Desktop.Services;

/// <summary>Pide a tu Apps Script el historial de una acción (hasta 5 años de datos diarios).</summary>
public static class ClienteHistorial
{
    public static async Task<ResultadoHistorial> CargarAsync(string? urlBase, string simbolo)
    {
        // Sin URL de Apps Script: se usan datos de ejemplo para poder probar la pantalla.
        if (string.IsNullOrWhiteSpace(urlBase) || !urlBase.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            return new ResultadoHistorial(HistorialEjemplo.Generar(simbolo), true);

        string url = urlBase + (urlBase.Contains('?') ? "&" : "?") + "accion=historial&symbol=" + Uri.EscapeDataString(simbolo);
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(120) };
        string json = await http.GetStringAsync(url);
        return new ResultadoHistorial(Parsear(json), false);
    }

    /// <summary>Formato: {"ok":true,"filas":[["2026-11-04",abre,max,min,cierre,volumen], ...]}</summary>
    public static List<Vela> Parsear(string json)
    {
        json = json.TrimStart('\uFEFF', ' ', '\r', '\n');
        if (json.StartsWith('['))
            throw new InvalidOperationException("Tu Apps Script todavía responde con la VERSIÓN ANTERIOR (solo devuelve la lista de precios). Pega el archivo AppsScript_Completo.js y en Implementar > Administrar implementaciones > lápiz > Versión: 'Nueva versión' > Implementar.");
        if (!json.StartsWith('{'))
            throw new InvalidOperationException("La URL no devolvió datos del script (probablemente una página de Google pidiendo iniciar sesión). Revisa que sea la URL /exec y que el acceso de la implementación sea 'Cualquier persona'.");

        using var doc = JsonDocument.Parse(json);
        var raiz = doc.RootElement;
        if (raiz.TryGetProperty("ok", out var ok) && ok.ValueKind == JsonValueKind.False)
        {
            string msg = raiz.TryGetProperty("error", out var er) ? er.GetString() ?? "Error desconocido" : "Error desconocido";
            throw new InvalidOperationException(msg);
        }
        if (!raiz.TryGetProperty("filas", out var filas))
            throw new InvalidOperationException("La respuesta no trae 'filas'. Actualiza la implementación del script (Nueva versión).");

        var lista = new List<Vela>();
        foreach (var f in filas.EnumerateArray())
        {
            if (f.GetArrayLength() < 5) continue;
            if (!DateTime.TryParseExact(f[0].GetString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha)) continue;
            double? cierre = Num(f[4]);
            if (cierre is null) continue;
            lista.Add(new Vela(fecha, Num(f[1]) ?? cierre.Value, Num(f[2]) ?? cierre.Value, Num(f[3]) ?? cierre.Value,
                               cierre.Value, f.GetArrayLength() > 5 ? Num(f[5]) ?? 0 : 0));
        }
        return AnalisisHistorial.Ordenar(lista);
    }

    private static double? Num(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.Number => e.GetDouble(),
        JsonValueKind.String => double.TryParse(e.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : null,
        _ => null
    };
}
