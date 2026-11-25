using SP500Desktop.Models;

namespace SP500Desktop.Services;

public record ResumenGeneral(int ConPrecio, Accion? MasCara, Accion? MasBarata,
                             double Promedio, double Mediana, int Suben, int Bajan, int SinCambio);

public record ResumenSector(string Sector, int Cantidad, double PrecioPromedio, double? CambioPromedio);

/// <summary>Los mismos cálculos de la hoja "Análisis", pero en C#.</summary>
public static class Analizador
{
    public static ResumenGeneral Resumen(IEnumerable<Accion> acciones)
    {
        var conPrecio = acciones.Where(a => a.Precio.HasValue).ToList();
        if (conPrecio.Count == 0) return new ResumenGeneral(0, null, null, 0, 0, 0, 0, 0);

        var ordenados = conPrecio.Select(a => a.Precio!.Value).OrderBy(p => p).ToList();
        int mitad = ordenados.Count / 2;
        double mediana = ordenados.Count % 2 == 1 ? ordenados[mitad] : (ordenados[mitad - 1] + ordenados[mitad]) / 2;

        return new ResumenGeneral(
            conPrecio.Count,
            conPrecio.MaxBy(a => a.Precio),
            conPrecio.MinBy(a => a.Precio),
            ordenados.Average(),
            mediana,
            acciones.Count(a => a.CambioPct > 0),
            acciones.Count(a => a.CambioPct < 0),
            acciones.Count(a => a.CambioPct == 0));
    }

    public static List<Accion> MasCaras(IEnumerable<Accion> a, int n = 10) =>
        a.Where(x => x.Precio.HasValue).OrderByDescending(x => x.Precio).Take(n).ToList();

    public static List<Accion> MasBaratas(IEnumerable<Accion> a, int n = 10) =>
        a.Where(x => x.Precio.HasValue).OrderBy(x => x.Precio).Take(n).ToList();

    public static List<Accion> MayoresSubidas(IEnumerable<Accion> a, int n = 10) =>
        a.Where(x => x.CambioPct.HasValue).OrderByDescending(x => x.CambioPct).Take(n).ToList();

    public static List<Accion> MayoresBajadas(IEnumerable<Accion> a, int n = 10) =>
        a.Where(x => x.CambioPct.HasValue).OrderBy(x => x.CambioPct).Take(n).ToList();

    public static List<ResumenSector> PorSector(IEnumerable<Accion> acciones) =>
        acciones.Where(a => a.Sector != "")
            .GroupBy(a => a.Sector)
            .Select(g => new ResumenSector(
                g.Key,
                g.Count(),
                g.Where(a => a.Precio.HasValue).Select(a => a.Precio!.Value).DefaultIfEmpty(0).Average(),
                g.Where(a => a.CambioPct.HasValue).Select(a => a.CambioPct!.Value).Cast<double?>().DefaultIfEmpty(null).Average()))
            .OrderByDescending(s => s.PrecioPromedio)
            .ToList();

    public static List<Accion> Buscar(IEnumerable<Accion> acciones, string texto) =>
        acciones.Where(a => a.Symbol.Equals(texto, StringComparison.OrdinalIgnoreCase)
                         || a.Empresa.Contains(texto, StringComparison.OrdinalIgnoreCase))
                .Take(10).ToList();

    public static List<Accion> DeSector(IEnumerable<Accion> acciones, string sector) =>
        acciones.Where(a => a.Sector.Contains(sector, StringComparison.OrdinalIgnoreCase) && a.Precio.HasValue)
                .OrderByDescending(a => a.Precio).ToList();
}
