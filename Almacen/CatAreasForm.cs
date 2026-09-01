using MetroFramework;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Almacen
{
    public partial class CatAreasForm : MetroForm
    {
        // ================================================================
        // VARIABLES PRIVADAS
        // ================================================================
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private bool isEditMode = false;
        private int idAreaEdit = 0;
        private DataTable dtAreas;

        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public CatAreasForm(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();

            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            ConfigurarEstilos();
            CargarAreas();
            LimpiarCampos();
        }

        // ================================================================
        // CONFIGURACIÓN
        // ================================================================
        private void ConfigurarEstilos()
        {
            // Configurar grid
            gridAreas.AutoGenerateColumns = false;
            gridAreas.AllowUserToAddRows = false;
            gridAreas.AllowUserToDeleteRows = false;
            gridAreas.ReadOnly = true;
            gridAreas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAreas.MultiSelect = false;
            gridAreas.RowHeadersVisible = false;
            gridAreas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridAreas.ColumnHeadersHeight = 35;

            // Configurar campos
            txtNombre.Enabled = false;
            chkActivo.Checked = true;
            chkActivo.Enabled = false;
        }

        // ================================================================
        // CARGA DE DATOS
        // ================================================================
        private void CargarAreas()
        {
            try
            {
                string query = @"
                    SELECT 
                        id_area,
                        nombre,
                        activo,
                        TO_CHAR(created_at, 'DD/MM/YYYY HH24:MI') AS fecha_creacion
                    FROM cat_areas
                    ORDER BY nombre";

                dtAreas = dbHelper.ExecuteSelectQuery(query);

                if (dtAreas != null && dtAreas.Rows.Count > 0)
                {
                    gridAreas.DataSource = dtAreas;
                    ConfigurarColumnasGrid();
                    lblTotalRegistros.Text = $"Total: {dtAreas.Rows.Count} registros";
                }
                else
                {
                    gridAreas.DataSource = null;
                    gridAreas.Rows.Clear();
                    lblTotalRegistros.Text = "Total: 0 registros";
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar áreas: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasGrid()
        {
            gridAreas.Columns.Clear();

            // Columna ID (oculta)
            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.Name = "id_area";
            colId.HeaderText = "ID";
            colId.DataPropertyName = "id_area";
            colId.Visible = false;
            gridAreas.Columns.Add(colId);

            // Columna Nombre
            DataGridViewTextBoxColumn colNombre = new DataGridViewTextBoxColumn();
            colNombre.Name = "nombre";
            colNombre.HeaderText = "Área";
            colNombre.DataPropertyName = "nombre";
            colNombre.FillWeight = 60;
            gridAreas.Columns.Add(colNombre);

            // Columna Activo
            DataGridViewCheckBoxColumn colActivo = new DataGridViewCheckBoxColumn();
            colActivo.Name = "activo";
            colActivo.HeaderText = "Activo";
            colActivo.DataPropertyName = "activo";
            colActivo.FillWeight = 20;
            colActivo.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colActivo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridAreas.Columns.Add(colActivo);

            // Columna Fecha Creación
            DataGridViewTextBoxColumn colFecha = new DataGridViewTextBoxColumn();
            colFecha.Name = "fecha_creacion";
            colFecha.HeaderText = "Fecha Creación";
            colFecha.DataPropertyName = "fecha_creacion";
            colFecha.FillWeight = 20;
            colFecha.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colFecha.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridAreas.Columns.Add(colFecha);

            gridAreas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ================================================================
        // CRUD
        // ================================================================

        private void GuardarArea()
        {
            try
            {
                if (!ValidarCampos())
                    return;

                string nombre = txtNombre.Text.Trim();
                bool activo = chkActivo.Checked;

                if (isEditMode && idAreaEdit > 0)
                {
                    // ✅ UPDATE
                    string query = @"
                        UPDATE cat_areas SET
                            nombre = @nombre,
                            activo = @activo
                        WHERE id_area = @id_area";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombre },
                        new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = activo },
                        new NpgsqlParameter("@id_area", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idAreaEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        MetroMessageBox.Show(this, "✅ Área actualizada correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarAreas();
                        LimpiarCampos();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo actualizar el área.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // ✅ INSERT
                    string query = @"
                        INSERT INTO cat_areas (nombre, activo)
                        VALUES (@nombre, @activo)";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombre },
                        new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = activo }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        MetroMessageBox.Show(this, "✅ Área registrada correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarAreas();
                        LimpiarCampos();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo registrar el área.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (PostgresException ex)
            {
                if (ex.SqlState == "23505") // Unique violation
                {
                    MetroMessageBox.Show(this, "❌ Ya existe un área con ese nombre.\n\n" +
                        "Por favor, verifique el nombre e intente nuevamente.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MetroMessageBox.Show(this, $"Error al guardar: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EliminarArea()
        {
            try
            {
                if (idAreaEdit <= 0)
                {
                    MetroMessageBox.Show(this, "Seleccione un área para eliminar.",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MetroMessageBox.Show(this,
                    $"¿Está seguro de que desea eliminar el área '{txtNombre.Text}'?\n\n" +
                    "Esta acción no se puede deshacer.",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                string query = "DELETE FROM cat_areas WHERE id_area = @id_area";
                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_area", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idAreaEdit }
                };

                int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                if (filasAfectadas > 0)
                {
                    MetroMessageBox.Show(this, "✅ Área eliminada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarAreas();
                    LimpiarCampos();
                }
                else
                {
                    MetroMessageBox.Show(this, "No se pudo eliminar el área.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (PostgresException ex)
            {
                if (ex.SqlState == "23503") // Foreign key violation
                {
                    MetroMessageBox.Show(this, "❌ No se puede eliminar el área porque está siendo utilizada.\n\n" +
                        "Primero debe eliminar o reasignar los registros que la utilizan.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MetroMessageBox.Show(this, $"Error al eliminar: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarAreaEnCampos()
        {
            try
            {
                if (gridAreas.SelectedRows.Count == 0)
                    return;

                DataGridViewRow row = gridAreas.SelectedRows[0];
                if (row.DataBoundItem == null)
                    return;

                DataRowView drv = (DataRowView)row.DataBoundItem;

                idAreaEdit = Convert.ToInt32(drv["id_area"]);
                txtNombre.Text = drv["nombre"].ToString();
                chkActivo.Checked = Convert.ToBoolean(drv["activo"]);

                isEditMode = true;

                // Habilitar edición
                txtNombre.Enabled = true;
                chkActivo.Enabled = true;
                btnGuardar.Enabled = true;
                btnCancelar.Enabled = true;
                btnEliminar.Enabled = true;
                btnNuevo.Enabled = false;

                txtNombre.Focus();
                txtNombre.SelectAll();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar el área: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            chkActivo.Checked = true;

            idAreaEdit = 0;
            isEditMode = false;

            txtNombre.Enabled = false;
            chkActivo.Enabled = false;
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            btnEliminar.Enabled = false;
            btnNuevo.Enabled = true;

            gridAreas.ClearSelection();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MetroMessageBox.Show(this, "El nombre del área es obligatorio.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (txtNombre.Text.Length > 60)
            {
                MetroMessageBox.Show(this, "El nombre del área no puede exceder los 60 caracteres.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            return true;
        }

        // ================================================================
        // EVENTOS
        // ================================================================

        private void gridAreas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Solo cargar si no estamos en modo edición
            if (!isEditMode)
            {
                CargarAreaEnCampos();
            }
        }

        private void gridAreas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Cargar y habilitar edición al hacer doble clic
            CargarAreaEnCampos();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            isEditMode = false;
            txtNombre.Enabled = true;
            chkActivo.Enabled = true;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnNuevo.Enabled = false;
            btnEliminar.Enabled = false;
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarArea();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarArea();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            CargarAreas();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarAreas();
            LimpiarCampos();
        }

        // ================================================================
        // KEYDOWN
        // ================================================================
        private void CatAreasForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) this.Close();
            if (e.Control && e.KeyCode == Keys.S) GuardarArea();
        }

        // ================================================================
        // SHOWN
        // ================================================================
        private void CatAreasForm_Shown(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BringToFront();
        }
        // ================================================================
        // LOAD
        // ================================================================
        private void CatAreasForm_Load(object sender, EventArgs e)
        {
            // Cargar datos al iniciar el formulario
            CargarAreas();
            LimpiarCampos();
        }
    }
}