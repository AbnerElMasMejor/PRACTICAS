/**
 * SCRIPT COMPLETO PARA TU GOOGLE SHEETS
 * Extensiones > Apps Script > borra todo lo que haya y pega este archivo completo.
 *
 * Contiene:
 *  1) guardarCierreDiario(): guarda cada día el cierre en la hoja "Historial" y, por acción, precio/volumen/valor
 *     en la hoja "Registro" (activador diario de las 5 pm).
 *  1b) registrarActividad(): cada 15 min, mientras la bolsa está abierta, guarda los totales de acciones
 *     negociadas y dinero negociado en la hoja "Actividad" (activador cada 15 minutos).
 *  2) doGet(): mini API para la aplicación de escritorio:
 *       - sin parámetros                      -> lista de precios (hoja "Precios")
 *       - ?accion=historial&symbol=AAPL       -> historial diario de hasta 5 años
 *       - ?accion=actividad                   -> registro de actividad (hoja "Actividad")
 */

// ---------------------------------------------------------------- 1) CIERRE DIARIO
function guardarCierreDiario() {
  const ss = SpreadsheetApp.getActiveSpreadsheet();
  const precios = ss.getSheetByName("Precios");
  const historial = ss.getSheetByName("Historial");
  const tz = Session.getScriptTimeZone();
  const hoy = new Date();

  // No guardar sábado ni domingo
  const dia = Number(Utilities.formatDate(hoy, tz, "u")); // 1=lunes ... 7=domingo
  if (dia >= 6) { Logger.log("Fin de semana: no se guarda."); return; }

  SpreadsheetApp.flush();
  const n = precios.getLastRow() - 1;
  const nuevos = precios.getRange(2, 4, n, 1).getValues();

  // Si casi ninguno es número, los precios no cargaron
  const validos = nuevos.filter(f => typeof f[0] === "number").length;
  if (validos < n * 0.8) { Logger.log("Precios sin cargar: no se guarda."); return; }

  // Siguiente columna libre en Historial (desde la C)
  let col = 3;
  while (historial.getRange(5, col).getValue() !== "") col++;

  // Si son iguales a la columna anterior (feriado o ya guardado hoy), no guardar
  if (col > 3) {
    const previos = historial.getRange(5, col - 1, n, 1).getValues();
    let iguales = 0;
    for (let i = 0; i < n; i++) if (nuevos[i][0] === previos[i][0]) iguales++;
    if (iguales > n * 0.95) { Logger.log("Datos repetidos: no se guarda."); return; }
  }

  historial.getRange(4, 3).copyTo(historial.getRange(4, col), SpreadsheetApp.CopyPasteType.PASTE_FORMAT, false);
  historial.getRange(4, col).setValue(hoy).setNumberFormat("dd/mm/yyyy");
  historial.getRange(5, col, n, 1).setValues(nuevos).setNumberFormat("#,##0.00");
  guardarRegistro_(precios, hoy, tz);
  Logger.log("Guardado en la columna " + col);
}

// ---------------------------------------------------------------- 2) API PARA LA APP
function doGet(e) {
  const p = (e && e.parameter) || {};
  if (p.accion === "historial") return responder_(historial_(p.symbol));
  if (p.accion === "actividad") return responder_(actividad_());
  return listaPrecios_();
}

function responder_(obj) {
  return ContentService.createTextOutput(JSON.stringify(obj))
    .setMimeType(ContentService.MimeType.JSON);
}

function listaPrecios_() {
  const hoja = SpreadsheetApp.getActive().getSheetByName("Precios");
  const iVol = columnaPorNombre_(hoja, "Volumen");
  const iVal = columnaPorNombre_(hoja, "Valor");
  const cols = Math.min(Math.max(8, iVol + 1, iVal + 1), hoja.getMaxColumns());
  const datos = hoja.getRange(2, 1, hoja.getLastRow() - 1, cols).getValues()
    .filter(f => f[0] !== "")
    .map(f => ({
      symbol: f[0], empresa: f[1], sector: f[2],
      precio: f[3], cierreAyer: f[4], cambio: f[5], max52: f[6], min52: f[7],
      volumen: iVol >= 0 ? f[iVol] : "", valor: iVal >= 0 ? f[iVal] : ""
    }));
  return responder_(datos);
}

/**
 * Historial diario de una acción: [fecha, apertura, máximo, mínimo, cierre, volumen].
 * GOOGLEFINANCE solo existe como fórmula de hoja, así que se escribe en una hoja auxiliar
 * ("_historial_tmp"), se espera a que cargue y se leen los valores.
 * Se guarda 10 minutos en caché para no repetir la consulta.
 */
function historial_(simbolo) {
  simbolo = String(simbolo || "").trim().toUpperCase();
  if (!/^[A-Z0-9.\-:]{1,15}$/.test(simbolo)) return { ok: false, error: "Símbolo no válido" };

  const cache = CacheService.getScriptCache();
  const clave = "hist_" + simbolo;
  const guardado = cache.get(clave);
  if (guardado) return JSON.parse(guardado);

  const lock = LockService.getScriptLock();
  lock.waitLock(30000);                    // una consulta a la vez (comparten la misma hoja auxiliar)
  try {
    const ss = SpreadsheetApp.getActive();
    const tz = ss.getSpreadsheetTimeZone();
    const hoja = ss.getSheetByName("_historial_tmp") || ss.insertSheet("_historial_tmp");
    hoja.clear();

    const d = new Date();
    d.setFullYear(d.getFullYear() - 5);

    // Algunas hojas (según el idioma/configuración regional) exigen ";" en vez de "," entre argumentos.
    // Se prueba primero con "," y, si la fórmula da #ERROR! (error de sintaxis), se reintenta con ";".
    let v = [];
    let estado = "";
    for (const sep of [",", ";"]) {
      hoja.clear();
      hoja.getRange("A1").setFormula(formulaHistorial_(simbolo, sep, d));
      SpreadsheetApp.flush();

      // Esperar a que GOOGLEFINANCE termine de cargar (hasta ~25 s).
      // OJO: mientras carga, la celda se ve como "#N/A" (es "Loading..."), así que NO se rinde al verlo.
      for (let i = 0; i < 25; i++) {
        v = hoja.getDataRange().getValues();
        if (cargo_(v)) break;
        estado = String(v[0][0]);
        if (estado === "#ERROR!") break;                 // error de sintaxis: probar con el otro separador
        Utilities.sleep(1000);
      }
      if (cargo_(v)) break;
      if (estado !== "#ERROR!") break;                   // no es de sintaxis: no tiene caso reintentar
    }

    if (!cargo_(v)) {
      hoja.clear();
      const pista = estado === "#ERROR!"
        ? "La hoja no aceptó la fórmula (revisa el idioma/configuración regional en Archivo > Configuración)."
        : "Si el símbolo es válido, prueba con la bolsa: NASDAQ:" + simbolo + " o NYSE:" + simbolo + ".";
      return { ok: false, error: "No se encontró historial para " + simbolo +
                                 " (GOOGLEFINANCE respondió: " + estado + "). " + pista };
    }

    const filas = [];
    for (let i = 1; i < v.length; i++) {
      const r = v[i];
      if (!(r[0] instanceof Date) || typeof r[4] !== "number") continue;
      filas.push([
        Utilities.formatDate(r[0], tz, "yyyy-MM-dd"),
        redondear_(r[1]), redondear_(r[2]), redondear_(r[3]), redondear_(r[4]),
        typeof r[5] === "number" ? r[5] : 0
      ]);
    }
    hoja.clear();

    const resultado = { ok: true, symbol: simbolo, filas: filas };
    try { cache.put(clave, JSON.stringify(resultado), 600); } catch (err) { /* demasiado grande para la caché: se ignora */ }
    return resultado;
  } finally {
    lock.releaseLock();
  }
}

function cargo_(v) { return v.length > 1 && v[1][0] instanceof Date; }

function formulaHistorial_(simbolo, sep, d) {
  return '=GOOGLEFINANCE("' + simbolo + '"' + sep + '"all"' + sep +
         'DATE(' + d.getFullYear() + sep + (d.getMonth() + 1) + sep + d.getDate() + ')' + sep + 'TODAY())';
}

function redondear_(x) { return typeof x === "number" ? Math.round(x * 100) / 100 : null; }

/**
 * PRUEBA DESDE EL EDITOR: elige esta función arriba, presiona Ejecutar y abre "Registro de ejecución".
 * Cambia "EQIX" por el símbolo que quieras probar.
 */
function probarHistorial() {
  const r = historial_("EQIX");
  Logger.log(r.ok ? ("OK: " + r.filas.length + " días. Primera fila: " + JSON.stringify(r.filas[0]) +
                     " | Última: " + JSON.stringify(r.filas[r.filas.length - 1]))
                  : ("ERROR: " + r.error));
}

// ---------------------------------------------------------------- 3) ACTIVIDAD (volumen y dinero)

/** Posición (0, 1, 2...) de la columna de "Precios" cuyo encabezado empieza con ese texto; -1 si no existe. */
function columnaPorNombre_(hoja, prefijo) {
  const enc = hoja.getRange(1, 1, 1, hoja.getMaxColumns()).getValues()[0];
  for (let i = 0; i < enc.length; i++) {
    if (String(enc[i]).toLowerCase().indexOf(prefijo.toLowerCase()) === 0) return i;
  }
  return -1;
}

/** Lunes a viernes, de 9:30 a 16:45 hora de Nueva York (la hora extra recoge el cierre, que llega con retraso). */
function enHorarioDeRegistro_(fecha) {
  const dia = Number(Utilities.formatDate(fecha, "America/New_York", "u"));   // 1=lunes ... 7=domingo
  if (dia >= 6) return false;
  const hm = Number(Utilities.formatDate(fecha, "America/New_York", "HHmm"));
  return hm >= 930 && hm <= 1645;
}

/** Suma las acciones negociadas y el dinero negociado de todas las filas de "Precios". */
function totalesPrecios_() {
  const hoja = SpreadsheetApp.getActive().getSheetByName("Precios");
  const iVol = columnaPorNombre_(hoja, "Volumen");
  const iVal = columnaPorNombre_(hoja, "Valor");
  if (iVol < 0 || hoja.getLastRow() < 2) return { volumen: 0, valor: 0, n: 0 };
  const cols = Math.min(Math.max(iVol, iVal, 3) + 1, hoja.getMaxColumns());
  const datos = hoja.getRange(2, 1, hoja.getLastRow() - 1, cols).getValues();
  let volumen = 0, valor = 0, n = 0;
  datos.forEach(f => {
    const v = f[iVol];
    if (typeof v !== "number" || v <= 0) return;
    volumen += v;
    valor += (iVal >= 0 && typeof f[iVal] === "number") ? f[iVal] : (typeof f[3] === "number" ? v * f[3] : 0);
    n++;
  });
  return { volumen: Math.round(volumen), valor: Math.round(valor), n: n };
}

/**
 * ACTIVADOR CADA 15 MINUTOS. Mientras la bolsa está abierta guarda una fila en la hoja "Actividad":
 * [hora, acciones negociadas (total), dinero negociado (total), acciones con dato].
 * Como lo acumulado solo crece, la última fila de cada día es el total del día.
 */
function registrarActividad() {
  const ahora = new Date();
  if (!enHorarioDeRegistro_(ahora)) return;

  const t = totalesPrecios_();
  if (t.n < 50) { Logger.log("Volumen sin cargar (faltan las columnas Volumen/Valor o GOOGLEFINANCE no cargó): no se registra."); return; }

  const ss = SpreadsheetApp.getActive();
  let hoja = ss.getSheetByName("Actividad");
  if (!hoja) {
    hoja = ss.insertSheet("Actividad");
    hoja.appendRow(["Hora", "Volumen total (acciones)", "Valor total (USD)", "Acciones con dato"]);
    hoja.setFrozenRows(1);
  }
  const ult = hoja.getLastRow();
  if (ult > 1) {                                          // si nada cambió desde la última fila, no se repite
    const prev = hoja.getRange(ult, 2, 1, 2).getValues()[0];
    if (prev[0] === t.volumen && prev[1] === t.valor) return;
  }
  hoja.appendRow([ahora, t.volumen, t.valor, t.n]);
  hoja.getRange(hoja.getLastRow(), 1).setNumberFormat("dd/mm/yyyy hh:mm");
}

/** Hoja "Registro": una fila por acción y por día [fecha, symbol, precio de cierre, volumen, valor negociado]. */
function guardarRegistro_(precios, hoy, tz) {
  const ss = SpreadsheetApp.getActive();
  let reg = ss.getSheetByName("Registro");
  if (!reg) {
    reg = ss.insertSheet("Registro");
    reg.appendRow(["Fecha", "Symbol", "Precio cierre", "Volumen (acciones)", "Valor negociado (USD)"]);
    reg.setFrozenRows(1);
  }
  const fechaTxt = Utilities.formatDate(hoy, tz, "yyyy-MM-dd");
  if (reg.getLastRow() > 1) {                             // no duplicar el mismo día
    const u = reg.getRange(reg.getLastRow(), 1).getValue();
    const uTxt = u instanceof Date ? Utilities.formatDate(u, tz, "yyyy-MM-dd") : String(u);
    if (uTxt === fechaTxt) return;
  }
  const iVol = columnaPorNombre_(precios, "Volumen");
  const iVal = columnaPorNombre_(precios, "Valor");
  const cols = Math.min(Math.max(iVol, iVal, 3) + 1, precios.getMaxColumns());
  const datos = precios.getRange(2, 1, precios.getLastRow() - 1, cols).getValues();
  const filas = datos.filter(f => f[0] !== "" && typeof f[3] === "number").map(f => {
    const vol = iVol >= 0 && typeof f[iVol] === "number" ? f[iVol] : "";
    let val = iVal >= 0 && typeof f[iVal] === "number" ? f[iVal] : "";
    if (val === "" && vol !== "") val = Math.round(vol * f[3]);
    return [fechaTxt, f[0], f[3], vol, val];
  });
  if (filas.length) reg.getRange(reg.getLastRow() + 1, 1, filas.length, 5).setValues(filas);
}

/** Para la app: las últimas ~1500 filas de "Actividad", con la hora en formato ISO y zona horaria. */
function actividad_() {
  const ss = SpreadsheetApp.getActive();
  const hoja = ss.getSheetByName("Actividad");
  if (!hoja || hoja.getLastRow() < 2) return { ok: true, filas: [] };
  const tz = ss.getSpreadsheetTimeZone();
  const n = Math.min(hoja.getLastRow() - 1, 1500);
  const filas = hoja.getRange(hoja.getLastRow() - n + 1, 1, n, 4).getValues()
    .filter(r => r[0] instanceof Date)
    .map(r => [Utilities.formatDate(r[0], tz, "yyyy-MM-dd'T'HH:mm:ssXXX"), r[1], r[2], r[3]]);
  return { ok: true, filas: filas };
}
