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
    public partial class categorias_form : MetroForm
    {
        //string connectionString = $"Host=localhost;Database=Almacen;Port=5433;Username=postgres;Password=Picolargo789";
        private DatabaseHelper dbHelper;
        // Variables para el CRUD
        private bool isEditMode = false;
        private int currentIdEstado = 0;
        private bool isLoadingData = false; // Para evitar eventos durante la carga de datos
        private int contadorEventos = 0; // Contador para controlar eventos
        public categorias_form(string connectionStringVar)
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper(connectionStringVar);
            CargarEstados();
            //ConfigurarGrid();
            LimpiarFormulario();
            grid_cat.ClearSelection();


        }
        // ==================== CARGA DE DATOS ====================

        /// <summary>
        /// Carga todos los estados de la tabla cat_estados
        /// </summary>
        private void CargarEstados()
        {
            try
            {
                // ✅ Desconectar el evento SelectionChanged ANTES de cargar los datos
                string query = @"
                    SELECT 
                        id_estado,
                        codigo,
                        nombre,
                        tipo,
                        color_hex,
                        activo,
                        TO_CHAR(created_at, 'DD/MM/YYYY HH24:MI') as fecha_creacion
                    FROM cat_estados 
                    ORDER BY nombre";
                dbHelper.LoadDataIntoDataGridView(query, grid_cat);
                grid_cat.Columns["id_estado"].Visible = false;

            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, $"Error al cargar estados: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Limpia todos los campos del formulario
        /// </summary>
        private void LimpiarFormulario()
        {
            txtCodigo.Text = "";
            txtNombre.Text = "";
            cmbTipo.SelectedIndex = -1;
            chkActivo.Checked = true;

            // Resetear el RadColorBox a un color por defecto
            if (radColorBox1 != null)
            {
                //radColorBox1.SelectedColor = Color.FromArgb(52, 152, 219); // Azul por defecto
                radColorBox1.Value = System.Drawing.Color.Red;
            }

            isEditMode = false;
            currentIdEstado = 0;
            grid_cat.ClearSelection();
        }

        /// <summary>
        /// Carga los datos de un estado seleccionado en los controles
        /// </summary>
        private void CargarEstadoEnFormulario(DataGridViewRow row)
        {
            if (row == null) return;

            currentIdEstado = Convert.ToInt32(row.Cells["id_estado"].Value);
            txtCodigo.Text = row.Cells["codigo"].Value?.ToString();
            txtNombre.Text = row.Cells["nombre"].Value?.ToString();
            cmbTipo.SelectedItem = row.Cells["tipo"].Value?.ToString();
            chkActivo.Checked = Convert.ToBoolean(row.Cells["activo"].Value);

            // Cargar color en RadColorBox
            string colorHex = row.Cells["color_hex"].Value?.ToString();
            if (!string.IsNullOrEmpty(colorHex))
            {
                try
                {
                    radColorBox1.Value = ColorTranslator.FromHtml(colorHex);
                }
                catch
                {
                    radColorBox1.Value = Color.FromArgb(52, 152, 219);
                }
            }

            isEditMode = true;
        }

        /// <summary>
        /// Obtiene el color hexadecimal del RadColorBox
        /// </summary>
        private string ObtenerColorHex()
        {
            if (radColorBox1.Value != null)
            {
                Color color = radColorBox1.Value;
                return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
            }
            return "#3498db"; // Color por defecto
        }

        private void categorias_form_Load(object sender, EventArgs e)
        {
            grid_cat.ClearSelection();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            habilitarDeshabilitarControles(true);
            txtCodigo.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MetroFramework.MetroMessageBox.Show(this, "El código es obligatorio", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MetroFramework.MetroMessageBox.Show(this, "El nombre es obligatorio", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (cmbTipo.SelectedItem == null)
            {
                MetroFramework.MetroMessageBox.Show(this, "Debe seleccionar un tipo", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTipo.Focus();
                return;
            }

            string colorHex = ObtenerColorHex();

            try
            {
                if (isEditMode && currentIdEstado > 0)
                {
                    // Modo ACTUALIZACIÓN
                    DialogResult result = MetroFramework.MetroMessageBox.Show(this,
                        $"¿Está seguro de modificar el estado '{txtNombre.Text}'?",
                        "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result != DialogResult.Yes) return;

                    string query = @"
            UPDATE cat_estados 
            SET codigo = @codigo,
                nombre = @nombre,
                tipo = @tipo,
                color_hex = @color_hex,
                activo = @activo
            WHERE id_estado = @id_estado";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@codigo", txtCodigo.Text.ToUpper()),
            new NpgsqlParameter("@nombre", txtNombre.Text),
            new NpgsqlParameter("@tipo", cmbTipo.SelectedItem.ToString()),
            new NpgsqlParameter("@color_hex", colorHex),
            new NpgsqlParameter("@activo", chkActivo.Checked),
            new NpgsqlParameter("@id_estado", currentIdEstado)
                    };

                    int resultado = dbHelper.ExecuteNonQuery(query, parameters);

                    if (resultado > 0)
                    {
                        CargarEstados();
                        LimpiarFormulario();
                        habilitarDeshabilitarControles(false);
                        btnEliminar.Enabled = false;
                    }
                    else
                    {
                        MetroFramework.MetroMessageBox.Show(this, "Error al modificar el estado",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // Modo INSERCIÓN
                    string query = @"
            INSERT INTO cat_estados (codigo, nombre, tipo, color_hex, activo)
            VALUES (@codigo, @nombre, @tipo, @color_hex, @activo)
            RETURNING id_estado";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@codigo", txtCodigo.Text.ToUpper()),
            new NpgsqlParameter("@nombre", txtNombre.Text),
            new NpgsqlParameter("@tipo", cmbTipo.SelectedItem.ToString()),
            new NpgsqlParameter("@color_hex", colorHex),
            new NpgsqlParameter("@activo", chkActivo.Checked)
                    };

                    int nuevoId = dbHelper.ExecuteScalarInt(query, parameters);

                    if (nuevoId > 0)
                    {
                        CargarEstados();
                        LimpiarFormulario();
                        habilitarDeshabilitarControles(false);
                        btnEliminar.Enabled = false;
                    }
                    else
                    {
                        MetroFramework.MetroMessageBox.Show(this, "Error al agregar el estado",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (PostgresException ex)
            {
                if (ex.SqlState == "23505") // Unique violation
                {
                    MetroFramework.MetroMessageBox.Show(this, "El código ya existe. Use un código diferente.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MetroFramework.MetroMessageBox.Show(this, $"Error: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, $"Error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (currentIdEstado == 0)
            {
                MetroFramework.MetroMessageBox.Show(this, "Seleccione un estado para eliminar",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nombreEstado = txtNombre.Text;

            // Verificar si hay cajones usando este estado
            string queryCheck = "SELECT COUNT(*) FROM estados_contenedor WHERE id_estado = @id_estado";
            NpgsqlParameter[] parametersCheck = new NpgsqlParameter[]
            {
    new NpgsqlParameter("@id_estado", currentIdEstado)
            };

            int count = dbHelper.ExecuteScalarInt(queryCheck, parametersCheck);

            if (count > 0)
            {
                // Tiene cajones asociados, solo desactivar
                DialogResult result = MetroFramework.MetroMessageBox.Show(this,
                    $"El estado '{nombreEstado}' está siendo usado por {count} cajones.\n\n" +
                    "No se puede eliminar. ¿Desea desactivarlo (ocultarlo) en lugar de eliminarlo?",
                    "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // Desactivar el estado
                    string queryUpdate = "UPDATE cat_estados SET activo = false WHERE id_estado = @id_estado";
                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@id_estado", currentIdEstado)
                    };

                    int resultado = dbHelper.ExecuteNonQuery(queryUpdate, parameters);

                    if (resultado > 0)
                    {
                        MetroFramework.MetroMessageBox.Show(this, "Estado desactivado correctamente",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarEstados();
                        LimpiarFormulario();
                        habilitarDeshabilitarControles(false);
                        btnEditar.Enabled = false;
                        btnEditar.Enabled = false;
                        btnEliminar.Enabled = false;
                    }
                }
            }
            else
            {
                // No tiene cajones asociados, se puede eliminar
                DialogResult result = MetroFramework.MetroMessageBox.Show(this,
                    $"¿Está seguro de eliminar el estado '{nombreEstado}'?\n\nEsta acción no se puede deshacer.",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string query = "DELETE FROM cat_estados WHERE id_estado = @id_estado";
                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@id_estado", currentIdEstado)
                    };

                    int resultado = dbHelper.ExecuteNonQuery(query, parameters);

                    if (resultado > 0)
                    {
                        MetroFramework.MetroMessageBox.Show(this, "Estado eliminado correctamente",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarEstados();
                        LimpiarFormulario();
                        habilitarDeshabilitarControles(false);
                        btnEditar.Enabled = false;
                        btnEditar.Enabled = false;
                        btnEliminar.Enabled = false;
                    }
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            habilitarDeshabilitarControles(false);
            btnCancelar.Enabled = false;
            btnEliminar.Enabled = false;
            btnEditar.Enabled = false;
        }

        private void grid_cat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (contadorEventos <= 2)
            //{
            //    isLoadingData = true;
            //    contadorEventos++;
            //    return;
            //}

            if (grid_cat.SelectedRows.Count > 0)
            {
                DataGridViewRow row = grid_cat.SelectedRows[0];
                if (row.Cells["id_estado"].Value != null)
                {
                    CargarEstadoEnFormulario(row);
                    btnEditar.Enabled = true;
                    btnEliminar.Enabled = true;
                    btnCancelar.Enabled = true;
                }
            }
        }
        private void habilitarDeshabilitarControles(bool habilitar)
        {
            txtCodigo.Enabled = habilitar;
            txtNombre.Enabled = habilitar;
            cmbTipo.Enabled = habilitar;
            radColorBox1.Enabled = habilitar;
            chkActivo.Enabled = habilitar;
            btnGuardar.Enabled = habilitar;
            btnCancelar.Enabled = habilitar;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            habilitarDeshabilitarControles(true);
            btnEditar.Enabled = false;
        }
    }
}
