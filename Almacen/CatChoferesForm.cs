using Almacen.Helpers;
using MetroFramework;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Almacen
{
    public partial class CatChoferesForm : MetroForm
    {
        // ================================================================
        // VARIABLES PRIVADAS
        // ================================================================
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private bool isEditMode = false;
        private int idChoferEdit = 0;
        private DataTable dtChoferes;

        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public CatChoferesForm(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();

            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            ConfigurarEstilos();
            CargarChoferes();
            LimpiarCampos();
        }

        // ================================================================
        // CONFIGURACIÓN
        // ================================================================
        private void ConfigurarEstilos()
        {
            gridChoferes.AutoGenerateColumns = false;
            gridChoferes.AllowUserToAddRows = false;
            gridChoferes.AllowUserToDeleteRows = false;
            gridChoferes.ReadOnly = true;
            gridChoferes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridChoferes.MultiSelect = false;
            gridChoferes.RowHeadersVisible = false;
            gridChoferes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configurar columnas del grid
            ConfigurarColumnasGrid();

            // Estado inicial
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            btnEliminar.Enabled = false;
            txtNombre.Enabled = false;
            txtTelefono.Enabled = false;
            chkActivo.Enabled = false;

            // Configurar placeholders
            txtNombre.WaterMark = "Nombre del chofer...";
            txtTelefono.WaterMark = "Teléfono (opcional)...";
        }

        private void ConfigurarColumnasGrid()
        {
            gridChoferes.Columns.Clear();

            var columns = new (string name, string header, string property, int fillWeight)[]
            {
                ("id_chofer", "ID", "id_chofer", 0),
                ("nombre", "Nombre", "nombre", 60),
                ("telefono", "Teléfono", "telefono", 25),
                ("activo", "Activo", "activo", 10),
                ("created_at", "Fecha Registro", "created_at", 15)
            };

            foreach (var col in columns)
            {
                if (col.fillWeight == 0)
                {
                    gridChoferes.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
                        Width = 60,
                        Visible = false
                    });
                }
                else if (col.name == "activo")
                {
                    gridChoferes.Columns.Add(new DataGridViewCheckBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
                        FillWeight = col.fillWeight,
                        ReadOnly = true
                    });
                }
                else
                {
                    gridChoferes.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
                        FillWeight = col.fillWeight
                    });
                }
            }
        }

        // ================================================================
        // CARGA DE DATOS
        // ================================================================
        private void CargarChoferes()
        {
            try
            {
                string query = @"
                    SELECT 
                        id_chofer,
                        nombre,
                        telefono,
                        activo,
                        TO_CHAR(created_at, 'DD/MM/YYYY HH24:MI') AS created_at
                    FROM cat_choferes
                    ORDER BY nombre";

                dtChoferes = dbHelper.ExecuteSelectQuery(query);

                if (dtChoferes != null)
                {
                    gridChoferes.DataSource = dtChoferes;
                    lblTotalRegistros.Text = $"Total: {dtChoferes.Rows.Count} registros";
                }
                else
                {
                    gridChoferes.DataSource = null;
                    lblTotalRegistros.Text = "Total: 0 registros";
                }
                gridChoferes.ClearSelection();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar choferes: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // CRUD
        // ================================================================
        private void GuardarChofer()
        {
            try
            {
                string nombre = txtNombre.Text.Trim();
                string telefono = txtTelefono.Text.Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    MetroMessageBox.Show(this, "El nombre del chofer es obligatorio.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                if (isEditMode && idChoferEdit > 0)
                {
                    // UPDATE
                    string query = @"
                        UPDATE cat_choferes SET
                            nombre = @nombre,
                            telefono = @telefono,
                            activo = @activo
                        WHERE id_chofer = @id_chofer";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombre },
                        new NpgsqlParameter("@telefono", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(telefono) ? (object)DBNull.Value : telefono },
                        new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = chkActivo.Checked },
                        new NpgsqlParameter("@id_chofer", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idChoferEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        CargarChoferes();
                        LimpiarCampos();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo actualizar el chofer.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // INSERT
                    string query = @"
                        INSERT INTO cat_choferes (nombre, telefono, activo)
                        VALUES (@nombre, @telefono, @activo)";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombre },
                        new NpgsqlParameter("@telefono", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(telefono) ? (object)DBNull.Value : telefono },
                        new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = chkActivo.Checked }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        CargarChoferes();
                        LimpiarCampos();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo registrar el chofer.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("duplicate") || ex.Message.Contains("unique") || ex.Message.Contains("23505"))
                {
                    MetroMessageBox.Show(this, "❌ Ya existe un chofer con ese nombre.\n\n" +
                        "Por favor, verifique e intente nuevamente.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MetroMessageBox.Show(this, $"Error al guardar el chofer: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void EliminarChofer()
        {
            try
            {
                if (idChoferEdit <= 0)
                {
                    MetroMessageBox.Show(this, "Seleccione un chofer para eliminar.",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Verificar si está siendo utilizado en inventario_cajones
                string queryCheck = @"
                    SELECT COUNT(*) 
                    FROM inventario_cajones 
                    WHERE id_chofer = @id_chofer";

                NpgsqlParameter[] checkParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_chofer", NpgsqlTypes.NpgsqlDbType.Integer)
                        { Value = idChoferEdit }
                };

                int totalUsos = dbHelper.ExecuteScalarInt(queryCheck, checkParams);

                if (totalUsos > 0)
                {
                    MetroMessageBox.Show(this,
                        $"No se puede eliminar el chofer porque está siendo utilizado en {totalUsos} registro(s) de inventario.\n\n" +
                        "Puede desactivarlo en lugar de eliminarlo.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string nombre = gridChoferes.SelectedRows[0].Cells["nombre"].Value?.ToString() ?? "";

                DialogResult confirm = MetroMessageBox.Show(this,
                    $"¿Está seguro de que desea eliminar el chofer '{nombre}'?\n\n" +
                    "Esta acción es irreversible.",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                string queryDelete = @"
                    DELETE FROM cat_choferes 
                    WHERE id_chofer = @id_chofer";

                NpgsqlParameter[] deleteParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_chofer", NpgsqlTypes.NpgsqlDbType.Integer)
                        { Value = idChoferEdit }
                };

                int filasAfectadas = dbHelper.ExecuteNonQuery(queryDelete, deleteParams);

                if (filasAfectadas > 0)
                {
                    CargarChoferes();
                    LimpiarCampos();
                }
                else
                {
                    MetroMessageBox.Show(this, "No se pudo eliminar el chofer.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar el chofer: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarChoferEnCampos()
        {
            try
            {
                if (gridChoferes.SelectedRows.Count == 0)
                    return;

                DataGridViewRow row = gridChoferes.SelectedRows[0];
                if (row.DataBoundItem == null)
                    return;

                DataRowView drv = (DataRowView)row.DataBoundItem;

                idChoferEdit = Convert.ToInt32(drv["id_chofer"]);
                txtNombre.Text = drv["nombre"]?.ToString() ?? "";
                txtTelefono.Text = drv["telefono"]?.ToString() ?? "";
                chkActivo.Checked = Convert.ToBoolean(drv["activo"]);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar el chofer: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            chkActivo.Checked = true;

            idChoferEdit = 0;
            isEditMode = false;

            if (gridChoferes.SelectedRows.Count > 0)
                gridChoferes.SelectedRows[0].Selected = false;
        }

        // ================================================================
        // EVENTOS
        // ================================================================

        private void gridChoferes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                gridChoferes.Rows[e.RowIndex].Selected = true;
                CargarChoferEnCampos();
            }
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                FiltrarChoferes();
                e.Handled = true;
            }
        }

        private void FiltrarChoferes()
        {
            try
            {
                string filtro = txtBuscar.Text.Trim();

                if (string.IsNullOrEmpty(filtro))
                {
                    CargarChoferes();
                    return;
                }

                if (dtChoferes != null)
                {
                    DataView dv = dtChoferes.DefaultView;
                    dv.RowFilter = $"nombre LIKE '%{filtro}%' OR telefono LIKE '%{filtro}%'";
                    gridChoferes.DataSource = dv;
                    lblTotalRegistros.Text = $"Total: {dv.Count} registros (filtrados)";
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al filtrar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CatChoferesForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            if (e.Control && e.KeyCode == Keys.S)
                GuardarChofer();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            habilitarDeshabilitarControles(false);
            LimpiarCampos();
            habilitarDeshabilitarControles(true);
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            txtNombre.Focus();
        }
        private void habilitarDeshabilitarControles(bool habilitar)
        {
            txtNombre.Enabled = habilitar;
            txtTelefono.Enabled = habilitar;
            chkActivo.Enabled = habilitar;
            btnGuardar.Enabled = habilitar;
            btnCancelar.Enabled = habilitar;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarChofer();
            habilitarDeshabilitarControles(false);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarChofer();
            habilitarDeshabilitarControles(false);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            habilitarDeshabilitarControles(false);
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            FiltrarChoferes();
            gridChoferes.ClearSelection();
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            CargarChoferes();
            gridChoferes.ClearSelection();
        }

        private void gridChoferes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            habilitarDeshabilitarControles(false);
            CargarChoferEnCampos();
            btnEditar.Enabled = true;
            btnCancelar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            habilitarDeshabilitarControles(true);
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            isEditMode = true;
        }

        private void CatChoferesForm_Load(object sender, EventArgs e)
        {
            gridChoferes.ClearSelection();
        }

        private void CatChoferesForm_Shown(object sender, EventArgs e)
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