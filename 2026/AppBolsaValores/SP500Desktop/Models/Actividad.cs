using System;

namespace SP500Desktop.Models;

/// <summary>Una foto de los totales del mercado en un momento (volumen acumulado del día).</summary>
public record MuestraActividad(DateTime Hora, double Volumen, double Valor, int Acciones);

public record ResumenActividad(double Volumen, double Valor, int ConDato, int SinDato, Accion? MasNegociada);

public record InfoMercado(bool Abierto, string Texto);

public record CambioReciente(double Volumen, double Valor, int Minutos);

/// <summary>Fila de los "más negociadas".</summary>
public class FilaActividad
{
    public int Rank { get; init; }
    public string Symbol { get; init; } = "";
    public string Empresa { get; init; } = "";
    public double Volumen { get; init; }
    public double Valor { get; init; }
    public string VolumenTexto => SP500Desktop.Services.Presentador.Cantidad(Volumen);
    public string ValorTexto => SP500Desktop.Services.Presentador.DineroCorto(Valor);
}

/// <summary>Total de un día completo (o en curso) en el registro.</summary>
public class FilaDia
{
    public DateTime Fecha { get; init; }
    public bool EsHoy { get; init; }
    public double Volumen { get; init; }
    public double Valor { get; init; }
    public double? CambioValor { get; init; }          // contra el día anterior (solo días ya terminados)
    public string FechaTexto => SP500Desktop.Services.Presentador.Fecha(Fecha) + (EsHoy ? "  (hoy)" : "");
    public string VolumenTexto => SP500Desktop.Services.Presentador.Cantidad(Volumen);
    public string ValorTexto => SP500Desktop.Services.Presentador.DineroCorto(Valor);
    public string CambioTexto => EsHoy ? "en curso" : SP500Desktop.Services.Presentador.Pct(CambioValor);
    public int Tendencia => EsHoy || CambioValor is null or 0 ? 0 : (CambioValor > 0 ? 1 : -1);
}
