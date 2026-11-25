using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using SP500Desktop.Models;

namespace SP500Desktop.Services;

/// <summary>Convierte los datos en lo que la interfaz necesita mostrar.</summary>
public static class Presentador
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Dinero(double? v) => v is null ? "N/D" : "$" + v.Value.ToString("N2", Inv);
    public static string Pct(double? c) => c is null ? "N/D" : (c.Value >= 0 ? "+" : "") + (c.Value * 100).ToString("F2", Inv) + "%";

    public static FilaAccion Fila(Accion a, int rank = 0) => new()
    {
        Rank = rank, Symbol = a.Symbol, Empresa = a.Empresa, Sector = a.Sector,
        Precio = a.Precio, Cambio = a.CambioPct
    };

    public static List<FilaAccion> Filas(IEnumerable<Accion> acciones, bool numerar = false)
    {
        int i = 0;
        return acciones.Select(a => Fila(a, numerar ? ++i : 0)).ToList();
    }

    /// <summary>tipo: caras | baratas | subidas | bajadas</summary>
    public static List<FilaAccion> Ranking(List<Accion> acciones, string tipo, int n = 10) => Filas(tipo switch
    {
        "baratas" => Analizador.MasBaratas(acciones, n),
        "subidas" => Analizador.MayoresSubidas(acciones, n),
        "bajadas" => Analizador.MayoresBajadas(acciones, n),
        _ => Analizador.MasCaras(acciones, n)
    }, numerar: true);

    public static List<FilaAccion> Filtrar(List<FilaAccion> filas, string sector, string texto)
    {
        texto = (texto ?? "").Trim();
        return filas.Where(f =>
                (sector == "Todos" || f.Sector == sector) &&
                (texto == "" || f.Symbol.Contains(texto, StringComparison.OrdinalIgnoreCase)
                             || f.Empresa.Contains(texto, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    public static List<string> NombresDeSectores(IEnumerable<Accion> acciones) =>
        new[] { "Todos" }.Concat(acciones.Select(a => a.Sector).Where(s => s != "").Distinct().OrderBy(s => s)).ToList();

    public static List<SectorFila> Sectores(List<Accion> acciones, double anchoMaximo)
    {
        var datos = Analizador.PorSector(acciones);
        double max = datos.Count == 0 ? 0 : datos.Max(s => s.PrecioPromedio);
        return datos.Select(s => new SectorFila
        {
            Nombre = s.Sector,
            Detalle = $"{s.Cantidad} acciones",
            BarWidth = max > 0 ? s.PrecioPromedio / max * anchoMaximo : 0,
            PrecioTexto = Dinero(s.PrecioPromedio),
            CambioTexto = Pct(s.CambioPromedio),
            Tendencia = s.CambioPromedio is null or 0 ? 0 : (s.CambioPromedio > 0 ? 1 : -1)
        }).ToList();
    }

    public static Kpis ResumenKpis(List<Accion> acciones)
    {
        var r = Analizador.Resumen(acciones);
        return new Kpis(
            r.ConPrecio.ToString(Inv), $"de {acciones.Count} en la lista",
            Dinero(r.Promedio), "precio promedio",
            r.MasCara?.Symbol ?? "–", r.MasCara is null ? "" : $"{r.MasCara.Empresa} · {Dinero(r.MasCara.Precio)}",
            r.MasBarata?.Symbol ?? "–", r.MasBarata is null ? "" : $"{r.MasBarata.Empresa} · {Dinero(r.MasBarata.Precio)}",
            $"{r.Suben} / {r.Bajan}", $"{r.SinCambio} sin cambio");
    }

    public static string Fecha(DateTime? d) => d is null ? "–" : d.Value.ToString("dd/MM/yyyy", Inv);

    public static string Volumen(double v) =>
        v >= 1_000_000_000 ? (v / 1_000_000_000).ToString("F2", Inv) + " B" :
        v >= 1_000_000 ? (v / 1_000_000).ToString("F1", Inv) + " M" :
        v >= 1_000 ? (v / 1_000).ToString("F0", Inv) + " K" : v.ToString("F0", Inv);

    /// <summary>Cantidades grandes en palabras: "48.2 millones", "4.21 mil millones".</summary>
    public static string Cantidad(double v) =>
        v >= 1e12 ? (v / 1e12).ToString("F2", Inv) + " billones" :
        v >= 1e9 ? (v / 1e9).ToString("F2", Inv) + " mil millones" :
        v >= 1e6 ? (v / 1e6).ToString("F1", Inv) + " millones" :
        v >= 1e3 ? (v / 1e3).ToString("F1", Inv) + " mil" : v.ToString("N0", Inv);

    public static string DineroCorto(double v) => "$" + Cantidad(v);

    /// <summary>Versión corta para los ejes del gráfico: "312.5 mil M", "45.6 M".</summary>
    public static string Compacto(double v) =>
        v >= 1e12 ? (v / 1e12).ToString("F2", Inv) + " bill." :
        v >= 1e9 ? (v / 1e9).ToString("F2", Inv) + " mil M" :
        v >= 1e6 ? (v / 1e6).ToString("F1", Inv) + " M" :
        v >= 1e3 ? (v / 1e3).ToString("F0", Inv) + " mil" : v.ToString("F0", Inv);
}
