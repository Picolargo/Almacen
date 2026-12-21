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
    public partial class ReporteAdeudoPicolargoForm : MetroForm
    {
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private DataTable dtReporte;

        public ReporteAdeudoPicolargoForm(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);
        }

        private void ReporteAdeudoPicolargoForm_Load(object sender, EventArgs e)
        {
            CargarReporte();
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarReporte();
        }

        private void CargarReporte()
        {
            try
            {
                // Adeudo Picolargo por productor, calculado en vivo solo con las
                // tablas que usa MateriaPrimaEntradaForm (antes consultaba la
                // vista public.v_adeudo_picolargo_por_productor, que nunca se
                // creo en la BD y tronaba con 42P01; el script equivalente esta
                // en ScriptsBD\v_adeudo_picolargo_por_productor.sql):
                //   Salidas: prestamos_cajones_picolargo (salidas de vacios
                //            Picolargo, GuardarSalidaVaciosPicolargo).
                //   Entradas: materia_prima_entrada con logo PICOLARGO, sean
                //            cajones llenos o vacios (esa tabla no distingue;
                //            es el mismo criterio de retorno que ya aplica
                //            DescontarCajonesVaciosPicolargoPorRetorno).
                //   Nos Debe = Salidas - Entradas, por productor.
                // Sin HAVING: el productor aparece aunque su adeudo sea 0
                // (o negativo si entrego mas de lo que se le presto).
                string query = @"
                    WITH salidas_picolargo AS (
                        SELECT
                            id_productor,
                            SUM(cantidad_cajones)::integer AS total_salidas
                        FROM public.prestamos_cajones_picolargo
                        WHERE id_productor IS NOT NULL
                          AND COALESCE(activo, true) = true
                        GROUP BY id_productor
                    ),
                    entradas_picolargo AS (
                        SELECT
                            m.id_productor,
                            SUM(m.entrada_cajones)::integer AS total_entradas
                        FROM public.materia_prima_entrada m
                        WHERE m.id_productor IS NOT NULL
                          AND m.eliminado_por IS NULL
                          AND UPPER(TRIM(COALESCE(m.logo, ''))) LIKE '%PICOLARGO%'
                        GROUP BY m.id_productor
                    ),
                    productores_con_movimiento AS (
                        SELECT id_productor FROM salidas_picolargo
                        UNION
                        SELECT id_productor FROM entradas_picolargo
                    )
                    SELECT
                        pcm.id_productor,
                        COALESCE(p.nombre, 'S/N') AS productor,
                        COALESCE(e.total_entradas, 0) AS total_entradas,
                        COALESCE(s.total_salidas, 0) AS total_salidas,
                        COALESCE(s.total_salidas, 0) - COALESCE(e.total_entradas, 0) AS nos_debe
                    FROM productores_con_movimiento pcm
                    LEFT JOIN public.cat_productores p
                        ON p.id_productor = pcm.id_productor
                    LEFT JOIN entradas_picolargo e
                        ON e.id_productor = pcm.id_productor
                    LEFT JOIN salidas_picolargo s
                        ON s.id_productor = pcm.id_productor
                    ORDER BY productor ASC";

                dtReporte = dbHelper.ExecuteSelectQuery(query);

                if (dtReporte == null || dtReporte.Rows.Count == 0)
                {
                    gridReporte.DataSource = null;
                    lblTotalGeneral.Text = "No hay adeudos de cajones Picolargo.";
                    return;
                }

                AgregarFilaTotalGeneral();
                ConfigurarColumnasGrid();
                gridReporte.DataSource = dtReporte;
                CalcularTotalesGenerales();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar reporte: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AgregarFilaTotalGeneral()
        {
            decimal totalSalidas = 0;
            decimal totalEntradas = 0;
            decimal totalNosDebe = 0;

            foreach (DataRow row in dtReporte.Rows)
            {
                totalSalidas += Convert.ToDecimal(row["total_salidas"]);
                totalEntradas += Convert.ToDecimal(row["total_entradas"]);
                totalNosDebe += Convert.ToDecimal(row["nos_debe"]);
            }

            DataRow totalRow = dtReporte.NewRow();
            totalRow["id_productor"] = 0;
            totalRow["productor"] = "TOTAL GENERAL";
            totalRow["total_salidas"] = totalSalidas;
            totalRow["total_entradas"] = totalEntradas;
            totalRow["nos_debe"] = totalNosDebe;
            dtReporte.Rows.Add(totalRow);
        }

        private void ConfigurarColumnasGrid()
        {
            gridReporte.AutoGenerateColumns = false;
            gridReporte.Columns.Clear();

            var columns = new (string name, string header, string property, int fillWeight)[]
            {
                ("id_productor", "ID", "id_productor", 0),
                ("productor", "PRODUCTOR", "productor", 40),
                ("total_entradas", "ENTRADAS", "total_entradas", 20),
                ("total_salidas", "SALIDAS", "total_salidas", 20),
                ("nos_debe", "NOS DEBE", "nos_debe", 20)
            };

            foreach (var col in columns)
            {
                if (col.fillWeight == 0)
                {
                    gridReporte.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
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

                    if (col.name != "productor")
                    {
                        column.DefaultCellStyle.Format = "N0";
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    if (col.name == "productor" || col.name == "nos_debe")
                    {
                        column.DefaultCellStyle.Font = new Font(gridReporte.Font, FontStyle.Bold);
                    }

                    gridReporte.Columns.Add(column);
                }
            }

            gridReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridReporte.ColumnHeadersHeight = 40;
            gridReporte.RowTemplate.Height = 30;

            gridReporte.CellFormatting += GridReporte_CellFormatting;
        }

        private void GridReporte_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < gridReporte.Rows.Count)
            {
                string productor = gridReporte.Rows[e.RowIndex].Cells["productor"].Value?.ToString();

                // Fila TOTAL GENERAL en amarillo
                if (productor == "TOTAL GENERAL")
                {
                    e.CellStyle.BackColor = Color.FromArgb(255, 255, 200);
                    e.CellStyle.Font = new Font(gridReporte.Font, FontStyle.Bold);
                    e.CellStyle.ForeColor = Color.DarkBlue;
                }
                // Resaltar Nos Debe (Rojo si es positivo, Verde si es negativo)
                else if (e.ColumnIndex == gridReporte.Columns["nos_debe"].Index)
                {
                    if (e.Value != null && e.Value != DBNull.Value)
                    {
                        decimal valor = Convert.ToDecimal(e.Value);
                        if (valor > 0)
                        {
                            e.CellStyle.BackColor = Color.FromArgb(255, 220, 220);
                            e.CellStyle.ForeColor = Color.DarkRed;
                        }
                        else if (valor < 0)
                        {
                            e.CellStyle.BackColor = Color.FromArgb(220, 255, 220);
                            e.CellStyle.ForeColor = Color.DarkGreen;
                        }
                        e.CellStyle.Font = new Font(gridReporte.Font, FontStyle.Bold);
                    }
                }
            }
        }

        private void CalcularTotalesGenerales()
        {
            if (dtReporte == null || dtReporte.Rows.Count == 0) return;

            decimal totalSalidas = 0;
            decimal totalEntradas = 0;
            decimal totalNosDebe = 0;

            foreach (DataRow row in dtReporte.Rows)
            {
                if (row["productor"].ToString() == "TOTAL GENERAL") continue;
                totalSalidas += Convert.ToDecimal(row["total_salidas"]);
                totalEntradas += Convert.ToDecimal(row["total_entradas"]);
                totalNosDebe += Convert.ToDecimal(row["nos_debe"]);
            }

            lblTotalGeneral.Text = $"TOTAL GENERAL → Salidas: {totalSalidas:N0} | Entradas: {totalEntradas:N0} | Nos Deben: {totalNosDebe:N0}";
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtReporte == null || dtReporte.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this, "No hay datos para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Archivos de Excel|*.xlsx";
                    saveFileDialog.Title = "Exportar Adeudo Picolargo";
                    saveFileDialog.FileName = $"Adeudo_Picolargo_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    if (saveFileDialog.ShowDialog() != DialogResult.OK)
                        return;

                    ExcelPackage.License.SetNonCommercialPersonal("AlmacenExport");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("CAJONES PICOLARGO");

                        // TÍTULO
                        worksheet.Cells["A1"].Value = "📊 REPORTE DE ADEUDO DE CAJONES PICOLARGO";
                        worksheet.Cells["A1:G1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 16;
                        worksheet.Cells["A1"].Style.Font.Bold = true;
                        worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                        worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                        // SUBTÍTULO
                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Usuario: {nombreUsuarioActual}";
                        worksheet.Cells["A2:G2"].Merge = true;
                        worksheet.Cells["A2"].Style.Font.Italic = true;
                        worksheet.Cells["A2"].Style.Font.Size = 9;

                        // ENCABEZADOS
                        string[] headers = { "PRODUCTOR", "ENTRADAS", "SALIDAS", "NOS DEBE", "", "TOTAL QUE NOS DEBEN:" };
                        int[] headerWidths = { 30, 15, 15, 15, 15, 20 };

                        for (int i = 0; i < headers.Length; i++)
                        {
                            var cell = worksheet.Cells[4, i + 1];
                            cell.Value = headers[i];
                            cell.Style.Font.Bold = true;
                            cell.Style.Font.Color.SetColor(Color.White);
                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 102, 178));
                            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            if (headerWidths[i] > 0)
                                worksheet.Column(i + 1).Width = headerWidths[i];
                        }

                        // DATOS CON FÓRMULAS
                        int row = 5;
                        int firstDataRow = row;

                        foreach (DataRow dr in dtReporte.Rows)
                        {
                            string productor = dr["productor"].ToString();
                            bool esTotal = productor == "TOTAL GENERAL";

                            worksheet.Cells[row, 1].Value = productor;
                            worksheet.Cells[row, 2].Value = Convert.ToDecimal(dr["total_entradas"]);
                            worksheet.Cells[row, 3].Value = Convert.ToDecimal(dr["total_salidas"]);

                            // FÓRMULA: Nos Debe = Salidas - Entradas
                            worksheet.Cells[row, 4].Formula = $"=C{row}-B{row}";

                            // Formato de números
                            for (int col = 2; col <= 4; col++)
                            {
                                worksheet.Cells[row, col].Style.Numberformat.Format = "#,##0";
                                worksheet.Cells[row, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            }

                            worksheet.Cells[row, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            if (esTotal)
                            {
                                // Fila TOTAL GENERAL: fórmulas de suma
                                worksheet.Cells[row, 1].Style.Font.Bold = true;
                                worksheet.Cells[row, 2].Formula = $"=SUM(B{firstDataRow}:B{row - 1})";
                                worksheet.Cells[row, 3].Formula = $"=SUM(C{firstDataRow}:C{row - 1})";
                                worksheet.Cells[row, 4].Formula = $"=SUM(D{firstDataRow}:D{row - 1})";

                                for (int col = 1; col <= 4; col++)
                                {
                                    worksheet.Cells[row, col].Style.Font.Bold = true;
                                    worksheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    worksheet.Cells[row, col].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 200));
                                    worksheet.Cells[row, col].Style.Font.Color.SetColor(Color.DarkBlue);
                                }
                            }
                            else
                            {
                                // Formato condicional en Nos Debe (Texto Rojo si es positivo)
                                worksheet.Cells[row, 4].Style.Font.Color.SetColor(Color.DarkRed);
                            }

                            row++;
                        }

                        // COLUMNAS EXTRA (Resumen a la derecha como en el Excel)
                        worksheet.Cells[4, 6].Value = "TOTAL DE SALIDAS";
                        worksheet.Cells[4, 7].Value = "TOTAL DE ENTRADAS";
                        worksheet.Cells[4, 6].Style.Font.Bold = true;
                        worksheet.Cells[4, 7].Style.Font.Bold = true;
                        worksheet.Cells[4, 6].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[4, 7].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[4, 6].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 102, 178));
                        worksheet.Cells[4, 7].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 102, 178));
                        worksheet.Cells[4, 6].Style.Font.Color.SetColor(Color.White);
                        worksheet.Cells[4, 7].Style.Font.Color.SetColor(Color.White);
                        worksheet.Cells[4, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells[4, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                        int lastDataRow = row - 1;

                        // Fórmulas de totales globales
                        worksheet.Cells[5, 6].Formula = $"=SUM(C{firstDataRow}:C{lastDataRow})";
                        worksheet.Cells[5, 7].Formula = $"=SUM(B{firstDataRow}:B{lastDataRow})";
                        worksheet.Cells[5, 6].Style.Numberformat.Format = "#,##0";
                        worksheet.Cells[5, 7].Style.Numberformat.Format = "#,##0";
                        worksheet.Cells[5, 6].Style.Font.Bold = true;
                        worksheet.Cells[5, 7].Style.Font.Bold = true;
                        worksheet.Cells[5, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells[5, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                        // Ajustar columnas finales
                        worksheet.Cells.AutoFitColumns();
                        worksheet.View.FreezePanes(5, 1);

                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroMessageBox.Show(this, "✅ Reporte exportado exitosamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}