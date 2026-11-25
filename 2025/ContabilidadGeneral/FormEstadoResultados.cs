using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ContabilidadGeneral.Datos;

namespace ContabilidadGeneral
{
    public partial class FormEstadoResultados : Form
    {
        private ConexionBD conexion = new ConexionBD();
        private decimal totalIngresos = 0;
        private decimal totalGastos = 0;
        private decimal resultadoEjercicio = 0;

        public FormEstadoResultados()
        {
            InitializeComponent();
        }

        private void FormEstadoResultados_Load(object sender, EventArgs e)
        {
            ConfigurarDataGridViews();
            dtpFechaInicio.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpFechaFin.Value = DateTime.Now;

            btnCalcular.Click += btnCalcular_Click;
            btnRealizarCierre.Click += btnRealizarCierre_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }

        private void ConfigurarDataGridViews()
        {
            // Configurar DataGridView de Ingresos
            dgvIngresos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIngresos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIngresos.ReadOnly = true;
            dgvIngresos.AllowUserToAddRows = false;

            // Configurar DataGridView de Gastos
            dgvGastos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGastos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGastos.ReadOnly = true;
            dgvGastos.AllowUserToAddRows = false;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (dtpFechaInicio.Value > dtpFechaFin.Value)
            {
                MessageBox.Show("La fecha de inicio no puede ser mayor a la fecha fin",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CalcularEstadoResultados();
        }

        private void CalcularEstadoResultados()
        {
            try
            {
                MySqlConnection conn = conexion.ObtenerConexion();
                conn.Open();

                // PASO 1: Obtener INGRESOS (tipo 4 - Ganancias)
                string queryIngresos = @"
                    SELECT 
                        c.codigo_cuenta AS 'Código',
                        c.nombre_cuenta AS 'Cuenta',
                        IFNULL(SUM(dp.haber - dp.debe), 0) AS 'Monto'
                    FROM cuenta c
                    LEFT JOIN detalle_partida dp ON c.id_cuenta = dp.id_cuenta
                    LEFT JOIN partida p ON dp.id_partida = p.id_partida
                    WHERE c.id_tipo = 4
                        AND (p.fecha BETWEEN @fechaInicio AND @fechaFin OR p.fecha IS NULL)
                        AND NOT EXISTS (
                            SELECT 1 FROM cuenta hijo 
                            WHERE hijo.id_padre = c.id_cuenta
                        )
                    GROUP BY c.id_cuenta, c.codigo_cuenta, c.nombre_cuenta
                    HAVING Monto != 0
                    ORDER BY c.codigo_cuenta";

                MySqlDataAdapter daIngresos = new MySqlDataAdapter(queryIngresos, conn);
                daIngresos.SelectCommand.Parameters.AddWithValue("@fechaInicio", dtpFechaInicio.Value.Date);
                daIngresos.SelectCommand.Parameters.AddWithValue("@fechaFin", dtpFechaFin.Value.Date.AddDays(1).AddSeconds(-1));

                DataTable dtIngresos = new DataTable();
                daIngresos.Fill(dtIngresos);

                dgvIngresos.DataSource = dtIngresos;

                // Formatear columna de monto
                if (dgvIngresos.Columns.Contains("Monto"))
                {
                    dgvIngresos.Columns["Monto"].DefaultCellStyle.Format = "N2";
                    dgvIngresos.Columns["Monto"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                // Calcular total de ingresos
                totalIngresos = 0;
                foreach (DataRow row in dtIngresos.Rows)
                {
                    totalIngresos += Convert.ToDecimal(row["Monto"]);
                }

                // PASO 2: Obtener GASTOS (tipo 5 - Pérdidas)
                string queryGastos = @"
                    SELECT 
                        c.codigo_cuenta AS 'Código',
                        c.nombre_cuenta AS 'Cuenta',
                        IFNULL(SUM(dp.debe - dp.haber), 0) AS 'Monto'
                    FROM cuenta c
                    LEFT JOIN detalle_partida dp ON c.id_cuenta = dp.id_cuenta
                    LEFT JOIN partida p ON dp.id_partida = p.id_partida
                    WHERE c.id_tipo = 5
                        AND (p.fecha BETWEEN @fechaInicio AND @fechaFin OR p.fecha IS NULL)
                        AND NOT EXISTS (
                            SELECT 1 FROM cuenta hijo 
                            WHERE hijo.id_padre = c.id_cuenta
                        )
                    GROUP BY c.id_cuenta, c.codigo_cuenta, c.nombre_cuenta
                    HAVING Monto != 0
                    ORDER BY c.codigo_cuenta";

                MySqlDataAdapter daGastos = new MySqlDataAdapter(queryGastos, conn);
                daGastos.SelectCommand.Parameters.AddWithValue("@fechaInicio", dtpFechaInicio.Value.Date);
                daGastos.SelectCommand.Parameters.AddWithValue("@fechaFin", dtpFechaFin.Value.Date.AddDays(1).AddSeconds(-1));

                DataTable dtGastos = new DataTable();
                daGastos.Fill(dtGastos);

                dgvGastos.DataSource = dtGastos;

                // Formatear columna de monto
                if (dgvGastos.Columns.Contains("Monto"))
                {
                    dgvGastos.Columns["Monto"].DefaultCellStyle.Format = "N2";
                    dgvGastos.Columns["Monto"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                // Calcular total de gastos
                totalGastos = 0;
                foreach (DataRow row in dtGastos.Rows)
                {
                    totalGastos += Convert.ToDecimal(row["Monto"]);
                }

                // PASO 3: Calcular resultado
                resultadoEjercicio = totalIngresos - totalGastos;

                // Actualizar labels
                lblTotalIngresos.Text = "Total Ingresos: Q" + totalIngresos.ToString("N2");
                lblTotalGastos.Text = "Total Gastos: Q" + totalGastos.ToString("N2");
                lblResultado.Text = (resultadoEjercicio >= 0 ? "Utilidad: Q" : "Pérdida: Q") +
                    Math.Abs(resultadoEjercicio).ToString("N2");

                // Colorear resultado
                if (resultadoEjercicio >= 0)
                {
                    lblResultado.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblResultado.ForeColor = System.Drawing.Color.Red;
                }

                // Habilitar botón de cierre solo si hay datos
                btnRealizarCierre.Enabled = (dtIngresos.Rows.Count > 0 || dtGastos.Rows.Count > 0);

                conn.Close();

                if (dtIngresos.Rows.Count == 0 && dtGastos.Rows.Count == 0)
                {
                    MessageBox.Show("No se encontraron movimientos de ingresos ni gastos en el periodo seleccionado",
                        "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular estado de resultados: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRealizarCierre_Click(object sender, EventArgs e)
        {
            if (totalIngresos == 0 && totalGastos == 0)
            {
                MessageBox.Show("Primero debe calcular el estado de resultados",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "¿Está seguro de realizar el cierre contable?\n\n" +
                "Este proceso:\n" +
                "1. Cerrará todas las cuentas de Ingresos (tipo 4)\n" +
                "2. Cerrará todas las cuentas de Gastos (tipo 5)\n" +
                "3. Trasladará el resultado a Resultados del Ejercicio\n" +
                "4. Trasladará el saldo a Utilidades Retenidas o Pérdidas Acumuladas\n\n" +
                "Periodo: " + dtpFechaInicio.Value.ToString("dd/MM/yyyy") +
                " al " + dtpFechaFin.Value.ToString("dd/MM/yyyy") + "\n" +
                (resultadoEjercicio >= 0 ? "Utilidad: Q" : "Pérdida: Q") +
                Math.Abs(resultadoEjercicio).ToString("N2"),
                "Confirmar Cierre Contable",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            RealizarCierreContable();
        }

        private void RealizarCierreContable()
        {
            try
            {
                MySqlConnection conn = conexion.ObtenerConexion();
                conn.Open();

                MySqlTransaction transaccion = conn.BeginTransaction();

                try
                {
                    // Obtener siguiente número de partida
                    string queryNumPartida = "SELECT IFNULL(MAX(numero_partida), 0) + 1 FROM partida";
                    MySqlCommand cmdNum = new MySqlCommand(queryNumPartida, conn, transaccion);
                    int numeroPartida = Convert.ToInt32(cmdNum.ExecuteScalar());

                    // PASO 1: Cerrar cuentas de Ingresos y Gastos hacia Resultados del Ejercicio
                    // Crear partida de cierre 1
                    string comentario1 = "Cierre de cuentas de Ganancias y Pérdidas - Periodo " +
                        dtpFechaInicio.Value.ToString("dd/MM/yyyy") + " al " +
                        dtpFechaFin.Value.ToString("dd/MM/yyyy");

                    string insertPartida1 = @"INSERT INTO partida (numero_partida, fecha, comentario) 
                                            VALUES (@numero, @fecha, @comentario)";
                    MySqlCommand cmdPartida1 = new MySqlCommand(insertPartida1, conn, transaccion);
                    cmdPartida1.Parameters.AddWithValue("@numero", numeroPartida);
                    cmdPartida1.Parameters.AddWithValue("@fecha", dtpFechaFin.Value);
                    cmdPartida1.Parameters.AddWithValue("@comentario", comentario1);
                    cmdPartida1.ExecuteNonQuery();

                    int idPartida1 = (int)cmdPartida1.LastInsertedId;

                    // Obtener ID de cuenta Resultados del Ejercicio (tipo 6)
                    string queryResultados = "SELECT id_cuenta FROM cuenta WHERE id_tipo = 6 AND id_padre IS NOT NULL LIMIT 1";
                    MySqlCommand cmdResultados = new MySqlCommand(queryResultados, conn, transaccion);
                    object objIdResultados = cmdResultados.ExecuteScalar();

                    if (objIdResultados == null)
                    {
                        throw new Exception("No se encontró la cuenta 'Resultado del Ejercicio' (tipo 6)");
                    }

                    int idCuentaResultados = Convert.ToInt32(objIdResultados);

                    // Cerrar cuentas de Ingresos (tipo 4) - Debitar los saldos acreedores
                    string queryIngresosCierre = @"
                        SELECT id_cuenta, (saldo_acreedor - saldo_deudor) as saldo
                        FROM cuenta 
                        WHERE id_tipo = 4 
                        AND NOT EXISTS (SELECT 1 FROM cuenta hijo WHERE hijo.id_padre = cuenta.id_cuenta)
                        AND (saldo_acreedor - saldo_deudor) != 0";

                    MySqlCommand cmdIngresos = new MySqlCommand(queryIngresosCierre, conn, transaccion);
                    MySqlDataReader readerIngresos = cmdIngresos.ExecuteReader();

                    DataTable dtIngresosCierre = new DataTable();
                    dtIngresosCierre.Load(readerIngresos);

                    foreach (DataRow row in dtIngresosCierre.Rows)
                    {
                        int idCuenta = Convert.ToInt32(row["id_cuenta"]);
                        decimal saldo = Convert.ToDecimal(row["saldo"]);

                        // Registrar debe para cerrar la cuenta de ingreso
                        string insertDetalle = @"INSERT INTO detalle_partida (id_partida, id_cuenta, debe, haber) 
                                               VALUES (@partida, @cuenta, @debe, 0)";
                        MySqlCommand cmdDetalle = new MySqlCommand(insertDetalle, conn, transaccion);
                        cmdDetalle.Parameters.AddWithValue("@partida", idPartida1);
                        cmdDetalle.Parameters.AddWithValue("@cuenta", idCuenta);
                        cmdDetalle.Parameters.AddWithValue("@debe", saldo);
                        cmdDetalle.ExecuteNonQuery();

                        // Actualizar saldos - Cerrar la cuenta
                        string updateCuenta = @"UPDATE cuenta 
                                              SET saldo_deudor = saldo_deudor + @debe,
                                                  saldo_acreedor = 0,
                                                  saldo_deudor = 0
                                              WHERE id_cuenta = @cuenta";
                        MySqlCommand cmdUpdate = new MySqlCommand(updateCuenta, conn, transaccion);
                        cmdUpdate.Parameters.AddWithValue("@debe", saldo);
                        cmdUpdate.Parameters.AddWithValue("@cuenta", idCuenta);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    // Cerrar cuentas de Gastos (tipo 5) - Acreditar los saldos deudores
                    string queryGastosCierre = @"
                        SELECT id_cuenta, (saldo_deudor - saldo_acreedor) as saldo
                        FROM cuenta 
                        WHERE id_tipo = 5 
                        AND NOT EXISTS (SELECT 1 FROM cuenta hijo WHERE hijo.id_padre = cuenta.id_cuenta)
                        AND (saldo_deudor - saldo_acreedor) != 0";

                    MySqlCommand cmdGastos = new MySqlCommand(queryGastosCierre, conn, transaccion);
                    MySqlDataReader readerGastos = cmdGastos.ExecuteReader();

                    DataTable dtGastosCierre = new DataTable();
                    dtGastosCierre.Load(readerGastos);

                    foreach (DataRow row in dtGastosCierre.Rows)
                    {
                        int idCuenta = Convert.ToInt32(row["id_cuenta"]);
                        decimal saldo = Convert.ToDecimal(row["saldo"]);

                        // Registrar haber para cerrar la cuenta de gasto
                        string insertDetalle = @"INSERT INTO detalle_partida (id_partida, id_cuenta, debe, haber) 
                                               VALUES (@partida, @cuenta, 0, @haber)";
                        MySqlCommand cmdDetalle = new MySqlCommand(insertDetalle, conn, transaccion);
                        cmdDetalle.Parameters.AddWithValue("@partida", idPartida1);
                        cmdDetalle.Parameters.AddWithValue("@cuenta", idCuenta);
                        cmdDetalle.Parameters.AddWithValue("@haber", saldo);
                        cmdDetalle.ExecuteNonQuery();

                        // Actualizar saldos - Cerrar la cuenta
                        string updateCuenta = @"UPDATE cuenta 
                                              SET saldo_acreedor = saldo_acreedor + @haber,
                                                  saldo_deudor = 0,
                                                  saldo_acreedor = 0
                                              WHERE id_cuenta = @cuenta";
                        MySqlCommand cmdUpdate = new MySqlCommand(updateCuenta, conn, transaccion);
                        cmdUpdate.Parameters.AddWithValue("@haber", saldo);
                        cmdUpdate.Parameters.AddWithValue("@cuenta", idCuenta);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    // Registrar en Resultados del Ejercicio
                    if (resultadoEjercicio >= 0)
                    {
                        // Hay ganancia - Haber en Resultados
                        string insertResultado = @"INSERT INTO detalle_partida (id_partida, id_cuenta, debe, haber) 
                                                 VALUES (@partida, @cuenta, 0, @haber)";
                        MySqlCommand cmdResultado = new MySqlCommand(insertResultado, conn, transaccion);
                        cmdResultado.Parameters.AddWithValue("@partida", idPartida1);
                        cmdResultado.Parameters.AddWithValue("@cuenta", idCuentaResultados);
                        cmdResultado.Parameters.AddWithValue("@haber", resultadoEjercicio);
                        cmdResultado.ExecuteNonQuery();

                        // Actualizar saldo de Resultados
                        string updateResultados = @"UPDATE cuenta 
                                                  SET saldo_acreedor = saldo_acreedor + @haber
                                                  WHERE id_cuenta = @cuenta";
                        MySqlCommand cmdUpdateRes = new MySqlCommand(updateResultados, conn, transaccion);
                        cmdUpdateRes.Parameters.AddWithValue("@haber", resultadoEjercicio);
                        cmdUpdateRes.Parameters.AddWithValue("@cuenta", idCuentaResultados);
                        cmdUpdateRes.ExecuteNonQuery();
                    }
                    else
                    {
                        // Hay pérdida - Debe en Resultados
                        string insertResultado = @"INSERT INTO detalle_partida (id_partida, id_cuenta, debe, haber) 
                                                 VALUES (@partida, @cuenta, @debe, 0)";
                        MySqlCommand cmdResultado = new MySqlCommand(insertResultado, conn, transaccion);
                        cmdResultado.Parameters.AddWithValue("@partida", idPartida1);
                        cmdResultado.Parameters.AddWithValue("@cuenta", idCuentaResultados);
                        cmdResultado.Parameters.AddWithValue("@debe", Math.Abs(resultadoEjercicio));
                        cmdResultado.ExecuteNonQuery();

                        // Actualizar saldo de Resultados
                        string updateResultados = @"UPDATE cuenta 
                                                  SET saldo_deudor = saldo_deudor + @debe
                                                  WHERE id_cuenta = @cuenta";
                        MySqlCommand cmdUpdateRes = new MySqlCommand(updateResultados, conn, transaccion);
                        cmdUpdateRes.Parameters.AddWithValue("@debe", Math.Abs(resultadoEjercicio));
                        cmdUpdateRes.Parameters.AddWithValue("@cuenta", idCuentaResultados);
                        cmdUpdateRes.ExecuteNonQuery();
                    }

                    // PASO 2: Trasladar saldo de Resultados a Utilidades Retenidas o Pérdidas Acumuladas
                    numeroPartida++;

                    string comentario2 = "Traslado de Utilidades/Pérdidas del Ejercicio";

                    string insertPartida2 = @"INSERT INTO partida (numero_partida, fecha, comentario) 
                                            VALUES (@numero, @fecha, @comentario)";
                    MySqlCommand cmdPartida2 = new MySqlCommand(insertPartida2, conn, transaccion);
                    cmdPartida2.Parameters.AddWithValue("@numero", numeroPartida);
                    cmdPartida2.Parameters.AddWithValue("@fecha", dtpFechaFin.Value);
                    cmdPartida2.Parameters.AddWithValue("@comentario", comentario2);
                    cmdPartida2.ExecuteNonQuery();

                    int idPartida2 = (int)cmdPartida2.LastInsertedId;

                    if (resultadoEjercicio >= 0)
                    {
                        // Hay ganancia - Trasladar a Utilidades Retenidas
                        string queryUtilidades = "SELECT id_cuenta FROM cuenta WHERE nombre_cuenta LIKE '%Utilidades Retenidas%' LIMIT 1";
                        MySqlCommand cmdUtil = new MySqlCommand(queryUtilidades, conn, transaccion);
                        object objIdUtil = cmdUtil.ExecuteScalar();

                        if (objIdUtil == null)
                        {
                            throw new Exception("No se encontró la cuenta 'Utilidades Retenidas'");
                        }

                        int idCuentaUtilidades = Convert.ToInt32(objIdUtil);

                        // Debitar Resultados del Ejercicio
                        string insertDetalleRes = @"INSERT INTO detalle_partida (id_partida, id_cuenta, debe, haber) 
                                                   VALUES (@partida, @cuenta, @debe, 0)";
                        MySqlCommand cmdDetalleRes = new MySqlCommand(insertDetalleRes, conn, transaccion);
                        cmdDetalleRes.Parameters.AddWithValue("@partida", idPartida2);
                        cmdDetalleRes.Parameters.AddWithValue("@cuenta", idCuentaResultados);
                        cmdDetalleRes.Parameters.AddWithValue("@debe", resultadoEjercicio);
                        cmdDetalleRes.ExecuteNonQuery();

                        // Actualizar Resultados del Ejercicio
                        string updateRes = @"UPDATE cuenta 
                                           SET saldo_deudor = saldo_deudor + @debe,
                                               saldo_acreedor = 0,
                                               saldo_deudor = 0
                                           WHERE id_cuenta = @cuenta";
                        MySqlCommand cmdUpdateRes2 = new MySqlCommand(updateRes, conn, transaccion);
                        cmdUpdateRes2.Parameters.AddWithValue("@debe", resultadoEjercicio);
                        cmdUpdateRes2.Parameters.AddWithValue("@cuenta", idCuentaResultados);
                        cmdUpdateRes2.ExecuteNonQuery();

                        // Acreditar Utilidades Retenidas
                        string insertDetalleUtil = @"INSERT INTO detalle_partida (id_partida, id_cuenta, debe, haber) 
                                                    VALUES (@partida, @cuenta, 0, @haber)";
                        MySqlCommand cmdDetalleUtil = new MySqlCommand(insertDetalleUtil, conn, transaccion);
                        cmdDetalleUtil.Parameters.AddWithValue("@partida", idPartida2);
                        cmdDetalleUtil.Parameters.AddWithValue("@cuenta", idCuentaUtilidades);
                        cmdDetalleUtil.Parameters.AddWithValue("@haber", resultadoEjercicio);
                        cmdDetalleUtil.ExecuteNonQuery();

                        // Actualizar Utilidades Retenidas
                        string updateUtil = @"UPDATE cuenta 
                                            SET saldo_acreedor = saldo_acreedor + @haber
                                            WHERE id_cuenta = @cuenta";
                        MySqlCommand cmdUpdateUtil = new MySqlCommand(updateUtil, conn, transaccion);
                        cmdUpdateUtil.Parameters.AddWithValue("@haber", resultadoEjercicio);
                        cmdUpdateUtil.Parameters.AddWithValue("@cuenta", idCuentaUtilidades);
                        cmdUpdateUtil.ExecuteNonQuery();
                    }
                    else
                    {
                        // Hay pérdida - Trasladar a Pérdidas Acumuladas
                        string queryPerdidas = "SELECT id_cuenta FROM cuenta WHERE nombre_cuenta LIKE '%Pérdidas Acumuladas%' LIMIT 1";
                        MySqlCommand cmdPerd = new MySqlCommand(queryPerdidas, conn, transaccion);
                        object objIdPerd = cmdPerd.ExecuteScalar();

                        if (objIdPerd == null)
                        {
                            throw new Exception("No se encontró la cuenta 'Pérdidas Acumuladas'");
                        }

                        int idCuentaPerdidas = Convert.ToInt32(objIdPerd);

                        decimal perdidaAbsoluta = Math.Abs(resultadoEjercicio);

                        // Acreditar Resultados del Ejercicio
                        string insertDetalleRes = @"INSERT INTO detalle_partida (id_partida, id_cuenta, debe, haber) 
                                                   VALUES (@partida, @cuenta, 0, @haber)";
                        MySqlCommand cmdDetalleRes = new MySqlCommand(insertDetalleRes, conn, transaccion);
                        cmdDetalleRes.Parameters.AddWithValue("@partida", idPartida2);
                        cmdDetalleRes.Parameters.AddWithValue("@cuenta", idCuentaResultados);
                        cmdDetalleRes.Parameters.AddWithValue("@haber", perdidaAbsoluta);
                        cmdDetalleRes.ExecuteNonQuery();

                        // Actualizar Resultados del Ejercicio
                        string updateRes = @"UPDATE cuenta 
                                           SET saldo_acreedor = saldo_acreedor + @haber,
                                               saldo_deudor = 0,
                                               saldo_acreedor = 0
                                           WHERE id_cuenta = @cuenta";
                        MySqlCommand cmdUpdateRes2 = new MySqlCommand(updateRes, conn, transaccion);
                        cmdUpdateRes2.Parameters.AddWithValue("@haber", perdidaAbsoluta);
                        cmdUpdateRes2.Parameters.AddWithValue("@cuenta", idCuentaResultados);
                        cmdUpdateRes2.ExecuteNonQuery();

                        // Debitar Pérdidas Acumuladas
                        string insertDetallePerd = @"INSERT INTO detalle_partida (id_partida, id_cuenta, debe, haber) 
                                                    VALUES (@partida, @cuenta, @debe, 0)";
                        MySqlCommand cmdDetallePerd = new MySqlCommand(insertDetallePerd, conn, transaccion);
                        cmdDetallePerd.Parameters.AddWithValue("@partida", idPartida2);
                        cmdDetallePerd.Parameters.AddWithValue("@cuenta", idCuentaPerdidas);
                        cmdDetallePerd.Parameters.AddWithValue("@debe", perdidaAbsoluta);
                        cmdDetallePerd.ExecuteNonQuery();

                        // Actualizar Pérdidas Acumuladas
                        string updatePerd = @"UPDATE cuenta 
                                            SET saldo_deudor = saldo_deudor + @debe
                                            WHERE id_cuenta = @cuenta";
                        MySqlCommand cmdUpdatePerd = new MySqlCommand(updatePerd, conn, transaccion);
                        cmdUpdatePerd.Parameters.AddWithValue("@debe", perdidaAbsoluta);
                        cmdUpdatePerd.Parameters.AddWithValue("@cuenta", idCuentaPerdidas);
                        cmdUpdatePerd.ExecuteNonQuery();
                    }

                    // Registrar el cierre en la tabla cierre_contable
                    string insertCierre = @"INSERT INTO cierre_contable (fecha_cierre, periodo, resultado, tipo_resultado)
                                          VALUES (@fecha, @periodo, @resultado, @tipo)";
                    MySqlCommand cmdCierre = new MySqlCommand(insertCierre, conn, transaccion);
                    cmdCierre.Parameters.AddWithValue("@fecha", DateTime.Now);
                    // Formato corto para que quepa en VARCHAR(20)
                    string periodoCorto = dtpFechaInicio.Value.ToString("dd/MM/yy") + "-" + dtpFechaFin.Value.ToString("dd/MM/yy");
                    cmdCierre.Parameters.AddWithValue("@periodo", periodoCorto);
                    cmdCierre.Parameters.AddWithValue("@resultado", Math.Abs(resultadoEjercicio));
                    cmdCierre.Parameters.AddWithValue("@tipo", resultadoEjercicio >= 0 ? "GANANCIA" : "PERDIDA");
                    cmdCierre.ExecuteNonQuery();

                    transaccion.Commit();

                    MessageBox.Show(
                        "Cierre contable realizado exitosamente.\n\n" +
                        "Se crearon las partidas:\n" +
                        "- Partida #" + (numeroPartida - 1) + ": Cierre de cuentas de Ingresos y Gastos\n" +
                        "- Partida #" + numeroPartida + ": Traslado de " +
                        (resultadoEjercicio >= 0 ? "Utilidades" : "Pérdidas") + "\n\n" +
                        (resultadoEjercicio >= 0 ? "Utilidad: Q" : "Pérdida: Q") +
                        Math.Abs(resultadoEjercicio).ToString("N2"),
                        "Cierre Exitoso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    btnLimpiar_Click(null, null);
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al realizar el cierre contable: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dgvIngresos.DataSource = null;
            dgvGastos.DataSource = null;
            lblTotalIngresos.Text = "Total Ingresos: Q0.00";
            lblTotalGastos.Text = "Total Gastos: Q0.00";
            lblResultado.Text = "Resultado: Q0.00";
            lblResultado.ForeColor = System.Drawing.Color.Black;
            totalIngresos = 0;
            totalGastos = 0;
            resultadoEjercicio = 0;
            btnRealizarCierre.Enabled = false;
            dtpFechaInicio.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpFechaFin.Value = DateTime.Now;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRealizarCierre_Click_1(object sender, EventArgs e)
        {

        }

        private void lblResultado_Click(object sender, EventArgs e)
        {

        }

        private void groupBoxIngresos_Enter(object sender, EventArgs e)
        {

        }
    }
}