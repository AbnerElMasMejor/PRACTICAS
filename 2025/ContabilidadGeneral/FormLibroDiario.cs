using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ContabilidadGeneral.Datos;

namespace ContabilidadGeneral
{
    public partial class FormLibroDiario : Form
    {
        private ConexionBD conexion = new ConexionBD();
        private DataTable dtDetalle;
        private decimal totalDebe = 0;
        private decimal totalHaber = 0;

        public FormLibroDiario()
        {
            InitializeComponent();
        }

        private void FormLibroDiario_Load(object sender, EventArgs e)
        {
            CargarCuentas();
            CrearTablaDetalle();
            ObtenerNuevoNumeroPartida();
            CargarPartidas();
            dtpFecha.Value = DateTime.Now;
        }

        // Crear la tabla temporal para el detalle
        private void CrearTablaDetalle()
        {
            dtDetalle = new DataTable();
            dtDetalle.Columns.Add("id_cuenta", typeof(int));
            dtDetalle.Columns.Add("Código", typeof(string));
            dtDetalle.Columns.Add("Cuenta", typeof(string));
            dtDetalle.Columns.Add("Debe", typeof(decimal));
            dtDetalle.Columns.Add("Haber", typeof(decimal));
            dtDetalle.Columns.Add("id_tipo", typeof(int));

            dgvDetalle.DataSource = dtDetalle;
            dgvDetalle.Columns["id_cuenta"].Visible = false;
            dgvDetalle.Columns["id_tipo"].Visible = false;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.ReadOnly = true;
        }

        // Cargar cuentas en el ComboBox (excepto la cuenta de Resultados tipo 6)
        private void CargarCuentas()
        {
            try
            {
                MySqlConnection conn = conexion.ObtenerConexion();
                conn.Open();

                string query = @"SELECT c.id_cuenta, 
                                CONCAT(c.codigo_cuenta, ' - ', c.nombre_cuenta) as cuenta,
                                c.codigo_cuenta, c.nombre_cuenta, c.id_tipo
                                FROM cuenta c
                                WHERE c.id_tipo != 6
                                AND NOT EXISTS (
                                    SELECT 1 FROM cuenta hijo 
                                    WHERE hijo.id_padre = c.id_cuenta
                                )
                                ORDER BY c.codigo_cuenta";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                cboCuenta.DataSource = dt;
                cboCuenta.DisplayMember = "cuenta";
                cboCuenta.ValueMember = "id_cuenta";

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar cuentas: " + ex.Message);
            }
        }

        // Obtener el siguiente número de partida
        private void ObtenerNuevoNumeroPartida()
        {
            try
            {
                MySqlConnection conn = conexion.ObtenerConexion();
                conn.Open();

                string query = "SELECT IFNULL(MAX(numero_partida), 0) + 1 FROM partida";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                int numero = Convert.ToInt32(cmd.ExecuteScalar());

                txtNumeroPartida.Text = numero.ToString();

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener número de partida: " + ex.Message);
            }
        }

        // Botón Agregar línea al detalle
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cboCuenta.SelectedValue == null)
            {
                MessageBox.Show("Seleccione una cuenta", "Validación");
                return;
            }

            decimal debe = 0, haber = 0;

            if (!string.IsNullOrEmpty(txtDebe.Text))
            {
                if (!decimal.TryParse(txtDebe.Text, out debe))
                {
                    MessageBox.Show("El monto del Debe no es válido", "Validación");
                    return;
                }
            }

            if (!string.IsNullOrEmpty(txtHaber.Text))
            {
                if (!decimal.TryParse(txtHaber.Text, out haber))
                {
                    MessageBox.Show("El monto del Haber no es válido", "Validación");
                    return;
                }
            }

            if (debe > 0 && haber > 0)
            {
                MessageBox.Show("Una cuenta no puede tener Debe y Haber al mismo tiempo", "Validación");
                return;
            }

            if (debe == 0 && haber == 0)
            {
                MessageBox.Show("Debe ingresar un monto en Debe o Haber", "Validación");
                return;
            }

            DataRowView row = (DataRowView)cboCuenta.SelectedItem;
            int idTipo = Convert.ToInt32(row["id_tipo"]);
            string nombreCuenta = row["nombre_cuenta"].ToString();
            string codigoCuenta = row["codigo_cuenta"].ToString();

            if (idTipo == 5 && haber > 0)
            {
                MessageBox.Show("Las cuentas de Pérdidas solo pueden registrar saldos Deudores", "Validación");
                return;
            }

            if (idTipo == 4 && debe > 0)
            {
                MessageBox.Show("Las cuentas de Ganancias solo pueden registrar saldos Acreedores", "Validación");
                return;
            }

            int idCuenta = Convert.ToInt32(cboCuenta.SelectedValue);
            dtDetalle.Rows.Add(idCuenta, codigoCuenta, nombreCuenta, debe, haber, idTipo);

            CalcularTotales();

            txtDebe.Clear();
            txtHaber.Clear();
            cboCuenta.Focus();
        }

        // Calcular totales
        private void CalcularTotales()
        {
            totalDebe = 0;
            totalHaber = 0;

            foreach (DataRow row in dtDetalle.Rows)
            {
                totalDebe += Convert.ToDecimal(row["Debe"]);
                totalHaber += Convert.ToDecimal(row["Haber"]);
            }

            lblTotalDebe.Text = "Total Debe: " + totalDebe.ToString("N2");
            lblTotalHaber.Text = "Total Haber: " + totalHaber.ToString("N2");

            decimal diferencia = totalDebe - totalHaber;
            lblDiferencia.Text = "Diferencia: " + diferencia.ToString("N2");

            if (diferencia == 0)
                lblDiferencia.ForeColor = System.Drawing.Color.Green;
            else
                lblDiferencia.ForeColor = System.Drawing.Color.Red;
        }

        // Validar si hay cierres contables que afecten esta partida
        private bool ValidarCierreContable(DateTime fechaPartida, DataTable detalles)
        {
            try
            {
                bool tieneCuentasTemporales = false;
                foreach (DataRow row in detalles.Rows)
                {
                    int idTipo = Convert.ToInt32(row["id_tipo"]);
                    if (idTipo == 4 || idTipo == 5)
                    {
                        tieneCuentasTemporales = true;
                        break;
                    }
                }

                if (!tieneCuentasTemporales)
                    return true;

                MySqlConnection conn = conexion.ObtenerConexion();
                conn.Open();

                string query = @"SELECT COUNT(*) 
                                FROM cierre_contable 
                                WHERE fecha_cierre >= @fechaPartida";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@fechaPartida", fechaPartida);
                int cierresPosteriores = Convert.ToInt32(cmd.ExecuteScalar());

                conn.Close();

                if (cierresPosteriores > 0)
                {
                    conn.Open();
                    string queryFecha = @"SELECT MIN(fecha_cierre) 
                                        FROM cierre_contable 
                                        WHERE fecha_cierre >= @fechaPartida";
                    MySqlCommand cmdFecha = new MySqlCommand(queryFecha, conn);
                    cmdFecha.Parameters.AddWithValue("@fechaPartida", fechaPartida);
                    DateTime fechaCierre = Convert.ToDateTime(cmdFecha.ExecuteScalar());
                    conn.Close();

                    MessageBox.Show(
                        "No se puede registrar esta partida porque ya existe un cierre contable.\n\n" +
                        "Fecha de la partida: " + fechaPartida.ToString("dd/MM/yyyy HH:mm") + "\n" +
                        "Fecha del cierre: " + fechaCierre.ToString("dd/MM/yyyy HH:mm") + "\n\n" +
                        "Las cuentas de Ingresos y Gastos ya fueron cerradas en ese periodo.\n" +
                        "Debe registrar la partida en una fecha posterior al cierre o eliminar el cierre contable.",
                        "Cierre Contable Detectado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar cierre contable: " + ex.Message, "Error");
                return false;
            }
        }

        // NUEVA FUNCIÓN: Actualizar saldos de cuentas padre recursivamente
        private void ActualizarSaldosCuentasPadre(int idCuenta, decimal debe, decimal haber, MySqlConnection conn, MySqlTransaction transaccion)
        {
            try
            {
                // Obtener el id_padre de la cuenta actual
                string queryPadre = "SELECT id_padre FROM cuenta WHERE id_cuenta = @id";
                MySqlCommand cmdPadre = new MySqlCommand(queryPadre, conn, transaccion);
                cmdPadre.Parameters.AddWithValue("@id", idCuenta);
                object objPadre = cmdPadre.ExecuteScalar();

                // Si tiene padre, actualizar su saldo
                if (objPadre != null && objPadre != DBNull.Value)
                {
                    int idPadre = Convert.ToInt32(objPadre);

                    // Actualizar saldo del padre
                    string queryUpdate = @"UPDATE cuenta 
                                         SET saldo_deudor = saldo_deudor + @debe,
                                             saldo_acreedor = saldo_acreedor + @haber
                                         WHERE id_cuenta = @cuenta";
                    MySqlCommand cmdUpdate = new MySqlCommand(queryUpdate, conn, transaccion);
                    cmdUpdate.Parameters.AddWithValue("@debe", debe);
                    cmdUpdate.Parameters.AddWithValue("@haber", haber);
                    cmdUpdate.Parameters.AddWithValue("@cuenta", idPadre);
                    cmdUpdate.ExecuteNonQuery();

                    // Recursivamente actualizar el padre del padre (abuelo)
                    ActualizarSaldosCuentasPadre(idPadre, debe, haber, conn, transaccion);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar cuentas padre: " + ex.Message);
            }
        }

        // Botón Guardar Partida (MODIFICADO)
        private void btnGuardarPartida_Click(object sender, EventArgs e)
        {
            if (dtDetalle.Rows.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un detalle a la partida", "Validación");
                return;
            }

            if (totalDebe != totalHaber)
            {
                MessageBox.Show("La partida no está cuadrada. El Debe debe ser igual al Haber", "Validación");
                return;
            }

            if (!ValidarCierreContable(dtpFecha.Value, dtDetalle))
            {
                return;
            }

            try
            {
                MySqlConnection conn = conexion.ObtenerConexion();
                conn.Open();

                MySqlTransaction transaccion = conn.BeginTransaction();

                try
                {
                    // Insertar la partida
                    string queryPartida = @"INSERT INTO partida (numero_partida, fecha, comentario) 
                                          VALUES (@numero, @fecha, @comentario)";
                    MySqlCommand cmdPartida = new MySqlCommand(queryPartida, conn, transaccion);
                    cmdPartida.Parameters.AddWithValue("@numero", txtNumeroPartida.Text);
                    cmdPartida.Parameters.AddWithValue("@fecha", dtpFecha.Value);
                    cmdPartida.Parameters.AddWithValue("@comentario", txtComentario.Text);
                    cmdPartida.ExecuteNonQuery();

                    int idPartida = (int)cmdPartida.LastInsertedId;

                    // Insertar cada detalle
                    foreach (DataRow row in dtDetalle.Rows)
                    {
                        int idCuenta = Convert.ToInt32(row["id_cuenta"]);
                        decimal debe = Convert.ToDecimal(row["Debe"]);
                        decimal haber = Convert.ToDecimal(row["Haber"]);

                        string queryDetalle = @"INSERT INTO detalle_partida (id_partida, id_cuenta, debe, haber) 
                                              VALUES (@partida, @cuenta, @debe, @haber)";
                        MySqlCommand cmdDetalle = new MySqlCommand(queryDetalle, conn, transaccion);
                        cmdDetalle.Parameters.AddWithValue("@partida", idPartida);
                        cmdDetalle.Parameters.AddWithValue("@cuenta", idCuenta);
                        cmdDetalle.Parameters.AddWithValue("@debe", debe);
                        cmdDetalle.Parameters.AddWithValue("@haber", haber);
                        cmdDetalle.ExecuteNonQuery();

                        // Actualizar saldos de la cuenta hija
                        string queryUpdate = @"UPDATE cuenta 
                                             SET saldo_deudor = saldo_deudor + @debe,
                                                 saldo_acreedor = saldo_acreedor + @haber
                                             WHERE id_cuenta = @cuenta";
                        MySqlCommand cmdUpdate = new MySqlCommand(queryUpdate, conn, transaccion);
                        cmdUpdate.Parameters.AddWithValue("@debe", debe);
                        cmdUpdate.Parameters.AddWithValue("@haber", haber);
                        cmdUpdate.Parameters.AddWithValue("@cuenta", idCuenta);
                        cmdUpdate.ExecuteNonQuery();

                        // ⭐ NUEVO: Actualizar saldos de las cuentas padre
                        ActualizarSaldosCuentasPadre(idCuenta, debe, haber, conn, transaccion);
                    }

                    transaccion.Commit();
                    MessageBox.Show("Partida guardada exitosamente", "Éxito");

                    LimpiarFormulario();
                    CargarPartidas();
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
                MessageBox.Show("Error al guardar la partida: " + ex.Message);
            }
        }

        private void btnNuevaPartida_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnEliminarLinea_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.SelectedRows.Count > 0)
            {
                int index = dgvDetalle.SelectedRows[0].Index;
                dtDetalle.Rows.RemoveAt(index);
                CalcularTotales();
            }
            else
            {
                MessageBox.Show("Seleccione una línea para eliminar", "Validación");
            }
        }

        private void CargarPartidas()
        {
            try
            {
                MySqlConnection conn = conexion.ObtenerConexion();
                conn.Open();

                string query = @"SELECT id_partida, numero_partida as 'Número', 
                        DATE_FORMAT(fecha, '%d/%m/%Y %H:%i') as 'Fecha',
                        comentario as 'Comentario'
                        FROM partida
                        ORDER BY numero_partida DESC
                        LIMIT 20";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvPartidas.DataSource = dt;
                dgvPartidas.Columns["id_partida"].Visible = false;

                dgvPartidas.ClearSelection();
                dgvPartidas.CurrentCell = null;
                dgvPartidas.Invalidate();
                dgvPartidas.Update();

                dgvPartidas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvPartidas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                dgvPartidas.CellClick += dgvPartidas_CellClick;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar partidas: " + ex.Message);
            }
        }

        private void dgvPartidas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    int idPartida = Convert.ToInt32(dgvPartidas.Rows[e.RowIndex].Cells["id_partida"].Value);
                    CargarDetallePartida(idPartida);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar detalle: " + ex.Message);
                }
            }
        }

        private void CargarDetallePartida(int idPartida)
        {
            try
            {
                MySqlConnection conn = conexion.ObtenerConexion();
                conn.Open();

                string query = @"SELECT c.codigo_cuenta as 'Código',
                                c.nombre_cuenta as 'Cuenta',
                                dp.debe as 'Debe',
                                dp.haber as 'Haber',
                                c.id_tipo
                                FROM detalle_partida dp
                                INNER JOIN cuenta c ON dp.id_cuenta = c.id_cuenta
                                WHERE dp.id_partida = @id
                                ORDER BY dp.id_detalle";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@id", idPartida);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dtDetalle.Clear();

                decimal totalDebePartida = 0;
                decimal totalHaberPartida = 0;

                foreach (DataRow row in dt.Rows)
                {
                    dtDetalle.Rows.Add(
                        0,
                        row["Código"],
                        row["Cuenta"],
                        row["Debe"],
                        row["Haber"],
                        row["id_tipo"]
                    );

                    totalDebePartida += Convert.ToDecimal(row["Debe"]);
                    totalHaberPartida += Convert.ToDecimal(row["Haber"]);
                }

                CalcularTotales();

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar detalle de partida: " + ex.Message);
            }
        }

        private void LimpiarFormulario()
        {
            dtDetalle.Clear();
            txtComentario.Clear();
            txtDebe.Clear();
            txtHaber.Clear();
            ObtenerNuevoNumeroPartida();
            dtpFecha.Value = DateTime.Now;
            CalcularTotales();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}