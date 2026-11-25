using System;
using System.Collections.Generic;
using System.Linq;
using SP500Desktop.Models;

namespace SP500Desktop.Services;

/// <summary>Convierte los cierres en coordenadas para dibujar la línea (sin depender de WPF).</summary>
public static class Grafico
{
    /// <summary>X de 0 a ancho; Y de 0 (arriba, valor más alto) a alto (abajo).</summary>
    public static DatosGrafico Calcular(IReadOnlyList<Vela> velas, double ancho, double alto, int marcas = 5)
    {
        var puntos = new List<PuntoGrafico>();
        if (velas.Count == 0) return new DatosGrafico(puntos, 0, 0, new List<double>());

        double min = velas.Min(v => v.Close), max = velas.Max(v => v.Close);
        double margen = (max - min) * 0.08;
        if (margen == 0) margen = Math.Max(Math.Abs(max) * 0.01, 0.01);     // línea plana
        double lo = min - margen, hi = max + margen;

        int n = velas.Count;
        for (int i = 0; i < n; i++)
        {
            double x = n == 1 ? ancho / 2 : (double)i / (n - 1) * ancho;
            double y = (hi - velas[i].Close) / (hi - lo) * alto;
            puntos.Add(new PuntoGrafico(x, y, velas[i].Fecha, velas[i].Close));
        }
        var lineas = Enumerable.Range(0, marcas).Select(k => lo + (hi - lo) * k / (marcas - 1)).ToList();
        return new DatosGrafico(puntos, lo, hi, lineas);
    }
}
