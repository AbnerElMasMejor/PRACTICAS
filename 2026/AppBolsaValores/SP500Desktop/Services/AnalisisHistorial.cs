using System;
using System.Collections.Generic;
using System.Linq;
using SP500Desktop.Models;

namespace SP500Desktop.Services;

/// <summary>Todo el análisis del historial se calcula aquí, en la computadora, a partir de una sola descarga.</summary>
public static class AnalisisHistorial
{
    public static readonly (string Clave, string Etiqueta)[] Periodos =
    {
        ("1S", "1 semana"), ("1M", "1 mes"), ("3M", "3 meses"),
        ("6M", "6 meses"), ("1A", "1 año"), ("5A", "5 años")
    };

    public static DateTime DesdeDePeriodo(DateTime hasta, string clave) => clave switch
    {
        "1S" => hasta.AddDays(-7),
        "1M" => hasta.AddMonths(-1),
        "3M" => hasta.AddMonths(-3),
        "6M" => hasta.AddMonths(-6),
        "1A" => hasta.AddYears(-1),
        "5A" => hasta.AddYears(-5),
        _ => DateTime.MinValue
    };

    public static List<Vela> Ordenar(IEnumerable<Vela> v) => v.OrderBy(x => x.Fecha).ToList();

    public static List<Vela> Rango(List<Vela> velas, DateTime desde, DateTime hasta)
    {
        if (desde > hasta) (desde, hasta) = (hasta, desde);       // si las pusieron al revés
        return Ordenar(velas.Where(x => x.Fecha.Date >= desde.Date && x.Fecha.Date <= hasta.Date));
    }

    /// <summary>Las últimas N sesiones (días en que la bolsa estuvo abierta).</summary>
    public static List<Vela> UltimasSesiones(List<Vela> velas, int n) => Ordenar(velas).TakeLast(Math.Max(n, 0)).ToList();

    /// <summary>clave: 1S, 1M, 3M, 6M, 1A, 5A o MAX.</summary>
    public static List<Vela> Preset(List<Vela> velas, string clave)
    {
        if (velas.Count == 0) return new List<Vela>();
        var ord = Ordenar(velas);
        if (clave == "MAX") return ord;
        var ultimo = ord[^1].Fecha.Date;
        return Rango(ord, DesdeDePeriodo(ultimo, clave), ultimo);
    }

    public static EstadisticasRango? Estadisticas(List<Vela> rango, List<Vela> completo)
    {
        if (rango.Count == 0) return null;
        var r = Ordenar(rango);
        var full = Ordenar(completo);
        var indice = new Dictionary<DateTime, int>();
        for (int i = 0; i < full.Count; i++) indice[full[i].Fecha.Date] = i;

        // variación diaria de cada sesión contra la sesión anterior (del historial completo)
        var diarios = new List<(DateTime Fecha, double Pct)>();
        foreach (var v in r)
            if (indice.TryGetValue(v.Fecha.Date, out int i) && i > 0 && full[i - 1].Close != 0)
                diarios.Add((v.Fecha, v.Close / full[i - 1].Close - 1));

        var maxV = r.MaxBy(x => x.High)!;
        var minV = r.MinBy(x => x.Low)!;
        double inicio = r[0].Close, fin = r[^1].Close;
        (DateTime Fecha, double Pct)? mejor = diarios.Count > 0 ? diarios.MaxBy(d => d.Pct) : null;
        (DateTime Fecha, double Pct)? peor = diarios.Count > 0 ? diarios.MinBy(d => d.Pct) : null;

        return new EstadisticasRango
        {
            Desde = r[0].Fecha, Hasta = r[^1].Fecha, Sesiones = r.Count,
            Inicio = inicio, Fin = fin, Cambio = inicio != 0 ? fin / inicio - 1 : 0,
            Maximo = maxV.High, FechaMax = maxV.Fecha, Minimo = minV.Low, FechaMin = minV.Fecha,
            Promedio = r.Average(x => x.Close),
            MejorPct = mejor?.Pct, MejorFecha = mejor?.Fecha, PeorPct = peor?.Pct, PeorFecha = peor?.Fecha,
            VolumenProm = r.Average(x => x.Volume)
        };
    }

    /// <summary>Tabla diaria, de la sesión más reciente a la más antigua.</summary>
    public static List<FilaHistorial> Filas(List<Vela> rango, List<Vela> completo)
    {
        var full = Ordenar(completo);
        var indice = new Dictionary<DateTime, int>();
        for (int i = 0; i < full.Count; i++) indice[full[i].Fecha.Date] = i;

        return Ordenar(rango).Select(v =>
        {
            double? cambio = null;
            if (indice.TryGetValue(v.Fecha.Date, out int i) && i > 0 && full[i - 1].Close != 0)
                cambio = v.Close / full[i - 1].Close - 1;
            return new FilaHistorial
            {
                Fecha = v.Fecha, Apertura = v.Open, Maximo = v.High, Minimo = v.Low,
                Cierre = v.Close, Cambio = cambio, Volumen = v.Volume,
                Valor = v.Volume * (v.High + v.Low + v.Close) / 3
            };
        }).OrderByDescending(f => f.Fecha).ToList();
    }

    /// <summary>Cuánto subió o bajó en cada periodo. "N/D" si el historial no alcanza.</summary>
    public static List<RendimientoFila> Rendimientos(List<Vela> completo)
    {
        var lista = new List<RendimientoFila>();
        if (completo.Count == 0) return lista;
        var full = Ordenar(completo);
        var ultimo = full[^1];

        foreach (var (clave, etiqueta) in Periodos)
        {
            var desde = DesdeDePeriodo(ultimo.Fecha.Date, clave);
            double? cambio = null;
            if (full[0].Fecha.Date <= desde.AddDays(7))               // el historial cubre el periodo
            {
                var baseV = full.First(v => v.Fecha.Date >= desde.Date);
                if (baseV.Close != 0) cambio = ultimo.Close / baseV.Close - 1;
            }
            lista.Add(Fila(etiqueta, cambio));
        }
        if (full[0].Close != 0) lista.Add(Fila("Todo", ultimo.Close / full[0].Close - 1));
        return lista;
    }

    private static RendimientoFila Fila(string etiqueta, double? cambio) => new()
    {
        Etiqueta = etiqueta,
        CambioTexto = Presentador.Pct(cambio),
        Tendencia = cambio is null or 0 ? 0 : (cambio > 0 ? 1 : -1)
    };
}
