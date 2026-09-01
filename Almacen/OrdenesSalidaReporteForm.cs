using MetroFramework;
using MetroFramework.Forms;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Almacen
{
    public partial class OrdenesSalidaReporteForm : MetroForm
    {
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private DataTable dtTemporadas;
        private DataTable dtOrdenes;

        public OrdenesSalidaReporteForm(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            ConfigurarGrid();
            CargarTemporadas();
            CargarTiposSalida();
        }

        private void OrdenesSalidaReporteForm_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Now.AddMonths(-1);
            dtpHasta.Value = DateTime.Now;
            SeleccionarTemporadaActiva();
            CargarOrdenesSalida();
        }

        // ================================================================
        // 📅 CARGA DE TEMPORADAS
        // ================================================================

        private void CargarTemporadas()
        {
            try
            {
                string query = @"
                    SELECT 
                        id_temporada,
                        nombre,
                        fecha_inicio,
                        fecha_fin,
                        activo,
                        CASE 
                            WHEN activo = true THEN '✅ ' || nombre || ' (Activa)'
                            ELSE nombre
                        END AS nombre_display
                    FROM cat_temporadas
                    ORDER BY fecha_inicio DESC";

                dtTemporadas = dbHelper.ExecuteSelectQuery(query);

                if (dtTemporadas != null && dtTemporadas.Rows.Count > 0)
                {
                    cbbTemporadas.DataSource = dtTemporadas;
                    cbbTemporadas.DisplayMember = "nombre_display";
                    cbbTemporadas.ValueMember = "id_temporada";
                    cbbTemporadas.SelectedIndex = -1;
                }
                else
                {
                    cbbTemporadas.DataSource = null;
                    cbbTemporadas.Items.Clear();
                    cbbTemporadas.Items.Add("📭 Sin temporadas registradas");
                    cbbTemporadas.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar temporadas: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeleccionarTemporadaActiva()
        {
            try
            {
                if (dtTemporadas != null && dtTemporadas.Rows.Count > 0)
                {
                    foreach (DataRow row in dtTemporadas.Rows)
                    {
                        if (Convert.ToBoolean(row["activo"]))
                        {
                            cbbTemporadas.SelectedValue = Convert.ToInt32(row["id_temporada"]);
                            return;
                        }
                    }
                    cbbTemporadas.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al seleccionar temporada activa: {ex.Message}");
            }
        }

        private void CargarTiposSalida()
        {
            cbbTipoSalida.Items.Clear();
            cbbTipoSalida.Items.Add("TODAS");
            cbbTipoSalida.Items.Add("PRODUCCION");
            cbbTipoSalida.Items.Add("VENTAS");
            cbbTipoSalida.SelectedIndex = 0;
        }

        // ================================================================
        // 📊 CONFIGURACIÓN DEL GRID
        // ================================================================

        private void ConfigurarGrid()
        {
            gridOrdenesSalida.AutoGenerateColumns = false;
            gridOrdenesSalida.AllowUserToAddRows = false;
            gridOrdenesSalida.AllowUserToDeleteRows = false;
            gridOrdenesSalida.ReadOnly = true;
            gridOrdenesSalida.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridOrdenesSalida.MultiSelect = false;
            gridOrdenesSalida.RowHeadersVisible = false;
            gridOrdenesSalida.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridOrdenesSalida.ColumnHeadersHeight = 40;
        }

        // ================================================================
        // 📊 CARGA DE ÓRDENES DE SALIDA
        // ================================================================

        private void CargarOrdenesSalida(DateTime? fechaDesde = null, DateTime? fechaHasta = null,
                                         string tipoSalida = null)
        {
            try
            {
                // ✅ OBTENER LA TEMPORADA SELECCIONADA
                DateTime fechaInicioTemporada;
                DateTime fechaFinTemporada;

                if (cbbTemporadas.SelectedValue != null && cbbTemporadas.SelectedValue is int)
                {
                    int idTemporada = (int)cbbTemporadas.SelectedValue;

                    string queryFechas = @"
                        SELECT fecha_inicio, fecha_fin 
                        FROM cat_temporadas 
                        WHERE id_temporada = @id_temporada";

                    Npgsql.NpgsqlParameter[] parameters = new Npgsql.NpgsqlParameter[]
                    {
                        new Npgsql.NpgsqlParameter("@id_temporada", NpgsqlTypes.NpgsqlDbType.Integer)
                            { Value = idTemporada }
                    };

                    DataTable dtFechas = dbHelper.ExecuteSelectQuery(queryFechas, parameters);

                    if (dtFechas != null && dtFechas.Rows.Count > 0)
                    {
                        fechaInicioTemporada = Convert.ToDateTime(dtFechas.Rows[0]["fecha_inicio"]);
                        fechaFinTemporada = dtFechas.Rows[0]["fecha_fin"] != DBNull.Value
                            ? Convert.ToDateTime(dtFechas.Rows[0]["fecha_fin"])
                            : DateTime.Today;
                    }
                    else
                    {
                        fechaInicioTemporada = DateTime.Today.AddMonths(-12);
                        fechaFinTemporada = DateTime.Today;
                    }
                }
                else
                {
                    // Fallback: usar la función de temporada activa
                    string queryFechas = "SELECT * FROM public.get_fechas_temporada_activa()";
                    DataTable dtFechas = dbHelper.ExecuteSelectQuery(queryFechas);

                    if (dtFechas != null && dtFechas.Rows.Count > 0)
                    {
                        fechaInicioTemporada = Convert.ToDateTime(dtFechas.Rows[0]["fecha_inicio"]);
                        fechaFinTemporada = dtFechas.Rows[0]["fecha_fin"] != DBNull.Value
                            ? Convert.ToDateTime(dtFechas.Rows[0]["fecha_fin"])
                            : DateTime.Today;
                    }
                    else
                    {
                        fechaInicioTemporada = DateTime.Today.AddMonths(-12);
                        fechaFinTemporada = DateTime.Today;
                    }
                }

                string query = @"
                    SELECT 
                        id_orden_salida,
                        tipo_salida,
                        folio,
                        TO_CHAR(fecha_salida, 'DD/MM/YYYY HH24:MI') AS fecha_salida,
                        nombre_usuario,
                        entregado_a,
                        area_destino,
                        vendido_a,
                        total_cajones,
                        peso_bruto,
                        peso_tara_unidad,
                        peso_tara_total,
                        peso_neto,
                        observaciones,
                        TO_CHAR(fecha_salida, 'YYYY-MM-DD') AS fecha_orden
                    FROM v_ordenes_salida
                    WHERE fecha_salida >= @fecha_inicio AND fecha_salida <= @fecha_fin";

                // ✅ Agregar filtro por tipo de salida
                if (!string.IsNullOrEmpty(tipoSalida) && tipoSalida != "TODAS")
                {
                    query += " AND tipo_salida = @tipo_salida";
                }

                // ✅ Agregar filtros de fecha adicionales
                if (fechaDesde.HasValue)
                    query += " AND fecha_salida >= @fecha_desde";

                if (fechaHasta.HasValue)
                    query += " AND fecha_salida <= @fecha_hasta";

                query += " ORDER BY fecha_salida DESC, id_orden_salida DESC";

                // ✅ Construir parámetros
                var queryParams = new System.Collections.Generic.List<Npgsql.NpgsqlParameter>
                {
                    new Npgsql.NpgsqlParameter("@fecha_inicio", NpgsqlTypes.NpgsqlDbType.Date)
                        { Value = fechaInicioTemporada },
                    new Npgsql.NpgsqlParameter("@fecha_fin", NpgsqlTypes.NpgsqlDbType.Date)
                        { Value = fechaFinTemporada }
                };

                if (!string.IsNullOrEmpty(tipoSalida) && tipoSalida != "TODAS")
                {
                    queryParams.Add(new Npgsql.NpgsqlParameter("@tipo_salida", NpgsqlTypes.NpgsqlDbType.Varchar)
                    { Value = tipoSalida });
                }

                if (fechaDesde.HasValue)
                {
                    queryParams.Add(new Npgsql.NpgsqlParameter("@fecha_desde", NpgsqlTypes.NpgsqlDbType.Date)
                    { Value = fechaDesde.Value });
                }

                if (fechaHasta.HasValue)
                {
                    queryParams.Add(new Npgsql.NpgsqlParameter("@fecha_hasta", NpgsqlTypes.NpgsqlDbType.Date)
                    { Value = fechaHasta.Value });
                }

                dtOrdenes = dbHelper.ExecuteSelectQuery(query, queryParams.ToArray());

                // ✅ Configurar columnas primero
                ConfigurarColumnasGrid();

                if (dtOrdenes != null && dtOrdenes.Rows.Count > 0)
                {
                    gridOrdenesSalida.DataSource = dtOrdenes;
                    lblTotalRegistros.Text = $"Total: {dtOrdenes.Rows.Count} registros";
                }
                else
                {
                    gridOrdenesSalida.DataSource = null;
                    gridOrdenesSalida.Rows.Clear();
                    lblTotalRegistros.Text = "Total: 0 registros";
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar órdenes de salida: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // 🔧 CONFIGURAR COLUMNAS DEL GRID
        // ================================================================

        private void ConfigurarColumnasGrid()
        {
            try
            {
                gridOrdenesSalida.Columns.Clear();

                // Columna oculta (ID)
                DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
                colId.Name = "id_orden_salida";
                colId.HeaderText = "ID";
                colId.DataPropertyName = "id_orden_salida";
                colId.Visible = false;
                gridOrdenesSalida.Columns.Add(colId);

                // Columnas visibles
                var columns = new (string name, string header, int width, string property, bool numeric)[]
                {
                    ("tipo_salida", "Tipo", 90, "tipo_salida", false),
                    ("folio", "Folio", 80, "folio", false),
                    ("fecha_salida", "Fecha/Hora", 130, "fecha_salida", false),
                    ("nombre_usuario", "Usuario", 120, "nombre_usuario", false),
                    ("entregado_a", "Entregado a", 150, "entregado_a", false),
                    ("area_destino", "Área", 120, "area_destino", false),
                    ("vendido_a", "Vendido a", 150, "vendido_a", false),
                    ("total_cajones", "Cajones", 80, "total_cajones", true),
                    ("peso_bruto", "Peso Bruto", 100, "peso_bruto", true),
                    ("peso_tara_unidad", "Tara Unit.", 90, "peso_tara_unidad", true),
                    ("peso_tara_total", "Tara Total", 100, "peso_tara_total", true),
                    ("peso_neto", "Peso Neto", 100, "peso_neto", true),
                    ("observaciones", "Observaciones", 200, "observaciones", false)
                };

                foreach (var col in columns)
                {
                    DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                    column.Name = col.name;
                    column.HeaderText = col.header;
                    column.DataPropertyName = col.property;
                    column.Width = col.width;
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    if (col.numeric)
                    {
                        column.DefaultCellStyle.Format = "N2";
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    // Si es tipo salida, centrar
                    if (col.name == "tipo_salida")
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    gridOrdenesSalida.Columns.Add(column);
                }

                gridOrdenesSalida.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configurando columnas: {ex.Message}");
            }
        }

        // ================================================================
        // 🎯 EVENTOS DE FILTROS
        // ================================================================

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            DateTime? fechaDesde = dtpDesde.Checked ? dtpDesde.Value : (DateTime?)null;
            DateTime? fechaHasta = dtpHasta.Checked ? dtpHasta.Value : (DateTime?)null;
            string tipoSalida = cbbTipoSalida.SelectedItem?.ToString();

            CargarOrdenesSalida(fechaDesde, fechaHasta, tipoSalida);
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            dtpDesde.Checked = false;
            dtpHasta.Checked = false;
            cbbTipoSalida.SelectedIndex = 0;
            CargarOrdenesSalida();
        }

        private void cbbTemporadas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbTemporadas.SelectedValue != null && cbbTemporadas.SelectedValue is int)
            {
                // Limpiar filtros de fecha al cambiar de temporada
                dtpDesde.Checked = false;
                dtpHasta.Checked = false;
                cbbTipoSalida.SelectedIndex = 0;
                CargarOrdenesSalida();
            }
        }

        // ================================================================
        // 📊 EXPORTAR A EXCEL
        // ================================================================

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridOrdenesSalida.Rows.Count == 0 || gridOrdenesSalida.DataSource == null)
                {
                    MetroMessageBox.Show(this, "No hay datos de órdenes de salida para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Verificar si es el DataTable vacío
                DataTable dt = gridOrdenesSalida.DataSource as DataTable;
                if (dt != null && dt.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this, "No hay datos de órdenes de salida para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Archivos de Excel|*.xlsx";
                    saveFileDialog.Title = "Exportar Órdenes de Salida";
                    saveFileDialog.FileName = $"Ordenes_Salida_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        // ✅ CONFIGURAR LICENCIA DE EPPlus
                        ExcelPackage.License.SetNonCommercialPersonal("OrdenesSalidaReporte");

                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Ordenes_Salida");

                            // ============================================================
                            // 📌 TÍTULO PRINCIPAL
                            // ============================================================
                            worksheet.Cells["A1"].Value = "📊 REPORTE DE ÓRDENES DE SALIDA";
                            worksheet.Cells["A1:M1"].Merge = true;
                            worksheet.Cells["A1"].Style.Font.Bold = true;
                            worksheet.Cells["A1"].Style.Font.Size = 16;
                            worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                            worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                            worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            worksheet.Row(1).Height = 35;

                            // ============================================================
                            // 📌 SUBTÍTULO CON INFORMACIÓN
                            // ============================================================
                            string nombreTemporada = cbbTemporadas.Text;
                            string tipoSalida = cbbTipoSalida.SelectedItem?.ToString() ?? "TODAS";
                            worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm} | Usuario: {nombreUsuarioActual} | Temporada: {nombreTemporada} | Tipo: {tipoSalida}";
                            worksheet.Cells["A2:M2"].Merge = true;
                            worksheet.Cells["A2"].Style.Font.Size = 10;
                            worksheet.Cells["A2"].Style.Font.Italic = true;
                            worksheet.Row(2).Height = 20;

                            // ============================================================
                            // 📌 FILTROS APLICADOS
                            // ============================================================
                            string filtros = "";
                            if (dtpDesde.Checked) filtros += $" Desde: {dtpDesde.Value:dd/MM/yyyy}";
                            if (dtpHasta.Checked) filtros += $" Hasta: {dtpHasta.Value:dd/MM/yyyy}";
                            if (cbbTipoSalida.SelectedIndex > 0) filtros += $" Tipo: {tipoSalida}";

                            if (!string.IsNullOrEmpty(filtros))
                            {
                                worksheet.Cells["A3"].Value = $"Filtros aplicados:{filtros}";
                                worksheet.Cells["A3:M3"].Merge = true;
                                worksheet.Cells["A3"].Style.Font.Size = 9;
                                worksheet.Cells["A3"].Style.Font.Italic = true;
                                worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }

                            // ============================================================
                            // 📌 ENCABEZADOS
                            // ============================================================
                            string[] headers = { "Tipo", "Folio", "Fecha/Hora", "Usuario", "Entregado a",
                                                "Área", "Vendido a", "Cajones", "Peso Bruto",
                                                "Tara Unit.", "Tara Total", "Peso Neto", "Observaciones" };

                            int startRow = string.IsNullOrEmpty(filtros) ? 4 : 5;

                            for (int i = 0; i < headers.Length; i++)
                            {
                                var cell = worksheet.Cells[startRow, i + 1];
                                cell.Value = headers[i];
                                cell.Style.Font.Bold = true;
                                cell.Style.Font.Size = 11;
                                cell.Style.Font.Color.SetColor(Color.White);
                                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 102, 178));
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            }
                            worksheet.Row(startRow).Height = 30;

                            // ============================================================
                            // 📌 DATOS
                            // ============================================================
                            int row = startRow + 1;
                            int totalCajones = 0;
                            decimal totalPesoBruto = 0;
                            decimal totalPesoTara = 0;
                            decimal totalPesoNeto = 0;

                            foreach (DataRow dr in dtOrdenes.Rows)
                            {
                                // Tipo
                                worksheet.Cells[row, 1].Value = dr["tipo_salida"].ToString();
                                worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                // Folio
                                string folio = dr["folio"].ToString();
                                if (int.TryParse(folio, out int folioNumero))
                                {
                                    worksheet.Cells[row, 2].Value = folioNumero;
                                    worksheet.Cells[row, 2].Style.Numberformat.Format = "0";
                                }
                                else
                                {
                                    worksheet.Cells[row, 2].Value = folio;
                                }
                                worksheet.Cells[row, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                // Fecha
                                worksheet.Cells[row, 3].Value = dr["fecha_salida"].ToString();
                                worksheet.Cells[row, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                // Usuario
                                worksheet.Cells[row, 4].Value = dr["nombre_usuario"]?.ToString() ?? "";

                                // Entregado a
                                worksheet.Cells[row, 5].Value = dr["entregado_a"]?.ToString() ?? "";

                                // Área
                                worksheet.Cells[row, 6].Value = dr["area_destino"]?.ToString() ?? "";

                                // Vendido a
                                worksheet.Cells[row, 7].Value = dr["vendido_a"]?.ToString() ?? "";

                                // Cajones (número)
                                int cajones = dr["total_cajones"] != DBNull.Value ? Convert.ToInt32(dr["total_cajones"]) : 0;
                                worksheet.Cells[row, 8].Value = cajones;
                                totalCajones += cajones;

                                // Peso Bruto
                                decimal pesoBruto = dr["peso_bruto"] != DBNull.Value ? Convert.ToDecimal(dr["peso_bruto"]) : 0;
                                worksheet.Cells[row, 9].Value = pesoBruto;
                                totalPesoBruto += pesoBruto;

                                // Tara Unidad
                                decimal taraUnidad = dr["peso_tara_unidad"] != DBNull.Value ? Convert.ToDecimal(dr["peso_tara_unidad"]) : 0;
                                worksheet.Cells[row, 10].Value = taraUnidad;

                                // Tara Total
                                decimal taraTotal = dr["peso_tara_total"] != DBNull.Value ? Convert.ToDecimal(dr["peso_tara_total"]) : 0;
                                worksheet.Cells[row, 11].Value = taraTotal;
                                totalPesoTara += taraTotal;

                                // Peso Neto
                                decimal pesoNeto = dr["peso_neto"] != DBNull.Value ? Convert.ToDecimal(dr["peso_neto"]) : 0;
                                worksheet.Cells[row, 12].Value = pesoNeto;
                                totalPesoNeto += pesoNeto;

                                // Observaciones
                                worksheet.Cells[row, 13].Value = dr["observaciones"]?.ToString() ?? "";

                                // Formato números
                                for (int col = 8; col <= 12; col++)
                                {
                                    worksheet.Cells[row, col].Style.Numberformat.Format = "#,##0.00";
                                    worksheet.Cells[row, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                }

                                // Bordes
                                for (int col = 1; col <= 13; col++)
                                {
                                    worksheet.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                }

                                row++;
                            }

                            // ============================================================
                            // 📌 FILA DE TOTALES
                            // ============================================================
                            if (totalCajones > 0 || totalPesoBruto > 0)
                            {
                                int totalRow = row;
                                worksheet.Cells[totalRow, 1].Value = "📊 TOTAL GENERAL";
                                worksheet.Cells[totalRow, 1, totalRow, 7].Merge = true;
                                worksheet.Cells[totalRow, 1].Style.Font.Bold = true;
                                worksheet.Cells[totalRow, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                worksheet.Cells[totalRow, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[totalRow, 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 235, 156));

                                worksheet.Cells[totalRow, 8].Value = totalCajones;
                                worksheet.Cells[totalRow, 8].Style.Font.Bold = true;
                                worksheet.Cells[totalRow, 8].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[totalRow, 9].Value = totalPesoBruto;
                                worksheet.Cells[totalRow, 9].Style.Font.Bold = true;
                                worksheet.Cells[totalRow, 9].Style.Numberformat.Format = "#,##0.00";

                                worksheet.Cells[totalRow, 10].Value = "";
                                worksheet.Cells[totalRow, 11].Value = totalPesoTara;
                                worksheet.Cells[totalRow, 11].Style.Font.Bold = true;
                                worksheet.Cells[totalRow, 11].Style.Numberformat.Format = "#,##0.00";

                                worksheet.Cells[totalRow, 12].Value = totalPesoNeto;
                                worksheet.Cells[totalRow, 12].Style.Font.Bold = true;
                                worksheet.Cells[totalRow, 12].Style.Numberformat.Format = "#,##0.00";

                                worksheet.Cells[totalRow, 13].Value = "";

                                for (int col = 1; col <= 13; col++)
                                {
                                    worksheet.Cells[totalRow, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                }
                            }

                            // ============================================================
                            // 📌 AUTO AJUSTAR COLUMNAS
                            // ============================================================
                            worksheet.Cells.AutoFitColumns();

                            package.SaveAs(new FileInfo(saveFileDialog.FileName));
                        }

                        MetroMessageBox.Show(this, "✅ Reporte exportado exitosamente a Excel.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // 🚪 CERRAR
        // ================================================================

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}