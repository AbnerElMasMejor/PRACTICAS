using System;
using System.Collections.Generic;
using System.Linq;
using SP500Desktop.Models;

namespace SP500Desktop.Services;

/// <summary>Cuántas acciones se negociaron y cuánto dinero movieron (suma de las 503 acciones).</summary>
public static class AnalisisActividad
{
    public static ResumenActividad Resumen(List<Accion> acciones)
    {
        var con = acciones.Where(a => a.Volumen.HasValue && a.Volumen > 0).ToList();
        double vol = con.Sum(a => a.Volumen!.Value);
        double val = con.Sum(a => a.Valor ?? (a.Precio.HasValue ? a.Volumen!.Value * a.Precio.Value : 0));
        return new ResumenActividad(vol, val, con.Count, acciones.Count - con.Count, con.MaxBy(a => a.Volumen));
    }

    public static List<FilaActividad> Top(List<Accion> acciones, bool porDinero, int n = 10)
    {
        var con = acciones.Where(a => a.Volumen.HasValue && a.Volumen > 0)
                          .Select(a => (A: a, Val: a.Valor ?? (a.Precio.HasValue ? a.Volumen!.Value * a.Precio.Value : 0)));
        var orden = porDinero ? con.OrderByDescending(x => x.Val) : con.OrderByDescending(x => x.A.Volumen);
        int i = 0;
        return orden.Take(n).Select(x => new FilaActividad
        {
            Rank = ++i, Symbol = x.A.Symbol, Empresa = x.A.Empresa, Volumen = x.A.Volumen!.Value, Valor = x.Val
        }).ToList();
    }

    /// <summary>Guarda una muestra solo si los totales cambiaron (así la lista refleja cuánto "se va sumando").</summary>
    public static void AgregarMuestra(List<MuestraActividad> lista, ResumenActividad r, DateTime ahora)
    {
        if (r.Volumen <= 0) return;
        if (lista.Count > 0 && lista[^1].Volumen == r.Volumen && lista[^1].Valor == r.Valor) return;
        lista.Add(new MuestraActividad(ahora, r.Volumen, r.Valor, r.ConDato));
    }

    /// <summary>Junta las muestras de la hoja y las de la app, sin repetir las del mismo día con los mismos totales.</summary>
    public static List<MuestraActividad> Combinar(IEnumerable<MuestraActividad> hoja, IEnumerable<MuestraActividad> app) =>
        hoja.Concat(app).OrderBy(m => m.Hora)
            .GroupBy(m => (m.Hora.Date, m.Volumen, m.Valor)).Select(g => g.First())
            .OrderBy(m => m.Hora).ToList();

    /// <summary>La curva del día más reciente. Se reutiliza el gráfico de líneas: el valor va en "Close".</summary>
    public static List<Vela> CurvaDelDia(List<MuestraActividad> todas, bool dinero)
    {
        if (todas.Count == 0) return new List<Vela>();
        var dia = todas.Max(m => m.Hora.Date);
        return todas.Where(m => m.Hora.Date == dia).OrderBy(m => m.Hora).Select(m =>
        {
            double v = dinero ? m.Valor : m.Volumen;
            return new Vela(m.Hora, v, v, v, v, 0);
        }).ToList();
    }

    /// <summary>Cuánto subieron los totales entre las dos últimas muestras del mismo día.</summary>
    public static CambioReciente? UltimoCambio(List<MuestraActividad> todas)
    {
        if (todas.Count < 2) return null;
        var o = todas.OrderBy(m => m.Hora).ToList();
        var ult = o[^1]; var ant = o[^2];
        if (ult.Hora.Date != ant.Hora.Date) return null;
        return new CambioReciente(ult.Volumen - ant.Volumen, ult.Valor - ant.Valor,
                                  Math.Max(1, (int)Math.Round((ult.Hora - ant.Hora).TotalMinutes)));
    }

    /// <summary>Un total por día (el último de cada día, porque lo acumulado solo crece), del más reciente al más antiguo.</summary>
    public static List<FilaDia> Diarios(List<MuestraActividad> todas, DateTime hoy)
    {
        var dias = todas.GroupBy(m => m.Hora.Date)
                        .Select(g => (Fecha: g.Key, M: g.OrderByDescending(x => x.Volumen).First()))
                        .OrderBy(x => x.Fecha).ToList();
        var filas = new List<FilaDia>();
        for (int i = 0; i < dias.Count; i++)
        {
            bool esHoy = dias[i].Fecha == hoy.Date;
            double? cambio = null;
            if (!esHoy && i > 0 && dias[i - 1].M.Valor > 0)
                cambio = dias[i].M.Valor / dias[i - 1].M.Valor - 1;
            filas.Add(new FilaDia { Fecha = dias[i].Fecha, EsHoy = esHoy, Volumen = dias[i].M.Volumen, Valor = dias[i].M.Valor, CambioValor = cambio });
        }
        filas.Reverse();
        return filas;
    }
}
