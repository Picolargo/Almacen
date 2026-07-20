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

namespace Almacen
{
    public partial class CatTiposUbicacionForm : MetroForm
    {
        private string connectionString = "Host=localhost;Database=Almacen;Port=5433;Username=postgres;Password=Picolargo789";
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private bool isEditMode = false;
        private int idTipoEdit = 0;
        private FormScaler _scaler;
        public CatTiposUbicacionForm(int idUsuario, string nombreUsuario)
        {
            InitializeComponent();
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.StartPosition = FormStartPosition.CenterParent;
            CargarTipos();
            LimpiarFormulario();
            _scaler = new FormScaler(this);
        }
        // ==================== MÉTODOS ====================

        private void CargarTipos()
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                string query = @"
                    SELECT 
                        id_tipo_ubicacion,
                        nombre,
                        activo,
                        CASE 
                            WHEN activo THEN '✅ Activo' 
                            ELSE '❌ Inactivo' 
                        END as estado,
                        (SELECT COUNT(*) FROM cat_ubicaciones WHERE tipo = t.id_tipo_ubicacion) as en_uso
                    FROM cat_tipos_ubicacion t
                    ORDER BY nombre";

                dbHelper.LoadDataIntoDataGridView(query, gridTipos);

                // Configurar columnas
                if (gridTipos.Columns.Contains("id_tipo_ubicacion"))
                    gridTipos.Columns["id_tipo_ubicacion"].Visible = false;

                if (gridTipos.Columns.Contains("nombre"))
                {
                    gridTipos.Columns["nombre"].HeaderText = "Tipo";
                    //gridTipos.Columns["nombre"].Width = 120;
                }

                if (gridTipos.Columns.Contains("estado"))
                {
                    gridTipos.Columns["estado"].HeaderText = "Estado";
                    //gridTipos.Columns["estado"].Width = 80;
                }

                if (gridTipos.Columns.Contains("en_uso"))
                {
                    gridTipos.Columns["en_uso"].HeaderText = "En Uso";
                    //gridTipos.Columns["en_uso"].Width = 60;
                }

                if (gridTipos.Columns.Contains("activo"))
                    gridTipos.Columns["activo"].Visible = false;

                // Colorear filas
                foreach (DataGridViewRow row in gridTipos.Rows)
                {
                    bool activo = Convert.ToBoolean(row.Cells["activo"].Value);
                    int enUso = Convert.ToInt32(row.Cells["en_uso"].Value);

                    if (!activo)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGray;
                        row.DefaultCellStyle.ForeColor = Color.DarkGray;
                    }
                    else if (enUso > 0)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                    }
                }

                gridTipos.ClearSelection();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar tipos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridTipos_SelectionChanged(object sender, EventArgs e)
        {
           
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            chkActivo.Checked = true;
            isEditMode = false;
            idTipoEdit = 0;
            lblInfo.Visible = false;
            btnEliminar.Enabled = true;
            gridTipos.ClearSelection();
            btnNuevo.Enabled = true;
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            btnEliminar.Enabled = false;
            txtNombre.Enabled = false;
            chkActivo.Enabled = false;
            lblTitulo.Text = "📋 TIPOS DE UBICACIÓN";
            txtNombre.Focus();
        }

        private void CatTiposUbicacionForm_Load(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            habilitarDeshabilitarControles(true);

            txtNombre.Focus();
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MetroMessageBox.Show(this, "El nombre del tipo es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            string nombreLimpio = txtNombre.Text.Trim().ToLower();

            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                if (isEditMode)
                {
                    // Verificar si está en uso
                    string queryCheck = "SELECT COUNT(*) FROM cat_ubicaciones WHERE tipo = @id_tipo";
                    NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                    {
             new NpgsqlParameter("@id_tipo", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idTipoEdit }
                    };
                    int enUso = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                    if (enUso > 0)
                    {
                        // Solo se puede desactivar (no se puede cambiar el nombre ni activar)
                        if (chkActivo.Checked == false)
                        {
                            // Desactivar
                            string query = @"
                     UPDATE cat_tipos_ubicacion 
                     SET activo = FALSE
                     WHERE id_tipo_ubicacion = @id_tipo";

                            NpgsqlParameter[] parameters = new NpgsqlParameter[]
                            {
                     new NpgsqlParameter("@id_tipo", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idTipoEdit }
                            };

                            dbHelper.ExecuteNonQuery(query, parameters);
                            MetroMessageBox.Show(this, "✅ Tipo desactivado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MetroMessageBox.Show(this,
                                "⚠️ Este tipo está en uso.\n\n" +
                                "Solo puede DESACTIVARLO (desmarcar la casilla 'Activo').\n" +
                                "No puede cambiar el nombre ni reactivarlo si está en uso.",
                                "Tipo en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    else
                    {
                        // No está en uso, se puede editar todo
                        string query = @"
                 UPDATE cat_tipos_ubicacion 
                 SET nombre = @nombre,
                     activo = @activo
                 WHERE id_tipo_ubicacion = @id_tipo";

                        NpgsqlParameter[] parameters = new NpgsqlParameter[]
                        {
                 new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreLimpio },
                 new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = chkActivo.Checked },
                 new NpgsqlParameter("@id_tipo", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idTipoEdit }
                        };

                        dbHelper.ExecuteNonQuery(query, parameters);
                    }

                    CargarTipos();
                    LimpiarFormulario();
                    habilitarDeshabilitarControles(false);

                }
                else
                {
                    // NUEVO - Verificar si ya existe
                    string queryCheck = "SELECT COUNT(*) FROM cat_tipos_ubicacion WHERE nombre = @nombre";
                    NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                    {
             new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreLimpio }
                    };
                    int existe = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                    if (existe > 0)
                    {
                        MetroMessageBox.Show(this, "⚠️ Ya existe este tipo.", "Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        txtNombre.SelectAll();
                        return;
                    }

                    string query = @"
             INSERT INTO cat_tipos_ubicacion (nombre, activo)
             VALUES (@nombre, @activo)";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
             new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreLimpio },
             new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = chkActivo.Checked }
                    };

                    int filas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filas > 0)
                    {
                        CargarTipos();
                        LimpiarFormulario();
                        habilitarDeshabilitarControles(false);
                    }
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!isEditMode || idTipoEdit == 0)
            {
                MetroMessageBox.Show(this, "Seleccione un tipo.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                // Verificar si está en uso
                string queryCheck = "SELECT COUNT(*) FROM cat_ubicaciones WHERE tipo = @id_tipo";
                NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                {
        new NpgsqlParameter("@id_tipo", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idTipoEdit }
                };
                int enUso = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                if (enUso > 0)
                {
                    MetroMessageBox.Show(this,
                        $"⚠️ Este tipo está en uso en {enUso} ubicación(es).\n\n" +
                        $"No se puede eliminar, pero puede DESACTIVARLO.\n" +
                        $"Para desactivarlo, desmarque la casilla 'Activo' y guarde.",
                        "Tipo en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MetroMessageBox.Show(this,
                    $"¿Eliminar tipo '{txtNombre.Text}'?\n\nEsta acción es irreversible.",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    string queryDelete = "DELETE FROM cat_tipos_ubicacion WHERE id_tipo_ubicacion = @id_tipo";
                    NpgsqlParameter[] paramDelete = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@id_tipo", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idTipoEdit }
                    };

                    dbHelper.ExecuteNonQuery(queryDelete, paramDelete);
                    CargarTipos();
                    LimpiarFormulario();
                    habilitarDeshabilitarControles(false);
                    btnEditar.Enabled = false;
                    btnEliminar.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            habilitarDeshabilitarControles(false);
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }
        private void habilitarDeshabilitarControles(bool habilitar)
        {
            txtNombre.Enabled = habilitar;
            chkActivo.Enabled = habilitar;
            btnGuardar.Enabled = habilitar;
            btnCancelar.Enabled = habilitar;
        }

        private void gridTipos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (gridTipos.SelectedRows.Count > 0)
            {
                habilitarDeshabilitarControles(false);
                DataGridViewRow row = gridTipos.SelectedRows[0];
                idTipoEdit = Convert.ToInt32(row.Cells["id_tipo_ubicacion"].Value);
                txtNombre.Text = row.Cells["nombre"].Value?.ToString();
                chkActivo.Checked = Convert.ToBoolean(row.Cells["activo"].Value);
                int enUso = Convert.ToInt32(row.Cells["en_uso"].Value);
                isEditMode = true;

                lblTitulo.Text = $"✏️ EDITANDO: {txtNombre.Text}";

                // Mostrar información si está en uso
                if (enUso > 0)
                {
                    lblInfo.Text = $"⚠️ Este tipo está en uso en {enUso} ubicación(es).{Environment.NewLine} Solo se puede desactivar.";
                    lblInfo.Visible = true;
                    chkActivo.Enabled = true;
                    btnEliminar.Enabled = false;
                }
                else
                {
                    lblInfo.Visible = false;
                    btnEliminar.Enabled = true;
                    btnEditar.Enabled = true;
                }
                btnCancelar.Enabled = true;
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            habilitarDeshabilitarControles(true);
            btnEliminar.Enabled = false;
            btnEditar.Enabled = false;
        }

        private void CatTiposUbicacionForm_Resize(object sender, EventArgs e)
        {
            _scaler?.AplicarEscala();
        }
    }
}
