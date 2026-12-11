using MetroFramework;
using MetroFramework.Forms;
using Npgsql;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Almacen
{
    public partial class CajonesVaciosPicolargoForm : MetroForm
    {
        // ================================================================
        // VARIABLES PRIVADAS
        // ================================================================
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private DataTable dtCajonesVacios;
        private bool isEditMode = false;
        private int idEditando = 0;
        private ToolTip toolTip = new ToolTip();
        private string connectionStringEmpleados;

        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public CajonesVaciosPicolargoForm(int idUsuario, string nombreUsuario, string connString, string connStringEmpl)
        {
            InitializeComponent();

            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.connectionStringEmpleados = connStringEmpl;
            this.dbHelper = new DatabaseHelper(connectionString);

            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.Resizable = false;

            ConfigurarEstilos();
            CargarDatos();
            LimpiarCampos();
            ConfigurarToolTips();
        }

        // ================================================================
        // CONFIGURACIÓN
        // ================================================================

        private void ConfigurarEstilos()
        {
            gridCajonesVacios.AutoGenerateColumns = false;
            gridCajonesVacios.AllowUserToAddRows = false;
            gridCajonesVacios.AllowUserToDeleteRows = false;
            gridCajonesVacios.ReadOnly = true;
            gridCajonesVacios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCajonesVacios.MultiSelect = false;
            gridCajonesVacios.RowHeadersVisible = false;
            gridCajonesVacios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            nudCantidad.Value = 0;
        }

        private void ConfigurarToolTips()
        {
            toolTip.SetToolTip(btnNuevo, "Crear un nuevo registro de cajones vacíos");
            toolTip.SetToolTip(btnGuardar, "Guardar los cambios");
            toolTip.SetToolTip(btnEditar, "Editar el registro seleccionado");
            toolTip.SetToolTip(btnEliminar, "Eliminar el registro seleccionado");
            toolTip.SetToolTip(btnCancelar, "Cancelar la edición");
            toolTip.SetToolTip(btnExportarExcel, "Exportar a Excel");
            toolTip.SetToolTip(nudCantidad, "Cantidad de cajones vacíos disponibles");
        }

        // ================================================================
        // CARGA DE DATOS (VERSIÓN CORREGIDA - SIN TO_CHAR)
        // ================================================================

        private void CargarDatos()
        {
            try
            {
                // 🔹 Extraer el host de la cadena de conexión
                string host = "localhost"; // Valor por defecto
                string port = "5433";
                string dbname = "Empleados";
                string user = "postgres";
                string password = "Picolargo789";

                // Si tienes una cadena de conexión válida, extrae los valores
                if (!string.IsNullOrEmpty(connectionString))
                {
                    // Método para extraer valores de la cadena de conexión
                    var dict = ParseConnectionString(connectionStringEmpleados);
                    if (dict.ContainsKey("Host")) host = dict["Host"];
                    if (dict.ContainsKey("Port")) port = dict["Port"];
                    if (dict.ContainsKey("Database")) dbname = "Empleados"; // Siempre usar Empleados
                    if (dict.ContainsKey("Username")) user = dict["Username"];
                    if (dict.ContainsKey("Password")) password = dict["Password"];
                }

                // 🔹 Construir la cadena de conexión para dblink
                string dblinkConnString = $"host={host} port={port} dbname=Empleados user={user} password={password}";

                // ✅ QUERY CON DB_LINK DINÁMICO
                // ⭐ total_cajones (fórmula aprobada = Cantidad + salidas netas en otras tablas):
                //      suma de cantidad de TODAS las filas del mismo logo en
                //      inventario_cajones_vacios_picolargo (puede haber logos duplicados)
                //    + prestamos_cajones_picolargo (préstamos de vacíos de
                //      MateriaPrimaEntradaForm: salieron del saldo pero siguen siendo nuestros)
                //    + neto de inventario_cajones tipo_carga='VACIOS'
                //      (salidas − entradas de InventarioCajonesForm; las entradas ya
                //       sumaron a Cantidad, por eso se restan aqui para no doble-contear)
                //    Aplica a todos los logos (PICOLARGO y ajenos). El match por logo
                //    es UPPER(TRIM(...)) porque en las otras tablas el mismo logo
                //    puede venir con distinta capitalizacion/espacios.
                //    ⚠️ Logos AJENOS (sin "PICOLARGO"): el cajón es del productor;
                //    si entró VACÍO es porque ya está en la empresa (inventario
                //    positivo que le debemos) y se resta con cada salida hasta
                //    llegar a 0. Ahí el total en empresa ES la Cantidad actual,
                //    no se le suma lo salido (eso ya se entregó a su dueño).
                string query = $@"
            WITH usuarios AS (
                SELECT * 
                FROM dblink('{dblinkConnString}',
                           'SELECT ""ID_User"", ""Usuario"" FROM public.""Usuarios""')
                AS t(id_user integer, usuario text)
            ),
            cantidad_por_logo AS (
                SELECT UPPER(TRIM(logo)) AS logo_key,
                       COALESCE(SUM(cantidad), 0) AS cantidad_logo
                FROM inventario_cajones_vacios_picolargo
                GROUP BY UPPER(TRIM(logo))
            ),
            prestamos_por_logo AS (
                SELECT UPPER(TRIM(logo)) AS logo_key,
                       COALESCE(SUM(cantidad_cajones), 0) AS total_prestamos
                FROM prestamos_cajones_picolargo
                WHERE COALESCE(activo, true) = true
                  AND logo IS NOT NULL
                GROUP BY UPPER(TRIM(logo))
            ),
            inventario_vacios_por_logo AS (
                SELECT UPPER(TRIM(logo)) AS logo_key,
                       COALESCE(SUM(
                           CASE WHEN tipo_movimiento = 'SALIDA' THEN COALESCE(salida, 0)
                                WHEN tipo_movimiento = 'ENTRADA' THEN -COALESCE(entrada, 0)
                                ELSE 0 END), 0) AS neto_fuera_vacios
                FROM inventario_cajones
                WHERE tipo_carga = 'VACIOS'
                  AND logo IS NOT NULL
                GROUP BY UPPER(TRIM(logo))
            )
            SELECT 
                icv.id_cajon_vacio,
                icv.logo,
                icv.cantidad,
                CASE
                    WHEN UPPER(TRIM(icv.logo)) LIKE '%PICOLARGO%'
                        THEN COALESCE(cpl.cantidad_logo, 0)
                           + COALESCE(ppl.total_prestamos, 0)
                           + COALESCE(ipl.neto_fuera_vacios, 0)
                    ELSE COALESCE(cpl.cantidad_logo, 0)
                END AS total_cajones,
                icv.fecha_actualizacion,
                icv.observaciones,
                icv.activo,
                icv.created_at,
                icv.actualizado_por,
                icv.created_by,
                COALESCE(
                    (SELECT usuario FROM usuarios WHERE id_user = icv.actualizado_por),
                    'Sistema'
                ) AS actualizado_por_nombre,
                COALESCE(
                    (SELECT usuario FROM usuarios WHERE id_user = icv.created_by),
                    'Sistema'
                ) AS creado_por_nombre,
                TO_CHAR(icv.fecha_actualizacion, 'DD/MM/YYYY HH24:MI') AS fecha_actualizacion_str,
                TO_CHAR(icv.created_at, 'DD/MM/YYYY HH24:MI') AS fecha_creacion_str
            FROM inventario_cajones_vacios_picolargo icv
            LEFT JOIN cantidad_por_logo cpl
                   ON cpl.logo_key = UPPER(TRIM(icv.logo))
            LEFT JOIN prestamos_por_logo ppl
                   ON ppl.logo_key = UPPER(TRIM(icv.logo))
            LEFT JOIN inventario_vacios_por_logo ipl
                   ON ipl.logo_key = UPPER(TRIM(icv.logo))
            ORDER BY icv.logo";

                dtCajonesVacios = dbHelper.ExecuteSelectQuery(query);

                if (dtCajonesVacios != null && dtCajonesVacios.Rows.Count > 0)
                {
                    gridCajonesVacios.DataSource = dtCajonesVacios;
                    ConfigurarColumnasGrid();
                    OcultarColumnaSiExiste("id_cajon_vacio");
                    lblTotalRegistros.Text = $"Total: {dtCajonesVacios.Rows.Count} registros";
                }
                else
                {
                    gridCajonesVacios.DataSource = null;
                    lblTotalRegistros.Text = "Total: 0 registros";
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("no existe la relación") || ex.Message.Contains("42P01"))
                {
                    MetroMessageBox.Show(this,
                        "❌ La tabla 'inventario_cajones_vacios_picolargo' no existe.\n\n" +
                        "Debe ejecutar el script SQL de creación de la tabla.\n\n" +
                        "Contacte al administrador del sistema.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (ex.Message.Contains("dblink") || ex.Message.Contains("no existe la extensión"))
                {
                    MetroMessageBox.Show(this,
                        "❌ Error al conectar con la base de datos de Empleados.\n\n" +
                        "Verifique que:\n" +
                        "1. La extensión dblink esté instalada\n" +
                        "2. La conexión a la base de datos Empleados sea correcta\n" +
                        "3. La contraseña sea la correcta\n\n" +
                        $"Error: {ex.Message}",
                        "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MetroMessageBox.Show(this, $"Error al cargar datos: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 🔹 Método auxiliar para parsear la cadena de conexión
        private Dictionary<string, string> ParseConnectionString(string connString)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var parts = connString.Split(';');
            foreach (var part in parts)
            {
                var kv = part.Split('=');
                if (kv.Length == 2)
                {
                    dict[kv[0].Trim()] = kv[1].Trim();
                }
            }
            return dict;
        }

        private void OcultarColumnaSiExiste(string columna)
        {
            if (gridCajonesVacios.Columns.Contains(columna))
            {
                gridCajonesVacios.Columns[columna].Visible = false;
            }
        }

        private void ConfigurarColumnasGrid()
        {
            gridCajonesVacios.Columns.Clear();

            var columns = new (string name, string header, string property, int fillWeight, bool visible)[]
            {
        ("id_cajon_vacio", "ID", "id_cajon_vacio", 20, false),
        ("logo", "Logo", "logo", 20, true),
        ("cantidad", "Cantidad", "cantidad", 12, true),
        ("total_cajones", "Total de Cajones", "total_cajones", 14, true),
        ("fecha_actualizacion_str", "Última Actualización", "fecha_actualizacion_str", 15, true),
        ("observaciones", "Observaciones", "observaciones", 25, true),
        ("activo", "Activo", "activo", 8, true),
        ("fecha_creacion_str", "Fecha Creación", "fecha_creacion_str", 15, true),
        ("actualizado_por_nombre", "Actualizado Por", "actualizado_por_nombre", 20, true),
        ("creado_por_nombre", "Creado Por", "creado_por_nombre", 20, true)
            };

            foreach (var col in columns)
            {
                if (!col.visible)
                {
                    gridCajonesVacios.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
                        Width = 50,
                        Visible = false
                    });
                }
                else
                {
                    var column = new DataGridViewTextBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
                        FillWeight = col.fillWeight
                    };

                    if (col.name == "cantidad" || col.name == "total_cajones")
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        column.DefaultCellStyle.Format = "N0";
                    }

                    if (col.name == "activo")
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    gridCajonesVacios.Columns.Add(column);
                }
            }

            // ✅ ESTABLECER ALTURA DEL HEADER
            gridCajonesVacios.ColumnHeadersHeight = 45; // Altura en píxeles
            gridCajonesVacios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
        }

        // ================================================================
        // CRUD - GUARDAR
        // ================================================================

        private void Guardar()
        {
            try
            {
                if (!ValidarCampos())
                    return;

                string logo = txtLogo.Text.Trim();
                int cantidad = (int)nudCantidad.Value;
                string observaciones = txtObservaciones.Text.Trim();
                bool activo = chkActivo.Checked;

                if (isEditMode && idEditando > 0)
                {
                    // UPDATE
                    string query = @"
                        UPDATE inventario_cajones_vacios_picolargo
                        SET logo = @logo,
                            cantidad = @cantidad,
                            observaciones = @observaciones,
                            activo = @activo,
                            actualizado_por = @actualizado_por,
                            fecha_actualizacion = NOW()
                        WHERE id_cajon_vacio = @id";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo },
                        new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad },
                        new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones },
                        new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = activo },
                        new NpgsqlParameter("@actualizado_por", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                        new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEditando }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        MetroMessageBox.Show(this, "✅ Registro actualizado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarDatos();
                        LimpiarCampos();
                        HabilitarCampos(false);
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo actualizar el registro.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // INSERT
                    string query = @"
                        INSERT INTO inventario_cajones_vacios_picolargo (
                            logo, cantidad, observaciones, activo, created_by
                        ) VALUES (
                            @logo, @cantidad, @observaciones, @activo, @created_by
                        )";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo },
                        new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad },
                        new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones },
                        new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = activo },
                        new NpgsqlParameter("@created_by", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        CargarDatos();
                        LimpiarCampos();
                        HabilitarCampos(false);
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo crear el registro.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MetroMessageBox.Show(this,
                    "❌ Ya existe un registro con este logo.\n\n" +
                    "Cada logo debe ser único.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // CRUD - ELIMINAR
        // ================================================================

        private void Eliminar()
        {
            try
            {
                if (idEditando <= 0)
                {
                    MetroMessageBox.Show(this, "Seleccione un registro para eliminar.",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MetroMessageBox.Show(this,
                    $"¿Está seguro de eliminar este registro?\n\n" +
                    $"📌 Logo: {txtLogo.Text}\n" +
                    $"📊 Cantidad: {nudCantidad.Value}\n\n" +
                    "Esta acción no se puede deshacer.",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;

                string query = "DELETE FROM inventario_cajones_vacios_picolargo WHERE id_cajon_vacio = @id";
                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEditando }
                };

                int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                if (filasAfectadas > 0)
                {
                    MetroMessageBox.Show(this, "✅ Registro eliminado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                    LimpiarCampos();
                    HabilitarCampos(false);
                }
                else
                {
                    MetroMessageBox.Show(this, "No se pudo eliminar el registro.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // CRUD - CARGAR REGISTRO PARA EDICIÓN
        // ================================================================

        private void CargarRegistroEnCampos()
        {
            try
            {
                if (gridCajonesVacios.SelectedRows.Count == 0)
                    return;

                DataGridViewRow row = gridCajonesVacios.SelectedRows[0];
                if (row.DataBoundItem == null)
                    return;

                DataRowView drv = (DataRowView)row.DataBoundItem;

                idEditando = Convert.ToInt32(drv["id_cajon_vacio"]);
                txtLogo.Text = drv["logo"].ToString();
                nudCantidad.Value = Convert.ToInt32(drv["cantidad"]);
                txtObservaciones.Text = drv["observaciones"]?.ToString() ?? "";
                chkActivo.Checked = Convert.ToBoolean(drv["activo"]);

                isEditMode = true;
                HabilitarCampos(true);
                btnGuardar.Text = "💾 Actualizar";
                btnNuevo.Text = "📋 Nuevo";
                btnEliminar.Enabled = true;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar el registro: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // VALIDACIONES
        // ================================================================

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtLogo.Text))
            {
                MetroMessageBox.Show(this, "El logo es obligatorio.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLogo.Focus();
                return false;
            }

            if (nudCantidad.Value < 0)
            {
                MetroMessageBox.Show(this, "La cantidad no puede ser negativa.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudCantidad.Focus();
                return false;
            }

            return true;
        }

        // ================================================================
        // LIMPIAR CAMPOS
        // ================================================================

        private void LimpiarCampos()
        {
            txtLogo.Clear();
            nudCantidad.Value = 0;
            txtObservaciones.Clear();
            chkActivo.Checked = true;

            idEditando = 0;
            isEditMode = false;
            btnGuardar.Text = "💾 Guardar";
            btnNuevo.Text = "📋 Nuevo";
            btnEliminar.Enabled = false;

            gridCajonesVacios.ClearSelection();
        }

        private void HabilitarCampos(bool enabled)
        {
            txtLogo.Enabled = enabled;
            nudCantidad.Enabled = enabled;
            txtObservaciones.Enabled = enabled;
            chkActivo.Enabled = enabled;
            btnGuardar.Enabled = enabled;
            btnCancelar.Enabled = enabled;
        }

        // ================================================================
        // FILTRAR DATOS
        // ================================================================

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filtro))
            {
                CargarDatos();
                return;
            }

            if (dtCajonesVacios != null)
            {
                DataView dv = dtCajonesVacios.DefaultView;
                dv.RowFilter = $"logo LIKE '%{filtro}%' OR observaciones LIKE '%{filtro}%'";
                gridCajonesVacios.DataSource = dv;
                lblTotalRegistros.Text = $"Total: {dv.Count} registros (filtrado)";
            }
        }

        // ================================================================
        // EXPORTAR A EXCEL
        // ================================================================

        private void ExportarExcel()
        {
            if (gridCajonesVacios.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay datos para exportar.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = "Exportar Cajones Vacíos Picolargo";
                saveFileDialog.FileName = $"CajonesVaciosPicolargo_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("CajonesVaciosPicolargo");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Cajones Vacíos");

                        // Título
                        worksheet.Cells["A1"].Value = "📦 CAJONES VACÍOS - PICOLARGO";
                        worksheet.Cells["A1:G1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 16;
                        worksheet.Cells["A1"].Style.Font.Bold = true;

                        // Subtítulo
                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                        worksheet.Cells["A2:G2"].Merge = true;

                        // Encabezados
                        string[] headers = { "Logo", "Cantidad", "Total de Cajones", "Última Actualización", "Observaciones", "Activo", "Fecha Creación" };
                        string[] properties = { "logo", "cantidad", "total_cajones", "fecha_actualizacion_str", "observaciones", "activo", "fecha_creacion_str" };

                        int rowHeader = 4;
                        for (int i = 0; i < headers.Length; i++)
                        {
                            var cell = worksheet.Cells[rowHeader, i + 1];
                            cell.Value = headers[i];
                            cell.Style.Font.Bold = true;
                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            cell.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        // Datos
                        int rowData = rowHeader + 1;
                        DataTable dt = (DataTable)gridCajonesVacios.DataSource;

                        if (dt != null)
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                for (int i = 0; i < properties.Length; i++)
                                {
                                    var cell = worksheet.Cells[rowData, i + 1];
                                    object value = row[properties[i]];

                                    if (value != null && value != DBNull.Value)
                                    {
                                        if (value is int || value is decimal)
                                            cell.Value = value;
                                        else if (value is bool)
                                            cell.Value = (bool)value ? "Sí" : "No";
                                        else
                                            cell.Value = value.ToString();
                                    }
                                    cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                }
                                rowData++;
                            }
                        }

                        worksheet.Cells.AutoFitColumns();
                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroMessageBox.Show(this, "✅ Datos exportados correctamente a Excel.",
                        "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // EVENTOS DE BOTONES
        // ================================================================

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            HabilitarCampos(true);
            txtLogo.Focus();
            btnEliminar.Enabled = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (gridCajonesVacios.SelectedRows.Count > 0)
            {
                CargarRegistroEnCampos();
                txtLogo.Focus();
            }
            else
            {
                MetroMessageBox.Show(this, "Seleccione un registro para editar.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Eliminar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            HabilitarCampos(false);
            btnEliminar.Enabled = false;
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            ExportarExcel();
        }

        // ================================================================
        // EVENTOS DE GRID
        // ================================================================

        private void gridCajonesVacios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                gridCajonesVacios.Rows[e.RowIndex].Selected = true;
                btnEditar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }

        private void gridCajonesVacios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                gridCajonesVacios.Rows[e.RowIndex].Selected = true;
                CargarRegistroEnCampos();
            }
        }

        // ================================================================
        // VALIDACIONES DE TECLADO - SOLO NÚMEROS
        // ================================================================

        private void nudCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btn_movimientos_Click(object sender, EventArgs e)
        {

        }
    }
}