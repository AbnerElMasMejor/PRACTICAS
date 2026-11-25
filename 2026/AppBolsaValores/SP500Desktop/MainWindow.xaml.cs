using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using SP500Desktop.Controls;
using SP500Desktop.Models;
using SP500Desktop.Services;

namespace SP500Desktop;

public partial class MainWindow : Window
{
    private List<Accion> _acciones = new();
    private List<FilaAccion> _filas = new();
    private Configuracion _config = new();
    private string _sectorFiltro = "Todos";
    private string _ranking = "caras";
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMinutes(5) };

    // historial de una acción
    private GraficoLinea? _grafico;
    private List<Vela> _velas = new();
    private string _simbolo = "";

    // actividad: cuántas acciones se negocian y cuánto dinero mueven
    private GraficoLinea? _graficoAct;
    private List<MuestraActividad> _muestrasHoja = new();     // las que guarda tu hoja (aunque la app estuviera cerrada)
    private readonly List<MuestraActividad> _muestrasApp = new();   // las que toma esta app mientras está abierta
    private List<MuestraActividad> _todasMuestras = new();
    private bool _actDinero = true;
    private bool _topPorDinero = false;

    private static readonly string[] FormatosFecha = { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };

    private static readonly Dictionary<string, (string Titulo, string Subtitulo)> Textos = new()
    {
        ["Panel"] = ("Panel", "Resumen del mercado"),
        ["Mercado"] = ("Mercado", "Todas las acciones del S&P 500. Clic en una columna para ordenar, doble clic en una fila para ver su historial."),
        ["Rankings"] = ("Rankings", "Las 10 acciones destacadas según el criterio que elijas. Doble clic para ver el historial."),
        ["Historial"] = ("Historial", "Cómo se movió una acción: por periodo, por días de mercado o por rango de fechas"),
        ["Actividad"] = ("Actividad", "Acciones negociadas y dinero movido hoy, y el registro de días anteriores"),
        ["Sectores"] = ("Sectores", "Comparación del precio promedio entre sectores"),
        ["Config"] = ("Configuración", "De dónde se leen los datos")
    };

    private static string RutaConfig => Path.Combine(AppContext.BaseDirectory, "config.json");

    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            _config = Configuracion.Cargar(RutaConfig);
            TxtFuente.Text = _config.Fuente;
            TxtHistorialUrl.Text = _config.HistorialUrl;
            _grafico = new GraficoLinea(CanvasGrafico);
            _graficoAct = new GraficoLinea(CanvasActividad)
            {
                MargenIzquierdo = 92,
                FormatoFecha = d => d.ToString("HH:mm"),
                FormatoEje = Presentador.Compacto,
                FormatoValor = Presentador.DineroCorto
            };
            ShowView("Panel");
            await CargarAsync(manual: false);
            _timer.Tick += async (_, _) => await CargarAsync(manual: false);   // se actualiza solo cada 5 min
            _timer.Start();
        };
    }

    // ------------------------------------------------------------ carga de la lista
    private async Task CargarAsync(bool manual)
    {
        BtnActualizar.IsEnabled = false;
        TxtEstado.Text = "Cargando…";
        try
        {
            string fuente = _config.Fuente;
            bool esUrl = fuente.StartsWith("http", StringComparison.OrdinalIgnoreCase);
            string ruta = esUrl || File.Exists(fuente) ? fuente : Path.Combine(AppContext.BaseDirectory, fuente);

            var lista = await CargadorDatos.CargarAsync(ruta);
            if (lista.Count == 0) throw new InvalidOperationException("La fuente no devolvió acciones. Revisa el enlace o el formato.");

            _acciones = lista;
            _filas = Presentador.Filas(lista);
            ConstruirChipsSectores();
            ActualizarPanel();
            ActualizarMercado();
            ActualizarRanking();
            ActualizarSectores();
            await ActualizarActividadAsync();

            TxtEstado.Text = $"Actualizado {DateTime.Now:HH:mm}\n{lista.Count} acciones cargadas";
            bool ejemplo = fuente.Contains("datos_ejemplo", StringComparison.OrdinalIgnoreCase);
            MostrarAviso(ejemplo ? "Estás viendo DATOS DE EJEMPLO inventados, no precios reales. Ve a Configuración para conectar tu Google Sheets." : null);
        }
        catch (Exception ex)
        {
            TxtEstado.Text = "No se pudo actualizar";
            MostrarAviso("No se pudieron cargar los datos: " + ex.Message);
            if (manual) MessageBox.Show(ex.Message, "Error al cargar", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            BtnActualizar.IsEnabled = true;
        }
    }

    private void MostrarAviso(string? texto)
    {
        BannerAviso.Visibility = texto is null ? Visibility.Collapsed : Visibility.Visible;
        TxtAviso.Text = texto ?? "";
    }

    // ------------------------------------------------------------ pantallas de la lista
    private void ActualizarPanel()
    {
        var k = Presentador.ResumenKpis(_acciones);
        KpiConteo.Text = k.Conteo;            KpiConteoSub.Text = k.ConteoSub;
        KpiPromedio.Text = k.Promedio;        KpiPromedioSub.Text = "de todas las acciones";
        KpiMediana.Text = Presentador.Dinero(Analizador.Resumen(_acciones).Mediana);
        KpiCara.Text = k.Cara;                KpiCaraSub.Text = k.CaraSub;
        KpiBarata.Text = k.Barata;            KpiBarataSub.Text = k.BarataSub;
        KpiSubenBajan.Text = k.SubenBajan;    KpiSubenBajanSub.Text = k.SubenBajanSub;
        ListSubidas.ItemsSource = Presentador.Ranking(_acciones, "subidas", 5);
        ListBajadas.ItemsSource = Presentador.Ranking(_acciones, "bajadas", 5);
    }

    private void ActualizarMercado()
    {
        var f = Presentador.Filtrar(_filas, _sectorFiltro, TxtBuscar.Text);
        GridMercado.ItemsSource = f;
        TxtConteo.Text = $"{f.Count} acciones";
    }

    private void ActualizarRanking() => GridRanking.ItemsSource = Presentador.Ranking(_acciones, _ranking, 10);

    private void ActualizarSectores() => ListSectores.ItemsSource = Presentador.Sectores(_acciones, 480);

    private void ConstruirChipsSectores()
    {
        var nombres = Presentador.NombresDeSectores(_acciones);
        if (!nombres.Contains(_sectorFiltro)) _sectorFiltro = "Todos";
        PanelSectores.Children.Clear();
        foreach (var s in nombres)
        {
            var chip = new RadioButton
            {
                Content = s,
                Tag = s,
                GroupName = "sector",
                Style = (Style)FindResource("ChipButton"),
                IsChecked = s == _sectorFiltro
            };
            chip.Checked += Sector_Checked;   // se conecta después de marcar el inicial
            PanelSectores.Children.Add(chip);
        }
    }

    private void ShowView(string nombre)
    {
        ViewPanel.Visibility = nombre == "Panel" ? Visibility.Visible : Visibility.Collapsed;
        ViewMercado.Visibility = nombre == "Mercado" ? Visibility.Visible : Visibility.Collapsed;
        ViewRankings.Visibility = nombre == "Rankings" ? Visibility.Visible : Visibility.Collapsed;
        ViewHistorial.Visibility = nombre == "Historial" ? Visibility.Visible : Visibility.Collapsed;
        ViewActividad.Visibility = nombre == "Actividad" ? Visibility.Visible : Visibility.Collapsed;
        ViewSectores.Visibility = nombre == "Sectores" ? Visibility.Visible : Visibility.Collapsed;
        ViewConfig.Visibility = nombre == "Config" ? Visibility.Visible : Visibility.Collapsed;
        TxtTitulo.Text = Textos[nombre].Titulo;
        TxtSubtitulo.Text = Textos[nombre].Subtitulo;
    }

    // ------------------------------------------------------------ ACTIVIDAD
    private void ActualizarEstadoMercado()
    {
        var info = MercadoHorario.Estado(DateTime.UtcNow);
        TxtMercadoPunto.Foreground = (Brush)FindResource(info.Abierto ? "UpBrush" : "MutedBrush");
        TxtMercadoTexto.Text = info.Texto;
    }

    private void LimpiarActividad()
    {
        foreach (var tb in new[] { ActVolumen, ActValor, ActTop, ActCobertura }) tb.Text = "–";
        foreach (var tb in new[] { ActVolumenSub, ActValorSub, ActTopSub, ActCoberturaSub }) tb.Text = "";
        GridTopActividad.ItemsSource = null;
        _todasMuestras = new List<MuestraActividad>();
        RedibujarActividad();
    }

    /// <summary>Se llama cada vez que se actualiza la lista (cada 5 minutos). Nunca debe romper la carga principal.</summary>
    private async Task ActualizarActividadAsync()
    {
        ActualizarEstadoMercado();

        string url = _config.HistorialUrlEfectivo;
        try
        {
            _muestrasHoja = await ClienteActividad.CargarAsync(url);
            TxtDiasInfo.Text = url == ""
                ? "Para ver los días anteriores conecta la URL de Apps Script en Configuración y activa el activador de registrarActividad (cada 15 minutos)."
                : _muestrasHoja.Count == 0 ? "Todavía no hay registro en tu hoja. Se llena con el activador registrarActividad mientras la bolsa está abierta." : "";
        }
        catch (Exception ex)
        {
            _muestrasHoja = new List<MuestraActividad>();
            TxtDiasInfo.Text = "No se pudo leer el registro de la hoja: " + ex.Message;
        }

        var r = AnalisisActividad.Resumen(_acciones);
        if (r.Volumen <= 0)
        {
            BannerActAviso.Visibility = Visibility.Visible;
            TxtActAviso.Text = "Tu hoja Precios todavía no trae el volumen. Agrega las columnas \"Volumen\" y \"Valor negociado\" (instrucciones en el README) y vuelve a publicar.";
            LimpiarActividad();
            return;
        }
        BannerActAviso.Visibility = Visibility.Collapsed;

        bool abierto = MercadoHorario.Estado(DateTime.UtcNow).Abierto;
        if (abierto) AnalisisActividad.AgregarMuestra(_muestrasApp, r, DateTime.Now);   // solo mientras se opera
        _todasMuestras = AnalisisActividad.Combinar(_muestrasHoja, _muestrasApp);

        ActVolumen.Text = Presentador.Cantidad(r.Volumen);
        ActValor.Text = Presentador.DineroCorto(r.Valor);
        var cambio = AnalisisActividad.UltimoCambio(_todasMuestras);
        if (abierto && cambio is not null && cambio.Volumen > 0)
        {
            ActVolumenSub.Text = $"+{Presentador.Cantidad(cambio.Volumen)} en los últimos {cambio.Minutos} min";
            ActValorSub.Text = $"+{Presentador.DineroCorto(cambio.Valor)} en los últimos {cambio.Minutos} min";
        }
        else
        {
            string texto = abierto ? "acumulado de hoy (se actualiza solo)" : "total del último día de mercado";
            ActVolumenSub.Text = texto;
            ActValorSub.Text = texto;
        }
        ActTop.Text = r.MasNegociada?.Symbol ?? "–";
        ActTopSub.Text = r.MasNegociada is null ? "" : $"{r.MasNegociada.Empresa} · {Presentador.Cantidad(r.MasNegociada.Volumen ?? 0)}";
        ActCobertura.Text = r.ConDato.ToString();
        ActCoberturaSub.Text = r.SinDato == 0 ? "todas con dato" : $"{r.SinDato} sin dato";

        GridTopActividad.ItemsSource = AnalisisActividad.Top(_acciones, _topPorDinero);
        GridDiasActividad.ItemsSource = AnalisisActividad.Diarios(_todasMuestras, DateTime.Today);
        RedibujarActividad();
    }

    private void RedibujarActividad()
    {
        if (_graficoAct == null) return;
        if (_actDinero) _graficoAct.FormatoValor = Presentador.DineroCorto;
        else _graficoAct.FormatoValor = Presentador.Cantidad;

        var velas = AnalisisActividad.CurvaDelDia(_todasMuestras, _actDinero);
        if (velas.Count < 2)
            TxtCurvaInfo.Text = "La curva se dibuja cuando hay al menos 2 muestras con la bolsa abierta (la app toma una cada 5 minutos y el script de tu hoja una cada 15).";
        else
            TxtCurvaInfo.Text = $"{velas.Count} muestras del {Presentador.Fecha(velas[0].Fecha)}, de {velas[0].Fecha:HH:mm} a {velas[^1].Fecha:HH:mm} (hora de tu computadora)";
        _graficoAct.Dibujar(velas);
    }

    // ------------------------------------------------------------ HISTORIAL
    private async Task ConsultarHistorialAsync(string simbolo)
    {
        simbolo = simbolo.Trim().ToUpperInvariant();
        if (simbolo == "") { TxtHistMsg.Text = "Escribe un símbolo, por ejemplo AAPL."; return; }

        BtnConsultar.IsEnabled = false;
        TxtHistMsg.Foreground = (Brush)FindResource("MutedBrush");
        TxtHistMsg.Text = $"Cargando historial de {simbolo}… (puede tardar unos segundos)";
        try
        {
            var r = await ClienteHistorial.CargarAsync(_config.HistorialUrlEfectivo, simbolo);
            if (r.Velas.Count == 0) throw new InvalidOperationException("No hay datos para ese símbolo.");

            _velas = r.Velas;
            _simbolo = simbolo;
            var acc = _acciones.FirstOrDefault(a => a.Symbol.Equals(simbolo, StringComparison.OrdinalIgnoreCase));
            TxtHistTitulo.Text = acc is null ? simbolo : $"{simbolo} · {acc.Empresa}";
            BannerHistEjemplo.Visibility = r.EsEjemplo ? Visibility.Visible : Visibility.Collapsed;
            RendimientosLista.ItemsSource = AnalisisHistorial.Rendimientos(_velas);
            PanelHistResultados.Visibility = Visibility.Visible;
            TxtHistMsg.Text = "";

            // mantener el periodo elegido; si no hay ninguno, empezar con 1 mes
            var chips = PanelPeriodos.Children.OfType<RadioButton>().ToList();
            var elegido = chips.FirstOrDefault(c => c.IsChecked == true) ?? chips.First(c => (string)c.Tag == "1M");
            if (elegido.IsChecked == true) MostrarRango(AnalisisHistorial.Preset(_velas, (string)elegido.Tag));
            else elegido.IsChecked = true;                                   // dispara Periodo_Checked
        }
        catch (Exception ex)
        {
            TxtHistMsg.Foreground = (Brush)FindResource("DownBrush");
            TxtHistMsg.Text = "No se pudo cargar: " + ex.Message;
        }
        finally
        {
            BtnConsultar.IsEnabled = true;
        }
    }

    private void MostrarRango(List<Vela> rango)
    {
        var st = AnalisisHistorial.Estadisticas(rango, _velas);
        if (st is null)
        {
            TxtHistMsg.Foreground = (Brush)FindResource("DownBrush");
            TxtHistMsg.Text = "No hay datos en ese rango (fin de semana, feriado o fuera del historial disponible).";
            return;
        }
        TxtHistMsg.Text = "";

        TxtRangoInfo.Text = $"{st.Sesiones} sesiones · {Presentador.Fecha(st.Desde)} → {Presentador.Fecha(st.Hasta)}";
        TxtDesde.Text = Presentador.Fecha(st.Desde);
        TxtHasta.Text = Presentador.Fecha(st.Hasta);

        HsCambio.Text = Presentador.Pct(st.Cambio);       Pintar(HsCambio, st.Tendencia);
        HsCambioSub.Text = $"{Presentador.Dinero(st.Inicio)} → {Presentador.Dinero(st.Fin)}";
        HsMax.Text = Presentador.Dinero(st.Maximo);       HsMaxSub.Text = Presentador.Fecha(st.FechaMax);
        HsMin.Text = Presentador.Dinero(st.Minimo);       HsMinSub.Text = Presentador.Fecha(st.FechaMin);
        HsProm.Text = Presentador.Dinero(st.Promedio);    HsPromSub.Text = "Vol. prom. " + Presentador.Volumen(st.VolumenProm);
        HsMejor.Text = Presentador.Pct(st.MejorPct);      HsMejorSub.Text = Presentador.Fecha(st.MejorFecha);
        HsPeor.Text = Presentador.Pct(st.PeorPct);        HsPeorSub.Text = Presentador.Fecha(st.PeorFecha);
        Pintar(HsMejor, st.MejorPct is null ? 0 : 1);
        Pintar(HsPeor, st.PeorPct is null ? 0 : -1);
        HsInicio.Text = Presentador.Dinero(st.Inicio);    HsInicioSub.Text = Presentador.Fecha(st.Desde);
        HsFin.Text = Presentador.Dinero(st.Fin);          HsFinSub.Text = Presentador.Fecha(st.Hasta);

        GridHistorial.ItemsSource = AnalisisHistorial.Filas(rango, _velas);
        _grafico?.Dibujar(AnalisisHistorial.Ordenar(rango));
    }

    private void Pintar(TextBlock tb, int tendencia) =>
        tb.Foreground = tendencia > 0 ? (Brush)FindResource("UpBrush")
                      : tendencia < 0 ? (Brush)FindResource("DownBrush")
                      : Brushes.White;

    private void DesmarcarPeriodos()
    {
        foreach (var rb in PanelPeriodos.Children.OfType<RadioButton>()) rb.IsChecked = false;
    }

    private static bool TryFecha(string texto, out DateTime fecha) =>
        DateTime.TryParseExact(texto.Trim(), FormatosFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha);

    private bool HayHistorial()
    {
        if (_velas.Count > 0) return true;
        TxtHistMsg.Foreground = (Brush)FindResource("DownBrush");
        TxtHistMsg.Text = "Primero escribe un símbolo y presiona Consultar.";
        return false;
    }

    private void AplicarUltimosN()
    {
        if (!HayHistorial()) return;
        if (!int.TryParse(TxtNDias.Text.Trim(), out int n) || n < 1 || n > _velas.Count)
        {
            TxtHistMsg.Foreground = (Brush)FindResource("DownBrush");
            TxtHistMsg.Text = $"Escribe un número de días entre 1 y {_velas.Count}.";
            return;
        }
        DesmarcarPeriodos();
        MostrarRango(AnalisisHistorial.UltimasSesiones(_velas, n));
    }

    private void AplicarFechas()
    {
        if (!HayHistorial()) return;
        if (!TryFecha(TxtDesde.Text, out var desde))
        {
            TxtHistMsg.Foreground = (Brush)FindResource("DownBrush");
            TxtHistMsg.Text = "Escribe la fecha 'Desde' con el formato dd/mm/aaaa, por ejemplo 15/10/2026.";
            return;
        }
        DateTime hasta;
        if (string.IsNullOrWhiteSpace(TxtHasta.Text)) hasta = _velas.Max(v => v.Fecha);
        else if (!TryFecha(TxtHasta.Text, out hasta))
        {
            TxtHistMsg.Foreground = (Brush)FindResource("DownBrush");
            TxtHistMsg.Text = "Escribe la fecha 'Hasta' con el formato dd/mm/aaaa, por ejemplo 04/11/2026.";
            return;
        }
        DesmarcarPeriodos();
        MostrarRango(AnalisisHistorial.Rango(_velas, desde, hasta));
    }

    // ------------------------------------------------------------ eventos
    private void Nav_Checked(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded) return;      // se dispara durante InitializeComponent
        if (sender is RadioButton rb && rb.Tag is string nombre)
        {
            ShowView(nombre);
            if (nombre == "Historial" && _velas.Count == 0) TxtSimbolo.Focus();
            if (nombre == "Actividad") ActualizarEstadoMercado();
        }
    }

    private void ActMetrica_Checked(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded) return;
        if (sender is RadioButton rb && rb.Tag is string t) { _actDinero = t == "dinero"; RedibujarActividad(); }
    }

    private void ActTop_Checked(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded) return;
        if (sender is RadioButton rb && rb.Tag is string t)
        {
            _topPorDinero = t == "dinero";
            GridTopActividad.ItemsSource = AnalisisActividad.Top(_acciones, _topPorDinero);
        }
    }

    private void Sector_Checked(object sender, RoutedEventArgs e)
    {
        if (sender is RadioButton rb && rb.Tag is string s) { _sectorFiltro = s; ActualizarMercado(); }
    }

    private void Rank_Checked(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded) return;
        if (sender is RadioButton rb && rb.Tag is string t) { _ranking = t; ActualizarRanking(); }
    }

    private void TxtBuscar_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!IsLoaded) return;
        ActualizarMercado();
    }

    private static T? Ancestro<T>(DependencyObject? d) where T : DependencyObject
    {
        while (d != null)
        {
            if (d is T t) return t;
            d = (d is Visual || d is System.Windows.Media.Media3D.Visual3D)
                ? VisualTreeHelper.GetParent(d)
                : LogicalTreeHelper.GetParent(d);
        }
        return null;
    }

    /// <summary>Doble clic en una fila de Mercado o Rankings: abre su historial.</summary>
    private void Grid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        var fila = Ancestro<DataGridRow>(e.OriginalSource as DependencyObject);
        if (fila?.Item is FilaAccion f)
        {
            TxtSimbolo.Text = f.Symbol;
            NavHistorial.IsChecked = true;                    // cambia a la pantalla Historial
            _ = ConsultarHistorialAsync(f.Symbol);
        }
    }

    private async void BtnConsultar_Click(object sender, RoutedEventArgs e) => await ConsultarHistorialAsync(TxtSimbolo.Text);

    private async void TxtSimbolo_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) await ConsultarHistorialAsync(TxtSimbolo.Text);
    }

    private void Periodo_Checked(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded || _velas.Count == 0) return;
        if (sender is RadioButton rb && rb.Tag is string clave) MostrarRango(AnalisisHistorial.Preset(_velas, clave));
    }

    private void BtnUltimosN_Click(object sender, RoutedEventArgs e) => AplicarUltimosN();
    private void TxtNDias_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) AplicarUltimosN(); }
    private void BtnFechas_Click(object sender, RoutedEventArgs e) => AplicarFechas();
    private void TxtFechas_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) AplicarFechas(); }

    private async void BtnActualizar_Click(object sender, RoutedEventArgs e) => await CargarAsync(manual: true);

    private async void BtnGuardarFuente_Click(object sender, RoutedEventArgs e)
    {
        string nueva = TxtFuente.Text.Trim();
        if (nueva == "") { TxtConfigMsg.Text = "Escribe un enlace o un nombre de archivo para la lista de acciones."; return; }
        _config.Fuente = nueva;
        _config.HistorialUrl = TxtHistorialUrl.Text.Trim();
        _velas = new List<Vela>();                           // el historial anterior ya no aplica
        PanelHistResultados.Visibility = Visibility.Collapsed;
        try
        {
            _config.Guardar(RutaConfig);
            TxtConfigMsg.Text = "Configuración guardada. Cargando…";
        }
        catch (Exception ex)
        {
            TxtConfigMsg.Text = "Se usará en esta sesión, pero no se pudo guardar en config.json: " + ex.Message;
        }
        await CargarAsync(manual: true);
        if (TxtConfigMsg.Text.EndsWith("Cargando…")) TxtConfigMsg.Text = "Listo.";
    }
}
