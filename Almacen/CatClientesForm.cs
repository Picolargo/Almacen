using Almacen.Helpers;
using MetroFramework;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Almacen
{
    public partial class CatClientesForm : MetroForm
    {
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private bool isEditMode = false;
        private int idClienteEdit = 0;
        private ToolTip toolTip = new ToolTip();
        public CatClientesForm(int idUsuario, string nombreUsuario, string connectionStringVar)
        {
            InitializeComponent();
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connectionStringVar;
            CargarClientes();
            LimpiarFormulario();
        }
        // ==================== MÉTODOS ====================
        private void CargarClientes()
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                string query = @"
                    SELECT 
                        id_cliente,
                        clave,
                        nombre_completo,
                        direccion,
                        telefono,
                        email,
                        activo,
                        CASE 
                            WHEN activo THEN '✅ Activo' 
                            ELSE '❌ Inactivo' 
                        END as estado
                    FROM cat_clientes
                    ORDER BY clave";

                dbHelper.LoadDataIntoDataGridView(query, gridClientes);

                // Configurar columnas
                if (gridClientes.Columns.Contains("id_cliente"))
                {
                    gridClientes.Columns["id_cliente"].Visible = false;
                }
                if (gridClientes.Columns.Contains("clave"))
                {
                    gridClientes.Columns["clave"].HeaderText = "Clave";
                }
                if (gridClientes.Columns.Contains("nombre_completo"))
                {
                    gridClientes.Columns["nombre_completo"].HeaderText = "Nombre";
                }
                if (gridClientes.Columns.Contains("telefono"))
                {
                    gridClientes.Columns["telefono"].HeaderText = "Teléfono";
                }
                if (gridClientes.Columns.Contains("email"))
                {
                    gridClientes.Columns["email"].HeaderText = "Email";
                }
                if (gridClientes.Columns.Contains("estado"))
                {
                    gridClientes.Columns["estado"].HeaderText = "Estado";
                }
                if (gridClientes.Columns.Contains("direccion"))
                {
                    gridClientes.Columns["direccion"].HeaderText = "Dirección";
                }
                if (gridClientes.Columns.Contains("activo"))
                {
                    gridClientes.Columns["activo"].Visible = false;
                }

                // Colorear filas inactivas
                foreach (DataGridViewRow row in gridClientes.Rows)
                {
                    if (row.Cells["activo"].Value != DBNull.Value && !Convert.ToBoolean(row.Cells["activo"].Value))
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGray;
                        row.DefaultCellStyle.ForeColor = Color.DarkGray;
                    }
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar clientes: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridClientes_SelectionChanged(object sender, EventArgs e)
        {
            
        }

        private void LimpiarFormulario()
        {
            txtClave.Clear();
            txtNombre.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            chkActivo.Checked = true;
            isEditMode = false;
            idClienteEdit = 0;
            lblInfo.Visible = false;
            gridClientes.ClearSelection();
            lblTitulo.Text = string.Empty;
            txtClave.Focus();
        }

        private bool ValidarEmail(string email)
        {
            // ✅ Si está vacío, es válido (campo opcional)
            if (string.IsNullOrWhiteSpace(email))
                return true;

            // ✅ Expresión regular más robusta para validar email
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            // ✅ Verificar que no tenga espacios
            if (email.Contains(" "))
                return false;

            return Regex.IsMatch(email, pattern);
        }

        private bool ValidarTelefono(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                return true;

            // Permitir: números, guiones, espacios, paréntesis y signo +
            string pattern = @"^[\+\d\s\-\(\)]{7,20}$";
            return Regex.IsMatch(telefono, pattern);
        }
        private void desactivar_controles()
        {
            txtClave.Enabled = false;
            txtNombre.Enabled = false;
            txtDireccion.Enabled = false;
            txtTelefono.Enabled = false;
            txtEmail.Enabled = false;
            chkActivo.Enabled = false;
            btnGuardar.Enabled = false;
            btnEliminar.Enabled = false;
            btnCancelar.Enabled = false;
        }

        private void activar_controles()
        {
            txtClave.Enabled = true;
            txtNombre.Enabled = true;
            txtDireccion.Enabled = true;
            txtTelefono.Enabled = true;
            txtEmail.Enabled = true;
            chkActivo.Enabled = true;
            btnGuardar.Enabled = true;
            btnEliminar.Enabled = true;
            btnCancelar.Enabled = true;
        }

        private void gridClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (gridClientes.SelectedRows.Count > 0)
            {
                desactivar_controles();

                DataGridViewRow row = gridClientes.SelectedRows[0];

                idClienteEdit = Convert.ToInt32(row.Cells["id_cliente"].Value);
                txtClave.Text = row.Cells["clave"].Value?.ToString();
                txtNombre.Text = row.Cells["nombre_completo"].Value?.ToString();
                txtDireccion.Text = row.Cells["direccion"].Value?.ToString();
                txtTelefono.Text = row.Cells["telefono"].Value?.ToString();
                txtEmail.Text = row.Cells["email"].Value?.ToString();
                chkActivo.Checked = Convert.ToBoolean(row.Cells["activo"].Value);

                isEditMode = true;
                lblTitulo.Text = $"✏️ EDITANDO: {txtClave.Text} - {txtNombre.Text}";
                lblInfo.Visible = false;
                btnEliminar.Enabled = true;
                btnEditar.Enabled = true;
                btnCancelar.Enabled = true;
            }
        }

        private void CatClientesForm_Load(object sender, EventArgs e)
        {
            gridClientes.ClearSelection();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            activar_controles();
            btnEliminar.Enabled = false;
            txtClave.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MetroMessageBox.Show(this, "La clave es obligatoria.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtClave.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MetroMessageBox.Show(this, "El nombre del cliente es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            // Validar email
            if (!ValidarEmail(txtEmail.Text))
            {
                MetroMessageBox.Show(this, "El formato del email no es válido.\n\nEjemplo: cliente@empresa.com", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                txtEmail.SelectAll();
                return;
            }

            // Validar teléfono
            if (!ValidarTelefono(txtTelefono.Text))
            {
                MetroMessageBox.Show(this, "El formato del teléfono no es válido.\n\nSolo se permiten números, guiones, espacios y paréntesis.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                txtTelefono.SelectAll();
                return;
            }

            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                if (isEditMode)
                {
                    // ==================== UPDATE ====================
                    // Verificar si la clave ya existe (excepto el mismo registro)
                    string queryCheck = @"
            SELECT COUNT(*) 
            FROM cat_clientes 
            WHERE clave = @clave 
            AND id_cliente != @id_cliente";

                    NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@clave", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = txtClave.Text.Trim() },
            new NpgsqlParameter("@id_cliente", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idClienteEdit }
                    };

                    int existe = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                    if (existe > 0)
                    {
                        MetroMessageBox.Show(this,
                            "⚠️ Ya existe un cliente con esta clave.\n\n" +
                            "Las claves deben ser únicas.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtClave.Focus();
                        txtClave.SelectAll();
                        return;
                    }

                    string query = @"
            UPDATE cat_clientes 
            SET clave = @clave,
                nombre_completo = @nombre,
                direccion = @direccion,
                telefono = @telefono,
                email = @email,
                activo = @activo
            WHERE id_cliente = @id_cliente";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@clave", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = txtClave.Text.Trim() },
            new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = txtNombre.Text.Trim() },
            new NpgsqlParameter("@direccion", NpgsqlTypes.NpgsqlDbType.Text) { Value = txtDireccion.Text.Trim() },
            new NpgsqlParameter("@telefono", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = txtTelefono.Text.Trim() },
            new NpgsqlParameter("@email", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = txtEmail.Text.Trim() },
            new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = chkActivo.Checked },
            new NpgsqlParameter("@id_cliente", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idClienteEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        CargarClientes();
                        LimpiarFormulario();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo actualizar el cliente.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // ==================== INSERT ====================
                    // Verificar si la clave ya existe
                    string queryCheck = "SELECT COUNT(*) FROM cat_clientes WHERE clave = @clave";
                    NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@clave", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = txtClave.Text.Trim() }
                    };

                    int existe = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                    if (existe > 0)
                    {
                        MetroMessageBox.Show(this,
                            "⚠️ Ya existe un cliente con esta clave.\n\n" +
                            "Las claves deben ser únicas.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtClave.Focus();
                        txtClave.SelectAll();
                        return;
                    }

                    string query = @"
            INSERT INTO cat_clientes (clave, nombre_completo, direccion, telefono, email, activo)
            VALUES (@clave, @nombre, @direccion, @telefono, @email, @activo)";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@clave", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = txtClave.Text.Trim() },
            new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = txtNombre.Text.Trim() },
            new NpgsqlParameter("@direccion", NpgsqlTypes.NpgsqlDbType.Text) { Value = txtDireccion.Text.Trim() },
            new NpgsqlParameter("@telefono", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = txtTelefono.Text.Trim() },
            new NpgsqlParameter("@email", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = txtEmail.Text.Trim() },
            new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = chkActivo.Checked }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        CargarClientes();
                        LimpiarFormulario();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo crear el cliente.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                desactivar_controles();
                btnEditar.Enabled = false;
                btnEliminar.Enabled = false;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!isEditMode || idClienteEdit == 0)
            {
                MetroMessageBox.Show(this, "Seleccione un cliente para eliminar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar si el cliente está siendo usado en algún pedido
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                string queryCheck = @"
        SELECT COUNT(*) 
        FROM pedidos 
        WHERE id_cliente = @id_cliente";

                NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                {
        new NpgsqlParameter("@id_cliente", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idClienteEdit }
                };

                int pedidosAsociados = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                if (pedidosAsociados > 0)
                {
                    DialogResult result = MetroMessageBox.Show(this,
                        $"⚠️ Este cliente tiene {pedidosAsociados} pedido(s) asociado(s).\n\n" +
                        $"No se puede eliminar, pero se puede desactivar.\n\n" +
                        $"¿Desea desactivar este cliente?",
                        "Cliente en uso", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        string queryDesactivar = "UPDATE cat_clientes SET activo = FALSE WHERE id_cliente = @id_cliente";
                        NpgsqlParameter[] paramDesactivar = new NpgsqlParameter[]
                        {
                new NpgsqlParameter("@id_cliente", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idClienteEdit }
                        };

                        dbHelper.ExecuteNonQuery(queryDesactivar, paramDesactivar);
                        MetroMessageBox.Show(this, "✅ Cliente desactivado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarClientes();
                        LimpiarFormulario();
                    }
                    return;
                }

                DialogResult resultEliminar = MetroMessageBox.Show(this,
                    $"¿Está seguro de eliminar el cliente?\n\n" +
                    $"📌 Clave: {txtClave.Text}\n" +
                    $"📌 Nombre: {txtNombre.Text}\n\n" +
                    $"Esta acción eliminará permanentemente el cliente.",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (resultEliminar == DialogResult.Yes)
                {
                    string queryDelete = "DELETE FROM cat_clientes WHERE id_cliente = @id_cliente";
                    NpgsqlParameter[] paramDelete = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@id_cliente", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idClienteEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(queryDelete, paramDelete);

                    if (filasAfectadas > 0)
                    {
                        CargarClientes();
                        LimpiarFormulario();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo eliminar el cliente.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                desactivar_controles();
                btnEditar.Enabled = false;
                btnEliminar.Enabled = false;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            desactivar_controles();
            btnEditar.Enabled = false;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            activar_controles();
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            txtClave.Focus();
            txtClave.SelectAll();
        }

        private void CatClientesForm_Shown(object sender, EventArgs e)
        {
            this.BringToFront();
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ✅ Solo permitir números y teclas de control (Backspace, Enter, etc.)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Bloquea el carácter
            }
        }
    }
}
