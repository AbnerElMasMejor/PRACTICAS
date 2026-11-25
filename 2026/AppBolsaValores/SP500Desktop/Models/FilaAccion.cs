using SP500Desktop.Services;
namespace SP500Desktop.Models;

/// <summary>Fila lista para mostrar en la interfaz (sin dependencias de WPF).</summary>
public class FilaAccion
{
    public int Rank { get; init; }
    public string Symbol { get; init; } = "";
    public string Empresa { get; init; } = "";
    public string Sector { get; init; } = "";
    public double? Precio { get; init; }
    public double? Cambio { get; init; }          // fracción: 0.0125 = +1.25 %
    public string CambioTexto => Presentador.Pct(Cambio);
    /// <summary>1 = sube, -1 = baja, 0 = sin cambio o sin dato (la interfaz lo usa para colorear).</summary>
    public int Tendencia => Cambio is null or 0 ? 0 : (Cambio > 0 ? 1 : -1);
}

public class SectorFila
{
    public string Nombre { get; init; } = "";
    public string Detalle { get; init; } = "";
    public double BarWidth { get; init; }
    public string PrecioTexto { get; init; } = "";
    public string CambioTexto { get; init; } = "";
    public int Tendencia { get; init; }
}

public record Kpis(string Conteo, string ConteoSub, string Promedio, string Mediana,
                   string Cara, string CaraSub, string Barata, string BarataSub,
                   string SubenBajan, string SubenBajanSub);
