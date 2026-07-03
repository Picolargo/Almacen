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
    public partial class CatProductoresForm : MetroForm
    {
        // ================================================================
        // VARIABLES PRIVADAS
        // ================================================================
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private bool isEditMode = false;
        private int idProductorEdit = 0;
        private DataTable dtProductores;
        private ToolTip toolTip = new ToolTip();

        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public CatProductoresForm(int idUsuario, string nombreUsuario, string connString)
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
            CargarProductores();
            CargarProcedenciasFiltro();
            LimpiarCampos();
            ConfigurarToolTips();
        }

        // ================================================================
        // CONFIGURACIÓN DE ESTILOS Y TOOLTIPS
        // ================================================================
        private void ConfigurarEstilos()
        {

            // Configurar Grid
            gridProductores.AutoGenerateColumns = false;
            gridProductores.AllowUserToAddRows = false;
            gridProductores.AllowUserToDeleteRows = false;
            gridProductores.ReadOnly = true;
            gridProductores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridProductores.MultiSelect = false;
            gridProductores.RowHeadersVisible = false;
            gridProductores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ConfigurarToolTips()
        {
            toolTip.SetToolTip(txtBuscar, "Buscar por nombre del productor");
            toolTip.SetToolTip(cmbFiltroProcedencia, "Filtrar por procedencia");
            toolTip.SetToolTip(btnFiltrar, "Aplicar filtros de búsqueda");
            toolTip.SetToolTip(btnLimpiarFiltros, "Limpiar todos los filtros");
            toolTip.SetToolTip(btnNuevo, "Crear un nuevo productor");
            toolTip.SetToolTip(btnGuardar, "Guardar los cambios");
            toolTip.SetToolTip(btnCancelar, "Cancelar la edición");
            toolTip.SetToolTip(btnEliminar, "Eliminar o desactivar el productor");
            toolTip.SetToolTip(btnExportarExcel, "Exportar lista a Excel");
            toolTip.SetToolTip(btnRefrescar, "Refrescar la lista");
        }

        // ================================================================
        // CARGA DE DATOS
        // ================================================================

        /// <summary>
        /// Carga la lista de productores desde la base de datos
        /// </summary>
        private void CargarProductores()
        {
            try
            {
                string query = @"
                    SELECT 
                        id_productor,
                        nombre,
                        procedencia,
                        telefono,
                        contacto,
                        activo,
                        TO_CHAR(created_at, 'DD/MM/YYYY HH24:MI') AS fecha_registro
                    FROM cat_productores
                    WHERE (@filtroNombre IS NULL OR nombre ILIKE '%' || @filtroNombre || '%')
                      AND (@filtroProcedencia IS NULL OR procedencia ILIKE '%' || @filtroProcedencia || '%')
                    ORDER BY nombre";

                string filtroNombre = string.IsNullOrEmpty(txtBuscar.Text) ? null : txtBuscar.Text.Trim();
                string filtroProcedencia = cmbFiltroProcedencia.SelectedItem?.ToString() == "Todas"
                    ? null
                    : cmbFiltroProcedencia.SelectedItem?.ToString();

                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@filtroNombre", NpgsqlTypes.NpgsqlDbType.Varchar)
                        { Value = (object)filtroNombre ?? DBNull.Value },
                    new NpgsqlParameter("@filtroProcedencia", NpgsqlTypes.NpgsqlDbType.Varchar)
                        { Value = (object)filtroProcedencia ?? DBNull.Value }
                };

                dtProductores = dbHelper.ExecuteSelectQuery(query, parameters);

                if (dtProductores != null)
                {
                    gridProductores.DataSource = dtProductores;
                    ConfigurarColumnasGrid();
                    gridProductores.Columns[0].Visible = false;


                    lblTotalRegistros.Text = $"Total: {dtProductores.Rows.Count} registros";
                }
                else
                {
                    gridProductores.DataSource = null;
                    lblTotalRegistros.Text = "Total: 0 registros";
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar productores: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Configura las columnas del DataGridView
        /// </summary>
        private void ConfigurarColumnasGrid()
        {
            // Limpiar columnas existentes
            gridProductores.Columns.Clear();

            // Columna ID (oculta)
            gridProductores.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "id_productor",
                HeaderText = "ID",
                DataPropertyName = "id_productor",
                Width = 50,
                Visible = false
            });

            // Columna Nombre
            gridProductores.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "nombre",
                HeaderText = "Nombre",
                DataPropertyName = "nombre",
                FillWeight = 30
            });

            // Columna Procedencia
            gridProductores.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "procedencia",
                HeaderText = "Procedencia",
                DataPropertyName = "procedencia",
                FillWeight = 20
            });

            // Columna Teléfono
            gridProductores.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "telefono",
                HeaderText = "Teléfono",
                DataPropertyName = "telefono",
                FillWeight = 15
            });

            // Columna Contacto
            gridProductores.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "contacto",
                HeaderText = "Contacto",
                DataPropertyName = "contacto",
                FillWeight = 20
            });

            // Columna Activo (CheckBox)
            gridProductores.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "activo",
                HeaderText = "Activo",
                DataPropertyName = "activo",
                Width = 60,
                FillWeight = 5
            });

            // Columna Fecha Registro
            gridProductores.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "fecha_registro",
                HeaderText = "Fecha Registro",
                DataPropertyName = "fecha_registro",
                FillWeight = 15
            });
        }

        /// <summary>
        /// Carga las procedencias para el filtro
        /// </summary>
        private void CargarProcedenciasFiltro()
        {
            try
            {
                string query = @"
                    SELECT DISTINCT procedencia 
                    FROM cat_productores 
                    WHERE procedencia IS NOT NULL 
                      AND procedencia != ''
                    ORDER BY procedencia";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                cmbFiltroProcedencia.Items.Clear();
                CbbProcedencia.Items.Clear();
                cmbFiltroProcedencia.Items.Add("Todas");

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        cmbFiltroProcedencia.Items.Add(row["procedencia"].ToString());
                        CbbProcedencia.Items.Add(row["procedencia"].ToString());
                    }
                }

                cmbFiltroProcedencia.SelectedIndex = 0;
                CbbProcedencia.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                // Si hay error, mostrar al menos "Todas"
                cmbFiltroProcedencia.Items.Clear();
                cmbFiltroProcedencia.Items.Add("Todas");
                cmbFiltroProcedencia.SelectedIndex = 0;
            }
        }

        // ================================================================
        // MÉTODOS DE CRUD
        // ================================================================

        /// <summary>
        /// Guarda un productor (nuevo o edición)
        /// </summary>
        private void GuardarProductor()
        {
            try
            {
                // Validar campos
                if (!ValidarCampos())
                    return;

                string nombre = txtNombre.Text.Trim();
                string procedencia = CbbProcedencia.Text.Trim();
                string telefono = txtTelefono.Text.Trim();
                string contacto = txtContacto.Text.Trim();
                bool activo = chkActivo.Checked;

                if (isEditMode && idProductorEdit > 0)
                {
                    // ==================== UPDATE ====================
                    // Verificar si el nombre ya existe (excepto el mismo registro)
                    string queryCheck = @"
                        SELECT COUNT(*) 
                        FROM cat_productores 
                        WHERE nombre = @nombre 
                          AND id_productor != @id_productor";

                    NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = nombre },
                        new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer)
                            { Value = idProductorEdit }
                    };

                    int existe = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                    if (existe > 0)
                    {
                        MetroMessageBox.Show(this,
                            "⚠️ Ya existe un productor con este nombre.\n\n" +
                            "Los nombres de productores deben ser únicos.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        txtNombre.SelectAll();
                        return;
                    }

                    string query = @"
                        UPDATE cat_productores SET
                            nombre = @nombre,
                            procedencia = @procedencia,
                            telefono = @telefono,
                            contacto = @contacto,
                            activo = @activo
                        WHERE id_productor = @id_productor";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = nombre },
                        new NpgsqlParameter("@procedencia", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = procedencia },
                        new NpgsqlParameter("@telefono", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = string.IsNullOrEmpty(telefono) ? (object)DBNull.Value : telefono },
                        new NpgsqlParameter("@contacto", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = string.IsNullOrEmpty(contacto) ? (object)DBNull.Value : contacto },
                        new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean)
                            { Value = activo },
                        new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer)
                            { Value = idProductorEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        MetroMessageBox.Show(this, "✅ Productor actualizado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarProductores();
                        CargarProcedenciasFiltro();
                        LimpiarCampos();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo actualizar el productor.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // ==================== INSERT ====================
                    // Verificar si el nombre ya existe
                    string queryCheck = "SELECT COUNT(*) FROM cat_productores WHERE nombre = @nombre";
                    NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = nombre }
                    };

                    int existe = dbHelper.ExecuteScalarInt(queryCheck, paramCheck);

                    if (existe > 0)
                    {
                        MetroMessageBox.Show(this,
                            "⚠️ Ya existe un productor con este nombre.\n\n" +
                            "Los nombres de productores deben ser únicos.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        txtNombre.SelectAll();
                        return;
                    }

                    string query = @"
                        INSERT INTO cat_productores (
                            nombre, procedencia, telefono, contacto, activo, created_by
                        ) VALUES (
                            @nombre, @procedencia, @telefono, @contacto, @activo, @created_by
                        )";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = nombre },
                        new NpgsqlParameter("@procedencia", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = procedencia },
                        new NpgsqlParameter("@telefono", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = string.IsNullOrEmpty(telefono) ? (object)DBNull.Value : telefono },
                        new NpgsqlParameter("@contacto", NpgsqlTypes.NpgsqlDbType.Varchar)
                            { Value = string.IsNullOrEmpty(contacto) ? (object)DBNull.Value : contacto },
                        new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean)
                            { Value = activo },
                        new NpgsqlParameter("@created_by", NpgsqlTypes.NpgsqlDbType.Integer)
                            { Value = idUsuarioActual }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        MetroMessageBox.Show(this, "✅ Productor registrado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarProductores();
                        CargarProcedenciasFiltro();
                        LimpiarCampos();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo registrar el productor.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar el productor: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Elimina un productor (lógicamente si está en uso)
        /// </summary>
        private void EliminarProductor()
        {
            try
            {
                if (idProductorEdit <= 0)
                {
                    MetroMessageBox.Show(this, "Seleccione un productor para eliminar.",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Verificar si tiene entradas asociadas
                string queryCheck = @"
                    SELECT COUNT(*) FROM materia_prima_entrada 
                    WHERE id_productor = @id_productor";

                NpgsqlParameter[] checkParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer)
                        { Value = idProductorEdit }
                };

                int count = dbHelper.ExecuteScalarInt(queryCheck, checkParams);

                string mensaje;
                if (count > 0)
                {
                    mensaje = $"El productor tiene {count} entradas de materia prima asociadas.\n\n" +
                              "¿Desea desactivarlo en lugar de eliminarlo?";
                }
                else
                {
                    mensaje = "¿Está seguro de que desea eliminar este productor?";
                }

                DialogResult result = MetroMessageBox.Show(this, mensaje, "Confirmar eliminación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                if (count > 0)
                {
                    // Desactivar lógicamente
                    string queryUpdate = @"
                        UPDATE cat_productores SET activo = FALSE 
                        WHERE id_productor = @id_productor";

                    NpgsqlParameter[] updateParams = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer)
                            { Value = idProductorEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(queryUpdate, updateParams);

                    if (filasAfectadas > 0)
                    {
                        MetroMessageBox.Show(this, "✅ Productor desactivado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    // Eliminar físicamente
                    string queryDelete = @"
                        DELETE FROM cat_productores 
                        WHERE id_productor = @id_productor";

                    NpgsqlParameter[] deleteParams = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer)
                            { Value = idProductorEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(queryDelete, deleteParams);

                    if (filasAfectadas > 0)
                    {
                        MetroMessageBox.Show(this, "✅ Productor eliminado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                CargarProductores();
                CargarProcedenciasFiltro();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar el productor: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga los datos del productor seleccionado en los campos
        /// </summary>
        private void CargarProductorEnCampos()
        {
            try
            {
                if (gridProductores.SelectedRows.Count == 0)
                    return;

                DataGridViewRow row = gridProductores.SelectedRows[0];
                if (row.DataBoundItem == null)
                    return;

                DataRowView drv = (DataRowView)row.DataBoundItem;

                idProductorEdit = Convert.ToInt32(drv["id_productor"]);
                txtNombre.Text = drv["nombre"].ToString();
                CbbProcedencia.Text = drv["procedencia"].ToString();
                txtTelefono.Text = drv["telefono"]?.ToString() ?? "";
                txtContacto.Text = drv["contacto"]?.ToString() ?? "";
                chkActivo.Checked = Convert.ToBoolean(drv["activo"]);

                isEditMode = true;
                btnGuardar.Text = "💾 Actualizar";
                btnNuevo.Text = "📋 Nuevo";

                // Habilitar campos
                txtNombre.Enabled = true;
                CbbProcedencia.Enabled = true;
                txtTelefono.Enabled = true;
                txtContacto.Enabled = true;
                chkActivo.Enabled = true;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar el productor: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Limpia todos los campos del formulario
        /// </summary>
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            CbbProcedencia.SelectedIndex=-1;
            txtTelefono.Clear();
            txtContacto.Clear();
            chkActivo.Checked = true;

            idProductorEdit = 0;
            isEditMode = false;
            btnGuardar.Text = "💾 Guardar";
            btnNuevo.Text = "📋 Nuevo";

            txtNombre.Enabled = true;
            CbbProcedencia.Enabled = true;
            txtTelefono.Enabled = true;
            txtContacto.Enabled = true;
            chkActivo.Enabled = true;

            if (gridProductores.SelectedRows.Count > 0)
                gridProductores.SelectedRows[0].Selected = false;
        }

        /// <summary>
        /// Valida los campos antes de guardar
        /// </summary>
        private bool ValidarCampos()
        {
            // Validar Nombre
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MetroMessageBox.Show(this, "El nombre del productor es obligatorio.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            // Validar Procedencia
            if (string.IsNullOrWhiteSpace(CbbProcedencia.Text))
            {
                MetroMessageBox.Show(this, "La procedencia es obligatoria.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CbbProcedencia.Focus();
                return false;
            }

            // Validar teléfono (si tiene valor, verificar formato)
            string telefono = txtTelefono.Text.Trim();
            if (!string.IsNullOrEmpty(telefono))
            {
                // Solo números, guiones, espacios y paréntesis
                foreach (char c in telefono)
                {
                    if (!char.IsDigit(c) && c != '-' && c != ' ' && c != '(' && c != ')' && c != '+')
                    {
                        MetroMessageBox.Show(this,
                            "El teléfono solo puede contener números, guiones, espacios y paréntesis.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtTelefono.Focus();
                        txtTelefono.SelectAll();
                        return false;
                    }
                }
            }

            return true;
        }

        // ================================================================
        // EXPORTACIÓN A EXCEL
        // ================================================================

        /// <summary>
        /// Exporta la lista de productores a Excel
        /// </summary>
        private void ExportarAExcel()
        {
            if (gridProductores.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay datos para exportar.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = "Exportar Productores";
                saveFileDialog.FileName = $"Productores_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("CatProductores");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Productores");

                        // ========== TÍTULO ==========
                        worksheet.Cells["A1"].Value = "🏷️ CATÁLOGO DE PRODUCTORES";
                        worksheet.Cells["A1:F1"].Merge = true;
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
                        if (cmbFiltroProcedencia.SelectedItem?.ToString() != "Todas" && cmbFiltroProcedencia.SelectedItem != null)
                            filtros += $" | Procedencia: {cmbFiltroProcedencia.SelectedItem}";

                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Filtros aplicados: {filtros}";
                        worksheet.Cells["A2:F2"].Merge = true;
                        worksheet.Cells["A2"].Style.Font.Size = 10;
                        worksheet.Cells["A2"].Style.Font.Italic = true;
                        worksheet.Row(2).Height = 20;

                        // ========== ENCABEZADOS ==========
                        int rowHeader = 4;
                        // ✅ SIN COLUMNA ID - Solo campos visibles
                        string[] headers = { "Nombre", "Procedencia", "Teléfono", "Contacto", "Activo", "Fecha Registro" };
                        string[] columns = { "nombre", "procedencia", "telefono", "contacto", "activo", "fecha_registro" };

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

                        foreach (DataGridViewRow row in gridProductores.Rows)
                        {
                            if (row.IsNewRow) continue;

                            // Obtener datos
                            string nombre = row.Cells["nombre"].Value?.ToString() ?? "";
                            string procedencia = row.Cells["procedencia"].Value?.ToString() ?? "";
                            string telefono = row.Cells["telefono"].Value?.ToString() ?? "";
                            string contacto = row.Cells["contacto"].Value?.ToString() ?? "";
                            bool activo = Convert.ToBoolean(row.Cells["activo"].Value ?? false);
                            string fechaRegistro = row.Cells["fecha_registro"].Value?.ToString() ?? "";

                            // Escribir datos (6 columnas)
                            worksheet.Cells[rowData, 1].Value = nombre;
                            worksheet.Cells[rowData, 2].Value = procedencia;
                            worksheet.Cells[rowData, 3].Value = telefono;
                            worksheet.Cells[rowData, 4].Value = contacto;
                            worksheet.Cells[rowData, 5].Value = activo ? "Sí" : "No";
                            worksheet.Cells[rowData, 6].Value = fechaRegistro;

                            // Aplicar estilos
                            for (int i = 1; i <= 6; i++)
                            {
                                var cell = worksheet.Cells[rowData, i];
                                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Alineación
                                if (i == 3) // Teléfono
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                else if (i == 5) // Activo
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                else
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                            }

                            // Color para estado Activo/Inactivo
                            if (activo)
                            {
                                worksheet.Cells[rowData, 5].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[rowData, 5].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(198, 239, 206));
                                worksheet.Cells[rowData, 5].Style.Font.Bold = true;
                                totalActivos++;
                            }
                            else
                            {
                                worksheet.Cells[rowData, 5].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[rowData, 5].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 199, 206));
                                totalInactivos++;
                            }

                            totalRegistros++;
                            rowData++;
                        }

                        // ========== PIE DE PÁGINA CON RESUMEN ==========
                        int rowFooter = rowData + 2;
                        worksheet.Cells[$"A{rowFooter}"].Value = "📊 RESUMEN";
                        worksheet.Cells[$"A{rowFooter}:F{rowFooter}"].Merge = true;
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
                        $"✅ Productores exportados correctamente a Excel.",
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

        // ================================================================
        // EVENTOS
        // ================================================================

        /// <summary>
        /// Evento: Doble clic en el grid - Carga en campos para edición
        /// </summary>
        private void gridProductores_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                gridProductores.Rows[e.RowIndex].Selected = true;
                CargarProductorEnCampos();
                txtNombre.Focus();
                txtNombre.SelectAll();
            }
        }

        /// <summary>
        /// Evento: Click en botón Editar - Carga el registro seleccionado
        /// </summary>
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (gridProductores.SelectedRows.Count > 0)
            {
                CargarProductorEnCampos();
                txtNombre.Focus();
                txtNombre.SelectAll();
            }
            else
            {
                MetroMessageBox.Show(this, "Seleccione un productor para editar.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Evento: Click en Nuevo
        /// </summary>
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtNombre.Focus();
        }

        /// <summary>
        /// Evento: Click en Guardar
        /// </summary>
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarProductor();
        }

        /// <summary>
        /// Evento: Click en Cancelar
        /// </summary>
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        /// <summary>
        /// Evento: Click en Eliminar
        /// </summary>
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarProductor();
        }

        /// <summary>
        /// Evento: Click en Exportar Excel
        /// </summary>
        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            ExportarAExcel();
        }

        /// <summary>
        /// Evento: Click en Filtrar
        /// </summary>
        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarProductores();
            gridProductores.ClearSelection();
        }

        /// <summary>
        /// Evento: Click en Limpiar Filtros
        /// </summary>
        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            cmbFiltroProcedencia.SelectedIndex = 0;
            CargarProductores();
            gridProductores.ClearSelection();
        }

        /// <summary>
        /// Evento: Press Enter en campos de búsqueda
        /// </summary>
        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                CargarProductores();
                e.Handled = true;
            }
        }

        /// <summary>
        /// Evento: Refrescar
        /// </summary>
        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarProductores();
            CargarProcedenciasFiltro();
            LimpiarCampos();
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
        private void CatProductoresForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void gridProductores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            CargarProductorEnCampos();
        }

        private void CatProductoresForm_Load(object sender, EventArgs e)
        {
            gridProductores.ClearSelection();
        }
    }
}