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

/// <summary>Lee de tu hoja el registro de actividad (hoja "Actividad", que llena el script cada 15 minutos).</summary>
public static class ClienteActividad
{
    public static async Task<List<MuestraActividad>> CargarAsync(string? urlBase)
    {
        if (string.IsNullOrWhiteSpace(urlBase) || !urlBase.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            return new List<MuestraActividad>();
        string url = urlBase + (urlBase.Contains('?') ? "&" : "?") + "accion=actividad";
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        return Parsear(await http.GetStringAsync(url));
    }

    /// <summary>Formato: {"ok":true,"filas":[["2026-11-06T09:45:00-06:00", volumenTotal, valorTotal, acciones], ...]}</summary>
    public static List<MuestraActividad> Parsear(string json)
    {
        json = json.TrimStart('\uFEFF', ' ', '\r', '\n');
        if (json.StartsWith('['))
            throw new InvalidOperationException("Tu Apps Script todavía responde con la VERSIÓN ANTERIOR. Pega el archivo AppsScript_Completo.js nuevo y en Implementar > Administrar implementaciones > lápiz > Versión: 'Nueva versión' > Implementar.");
        if (!json.StartsWith('{'))
            throw new InvalidOperationException("La URL no devolvió datos del script (probablemente una página de Google pidiendo iniciar sesión). Revisa que sea la URL /exec y que el acceso sea 'Cualquier persona'.");

        using var doc = JsonDocument.Parse(json);
        var raiz = doc.RootElement;
        if (raiz.TryGetProperty("ok", out var ok) && ok.ValueKind == JsonValueKind.False)
            throw new InvalidOperationException(raiz.TryGetProperty("error", out var er) ? er.GetString() ?? "Error desconocido" : "Error desconocido");
        if (!raiz.TryGetProperty("filas", out var filas)) return new List<MuestraActividad>();

        var lista = new List<MuestraActividad>();
        foreach (var f in filas.EnumerateArray())
        {
            if (f.GetArrayLength() < 3) continue;
            if (!DateTimeOffset.TryParse(f[0].GetString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var hora)) continue;
            double? vol = Num(f[1]), val = Num(f[2]);
            if (vol is null || val is null) continue;
            lista.Add(new MuestraActividad(hora.LocalDateTime, vol.Value, val.Value,
                                           f.GetArrayLength() > 3 && Num(f[3]) is double n ? (int)n : 0));
        }
        return lista.OrderBy(m => m.Hora).ToList();
    }

    private static double? Num(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.Number => e.GetDouble(),
        JsonValueKind.String => double.TryParse(e.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : null,
        _ => null
    };
}
