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

        public SalidasMermaForm(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            ConfigurarGrid();
        }

        private void SalidasMermaForm_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Now.AddMonths(-1);
            dtpHasta.Value = DateTime.Now;
            CargarSalidasMerma();
        }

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

        private void CargarSalidasMerma(DateTime? fechaDesde = null, DateTime? fechaHasta = null,
                                        string trailer = null, string lote = null)
        {
            try
            {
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
                    WHERE 1=1";

                if (fechaDesde.HasValue)
                    query += $" AND fecha_salida >= '{fechaDesde.Value:yyyy-MM-dd}'";

                if (fechaHasta.HasValue)
                    query += $" AND fecha_salida <= '{fechaHasta.Value:yyyy-MM-dd}'";

                if (!string.IsNullOrEmpty(trailer))
                    query += $" AND trailer ILIKE '%{trailer.Replace("'", "''")}%'";

                if (!string.IsNullOrEmpty(lote))
                    query += $" AND lote ILIKE '%{lote.Replace("'", "''")}%'";

                query += " ORDER BY fecha_salida DESC, id_salida_merma DESC";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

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
                    row["fecha_salida"] = "No hay registros de merma";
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
                if (dt != null && dt.Rows.Count == 1 && dt.Rows[0]["fecha_salida"].ToString() == "No hay registros de merma")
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
                        using (var package = new OfficeOpenXml.ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Salidas_Merma");

                            // Título
                            worksheet.Cells["A1"].Value = "REPORTE DE SALIDAS DE MERMA";
                            worksheet.Cells["A1:L1"].Merge = true;
                            worksheet.Cells["A1"].Style.Font.Bold = true;
                            worksheet.Cells["A1"].Style.Font.Size = 14;
                            worksheet.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                            // Fecha
                            worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";
                            worksheet.Cells["A2:L2"].Merge = true;
                            worksheet.Cells["A2"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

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
                                worksheet.Cells["A3"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            }

                            // Encabezados
                            string[] headers = { "Fecha Salida", "Lote", "Tráiler", "Productor", "Variedad",
                                                "Cajones Merma", "Peso P.L.", "Disposición", "Total Entrada",
                                                "Merma Acum.", "Restantes", "Fecha Registro" };

                            int startRow = string.IsNullOrEmpty(filtros) ? 4 : 5;

                            for (int i = 0; i < headers.Length; i++)
                            {
                                worksheet.Cells[startRow, i + 1].Value = headers[i];
                                worksheet.Cells[startRow, i + 1].Style.Font.Bold = true;
                                worksheet.Cells[startRow, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                worksheet.Cells[startRow, i + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 174, 219));
                                worksheet.Cells[startRow, i + 1].Style.Font.Color.SetColor(Color.White);
                                worksheet.Cells[startRow, i + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                worksheet.Cells[startRow, i + 1].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                            }

                            // Datos
                            int row = startRow + 1;
                            int totalCajonesMerma = 0;

                            foreach (DataRow dr in dt.Rows)
                            {
                                // Saltar fila de "sin datos"
                                if (dr["fecha_salida"].ToString() == "No hay registros de merma")
                                    continue;

                                worksheet.Cells[row, 1].Value = dr["fecha_salida"].ToString();
                                worksheet.Cells[row, 2].Value = dr["lote"].ToString();
                                worksheet.Cells[row, 3].Value = dr["trailer"].ToString();
                                worksheet.Cells[row, 4].Value = dr["productor"].ToString();
                                worksheet.Cells[row, 5].Value = dr["variedad"].ToString();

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
                                worksheet.Cells[totalRow, 1].Value = "TOTALES";
                                worksheet.Cells[totalRow, 1].Style.Font.Bold = true;
                                worksheet.Cells[totalRow, 1, totalRow, 5].Merge = true;
                                worksheet.Cells[totalRow, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;

                                worksheet.Cells[totalRow, 6].Value = totalCajonesMerma;
                                worksheet.Cells[totalRow, 6].Style.Font.Bold = true;
                                worksheet.Cells[totalRow, 6].Style.Numberformat.Format = "#,##0";

                                for (int col = 1; col <= 12; col++)
                                {
                                    worksheet.Cells[totalRow, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                                }
                            }

                            worksheet.Cells.AutoFitColumns();
                            package.SaveAs(new FileInfo(saveFileDialog.FileName));
                        }

                        MetroFramework.MetroMessageBox.Show(this, "Reporte exportado exitosamente.",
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

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}