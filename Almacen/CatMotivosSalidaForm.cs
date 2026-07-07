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
    public partial class CatMotivosSalidaForm : MetroForm
    {
        // ================================================================
        // VARIABLES PRIVADAS
        // ================================================================
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private bool isEditMode = false;
        private int idMotivoEdit = 0;
        private DataTable dtMotivos;
        private ToolTip toolTip = new ToolTip();

        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public CatMotivosSalidaForm(int idUsuario, string nombreUsuario, string connString)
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
            CargarMotivos();
            LimpiarCampos();
            ConfigurarToolTips();
        }

        // ================================================================
        // CONFIGURACIÓN DE ESTILOS Y TOOLTIPS
        // ================================================================
        private void ConfigurarEstilos()
        {
            // Configurar Grid
            gridMotivos.AutoGenerateColumns = false;
            gridMotivos.AllowUserToAddRows = false;
            gridMotivos.AllowUserToDeleteRows = false;
            gridMotivos.ReadOnly = true;
            gridMotivos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridMotivos.MultiSelect = false;
            gridMotivos.RowHeadersVisible = false;
            gridMotivos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ConfigurarToolTips()
        {
            toolTip.SetToolTip(txtBuscar, "Buscar por nombre o descripción");
            toolTip.SetToolTip(chkFiltrarActivos, "Mostrar solo motivos activos");
            toolTip.SetToolTip(btnFiltrar, "Aplicar filtros de búsqueda");
            toolTip.SetToolTip(btnLimpiarFiltros, "Limpiar todos los filtros");
            toolTip.SetToolTip(btnNuevo, "Crear un nuevo motivo de salida");
            toolTip.SetToolTip(btnGuardar, "Guardar los cambios");
            toolTip.SetToolTip(btnCancelar, "Cancelar la edición");
            toolTip.SetToolTip(btnEliminar, "Eliminar o desactivar el motivo");
            toolTip.SetToolTip(btnExportarExcel, "Exportar lista a Excel");
        }

        // ================================================================
        // CARGA DE DATOS
        // ================================================================

        /// <summary>
        /// Carga la lista de motivos de salida desde la base de datos
        /// </summary>
        private void CargarMotivos()
        {
            try
            {
                string query = @"
                    SELECT 
                        id_motivo,
                        nombre,
                        descripcion,
                        activo,
                        TO_CHAR(created_at, 'DD/MM/YYYY HH24:MI') AS fecha_registro
                    FROM cat_motivos_salida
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

                dtMotivos = dbHelper.ExecuteSelectQuery(query);

                if (dtMotivos != null)
                {
                    gridMotivos.DataSource = dtMotivos;
                    ConfigurarColumnasGrid();
                    lblTotalRegistros.Text = $"Total: {dtMotivos.Rows.Count} registros";
                }
                else
                {
                    gridMotivos.DataSource = null;
                    lblTotalRegistros.Text = "Total: 0 registros";
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar motivos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Configura las columnas del DataGridView
        /// </summary>
        private void ConfigurarColumnasGrid()
        {
            // Limpiar columnas existentes
            gridMotivos.Columns.Clear();

            // Columna ID (oculta)
            gridMotivos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "id_motivo",
                HeaderText = "ID",
                DataPropertyName = "id_motivo",
                Width = 50,
                Visible = false
            });

            // Columna Nombre
            gridMotivos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "nombre",
                HeaderText = "Motivo",
                DataPropertyName = "nombre",
                FillWeight = 30
            });

            // Columna Descripción
            gridMotivos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "descripcion",
                HeaderText = "Descripción",
                DataPropertyName = "descripcion",
                FillWeight = 40
            });

            // Columna Activo (CheckBox)
            gridMotivos.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "activo",
                HeaderText = "Activo",
                DataPropertyName = "activo",
                Width = 60,
                FillWeight = 10
            });

            // Columna Fecha Registro
            gridMotivos.Columns.Add(new DataGridViewTextBoxColumn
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
        /// Guarda un motivo de salida (nuevo o edición)
        /// </summary>
        private void GuardarMotivo()
        {
            try
            {
                // Validar campos
                if (!ValidarCampos())
                    return;

                string nombre = txtNombre.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();
                bool activo = chkActivo.Checked;

                if (isEditMode && idMotivoEdit > 0)
                {
                    // ==================== UPDATE ====================
                    // Verificar si el nombre ya existe (excepto el mismo registro)
                    string queryCheck = @"
                        SELECT COUNT(*) 
                        FROM cat_motivos_salida 
                        WHERE nombre = @nombre 
                          AND id_motivo != @id_motivo";

                    NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = nombre },
                        new NpgsqlParameter("@id_motivo", NpgsqlTypes.NpgsqlDbType.Integer)
                            { Value = idMotivoEdit }
                    };

                    int existe = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                    if (existe > 0)
                    {
                        MetroMessageBox.Show(this,
                            "⚠️ Ya existe un motivo con este nombre.\n\n" +
                            "Los nombres de motivos deben ser únicos.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        txtNombre.SelectAll();
                        return;
                    }

                    string query = @"
                        UPDATE cat_motivos_salida SET
                            nombre = @nombre,
                            descripcion = @descripcion,
                            activo = @activo
                        WHERE id_motivo = @id_motivo";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = nombre },
                        new NpgsqlParameter("@descripcion", NpgsqlTypes.NpgsqlDbType.Text)
                            { Value = string.IsNullOrEmpty(descripcion) ? (object)DBNull.Value : descripcion },
                        new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean)
                            { Value = activo },
                        new NpgsqlParameter("@id_motivo", NpgsqlTypes.NpgsqlDbType.Integer)
                            { Value = idMotivoEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        MetroMessageBox.Show(this, "✅ Motivo actualizado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarMotivos();
                        LimpiarCampos();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo actualizar el motivo.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // ==================== INSERT ====================
                    // Verificar si el nombre ya existe
                    string queryCheck = "SELECT COUNT(*) FROM cat_motivos_salida WHERE nombre = @nombre";
                    NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = nombre }
                    };

                    int existe = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                    if (existe > 0)
                    {
                        MetroMessageBox.Show(this,
                            "⚠️ Ya existe un motivo con este nombre.\n\n" +
                            "Los nombres de motivos deben ser únicos.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        txtNombre.SelectAll();
                        return;
                    }

                    string query = @"
                        INSERT INTO cat_motivos_salida (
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
                        MetroMessageBox.Show(this, "✅ Motivo registrado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarMotivos();
                        LimpiarCampos();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo registrar el motivo.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar el motivo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Elimina un motivo de salida (lógicamente si está en uso)
        /// </summary>
        private void EliminarMotivo()
        {
            try
            {
                if (idMotivoEdit <= 0)
                {
                    MetroMessageBox.Show(this, "Seleccione un motivo para eliminar.",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Verificar si tiene asociaciones (tabla devolucion_cajones_produccion u otras)
                string queryCheck = @"
                    SELECT 
                        (SELECT COUNT(*) FROM devolucion_cajones_produccion WHERE id_motivo = @id_motivo) AS total_devoluciones";

                NpgsqlParameter[] checkParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_motivo", NpgsqlTypes.NpgsqlDbType.Integer)
                        { Value = idMotivoEdit }
                };

                DataTable dtCheck = dbHelper.ExecuteSelectQuery(queryCheck, checkParams);
                int totalAsociados = 0;

                if (dtCheck != null && dtCheck.Rows.Count > 0)
                {
                    totalAsociados = Convert.ToInt32(dtCheck.Rows[0]["total_devoluciones"]);
                }

                string mensaje;
                if (totalAsociados > 0)
                {
                    mensaje = $"El motivo tiene {totalAsociados} devoluciones asociadas.\n\n" +
                              "¿Desea desactivarlo en lugar de eliminarlo?";
                }
                else
                {
                    mensaje = "¿Está seguro de que desea eliminar este motivo?";
                }

                DialogResult result = MetroMessageBox.Show(this, mensaje, "Confirmar eliminación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                if (totalAsociados > 0)
                {
                    // Desactivar lógicamente
                    string queryUpdate = @"
                        UPDATE cat_motivos_salida SET activo = FALSE 
                        WHERE id_motivo = @id_motivo";

                    NpgsqlParameter[] updateParams = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id_motivo", NpgsqlTypes.NpgsqlDbType.Integer)
                            { Value = idMotivoEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(queryUpdate, updateParams);

                    if (filasAfectadas > 0)
                    {
                        MetroMessageBox.Show(this, "✅ Motivo desactivado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    // Eliminar físicamente
                    string queryDelete = @"
                        DELETE FROM cat_motivos_salida 
                        WHERE id_motivo = @id_motivo";

                    NpgsqlParameter[] deleteParams = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id_motivo", NpgsqlTypes.NpgsqlDbType.Integer)
                            { Value = idMotivoEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(queryDelete, deleteParams);

                    if (filasAfectadas > 0)
                    {
                        MetroMessageBox.Show(this, "✅ Motivo eliminado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                CargarMotivos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar el motivo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga los datos del motivo seleccionado en los campos
        /// </summary>
        private void CargarMotivoEnCampos()
        {
            try
            {
                if (gridMotivos.SelectedRows.Count == 0)
                    return;

                DataGridViewRow row = gridMotivos.SelectedRows[0];
                if (row.DataBoundItem == null)
                    return;

                DataRowView drv = (DataRowView)row.DataBoundItem;

                idMotivoEdit = Convert.ToInt32(drv["id_motivo"]);
                txtNombre.Text = drv["nombre"].ToString();
                txtDescripcion.Text = drv["descripcion"]?.ToString() ?? "";
                chkActivo.Checked = Convert.ToBoolean(drv["activo"]);

                isEditMode = true;
                btnGuardar.Text = "💾 Actualizar";
                btnNuevo.Text = "📋 Nuevo";

                // Habilitar campos
                txtNombre.Enabled = true;
                txtDescripcion.Enabled = true;
                chkActivo.Enabled = true;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar el motivo: {ex.Message}",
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

            idMotivoEdit = 0;
            isEditMode = false;
            btnGuardar.Text = "💾 Guardar";
            btnNuevo.Text = "📋 Nuevo";

            txtNombre.Enabled = true;
            txtDescripcion.Enabled = true;
            chkActivo.Enabled = true;

            if (gridMotivos.SelectedRows.Count > 0)
                gridMotivos.SelectedRows[0].Selected = false;
        }

        /// <summary>
        /// Valida los campos antes de guardar
        /// </summary>
        private bool ValidarCampos()
        {
            // Validar Nombre
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MetroMessageBox.Show(this, "El nombre del motivo es obligatorio.",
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
        /// Evento: Selección en el grid
        /// </summary>
        private void gridMotivos_SelectionChanged(object sender, EventArgs e)
        {
            CargarMotivoEnCampos();
        }

        /// <summary>
        /// Evento: Doble clic en el grid - Carga en campos para edición
        /// </summary>
        private void gridMotivos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                gridMotivos.Rows[e.RowIndex].Selected = true;
                CargarMotivoEnCampos();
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
                CargarMotivos();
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
        private void CatMotivosSalidaForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        /// <summary>
        /// Evento: FormClosing - Confirmar salida si hay cambios
        /// </summary>
        private void CatMotivosSalidaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isEditMode)
            {
                DialogResult result = MetroMessageBox.Show(this,
                    "Hay cambios sin guardar.\n\n¿Desea cerrar sin guardar?",
                    "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarMotivos();
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            chkFiltrarActivos.Checked = false;
            CargarMotivos();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarMotivo();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (gridMotivos.SelectedRows.Count > 0)
            {
                CargarMotivoEnCampos();
                txtNombre.Focus();
                txtNombre.SelectAll();
            }
            else
            {
                MetroMessageBox.Show(this,
                    "Seleccione un motivo de la lista para editar.\n\n" +
                    "Puede hacer doble clic en el registro o seleccionarlo y presionar Editar.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarMotivo();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (gridMotivos.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay datos para exportar.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = "Exportar Motivos de Salida";
                saveFileDialog.FileName = $"MotivosSalida_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("CatMotivosSalida");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("MotivosSalida");

                        // ========== TÍTULO ==========
                        worksheet.Cells["A1"].Value = "🚫 CATÁLOGO DE MOTIVOS DE SALIDA";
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
                        string[] headers = { "Motivo", "Descripción", "Activo", "Fecha Registro" };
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

                        foreach (DataGridViewRow row in gridMotivos.Rows)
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

                        worksheet.Cells[$"B{rowFooter}"].Value = $"Activos: {totalActivos}";
                        worksheet.Cells[$"B{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"C{rowFooter}"].Value = $"Inactivos: {totalInactivos}";
                        worksheet.Cells[$"C{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"D{rowFooter}"].Value = $"Generado por: {nombreUsuarioActual}";
                        worksheet.Cells[$"D{rowFooter}"].Style.Font.Bold = true;

                        // ========== AUTO AJUSTAR COLUMNAS ==========
                        worksheet.Cells.AutoFitColumns();

                        // ========== GUARDAR ==========
                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroMessageBox.Show(this,
                        $"✅ Motivos exportados correctamente a Excel.",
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
    }
}