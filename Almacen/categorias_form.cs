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
        string connectionString = $"Host=localhost;Database=Almacen;Port=5433;Username=postgres;Password=Picolargo789";
        private DatabaseHelper dbHelper;
        // Variables para el CRUD
        private bool isEditMode = false;
        private int currentIdEstado = 0;
        private bool isLoadingData = false; // Para evitar eventos durante la carga de datos
        private int contadorEventos = 0; // Contador para controlar eventos
        public categorias_form()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper(connectionString);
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
                        es_liberado,
                        color_hex,
                        activo,
                        TO_CHAR(created_at, 'DD/MM/YYYY HH24:MI') as fecha_creacion
                    FROM cat_estados 
                    ORDER BY nombre";
                dbHelper.LoadDataIntoDataGridView(query, grid_cat);
                
                //AplicarColoresDesdeColumna();
                //DataTable dt = dbHelper.ExecuteSelectQuery(query);

                //if (dt != null && dt.Rows.Count > 0)
                //{
                //    grid_cat.DataSource = dt;
                //    grid_cat.ClearSelection();
                //    // Ocultar columnas que no se muestran
                //    if (grid_cat.Columns.Contains("id_estado"))
                //        grid_cat.Columns["id_estado"].Visible = false;

                //    // Configurar cabeceras
                //    if (grid_cat.Columns.Contains("codigo"))
                //        grid_cat.Columns["codigo"].HeaderText = "CÓDIGO";

                //    if (grid_cat.Columns.Contains("nombre"))
                //        grid_cat.Columns["nombre"].HeaderText = "NOMBRE";

                //    if (grid_cat.Columns.Contains("tipo"))
                //        grid_cat.Columns["tipo"].HeaderText = "TIPO";

                //    if (grid_cat.Columns.Contains("es_liberado"))
                //    {
                //        grid_cat.Columns["es_liberado"].HeaderText = "¿LIBERADO?";
                //        grid_cat.Columns["es_liberado"].Width = 80;
                //    }

                //    if (grid_cat.Columns.Contains("color_hex"))
                //        grid_cat.Columns["color_hex"].HeaderText = "COLOR";

                //    if (grid_cat.Columns.Contains("activo"))
                //        grid_cat.Columns["activo"].HeaderText = "ACTIVO";

                //    if (grid_cat.Columns.Contains("fecha_creacion"))
                //        grid_cat.Columns["fecha_creacion"].HeaderText = "FECHA CREACIÓN";

                //    // Aplicar colores de fondo
                //    AplicarColoresDesdeColumna();
                //}
                //else
                //{
                //    grid_cat.DataSource = null;
                //}
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, $"Error al cargar estados: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Configura el DataGridView
        /// </summary>
        private void ConfigurarGrid()
        {
            grid_cat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid_cat.AllowUserToAddRows = false;
            grid_cat.AllowUserToDeleteRows = false;
            grid_cat.ReadOnly = true;
            grid_cat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid_cat.MultiSelect = false;

            // Estilo de las celdas
            grid_cat.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // Estilo de cabeceras
            grid_cat.EnableHeadersVisualStyles = false;
            grid_cat.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid_cat.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            grid_cat.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        /// <summary>
        /// Aplica colores de fondo a cada fila según color_hex
        /// </summary>
        private void AplicarColoresDesdeColumna()
        {
            if (grid_cat.Rows.Count == 0) return;
            if (!grid_cat.Columns.Contains("color_hex")) return;

            foreach (DataGridViewRow row in grid_cat.Rows)
            {
                if (row.Cells["color_hex"].Value != null && row.Cells["color_hex"].Value != DBNull.Value)
                {
                    string colorHex = row.Cells["color_hex"].Value.ToString();

                    if (!string.IsNullOrEmpty(colorHex))
                    {
                        try
                        {
                            Color colorFondo = ColorTranslator.FromHtml(colorHex);
                            row.DefaultCellStyle.BackColor = colorFondo;
                            row.DefaultCellStyle.ForeColor = EsColorOscuro(colorFondo) ? Color.White : Color.Black;
                        }
                        catch
                        {
                            row.DefaultCellStyle.BackColor = Color.White;
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Determina si un color es oscuro
        /// </summary>
        private bool EsColorOscuro(Color color)
        {
            double luminosidad = (0.299 * color.R + 0.587 * color.G + 0.114 * color.B) / 255;
            return luminosidad < 0.5;
        }

        /// <summary>
        /// Limpia todos los campos del formulario
        /// </summary>
        private void LimpiarFormulario()
        {
            txtCodigo.Text = "";
            txtNombre.Text = "";
            cmbTipo.SelectedIndex = -1;
            chkEsLiberado.Checked = false;
            chkActivo.Checked = true;

            // Resetear el RadColorBox a un color por defecto
            if (radColorBox1 != null)
            {
                //radColorBox1.SelectedColor = Color.FromArgb(52, 152, 219); // Azul por defecto
                radColorBox1.Value = System.Drawing.Color.Red;
            }

            isEditMode = false;
            currentIdEstado = 0;

            // Cambiar texto del botón
            btnGuardar.Text = "GUARDAR";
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
            chkEsLiberado.Checked = Convert.ToBoolean(row.Cells["es_liberado"].Value);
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
            btnGuardar.Text = "MODIFICAR";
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
        
        private void grid_cat_SelectionChanged(object sender, EventArgs e)
        {
            if (contadorEventos<=2)
            {
                isLoadingData = true;
                contadorEventos++;
                return;
            }
            
            if (grid_cat.SelectedRows.Count > 0)
            {
                DataGridViewRow row = grid_cat.SelectedRows[0];
                if (row.Cells["id_estado"].Value != null)
                {
                    CargarEstadoEnFormulario(row);
                }
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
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
                            es_liberado = @es_liberado,
                            color_hex = @color_hex,
                            activo = @activo
                        WHERE id_estado = @id_estado";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@codigo", txtCodigo.Text.ToUpper()),
                        new NpgsqlParameter("@nombre", txtNombre.Text),
                        new NpgsqlParameter("@tipo", cmbTipo.SelectedItem.ToString()),
                        new NpgsqlParameter("@es_liberado", chkEsLiberado.Checked),
                        new NpgsqlParameter("@color_hex", colorHex),
                        new NpgsqlParameter("@activo", chkActivo.Checked),
                        new NpgsqlParameter("@id_estado", currentIdEstado)
                    };

                    int resultado = dbHelper.ExecuteNonQuery(query, parameters);

                    if (resultado > 0)
                    {
                        MetroFramework.MetroMessageBox.Show(this, "Estado modificado correctamente",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarEstados();
                        LimpiarFormulario();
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
                        INSERT INTO cat_estados (codigo, nombre, tipo, es_liberado, color_hex, activo)
                        VALUES (@codigo, @nombre, @tipo, @es_liberado, @color_hex, @activo)
                        RETURNING id_estado";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@codigo", txtCodigo.Text.ToUpper()),
                        new NpgsqlParameter("@nombre", txtNombre.Text),
                        new NpgsqlParameter("@tipo", cmbTipo.SelectedItem.ToString()),
                        new NpgsqlParameter("@es_liberado", chkEsLiberado.Checked),
                        new NpgsqlParameter("@color_hex", colorHex),
                        new NpgsqlParameter("@activo", chkActivo.Checked)
                    };

                    int nuevoId = dbHelper.ExecuteScalarInt(query, parameters);

                    if (nuevoId > 0)
                    {
                        MetroFramework.MetroMessageBox.Show(this, "Estado agregado correctamente",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarEstados();
                        LimpiarFormulario();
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
                    }
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        //private void btnActualizar_Click(object sender, EventArgs e)
        //{
        //    CargarEstados();
        //    LimpiarFormulario();
        //    MetroFramework.MetroMessageBox.Show(this, "Datos actualizados",
        //        "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //}

        private void categorias_form_Load(object sender, EventArgs e)
        {
            grid_cat.ClearSelection();
        }
    }
}
