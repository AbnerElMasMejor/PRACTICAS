using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GeneradorISO8583
{
    public partial class Form1 : Form
    {
        // randomizador global para STAN y otros
        private static readonly Random rng = new Random();
        private string stanActual = "";

        public Form1()
        {
            InitializeComponent();
        }

        // clase para representar un campo ISO 8583
        private class CampoISO
        {
            public int Numero { get; set; }
            public string Nombre { get; set; }
            public string Valor { get; set; }
            public int Longitud { get; set; }
            public string Descripcion { get; set; }
        }

        /// Rellena un campo alfabético con espacios a la derecha
        private string RellenarAlfabetico(string valor, int longitud)
        {
            if (valor == null) valor = string.Empty;
            if (valor.Length >= longitud) return valor.Substring(0, longitud);
            return valor.PadRight(longitud, ' ');
        }

        /// Rellena un campo numérico con ceros a la izquierda y concatena decimales.
        private string RellenarNumerico(string valor, int longitudTotal, int decimales)
        {
            if (string.IsNullOrWhiteSpace(valor)) valor = "0";

            // limpiar simbolos comunes como Q, comas o espacios
            valor = valor.Replace("Q", "").Replace(",", "").Trim();

            if (!decimal.TryParse(valor, out decimal numero)) numero = 0m;

            // asegurar valores no negativos 
            numero = Math.Abs(numero);

            // separar la parte entera y decimal
            long factor = (long)Math.Pow(10, decimales);
            long totalInt = (long)Math.Round(numero * factor);

            // longitud para la parte entera
            int longitudEntera = longitudTotal - decimales;
            long parteEntera = totalInt / factor;
            long parteDecimal = totalInt % factor;

            string enteroStr = parteEntera.ToString().PadLeft(longitudEntera, '0');
            string decimalStr = parteDecimal.ToString().PadLeft(decimales, '0');

            // si la parte entera excede la longitud
            //truncar desde la izquierda
            if (enteroStr.Length > longitudEntera)
            {
                enteroStr = enteroStr.Substring(enteroStr.Length - longitudEntera);
            }

            return enteroStr + decimalStr;
        }

        /// Genera el bitmap (primario o primario+secundario si se necesitan campos >64)
        private string GenerarBitmapHex(IEnumerable<int> camposPresentes)
        {
            int maxField = camposPresentes.Any() ? camposPresentes.Max() : 0;
            bool necesitaSecundario = maxField > 64;
            int totalBits = necesitaSecundario ? 128 : 64;

            // crear el vector de bits
            int[] bits = new int[totalBits]; // inician en 0

            foreach (int campo in camposPresentes)
            {
                if (campo >= 1 && campo <= totalBits)
                {
                    bits[campo - 1] = 1;
                }
            }
            // si necesita el secundario activar el primer bit

            if (necesitaSecundario)
            {
                bits[0] = 1;
            }

            StringBuilder hex = new StringBuilder();
            for (int i = 0; i < totalBits; i += 8)
            {
                string byteStr = string.Empty;
                for (int j = 0; j < 8; j++)
                {
                    byteStr += bits[i + j].ToString();
                }
                int byteValue = Convert.ToInt32(byteStr, 2);
                hex.Append(byteValue.ToString("X2"));
            }

            return hex.ToString();
        }

        private string ConstruirMensaje(string mti, Dictionary<int, CampoISO> campos)
        {
            var camposPresentes = campos.Keys.ToList();

            // generar bitmap segun campos presentes
            string bitmapHex = GenerarBitmapHex(camposPresentes);

            StringBuilder sb = new StringBuilder();
            sb.Append(mti);
            sb.Append(bitmapHex);

            // Concatenar campos en orden numerico ascendente
            foreach (int campoNum in camposPresentes.OrderBy(n => n))
            {
                var c = campos[campoNum];
                sb.Append(c.Valor);
            }

            return sb.ToString();
        }


        /// btn Generar transaccion - genera solicitud y respuesta simulada
        private void btnGenerarTransaccion_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar campos obligatorios
                if (string.IsNullOrWhiteSpace(txtNit.Text) ||
                    string.IsNullOrWhiteSpace(txtNombreComprador.Text) ||
                    string.IsNullOrWhiteSpace(txtNumeroTarjeta.Text) ||
                    string.IsNullOrWhiteSpace(txtMarca.Text))
                {
                    MessageBox.Show("Por favor complete todos los campos obligatorios (NIT, Nombre, Tarjeta, Marca).",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // generar solicitud y respuesta
                GenerarMensajeSolicitud();
                GenerarMensajeRespuesta();

                MessageBox.Show("Transacción generada correctamente.\n\nRevise los mensajes ISO 8583 generados.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar la transacción: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// GEnera el mensaje ISO 8583 de solicitud (0200)
        private void GenerarMensajeSolicitud()
        {
            var campos = new Dictionary<int, CampoISO>();

            // MTI
            string mti = "0200";

            // campo 2
            string campo2 = RellenarAlfabetico(txtNumeroTarjeta.Text.Trim(), 19);
            campos[2] = new CampoISO { Numero = 2, Nombre = "Campo 2", Valor = campo2, Longitud = 19, Descripcion = "Número de Tarjeta (PAN)" };

            // campo 3
            string campo3 = "000000";
            campos[3] = new CampoISO { Numero = 3, Nombre = "Campo 3", Valor = campo3, Longitud = 6, Descripcion = "Código de Procesamiento" };

            // campo 4
            string campo4 = RellenarNumerico(txtMontoCompra.Text, 17, 2);
            campos[4] = new CampoISO { Numero = 4, Nombre = "Campo 4", Valor = campo4, Longitud = 17, Descripcion = "Monto de la Compra" };

            // campo 6
            string campo6 = RellenarNumerico(txtIvaCompra.Text, 17, 2);
            campos[6] = new CampoISO { Numero = 6, Nombre = "Campo 6", Valor = campo6, Longitud = 17, Descripcion = "IVA de la Compra" };

            // campo 11
            stanActual = rng.Next(1, 999999).ToString().PadLeft(6, '0');
            campos[11] = new CampoISO { Numero = 11, Nombre = "Campo 11", Valor = stanActual, Longitud = 6, Descripcion = "STAN - Número de Auditoría" };

            // campo 25
            string campo25 = "00";
            campos[25] = new CampoISO { Numero = 25, Nombre = "Campo 25", Valor = campo25, Longitud = 2, Descripcion = "Código de Condición de Servicio" };

            // campo 41
            string campo41 = RellenarAlfabetico("TERM0001", 8);
            campos[41] = new CampoISO { Numero = 41, Nombre = "Campo 41", Valor = campo41, Longitud = 8, Descripcion = "ID de Terminal" };

            // campo 42
            string campo42 = RellenarAlfabetico("COMERCIO001", 15);
            campos[42] = new CampoISO { Numero = 42, Nombre = "Campo 42", Valor = campo42, Longitud = 15, Descripcion = "ID de Comercio" };

            // campo 49
            string campo49 = RellenarAlfabetico("GTQ", 3);
            campos[49] = new CampoISO { Numero = 49, Nombre = "Campo 49", Valor = campo49, Longitud = 3, Descripcion = "Código de Moneda" };

            // campo 54
            string campo54 = RellenarNumerico(txtTotalCompra.Text, 17, 2);
            campos[54] = new CampoISO { Numero = 54, Nombre = "Campo 54", Valor = campo54, Longitud = 17, Descripcion = "Total de la Compra" };

            // campo 55
            string campo55 = RellenarAlfabetico(txtMarca.Text.Trim(), 20);
            campos[55] = new CampoISO { Numero = 55, Nombre = "Campo 55", Valor = campo55, Longitud = 20, Descripcion = "Marca de Tarjeta" };

            // campo 60
            string nit = RellenarAlfabetico(txtNit.Text.Trim(), 15);
            string nombre = RellenarAlfabetico(txtNombreComprador.Text.Trim(), 70);
            string descripcion = RellenarAlfabetico(txtDescripcion.Text.Trim(), 20);
            string campo60 = nit + nombre + descripcion;
            campos[60] = new CampoISO { Numero = 60, Nombre = "Campo 60", Valor = campo60, Longitud = 105, Descripcion = "Datos Adicionales" };

            // construimos el mensaje
            string mensaje = ConstruirMensaje(mti, campos);

            // pendientee
            StringBuilder desglose = new StringBuilder();
            desglose.AppendLine("========== DESGLOSE DE CAMPOS ISO 8583 - SOLICITUD ==========");
            desglose.AppendLine($"Longitud Total del Mensaje: {mensaje.Length} caracteres");
            desglose.AppendLine();

            foreach (var kvp in campos.OrderBy(k => k.Key))
            {
                var c = kvp.Value;
                desglose.AppendLine($"► {c.Nombre} - {c.Descripcion}");
                desglose.AppendLine($"  Longitud: {c.Longitud} caracteres");
                desglose.AppendLine($"  Valor: \"{c.Valor}\"");

                if (c.Numero == 60)
                {
                    desglose.AppendLine($"    • NIT (15): \"{nit}\"");
                    desglose.AppendLine($"    • Nombre (70): \"{nombre}\"");
                    desglose.AppendLine($"    • Descripción (20): \"{descripcion}\"");
                }

                desglose.AppendLine();
            }
            txtMensajeSolicitud.Text = mensaje;
        }
        private void GenerarMensajeRespuesta()
        {
            bool esAprobada = rng.Next(0, 100) < 70;

            string codigoRespuesta;
            string descripcionRespuesta;

            if (esAprobada)
            {
                codigoRespuesta = "00";
                descripcionRespuesta = "Aprobada";
                txtEstadoTransaccion.BackColor = Color.LightGreen;
                txtEstadoTransaccion.ForeColor = Color.DarkGreen;
            }
            else
            {
                string[] codigosRechazo = { "05", "51", "54", "91" };
                string[] descripcionesRechazo = { "No Honrada", "Fondos Insuficientes", "Tarjeta Vencida", "Emisor no disponible" };
                int indice = rng.Next(0, codigosRechazo.Length);
                codigoRespuesta = codigosRechazo[indice];
                descripcionRespuesta = descripcionesRechazo[indice];
                txtEstadoTransaccion.BackColor = Color.LightCoral;
                txtEstadoTransaccion.ForeColor = Color.DarkRed;
            }

            txtEstadoTransaccion.Text = esAprobada ? "APROBADA" : "RECHAZADA";

            // Código de autorización (solo si es aprobada)
            string codigoAutorizacion = esAprobada ? rng.Next(100000, 999999).ToString() : string.Empty;
            txtCodigoAutorizacion.Text = codigoAutorizacion;
            txtCodigoRespuesta.Text = $"{codigoRespuesta} - {descripcionRespuesta}";

            // Preparar campos de respuesta en diccionario
            var campos = new Dictionary<int, CampoISO>();
            string mti = "0210";

            // Copiar campo 2
            string campo2 = RellenarAlfabetico(txtNumeroTarjeta.Text.Trim(), 19);
            campos[2] = new CampoISO { Numero = 2, Nombre = "Campo 2", Valor = campo2, Longitud = 19, Descripcion = "Número de Tarjeta (PAN)" };

            // Campo 3
            string campo3 = "000000";
            campos[3] = new CampoISO { Numero = 3, Nombre = "Campo 3", Valor = campo3, Longitud = 6, Descripcion = "Código de Procesamiento" };

            // Campo 4
            string campo4 = RellenarNumerico(txtMontoCompra.Text, 17, 2);
            campos[4] = new CampoISO { Numero = 4, Nombre = "Campo 4", Valor = campo4, Longitud = 17, Descripcion = "Monto de la Compra" };

            // Campo 6
            string campo6 = RellenarNumerico(txtIvaCompra.Text, 17, 2);
            campos[6] = new CampoISO { Numero = 6, Nombre = "Campo 6", Valor = campo6, Longitud = 17, Descripcion = "IVA de la Compra" };

            // Campo 11
            if (string.IsNullOrWhiteSpace(stanActual))
            {
                // generamos un stan 
                stanActual = rng.Next(1, 999999).ToString().PadLeft(6, '0');
            }
            campos[11] = new CampoISO { Numero = 11, Nombre = "Campo 11", Valor = stanActual, Longitud = 6, Descripcion = "STAN" };

            // Campo 25
            string campo25 = "00";
            campos[25] = new CampoISO { Numero = 25, Nombre = "Campo 25", Valor = campo25, Longitud = 2, Descripcion = "Código de Condición" };

            // CAMPO 38: Authorization ID - 6 caracteres
            string campo38 = RellenarAlfabetico(codigoAutorizacion, 6);
            campos[38] = new CampoISO { Numero = 38, Nombre = "Campo 38", Valor = campo38, Longitud = 6, Descripcion = "Código de Autorización" };

            // CAMPO 39: Response Code - 2 caracteres
            string campo39 = codigoRespuesta.PadLeft(2, '0');
            campos[39] = new CampoISO { Numero = 39, Nombre = "Campo 39", Valor = campo39, Longitud = 2, Descripcion = $"Código de Respuesta ({descripcionRespuesta})" };

            // Campo 41 y 42
            string campo41 = RellenarAlfabetico("TERM0001", 8);
            campos[41] = new CampoISO { Numero = 41, Nombre = "Campo 41", Valor = campo41, Longitud = 8, Descripcion = "ID de Terminal" };

            string campo42 = RellenarAlfabetico("COMERCIO001", 15);
            campos[42] = new CampoISO { Numero = 42, Nombre = "Campo 42", Valor = campo42, Longitud = 15, Descripcion = "ID de Comercio" };

            // Campo 49
            string campo49 = RellenarAlfabetico("GTQ", 3);
            campos[49] = new CampoISO { Numero = 49, Nombre = "Campo 49", Valor = campo49, Longitud = 3, Descripcion = "Código de Moneda" };

            // Campo 54
            string campo54 = RellenarNumerico(txtTotalCompra.Text, 17, 2);
            campos[54] = new CampoISO { Numero = 54, Nombre = "Campo 54", Valor = campo54, Longitud = 17, Descripcion = "Total de la Compra" };

            // Campo 55
            string campo55 = RellenarAlfabetico(txtMarca.Text.Trim(), 20);
            campos[55] = new CampoISO { Numero = 55, Nombre = "Campo 55", Valor = campo55, Longitud = 20, Descripcion = "Marca de Tarjeta" };

            // Campo 60
            string nit = RellenarAlfabetico(txtNit.Text.Trim(), 15);
            string nombre = RellenarAlfabetico(txtNombreComprador.Text.Trim(), 70);
            string descripcion = RellenarAlfabetico(txtDescripcion.Text.Trim(), 20);
            string campo60 = nit + nombre + descripcion;
            campos[60] = new CampoISO { Numero = 60, Nombre = "Campo 60", Valor = campo60, Longitud = 105, Descripcion = "Datos Adicionales" };

            // Construir mensaje
            string mensaje = ConstruirMensaje(mti, campos);

            // desglose (pendiente)
            StringBuilder desglose = new StringBuilder();
            desglose.AppendLine("========== DESGLOSE DE CAMPOS ISO 8583 - RESPUESTA ==========");
            desglose.AppendLine($"Longitud Total del Mensaje: {mensaje.Length} caracteres");
            desglose.AppendLine($"Estado: {(esAprobada ? "APROBADA" : "RECHAZADA")}\r\n");

            foreach (var kvp in campos.OrderBy(k => k.Key))
            {
                var c = kvp.Value;
                desglose.AppendLine($"► {c.Nombre} - {c.Descripcion}");
                desglose.AppendLine($"  Longitud: {c.Longitud} caracteres");
                desglose.AppendLine($"  Valor: \"{c.Valor}\"");

                if (c.Numero == 60)
                {
                    desglose.AppendLine($"    • NIT (15): \"{nit}\"");
                    desglose.AppendLine($"    • Nombre (70): \"{nombre}\"");
                    desglose.AppendLine($"    • Descripción (20): \"{descripcion}\"");
                }

                desglose.AppendLine();
            }

            // Mostrar mensaje  
            txtMensajeRespuesta.Text = mensaje ;
        }

        private void txtMontoCompra_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // limpiar el texto quitar Q o comas
                string montoTexto = txtMontoCompra.Text.Replace("Q", "").Replace("$", "").Replace(",", "").Trim();

                if (decimal.TryParse(montoTexto, out decimal monto))
                {
                    // calcular IVA el 12 %
                    decimal iva = monto * 0.12m;
                    decimal total = monto + iva;

                    // actualizar automaticamente
                    txtIvaCompra.Text = iva.ToString("F2");      // Formato con 2 decimales
                    txtTotalCompra.Text = total.ToString("F2");
                }
                else
                {
                    // si no es numero valido que limpe los campos
                    txtIvaCompra.Clear();
                    txtTotalCompra.Clear();
                }
            }
            catch
            {

            }
        }



        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar campos de entrada
            txtNit.Clear();
            txtNombreComprador.Clear();
            txtNumeroTarjeta.Clear();
            txtMarca.Clear();
            txtMontoCompra.Clear();
            txtIvaCompra.Clear();
            txtTotalCompra.Clear();
            txtDescripcion.Clear();

            // limpiar campos de respuesta
            txtEstadoTransaccion.Text = "PENDIENTE";
            txtEstadoTransaccion.BackColor = Color.LightGray;
            txtEstadoTransaccion.ForeColor = Color.Black;
            txtCodigoAutorizacion.Clear();
            txtCodigoRespuesta.Clear();

            // limpiar mensajes
            txtMensajeSolicitud.Clear();
            txtMensajeRespuesta.Clear();
            stanActual = string.Empty;

            // Poner el foco en el primer campo
            txtNit.Focus();
        }
    }
}
