using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using SP500Desktop.Models;
using SP500Desktop.Services;

namespace SP500Desktop.Controls;

/// <summary>Dibuja una línea de precios sobre un Canvas, con guía y etiqueta al pasar el mouse.</summary>
public class GraficoLinea
{
    private const double MDer = 18, MSup = 16, MInf = 30;
    private double MIzq => MargenIzquierdo;
    private readonly Canvas _canvas;
    private List<Vela> _velas = new();
    private List<PuntoGrafico> _puntos = new();
    private double _pw, _ph;
    private Line? _guia;
    private Ellipse? _punto;
    private Border? _tip;
    private TextBlock? _tipTexto;

    // Se pueden cambiar para otros gráficos (por ejemplo horas en vez de fechas, o cantidades en vez de precios)
    public double MargenIzquierdo { get; set; } = 66;
    public Func<DateTime, string> FormatoFecha { get; set; } = d => Presentador.Fecha(d);
    public Func<double, string> FormatoValor { get; set; } = v => Presentador.Dinero(v);
    public Func<double, string> FormatoEje { get; set; } = v => v.ToString("N2", CultureInfo.InvariantCulture);

    public GraficoLinea(Canvas canvas)
    {
        _canvas = canvas;
        _canvas.SizeChanged += (_, _) => Redibujar();
        _canvas.MouseMove += AlMover;
        _canvas.MouseLeave += (_, _) => OcultarGuia();
    }

    public void Dibujar(List<Vela> velas)
    {
        _velas = velas;
        Redibujar();
    }

    private Brush Recurso(string nombre, Brush alternativa) => _canvas.TryFindResource(nombre) as Brush ?? alternativa;

    private TextBlock Etiqueta(string texto, double x, double y, Brush color, double ancho = double.NaN, TextAlignment alinear = TextAlignment.Left)
    {
        var tb = new TextBlock { Text = texto, Foreground = color, FontSize = 11, TextAlignment = alinear };
        if (!double.IsNaN(ancho)) tb.Width = ancho;
        Canvas.SetLeft(tb, x);
        Canvas.SetTop(tb, y);
        _canvas.Children.Add(tb);
        return tb;
    }

    private void Redibujar()
    {
        _canvas.Children.Clear();
        _guia = null; _punto = null; _tip = null; _tipTexto = null;
        _puntos = new List<PuntoGrafico>();

        double w = _canvas.ActualWidth, h = _canvas.ActualHeight;
        if (w < 140 || h < 90) return;

        var muted = Recurso("MutedBrush", Brushes.Gray);
        if (_velas.Count < 2)
        {
            Etiqueta("Se necesitan al menos 2 sesiones para dibujar el gráfico", MIzq, h / 2 - 8, muted);
            return;
        }

        _pw = w - MIzq - MDer;
        _ph = h - MSup - MInf;
        var datos = Grafico.Calcular(_velas, _pw, _ph);
        _puntos = datos.Puntos;

        bool sube = _velas[^1].Close >= _velas[0].Close;
        var trazo = Recurso(sube ? "UpBrush" : "DownBrush", Brushes.DodgerBlue) as SolidColorBrush ?? Brushes.DodgerBlue;
        var c = trazo.Color;

        // líneas horizontales y precios del eje Y
        var linea = Recurso("LineBrush", Brushes.DimGray);
        foreach (double marca in datos.Marcas)
        {
            double y = MSup + (datos.Max - marca) / (datos.Max - datos.Min) * _ph;
            _canvas.Children.Add(new Line
            {
                X1 = MIzq, X2 = MIzq + _pw, Y1 = y, Y2 = y,
                Stroke = linea, StrokeThickness = 1, StrokeDashArray = new DoubleCollection { 3, 4 }
            });
            Etiqueta(FormatoEje(marca), 0, y - 8, muted, MIzq - 8, TextAlignment.Right);
        }

        // fechas del eje X (primera, del medio y última)
        double yFecha = MSup + _ph + 8;
        var primera = Etiqueta(FormatoFecha(_velas[0].Fecha), MIzq, yFecha, muted);
        var medio = Etiqueta(FormatoFecha(_velas[_velas.Count / 2].Fecha), 0, yFecha, muted);
        var ultima = Etiqueta(FormatoFecha(_velas[^1].Fecha), 0, yFecha, muted);
        medio.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        ultima.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        Canvas.SetLeft(medio, MIzq + _pw / 2 - medio.DesiredSize.Width / 2);
        Canvas.SetLeft(ultima, MIzq + _pw - ultima.DesiredSize.Width);

        // área sombreada debajo de la línea
        var puntosLinea = new PointCollection(_puntos.Select(p => new Point(MIzq + p.X, MSup + p.Y)));
        var area = new PointCollection(puntosLinea)
        {
            new Point(MIzq + _puntos[^1].X, MSup + _ph),
            new Point(MIzq + _puntos[0].X, MSup + _ph)
        };
        _canvas.Children.Add(new Polygon
        {
            Points = area,
            Fill = new LinearGradientBrush(Color.FromArgb(0x66, c.R, c.G, c.B), Color.FromArgb(0x00, c.R, c.G, c.B), 90)
        });

        // la línea de precios
        _canvas.Children.Add(new Polyline
        {
            Points = puntosLinea, Stroke = trazo, StrokeThickness = 2, StrokeLineJoin = PenLineJoin.Round
        });

        // elementos de la guía (ocultos hasta que pasa el mouse)
        _guia = new Line { Stroke = muted, StrokeThickness = 1, Visibility = Visibility.Collapsed, IsHitTestVisible = false };
        _punto = new Ellipse { Width = 9, Height = 9, Fill = trazo, Stroke = Brushes.White, StrokeThickness = 2, Visibility = Visibility.Collapsed, IsHitTestVisible = false };
        _tipTexto = new TextBlock { Foreground = Brushes.White, FontSize = 12, FontWeight = FontWeights.SemiBold };
        _tip = new Border
        {
            Background = Recurso("CardBrush", Brushes.Black), BorderBrush = linea, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6), Padding = new Thickness(8, 4, 8, 4),
            Child = _tipTexto, Visibility = Visibility.Collapsed, IsHitTestVisible = false
        };
        _canvas.Children.Add(_guia);
        _canvas.Children.Add(_punto);
        _canvas.Children.Add(_tip);
    }

    private void AlMover(object sender, MouseEventArgs e)
    {
        if (_puntos.Count == 0 || _guia == null || _punto == null || _tip == null || _tipTexto == null) return;

        double x = e.GetPosition(_canvas).X - MIzq;
        if (x < 0 || x > _pw) { OcultarGuia(); return; }

        int i = (int)Math.Round(x / _pw * (_puntos.Count - 1));
        i = Math.Max(0, Math.Min(_puntos.Count - 1, i));
        var p = _puntos[i];
        double px = MIzq + p.X, py = MSup + p.Y;

        _guia.X1 = px; _guia.X2 = px; _guia.Y1 = MSup; _guia.Y2 = MSup + _ph;
        Canvas.SetLeft(_punto, px - 4.5);
        Canvas.SetTop(_punto, py - 4.5);
        _tipTexto.Text = $"{FormatoFecha(p.Fecha)}   {FormatoValor(p.Valor)}";

        _tip.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        double ancho = _tip.DesiredSize.Width;
        double izq = px + 12;
        if (izq + ancho > _canvas.ActualWidth - 4) izq = px - 12 - ancho;
        Canvas.SetLeft(_tip, Math.Max(4, izq));
        Canvas.SetTop(_tip, Math.Max(2, py - 38));

        _guia.Visibility = _punto.Visibility = _tip.Visibility = Visibility.Visible;
    }

    private void OcultarGuia()
    {
        if (_guia != null) _guia.Visibility = Visibility.Collapsed;
        if (_punto != null) _punto.Visibility = Visibility.Collapsed;
        if (_tip != null) _tip.Visibility = Visibility.Collapsed;
    }
}
