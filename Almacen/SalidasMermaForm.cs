using MetroFramework.Forms;
using OfficeOpenXml;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Almacen
{
    public partial class SalidasMermaForm : MetroForm
    {
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private DataTable dtTemporadas;

        public SalidasMermaForm(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            ConfigurarGrid();
            CargarTemporadas();
        }

        private void SalidasMermaForm_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Now.AddMonths(-1);
            dtpHasta.Value = DateTime.Now;
            SeleccionarTemporadaActiva();
            CargarSalidasMerma();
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
                    cbb_temporadas.DataSource = dtTemporadas;
                    cbb_temporadas.DisplayMember = "nombre_display";
                    cbb_temporadas.ValueMember = "id_temporada";
                    cbb_temporadas.SelectedIndex = -1;
                }
                else
                {
                    cbb_temporadas.DataSource = null;
                    cbb_temporadas.Items.Clear();
                    cbb_temporadas.Items.Add("📭 Sin temporadas registradas");
                    cbb_temporadas.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, $"Error al cargar temporadas: {ex.Message}",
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
                            cbb_temporadas.SelectedValue = Convert.ToInt32(row["id_temporada"]);
                            return;
                        }
                    }
                    cbb_temporadas.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al seleccionar temporada activa: {ex.Message}");
            }
        }

        // ================================================================
        // 📊 CONFIGURACIÓN DEL GRID
        // ================================================================

        private void ConfigurarGrid()
        {
            gridSalidasMerma.AutoGenerateColumns = false;
            gridSalidasMerma.AllowUserToAddRows = false;
            gridSalidasMerma.AllowUserToDeleteRows = false;
            gridSalidasMerma.ReadOnly = true;
            gridSalidasMerma.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridSalidasMerma.MultiSelect = false;
            gridSalidasMerma.RowHeadersVisible = false;
            gridSalidasMerma.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridSalidasMerma.ColumnHeadersHeight = 40;
        }

        // ================================================================
        // 📊 CARGA DE SALIDAS DE MERMA CON FILTRO DE TEMPORADA
        // ================================================================

        private void CargarSalidasMerma(DateTime? fechaDesde = null, DateTime? fechaHasta = null,
                                        string trailer = null, string lote = null)
        {
            try
            {
                // ✅ OBTENER LA TEMPORADA SELECCIONADA
                DateTime fechaInicioTemporada;
                DateTime fechaFinTemporada;

                if (cbb_temporadas.SelectedValue != null && cbb_temporadas.SelectedValue is int)
                {
                    int idTemporada = (int)cbb_temporadas.SelectedValue;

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
                        id_salida_merma,
                        TO_CHAR(fecha_salida, 'DD/MM/YYYY') AS fecha_salida,
                        lote,
                        trailer,
                        productor,
                        variedad,
                        cantidad_cajones,
                        peso_picolargo,
                        disposicion,
                        total_cajones_entrada,
                        total_merma_acumulada,
                        cajones_restantes,
                        TO_CHAR(fecha_registro, 'DD/MM/YYYY HH24:MI') AS fecha_registro
                    FROM v_salidas_merma
                    WHERE fecha_salida >= @fecha_inicio AND fecha_salida <= @fecha_fin";

                Npgsql.NpgsqlParameter[] queryParams = new Npgsql.NpgsqlParameter[]
                {
                    new Npgsql.NpgsqlParameter("@fecha_inicio", NpgsqlTypes.NpgsqlDbType.Date)
                        { Value = fechaInicioTemporada },
                    new Npgsql.NpgsqlParameter("@fecha_fin", NpgsqlTypes.NpgsqlDbType.Date)
                        { Value = fechaFinTemporada }
                };

                // ✅ Agregar filtros adicionales si existen
                if (fechaDesde.HasValue)
                    query += " AND fecha_salida >= @fecha_desde";

                if (fechaHasta.HasValue)
                    query += " AND fecha_salida <= @fecha_hasta";

                if (!string.IsNullOrEmpty(trailer))
                {
                    query += " AND trailer ILIKE @trailer";
                    Array.Resize(ref queryParams, queryParams.Length + 1);
                    queryParams[queryParams.Length - 1] = new Npgsql.NpgsqlParameter("@trailer", NpgsqlTypes.NpgsqlDbType.Varchar)
                    { Value = $"%{trailer}%" };
                }

                if (!string.IsNullOrEmpty(lote))
                {
                    query += " AND lote ILIKE @lote";
                    Array.Resize(ref queryParams, queryParams.Length + 1);
                    queryParams[queryParams.Length - 1] = new Npgsql.NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar)
                    { Value = $"%{lote}%" };
                }

                // ✅ Agregar parámetros de fechas si existen
                if (fechaDesde.HasValue)
                {
                    // Buscar el índice del parámetro @fecha_desde y asignarlo
                    for (int i = 0; i < queryParams.Length; i++)
                    {
                        if (queryParams[i].ParameterName == "@fecha_desde")
                        {
                            queryParams[i].Value = fechaDesde.Value;
                            break;
                        }
                    }
                }

                if (fechaHasta.HasValue)
                {
                    for (int i = 0; i < queryParams.Length; i++)
                    {
                        if (queryParams[i].ParameterName == "@fecha_hasta")
                        {
                            queryParams[i].Value = fechaHasta.Value;
                            break;
                        }
                    }
                }

                query += " ORDER BY fecha_salida DESC, id_salida_merma DESC";

                DataTable dt = dbHelper.ExecuteSelectQuery(query, queryParams);

                // ✅ Configurar columnas primero
                ConfigurarColumnasGrid();

                if (dt != null && dt.Rows.Count > 0)
                {
                    gridSalidasMerma.DataSource = dt;
                    lblTotalRegistros.Text = $"Total: {dt.Rows.Count} registros";
                }
                else
                {
                    gridSalidasMerma.DataSource = null;
                    gridSalidasMerma.Rows.Clear();

                    // ✅ Crear DataTable vacío con las mismas columnas
                    DataTable emptyDt = new DataTable();
                    emptyDt.Columns.Add("fecha_salida", typeof(string));
                    emptyDt.Columns.Add("lote", typeof(string));
                    emptyDt.Columns.Add("trailer", typeof(string));
                    emptyDt.Columns.Add("productor", typeof(string));
                    emptyDt.Columns.Add("variedad", typeof(string));
                    emptyDt.Columns.Add("cantidad_cajones", typeof(string));
                    emptyDt.Columns.Add("peso_picolargo", typeof(string));
                    emptyDt.Columns.Add("disposicion", typeof(string));
                    emptyDt.Columns.Add("total_cajones_entrada", typeof(string));
                    emptyDt.Columns.Add("total_merma_acumulada", typeof(string));
                    emptyDt.Columns.Add("cajones_restantes", typeof(string));
                    emptyDt.Columns.Add("fecha_registro", typeof(string));

                    DataRow row = emptyDt.NewRow();
                    row["fecha_salida"] = "No hay registros de merma en esta temporada";
                    emptyDt.Rows.Add(row);

                    gridSalidasMerma.DataSource = emptyDt;
                    lblTotalRegistros.Text = "Total: 0 registros";
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, $"Error al cargar salidas de merma: {ex.Message}",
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
                gridSalidasMerma.Columns.Clear();

                // Columna oculta (ID)
                DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
                colId.Name = "id_salida_merma";
                colId.HeaderText = "ID";
                colId.DataPropertyName = "id_salida_merma";
                colId.Visible = false;
                gridSalidasMerma.Columns.Add(colId);

                // Columnas visibles con DataPropertyName
                var columns = new (string name, string header, int width, string property, bool numeric)[]
                {
                    ("fecha_salida", "Fecha Salida", 100, "fecha_salida", false),
                    ("lote", "Lote", 100, "lote", false),
                    ("trailer", "Tráiler", 80, "trailer", false),
                    ("productor", "Productor", 150, "productor", false),
                    ("variedad", "Variedad", 100, "variedad", false),
                    ("cantidad_cajones", "Cajones Merma", 100, "cantidad_cajones", true),
                    ("peso_picolargo", "Peso P.L.", 100, "peso_picolargo", true),
                    ("disposicion", "Disposición", 150, "disposicion", false),
                    ("total_cajones_entrada", "Total Entrada", 100, "total_cajones_entrada", true),
                    ("total_merma_acumulada", "Merma Acum.", 100, "total_merma_acumulada", true),
                    ("cajones_restantes", "Restantes", 100, "cajones_restantes", true),
                    ("fecha_registro", "Fecha Registro", 150, "fecha_registro", false)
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
                        column.DefaultCellStyle.Format = "N0";
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    gridSalidasMerma.Columns.Add(column);
                }

                gridSalidasMerma.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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
            string trailer = txtFiltroTrailer.Text.Trim();
            string lote = txtFiltroLote.Text.Trim();

            CargarSalidasMerma(fechaDesde, fechaHasta, trailer, lote);
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            dtpDesde.Checked = false;
            dtpHasta.Checked = false;
            txtFiltroTrailer.Text = "";
            txtFiltroLote.Text = "";
            CargarSalidasMerma();
        }

        // ================================================================
        // 📊 EXPORTAR A EXCEL
        // ================================================================

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridSalidasMerma.Rows.Count == 0 || gridSalidasMerma.DataSource == null)
                {
                    MetroFramework.MetroMessageBox.Show(this, "No hay datos de merma para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Verificar si es el DataTable vacío
                DataTable dt = gridSalidasMerma.DataSource as DataTable;
                if (dt != null && dt.Rows.Count == 1 && dt.Rows[0]["fecha_salida"].ToString().Contains("No hay registros"))
                {
                    MetroFramework.MetroMessageBox.Show(this, "No hay datos de merma para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Archivos de Excel|*.xlsx";
                    saveFileDialog.Title = "Exportar Salidas de Merma";
                    saveFileDialog.FileName = $"Salidas_Merma_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        // ✅ CONFIGURAR LICENCIA DE EPPlus
                        ExcelPackage.License.SetNonCommercialPersonal("SalidasMerma");

                        using (var package = new OfficeOpenXml.ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Salidas_Merma");

                            // Título
                            worksheet.Cells["A1"].Value = "📊 REPORTE DE SALIDAS DE MERMA";
                            worksheet.Cells["A1:L1"].Merge = true;
                            worksheet.Cells["A1"].Style.Font.Bold = true;
                            worksheet.Cells["A1"].Style.Font.Size = 16;
                            worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                            worksheet.Cells["A1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                            worksheet.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            worksheet.Row(1).Height = 35;

                            // Subtítulo con temporada
                            string nombreTemporada = cbb_temporadas.Text;
                            worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm} | Usuario: {nombreUsuarioActual} | Temporada: {nombreTemporada}";
                            worksheet.Cells["A2:L2"].Merge = true;
                            worksheet.Cells["A2"].Style.Font.Size = 10;
                            worksheet.Cells["A2"].Style.Font.Italic = true;
                            worksheet.Row(2).Height = 20;

                            // Filtros aplicados
                            string filtros = "";
                            if (dtpDesde.Checked) filtros += $" Desde: {dtpDesde.Value:dd/MM/yyyy}";
                            if (dtpHasta.Checked) filtros += $" Hasta: {dtpHasta.Value:dd/MM/yyyy}";
                            if (!string.IsNullOrEmpty(txtFiltroTrailer.Text)) filtros += $" Tráiler: {txtFiltroTrailer.Text}";
                            if (!string.IsNullOrEmpty(txtFiltroLote.Text)) filtros += $" Lote: {txtFiltroLote.Text}";

                            if (!string.IsNullOrEmpty(filtros))
                            {
                                worksheet.Cells["A3"].Value = $"Filtros aplicados:{filtros}";
                                worksheet.Cells["A3:L3"].Merge = true;
                                worksheet.Cells["A3"].Style.Font.Size = 9;
                                worksheet.Cells["A3"].Style.Font.Italic = true;
                                worksheet.Cells["A3"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            }

                            // Encabezados
                            string[] headers = { "Fecha Salida", "Lote", "Tráiler", "Productor", "Variedad",
                                                "Cajones Merma", "Peso P.L.", "Disposición", "Total Entrada",
                                                "Merma Acum.", "Restantes", "Fecha Registro" };

                            int startRow = string.IsNullOrEmpty(filtros) ? 4 : 5;

                            for (int i = 0; i < headers.Length; i++)
                            {
                                var cell = worksheet.Cells[startRow, i + 1];
                                cell.Value = headers[i];
                                cell.Style.Font.Bold = true;
                                cell.Style.Font.Size = 11;
                                cell.Style.Font.Color.SetColor(Color.White);
                                cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 102, 178));
                                cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                cell.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                            }
                            worksheet.Row(startRow).Height = 30;

                            // Datos
                            int row = startRow + 1;
                            int totalCajonesMerma = 0;

                            foreach (DataRow dr in dt.Rows)
                            {
                                // Saltar fila de "sin datos"
                                if (dr["fecha_salida"].ToString().Contains("No hay registros"))
                                    continue;

                                // ✅ Columna 1: Fecha Salida (TEXTO)
                                worksheet.Cells[row, 1].Value = dr["fecha_salida"].ToString();
                                worksheet.Cells[row, 1].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                                // ✅ Columna 2: Lote (NÚMERO si es posible)
                                string loteTexto = dr["lote"].ToString();
                                if (int.TryParse(loteTexto, out int loteNumero))
                                {
                                    worksheet.Cells[row, 2].Value = loteNumero;
                                    worksheet.Cells[row, 2].Style.Numberformat.Format = "0";
                                }
                                else
                                {
                                    worksheet.Cells[row, 2].Value = loteTexto;
                                }
                                worksheet.Cells[row, 2].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                worksheet.Cells[row, 2].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                                // ✅ Columna 3: Tráiler (NÚMERO si es posible)
                                string trailerTexto = dr["trailer"].ToString();
                                if (int.TryParse(trailerTexto, out int trailerNumero))
                                {
                                    worksheet.Cells[row, 3].Value = trailerNumero;
                                    worksheet.Cells[row, 3].Style.Numberformat.Format = "0";
                                }
                                else
                                {
                                    worksheet.Cells[row, 3].Value = trailerTexto;
                                }
                                worksheet.Cells[row, 3].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                worksheet.Cells[row, 3].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                                // ✅ Columna 4: Productor (TEXTO)
                                worksheet.Cells[row, 4].Value = dr["productor"].ToString();
                                worksheet.Cells[row, 4].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                                // ✅ Columna 5: Variedad (TEXTO)
                                worksheet.Cells[row, 5].Value = dr["variedad"].ToString();
                                worksheet.Cells[row, 5].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                                // ✅ Columnas 6-11: NÚMEROS
                                int cajonesMerma = dr["cantidad_cajones"] != DBNull.Value ? Convert.ToInt32(dr["cantidad_cajones"]) : 0;
                                worksheet.Cells[row, 6].Value = cajonesMerma;
                                totalCajonesMerma += cajonesMerma;

                                worksheet.Cells[row, 7].Value = dr["peso_picolargo"] != DBNull.Value ? Convert.ToDecimal(dr["peso_picolargo"]) : 0;
                                worksheet.Cells[row, 8].Value = dr["disposicion"].ToString();
                                worksheet.Cells[row, 9].Value = dr["total_cajones_entrada"] != DBNull.Value ? Convert.ToInt32(dr["total_cajones_entrada"]) : 0;
                                worksheet.Cells[row, 10].Value = dr["total_merma_acumulada"] != DBNull.Value ? Convert.ToInt32(dr["total_merma_acumulada"]) : 0;
                                worksheet.Cells[row, 11].Value = dr["cajones_restantes"] != DBNull.Value ? Convert.ToInt32(dr["cajones_restantes"]) : 0;
                                worksheet.Cells[row, 12].Value = dr["fecha_registro"].ToString();

                                // Formato números
                                for (int col = 6; col <= 11; col++)
                                {
                                    worksheet.Cells[row, col].Style.Numberformat.Format = "#,##0";
                                    worksheet.Cells[row, col].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                    worksheet.Cells[row, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                                }

                                // Bordes para columnas de texto
                                for (int col = 1; col <= 5; col++)
                                {
                                    worksheet.Cells[row, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                                }
                                worksheet.Cells[row, 8].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                                worksheet.Cells[row, 12].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                                row++;
                            }

                            // Fila de totales (solo si hay datos)
                            if (totalCajonesMerma > 0)
                            {
                                int totalRow = row;
                                worksheet.Cells[totalRow, 1].Value = "📊 TOTAL GENERAL";
                                worksheet.Cells[totalRow, 1].Style.Font.Bold = true;
                                worksheet.Cells[totalRow, 1, totalRow, 5].Merge = true;
                                worksheet.Cells[totalRow, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                                worksheet.Cells[totalRow, 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                worksheet.Cells[totalRow, 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 235, 156));

                                worksheet.Cells[totalRow, 6].Value = totalCajonesMerma;
                                worksheet.Cells[totalRow, 6].Style.Font.Bold = true;
                                worksheet.Cells[totalRow, 6].Style.Numberformat.Format = "#,##0";
                                worksheet.Cells[totalRow, 6].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                worksheet.Cells[totalRow, 6].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 235, 156));

                                for (int col = 1; col <= 12; col++)
                                {
                                    worksheet.Cells[totalRow, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                                }
                            }

                            worksheet.Cells.AutoFitColumns();
                            package.SaveAs(new FileInfo(saveFileDialog.FileName));
                        }

                        MetroFramework.MetroMessageBox.Show(this, "✅ Reporte exportado exitosamente a Excel.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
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

        private void cbb_temporadas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbb_temporadas.SelectedValue != null && cbb_temporadas.SelectedValue is int)
            {
                // Limpiar filtros de fecha al cambiar de temporada
                dtpDesde.Checked = false;
                dtpHasta.Checked = false;
                txtFiltroTrailer.Text = "";
                txtFiltroLote.Text = "";
                CargarSalidasMerma();
            }
        }
    }
}