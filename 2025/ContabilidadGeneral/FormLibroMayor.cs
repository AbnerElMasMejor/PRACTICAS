using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ContabilidadGeneral.Datos;

namespace ContabilidadGeneral
{
    public partial class FormLibroMayor : Form
    {
        private ConexionBD conexion = new ConexionBD();

        public FormLibroMayor()
        {
            InitializeComponent();
        }

        private void FormLibroMayor_Load(object sender, EventArgs e)
        {
            CargarCuentas();
            ConfigurarDataGridView();

            dtpFechaInicio.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpFechaFin.Value = DateTime.Now;

            btnConsultar.Click += btnConsultar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnExportar.Click += btnExportar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }

        private void ConfigurarDataGridView()
        {
            dgvMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMovimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovimientos.ReadOnly = true;
            dgvMovimientos.AllowUserToAddRows = false;
        }

        // MODIFICADO: Ahora INCLUYE la cuenta de Resultados (tipo 6)
        private void CargarCuentas()
        {
            try
            {
                MySqlConnection conn = conexion.ObtenerConexion();
                conn.Open();

                // Mostrar TODAS las cuentas, incluyendo tipo 6
                string query = @"SELECT id_cuenta, 
                                CONCAT(codigo_cuenta, ' - ', nombre_cuenta) as cuenta,
                                codigo_cuenta
                                FROM cuenta
                                ORDER BY codigo_cuenta";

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

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (cboCuenta.SelectedValue == null)
            {
                MessageBox.Show("Seleccione una cuenta", "Validación");
                return;
            }

            if (dtpFechaInicio.Value > dtpFechaFin.Value)
            {
                MessageBox.Show("La fecha de inicio no puede ser mayor a la fecha fin", "Validación");
                return;
            }

            ConsultarMovimientos();
        }

        private void ConsultarMovimientos()
        {
            try
            {
                dgvMovimientos.DataSource = null;
                lblCuentaSeleccionada.Text = "Cuenta: ";
                lblSaldoInicial.Text = "Saldo Inicial: 0.00";
                lblTotalDebe.Text = "Total Debe: 0.00";
                lblTotalHaber.Text = "Total Haber: 0.00";
                lblSaldoFinal.Text = "Saldo Final: 0.00";
                lblCantidadMovimientos.Text = "Movimientos: 0";

                int idCuenta = Convert.ToInt32(cboCuenta.SelectedValue);

                MySqlConnection conn = conexion.ObtenerConexion();
                conn.Open();

                string queryCuenta = @"SELECT CONCAT(codigo_cuenta, ' - ', nombre_cuenta) as cuenta,
                              id_tipo
                              FROM cuenta WHERE id_cuenta = @id";
                MySqlCommand cmdCuenta = new MySqlCommand(queryCuenta, conn);
                cmdCuenta.Parameters.AddWithValue("@id", idCuenta);
                MySqlDataReader readerCuenta = cmdCuenta.ExecuteReader();

                string nombreCuenta = "";
                int idTipo = 0;
                if (readerCuenta.Read())
                {
                    nombreCuenta = readerCuenta["cuenta"].ToString();
                    idTipo = Convert.ToInt32(readerCuenta["id_tipo"]);
                }
                readerCuenta.Close();

                lblCuentaSeleccionada.Text = "Cuenta: " + nombreCuenta;

                string querySaldoInicial = @"SELECT 
                                    IFNULL(SUM(debe), 0) as total_debe,
                                    IFNULL(SUM(haber), 0) as total_haber
                                    FROM detalle_partida dp
                                    INNER JOIN partida p ON dp.id_partida = p.id_partida
                                    WHERE dp.id_cuenta = @id 
                                    AND DATE(p.fecha) < DATE(@fechaInicio)";

                MySqlCommand cmdSaldoInicial = new MySqlCommand(querySaldoInicial, conn);
                cmdSaldoInicial.Parameters.AddWithValue("@id", idCuenta);
                cmdSaldoInicial.Parameters.AddWithValue("@fechaInicio", dtpFechaInicio.Value.Date);

                MySqlDataReader reader = cmdSaldoInicial.ExecuteReader();
                decimal saldoInicial = 0;
                decimal debeInicial = 0;
                decimal haberInicial = 0;

                if (reader.Read())
                {
                    debeInicial = Convert.ToDecimal(reader["total_debe"]);
                    haberInicial = Convert.ToDecimal(reader["total_haber"]);

                    // Naturaleza DEUDORA: Activos (1) y Pérdidas (5)
                    if (idTipo == 1 || idTipo == 5)
                    {
                        saldoInicial = debeInicial - haberInicial;
                    }
                    // Naturaleza ACREEDORA: Pasivos (2), Capital (3), Ganancias (4), Resultados (6)
                    else if (idTipo == 2 || idTipo == 3 || idTipo == 4 || idTipo == 6)
                    {
                        saldoInicial = haberInicial - debeInicial;
                    }
                }
                reader.Close();

                string queryMovimientos = @"SELECT 
                                  p.fecha as 'Fecha',
                                  p.numero_partida as 'No. Partida',
                                  p.comentario as 'Descripción',
                                  dp.debe as 'Debe',
                                  dp.haber as 'Haber',
                                  p.id_partida,
                                  dp.id_cuenta
                                  FROM detalle_partida dp
                                  INNER JOIN partida p ON dp.id_partida = p.id_partida
                                  WHERE dp.id_cuenta = @id
                                  AND DATE(p.fecha) >= DATE(@fechaInicio) 
                                  AND DATE(p.fecha) <= DATE(@fechaFin)
                                  ORDER BY p.fecha, p.numero_partida";

                MySqlDataAdapter adapter = new MySqlDataAdapter(queryMovimientos, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@id", idCuenta);
                adapter.SelectCommand.Parameters.AddWithValue("@fechaInicio", dtpFechaInicio.Value.Date);
                adapter.SelectCommand.Parameters.AddWithValue("@fechaFin", dtpFechaFin.Value.Date);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dt.Columns.Add("Saldo", typeof(decimal));

                decimal saldoAcumulado = saldoInicial;
                decimal totalDebe = 0;
                decimal totalHaber = 0;

                foreach (DataRow row in dt.Rows)
                {
                    decimal debe = Convert.ToDecimal(row["Debe"]);
                    decimal haber = Convert.ToDecimal(row["Haber"]);

                    // Naturaleza DEUDORA: Activos (1) y Pérdidas (5)
                    if (idTipo == 1 || idTipo == 5)
                    {
                        saldoAcumulado += debe - haber;
                    }
                    // Naturaleza ACREEDORA: Pasivos (2), Capital (3), Ganancias (4), Resultados (6)
                    else
                    {
                        saldoAcumulado += haber - debe;
                    }

                    row["Saldo"] = saldoAcumulado;

                    totalDebe += debe;
                    totalHaber += haber;
                }

                if (dt.Columns.Contains("id_partida"))
                    dt.Columns["id_partida"].ColumnMapping = MappingType.Hidden;
                if (dt.Columns.Contains("id_cuenta"))
                    dt.Columns["id_cuenta"].ColumnMapping = MappingType.Hidden;

                dgvMovimientos.DataSource = dt;

                if (dgvMovimientos.Columns.Contains("Fecha"))
                {
                    dgvMovimientos.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvMovimientos.Columns["Fecha"].Width = 130;
                }
                if (dgvMovimientos.Columns.Contains("No. Partida"))
                    dgvMovimientos.Columns["No. Partida"].Width = 80;
                if (dgvMovimientos.Columns.Contains("Descripción"))
                    dgvMovimientos.Columns["Descripción"].Width = 250;
                if (dgvMovimientos.Columns.Contains("Debe"))
                {
                    dgvMovimientos.Columns["Debe"].DefaultCellStyle.Format = "N2";
                    dgvMovimientos.Columns["Debe"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvMovimientos.Columns["Debe"].Width = 100;
                }
                if (dgvMovimientos.Columns.Contains("Haber"))
                {
                    dgvMovimientos.Columns["Haber"].DefaultCellStyle.Format = "N2";
                    dgvMovimientos.Columns["Haber"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvMovimientos.Columns["Haber"].Width = 100;
                }
                if (dgvMovimientos.Columns.Contains("Saldo"))
                {
                    dgvMovimientos.Columns["Saldo"].DefaultCellStyle.Format = "N2";
                    dgvMovimientos.Columns["Saldo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvMovimientos.Columns["Saldo"].Width = 100;
                }

                foreach (DataGridViewRow row in dgvMovimientos.Rows)
                {
                    if (row.Cells["Saldo"].Value != null)
                    {
                        decimal saldo = Convert.ToDecimal(row.Cells["Saldo"].Value);
                        if (saldo < 0)
                        {
                            row.Cells["Saldo"].Style.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                }

                lblSaldoInicial.Text = "Saldo Inicial: " + saldoInicial.ToString("N2");
                lblTotalDebe.Text = "Total Debe: " + totalDebe.ToString("N2");
                lblTotalHaber.Text = "Total Haber: " + totalHaber.ToString("N2");
                lblSaldoFinal.Text = "Saldo Final: " + saldoAcumulado.ToString("N2");

                if (saldoAcumulado < 0)
                {
                    lblSaldoFinal.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    lblSaldoFinal.ForeColor = System.Drawing.Color.Green;
                }

                lblCantidadMovimientos.Text = "Movimientos: " + dt.Rows.Count.ToString();

                if (dt.Rows.Count > 0)
                {
                    DataRow filaTotales = dt.NewRow();
                    filaTotales["Descripción"] = "Totales:";
                    filaTotales["Debe"] = totalDebe;
                    filaTotales["Haber"] = totalHaber;
                    filaTotales["Saldo"] = DBNull.Value;
                    dt.Rows.Add(filaTotales);

                    DataRow filaSaldo = dt.NewRow();
                    filaSaldo["Descripción"] = "Saldo Final:";
                    filaSaldo["Debe"] = DBNull.Value;
                    filaSaldo["Haber"] = DBNull.Value;
                    filaSaldo["Saldo"] = saldoAcumulado;
                    dt.Rows.Add(filaSaldo);

                    dgvMovimientos.Columns["Descripción"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                    int filaTotalIndex = dgvMovimientos.Rows.Count - 2;
                    int filaSaldoIndex = dgvMovimientos.Rows.Count - 1;

                    dgvMovimientos.Rows[filaTotalIndex].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
                    dgvMovimientos.Rows[filaSaldoIndex].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
                    dgvMovimientos.Rows[filaSaldoIndex].DefaultCellStyle.ForeColor = System.Drawing.Color.DarkGreen;
                }

                conn.Close();

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No se encontraron movimientos para esta cuenta en el periodo seleccionado",
                        "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar movimientos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dgvMovimientos.DataSource = null;
            lblCuentaSeleccionada.Text = "Cuenta: ";
            lblSaldoInicial.Text = "Saldo Inicial: 0.00";
            lblTotalDebe.Text = "Total Debe: 0.00";
            lblTotalHaber.Text = "Total Haber: 0.00";
            lblSaldoFinal.Text = "Saldo Final: 0.00";
            lblCantidadMovimientos.Text = "Movimientos: 0";
            lblSaldoFinal.ForeColor = System.Drawing.Color.Black;
            dtpFechaInicio.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpFechaFin.Value = DateTime.Now;
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvMovimientos.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar", "Validación");
                return;
            }

            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Archivo de texto|*.txt|Todos los archivos|*.*";
                saveDialog.Title = "Exportar Libro Mayor";
                saveDialog.FileName = "LibroMayor_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(saveDialog.FileName))
                    {
                        file.WriteLine("LIBRO MAYOR");
                        file.WriteLine("===========================================");
                        file.WriteLine(lblCuentaSeleccionada.Text);
                        file.WriteLine("Periodo: " + dtpFechaInicio.Value.ToString("dd/MM/yyyy") +
                            " al " + dtpFechaFin.Value.ToString("dd/MM/yyyy"));
                        file.WriteLine("===========================================");
                        file.WriteLine();
                        file.WriteLine(lblSaldoInicial.Text);
                        file.WriteLine();

                        file.WriteLine(string.Format("{0,-12} {1,-12} {2,-30} {3,12} {4,12} {5,12}",
                            "FECHA", "PARTIDA", "DESCRIPCIÓN", "DEBE", "HABER", "SALDO"));
                        file.WriteLine(new string('-', 90));

                        foreach (DataGridViewRow row in dgvMovimientos.Rows)
                        {
                            file.WriteLine(string.Format("{0,-12} {1,-12} {2,-30} {3,12:N2} {4,12:N2} {5,12:N2}",
                                Convert.ToDateTime(row.Cells["Fecha"].Value).ToString("dd/MM/yyyy"),
                                row.Cells["No. Partida"].Value,
                                row.Cells["Descripción"].Value.ToString().Substring(0,
                                    Math.Min(30, row.Cells["Descripción"].Value.ToString().Length)),
                                row.Cells["Debe"].Value,
                                row.Cells["Haber"].Value,
                                row.Cells["Saldo"].Value));
                        }

                        file.WriteLine(new string('-', 90));
                        file.WriteLine();
                        file.WriteLine(lblTotalDebe.Text);
                        file.WriteLine(lblTotalHaber.Text);
                        file.WriteLine(lblSaldoFinal.Text);
                    }

                    MessageBox.Show("Archivo exportado exitosamente", "Éxito");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar: " + ex.Message);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExportar_Click_1(object sender, EventArgs e)
        {

        }
    }
}