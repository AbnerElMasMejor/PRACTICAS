using System;

namespace SP500Desktop.Models;

/// <summary>Un día de mercado (una "vela"): apertura, máximo, mínimo, cierre y volumen.</summary>
public record Vela(DateTime Fecha, double Open, double High, double Low, double Close, double Volume);

public record ResultadoHistorial(System.Collections.Generic.List<Vela> Velas, bool EsEjemplo);

public class EstadisticasRango
{
    public DateTime Desde { get; init; }
    public DateTime Hasta { get; init; }
    public int Sesiones { get; init; }
    public double Inicio { get; init; }
    public double Fin { get; init; }
    public double Cambio { get; init; }                 // fracción
    public double Maximo { get; init; }
    public DateTime FechaMax { get; init; }
    public double Minimo { get; init; }
    public DateTime FechaMin { get; init; }
    public double Promedio { get; init; }
    public double? MejorPct { get; init; }
    public DateTime? MejorFecha { get; init; }
    public double? PeorPct { get; init; }
    public DateTime? PeorFecha { get; init; }
    public double VolumenProm { get; init; }
    public int Tendencia => Cambio > 0 ? 1 : (Cambio < 0 ? -1 : 0);
}

/// <summary>Fila de la tabla diaria. Cambio = variación contra el cierre de la sesión anterior.</summary>
public class FilaHistorial
{
    public DateTime Fecha { get; init; }
    public double Apertura { get; init; }
    public double Maximo { get; init; }
    public double Minimo { get; init; }
    public double Cierre { get; init; }
    public double? Cambio { get; init; }
    public double Volumen { get; init; }
    /// <summary>Dinero negociado estimado: volumen x precio típico del día (máx + mín + cierre) / 3.</summary>
    public double Valor { get; init; }
    public string CambioTexto => SP500Desktop.Services.Presentador.Pct(Cambio);
    public int Tendencia => Cambio is null or 0 ? 0 : (Cambio > 0 ? 1 : -1);
}

public class RendimientoFila
{
    public string Etiqueta { get; init; } = "";
    public string CambioTexto { get; init; } = "";
    public int Tendencia { get; init; }
}

public record PuntoGrafico(double X, double Y, DateTime Fecha, double Valor);
public record DatosGrafico(System.Collections.Generic.List<PuntoGrafico> Puntos, double Min, double Max,
                           System.Collections.Generic.List<double> Marcas);
