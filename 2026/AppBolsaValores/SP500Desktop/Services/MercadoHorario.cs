using System;
using SP500Desktop.Models;

namespace SP500Desktop.Services;

/// <summary>
/// Dice si la bolsa de Nueva York está abierta: lunes a viernes, 9:30 a 16:00 hora de Nueva York.
/// No conoce los feriados (ese día dirá "abierta" aunque no haya operaciones).
/// </summary>
public static class MercadoHorario
{
    private const int OffsetGuatemala = -6;                      // Guatemala no cambia de hora

    private static DateTime NDomingo(int anio, int mes, int n)
    {
        var d = new DateTime(anio, mes, 1);
        while (d.DayOfWeek != DayOfWeek.Sunday) d = d.AddDays(1);
        return d.AddDays(7 * (n - 1));
    }

    /// <summary>Horario de verano de EE. UU.: 2.º domingo de marzo a 1.er domingo de noviembre.</summary>
    public static bool EsHorarioDeVerano(DateTime utc)
    {
        var inicio = NDomingo(utc.Year, 3, 2).AddHours(7);        // 2:00 a. m. EST = 07:00 UTC
        var fin = NDomingo(utc.Year, 11, 1).AddHours(6);          // 2:00 a. m. EDT = 06:00 UTC
        return utc >= inicio && utc < fin;
    }

    public static int OffsetNY(DateTime utc) => EsHorarioDeVerano(utc) ? -4 : -5;

    public static DateTime AHoraNY(DateTime utc) => utc.AddHours(OffsetNY(utc));

    private static bool Laborable(DateTime d) => d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday;

    private static string HoraGT(DateTime ny, int h, int m, int offsetNY)
    {
        var gt = new DateTime(ny.Year, ny.Month, ny.Day, h, m, 0).AddHours(OffsetGuatemala - offsetNY);
        return gt.ToString("HH:mm");
    }

    public static InfoMercado Estado(DateTime utc)
    {
        int off = OffsetNY(utc);
        var ny = AHoraNY(utc);
        var hora = ny.TimeOfDay;
        bool abierto = Laborable(ny) && hora >= new TimeSpan(9, 30, 0) && hora < new TimeSpan(16, 0, 0);

        if (abierto)
            return new InfoMercado(true, $"Mercado ABIERTO · cierra a las {HoraGT(ny, 16, 0, off)} (hora de Guatemala). Las cantidades se van sumando durante el día.");

        // próxima apertura: hoy si aún no abre, si no el siguiente día laborable
        var dia = ny.Date;
        if (!(Laborable(ny) && hora < new TimeSpan(9, 30, 0))) dia = dia.AddDays(1);
        while (!Laborable(dia)) dia = dia.AddDays(1);
        string cuando = dia == ny.Date ? "hoy" : (dia == ny.Date.AddDays(1) ? "mañana" : DiaSemana(dia));
        return new InfoMercado(false, $"Mercado CERRADO · abre {cuando} a las {HoraGT(dia, 9, 30, off)} (hora de Guatemala). Se muestran los totales finales del último día.");
    }

    private static string DiaSemana(DateTime d) => d.DayOfWeek switch
    {
        DayOfWeek.Monday => "el lunes", DayOfWeek.Tuesday => "el martes", DayOfWeek.Wednesday => "el miércoles",
        DayOfWeek.Thursday => "el jueves", DayOfWeek.Friday => "el viernes", DayOfWeek.Saturday => "el sábado",
        _ => "el domingo"
    };
}
