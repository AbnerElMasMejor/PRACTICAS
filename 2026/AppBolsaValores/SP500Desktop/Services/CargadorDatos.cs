using System.IO;
using System.Net.Http;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Text;
using System.Text.Json;
using SP500Desktop.Models;

namespace SP500Desktop.Services;

/// <summary>
/// Carga las acciones desde: una URL (CSV publicado de Sheets o JSON de Apps Script)
/// o desde un archivo local (.json / .csv).
/// </summary>
public static class CargadorDatos
{
    public static async Task<List<Accion>> CargarAsync(string fuente)
    {
        string contenido;
        if (fuente.StartsWith("http", StringComparison.OrdinalIgnoreCase))
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
            contenido = await http.GetStringAsync(fuente);   // sigue redirecciones (Apps Script redirige)
        }
        else
        {
            contenido = await File.ReadAllTextAsync(fuente, Encoding.UTF8);
        }

        contenido = contenido.TrimStart('\uFEFF', ' ', '\r', '\n');
        return contenido.StartsWith('[') || contenido.StartsWith('{')
            ? LeerJson(contenido)
            : LeerCsv(contenido);
    }

    // ---------- JSON (lo que devuelve la función doGet de Apps Script) ----------
    private static List<Accion> LeerJson(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var lista = new List<Accion>();
        foreach (var e in doc.RootElement.EnumerateArray())
        {
            double? precio = Num(e, "precio");
            double? ayer = Num(e, "cierreAyer");
            double? cambio = Num(e, "cambio");
            if (cambio is null && precio is not null && ayer is not null && ayer != 0)
                cambio = (precio - ayer) / ayer;

            double? volumen = Num(e, "volumen");
            lista.Add(new Accion(Texto(e, "symbol"), Texto(e, "empresa"), Texto(e, "sector"),
                                 precio, ayer, cambio, Num(e, "max52"), Num(e, "min52"),
                                 volumen, DerivarValor(Num(e, "valor"), volumen, precio)));
        }
        return lista.Where(a => a.Symbol != "").ToList();
    }

    private static string Texto(JsonElement e, string campo) =>
        e.TryGetProperty(campo, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static double? Num(JsonElement e, string campo)
    {
        if (!e.TryGetProperty(campo, out var v)) return null;
        return v.ValueKind switch
        {
            JsonValueKind.Number => v.GetDouble(),
            JsonValueKind.String => ParseNumero(v.GetString()),   // "N/D" -> null
            _ => null
        };
    }

    // ---------- CSV (Archivo > Compartir > Publicar en la Web > CSV) ----------
    // Columnas de la hoja Precios: Symbol, Empresa, Sector, Precio, Cierre ayer, Cambio %, Máx 52, Mín 52
    private static List<Accion> LeerCsv(string csv)
    {
        var lista = new List<Accion>();
        bool primera = true;
        int iVol = -1, iVal = -1;                                   // columnas "Volumen" y "Valor..." (se buscan por nombre)
        foreach (var campos in FilasCsv(csv))
        {
            if (primera)
            {
                primera = false;                                    // encabezado
                iVol = campos.FindIndex(h => h.Trim().StartsWith("Volumen", StringComparison.OrdinalIgnoreCase));
                iVal = campos.FindIndex(h => h.Trim().StartsWith("Valor", StringComparison.OrdinalIgnoreCase));
                continue;
            }
            if (campos.Count < 4 || campos[0].Trim() == "") continue;

            double? precio = ParseNumero(campos[3]);
            double? ayer = campos.Count > 4 ? ParseNumero(campos[4]) : null;
            double? cambio = campos.Count > 5 ? ParseNumero(campos[5]) : null;
            if (cambio is null && precio is not null && ayer is not null && ayer != 0)
                cambio = (precio - ayer) / ayer;

            double? volumen = iVol >= 0 && campos.Count > iVol ? ParseNumero(campos[iVol]) : null;
            double? valor = iVal >= 0 && campos.Count > iVal ? ParseNumero(campos[iVal]) : null;
            lista.Add(new Accion(campos[0].Trim(), campos[1].Trim(), campos[2].Trim(), precio, ayer, cambio,
                                 campos.Count > 6 ? ParseNumero(campos[6]) : null,
                                 campos.Count > 7 ? ParseNumero(campos[7]) : null,
                                 volumen, DerivarValor(valor, volumen, precio)));
        }
        return lista;
    }

    /// <summary>Lector de CSV que respeta comillas (por ejemplo "Block, Inc.").</summary>
    private static IEnumerable<List<string>> FilasCsv(string texto)
    {
        var fila = new List<string>();
        var sb = new StringBuilder();
        bool enComillas = false;
        for (int i = 0; i < texto.Length; i++)
        {
            char c = texto[i];
            if (enComillas)
            {
                if (c == '"' && i + 1 < texto.Length && texto[i + 1] == '"') { sb.Append('"'); i++; }
                else if (c == '"') enComillas = false;
                else sb.Append(c);
            }
            else if (c == '"') enComillas = true;
            else if (c == ',') { fila.Add(sb.ToString()); sb.Clear(); }
            else if (c == '\n' || c == '\r')
            {
                if (c == '\r' && i + 1 < texto.Length && texto[i + 1] == '\n') i++;
                fila.Add(sb.ToString()); sb.Clear();
                yield return fila; fila = new List<string>();
            }
            else sb.Append(c);
        }
        if (sb.Length > 0 || fila.Count > 0) { fila.Add(sb.ToString()); yield return fila; }
    }

    /// <summary>Si la hoja no trae el valor negociado, se estima: acciones negociadas x precio.</summary>
    private static double? DerivarValor(double? valor, double? volumen, double? precio) =>
        valor ?? (volumen.HasValue && precio.HasValue ? volumen.Value * precio.Value : null);

    /// <summary>Convierte "1,234.56", "1.234,56", "1,234,567", "159,17", "1.25%" o "N/D" en número (o null).</summary>
    public static double? ParseNumero(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        s = s.Trim();
        bool porcentaje = s.EndsWith('%');
        s = s.TrimEnd('%').Replace(" ", "");
        int ultPunto = s.LastIndexOf('.'), ultComa = s.LastIndexOf(',');

        if (ultPunto >= 0 && ultComa >= 0)                       // los dos: el último es el decimal
        {
            if (ultPunto > ultComa) s = s.Replace(",", "");                       // 1,234.56
            else s = s.Replace(".", "").Replace(',', '.');                        // 1.234,56
        }
        else if (ultComa >= 0)
        {
            if (Regex.IsMatch(s, @"^-?\d{1,3}(,\d{3})+$")) s = s.Replace(",", "");   // 1,234,567 (miles)
            else s = s.Replace(',', '.');                                          // 159,17 (decimal)
        }
        else if (ultPunto >= 0 && s.IndexOf('.') != ultPunto)    // varios puntos: son miles (1.234.567)
            s = s.Replace(".", "");

        if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var n)) return null;
        return porcentaje ? n / 100 : n;
    }
}
