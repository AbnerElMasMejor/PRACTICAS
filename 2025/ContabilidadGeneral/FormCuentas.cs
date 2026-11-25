using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ContabilidadGeneral.Datos;

namespace ContabilidadGeneral
{
    public partial class FormCuentas : Form
    {
        private ConexionBD conexion = new ConexionBD();
        private int idCuentaSeleccionada = 0; // Para saber si estamos editando

        public FormCuentas()
        {
            InitializeComponent();
        }

        private void FormCuentas_Load(object sender, EventArgs e)
        {
            // Config DataGridView
            dgvCuentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCuentas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvCuentas.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvCuentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCuentas.MultiSelect = false;

            CargarTiposCuenta();
            CargarCuentas();
            CargarComboPadres();
        }

        private void CargarTiposCuenta()
        {
            try
            {
                using (MySqlConnection cn = conexion.ObtenerConexion())
                {
                    cn.Open();
                    string q = "SELECT id_tipo, nombre_tipo FROM tipo_cuenta ORDER BY codigo";
                    MySqlDataAdapter da = new MySqlDataAdapter(q, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cboTipoCuenta.DataSource = dt;
                    cboTipoCuenta.DisplayMember = "nombre_tipo";
                    cboTipoCuenta.ValueMember = "id_tipo";
                    cboTipoCuenta.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tipos de cuenta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarCuentas()
        {
            try
            {
                using (MySqlConnection cn = conexion.ObtenerConexion())
                {
                    cn.Open();

                    // CORRECCIÓN: Agregamos c.id_cuenta al SELECT
                    string query = @"
                        SELECT 
                          c.id_cuenta,
                          c.codigo_cuenta AS Código,
                          c.nombre_cuenta AS Nombre,
                          t.nombre_tipo AS Tipo,
                          IFNULL(cp.codigo_cuenta, '') AS CodigoPadre,
                          IFNULL(cp.nombre_cuenta, '') AS NombrePadre,
                          IFNULL(c.saldo_deudor,0) AS SaldoDeudor,
                          IFNULL(c.saldo_acreedor,0) AS SaldoAcreedor,
                          CASE WHEN c.id_padre IS NULL THEN 'Padre' ELSE 'Hija' END AS Jerarquía
                        FROM cuenta c
                        LEFT JOIN tipo_cuenta t ON c.id_tipo = t.id_tipo
                        LEFT JOIN cuenta cp ON c.id_padre = cp.id_cuenta
                        ORDER BY c.codigo_cuenta;
                    ";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCuentas.DataSource = dt;

                    // Ocultar columna id
                    if (dgvCuentas.Columns.Contains("id_cuenta"))
                        dgvCuentas.Columns["id_cuenta"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar cuentas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarComboPadres()
        {
            try
            {
                using (MySqlConnection cn = conexion.ObtenerConexion())
                {
                    cn.Open();

                    string q = "SELECT id_cuenta, CONCAT(codigo_cuenta, ' - ', nombre_cuenta) AS texto FROM cuenta ORDER BY codigo_cuenta";
                    MySqlDataAdapter da = new MySqlDataAdapter(q, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Insertar opción (Sin padre)
                    DataRow fila = dt.NewRow();
                    fila["id_cuenta"] = DBNull.Value;
                    fila["texto"] = "(Sin padre)";
                    dt.Rows.InsertAt(fila, 0);

                    cboCuentaPadre.DataSource = dt;
                    cboCuentaPadre.DisplayMember = "texto";
                    cboCuentaPadre.ValueMember = "id_cuenta";
                    cboCuentaPadre.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar combo de padres: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            cboTipoCuenta.SelectedIndex = -1;
            cboCuentaPadre.SelectedIndex = 0;
            idCuentaSeleccionada = 0;
            btnGuardar.Text = "Guardar";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtNombre.Text) || cboTipoCuenta.SelectedIndex == -1)
            {
                MessageBox.Show("Complete los campos obligatorios: Código, Nombre y Tipo de Cuenta.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que la cuenta no sea su propio padre
            if (idCuentaSeleccionada > 0 && cboCuentaPadre.SelectedValue != null && cboCuentaPadre.SelectedValue != DBNull.Value)
            {
                if (Convert.ToInt32(cboCuentaPadre.SelectedValue) == idCuentaSeleccionada)
                {
                    MessageBox.Show("Una cuenta no puede ser su propio padre.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                using (MySqlConnection cn = conexion.ObtenerConexion())
                {
                    cn.Open();

                    string q = "";
                    MySqlCommand cmd;

                    // Si estamos editando (idCuentaSeleccionada > 0)
                    if (idCuentaSeleccionada > 0)
                    {
                        q = @"UPDATE cuenta SET codigo_cuenta = @codigo, nombre_cuenta = @nombre, 
                              id_tipo = @idtipo, id_padre = @idpadre WHERE id_cuenta = @id";
                        cmd = new MySqlCommand(q, cn);
                        cmd.Parameters.AddWithValue("@id", idCuentaSeleccionada);
                    }
                    else
                    {
                        // Insertando nueva cuenta
                        q = @"INSERT INTO cuenta (codigo_cuenta, nombre_cuenta, id_tipo, id_padre, saldo_deudor, saldo_acreedor, activa)
                              VALUES (@codigo, @nombre, @idtipo, @idpadre, 0, 0, 1);";
                        cmd = new MySqlCommand(q, cn);
                    }

                    cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text.Trim());
                    cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@idtipo", Convert.ToInt32(cboTipoCuenta.SelectedValue));

                    if (cboCuentaPadre.SelectedValue == null || cboCuentaPadre.SelectedValue == DBNull.Value)
                        cmd.Parameters.AddWithValue("@idpadre", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@idpadre", Convert.ToInt32(cboCuentaPadre.SelectedValue));

                    cmd.ExecuteNonQuery();
                }

                string mensaje = idCuentaSeleccionada > 0 ? "Cuenta actualizada correctamente." : "Cuenta guardada correctamente.";
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarCuentas();
                CargarComboPadres();
                LimpiarCampos();
            }
            catch (MySqlException mex)
            {
                MessageBox.Show("Error MySQL al guardar: " + mex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar cuenta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvCuentas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una cuenta para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!dgvCuentas.Columns.Contains("id_cuenta"))
            {
                MessageBox.Show("Error al cargar datos de la cuenta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Obtener datos de la fila seleccionada
                idCuentaSeleccionada = Convert.ToInt32(dgvCuentas.CurrentRow.Cells["id_cuenta"].Value);

                using (MySqlConnection cn = conexion.ObtenerConexion())
                {
                    cn.Open();
                    string q = "SELECT codigo_cuenta, nombre_cuenta, id_tipo, id_padre FROM cuenta WHERE id_cuenta = @id";
                    MySqlCommand cmd = new MySqlCommand(q, cn);
                    cmd.Parameters.AddWithValue("@id", idCuentaSeleccionada);

                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtCodigo.Text = reader["codigo_cuenta"].ToString();
                        txtNombre.Text = reader["nombre_cuenta"].ToString();
                        cboTipoCuenta.SelectedValue = Convert.ToInt32(reader["id_tipo"]);

                        if (reader["id_padre"] == DBNull.Value)
                            cboCuentaPadre.SelectedIndex = 0;
                        else
                            cboCuentaPadre.SelectedValue = Convert.ToInt32(reader["id_padre"]);

                        btnGuardar.Text = "Actualizar";
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar cuenta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCuentas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione primero la fila de la cuenta que desea eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!dgvCuentas.Columns.Contains("id_cuenta"))
            {
                MessageBox.Show("Error al obtener ID de la cuenta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int idCuenta = Convert.ToInt32(dgvCuentas.CurrentRow.Cells["id_cuenta"].Value);
            string codigoCuenta = dgvCuentas.CurrentRow.Cells["Código"].Value.ToString();
            string nombreCuenta = dgvCuentas.CurrentRow.Cells["Nombre"].Value.ToString();

            try
            {
                using (MySqlConnection cn = conexion.ObtenerConexion())
                {
                    cn.Open();

                    // PASO 1: Verificar si tiene cuentas hijas
                    string qHijas = "SELECT COUNT(*) FROM cuenta WHERE id_padre = @id";
                    MySqlCommand cmdHijas = new MySqlCommand(qHijas, cn);
                    cmdHijas.Parameters.AddWithValue("@id", idCuenta);
                    int numHijas = Convert.ToInt32(cmdHijas.ExecuteScalar());

                    if (numHijas > 0)
                    {
                        MessageBox.Show(
                            $"No se puede eliminar la cuenta '{codigoCuenta} - {nombreCuenta}' porque tiene {numHijas} cuenta(s) hija(s).\n\n" +
                            "Primero debe eliminar las cuentas hijas o cambiarles el padre.",
                            "No se puede eliminar",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    // PASO 2: Verificar si tiene movimientos en partidas
                    string qMovimientos = "SELECT COUNT(*) FROM detalle_partida WHERE id_cuenta = @id";
                    MySqlCommand cmdMovimientos = new MySqlCommand(qMovimientos, cn);
                    cmdMovimientos.Parameters.AddWithValue("@id", idCuenta);
                    int numMovimientos = Convert.ToInt32(cmdMovimientos.ExecuteScalar());

                    if (numMovimientos > 0)
                    {
                        MessageBox.Show(
                            $"No se puede eliminar la cuenta '{codigoCuenta} - {nombreCuenta}' porque tiene {numMovimientos} movimiento(s) registrado(s).\n\n" +
                            "Las cuentas con movimientos no pueden eliminarse por integridad contable.",
                            "No se puede eliminar",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    // PASO 3: Si no tiene hijas ni movimientos, pedir confirmación
                    DialogResult r = MessageBox.Show(
                        $"¿Está seguro de eliminar la cuenta?\n\n{codigoCuenta} - {nombreCuenta}",
                        "Confirmar eliminación",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (r != DialogResult.Yes) return;

                    // PASO 4: Eliminar la cuenta
                    string q = "DELETE FROM cuenta WHERE id_cuenta = @id";
                    MySqlCommand cmd = new MySqlCommand(q, cn);
                    cmd.Parameters.AddWithValue("@id", idCuenta);
                    int afectados = cmd.ExecuteNonQuery();

                    if (afectados > 0)
                    {
                        MessageBox.Show("Cuenta eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarCuentas();
                        CargarComboPadres();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar la cuenta.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (MySqlException mex)
            {
                MessageBox.Show("Error de base de datos al eliminar:\n" + mex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar cuenta:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}