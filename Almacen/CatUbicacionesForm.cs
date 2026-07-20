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
using System.Threading.Tasks;
using System.Windows.Forms;
using Telerik.WinControls.UI;

namespace Almacen
{
    public partial class CatUbicacionesForm : MetroForm
    {
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private bool isEditMode = false;
        private int idUbicacionEdit = 0;
        private string nombreOriginal = "";
        private FormScaler _scaler;

        public CatUbicacionesForm(int idUsuario, string nombreUsuario, string connectionStringVar)
        {
            InitializeComponent();
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.StartPosition = FormStartPosition.CenterParent;
            this.connectionString = connectionStringVar;
            _scaler = new FormScaler(this);
        }
        // ==================== MÉTODOS ====================

        private void CargarTipos()
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                string query = @"
                    SELECT id_tipo_ubicacion, nombre 
                    FROM cat_tipos_ubicacion 
                    WHERE activo = TRUE 
                    ORDER BY nombre";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    cmbTipo.DataSource = dt;
                    cmbTipo.DisplayMember = "nombre";
                    cmbTipo.ValueMember = "id_tipo_ubicacion";
                    cmbTipo.SelectedIndex = -1;
                }
                else
                {
                    cmbTipo.DataSource = null;
                    cmbTipo.Items.Clear();
                    cmbTipo.Text = "No hay tipos disponibles";
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar tipos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarUbicaciones()
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                string query = @"
                    SELECT 
                        u.id_ubicacion,
                        u.nombre,
                        u.tipo,
                        t.nombre AS tipo_nombre,
                        u.activo,
                        CASE 
                            WHEN u.activo THEN '✅ Activo' 
                            ELSE '❌ Inactivo' 
                        END as estado
                    FROM cat_ubicaciones u
                    LEFT JOIN cat_tipos_ubicacion t ON u.tipo = t.id_tipo_ubicacion
                    ORDER BY t.nombre, u.nombre";

                dbHelper.LoadDataIntoDataGridView(query, gridUbicaciones);

                // Configurar columnas
                if (gridUbicaciones.Columns.Contains("id_ubicacion"))
                    gridUbicaciones.Columns["id_ubicacion"].Visible = false;

                if (gridUbicaciones.Columns.Contains("nombre"))
                {
                    gridUbicaciones.Columns["nombre"].HeaderText = "Ubicación";
                    //gridUbicaciones.Columns["nombre"].Width = 150;
                }

                if (gridUbicaciones.Columns.Contains("tipo"))
                    gridUbicaciones.Columns["tipo"].Visible = false;

                if (gridUbicaciones.Columns.Contains("tipo_nombre"))
                {
                    gridUbicaciones.Columns["tipo_nombre"].HeaderText = "Tipo";
                    //gridUbicaciones.Columns["tipo_nombre"].Width = 100;
                }

                if (gridUbicaciones.Columns.Contains("estado"))
                {
                    gridUbicaciones.Columns["estado"].HeaderText = "Estado";
                    //gridUbicaciones.Columns["estado"].Width = 80;
                }

                if (gridUbicaciones.Columns.Contains("activo"))
                    gridUbicaciones.Columns["activo"].Visible = false;

                // Colorear filas inactivas
                foreach (DataGridViewRow row in gridUbicaciones.Rows)
                {
                    if (row.Cells["activo"].Value != DBNull.Value && !Convert.ToBoolean(row.Cells["activo"].Value))
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGray;
                        row.DefaultCellStyle.ForeColor = Color.DarkGray;
                    }
                }

                gridUbicaciones.ClearSelection();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar ubicaciones: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            nombreOriginal = "";
            cmbTipo.SelectedIndex = -1;
            chkActivo.Checked = true;
            isEditMode = false;
            idUbicacionEdit = 0;
            lblInfo.Visible = false;
            btnNuevo.Enabled = true;
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            btnEliminar.Enabled = false;
            txtNombre.Enabled = false;
            cmbTipo.Enabled = false;
            chkActivo.Enabled = false;
            gridUbicaciones.ClearSelection();
            lblTitulo.Text = "📋 UBICACIONES";
            txtNombre.Focus();
        }

        private void CatUbicacionesForm_Load(object sender, EventArgs e)
        {
            CargarTipos();
            CargarUbicaciones();
            LimpiarFormulario();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            habilitarDeshabilitarControles(true);
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar campos
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MetroMessageBox.Show(this, "El nombre de la ubicación es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (cmbTipo.SelectedValue == null || Convert.ToInt32(cmbTipo.SelectedValue) == 0)
            {
                MetroMessageBox.Show(this, "Debe seleccionar un tipo de ubicación.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTipo.Focus();
                return;
            }

            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                string nombreLimpio = txtNombre.Text.Trim();

                if (isEditMode)
                {
                    // ==================== UPDATE ====================
                    // Verificar si el nombre ya existe (excepto el mismo registro)
                    string queryCheck = @"
            SELECT COUNT(*) 
            FROM cat_ubicaciones 
            WHERE nombre = @nombre 
            AND id_ubicacion != @id_ubicacion";

                    NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreLimpio },
            new NpgsqlParameter("@id_ubicacion", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUbicacionEdit }
                    };

                    int existe = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                    if (existe > 0)
                    {
                        MetroMessageBox.Show(this,
                            "⚠️ Ya existe una ubicación con este nombre.\n\n" +
                            "Los nombres de ubicación deben ser únicos.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        txtNombre.SelectAll();
                        return;
                    }

                    string query = @"
            UPDATE cat_ubicaciones 
            SET nombre = @nombre,
                tipo = @tipo,
                activo = @activo
            WHERE id_ubicacion = @id_ubicacion";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreLimpio },
            new NpgsqlParameter("@tipo", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Convert.ToInt32(cmbTipo.SelectedValue) },
            new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = chkActivo.Checked },
            new NpgsqlParameter("@id_ubicacion", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUbicacionEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        CargarUbicaciones();
                        LimpiarFormulario();
                        habilitarDeshabilitarControles(false);
                        btnEliminar.Enabled = false;
                        btnCancelar.Enabled = false;
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo actualizar la ubicación.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // ==================== INSERT ====================
                    // Verificar si el nombre ya existe
                    string queryCheck = "SELECT COUNT(*) FROM cat_ubicaciones WHERE nombre = @nombre";
                    NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreLimpio }
                    };

                    int existe = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                    if (existe > 0)
                    {
                        MetroMessageBox.Show(this,
                            "⚠️ Ya existe una ubicación con este nombre.\n\n" +
                            "Los nombres de ubicación deben ser únicos.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        txtNombre.SelectAll();
                        return;
                    }

                    string query = @"
            INSERT INTO cat_ubicaciones (nombre, tipo, activo)
            VALUES (@nombre, @tipo, @activo)";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreLimpio },
            new NpgsqlParameter("@tipo", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Convert.ToInt32(cmbTipo.SelectedValue) },
            new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = chkActivo.Checked }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        CargarUbicaciones();
                        LimpiarFormulario();
                        habilitarDeshabilitarControles(false);
                        btnEliminar.Enabled = false;
                        btnCancelar.Enabled = false;
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo crear la ubicación.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!isEditMode || idUbicacionEdit == 0)
            {
                MetroMessageBox.Show(this, "Seleccione una ubicación para eliminar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar si la ubicación está siendo usada por algún contenedor
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                string queryCheck = @"
        SELECT COUNT(*) 
        FROM estados_contenedor 
        WHERE ubicacion = (SELECT nombre FROM cat_ubicaciones WHERE id_ubicacion = @id_ubicacion)
        AND es_actual = TRUE";

                NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                {
        new NpgsqlParameter("@id_ubicacion", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUbicacionEdit }
                };

                int contenedoresAsociados = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                if (contenedoresAsociados > 0)
                {
                    // Si tiene contenedores, solo desactivar
                    DialogResult result = MetroMessageBox.Show(this,
                        $"⚠️ Esta ubicación tiene {contenedoresAsociados} contenedor(es) asociado(s).\n\n" +
                        $"No se puede eliminar, pero se puede desactivar.\n\n" +
                        $"¿Desea desactivar esta ubicación?",
                        "Ubicación en uso", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        string queryDesactivar = "UPDATE cat_ubicaciones SET activo = FALSE WHERE id_ubicacion = @id_ubicacion";
                        NpgsqlParameter[] paramDesactivar = new NpgsqlParameter[]
                        {
                new NpgsqlParameter("@id_ubicacion", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUbicacionEdit }
                        };

                        dbHelper.ExecuteNonQuery(queryDesactivar, paramDesactivar);
                        MetroMessageBox.Show(this, "✅ Ubicación desactivada correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarUbicaciones();
                        LimpiarFormulario();
                        habilitarDeshabilitarControles(false);
                        btnEliminar.Enabled = false;
                        btnEditar.Enabled = false;
                    }
                    return;
                }

                // Si no tiene contenedores, preguntar si eliminar o desactivar
                DialogResult resultEliminar = MetroMessageBox.Show(this,
                    $"¿Está seguro de eliminar la ubicación?\n\n" +
                    $"📌 Ubicación: {txtNombre.Text}\n" +
                    $"📌 Tipo: {cmbTipo.Text}\n\n" +
                    $"Esta acción eliminará permanentemente la ubicación.",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (resultEliminar == DialogResult.Yes)
                {
                    string queryDelete = "DELETE FROM cat_ubicaciones WHERE id_ubicacion = @id_ubicacion";
                    NpgsqlParameter[] paramDelete = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@id_ubicacion", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUbicacionEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(queryDelete, paramDelete);

                    if (filasAfectadas > 0)
                    {
                        CargarUbicaciones();
                        LimpiarFormulario();
                        habilitarDeshabilitarControles(false);
                        btnEliminar.Enabled = false;
                        btnEditar.Enabled = false;
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo eliminar la ubicación.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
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
            btnEditar.Enabled = false;
        }

        private void btnGestionarTipos_Click(object sender, EventArgs e)
        {
            // Abrir el formulario de gestión de tipos
            CatTiposUbicacionForm frmTipos = new CatTiposUbicacionForm(idUsuarioActual, nombreUsuarioActual);
            frmTipos.Show();

            // Recargar los tipos después de cerrar el formulario
            CargarTipos();
            CargarUbicaciones();
        }

        private void gridUbicaciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (gridUbicaciones.SelectedRows.Count > 0)
            {
                habilitarDeshabilitarControles(false);
                DataGridViewRow row = gridUbicaciones.SelectedRows[0];

                idUbicacionEdit = Convert.ToInt32(row.Cells["id_ubicacion"].Value);
                txtNombre.Text = row.Cells["nombre"].Value?.ToString();
                nombreOriginal = txtNombre.Text;
                chkActivo.Checked = Convert.ToBoolean(row.Cells["activo"].Value);
                lblTitulo.Text = $"✏️ EDITANDO: {txtNombre.Text}";
                // Seleccionar el tipo en el ComboBox
                if (row.Cells["tipo"].Value != DBNull.Value)
                {
                    int idTipo = Convert.ToInt32(row.Cells["tipo"].Value);
                    cmbTipo.SelectedValue = idTipo;
                }

                isEditMode = true;
                lblInfo.Visible = false;
                btnCancelar.Enabled = true;
                btnEliminar.Enabled = true;
                btnEditar.Enabled = true;
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            habilitarDeshabilitarControles(true);
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }
        private void habilitarDeshabilitarControles(bool habilitar)
        {
            txtNombre.Enabled = habilitar;
            cmbTipo.Enabled = habilitar;
            chkActivo.Enabled = habilitar;
            btnGuardar.Enabled = habilitar;
            btnCancelar.Enabled = habilitar;
        }

        private void CatUbicacionesForm_Resize(object sender, EventArgs e)
        {
            _scaler?.AplicarEscala();
        }
    }
}
