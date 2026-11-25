using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ContabilidadGeneral.Datos;
using System.Collections.Generic;

namespace ContabilidadGeneral
{
    public partial class FormBalanceGeneral : Form
    {
        private ConexionBD conexion = new ConexionBD();
        private decimal totalActivos = 0;
        private decimal totalPasivos = 0;
        private decimal totalCapital = 0;

        public FormBalanceGeneral()
        {
            InitializeComponent();
        }

        private void FormBalanceGeneral_Load(object sender, EventArgs e)
        {
            ConfigurarDataGridViews();
            dtpFecha.Value = DateTime.Now;

            btnGenerar.Click += btnGenerar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnExportar.Click += btnExportar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }

        private void ConfigurarDataGridViews()
        {
            // Configurar DataGridView de Activos
            dgvActivos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActivos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActivos.ReadOnly = true;
            dgvActivos.AllowUserToAddRows = false;

            // Configurar DataGridView de Pasivos
            dgvPasivos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPasivos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPasivos.ReadOnly = true;
            dgvPasivos.AllowUserToAddRows = false;

            // Configurar DataGridView de Capital
            dgvCapital.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCapital.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCapital.ReadOnly = true;
            dgvCapital.AllowUserToAddRows = false;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            GenerarBalanceGeneral();
        }

        private void GenerarBalanceGeneral()
        {
            try
            {
                MySqlConnection conn = conexion.ObtenerConexion();
                conn.Open();

                // PASO 1: Generar estructura jerárquica de ACTIVOS (tipo 1)
                DataTable dtActivos = GenerarEstructuraJerarquica(conn, 1);
                dgvActivos.DataSource = dtActivos;
                FormatearDataGridView(dgvActivos);

                // PASO 2: Generar estructura jerárquica de PASIVOS (tipo 2)
                DataTable dtPasivos = GenerarEstructuraJerarquica(conn, 2);
                dgvPasivos.DataSource = dtPasivos;
                FormatearDataGridView(dgvPasivos);

                // PASO 3: Generar estructura jerárquica de CAPITAL (tipo 3)
                DataTable dtCapital = GenerarEstructuraJerarquica(conn, 3);
                dgvCapital.DataSource = dtCapital;
                FormatearDataGridView(dgvCapital);

                // Calcular totales
                totalActivos = CalcularTotalTipo(dtActivos);
                totalPasivos = CalcularTotalTipo(dtPasivos);
                totalCapital = CalcularTotalTipo(dtCapital);

                // Actualizar labels
                lblTotalActivos.Text = "Total Activos: Q" + totalActivos.ToString("N2");
                lblTotalPasivos.Text = "Total Pasivos: Q" + totalPasivos.ToString("N2");
                lblTotalCapital.Text = "Total Capital: Q" + totalCapital.ToString("N2");

                decimal totalPasivoCapital = totalPasivos + totalCapital;
                lblTotalPasivoCapital.Text = "Total Pasivo + Capital: Q" + totalPasivoCapital.ToString("N2");

                // Verificar ecuación contable
                decimal diferencia = totalActivos - totalPasivoCapital;

                if (Math.Abs(diferencia) < 0.01m) // Tolerancia de 1 centavo
                {
                    lblEcuacion.Text = "✓ Ecuación Contable Balanceada";
                    lblEcuacion.ForeColor = System.Drawing.Color.Green;
                    panelEcuacion.BackColor = System.Drawing.Color.LightGreen;
                }
                else
                {
                    lblEcuacion.Text = "✗ Ecuación Contable Desbalanceada (Diferencia: Q" +
                        Math.Abs(diferencia).ToString("N2") + ")";
                    lblEcuacion.ForeColor = System.Drawing.Color.Red;
                    panelEcuacion.BackColor = System.Drawing.Color.LightCoral;
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar balance general: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable GenerarEstructuraJerarquica(MySqlConnection conn, int idTipo)
        {
            // Obtener todas las cuentas del tipo especificado
            string query = @"SELECT id_cuenta, codigo_cuenta, nombre_cuenta, id_padre,
                            saldo_deudor, saldo_acreedor
                            FROM cuenta
                            WHERE id_tipo = @tipo
                            ORDER BY codigo_cuenta";

            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@tipo", idTipo);
            MySqlDataReader reader = cmd.ExecuteReader();

            DataTable dtCuentas = new DataTable();
            dtCuentas.Load(reader);

            // Crear DataTable para el resultado
            DataTable dtResultado = new DataTable();
            dtResultado.Columns.Add("id_cuenta", typeof(int));
            dtResultado.Columns.Add("Código", typeof(string));
            dtResultado.Columns.Add("Cuenta", typeof(string));
            dtResultado.Columns.Add("Monto", typeof(decimal));
            dtResultado.Columns.Add("Nivel", typeof(int));
            dtResultado.Columns.Add("id_padre", typeof(int));

            // Calcular saldos de cuentas hijas (hojas del árbol)
            Dictionary<int, decimal> saldosCuentas = new Dictionary<int, decimal>();

            foreach (DataRow row in dtCuentas.Rows)
            {
                int idCuenta = Convert.ToInt32(row["id_cuenta"]);

                // Verificar si es cuenta hoja (no tiene hijos)
                bool esHoja = !TieneCuentasHijas(dtCuentas, idCuenta);

                if (esHoja)
                {
                    decimal saldoDeudor = Convert.ToDecimal(row["saldo_deudor"]);
                    decimal saldoAcreedor = Convert.ToDecimal(row["saldo_acreedor"]);

                    // Para Activos (tipo 1): Saldo = Debe - Haber
                    if (idTipo == 1)
                    {
                        saldosCuentas[idCuenta] = saldoDeudor - saldoAcreedor;
                    }
                    // Para Pasivos (tipo 2) y Capital (tipo 3): Saldo = Haber - Debe
                    else
                    {
                        saldosCuentas[idCuenta] = saldoAcreedor - saldoDeudor;
                    }
                }
            }

            // Propagar saldos hacia arriba (de hijas a padres)
            PropagarSaldosHaciaArriba(dtCuentas, saldosCuentas);

            // Construir la estructura jerárquica
            ConstruirEstructuraJerarquica(dtCuentas, dtResultado, saldosCuentas, null, 0);

            return dtResultado;
        }

        private bool TieneCuentasHijas(DataTable dtCuentas, int idCuentaPadre)
        {
            foreach (DataRow row in dtCuentas.Rows)
            {
                if (row["id_padre"] != DBNull.Value)
                {
                    if (Convert.ToInt32(row["id_padre"]) == idCuentaPadre)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private void PropagarSaldosHaciaArriba(DataTable dtCuentas, Dictionary<int, decimal> saldosCuentas)
        {
            // Iterar múltiples veces para asegurar que se propagan todos los niveles
            bool cambios = true;
            int iteraciones = 0;
            int maxIteraciones = 10; // Prevenir loops infinitos

            while (cambios && iteraciones < maxIteraciones)
            {
                cambios = false;
                iteraciones++;

                foreach (DataRow row in dtCuentas.Rows)
                {
                    int idCuenta = Convert.ToInt32(row["id_cuenta"]);

                    // Si tiene hijos, calcular su saldo como suma de los hijos
                    if (TieneCuentasHijas(dtCuentas, idCuenta))
                    {
                        decimal sumaHijos = 0;
                        bool todosHijosTienenSaldo = true;

                        foreach (DataRow rowHijo in dtCuentas.Rows)
                        {
                            if (rowHijo["id_padre"] != DBNull.Value)
                            {
                                if (Convert.ToInt32(rowHijo["id_padre"]) == idCuenta)
                                {
                                    int idHijo = Convert.ToInt32(rowHijo["id_cuenta"]);

                                    if (saldosCuentas.ContainsKey(idHijo))
                                    {
                                        sumaHijos += saldosCuentas[idHijo];
                                    }
                                    else
                                    {
                                        todosHijosTienenSaldo = false;
                                    }
                                }
                            }
                        }

                        // Actualizar el saldo del padre si todos los hijos tienen saldo
                        if (todosHijosTienenSaldo)
                        {
                            if (!saldosCuentas.ContainsKey(idCuenta) || saldosCuentas[idCuenta] != sumaHijos)
                            {
                                saldosCuentas[idCuenta] = sumaHijos;
                                cambios = true;
                            }
                        }
                    }
                }
            }
        }

        private void ConstruirEstructuraJerarquica(DataTable dtCuentas, DataTable dtResultado,
            Dictionary<int, decimal> saldosCuentas, int? idPadre, int nivel)
        {
            foreach (DataRow row in dtCuentas.Rows)
            {
                bool esPadre = (idPadre == null && row["id_padre"] == DBNull.Value) ||
                              (idPadre != null && row["id_padre"] != DBNull.Value &&
                               Convert.ToInt32(row["id_padre"]) == idPadre);

                if (esPadre)
                {
                    int idCuenta = Convert.ToInt32(row["id_cuenta"]);
                    string codigoCuenta = row["codigo_cuenta"].ToString();
                    string nombreCuenta = row["nombre_cuenta"].ToString();

                    decimal saldo = saldosCuentas.ContainsKey(idCuenta) ? saldosCuentas[idCuenta] : 0;

                    // Aplicar indentación según el nivel
                    string indentacion = new string(' ', nivel * 4);
                    string nombreConIndentacion = indentacion + nombreCuenta;

                    // Agregar la cuenta al resultado
                    DataRow newRow = dtResultado.NewRow();
                    newRow["id_cuenta"] = idCuenta;
                    newRow["Código"] = codigoCuenta;
                    newRow["Cuenta"] = nombreConIndentacion;
                    newRow["Monto"] = saldo;
                    newRow["Nivel"] = nivel;
                    newRow["id_padre"] = idPadre == null ? (object)DBNull.Value : idPadre;
                    dtResultado.Rows.Add(newRow);

                    // Recursivamente agregar las cuentas hijas
                    ConstruirEstructuraJerarquica(dtCuentas, dtResultado, saldosCuentas, idCuenta, nivel + 1);
                }
            }
        }

        private void FormatearDataGridView(DataGridView dgv)
        {
            // Ocultar columnas auxiliares
            if (dgv.Columns.Contains("id_cuenta"))
                dgv.Columns["id_cuenta"].Visible = false;
            if (dgv.Columns.Contains("Nivel"))
                dgv.Columns["Nivel"].Visible = false;
            if (dgv.Columns.Contains("id_padre"))
                dgv.Columns["id_padre"].Visible = false;

            // Configurar anchos de columnas
            if (dgv.Columns.Contains("Código"))
                dgv.Columns["Código"].Width = 100;
            if (dgv.Columns.Contains("Cuenta"))
                dgv.Columns["Cuenta"].Width = 250;
            if (dgv.Columns.Contains("Monto"))
            {
                dgv.Columns["Monto"].Width = 120;
                dgv.Columns["Monto"].DefaultCellStyle.Format = "N2";
                dgv.Columns["Monto"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            // Aplicar formato en negrita a cuentas padre y colorear
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells["Nivel"].Value != null)
                {
                    int nivel = Convert.ToInt32(row.Cells["Nivel"].Value);

                    // Cuentas de nivel 0 (principales) en negrita y fondo gris
                    if (nivel == 0)
                    {
                        row.DefaultCellStyle.Font = new System.Drawing.Font(dgv.Font, System.Drawing.FontStyle.Bold);
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
                    }
                    // Cuentas de nivel 1 en negrita
                    else if (nivel == 1)
                    {
                        row.DefaultCellStyle.Font = new System.Drawing.Font(dgv.Font, System.Drawing.FontStyle.Bold);
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.WhiteSmoke;
                    }
                }

                // Colorear montos negativos en rojo
                if (row.Cells["Monto"].Value != null)
                {
                    decimal monto = Convert.ToDecimal(row.Cells["Monto"].Value);
                    if (monto < 0)
                    {
                        row.Cells["Monto"].Style.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
        }

        private decimal CalcularTotalTipo(DataTable dt)
        {
            decimal total = 0;

            // Sumar solo las cuentas de nivel 0 (principales)
            foreach (DataRow row in dt.Rows)
            {
                int nivel = Convert.ToInt32(row["Nivel"]);
                if (nivel == 0)
                {
                    total += Convert.ToDecimal(row["Monto"]);
                }
            }

            return total;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dgvActivos.DataSource = null;
            dgvPasivos.DataSource = null;
            dgvCapital.DataSource = null;

            lblTotalActivos.Text = "Total Activos: Q0.00";
            lblTotalPasivos.Text = "Total Pasivos: Q0.00";
            lblTotalCapital.Text = "Total Capital: Q0.00";
            lblTotalPasivoCapital.Text = "Total Pasivo + Capital: Q0.00";
            lblEcuacion.Text = "Ecuación Contable: Activo = Pasivo + Capital";
            lblEcuacion.ForeColor = System.Drawing.Color.Black;
            panelEcuacion.BackColor = System.Drawing.SystemColors.Control;

            totalActivos = 0;
            totalPasivos = 0;
            totalCapital = 0;

            dtpFecha.Value = DateTime.Now;
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvActivos.Rows.Count == 0 && dgvPasivos.Rows.Count == 0 && dgvCapital.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Archivo de texto|*.txt|Todos los archivos|*.*";
                saveDialog.Title = "Exportar Balance General";
                saveDialog.FileName = "BalanceGeneral_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(saveDialog.FileName))
                    {
                        file.WriteLine("========================================");
                        file.WriteLine("         BALANCE GENERAL");
                        file.WriteLine("========================================");
                        file.WriteLine("Empresa: Desarrollos Comerciales S.A.");
                        file.WriteLine("Fecha: " + dtpFecha.Value.ToString("dd/MM/yyyy"));
                        file.WriteLine("========================================");
                        file.WriteLine();

                        // ACTIVOS
                        file.WriteLine("ACTIVOS");
                        file.WriteLine("----------------------------------------");
                        ExportarSeccion(file, dgvActivos);
                        file.WriteLine();
                        file.WriteLine(lblTotalActivos.Text);
                        file.WriteLine();

                        // PASIVOS
                        file.WriteLine("PASIVOS");
                        file.WriteLine("----------------------------------------");
                        ExportarSeccion(file, dgvPasivos);
                        file.WriteLine();
                        file.WriteLine(lblTotalPasivos.Text);
                        file.WriteLine();

                        // CAPITAL
                        file.WriteLine("CAPITAL");
                        file.WriteLine("----------------------------------------");
                        ExportarSeccion(file, dgvCapital);
                        file.WriteLine();
                        file.WriteLine(lblTotalCapital.Text);
                        file.WriteLine();

                        file.WriteLine("========================================");
                        file.WriteLine(lblTotalPasivoCapital.Text);
                        file.WriteLine();
                        file.WriteLine(lblEcuacion.Text);
                        file.WriteLine("========================================");
                    }

                    MessageBox.Show("Balance General exportado exitosamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportarSeccion(System.IO.StreamWriter file, DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells["Código"].Value != null)
                {
                    string codigo = row.Cells["Código"].Value.ToString();
                    string cuenta = row.Cells["Cuenta"].Value.ToString();
                    decimal monto = Convert.ToDecimal(row.Cells["Monto"].Value);

                    file.WriteLine(string.Format("{0,-12} {1,-40} {2,15:N2}",
                        codigo, cuenta, monto));
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}