using Almacen.Helpers;
using MetroFramework;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Telerik.WinControls.UI;

namespace Almacen
{
    public partial class CatProcedenciasForm : MetroForm
    {
        // ================================================================
        // VARIABLES PRIVADAS
        // ================================================================
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private bool isEditMode = false;
        private int idProcedenciaEdit = 0;
        private DataTable dtProcedencias;
        private FormScaler _scaler;

        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public CatProcedenciasForm(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();

            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.Resizable = false;

            ConfigurarEstilos();
            CargarProcedencias();
            LimpiarCampos();
            _scaler = new FormScaler(this);
        }

        // ================================================================
        // CONFIGURACIÓN
        // ================================================================
        private void ConfigurarEstilos()
        {
            gridProcedencias.AutoGenerateColumns = false;
            gridProcedencias.AllowUserToAddRows = false;
            gridProcedencias.AllowUserToDeleteRows = false;
            gridProcedencias.ReadOnly = true;
            gridProcedencias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridProcedencias.MultiSelect = false;
            gridProcedencias.RowHeadersVisible = false;
            gridProcedencias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            
            // Configurar columnas del grid
            ConfigurarColumnasGrid();
            gridProcedencias.ColumnHeadersHeight = 35;
            // Estado inicial
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            btnEliminar.Enabled = false;
            txtNombre.Enabled = false;
            chkActivo.Enabled = false;
        }

        private void ConfigurarColumnasGrid()
        {
            gridProcedencias.Columns.Clear();

            var columns = new (string name, string header, string property, int fillWeight)[]
            {
                ("id_procedencia", "ID", "id_procedencia", 0),
                ("nombre", "Procedencia", "nombre", 60),
                ("activo", "Activo", "activo", 10),
                ("created_at", "Fecha Registro", "created_at", 20),
                ("created_by", "Registrado Por", "created_by", 10)
            };

            foreach (var col in columns)
            {
                if (col.fillWeight == 0)
                {
                    gridProcedencias.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
                        Width = 50,
                        Visible = false
                    });
                }
                else if (col.name == "activo")
                {
                    gridProcedencias.Columns.Add(new DataGridViewCheckBoxColumn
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
                    gridProcedencias.Columns.Add(new DataGridViewTextBoxColumn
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
        private void CargarProcedencias()
        {
            try
            {
                string query = @"
                    SELECT 
                        id_procedencia,
                        nombre,
                        activo,
                        TO_CHAR(created_at, 'DD/MM/YYYY HH24:MI') AS created_at,
                        created_by
                    FROM cat_procedencias
                    ORDER BY nombre";

                dtProcedencias = dbHelper.ExecuteSelectQuery(query);

                if (dtProcedencias != null)
                {
                    gridProcedencias.DataSource = dtProcedencias;
                    lblTotalRegistros.Text = $"Total: {dtProcedencias.Rows.Count} registros";
                }
                else
                {
                    gridProcedencias.DataSource = null;
                    lblTotalRegistros.Text = "Total: 0 registros";
                }
                gridProcedencias.ClearSelection();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar procedencias: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // CRUD
        // ================================================================
        private void GuardarProcedencia()
        {
            try
            {
                string nombre = txtNombre.Text.Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    MetroMessageBox.Show(this, "El nombre de la procedencia es obligatorio.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                if (isEditMode && idProcedenciaEdit > 0)
                {
                    // UPDATE
                    string query = @"
                        UPDATE cat_procedencias SET
                            nombre = @nombre,
                            activo = @activo,
                            editado_por = @editado_por,
                            fecha_edicion = NOW()
                        WHERE id_procedencia = @id_procedencia";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombre },
                        new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = chkActivo.Checked },
                        new NpgsqlParameter("@editado_por", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                        new NpgsqlParameter("@id_procedencia", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProcedenciaEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        MetroMessageBox.Show(this, "✅ Procedencia actualizada correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarProcedencias();
                        LimpiarCampos();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo actualizar la procedencia.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // INSERT
                    string query = @"
                        INSERT INTO cat_procedencias (nombre, created_by)
                        VALUES (@nombre, @created_by)";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombre },
                        new NpgsqlParameter("@created_by", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        MetroMessageBox.Show(this, "✅ Procedencia registrada correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarProcedencias();
                        LimpiarCampos();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo registrar la procedencia.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("duplicate") || ex.Message.Contains("unique"))
                {
                    MetroMessageBox.Show(this, "❌ Ya existe una procedencia con ese nombre.\n\n" +
                        "Por favor, verifique e intente nuevamente.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MetroMessageBox.Show(this, $"Error al guardar la procedencia: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void EliminarProcedencia()
        {
            try
            {
                if (idProcedenciaEdit <= 0)
                {
                    MetroMessageBox.Show(this, "Seleccione una procedencia para eliminar.",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Verificar si está siendo utilizada en materia_prima_entrada
                string queryCheck = @"
                    SELECT COUNT(*) 
                    FROM materia_prima_entrada 
                    WHERE procedencia = (SELECT nombre FROM cat_procedencias WHERE id_procedencia = @id_procedencia)";

                NpgsqlParameter[] checkParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_procedencia", NpgsqlTypes.NpgsqlDbType.Integer)
                        { Value = idProcedenciaEdit }
                };

                int totalUsos = dbHelper.ExecuteScalarInt(queryCheck, checkParams);

                if (totalUsos > 0)
                {
                    MetroMessageBox.Show(this,
                        $"No se puede eliminar la procedencia porque está siendo utilizada en {totalUsos} registro(s) de materia prima.\n\n" +
                        "Puede desactivarla en lugar de eliminarla.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string nombre = gridProcedencias.SelectedRows[0].Cells["nombre"].Value?.ToString() ?? "";

                DialogResult confirm = MetroMessageBox.Show(this,
                    $"¿Está seguro de que desea eliminar la procedencia '{nombre}'?\n\n" +
                    "Esta acción es irreversible.",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                string queryDelete = @"
                    DELETE FROM cat_procedencias 
                    WHERE id_procedencia = @id_procedencia";

                NpgsqlParameter[] deleteParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_procedencia", NpgsqlTypes.NpgsqlDbType.Integer)
                        { Value = idProcedenciaEdit }
                };

                int filasAfectadas = dbHelper.ExecuteNonQuery(queryDelete, deleteParams);

                if (filasAfectadas > 0)
                {
                    MetroMessageBox.Show(this, "✅ Procedencia eliminada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarProcedencias();
                    LimpiarCampos();
                }
                else
                {
                    MetroMessageBox.Show(this, "No se pudo eliminar la procedencia.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar la procedencia: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarProcedenciaEnCampos()
        {
            try
            {
                habilitarDeshabilitarControles(false);
                if (gridProcedencias.SelectedRows.Count == 0)
                    return;

                DataGridViewRow row = gridProcedencias.SelectedRows[0];
                if (row.DataBoundItem == null)
                    return;

                DataRowView drv = (DataRowView)row.DataBoundItem;

                idProcedenciaEdit = Convert.ToInt32(drv["id_procedencia"]);
                txtNombre.Text = drv["nombre"]?.ToString() ?? "";
                chkActivo.Checked = Convert.ToBoolean(drv["activo"]);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar la procedencia: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            chkActivo.Checked = true;

            idProcedenciaEdit = 0;
            isEditMode = false;

            if (gridProcedencias.SelectedRows.Count > 0)
                gridProcedencias.SelectedRows[0].Selected = false;
        }

        // ================================================================
        // EVENTOS
        // ================================================================

        private void gridProcedencias_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                gridProcedencias.Rows[e.RowIndex].Selected = true;
                CargarProcedenciaEnCampos();
            }
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                FiltrarProcedencias();
                e.Handled = true;
            }
        }

        private void FiltrarProcedencias()
        {
            try
            {
                string filtro = txtBuscar.Text.Trim();

                if (string.IsNullOrEmpty(filtro))
                {
                    CargarProcedencias();
                    return;
                }

                if (dtProcedencias != null)
                {
                    DataView dv = dtProcedencias.DefaultView;
                    dv.RowFilter = $"nombre LIKE '%{filtro}%'";
                    gridProcedencias.DataSource = dv;
                    lblTotalRegistros.Text = $"Total: {dv.Count} registros (filtrados)";
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al filtrar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CatProcedenciasForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            if (e.Control && e.KeyCode == Keys.S)
                GuardarProcedencia();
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

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarProcedencia();
            habilitarDeshabilitarControles(false);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarProcedencia();
            habilitarDeshabilitarControles(false);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            habilitarDeshabilitarControles(false);
            btnEditar.Enabled=false;
            btnEliminar.Enabled=false;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            FiltrarProcedencias();
            gridProcedencias.ClearSelection();
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            CargarProcedencias();
            gridProcedencias.ClearSelection();
        }

        private void gridProcedencias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            CargarProcedenciaEnCampos();
            btnEditar.Enabled = true;
            btnEliminar.Enabled = true;
            btnCancelar.Enabled = true;
        }
        private void habilitarDeshabilitarControles(bool habilitar)
        {
            txtNombre.Enabled = habilitar;
            chkActivo.Enabled = habilitar;
            btnGuardar.Enabled = habilitar;
            btnCancelar.Enabled = habilitar;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            habilitarDeshabilitarControles(true);
            isEditMode = true;
        }

        private void CatProcedenciasForm_Load(object sender, EventArgs e)
        {
            gridProcedencias.ClearSelection();
        }

        private void CatProcedenciasForm_Resize(object sender, EventArgs e)
        {
            _scaler?.AplicarEscala();
        }
    }
}