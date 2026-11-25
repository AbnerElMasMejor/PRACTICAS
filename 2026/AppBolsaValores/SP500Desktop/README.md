# S&P 500 Monitor - aplicación de escritorio (WPF / .NET 8)

Aplicación para Windows con tema oscuro que lee tu Google Sheets.

## Pantallas
- **Panel**: resumen del mercado, mayores subidas y bajadas.
- **Mercado**: las 503 acciones con búsqueda, filtro por sector y orden por columna.
- **Rankings**: Top 10 más caras, más baratas, mayores subidas y bajadas.
- **Historial** (nuevo): cómo se movió UNA acción en el tiempo.
  - Periodos: 1 semana, 1 mes, 3 meses, 6 meses, 1 año, 5 años, todo.
  - Últimos N días de mercado (2, 3, 4...).
  - Rango de fechas (Desde / Hasta, formato dd/mm/aaaa).
  - Gráfico de línea (pasa el mouse para ver fecha y precio), estadísticas, rendimiento por periodo y tabla diaria.
  - Atajo: doble clic en una fila de Mercado o Rankings abre su historial.
- **Actividad** (nuevo): cuántas acciones se negocian y cuánto dinero mueven.
  - Estado de la bolsa (abierta o cerrada, con la hora de Guatemala). Mientras está abierta, los totales se van sumando
    y la app los actualiza sola cada 5 minutos ("+X millones en los últimos N min").
  - Curva de cómo se acumula en el día (dinero o acciones), las 10 más negociadas y el registro de días anteriores.
- **Sectores**: precio promedio por sector.
- **Configuración**: de dónde se leen los datos.

## Requisitos
- Windows 10 u 11 y .NET 8 SDK (o Visual Studio 2022 con "Desarrollo de escritorio con .NET").

## Ejecutar
Visual Studio: abre `SP500Desktop.csproj` y presiona F5. O en terminal: `dotnet run`.
La primera vez usa datos de EJEMPLO inventados (lista e historial).

## Conectar tu Google Sheets
1. **Lista de acciones**: hoja Precios publicada como CSV (Archivo > Compartir > Publicar en la Web,
   elegir la hoja Precios y formato .csv), o la URL /exec del script.
2. **Historial real**: pega `AppsScript_Completo.js` en Extensiones > Apps Script (reemplaza todo) y:
   - Implementar > **Nueva implementación** > Aplicación web
     (Ejecutar como: Yo, Quién tiene acceso: Cualquier persona). Autoriza los permisos.
   - Copia la URL que termina en `/exec`.
   - Si ya tenías una implementación: Implementar > Administrar implementaciones > lápiz >
     Versión: **Nueva versión** > Implementar. (Si no, sigue corriendo el código viejo.)
3. En la app: **Configuración**. Pega el CSV (o la URL /exec) en "Lista de acciones" y la URL /exec en
   "URL de Apps Script para el HISTORIAL". Guardar y cargar.

## Cómo funciona el historial
La app pide a tu hoja hasta 5 años de datos diarios de la acción (una sola consulta, unos segundos) y calcula
todo lo demás localmente, así cambiar de periodo o de fechas es instantáneo. El script usa una hoja auxiliar
llamada `_historial_tmp` (puedes ignorarla) y guarda cada consulta 10 minutos en caché.

## Estructura
- `MainWindow.xaml` / `.xaml.cs`: ventana y eventos. `App.xaml`: colores y estilos.
- `Controls/GraficoLinea.cs`: gráfico de línea.
- `Services/`: CargadorDatos, Analizador, Presentador, ClienteHistorial, AnalisisHistorial, Grafico, Configuracion.
- `Models/`: clases de datos.
- `AppsScript_Completo.js`: script para tu Google Sheets.

## Notas
- Los valores N/D se ignoran en los cálculos.
- "Últimos N días" cuenta días de mercado (sesiones), no días del calendario.
- Es una herramienta de análisis, no una recomendación de inversión: el rendimiento pasado no garantiza el futuro.

## Actividad: cómo activarla (4 pasos)
"Acciones negociadas" = cuántas acciones cambiaron de dueño (cada venta tiene un comprador). "Dinero negociado" = cuánto
dinero movieron esas operaciones, estimado como acciones x precio. No son ganancias de las empresas.

1. **Hoja Precios**: agrega dos columnas con estos encabezados exactos en la fila 1 (al final, por ejemplo K y L):
   - K1 = `Volumen`      K2 = `=IFERROR(GOOGLEFINANCE(A2;"volume");"N/D")`
   - L1 = `Valor negociado`      L2 = `=IFERROR(K2*D2;"N/D")`
   (si tu hoja usa comas en vez de punto y coma, cámbialas). Arrastra las dos fórmulas hasta la fila 504.
   La app y el script buscan las columnas por su nombre, así que pueden estar en cualquier posición.
2. **Apps Script**: reemplaza todo con `AppsScript_Completo.js`, guarda y publica **Nueva versión**
   (Implementar > Administrar implementaciones > lápiz > Nueva versión). La URL /exec no cambia.
3. **Activadores** (reloj de Apps Script > Añadir activador):
   - `registrarActividad`: Basado en tiempo > Temporizador de minutos > **Cada 15 minutos** (nuevo).
   - `guardarCierreDiario`: Temporizador diario, 17:00 a 18:00 (ya lo tenías; ahora también llena la hoja `Registro`).
4. La hoja Precios ya publicada como CSV incluye las columnas nuevas sola. En la app presiona Actualizar datos.

El script crea solo dos hojas: `Actividad` (totales cada 15 min mientras la bolsa abre; la última fila del día es el total del día)
y `Registro` (una fila por acción y por día: precio, volumen y valor). Ya no se necesita nada más.

## Limitaciones
- Los datos de Google tienen hasta ~20 minutos de retraso, y la app los lee cada 5 min.
- El dinero es una estimación (acciones x precio actual), no la suma exacta de cada operación.
- La app no conoce los feriados de la bolsa: ese día dirá "abierta" aunque no haya operaciones (los totales no cambian).
