using Almacen.Helpers;
using MetroFramework;
using MetroFramework.Controls;
using MetroFramework.Forms;
using Npgsql;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Almacen
{
    public partial class CostosOPForm : MetroForm
    {
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private bool isEditMode = false;
        private int idCostoEdit = 0;
        private ToolTip toolTip = new ToolTip();
        public CostosOPForm(int idUsuario, string nombreUsuario, string connectionStringVar)
        {
            InitializeComponent();
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connectionStringVar;

            ConfigurarToolTips();
            CargarHistorialCostos();
            LimpiarFormulario();
        }
        private void ConfigurarToolTips()
        {
            toolTip.SetToolTip(btnNuevo, "Registrar nuevo costo para una OP");
            toolTip.SetToolTip(btnGuardar, "Guardar costo");
            toolTip.SetToolTip(btnEliminar, "Eliminar costo (solo si no está vigente)");
            toolTip.SetToolTip(btnCancelar, "Cancelar operación");
            //toolTip.SetToolTip(btnActualizar, "Actualizar lista de costos");
            //toolTip.SetToolTip(btnBuscarOP, "Buscar OP");
            toolTip.SetToolTip(btnFiltrar, "Filtrar por OP y/o rango de fechas");
            toolTip.SetToolTip(btnLimpiarFiltros, "Limpiar todos los filtros");
            toolTip.SetToolTip(btnExportarExcel, "Exportar a Excel con el diseño actual");
        }

        // ==================== CARGAR DATOS ====================
        private void CargarHistorialCostos(string opFiltro = "", DateTime? fechaDesde = null, DateTime? fechaHasta = null)
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                string query = @"
            SELECT 
                id_costo_op,
                op,
                precio_por_kg,
                fecha_inicio,
                fecha_fin,
                activo,
                creado_por,
                created_at,
                observaciones,
                -- ✅ OBTENER NOMBRE DESDE BASE DE DATOS EMPLEADOS
                (SELECT ""Usuario""
                 FROM dblink('host=localhost dbname=Empleados port=5433 user=postgres password=Picolargo789',
                            'SELECT ""ID_User"", ""Usuario"", ""No_Empleado"" FROM public.""Usuarios""')
                 AS empleados(""ID_User"" integer, ""Usuario"" text, ""No_Empleado"" text)
                 WHERE empleados.""ID_User"" = c.creado_por) as creado_por_nombre,
                CASE 
                    WHEN fecha_fin IS NULL AND activo = TRUE THEN '✅ VIGENTE'
                    WHEN fecha_fin IS NULL AND activo = FALSE THEN '⏳ FINALIZADO'
                    WHEN fecha_fin IS NOT NULL THEN '📅 HISTÓRICO'
                    ELSE '📅 HISTÓRICO'
                END as estado,
                CASE 
                    WHEN fecha_fin IS NULL AND activo = TRUE THEN 1
                    WHEN fecha_fin IS NULL AND activo = FALSE THEN 2
                    ELSE 3
                END as orden
            FROM cat_costos_op c
            WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(opFiltro))
                {
                    query += $" AND c.op ILIKE '%{opFiltro}%'";
                }

                if (fechaDesde.HasValue)
                {
                    query += $" AND c.fecha_inicio >= '{fechaDesde.Value:yyyy-MM-dd}'";
                }

                if (fechaHasta.HasValue)
                {
                    query += $" AND c.fecha_inicio <= '{fechaHasta.Value:yyyy-MM-dd}'";
                }

                query += @"
                            ORDER BY orden, c.fecha_inicio DESC";

                dbHelper.LoadDataIntoDataGridView(query, gridCostos);

                ConfigurarColumnasGrid();
                AplicarColoresGrid();

                gridCostos.ClearSelection();

                int total = gridCostos.Rows.Count;
                int vigentes = 0;
                foreach (DataGridViewRow row in gridCostos.Rows)
                {
                    if (row.Cells["estado"].Value?.ToString()?.Contains("VIGENTE") == true)
                        vigentes++;
                }

                string filtroInfo = "";
                if (!string.IsNullOrWhiteSpace(opFiltro))
                    filtroInfo = $" | OP: {opFiltro}";
                if (fechaDesde.HasValue && fechaHasta.HasValue)
                    filtroInfo += $" | Fechas: {fechaDesde.Value:dd/MM/yyyy} - {fechaHasta.Value:dd/MM/yyyy}";

                lblTitulo.Text = $"💰 GESTIÓN DE COSTOS POR OP ({total} registros - {vigentes} vigentes){filtroInfo}";
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar costos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //private void CargarHistorialCostos(string opFiltro = "", DateTime? fechaDesde = null, DateTime? fechaHasta = null)
        //{
        //    try
        //    {
        //        DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

        //        string query = @"
        //            SELECT 
        //                id_costo_op,
        //                op,
        //                precio_por_kg,
        //                fecha_inicio,
        //                fecha_fin,
        //                activo,
        //                creado_por,
        //                created_at,
        //                observaciones,
        //                (SELECT nombre || ' ' || apellidos FROM usuarios WHERE id_usuario = c.creado_por) as creado_por_nombre,
        //                CASE 
        //                    WHEN fecha_fin IS NULL AND activo = TRUE THEN '✅ VIGENTE'
        //                    WHEN fecha_fin IS NULL AND activo = FALSE THEN '⏳ FINALIZADO'
        //                    WHEN fecha_fin IS NOT NULL THEN '📅 HISTÓRICO'
        //                    ELSE '📅 HISTÓRICO'
        //                END as estado,
        //                CASE 
        //                    WHEN fecha_fin IS NULL AND activo = TRUE THEN 1
        //                    WHEN fecha_fin IS NULL AND activo = FALSE THEN 2
        //                    ELSE 3
        //                END as orden
        //            FROM cat_costos_op c
        //            WHERE 1=1";

        //        if (!string.IsNullOrWhiteSpace(opFiltro))
        //        {
        //            query += $" AND c.op ILIKE '%{opFiltro}%'";
        //        }

        //        if (fechaDesde.HasValue)
        //        {
        //            query += $" AND c.fecha_inicio >= '{fechaDesde.Value:yyyy-MM-dd}'";
        //        }

        //        if (fechaHasta.HasValue)
        //        {
        //            query += $" AND c.fecha_inicio <= '{fechaHasta.Value:yyyy-MM-dd}'";
        //        }

        //        query += @"
        //            ORDER BY orden, c.fecha_inicio DESC";

        //        dbHelper.LoadDataIntoDataGridView(query, gridCostos);

        //        ConfigurarColumnasGrid();
        //        AplicarColoresGrid();

        //        gridCostos.ClearSelection();

        //        int total = gridCostos.Rows.Count;
        //        int vigentes = 0;
        //        foreach (DataGridViewRow row in gridCostos.Rows)
        //        {
        //            if (row.Cells["estado"].Value?.ToString()?.Contains("VIGENTE") == true)
        //                vigentes++;
        //        }

        //        string filtroInfo = "";
        //        if (!string.IsNullOrWhiteSpace(opFiltro))
        //            filtroInfo = $" | OP: {opFiltro}";
        //        if (fechaDesde.HasValue && fechaHasta.HasValue)
        //            filtroInfo += $" | Fechas: {fechaDesde.Value:dd/MM/yyyy} - {fechaHasta.Value:dd/MM/yyyy}";

        //        lblTitulo.Text = $"💰 GESTIÓN DE COSTOS POR OP ({total} registros - {vigentes} vigentes){filtroInfo}";
        //    }
        //    catch (Exception ex)
        //    {
        //        MetroMessageBox.Show(this, $"Error al cargar costos: {ex.Message}", "Error",
        //            MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        private void ConfigurarColumnasGrid()
        {
            if (gridCostos.Columns.Contains("id_costo_op"))
                gridCostos.Columns["id_costo_op"].Visible = false;

            if (gridCostos.Columns.Contains("op"))
            {
                gridCostos.Columns["op"].HeaderText = "OP";
            }

            if (gridCostos.Columns.Contains("precio_por_kg"))
            {
                gridCostos.Columns["precio_por_kg"].HeaderText = "Costo/Kg";
                gridCostos.Columns["precio_por_kg"].DefaultCellStyle.Format = "N2";
                gridCostos.Columns["precio_por_kg"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (gridCostos.Columns.Contains("fecha_inicio"))
            {
                gridCostos.Columns["fecha_inicio"].HeaderText = "Fecha Inicio";
                gridCostos.Columns["fecha_inicio"].DefaultCellStyle.Format = "dd/MM/yyyy";
                gridCostos.Columns["fecha_inicio"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (gridCostos.Columns.Contains("fecha_fin"))
            {
                gridCostos.Columns["fecha_fin"].HeaderText = "Fecha Fin";
                gridCostos.Columns["fecha_fin"].DefaultCellStyle.Format = "dd/MM/yyyy";
                gridCostos.Columns["fecha_fin"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (gridCostos.Columns.Contains("estado"))
            {
                gridCostos.Columns["estado"].HeaderText = "Estado";
                gridCostos.Columns["estado"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (gridCostos.Columns.Contains("creado_por_nombre"))
            {
                gridCostos.Columns["creado_por_nombre"].HeaderText = "Registrado por";
            }

            if (gridCostos.Columns.Contains("observaciones"))
            {
                gridCostos.Columns["observaciones"].HeaderText = "Observaciones";
            }

            if (gridCostos.Columns.Contains("creado_por"))
                gridCostos.Columns["creado_por"].Visible = false;

            if (gridCostos.Columns.Contains("created_at"))
                gridCostos.Columns["created_at"].Visible = false;

            if (gridCostos.Columns.Contains("activo"))
                gridCostos.Columns["activo"].Visible = false;

            if (gridCostos.Columns.Contains("orden"))
                gridCostos.Columns["orden"].Visible = false;
        }

        private void AplicarColoresGrid()
        {
            foreach (DataGridViewRow row in gridCostos.Rows)
            {
                string estado = row.Cells["estado"].Value?.ToString() ?? "";

                if (estado.Contains("VIGENTE"))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(198, 239, 206);
                    row.DefaultCellStyle.Font = new Font(gridCostos.Font, FontStyle.Bold);
                }
                else if (estado.Contains("FINALIZADO"))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 156);
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.WhiteSmoke;
                }
            }
        }

        // ==================== COSTO VIGENTE ====================
        private void MostrarCostoVigente(string op)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(op))
                {
                    //pnlInfoCosto.Visible = false;
                    lblCostoVigente.Text = string.Empty;
                    return;
                }

                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                string query = @"
                    SELECT op, precio_por_kg, fecha_inicio
                    FROM cat_costos_op
                    WHERE op ILIKE @op
                    AND activo = TRUE
                    AND fecha_fin IS NULL
                    ORDER BY fecha_inicio DESC
                    LIMIT 1";

                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = op }
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(query, parameters);

                if (dt != null && dt.Rows.Count > 0)
                {
                    string opMostrar = dt.Rows[0]["op"].ToString();
                    decimal precio = Convert.ToDecimal(dt.Rows[0]["precio_por_kg"]);
                    DateTime fechaInicio = Convert.ToDateTime(dt.Rows[0]["fecha_inicio"]);

                    lblCostoVigente.Text = $"✅ COSTO VIGENTE: {opMostrar} → ${precio:F2}/kg (desde {fechaInicio:dd/MM/yyyy})";
                    //pnlInfoCosto.Visible = true;
                    //pnlInfoCosto.BackColor = Color.FromArgb(198, 239, 206);
                }
                else
                {
                    lblCostoVigente.Text = $"⚠️ No hay costo vigente registrado para {op}";
                    //pnlInfoCosto.Visible = true;
                    //pnlInfoCosto.BackColor = Color.FromArgb(255, 235, 156);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al mostrar costo vigente: {ex.Message}");
                //pnlInfoCosto.Visible = false;
                lblCostoVigente.Text = string.Empty;
            }
        }

        // ==================== SELECCIÓN EN GRID ====================
        private void gridCostos_SelectionChanged(object sender, EventArgs e)
        {
            if (gridCostos.SelectedRows.Count > 0)
            {
                DataGridViewRow row = gridCostos.SelectedRows[0];

                idCostoEdit = Convert.ToInt32(row.Cells["id_costo_op"].Value);
                txtOP.Text = row.Cells["op"].Value?.ToString();
                txtCosto.Text = row.Cells["precio_por_kg"].Value?.ToString();
                dtpFechaInicio.Value = Convert.ToDateTime(row.Cells["fecha_inicio"].Value);
                txtObservaciones.Text = row.Cells["observaciones"].Value?.ToString();

                string estado = row.Cells["estado"].Value?.ToString() ?? "";
                bool activo = Convert.ToBoolean(row.Cells["activo"].Value);

                isEditMode = true;

                if (estado.Contains("VIGENTE"))
                {
                    lblInfo.Text = $"⚠️ Este costo está VIGENTE.{Environment.NewLine}No se puede eliminar. Solo se puede cerrar registrando uno nuevo.";
                    lblInfo.Visible = true;
                    lblInfo.ForeColor = Color.OrangeRed;
                    btnEliminar.Enabled = false;
                    txtOP.Enabled = false;
                    txtCosto.Enabled = false;
                    dtpFechaInicio.Enabled = false;
                    //btnBuscarOP.Enabled = false;
                    btnGuardar.Enabled = false;
                }
                else
                {
                    lblInfo.Visible = false;
                    btnEliminar.Enabled = true;
                    txtOP.Enabled = false;
                    txtCosto.Enabled = true;
                    dtpFechaInicio.Enabled = true;
                    //btnBuscarOP.Enabled = false;
                    btnGuardar.Enabled = true;
                }

                lblTitulo.Text = $"✏️ EDITANDO COSTO: {txtOP.Text} - ${txtCosto.Text}/kg";
            }
        }

        // ==================== LIMPIAR FORMULARIO ====================
        private void LimpiarFormulario()
        {
            txtOP.Clear();
            txtCosto.Clear();
            dtpFechaInicio.Value = DateTime.Now;
            txtObservaciones.Clear();
            lblInfo.Visible = false;
            isEditMode = false;
            idCostoEdit = 0;
            lblTitulo.Text = "💰 GESTIÓN DE COSTOS POR OP";
            btnEliminar.Enabled = true;
            txtOP.Enabled = true;
            txtCosto.Enabled = true;
            dtpFechaInicio.Enabled = true;
            //btnBuscarOP.Enabled = true;
            btnGuardar.Enabled = true;
            gridCostos.ClearSelection();
            txtOP.Focus();
        }

        // ==================== FILTROS ====================
        private void cmbTipoFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            string seleccion = cmbTipoFiltro.SelectedItem?.ToString() ?? "Todos los registros";

            switch (seleccion)
            {
                case "Todos los registros":
                    txtFiltroOP.Enabled = false;
                    dtpFechaDesde.Enabled = false;
                    dtpFechaHasta.Enabled = false;
                    txtFiltroOP.Clear();
                    break;

                case "Por OP":
                    txtFiltroOP.Enabled = true;
                    dtpFechaDesde.Enabled = false;
                    dtpFechaHasta.Enabled = false;
                    txtFiltroOP.Focus();
                    break;

                case "Por rango de fechas":
                    txtFiltroOP.Enabled = false;
                    dtpFechaDesde.Enabled = true;
                    dtpFechaHasta.Enabled = true;
                    dtpFechaDesde.Focus();
                    break;

                case "Por OP y rango de fechas":
                    txtFiltroOP.Enabled = true;
                    dtpFechaDesde.Enabled = true;
                    dtpFechaHasta.Enabled = true;
                    txtFiltroOP.Focus();
                    break;
            }
        }

        // ==================== MÉTODO PARA OBTENER COSTO VIGENTE ====================
        public static decimal ObtenerCostoVigente(string connectionString, string op, DateTime fecha)
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                string sql = "SELECT public.obtener_costo_op(@op, @fecha) as costo";

                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = op },
                    new NpgsqlParameter("@fecha", NpgsqlTypes.NpgsqlDbType.Date) { Value = fecha }
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(sql, parameters);

                if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["costo"] != DBNull.Value)
                {
                    return Convert.ToDecimal(dt.Rows[0]["costo"]);
                }
                return 0;
            }
            catch
            {
                return 0;
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            txtOP.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOP.Text))
            {
                MetroMessageBox.Show(this, "La OP es obligatoria.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOP.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCosto.Text))
            {
                MetroMessageBox.Show(this, "El costo por kg es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCosto.Focus();
                return;
            }

            if (!decimal.TryParse(txtCosto.Text, out decimal costo) || costo <= 0)
            {
                MetroMessageBox.Show(this, "Ingrese un costo válido mayor a 0.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCosto.Focus();
                txtCosto.SelectAll();
                return;
            }

            string op = txtOP.Text.Trim().ToUpper();
            DateTime fechaInicio = dtpFechaInicio.Value.Date;

            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                string sql = "SELECT public.registrar_costo_op(@p_op, @p_precio, @p_fecha_inicio, @p_id_usuario, @p_observaciones)";

                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
        new NpgsqlParameter("@p_op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = op },
        new NpgsqlParameter("@p_precio", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = costo },
        new NpgsqlParameter("@p_fecha_inicio", NpgsqlTypes.NpgsqlDbType.Date) { Value = fechaInicio },
        new NpgsqlParameter("@p_id_usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
        new NpgsqlParameter("@p_observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = txtObservaciones.Text.Trim() }
                };

                string errorMessage;
                DataTable resultado = dbHelper.ExecuteSelectQueryWithUserFriendlyError(sql, out errorMessage, parameters);

                if (resultado != null && resultado.Rows.Count > 0)
                {
                    string mensaje = resultado.Rows[0][0].ToString();

                    if (mensaje.StartsWith("Costo registrado"))
                    {
                        MetroMessageBox.Show(this, $"✅ {mensaje}", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarHistorialCostos();
                        LimpiarFormulario();
                        MostrarCostoVigente(op);
                    }
                    else
                    {
                        MetroMessageBox.Show(this, mensaje, "Información",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (!string.IsNullOrEmpty(errorMessage))
                {
                    MetroMessageBox.Show(this, $"Error al registrar: {errorMessage}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (!isEditMode || idCostoEdit == 0)
            {
                MetroMessageBox.Show(this, "Seleccione un costo para eliminar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                string queryCheck = @"
        SELECT activo, fecha_fin 
        FROM cat_costos_op 
        WHERE id_costo_op = @id_costo";

                NpgsqlParameter[] paramCheck = new NpgsqlParameter[]
                {
        new NpgsqlParameter("@id_costo", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idCostoEdit }
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(queryCheck, paramCheck);

                if (dt != null && dt.Rows.Count > 0)
                {
                    bool activo = Convert.ToBoolean(dt.Rows[0]["activo"]);
                    object fechaFin = dt.Rows[0]["fecha_fin"];

                    if (activo && fechaFin == DBNull.Value)
                    {
                        MetroMessageBox.Show(this,
                            "⚠️ Este costo está VIGENTE y no se puede eliminar.\n\n" +
                            "Para cerrarlo, registre un nuevo costo con fecha de inicio posterior.",
                            "Costo Vigente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                DialogResult result = MetroMessageBox.Show(this,
                    $"¿Está seguro de eliminar el costo?\n\n" +
                    $"📌 OP: {txtOP.Text}\n" +
                    $"📌 Costo: ${txtCosto.Text}/kg\n" +
                    $"📌 Fecha Inicio: {dtpFechaInicio.Value:dd/MM/yyyy}\n\n" +
                    $"Esta acción es irreversible.",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    string queryDelete = "DELETE FROM cat_costos_op WHERE id_costo_op = @id_costo";
                    NpgsqlParameter[] paramDelete = new NpgsqlParameter[]
                    {
            new NpgsqlParameter("@id_costo", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idCostoEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(queryDelete, paramDelete);

                    if (filasAfectadas > 0)
                    {
                        MetroMessageBox.Show(this, "✅ Costo eliminado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarHistorialCostos();
                        LimpiarFormulario();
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
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (gridCostos.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay datos para exportar.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = "Exportar Costos por OP";
                saveFileDialog.FileName = $"Costos_OP_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("CostosOP");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Costos OP");

                        // ========== TÍTULO ==========
                        worksheet.Cells["A1"].Value = "💰 REPORTE DE COSTOS POR OP";
                        worksheet.Cells["A1:H1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 18;
                        worksheet.Cells["A1"].Style.Font.Bold = true;
                        worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                        worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Row(1).Height = 35;

                        // ========== SUBTÍTULO CON FILTROS ==========
                        string filtros = "Todos los registros";
                        if (!string.IsNullOrWhiteSpace(txtFiltroOP.Text))
                            filtros = $"OP: {txtFiltroOP.Text}";
                        if (dtpFechaDesde.Value != DateTime.Now.AddYears(-1) || dtpFechaHasta.Value != DateTime.Now)
                            filtros += $" | Fechas: {dtpFechaDesde.Value:dd/MM/yyyy} - {dtpFechaHasta.Value:dd/MM/yyyy}";

                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Filtros aplicados: {filtros}";
                        worksheet.Cells["A2:H2"].Merge = true;
                        worksheet.Cells["A2"].Style.Font.Size = 10;
                        worksheet.Cells["A2"].Style.Font.Italic = true;
                        worksheet.Row(2).Height = 20;

                        // ========== ENCABEZADOS ==========
                        int rowHeader = 4;
                        string[] headers = { "OP", "Costo por Kg", "Fecha Inicio", "Fecha Fin", "Estado", "Registrado por", "Observaciones" };
                        string[] columns = { "op", "precio_por_kg", "fecha_inicio", "fecha_fin", "estado", "creado_por_nombre", "observaciones" };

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
                        int totalVigentes = 0;
                        decimal sumatoriaCostos = 0;

                        foreach (DataGridViewRow row in gridCostos.Rows)
                        {
                            if (row.IsNewRow) continue;

                            string estado = row.Cells["estado"].Value?.ToString() ?? "";
                            bool esVigente = estado.Contains("VIGENTE");

                            for (int i = 0; i < columns.Length; i++)
                            {
                                var cell = worksheet.Cells[rowData, i + 1];
                                string valor = row.Cells[columns[i]].Value?.ToString() ?? "";
                                cell.Value = valor;

                                if (i == 1) // Costo
                                {
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                    cell.Style.Numberformat.Format = "#,##0.00";
                                }
                                else if (i == 2 || i == 3) // Fechas
                                {
                                    if (DateTime.TryParse(valor, out DateTime fecha))
                                    {
                                        cell.Value = fecha;
                                        cell.Style.Numberformat.Format = "dd/MM/yyyy";
                                    }
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                }
                                else
                                {
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                                }

                                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                if (i == 4) // Columna Estado
                                {
                                    if (estado.Contains("VIGENTE"))
                                    {
                                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(198, 239, 206));
                                        cell.Style.Font.Bold = true;
                                    }
                                    else if (estado.Contains("FINALIZADO"))
                                    {
                                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 235, 156));
                                    }
                                }
                            }

                            if (esVigente) totalVigentes++;
                            totalRegistros++;
                            if (decimal.TryParse(row.Cells["precio_por_kg"].Value?.ToString(), out decimal costo))
                                sumatoriaCostos += costo;

                            rowData++;
                        }

                        // ========== PIE DE PÁGINA CON RESUMEN ==========
                        int rowFooter = rowData + 2;
                        worksheet.Cells[$"A{rowFooter}"].Value = "📊 RESUMEN";
                        worksheet.Cells[$"A{rowFooter}:H{rowFooter}"].Merge = true;
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Size = 12;

                        rowFooter++;
                        worksheet.Cells[$"A{rowFooter}"].Value = $"Total de registros: {totalRegistros}";
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"B{rowFooter}"].Value = $"Costos vigentes: {totalVigentes}";
                        worksheet.Cells[$"B{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"C{rowFooter}"].Value = $"Promedio de costos: ${(totalRegistros > 0 ? (sumatoriaCostos / totalRegistros) : 0):F2}/kg";
                        worksheet.Cells[$"C{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"D{rowFooter}"].Value = $"Generado por: {nombreUsuarioActual}";
                        worksheet.Cells[$"D{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells.AutoFitColumns();
                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroMessageBox.Show(this,
                        $"✅ Costos exportados correctamente a Excel.",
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

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            cmbTipoFiltro.SelectedIndex = 0;
            txtFiltroOP.Clear();
            dtpFechaDesde.Value = DateTime.Now.AddYears(-1);
            dtpFechaHasta.Value = DateTime.Now;

            txtFiltroOP.Enabled = false;
            dtpFechaDesde.Enabled = false;
            dtpFechaHasta.Enabled = false;

            CargarHistorialCostos();
            MostrarCostoVigente("");
            lblTitulo.Text = "💰 GESTIÓN DE COSTOS POR OP";
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            string seleccion = cmbTipoFiltro.SelectedItem?.ToString() ?? "Todos los registros";
            string opFiltro = "";
            DateTime? fechaDesde = null;
            DateTime? fechaHasta = null;

            switch (seleccion)
            {
                case "Todos los registros":
                    break;

                case "Por OP":
                    opFiltro = txtFiltroOP.Text.Trim();
                    if (string.IsNullOrWhiteSpace(opFiltro))
                    {
                        MetroMessageBox.Show(this, "Ingrese una OP para filtrar.", "Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtFiltroOP.Focus();
                        return;
                    }
                    break;

                case "Por rango de fechas":
                    fechaDesde = dtpFechaDesde.Value;
                    fechaHasta = dtpFechaHasta.Value;
                    if (fechaDesde > fechaHasta)
                    {
                        MetroMessageBox.Show(this, "La fecha 'Desde' no puede ser mayor que 'Hasta'.", "Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dtpFechaDesde.Focus();
                        return;
                    }
                    break;

                case "Por OP y rango de fechas":
                    opFiltro = txtFiltroOP.Text.Trim();
                    if (string.IsNullOrWhiteSpace(opFiltro))
                    {
                        MetroMessageBox.Show(this, "Ingrese una OP para filtrar.", "Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtFiltroOP.Focus();
                        return;
                    }

                    fechaDesde = dtpFechaDesde.Value;
                    fechaHasta = dtpFechaHasta.Value;
                    if (fechaDesde > fechaHasta)
                    {
                        MetroMessageBox.Show(this, "La fecha 'Desde' no puede ser mayor que 'Hasta'.", "Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dtpFechaDesde.Focus();
                        return;
                    }
                    break;
            }

            CargarHistorialCostos(opFiltro, fechaDesde, fechaHasta);
            MostrarCostoVigente(opFiltro);
        }

        private void CostosOPForm_Shown(object sender, EventArgs e)
        {
            this.BringToFront();
        }

        private void txtCosto_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ✅ Permitir solo números, punto decimal y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Bloquea el carácter
            }

            // ✅ Evitar múltiples puntos decimales
            if (e.KeyChar == '.' && (sender as MetroTextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }
    }
}
