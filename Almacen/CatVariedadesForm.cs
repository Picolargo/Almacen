using Almacen.Helpers;
using MetroFramework;
using MetroFramework.Controls;
using MetroFramework.Forms;
using Npgsql;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Almacen
{
    public partial class CatVariedadesForm : MetroForm
    {
        // ================================================================
        // VARIABLES PRIVADAS
        // ================================================================
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private bool isEditMode = false;
        private int idVariedadEdit = 0;
        private DataTable dtVariedades;
        private ToolTip toolTip = new ToolTip();
        private FormScaler _scaler;

        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public CatVariedadesForm(int idUsuario, string nombreUsuario, string connString)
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
            CargarVariedades();
            LimpiarCampos();
            ConfigurarToolTips();
            _scaler = new FormScaler(this);
        }

        // ================================================================
        // CONFIGURACIÓN DE ESTILOS Y TOOLTIPS
        // ================================================================
        private void ConfigurarEstilos()
        {
            // Configurar Grid
            gridVariedades.AutoGenerateColumns = false;
            gridVariedades.AllowUserToAddRows = false;
            gridVariedades.AllowUserToDeleteRows = false;
            gridVariedades.ReadOnly = true;
            gridVariedades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridVariedades.MultiSelect = false;
            gridVariedades.RowHeadersVisible = false;
            gridVariedades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ConfigurarToolTips()
        {
            toolTip.SetToolTip(txtBuscar, "Buscar por nombre o descripción");
            toolTip.SetToolTip(chkFiltrarActivos, "Mostrar solo variedades activas");
            toolTip.SetToolTip(btnFiltrar, "Aplicar filtros de búsqueda");
            toolTip.SetToolTip(btnLimpiarFiltros, "Limpiar todos los filtros");
            toolTip.SetToolTip(btnNuevo, "Crear una nueva variedad");
            toolTip.SetToolTip(btnGuardar, "Guardar los cambios");
            toolTip.SetToolTip(btnCancelar, "Cancelar la edición");
            toolTip.SetToolTip(btnEliminar, "Eliminar o desactivar la variedad");
            toolTip.SetToolTip(btnExpExcel, "Exportar lista a Excel");
        }

        // ================================================================
        // CARGA DE DATOS
        // ================================================================

        /// <summary>
        /// Carga la lista de variedades desde la base de datos
        /// </summary>
        private void CargarVariedades()
        {
            try
            {
                string query = @"
                    SELECT 
                        id_variedad,
                        nombre,
                        descripcion,
                        activo,
                        TO_CHAR(created_at, 'DD/MM/YYYY HH24:MI') AS fecha_registro
                    FROM cat_variedades
                    WHERE 1=1";

                string filtroBuscar = txtBuscar.Text.Trim();
                if (!string.IsNullOrEmpty(filtroBuscar))
                {
                    query += $" AND (nombre ILIKE '%{filtroBuscar}%' OR descripcion ILIKE '%{filtroBuscar}%')";
                }

                if (chkFiltrarActivos.Checked)
                {
                    query += " AND activo = TRUE";
                }

                query += " ORDER BY nombre";

                dtVariedades = dbHelper.ExecuteSelectQuery(query);

                if (dtVariedades != null)
                {
                    gridVariedades.DataSource = dtVariedades;
                    ConfigurarColumnasGrid();
                    gridVariedades.Columns[0].Visible = false;
                    lblTotalRegistros.Text = $"Total: {dtVariedades.Rows.Count} registros";
                }
                else
                {
                    gridVariedades.DataSource = null;
                    lblTotalRegistros.Text = "Total: 0 registros";
                }
                gridVariedades.ClearSelection();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar variedades: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Configura las columnas del DataGridView
        /// </summary>
        private void ConfigurarColumnasGrid()
        {
            // Limpiar columnas existentes
            gridVariedades.Columns.Clear();

            // Columna ID (oculta)
            gridVariedades.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "id_variedad",
                HeaderText = "ID",
                DataPropertyName = "id_variedad",
                Width = 50,
                Visible = false
            });

            // Columna Nombre
            gridVariedades.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "nombre",
                HeaderText = "Variedad",
                DataPropertyName = "nombre",
                FillWeight = 30
            });

            // Columna Descripción
            gridVariedades.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "descripcion",
                HeaderText = "Descripción",
                DataPropertyName = "descripcion",
                FillWeight = 40
            });

            // Columna Activo (CheckBox)
            gridVariedades.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "activo",
                HeaderText = "Activo",
                DataPropertyName = "activo",
                Width = 60,
                FillWeight = 10
            });

            // Columna Fecha Registro
            gridVariedades.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "fecha_registro",
                HeaderText = "Fecha Registro",
                DataPropertyName = "fecha_registro",
                FillWeight = 20
            });
        }

        // ================================================================
        // MÉTODOS DE CRUD
        // ================================================================

        /// <summary>
        /// Guarda una variedad (nueva o edición)
        /// </summary>
        private void GuardarVariedad()
        {
            try
            {
                // Validar campos
                if (!ValidarCampos())
                    return;

                string nombre = txtNombre.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();
                bool activo = chkActivo.Checked;

                if (isEditMode && idVariedadEdit > 0)
                {
                    // ==================== UPDATE ====================
                    // Verificar si el nombre ya existe (excepto el mismo registro)
                    string queryCheck = @"
                        SELECT COUNT(*) 
                        FROM cat_variedades 
                        WHERE nombre = @nombre 
                          AND id_variedad != @id_variedad";

                    NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = nombre },
                        new NpgsqlParameter("@id_variedad", NpgsqlTypes.NpgsqlDbType.Integer)
                            { Value = idVariedadEdit }
                    };

                    int existe = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                    if (existe > 0)
                    {
                        MetroMessageBox.Show(this,
                            "⚠️ Ya existe una variedad con este nombre.\n\n" +
                            "Los nombres de variedades deben ser únicos.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        txtNombre.SelectAll();
                        return;
                    }

                    string query = @"
                        UPDATE cat_variedades SET
                            nombre = @nombre,
                            descripcion = @descripcion,
                            activo = @activo
                        WHERE id_variedad = @id_variedad";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = nombre },
                        new NpgsqlParameter("@descripcion", NpgsqlTypes.NpgsqlDbType.Text)
                            { Value = string.IsNullOrEmpty(descripcion) ? (object)DBNull.Value : descripcion },
                        new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean)
                            { Value = activo },
                        new NpgsqlParameter("@id_variedad", NpgsqlTypes.NpgsqlDbType.Integer)
                            { Value = idVariedadEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        CargarVariedades();
                        LimpiarCampos();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo actualizar la variedad.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // ==================== INSERT ====================
                    // Verificar si el nombre ya existe
                    string queryCheck = "SELECT COUNT(*) FROM cat_variedades WHERE nombre = @nombre";
                    NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = nombre }
                    };

                    int existe = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                    if (existe > 0)
                    {
                        MetroMessageBox.Show(this,
                            "⚠️ Ya existe una variedad con este nombre.\n\n" +
                            "Los nombres de variedades deben ser únicos.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        txtNombre.SelectAll();
                        return;
                    }

                    string query = @"
                        INSERT INTO cat_variedades (
                            nombre, descripcion, activo
                        ) VALUES (
                            @nombre, @descripcion, @activo
                        )";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = nombre },
                        new NpgsqlParameter("@descripcion", NpgsqlTypes.NpgsqlDbType.Text)
                            { Value = string.IsNullOrEmpty(descripcion) ? (object)DBNull.Value : descripcion },
                        new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean)
                            { Value = activo }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        CargarVariedades();
                        LimpiarCampos();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo registrar la variedad.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar la variedad: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Elimina una variedad (lógicamente si está en uso)
        /// </summary>
        private void EliminarVariedad()
        {
            try
            {
                if (idVariedadEdit <= 0)
                {
                    MetroMessageBox.Show(this, "Seleccione una variedad para eliminar.",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Verificar si tiene entradas asociadas
                string queryCheck = @"
                    SELECT 
                        (SELECT COUNT(*) FROM materia_prima_entrada WHERE id_variedad = @id_variedad) +
                        (SELECT COUNT(*) FROM inventario_cajones WHERE id_variedad = @id_variedad) 
                    AS total_asociados";

                NpgsqlParameter[] checkParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_variedad", NpgsqlTypes.NpgsqlDbType.Integer)
                        { Value = idVariedadEdit }
                };

                int totalAsociados = dbHelper.ExecuteScalarInt(queryCheck, checkParams);

                string mensaje;
                if (totalAsociados > 0)
                {
                    mensaje = $"La variedad tiene {totalAsociados} registros asociados.\n\n" +
                              "¿Desea desactivarla en lugar de eliminarla?";
                }
                else
                {
                    mensaje = "¿Está seguro de que desea eliminar esta variedad?";
                }

                DialogResult result = MetroMessageBox.Show(this, mensaje, "Confirmar eliminación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                if (totalAsociados > 0)
                {
                    // Desactivar lógicamente
                    string queryUpdate = @"
                        UPDATE cat_variedades SET activo = FALSE 
                        WHERE id_variedad = @id_variedad";

                    NpgsqlParameter[] updateParams = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id_variedad", NpgsqlTypes.NpgsqlDbType.Integer)
                            { Value = idVariedadEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(queryUpdate, updateParams);

                    if (filasAfectadas > 0)
                    {
                        MetroMessageBox.Show(this, "✅ Variedad desactivada correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    // Eliminar físicamente
                    string queryDelete = @"
                        DELETE FROM cat_variedades 
                        WHERE id_variedad = @id_variedad";

                    NpgsqlParameter[] deleteParams = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id_variedad", NpgsqlTypes.NpgsqlDbType.Integer)
                            { Value = idVariedadEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(queryDelete, deleteParams);
                }

                CargarVariedades();
                LimpiarCampos();
                deshabilitarCampos();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar la variedad: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga los datos de la variedad seleccionada en los campos
        /// </summary>
        private void CargarVariedadEnCampos()
        {
            try
            {
                deshabilitarCampos();
                if (gridVariedades.SelectedRows.Count == 0)
                    return;

                DataGridViewRow row = gridVariedades.SelectedRows[0];
                if (row.DataBoundItem == null)
                    return;

                DataRowView drv = (DataRowView)row.DataBoundItem;

                idVariedadEdit = Convert.ToInt32(drv["id_variedad"]);
                txtNombre.Text = drv["nombre"].ToString();
                txtDescripcion.Text = drv["descripcion"]?.ToString() ?? "";
                chkActivo.Checked = Convert.ToBoolean(drv["activo"]);

                
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar la variedad: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Limpia todos los campos del formulario
        /// </summary>
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            chkActivo.Checked = true;

            idVariedadEdit = 0;
            isEditMode = false;

            if (gridVariedades.SelectedRows.Count > 0)
                gridVariedades.SelectedRows[0].Selected = false;
        }

        /// <summary>
        /// Valida los campos antes de guardar
        /// </summary>
        private bool ValidarCampos()
        {
            // Validar Nombre
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MetroMessageBox.Show(this, "El nombre de la variedad es obligatorio.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            return true;
        }

        // ================================================================
        // EVENTOS
        // ================================================================

        /// <summary>
        /// Evento: Doble clic en el grid - Carga en campos para edición
        /// </summary>
        private void gridVariedades_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                gridVariedades.Rows[e.RowIndex].Selected = true;
                CargarVariedadEnCampos();
                txtNombre.Focus();
                txtNombre.SelectAll();
            }
        }

        /// <summary>
        /// Evento: Press Enter en campo de búsqueda
        /// </summary>
        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                CargarVariedades();
                e.Handled = true;
            }
        }

        /// <summary>
        /// Evento: Cerrar formulario
        /// </summary>
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Evento: KeyDown - Tecla Escape para cerrar
        /// </summary>
        private void CatVariedadesForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            deshabilitarCampos();
            txtNombre.Enabled = true;
            txtDescripcion.Enabled = true;
            btnGuardar.Enabled = true;
            chkActivo.Enabled = true;
            btnCancelar.Enabled = true;
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarVariedad();
            deshabilitarCampos();
        }
        private void deshabilitarCampos()
        {
            txtNombre.Enabled = false;
            txtDescripcion.Enabled = false;
            chkActivo.Enabled = false;
            btnGuardar.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            btnCancelar.Enabled = false;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (gridVariedades.SelectedRows.Count > 0)
            {
                CargarVariedadEnCampos();
                txtNombre.Enabled = true;
                txtDescripcion.Enabled = true;
                btnGuardar.Enabled = true;
                chkActivo.Enabled = true;
                isEditMode = true;
                btnEditar.Enabled = false;
                btnEliminar.Enabled = false;
                txtNombre.Focus();
            }
            else
            {
                MetroMessageBox.Show(this,
                    "Seleccione una variedad de la lista para editar.\n\n" +
                    "Puede hacer doble clic en el registro o seleccionarlo y presionar Editar.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarVariedad();
            deshabilitarCampos();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            deshabilitarCampos();
        }

        private void btnExpExcel_Click(object sender, EventArgs e)
        {
            if (gridVariedades.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay datos para exportar.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = "Exportar Variedades";
                saveFileDialog.FileName = $"Variedades_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("CatVariedades");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Variedades");

                        // ========== TÍTULO ==========
                        worksheet.Cells["A1"].Value = "🍎 CATÁLOGO DE VARIEDADES";
                        worksheet.Cells["A1:E1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 18;
                        worksheet.Cells["A1"].Style.Font.Bold = true;
                        worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                        worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Row(1).Height = 35;

                        // ========== SUBTÍTULO CON FILTROS ==========
                        string filtros = "Todos los registros";
                        if (!string.IsNullOrWhiteSpace(txtBuscar.Text))
                            filtros = $"Búsqueda: {txtBuscar.Text}";
                        if (chkFiltrarActivos.Checked)
                            filtros += " | Solo activos";

                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Filtros aplicados: {filtros}";
                        worksheet.Cells["A2:E2"].Merge = true;
                        worksheet.Cells["A2"].Style.Font.Size = 10;
                        worksheet.Cells["A2"].Style.Font.Italic = true;
                        worksheet.Row(2).Height = 20;

                        // ========== ENCABEZADOS ==========
                        int rowHeader = 4;
                        string[] headers = { "Variedad", "Descripción", "Activo", "Fecha Registro" };
                        string[] columns = { "nombre", "descripcion", "activo", "fecha_registro" };

                        for (int i = 0; i < headers.Length; i++)
                        {
                            var cell = worksheet.Cells[rowHeader, i + 1];
                            cell.Value = headers[i];
                            cell.Style.Font.Bold = true;
                            cell.Style.Font.Size = 11;
                            cell.Style.Font.Color.SetColor(Color.White);
                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 102, 178));
                            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }
                        worksheet.Row(rowHeader).Height = 25;

                        // ========== DATOS ==========
                        int rowData = rowHeader + 1;
                        int totalRegistros = 0;
                        int totalActivos = 0;
                        int totalInactivos = 0;

                        foreach (DataGridViewRow row in gridVariedades.Rows)
                        {
                            if (row.IsNewRow) continue;

                            string nombre = row.Cells["nombre"].Value?.ToString() ?? "";
                            string descripcion = row.Cells["descripcion"].Value?.ToString() ?? "";
                            bool activo = Convert.ToBoolean(row.Cells["activo"].Value ?? false);
                            string fechaRegistro = row.Cells["fecha_registro"].Value?.ToString() ?? "";

                            worksheet.Cells[rowData, 1].Value = nombre;
                            worksheet.Cells[rowData, 2].Value = descripcion;
                            worksheet.Cells[rowData, 3].Value = activo ? "Sí" : "No";
                            worksheet.Cells[rowData, 4].Value = fechaRegistro;

                            // Aplicar estilos
                            for (int i = 1; i <= 4; i++)
                            {
                                var cell = worksheet.Cells[rowData, i];
                                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                cell.Style.HorizontalAlignment = i == 3 ? ExcelHorizontalAlignment.Center : ExcelHorizontalAlignment.Left;
                            }

                            // Color para estado Activo/Inactivo
                            if (activo)
                            {
                                worksheet.Cells[rowData, 3].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[rowData, 3].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(198, 239, 206));
                                worksheet.Cells[rowData, 3].Style.Font.Bold = true;
                                totalActivos++;
                            }
                            else
                            {
                                worksheet.Cells[rowData, 3].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[rowData, 3].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 199, 206));
                                totalInactivos++;
                            }

                            totalRegistros++;
                            rowData++;
                        }

                        // ========== PIE DE PÁGINA CON RESUMEN ==========
                        int rowFooter = rowData + 2;
                        worksheet.Cells[$"A{rowFooter}"].Value = "📊 RESUMEN";
                        worksheet.Cells[$"A{rowFooter}:E{rowFooter}"].Merge = true;
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Size = 12;

                        rowFooter++;
                        worksheet.Cells[$"A{rowFooter}"].Value = $"Total de registros: {totalRegistros}";
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"B{rowFooter}"].Value = $"Activas: {totalActivos}";
                        worksheet.Cells[$"B{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"C{rowFooter}"].Value = $"Inactivas: {totalInactivos}";
                        worksheet.Cells[$"C{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"D{rowFooter}"].Value = $"Generado por: {nombreUsuarioActual}";
                        worksheet.Cells[$"D{rowFooter}"].Style.Font.Bold = true;

                        // ========== AUTO AJUSTAR COLUMNAS ==========
                        worksheet.Cells.AutoFitColumns();

                        // ========== GUARDAR ==========
                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroMessageBox.Show(this,
                        $"✅ Variedades exportadas correctamente a Excel.",
                        "Exportación Exitosa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this,
                    $"Error al exportar: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarVariedades();
            gridVariedades.ClearSelection();
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            chkFiltrarActivos.Checked = false;
            CargarVariedades();
            gridVariedades.ClearSelection();
        }

        private void CatVariedadesForm_Load(object sender, EventArgs e)
        {
            gridVariedades.ClearSelection();
        }

        private void gridVariedades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            CargarVariedadEnCampos();
            btnEditar.Enabled = true;
            btnCancelar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void CatVariedadesForm_Resize(object sender, EventArgs e)
        {
            _scaler?.AplicarEscala();
        }
    }
}