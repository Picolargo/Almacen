using MetroFramework;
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
    public partial class DetalleOPForm : MetroForm
    {
        private string connectionString;
        private string opSeleccionada;
        private string nombreUsuarioActual;
        private DataTable dtDetalle;
        public DetalleOPForm(string connectionString, string op, string nombreUsuario)
        {
            InitializeComponent();
            this.connectionString = connectionString;
            this.opSeleccionada = op;
            this.nombreUsuarioActual = nombreUsuario;
            this.Text = $"📦 DETALLE DE OP: {op}";
            CargarDetalleOP();
        }
        // ==================== MÉTODOS ====================

        private void CargarDetalleOP()
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                // ✅ CONSULTA CORREGIDA - Usando directamente v_estado_actual
                string query = @"
SELECT 
    v.no_cajon as CAJON,
    v.op as OP,
    v.lote as LOTE,
    v.kilos as KILOS,
    tc.nombre as TIPO_CONTENEDOR,
    v.costo as COSTO,
    v.humedad as HUMEDAD,
    v.estado_nombre as ESTADO,           -- ✅ CORREGIDO: estado_nombre en lugar de estado
    v.ubicacion as UBICACION,            -- ✅ CORREGIDO: ubicacion ya es texto
    TO_CHAR(v.fecha_produccion, 'DD/MM/YYYY') as FECHA_PRODUCCION,
    TO_CHAR(v.fecha_estado, 'DD/MM/YYYY HH24:MI') as ULTIMO_CAMBIO  -- ✅ CORREGIDO: fecha_estado en lugar de ultimo_cambio
FROM v_estado_actual v
LEFT JOIN cat_tipos_contenedor tc ON tc.id_tipo_contenedor = v.id_tipo_contenedor
WHERE v.op = @op
  AND v.activo = true
  AND v.estado_tipo NOT IN ('embarques', 'produccion')  -- ✅ Filtro para mostrar solo inventario de almacén
ORDER BY v.no_cajon ASC";

                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = opSeleccionada }
                };

                dtDetalle = dbHelper.ExecuteSelectQuery(query, parameters);

                if (dtDetalle != null && dtDetalle.Rows.Count > 0)
                {
                    gridDetalle.DataSource = dtDetalle;
                    ConfigurarColumnasGrid();
                    ActualizarResumen();

                    lblInfo.Text = $"📋 {dtDetalle.Rows.Count} cajones encontrados para esta OP";
                }
                else
                {
                    gridDetalle.DataSource = null;
                    lblInfo.Text = "⚠️ No se encontraron cajones para esta OP";
                    MetroMessageBox.Show(this, $"No se encontraron cajones para la OP: {opSeleccionada}",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar detalle: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasGrid()
        {
            // Configurar encabezados y formatos
            if (gridDetalle.Columns.Contains("CAJON"))
                gridDetalle.Columns["CAJON"].HeaderText = "Cajón";

            if (gridDetalle.Columns.Contains("OP"))
                gridDetalle.Columns["OP"].HeaderText = "OP";

            if (gridDetalle.Columns.Contains("LOTE"))
                gridDetalle.Columns["LOTE"].HeaderText = "Lote";

            if (gridDetalle.Columns.Contains("KILOS"))
            {
                gridDetalle.Columns["KILOS"].HeaderText = "Kilos";
                gridDetalle.Columns["KILOS"].DefaultCellStyle.Format = "N2";
                gridDetalle.Columns["KILOS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (gridDetalle.Columns.Contains("TIPO_CONTENEDOR"))
            {
                gridDetalle.Columns["TIPO_CONTENEDOR"].HeaderText = "Tipo Contenedor";
                gridDetalle.Columns["TIPO_CONTENEDOR"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (gridDetalle.Columns.Contains("COSTO"))
            {
                gridDetalle.Columns["COSTO"].HeaderText = "Costo";
                gridDetalle.Columns["COSTO"].DefaultCellStyle.Format = "N2";
                gridDetalle.Columns["COSTO"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (gridDetalle.Columns.Contains("HUMEDAD"))
            {
                gridDetalle.Columns["HUMEDAD"].HeaderText = "Humedad";
                gridDetalle.Columns["HUMEDAD"].DefaultCellStyle.Format = "N2";
                gridDetalle.Columns["HUMEDAD"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (gridDetalle.Columns.Contains("ESTADO"))
            {
                gridDetalle.Columns["ESTADO"].HeaderText = "Estado";
            }

            if (gridDetalle.Columns.Contains("UBICACION"))
            {
                gridDetalle.Columns["UBICACION"].HeaderText = "Ubicación";
            }

            if (gridDetalle.Columns.Contains("FECHA_PRODUCCION"))
            {
                gridDetalle.Columns["FECHA_PRODUCCION"].HeaderText = "Fecha Producción";
                gridDetalle.Columns["FECHA_PRODUCCION"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (gridDetalle.Columns.Contains("ULTIMO_CAMBIO"))
            {
                gridDetalle.Columns["ULTIMO_CAMBIO"].HeaderText = "Último Cambio";
                gridDetalle.Columns["ULTIMO_CAMBIO"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // ✅ Aplicar colores a las filas según el estado
            AplicarColoresEstados();

            gridDetalle.ColumnHeadersHeight = 40;
        }

        /// <summary>
        /// Aplica colores a las filas del grid según el estado del contenedor
        /// </summary>
        private void AplicarColoresEstados()
        {
            if (gridDetalle.Rows.Count == 0) return;

            // Obtener colores de estados desde la base de datos
            Dictionary<string, Color> coloresEstados = ObtenerColoresEstados();

            foreach (DataGridViewRow row in gridDetalle.Rows)
            {
                if (row.IsNewRow) continue;

                string estado = row.Cells["ESTADO"]?.Value?.ToString() ?? "";

                if (!string.IsNullOrEmpty(estado) && coloresEstados.ContainsKey(estado))
                {
                    row.DefaultCellStyle.BackColor = coloresEstados[estado];
                }
                else
                {
                    // Color por defecto si no se encuentra el estado
                    row.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }

        private void ActualizarResumen()
        {
            if (dtDetalle == null || dtDetalle.Rows.Count == 0)
            {
                lblTotalKilosValor.Text = "0.00 kg";
                lblTotalCajonesValor.Text = "0";
                lblCostoPromedioValor.Text = "$0.00";
                return;
            }

            decimal totalKilos = 0;
            int totalCajones = 0;
            decimal sumaCostos = 0;
            int contadorCostos = 0;

            foreach (DataRow row in dtDetalle.Rows)
            {
                // Sumar kilos
                if (row["KILOS"] != DBNull.Value)
                    totalKilos += Convert.ToDecimal(row["KILOS"]);

                totalCajones++;

                // Sumar costos
                if (row["COSTO"] != DBNull.Value && Convert.ToDecimal(row["COSTO"]) > 0)
                {
                    sumaCostos += Convert.ToDecimal(row["COSTO"]);
                    contadorCostos++;
                }
            }

            decimal costoPromedio = contadorCostos > 0 ? sumaCostos / contadorCostos : 0;

            lblTotalKilosValor.Text = $"{totalKilos:N2} kg";
            lblTotalCajonesValor.Text = totalCajones.ToString();
            lblCostoPromedioValor.Text = $"${costoPromedio:N2}";
        }

        /// <summary>
        /// Obtiene los colores de los estados desde la tabla cat_estados
        /// </summary>
        private Dictionary<string, Color> ObtenerColoresEstados()
        {
            Dictionary<string, Color> coloresEstados = new Dictionary<string, Color>();

            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                string query = @"
            SELECT nombre, color_hex 
            FROM cat_estados 
            WHERE activo = TRUE 
            ORDER BY nombre";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        string nombre = row["nombre"].ToString();
                        string colorHex = row["color_hex"].ToString();

                        if (!string.IsNullOrEmpty(colorHex))
                        {
                            try
                            {
                                Color color = ColorTranslator.FromHtml(colorHex);
                                coloresEstados[nombre] = color;
                            }
                            catch
                            {
                                // Si el color no es válido, usar color por defecto
                                coloresEstados[nombre] = Color.White;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener colores de estados: {ex.Message}");
                // Si hay error, usar colores por defecto
                coloresEstados = ObtenerColoresPorDefecto();
            }

            return coloresEstados;
        }

        // <summary>
        /// Colores por defecto en caso de error de conexión
        /// </summary>
        private Dictionary<string, Color> ObtenerColoresPorDefecto()
        {
            return new Dictionary<string, Color>
    {
        { "Liberado", Color.FromArgb(198, 239, 206) },
        { "Polilla", Color.FromArgb(255, 199, 206) },
        { "Fumigado", Color.FromArgb(255, 235, 156) },
        { "Rechazado", Color.FromArgb(255, 199, 206) },
        { "Pasar por detector", Color.FromArgb(255, 235, 156) },
        { "Detector", Color.FromArgb(255, 235, 156) },
        { "Inspección", Color.FromArgb(184, 218, 255) }
    };
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (gridDetalle.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay datos para exportar.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = $"Exportar Detalle OP {opSeleccionada}";
                saveFileDialog.FileName = $"Detalle_OP_{opSeleccionada}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("DetalleOP");

                    // ✅ Obtener los colores de los estados desde la base de datos
                    Dictionary<string, Color> coloresEstados = ObtenerColoresEstados();

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add($"OP {opSeleccionada}");

                        // ========== TÍTULO ==========
                        worksheet.Cells["A1"].Value = $"📦 DETALLE DE OP: {opSeleccionada}";
                        worksheet.Cells["A1:K1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 18;
                        worksheet.Cells["A1"].Style.Font.Bold = true;
                        worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                        worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Row(1).Height = 35;

                        // ========== SUBTÍTULO ==========
                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Usuario: {nombreUsuarioActual}";
                        worksheet.Cells["A2:K2"].Merge = true;
                        worksheet.Cells["A2"].Style.Font.Size = 10;
                        worksheet.Cells["A2"].Style.Font.Italic = true;
                        worksheet.Row(2).Height = 20;

                        // ========== RESUMEN ==========
                        worksheet.Cells["A3"].Value = $"Total Cajones: {lblTotalCajonesValor.Text}";
                        worksheet.Cells["A3"].Style.Font.Bold = true;
                        worksheet.Cells["B3"].Value = $"Total Kilos: {lblTotalKilosValor.Text}";
                        worksheet.Cells["B3"].Style.Font.Bold = true;
                        worksheet.Cells["C3"].Value = $"Costo Promedio: {lblCostoPromedioValor.Text}";
                        worksheet.Cells["C3"].Style.Font.Bold = true;

                        // ========== ENCABEZADOS ==========
                        int rowHeader = 5;
                        string[] headers = { "Cajón", "OP", "Lote", "Kilos", "Tipo Contenedor", "Costo", "Humedad", "Estado", "Ubicación", "Fecha Producción", "Último Cambio" };
                        string[] columns = { "CAJON", "OP", "LOTE", "KILOS", "TIPO_CONTENEDOR", "COSTO", "HUMEDAD", "ESTADO", "UBICACION", "FECHA_PRODUCCION", "ULTIMO_CAMBIO" };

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

                        foreach (DataGridViewRow row in gridDetalle.Rows)
                        {
                            if (row.IsNewRow) continue;

                            for (int i = 0; i < columns.Length; i++)
                            {
                                var cell = worksheet.Cells[rowData, i + 1];
                                object valor = row.Cells[columns[i]].Value;
                                string colName = columns[i];

                                if (valor == null || valor == DBNull.Value)
                                {
                                    cell.Value = "";
                                }
                                else
                                {
                                    cell.Value = valor;
                                }

                                // Formato y alineación
                                if (colName == "KILOS" || colName == "COSTO" || colName == "HUMEDAD")
                                {
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                    cell.Style.Numberformat.Format = "#,##0.00";
                                }
                                else if (colName == "FECHA_PRODUCCION" || colName == "ULTIMO_CAMBIO")
                                {
                                    if (DateTime.TryParse(valor?.ToString(), out DateTime fecha))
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

                                // ✅ Color según estado (usando los colores de la base de datos)
                                if (colName == "ESTADO")
                                {
                                    string estado = valor?.ToString() ?? "";

                                    // Buscar el color en el diccionario
                                    if (!string.IsNullOrEmpty(estado) && coloresEstados.ContainsKey(estado))
                                    {
                                        Color colorEstado = coloresEstados[estado];
                                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cell.Style.Fill.BackgroundColor.SetColor(colorEstado);
                                    }
                                }
                            }
                            rowData++;
                        }

                        worksheet.Cells.AutoFitColumns();
                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroMessageBox.Show(this,
                        $"✅ Detalle de OP {opSeleccionada} exportado correctamente.",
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

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DetalleOPForm_Load(object sender, EventArgs e)
        {
            gridDetalle.ClearSelection();
        }

        private void DetalleOPForm_Shown(object sender, EventArgs e)
        {
            this.BringToFront();
        }
    }
}
