using System;
using System.Collections.Generic;
using SP500Desktop.Models;

namespace SP500Desktop.Services;

/// <summary>Historial INVENTADO (caminata aleatoria) para probar la pantalla sin conectar nada.</summary>
public static class HistorialEjemplo
{
    public static List<Vela> Generar(string simbolo, int anios = 5)
    {
        int semilla = 17;
        foreach (char c in simbolo.ToUpperInvariant()) semilla = semilla * 31 + c;   // estable (no usa GetHashCode)
        var rnd = new Random(semilla);
        double precio = 20 + Math.Abs(semilla % 400);

        var velas = new List<Vela>();
        DateTime hoy = DateTime.Today;
        for (DateTime d = hoy.AddYears(-anios); d <= hoy; d = d.AddDays(1))
        {
            if (d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday) continue;
            double u1 = 1.0 - rnd.NextDouble(), u2 = rnd.NextDouble();
            double z = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
            double abre = precio;
            precio = Math.Max(1, precio * (1 + 0.0004 + 0.016 * z));
            double alto = Math.Max(abre, precio) * (1 + rnd.NextDouble() * 0.01);
            double bajo = Math.Min(abre, precio) * (1 - rnd.NextDouble() * 0.01);
            velas.Add(new Vela(d, Math.Round(abre, 2), Math.Round(alto, 2), Math.Round(bajo, 2),
                               Math.Round(precio, 2), Math.Round(2_000_000 + rnd.NextDouble() * 30_000_000)));
        }
        return velas;
    }
}
