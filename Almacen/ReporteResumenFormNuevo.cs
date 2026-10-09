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
    public partial class ReporteResumenFormNuevo : MetroForm
    {
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private DataTable dtDetalle;
        private DataTable dtTemporadas;

        public ReporteResumenFormNuevo(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            ConfigurarGrid();
            CargarTemporadas();
        }

        private void ReporteResumenFormNuevo_Load(object sender, EventArgs e)
        {
            // ✅ Seleccionar el año actual por defecto
            SeleccionarAnioActual();
            CargarReporte();
            // ✅ Cargar grid E/S por Lote y Productor
            CargarGridESLoteProductor();
            CargarGridResumen();
        }

        // ================================================================
        // 📅 CARGA DE TEMPORADAS POR AÑO
        // ================================================================

        private void CargarTemporadas()
        {
            try
            {
                // ✅ FORZAR EL TIPO COMO INTEGER EN LA CONSULTA
                string query = @"
                    SELECT 
                        anio::INTEGER AS anio,
                        CONCAT('Temporada ', anio::INTEGER) AS nombre_display
                    FROM cat_temporadas
                    WHERE anio IS NOT NULL
                    ORDER BY anio DESC";

                dtTemporadas = dbHelper.ExecuteSelectQuery(query);

                if (dtTemporadas != null && dtTemporadas.Rows.Count > 0)
                {
                    cbb_temporadas.DataSource = dtTemporadas;
                    cbb_temporadas.DisplayMember = "nombre_display";
                    cbb_temporadas.ValueMember = "anio";
                    cbb_temporadas.SelectedIndex = -1;

                    // ✅ Seleccionar el año actual
                    SeleccionarAnioActual();

                    // ✅ FORZAR CARGA DEL REPORTE
                    CargarReporte();
                }
                else
                {
                    // Fallback con INTEGER
                    string queryFallback = @"
                        SELECT DISTINCT 
                            EXTRACT(YEAR FROM fecha_entrada)::INTEGER AS anio,
                            CONCAT('Temporada ', EXTRACT(YEAR FROM fecha_entrada)::INTEGER) AS nombre_display
                        FROM materia_prima_entrada
                        WHERE eliminado_por IS NULL
                        ORDER BY anio DESC";

                    dtTemporadas = dbHelper.ExecuteSelectQuery(queryFallback);

                    if (dtTemporadas != null && dtTemporadas.Rows.Count > 0)
                    {
                        cbb_temporadas.DataSource = dtTemporadas;
                        cbb_temporadas.DisplayMember = "nombre_display";
                        cbb_temporadas.ValueMember = "anio";
                        cbb_temporadas.SelectedIndex = -1;
                        SeleccionarAnioActual();
                        CargarReporte();
                    }
                    else
                    {
                        cbb_temporadas.DataSource = null;
                        cbb_temporadas.Items.Clear();
                        cbb_temporadas.Items.Add("📭 Sin temporadas registradas");
                        cbb_temporadas.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, $"Error al cargar años: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeleccionarAnioActual()
        {
            try
            {
                if (dtTemporadas != null && dtTemporadas.Rows.Count > 0)
                {
                    int anioActual = DateTime.Now.Year;

                    // Buscar el año actual en la lista
                    foreach (DataRow row in dtTemporadas.Rows)
                    {
                        int anio = Convert.ToInt32(row["anio"]);
                        if (anio == anioActual)
                        {
                            cbb_temporadas.SelectedValue = anio;
                            return;
                        }
                    }

                    // Si no está el año actual, seleccionar el más reciente
                    cbb_temporadas.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al seleccionar año actual: {ex.Message}");
            }
        }

        // ================================================================
        // 📊 CARGA DE REPORTE POR AÑO
        // ================================================================

        private void CargarReporte()
        {
            try
            {
                // ✅ OBTENER EL AÑO SELECCIONADO
                int? anioSeleccionado = null;

                if (cbb_temporadas.SelectedValue != null && cbb_temporadas.SelectedValue is int)
                {
                    anioSeleccionado = (int)cbb_temporadas.SelectedValue;
                }

                // ✅ Si no hay año seleccionado, usar el año actual
                if (!anioSeleccionado.HasValue)
                {
                    anioSeleccionado = DateTime.Now.Year;
                }

                // ============================================================
                // 📊 SEMÁFOROS - SOLO ENTRADAS
                // ============================================================
                string querySemaforos = $@"
                    SELECT 
                        COALESCE(SUM(CASE WHEN semaforo = 'EN ESPERA DE ANALISIS' THEN restante ELSE 0 END), 0) AS pendiente,
                        COALESCE(SUM(CASE WHEN semaforo = 'ROJO' THEN restante ELSE 0 END), 0) AS rojo,
                        COALESCE(SUM(CASE WHEN semaforo = 'AMARILLO' THEN restante ELSE 0 END), 0) AS amarillo,
                        COALESCE(SUM(CASE WHEN semaforo = 'VERDE' THEN restante ELSE 0 END), 0) AS verde,
                        COALESCE(SUM(CASE WHEN semaforo = 'SIN ANÁLISIS' THEN restante ELSE 0 END), 0) AS sin_analisis
                    FROM v_resumen_entradas_completo
                    WHERE EXTRACT(YEAR FROM fecha_entrada) = {anioSeleccionado.Value}
                      AND restante > 0";

                DataTable dtSemaforos = dbHelper.ExecuteSelectQuery(querySemaforos);

                if (dtSemaforos != null && dtSemaforos.Rows.Count > 0)
                {
                    lblValorPendiente.Text = dtSemaforos.Rows[0]["pendiente"].ToString();
                    lblValorRojo.Text = dtSemaforos.Rows[0]["rojo"].ToString();
                    lblValorAmarillo.Text = dtSemaforos.Rows[0]["amarillo"].ToString();
                    lblValorVerde.Text = dtSemaforos.Rows[0]["verde"].ToString();
                    lblValorSinAnalisis.Text = dtSemaforos.Rows[0]["sin_analisis"].ToString();
                }

                // ============================================================
                // 📊 TAMAÑOS - SOLO ENTRADAS
                // ============================================================
                string queryTamanios = $@"
                    SELECT 
                        COALESCE(SUM(CASE WHEN tamanio = 'GRANDE' THEN restante ELSE 0 END), 0) AS grande,
                        COALESCE(SUM(CASE WHEN tamanio = 'MIXTA' THEN restante ELSE 0 END), 0) AS mixta,
                        COALESCE(SUM(CASE WHEN tamanio = 'CHICA' THEN restante ELSE 0 END), 0) AS chica,
                        COALESCE(SUM(CASE WHEN tamanio = 'CANICA' THEN restante ELSE 0 END), 0) AS canica
                    FROM v_resumen_entradas_completo
                    WHERE EXTRACT(YEAR FROM fecha_entrada) = {anioSeleccionado.Value}
                      AND restante > 0";

                DataTable dtTamanios = dbHelper.ExecuteSelectQuery(queryTamanios);

                if (dtTamanios != null && dtTamanios.Rows.Count > 0)
                {
                    lblValorGrande.Text = dtTamanios.Rows[0]["grande"].ToString();
                    lblValorMixta.Text = dtTamanios.Rows[0]["mixta"].ToString();
                    lblValorChica.Text = dtTamanios.Rows[0]["chica"].ToString();
                    lblValorCanica.Text = dtTamanios.Rows[0]["canica"].ToString();
                }

                // ============================================================
                // 📊 MERMA - TODAS LAS MERMAS DEL AÑO
                // ============================================================
                string queryMerma = $@"
                    SELECT COALESCE(SUM(sm.cantidad_cajones), 0) AS total_merma
                    FROM salidas_merma sm
                    INNER JOIN materia_prima_entrada m ON sm.id_entrada_materia_prima = m.id_entrada
                    WHERE EXTRACT(YEAR FROM sm.fecha_salida) = {anioSeleccionado.Value}
                      AND sm.activo = true";

                DataTable dtMerma = dbHelper.ExecuteSelectQuery(queryMerma);

                if (dtMerma != null && dtMerma.Rows.Count > 0)
                {
                    lblValorMerma.Text = dtMerma.Rows[0]["total_merma"].ToString();
                }

                // ============================================================
                // 📊 TOTAL - Suma de TAMAÑOS + MERMA
                // ============================================================
                int total = 0;
                if (dtTamanios != null && dtTamanios.Rows.Count > 0)
                {
                    total += Convert.ToInt32(dtTamanios.Rows[0]["grande"]);
                    total += Convert.ToInt32(dtTamanios.Rows[0]["mixta"]);
                    total += Convert.ToInt32(dtTamanios.Rows[0]["chica"]);
                    total += Convert.ToInt32(dtTamanios.Rows[0]["canica"]);
                }
                if (dtMerma != null && dtMerma.Rows.Count > 0)
                {
                    total += Convert.ToInt32(dtMerma.Rows[0]["total_merma"]);
                }

                lblValorTotal.Text = total.ToString("N0");

                // ============================================================
                // ✅ TABLA DETALLADA - CON LOGO Y ENTRADA_INICIAL
                // ============================================================
                string queryDetalle = $@"
-- =============================================
-- 1. ENTRADAS DE MATERIA PRIMA (con saldo disponible)
-- =============================================
SELECT 
    'ENTRADA' AS tipo,
    (CURRENT_DATE - m.fecha_entrada) || ' días' AS tiempo_anaquel,
    m.lote,
    m.fecha_entrada AS fecha_movimiento,
    p.nombre AS productor,
    m.logo AS logo,
    m.entrada_cajones AS entrada_inicial,
    CASE WHEN m.tamanio = 'GRANDE' THEN vr.restante ELSE 0 END AS grande,
    CASE WHEN m.tamanio = 'MIXTA' THEN vr.restante ELSE 0 END AS mixta,
    CASE WHEN m.tamanio = 'CHICA' THEN vr.restante ELSE 0 END AS chica,
    CASE WHEN m.tamanio = 'CANICA' THEN vr.restante ELSE 0 END AS canica,
    COALESCE(
        (SELECT SUM(sm.cantidad_cajones) 
         FROM salidas_merma sm 
         WHERE sm.id_entrada_materia_prima = m.id_entrada 
           AND sm.activo = true), 0
    ) AS merma,
    m.semaforo,
    m.observaciones AS descripcion,
    m.sugerencia_produccion AS uso,
    m.costo,
    m.id_entrada AS id_referencia
FROM materia_prima_entrada m
LEFT JOIN cat_productores p ON m.id_productor = p.id_productor
INNER JOIN v_resumen_entradas_completo vr ON m.id_entrada = vr.id_entrada
WHERE EXTRACT(YEAR FROM m.fecha_entrada) = {anioSeleccionado.Value}
  AND m.eliminado_por IS NULL
  AND m.entrada_cajones > 0
  AND vr.restante > 0
GROUP BY m.id_entrada, m.fecha_entrada, m.lote, p.nombre, m.semaforo, 
         m.observaciones, m.sugerencia_produccion, m.costo, m.tamanio, 
         vr.restante, m.logo, m.entrada_cajones

UNION ALL

-- =============================================
-- 2. SALIDAS (ÓRDENES DE SALIDA) - CON TAMAÑO
-- =============================================
SELECT 
    'SALIDA' AS tipo,
    COALESCE(osd.tiempo_planta_dias, 0) || ' días' AS tiempo_anaquel,
    osd.lote,
    os.fecha_salida AS fecha_movimiento,
    p.nombre AS productor,
    osd.logo AS logo,
    m.entrada_cajones AS entrada_inicial,
    CASE WHEN osd.tamanio_entrada = 'GRANDE' THEN osd.cantidad_cajones ELSE 0 END AS grande,
    CASE WHEN osd.tamanio_entrada = 'MIXTA' THEN osd.cantidad_cajones ELSE 0 END AS mixta,
    CASE WHEN osd.tamanio_entrada = 'CHICA' THEN osd.cantidad_cajones ELSE 0 END AS chica,
    CASE WHEN osd.tamanio_entrada = 'CANICA' THEN osd.cantidad_cajones ELSE 0 END AS canica,
    0 AS merma,
    COALESCE(osd.semaforo_entrada, 'SIN SEMAFORO') AS semaforo,
    os.observaciones AS descripcion,
    os.tipo_salida AS uso,
    COALESCE(osd.costo_entrada, 0) AS costo,
    os.id_orden_salida AS id_referencia
FROM ordenes_salida os
INNER JOIN ordenes_salida_detalle osd ON os.id_orden_salida = osd.id_orden_salida
LEFT JOIN materia_prima_entrada m ON osd.id_entrada_materia_prima = m.id_entrada
LEFT JOIN cat_productores p ON m.id_productor = p.id_productor
WHERE EXTRACT(YEAR FROM os.fecha_salida) = {anioSeleccionado.Value}
  AND os.activo = true
  AND os.eliminado_por IS NULL

UNION ALL

-- =============================================
-- 3. MERMA
-- =============================================
SELECT 
    'MERMA' AS tipo,
    COALESCE(sm.tiempo_planta_dias, 0) || ' días' AS tiempo_anaquel,
    sm.lote,
    sm.fecha_salida AS fecha_movimiento,
    p.nombre AS productor,
    NULL AS logo,
    NULL AS entrada_inicial,
    0 AS grande,
    0 AS mixta,
    0 AS chica,
    0 AS canica,
    sm.cantidad_cajones AS merma,
    COALESCE(sm.semaforo_entrada, 'N/A') AS semaforo,
    sm.disposicion AS descripcion,
    'MERMA' AS uso,
    COALESCE(sm.costo_entrada, 0) AS costo,
    sm.id_salida_merma AS id_referencia
FROM salidas_merma sm
LEFT JOIN materia_prima_entrada m ON sm.id_entrada_materia_prima = m.id_entrada
LEFT JOIN cat_productores p ON m.id_productor = p.id_productor
WHERE EXTRACT(YEAR FROM sm.fecha_salida) = {anioSeleccionado.Value}
  AND sm.activo = true

ORDER BY fecha_movimiento DESC, tipo ASC";

                dtDetalle = dbHelper.ExecuteSelectQuery(queryDetalle);

                if (dtDetalle != null && dtDetalle.Rows.Count > 0)
                {
                    gridDetalle.DataSource = dtDetalle;
                    ConfigurarColumnasDetalle();
                }
                else
                {
                    gridDetalle.DataSource = null;
                    gridDetalle.Rows.Clear();
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, $"Error al cargar reporte: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // 🔧 CONFIGURACIÓN DEL GRID
        // ================================================================

        private void ConfigurarGrid()
        {
            gridDetalle.AutoGenerateColumns = false;
            gridDetalle.AllowUserToAddRows = false;
            gridDetalle.AllowUserToDeleteRows = false;
            gridDetalle.ReadOnly = true;
            gridDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDetalle.MultiSelect = false;
            gridDetalle.RowHeadersVisible = false;
            gridDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDetalle.ColumnHeadersHeight = 40;
        }

        private void ConfigurarColumnasDetalle()
        {
            try
            {
                gridDetalle.Columns.Clear();

                var columns = new (string name, string header, string property, int width, bool numeric)[]
                {
                    ("tipo", "Tipo", "tipo", 70, false),
                    ("tiempo_anaquel", "Tiempo en Planta", "tiempo_anaquel", 120, false),
                    ("lote", "Lote", "lote", 100, false),
                    ("fecha_movimiento", "Fecha Movimiento", "fecha_movimiento", 120, false),
                    ("productor", "Productor", "productor", 150, false),
                    // ✅ NUEVAS COLUMNAS: LOGO Y ENTRADA INICIAL
                    ("logo", "Logo", "logo", 100, false),
                    ("entrada_inicial", "Entrada Inicial", "entrada_inicial", 100, true),
                    ("grande", "GRANDE", "grande", 80, true),
                    ("mixta", "MIXTA", "mixta", 80, true),
                    ("chica", "CHICA", "chica", 80, true),
                    ("canica", "CANICA", "canica", 80, true),
                    ("merma", "MERMA", "merma", 80, true),
                    ("semaforo", "Semáforo", "semaforo", 100, false),
                    ("descripcion", "Descripción", "descripcion", 150, false),
                    ("uso", "Uso", "uso", 100, false),
                    ("costo", "Costo", "costo", 100, true)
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

                    gridDetalle.Columns.Add(column);
                }

                // ✅ Configurar estilo especial para la columna "Tipo"
                if (gridDetalle.Columns["tipo"] != null)
                {
                    gridDetalle.Columns["tipo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                // ✅ Configurar estilo para "Fecha Movimiento"
                if (gridDetalle.Columns["fecha_movimiento"] != null)
                {
                    gridDetalle.Columns["fecha_movimiento"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    gridDetalle.Columns["fecha_movimiento"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                // ✅ Configurar estilo para "Entrada Inicial" - Negrita y color azul
                if (gridDetalle.Columns["entrada_inicial"] != null)
                {
                    gridDetalle.Columns["entrada_inicial"].DefaultCellStyle.Font = new Font(gridDetalle.Font, FontStyle.Bold);
                    gridDetalle.Columns["entrada_inicial"].DefaultCellStyle.ForeColor = Color.DarkBlue;
                }

                gridDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configurando columnas: {ex.Message}");
            }
        }

        // ================================================================
        // 📊 EXPORTAR A EXCEL
        // ================================================================
        private void export_E_S_General() 
        {
            try
            {
                if (dtDetalle == null || dtDetalle.Rows.Count == 0)
                {
                    MetroFramework.MetroMessageBox.Show(this, "No hay datos para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Archivos de Excel|*.xlsx";
                    saveFileDialog.Title = "Exportar Reporte Resumen";
                    saveFileDialog.FileName = $"Inventario_Industrial_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        ExcelPackage.License.SetNonCommercialPersonal("ReporteResumen");

                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("RESUMEN");

                            // ============================================================
                            // 📌 TÍTULO PRINCIPAL
                            // ============================================================
                            worksheet.Cells["A1"].Value = "📦 INVENTARIO DE CAJONES INDUSTRIAL";
                            // ✅ AHORA 16 COLUMNAS (A1:P1)
                            worksheet.Cells["A1:P1"].Merge = true;
                            worksheet.Cells["A1"].Style.Font.Size = 18;
                            worksheet.Cells["A1"].Style.Font.Bold = true;
                            worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                            worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                            worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            worksheet.Row(1).Height = 35;

                            string anioSeleccionado = cbb_temporadas.Text;
                            worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Usuario: {nombreUsuarioActual} | {anioSeleccionado}";
                            worksheet.Cells["A2:P2"].Merge = true;
                            worksheet.Cells["A2"].Style.Font.Size = 10;
                            worksheet.Cells["A2"].Style.Font.Italic = true;
                            worksheet.Row(2).Height = 20;

                            // ============================================================
                            // 📊 SEMÁFOROS Y TAMAÑOS (solo ENTRADAS)
                            // ============================================================
                            worksheet.Cells["A4"].Value = "Totales por Semáforo";
                            worksheet.Cells["A4:E4"].Merge = true;
                            worksheet.Cells["A4"].Style.Font.Bold = true;
                            worksheet.Cells["A4"].Style.Font.Size = 12;
                            worksheet.Cells["A4"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            worksheet.Cells["A4"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 174, 219));
                            worksheet.Cells["A4"].Style.Font.Color.SetColor(Color.White);
                            worksheet.Cells["A4"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            worksheet.Cells["A4:E4"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            int rowResumen = 5;

                            // Obtener valores de entrada
                            int pendiente = string.IsNullOrEmpty(lblValorPendiente.Text) ? 0 : Convert.ToInt32(lblValorPendiente.Text.Replace(",", ""));
                            int rojo = string.IsNullOrEmpty(lblValorRojo.Text) ? 0 : Convert.ToInt32(lblValorRojo.Text.Replace(",", ""));
                            int amarillo = string.IsNullOrEmpty(lblValorAmarillo.Text) ? 0 : Convert.ToInt32(lblValorAmarillo.Text.Replace(",", ""));
                            int verde = string.IsNullOrEmpty(lblValorVerde.Text) ? 0 : Convert.ToInt32(lblValorVerde.Text.Replace(",", ""));
                            int sinAnalisis = string.IsNullOrEmpty(lblValorSinAnalisis.Text) ? 0 : Convert.ToInt32(lblValorSinAnalisis.Text.Replace(",", ""));

                            int grande = string.IsNullOrEmpty(lblValorGrande.Text) ? 0 : Convert.ToInt32(lblValorGrande.Text.Replace(",", ""));
                            int mixta = string.IsNullOrEmpty(lblValorMixta.Text) ? 0 : Convert.ToInt32(lblValorMixta.Text.Replace(",", ""));
                            int chica = string.IsNullOrEmpty(lblValorChica.Text) ? 0 : Convert.ToInt32(lblValorChica.Text.Replace(",", ""));
                            int canica = string.IsNullOrEmpty(lblValorCanica.Text) ? 0 : Convert.ToInt32(lblValorCanica.Text.Replace(",", ""));
                            int mermaVal = string.IsNullOrEmpty(lblValorMerma.Text) ? 0 : Convert.ToInt32(lblValorMerma.Text.Replace(",", ""));
                            int totalGeneral = string.IsNullOrEmpty(lblValorTotal.Text) ? 0 : Convert.ToInt32(lblValorTotal.Text.Replace(",", ""));

                            // ✅ SEMÁFOROS - AHORA CON VERDE Y SIN ANÁLISIS
                            string[] semaforos = { "PENDIENTE DE ANÁLISIS", "ROJO", "AMARILLO", "VERDE", "PRODUCTORES SIN ANALIZAR" };
                            int[] valoresSemaforos = { pendiente, rojo, amarillo, verde, sinAnalisis };
                            Color[] coloresSemaforos = {
                                Color.FromArgb(255, 255, 200),  // PENDIENTE
                                Color.FromArgb(255, 200, 200),  // ROJO
                                Color.FromArgb(255, 255, 180),  // AMARILLO
                                Color.FromArgb(200, 255, 200),  // VERDE
                                Color.FromArgb(220, 220, 220)   // SIN ANÁLISIS (GRIS)
                            };

                            for (int i = 0; i < semaforos.Length; i++)
                            {
                                int col = i + 1;
                                worksheet.Cells[rowResumen, col].Value = semaforos[i];
                                worksheet.Cells[rowResumen, col].Style.Font.Bold = true;
                                worksheet.Cells[rowResumen, col].Style.Font.Size = 10;
                                worksheet.Cells[rowResumen, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[rowResumen, col].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 174, 219));
                                worksheet.Cells[rowResumen, col].Style.Font.Color.SetColor(Color.White);
                                worksheet.Cells[rowResumen, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[rowResumen, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                worksheet.Cells[rowResumen + 1, col].Value = valoresSemaforos[i];
                                worksheet.Cells[rowResumen + 1, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[rowResumen + 1, col].Style.Fill.BackgroundColor.SetColor(coloresSemaforos[i]);
                                worksheet.Cells[rowResumen + 1, col].Style.Font.Bold = true;
                                worksheet.Cells[rowResumen + 1, col].Style.Font.Size = 12;
                                worksheet.Cells[rowResumen + 1, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[rowResumen + 1, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                worksheet.Cells[rowResumen + 1, col].Style.Numberformat.Format = "#,##0";
                            }

                            worksheet.Cells["G4"].Value = "Totales por Tamaño";
                            worksheet.Cells["G4:J4"].Merge = true;
                            worksheet.Cells["G4"].Style.Font.Bold = true;
                            worksheet.Cells["G4"].Style.Font.Size = 12;
                            worksheet.Cells["G4"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            worksheet.Cells["G4"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 174, 219));
                            worksheet.Cells["G4"].Style.Font.Color.SetColor(Color.White);
                            worksheet.Cells["G4"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            worksheet.Cells["G4:J4"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            // TAMAÑOS (solo ENTRADAS)
                            string[] tamanios = { "GRANDE", "MIXTA", "CHICA", "CANICA", "MERMA", "TOTAL" };
                            int[] valoresTamanios = { grande, mixta, chica, canica, mermaVal, totalGeneral };

                            for (int i = 0; i < tamanios.Length; i++)
                            {
                                int col = i + 7; // Ahora comienza en la columna 7
                                worksheet.Cells[rowResumen, col].Value = tamanios[i];
                                worksheet.Cells[rowResumen, col].Style.Font.Bold = true;
                                worksheet.Cells[rowResumen, col].Style.Font.Size = 10;
                                worksheet.Cells[rowResumen, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[rowResumen, col].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 174, 219));
                                worksheet.Cells[rowResumen, col].Style.Font.Color.SetColor(Color.White);
                                worksheet.Cells[rowResumen, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[rowResumen, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                worksheet.Cells[rowResumen + 1, col].Value = valoresTamanios[i];
                                worksheet.Cells[rowResumen + 1, col].Style.Font.Bold = true;
                                worksheet.Cells[rowResumen + 1, col].Style.Font.Size = 12;

                                if (tamanios[i] == "MERMA")
                                {
                                    worksheet.Cells[rowResumen + 1, col].Style.Font.Color.SetColor(Color.DarkRed);
                                }
                                else if (tamanios[i] == "TOTAL")
                                {
                                    worksheet.Cells[rowResumen + 1, col].Style.Font.Color.SetColor(Color.DarkBlue);
                                }

                                worksheet.Cells[rowResumen + 1, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[rowResumen + 1, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                worksheet.Cells[rowResumen + 1, col].Style.Numberformat.Format = "#,##0";
                            }

                            // ============================================================
                            // 📋 TABLA DETALLADA - CON LOGO Y ENTRADA INICIAL
                            // ============================================================
                            int startRow = rowResumen + 4;

                            // ✅ AGREGAR LOGO Y ENTRADA INICIAL A LOS HEADERS
                            string[] headers = { "Tipo", "Tiempo en Planta", "Lote", "Fecha Movimiento", "Productor",
                                "Logo", "Entrada Inicial",
                                "GRANDE", "MIXTA", "CHICA", "CANICA", "MERMA",
                                "Semáforo", "Descripción", "Uso", "Costo" };

                            for (int i = 0; i < headers.Length; i++)
                            {
                                int col = i + 1;
                                worksheet.Cells[startRow, col].Value = headers[i];
                                worksheet.Cells[startRow, col].Style.Font.Bold = true;
                                worksheet.Cells[startRow, col].Style.Font.Size = 11;
                                worksheet.Cells[startRow, col].Style.Font.Color.SetColor(Color.White);
                                worksheet.Cells[startRow, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[startRow, col].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 102, 178));
                                worksheet.Cells[startRow, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[startRow, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            }
                            worksheet.Row(startRow).Height = 30;

                            int row = startRow + 1;
                            int totalGrandeEntradas = 0;
                            int totalMixtaEntradas = 0;
                            int totalChicaEntradas = 0;
                            int totalCanicaEntradas = 0;
                            int totalMermaCajones = 0;
                            decimal totalCostoGeneral = 0;
                            int totalEntradas = 0;
                            int totalSalidas = 0;
                            int totalMermaRegistros = 0;

                            foreach (DataRow dr in dtDetalle.Rows)
                            {
                                string tipo = dr["tipo"].ToString();
                                int entradaInicialVal = 0;
                                int grandeVal = 0, mixtaVal = 0, chicaVal = 0, canicaVal = 0, mermaValRow = 0;
                                decimal costoVal = 0;

                                // ✅ SOLO SUMAR SI ES ENTRADA
                                if (tipo == "ENTRADA")
                                {
                                    totalEntradas++;
                                    entradaInicialVal = dr["entrada_inicial"] != DBNull.Value ? Convert.ToInt32(dr["entrada_inicial"]) : 0;
                                    grandeVal = Convert.ToInt32(dr["grande"]);
                                    mixtaVal = Convert.ToInt32(dr["mixta"]);
                                    chicaVal = Convert.ToInt32(dr["chica"]);
                                    canicaVal = Convert.ToInt32(dr["canica"]);
                                    mermaValRow = Convert.ToInt32(dr["merma"]);
                                    costoVal = dr["costo"] != DBNull.Value ? Convert.ToDecimal(dr["costo"]) : 0;

                                    totalGrandeEntradas += grandeVal;
                                    totalMixtaEntradas += mixtaVal;
                                    totalChicaEntradas += chicaVal;
                                    totalCanicaEntradas += canicaVal;
                                    totalMermaCajones += mermaValRow;
                                    totalCostoGeneral += costoVal;
                                }
                                else if (tipo == "SALIDA")
                                {
                                    totalSalidas++;
                                    entradaInicialVal = dr["entrada_inicial"] != DBNull.Value ? Convert.ToInt32(dr["entrada_inicial"]) : 0;
                                    grandeVal = Convert.ToInt32(dr["grande"]);
                                    mixtaVal = Convert.ToInt32(dr["mixta"]);
                                    chicaVal = Convert.ToInt32(dr["chica"]);
                                    canicaVal = Convert.ToInt32(dr["canica"]);
                                    costoVal = dr["costo"] != DBNull.Value ? Convert.ToDecimal(dr["costo"]) : 0;
                                    totalCostoGeneral += costoVal;
                                }
                                else if (tipo == "MERMA")
                                {
                                    totalMermaRegistros++;
                                    mermaValRow = Convert.ToInt32(dr["merma"]);
                                    totalMermaCajones += mermaValRow;
                                    costoVal = dr["costo"] != DBNull.Value ? Convert.ToDecimal(dr["costo"]) : 0;
                                    totalCostoGeneral += costoVal;
                                }

                                // Columna 1: Tipo
                                worksheet.Cells[row, 1].Value = tipo;
                                worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[row, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Columna 2: Tiempo en Planta
                                worksheet.Cells[row, 2].Value = dr["tiempo_anaquel"].ToString();
                                worksheet.Cells[row, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Columna 3: Lote
                                string loteTexto = dr["lote"].ToString();
                                if (int.TryParse(loteTexto, out int loteNumero))
                                {
                                    worksheet.Cells[row, 3].Value = loteNumero;
                                    worksheet.Cells[row, 3].Style.Numberformat.Format = "0";
                                }
                                else
                                {
                                    worksheet.Cells[row, 3].Value = loteTexto;
                                }
                                worksheet.Cells[row, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[row, 3].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Columna 4: Fecha Movimiento
                                DateTime fechaMovimiento;
                                if (DateTime.TryParse(dr["fecha_movimiento"].ToString(), out fechaMovimiento))
                                {
                                    worksheet.Cells[row, 4].Value = fechaMovimiento;
                                    worksheet.Cells[row, 4].Style.Numberformat.Format = "dd/MM/yyyy";
                                    worksheet.Cells[row, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                }
                                else
                                {
                                    worksheet.Cells[row, 4].Value = dr["fecha_movimiento"].ToString();
                                }
                                worksheet.Cells[row, 4].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Columna 5: Productor
                                worksheet.Cells[row, 5].Value = dr["productor"].ToString();
                                worksheet.Cells[row, 5].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Columna 6: Logo
                                worksheet.Cells[row, 6].Value = dr["logo"] != DBNull.Value ? dr["logo"].ToString() : "";
                                worksheet.Cells[row, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[row, 6].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Columna 7: Entrada Inicial
                                worksheet.Cells[row, 7].Value = entradaInicialVal;
                                worksheet.Cells[row, 7].Style.Numberformat.Format = "#,##0";
                                worksheet.Cells[row, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[row, 7].Style.Font.Bold = true;
                                worksheet.Cells[row, 7].Style.Font.Color.SetColor(Color.DarkBlue);
                                worksheet.Cells[row, 7].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Columnas 8-12: GRANDE, MIXTA, CHICA, CANICA, MERMA
                                int[] valores = { grandeVal, mixtaVal, chicaVal, canicaVal, mermaValRow };
                                for (int col = 8; col <= 12; col++)
                                {
                                    int idx = col - 8;
                                    worksheet.Cells[row, col].Value = valores[idx];
                                    worksheet.Cells[row, col].Style.Numberformat.Format = "#,##0";
                                    worksheet.Cells[row, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                    worksheet.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                    if (col == 12 && valores[idx] > 0)
                                    {
                                        worksheet.Cells[row, col].Style.Font.Color.SetColor(Color.DarkRed);
                                        worksheet.Cells[row, col].Style.Font.Bold = true;
                                    }
                                }

                                // Columna 13: Semáforo
                                worksheet.Cells[row, 13].Value = dr["semaforo"].ToString();
                                worksheet.Cells[row, 13].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[row, 13].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Columna 14: Descripción
                                worksheet.Cells[row, 14].Value = dr["descripcion"] != DBNull.Value ? dr["descripcion"].ToString() : "";
                                worksheet.Cells[row, 14].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Columna 15: Uso
                                worksheet.Cells[row, 15].Value = dr["uso"] != DBNull.Value ? dr["uso"].ToString() : "";
                                worksheet.Cells[row, 15].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Columna 16: Costo
                                worksheet.Cells[row, 16].Value = costoVal;
                                worksheet.Cells[row, 16].Style.Numberformat.Format = "$#,##0.00";
                                worksheet.Cells[row, 16].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                worksheet.Cells[row, 16].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                row++;
                            }

                            worksheet.Cells.AutoFitColumns();
                            package.SaveAs(new FileInfo(saveFileDialog.FileName));
                        }

                        MetroFramework.MetroMessageBox.Show(this,
                            "✅ Reporte exportado exitosamente a Excel.",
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
        // 🚪 EVENTOS
        // ================================================================

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbb_temporadas_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cbb_temporadas.SelectedValue != null)
            {
                try
                {
                    int anio = Convert.ToInt32(cbb_temporadas.SelectedValue);
                    CargarReporte();
                    CargarGridESLoteProductor();
                    CargarGridResumen();
                }
                catch
                {
                    if (cbb_temporadas.SelectedItem != null)
                    {
                        DataRowView drv = cbb_temporadas.SelectedItem as DataRowView;
                        if (drv != null)
                        {
                            int anio = Convert.ToInt32(drv["anio"]);
                            CargarReporte();
                            CargarGridESLoteProductor();
                            CargarGridResumen();
                        }
                    }
                }
            }
        }

        private void Reporte_Resumen() 
        {
            try
            {
                // ===== 1. OBTENER EL AÑO SELECCIONADO =====
                int anioSeleccionado = DateTime.Now.Year;

                if (cbb_temporadas.SelectedValue != null)
                {
                    try
                    {
                        anioSeleccionado = Convert.ToInt32(cbb_temporadas.SelectedValue);
                    }
                    catch
                    {
                        // Si falla, intentar con SelectedItem
                        if (cbb_temporadas.SelectedItem is DataRowView drv)
                        {
                            anioSeleccionado = Convert.ToInt32(drv["anio"]);
                        }
                    }
                }

                // ===== 2. CONSULTA SQL AGRUPADA =====
                string query = $@"
            SELECT 
                vr.productor,
                COALESCE(vr.ubicacion, 'SIN UBICACIÓN') AS ubicacion,
                SUM(vr.restante) AS cajones_totales,
                MAX(vr.fecha_entrada) AS fecha_ultima_entrada
            FROM v_resumen_entradas_completo vr
            WHERE vr.restante > 0
              AND vr.fecha_entrada IS NOT NULL
              AND EXTRACT(YEAR FROM vr.fecha_entrada) = {anioSeleccionado}
            GROUP BY vr.productor, COALESCE(vr.ubicacion, 'SIN UBICACIÓN')
            HAVING SUM(vr.restante) > 0
            ORDER BY vr.productor ASC, cajones_totales DESC";

                DataTable dtResumen = dbHelper.ExecuteSelectQuery(query);

                if (dtResumen == null || dtResumen.Rows.Count == 0)
                {
                    MetroFramework.MetroMessageBox.Show(this,
                        "No hay datos con saldo disponible para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // ===== 3. DIÁLOGO PARA GUARDAR =====
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                    saveFileDialog.Title = "Exportar Resumen de Cajones por Productor y Ubicación";
                    saveFileDialog.FileName = $"Resumen_Cajones_Productor_Ubicacion_{anioSeleccionado}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    if (saveFileDialog.ShowDialog() != DialogResult.OK)
                        return;

                    ExcelPackage.License.SetNonCommercialPersonal("ReporteResumen");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("RESUMEN");

                        // ===== TÍTULO =====
                        worksheet.Cells["A1"].Value = "📊 RESUMEN DE CAJONES POR PRODUCTOR Y UBICACIÓN";
                        worksheet.Cells["A1:D1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 16;
                        worksheet.Cells["A1"].Style.Font.Bold = true;
                        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                        worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                        worksheet.Row(1).Height = 35;

                        // ===== SUBTÍTULO =====
                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Usuario: {nombreUsuarioActual} | Temporada {anioSeleccionado}";
                        worksheet.Cells["A2:D2"].Merge = true;
                        worksheet.Cells["A2"].Style.Font.Size = 10;
                        worksheet.Cells["A2"].Style.Font.Italic = true;
                        worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Row(2).Height = 20;

                        // ===== ENCABEZADOS =====
                        string[] headers = { "Productor", "Ubicación", "Cajones (Saldo Actual)", "Última Entrada" };
                        int rowHeader = 4;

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
                            cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            cell.Style.WrapText = true;
                        }
                        worksheet.Row(rowHeader).Height = 30;

                        // ===== DATOS =====
                        int rowData = rowHeader + 1;
                        int totalCajones = 0;

                        foreach (DataRow row in dtResumen.Rows)
                        {
                            string productor = row["productor"]?.ToString() ?? "";
                            string ubicacion = row["ubicacion"]?.ToString() ?? "";
                            int cajones = row["cajones_totales"] != DBNull.Value ? Convert.ToInt32(row["cajones_totales"]) : 0;
                            DateTime? fechaUltima = row["fecha_ultima_entrada"] != DBNull.Value
                                ? Convert.ToDateTime(row["fecha_ultima_entrada"])
                                : (DateTime?)null;

                            totalCajones += cajones;

                            // Productor
                            worksheet.Cells[rowData, 1].Value = productor;
                            worksheet.Cells[rowData, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            // Ubicación
                            worksheet.Cells[rowData, 2].Value = ubicacion;
                            worksheet.Cells[rowData, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            // Cajones
                            worksheet.Cells[rowData, 3].Value = cajones;
                            worksheet.Cells[rowData, 3].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[rowData, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            worksheet.Cells[rowData, 3].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            // Última entrada
                            if (fechaUltima.HasValue)
                            {
                                worksheet.Cells[rowData, 4].Value = fechaUltima.Value;
                                worksheet.Cells[rowData, 4].Style.Numberformat.Format = "dd/MM/yyyy";
                                worksheet.Cells[rowData, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }
                            else
                            {
                                worksheet.Cells[rowData, 4].Value = "N/A";
                                worksheet.Cells[rowData, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }
                            worksheet.Cells[rowData, 4].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            rowData++;
                        }

                        // ===== FILA DE TOTALES =====
                        rowData++;

                        worksheet.Cells[rowData, 1].Value = "TOTAL";
                        worksheet.Cells[rowData, 1].Style.Font.Bold = true;
                        worksheet.Cells[rowData, 1].Style.Font.Size = 12;
                        worksheet.Cells[rowData, 2].Value = $"Registros: {dtResumen.Rows.Count}";
                        worksheet.Cells[rowData, 2].Style.Font.Bold = true;
                        worksheet.Cells[rowData, 3].Value = totalCajones;
                        worksheet.Cells[rowData, 3].Style.Font.Bold = true;
                        worksheet.Cells[rowData, 3].Style.Font.Size = 12;
                        worksheet.Cells[rowData, 3].Style.Numberformat.Format = "#,##0";
                        worksheet.Cells[rowData, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells[rowData, 3].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[rowData, 3].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 200));

                        for (int col = 1; col <= 4; col++)
                        {
                            worksheet.Cells[rowData, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        // ===== AJUSTAR COLUMNAS =====
                        worksheet.Column(1).Width = 35; // Productor
                        worksheet.Column(2).Width = 25; // Ubicación
                        worksheet.Column(3).Width = 22; // Cajones
                        worksheet.Column(4).Width = 18; // Fecha

                        // ===== CONGELAR ENCABEZADO =====
                        worksheet.View.FreezePanes(rowHeader + 1, 1);

                        // ===== GUARDAR =====
                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroFramework.MetroMessageBox.Show(this,
                        "✅ Resumen exportado correctamente a Excel.",
                        "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this,
                    $"Error al exportar resumen: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            switch (metroTabControl_grids.SelectedIndex)
            {
                case 0: // Entradas/Salidas General
                    export_E_S_General();
                    break;

                case 1: // Resumen por Productor
                    Reporte_Resumen();
                    break;

                case 2: // Entradas/Salidas por Lote y Productor
                    ExportarGridESLoteProductorExcel();
                    break;

                default:
                    MetroFramework.MetroMessageBox.Show(this,
                        "Seleccione una pestaña válida.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }
        // ================================================================
        // 📊 CARGAR GRID E/S POR LOTE Y PRODUCTOR
        // ================================================================
        private void CargarGridESLoteProductor()
        {
            try
            {
                // ===== 1. OBTENER AÑO SELECCIONADO =====
                int anioSeleccionado = DateTime.Now.Year;

                if (cbb_temporadas.SelectedValue != null)
                {
                    try { anioSeleccionado = Convert.ToInt32(cbb_temporadas.SelectedValue); }
                    catch
                    {
                        if (cbb_temporadas.SelectedItem is DataRowView drv)
                            anioSeleccionado = Convert.ToInt32(drv["anio"]);
                    }
                }

                // ===== 2. CONSULTA cajones de entrada y salida de refrigeracion industrial =====
                string query = $@"
            SELECT 
    m.lote,
    p.nombre AS productor,
    SUM(m.entrada_cajones) AS entrada_inicial,
    COUNT(*) AS entradas,
    (
        COALESCE(
            (SELECT COUNT(*) 
             FROM ordenes_salida_detalle osd 
             WHERE osd.lote = m.lote), 0
        )
        +
        COALESCE(
            (SELECT COUNT(*) 
             FROM salidas_merma sm 
             WHERE sm.lote = m.lote AND sm.activo = true), 0
        )
    ) AS salidas,
    (
        COALESCE(
            (SELECT SUM(osd.cantidad_cajones) 
             FROM ordenes_salida_detalle osd 
             WHERE osd.lote = m.lote), 0
        )
        +
        COALESCE(
            (SELECT SUM(sm.cantidad_cajones) 
             FROM salidas_merma sm 
             WHERE sm.lote = m.lote AND sm.activo = true), 0
        )
    ) AS total_cajones_salidos,
    SUM(vr.restante) AS inventario_final,
    MAX(m.semaforo) AS semaforo,
    COALESCE(MAX(m.costo), 0) AS costo
FROM materia_prima_entrada m
LEFT JOIN cat_productores p ON m.id_productor = p.id_productor
INNER JOIN v_resumen_entradas_completo vr ON m.id_entrada = vr.id_entrada
WHERE EXTRACT(YEAR FROM m.fecha_entrada) = {anioSeleccionado}
  AND m.eliminado_por IS NULL
  AND m.entrada_cajones > 0
GROUP BY m.lote, p.nombre
ORDER BY m.lote DESC;";

                DataTable dtESLoteProductor = dbHelper.ExecuteSelectQuery(query);

                if (dtESLoteProductor != null && dtESLoteProductor.Rows.Count > 0)
                {
                    grid_E_S_Lote_Productor.DataSource = dtESLoteProductor;
                    ConfigurarColumnasGridESLoteProductor();
                }
                else
                {
                    grid_E_S_Lote_Productor.DataSource = null;
                    grid_E_S_Lote_Productor.Rows.Clear();
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this,
                    $"Error al cargar grid E/S por Lote y Productor: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ================================================================
        // 🔧 CONFIGURAR COLUMNAS DEL GRID E/S POR LOTE Y PRODUCTOR
        // ================================================================
        private void ConfigurarColumnasGridESLoteProductor()
        {
            try
            {
                grid_E_S_Lote_Productor.Columns.Clear();

                // ✅ Columnas alineadas EXACTAMENTE con la consulta actual:
                // lote, productor, entrada_inicial, entradas, salidas,
                // inventario_final, semaforo, costo
                var columns = new (string name, string header, string property, int width, bool numeric)[]
                {
            ("lote",             "Lote",             "lote",             100, false),
            ("productor",        "Productor",        "productor",        220, false),
            ("entrada_inicial",  "Cajones Iniciales",  "entrada_inicial",  120, true),
            ("total_cajones_salidos",  "Cajones Salidos",  "total_cajones_salidos",  120, true),
            ("entradas",         "N° Entradas",         "entradas",         100, true),
            ("salidas",          "N° Salidas",          "salidas",          100, true),
            ("inventario_final", "Inventario Final", "inventario_final", 110, true),
            ("semaforo",         "Semáforo",         "semaforo",         160, false),
            ("costo",            "Costo",            "costo",            80, true)
                };

                foreach (var col in columns)
                {
                    DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                    column.Name = col.name;
                    column.HeaderText = col.header;
                    column.DataPropertyName = col.property;
                    column.Width = col.width;
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    // ✅ Formato para columnas numéricas
                    if (col.numeric)
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                        if (col.name == "costo")
                            column.DefaultCellStyle.Format = "C2";
                        else
                            column.DefaultCellStyle.Format = "N0";
                    }

                    // ✅ Lote: centrado y negrita
                    if (col.name == "lote")
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        column.DefaultCellStyle.Font = new Font(grid_E_S_Lote_Productor.Font, FontStyle.Bold);
                    }

                    // ✅ Entrada Inicial: verde y negrita
                    if (col.name == "entrada_inicial")
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        column.DefaultCellStyle.Font = new Font(grid_E_S_Lote_Productor.Font, FontStyle.Bold);
                        column.DefaultCellStyle.ForeColor = Color.DarkGreen;
                    }

                    // ✅ Salidas: rojo
                    if (col.name == "salidas")
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        column.DefaultCellStyle.ForeColor = Color.DarkRed;
                    }

                    // ✅ Inventario Final: azul y negrita
                    if (col.name == "inventario_final")
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        column.DefaultCellStyle.Font = new Font(grid_E_S_Lote_Productor.Font, FontStyle.Bold);
                        column.DefaultCellStyle.ForeColor = Color.DarkBlue;
                    }

                    // ✅ Semáforo: centrado
                    if (col.name == "semaforo")
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    grid_E_S_Lote_Productor.Columns.Add(column);
                }

                grid_E_S_Lote_Productor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configurando grid E/S: {ex.Message}");
            }
        }
        // ================================================================
        // 📊 EXPORTAR GRID E/S POR LOTE Y PRODUCTOR A EXCEL
        // ================================================================
        private void ExportarGridESLoteProductorExcel()
        {
            try
            {
                if (grid_E_S_Lote_Productor.Rows.Count == 0)
                {
                    MetroFramework.MetroMessageBox.Show(this,
                        "No hay datos para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int anioSeleccionado = DateTime.Now.Year;
                if (cbb_temporadas.SelectedValue != null)
                {
                    try { anioSeleccionado = Convert.ToInt32(cbb_temporadas.SelectedValue); }
                    catch
                    {
                        if (cbb_temporadas.SelectedItem is DataRowView drv)
                            anioSeleccionado = Convert.ToInt32(drv["anio"]);
                    }
                }

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                    saveFileDialog.Title = "Exportar E/S por Lote y Productor";
                    saveFileDialog.FileName = $"Entradas_Salidas_Lote_Productor_{anioSeleccionado}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    if (saveFileDialog.ShowDialog() != DialogResult.OK)
                        return;

                    ExcelPackage.License.SetNonCommercialPersonal("ReporteResumen");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("E_S_LOTE_PRODUCTOR");

                        // ============================================================
                        // 📌 TÍTULO  (9 columnas: A1:I1)
                        // ============================================================
                        worksheet.Cells["A1"].Value = "📊 ENTRADAS / SALIDAS POR LOTE Y PRODUCTOR";
                        worksheet.Cells["A1:I1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 16;
                        worksheet.Cells["A1"].Style.Font.Bold = true;
                        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                        worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                        worksheet.Row(1).Height = 35;

                        // ============================================================
                        // 📌 SUBTÍTULO
                        // ============================================================
                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Usuario: {nombreUsuarioActual} | Temporada {anioSeleccionado}";
                        worksheet.Cells["A2:I2"].Merge = true;
                        worksheet.Cells["A2"].Style.Font.Size = 10;
                        worksheet.Cells["A2"].Style.Font.Italic = true;
                        worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Row(2).Height = 20;

                        // ============================================================
                        // 📌 ENCABEZADOS  (9 columnas)
                        // ============================================================
                        string[] headers = {
                    "Lote", "Productor", "Cajones Iniciales",
                    "Cajones Salidos", "N° Entradas", "N° Salidas",
                    "Inventario Final", "Semáforo", "Costo"
                };
                        int rowHeader = 4;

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
                            cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            cell.Style.WrapText = true;
                        }
                        worksheet.Row(rowHeader).Height = 30;

                        // ============================================================
                        // 📌 DATOS
                        // ============================================================
                        int rowData = rowHeader + 1;
                        int totalEntradaInicial = 0;
                        int totalCajonesSalidos = 0;
                        int totalEntradas = 0;
                        int totalSalidas = 0;
                        int totalInventarioFinal = 0;
                        //decimal totalCosto = 0;

                        DataTable dt = (DataTable)grid_E_S_Lote_Productor.DataSource;

                        foreach (DataRow row in dt.Rows)
                        {
                            string lote = row["lote"]?.ToString() ?? "";
                            string productor = row["productor"]?.ToString() ?? "";
                            int entradaInicial = row["entrada_inicial"] != DBNull.Value ? Convert.ToInt32(row["entrada_inicial"]) : 0;
                            int cajonesSalidos = row["total_cajones_salidos"] != DBNull.Value ? Convert.ToInt32(row["total_cajones_salidos"]) : 0;
                            int entradas = row["entradas"] != DBNull.Value ? Convert.ToInt32(row["entradas"]) : 0;
                            int salidas = row["salidas"] != DBNull.Value ? Convert.ToInt32(row["salidas"]) : 0;
                            int inventarioFinal = row["inventario_final"] != DBNull.Value ? Convert.ToInt32(row["inventario_final"]) : 0;
                            string semaforo = row["semaforo"]?.ToString() ?? "";
                            decimal costo = row["costo"] != DBNull.Value ? Convert.ToDecimal(row["costo"]) : 0;

                            totalEntradaInicial += entradaInicial;
                            totalCajonesSalidos += cajonesSalidos;
                            totalEntradas += entradas;
                            totalSalidas += salidas;
                            totalInventarioFinal += inventarioFinal;
                           // totalCosto = costo;

                            // Col 1: Lote
                            worksheet.Cells[rowData, 1].Value = lote;
                            worksheet.Cells[rowData, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            worksheet.Cells[rowData, 1].Style.Font.Bold = true;
                            worksheet.Cells[rowData, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            // Col 2: Productor
                            worksheet.Cells[rowData, 2].Value = productor;
                            worksheet.Cells[rowData, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            // Col 3: Cajones Iniciales
                            worksheet.Cells[rowData, 3].Value = entradaInicial;
                            worksheet.Cells[rowData, 3].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[rowData, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            worksheet.Cells[rowData, 3].Style.Font.Bold = true;
                            worksheet.Cells[rowData, 3].Style.Font.Color.SetColor(Color.DarkGreen);
                            worksheet.Cells[rowData, 3].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            // Col 4: Cajones Salidos
                            worksheet.Cells[rowData, 4].Value = cajonesSalidos;
                            worksheet.Cells[rowData, 4].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[rowData, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            worksheet.Cells[rowData, 4].Style.Font.Bold = true;
                            worksheet.Cells[rowData, 4].Style.Font.Color.SetColor(Color.DarkRed);
                            worksheet.Cells[rowData, 4].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            // Col 5: N° Entradas
                            worksheet.Cells[rowData, 5].Value = entradas;
                            worksheet.Cells[rowData, 5].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[rowData, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            worksheet.Cells[rowData, 5].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            // Col 6: N° Salidas
                            worksheet.Cells[rowData, 6].Value = salidas;
                            worksheet.Cells[rowData, 6].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[rowData, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            worksheet.Cells[rowData, 6].Style.Font.Color.SetColor(Color.DarkRed);
                            worksheet.Cells[rowData, 6].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            // Col 7: Inventario Final
                            worksheet.Cells[rowData, 7].Value = inventarioFinal;
                            worksheet.Cells[rowData, 7].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[rowData, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            worksheet.Cells[rowData, 7].Style.Font.Bold = true;
                            worksheet.Cells[rowData, 7].Style.Font.Color.SetColor(Color.DarkBlue);
                            worksheet.Cells[rowData, 7].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            // Col 8: Semáforo
                            worksheet.Cells[rowData, 8].Value = semaforo;
                            worksheet.Cells[rowData, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            worksheet.Cells[rowData, 8].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            // Col 9: Costo
                            worksheet.Cells[rowData, 9].Value = costo;
                            worksheet.Cells[rowData, 9].Style.Numberformat.Format = "$#,##0.00";
                            worksheet.Cells[rowData, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            worksheet.Cells[rowData, 9].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            rowData++;
                        }

                        // ============================================================
                        // 📌 FILA DE TOTALES
                        // ============================================================
                        rowData++;

                        worksheet.Cells[rowData, 1].Value = "TOTAL";
                        worksheet.Cells[rowData, 1].Style.Font.Bold = true;
                        worksheet.Cells[rowData, 1].Style.Font.Size = 12;
                        worksheet.Cells[rowData, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                        worksheet.Cells[rowData, 2].Value = $"Registros: {dt.Rows.Count}";
                        worksheet.Cells[rowData, 2].Style.Font.Bold = true;

                        worksheet.Cells[rowData, 3].Value = totalEntradaInicial;
                        worksheet.Cells[rowData, 3].Style.Numberformat.Format = "#,##0";
                        worksheet.Cells[rowData, 3].Style.Font.Bold = true;
                        worksheet.Cells[rowData, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells[rowData, 3].Style.Font.Color.SetColor(Color.DarkGreen);

                        worksheet.Cells[rowData, 4].Value = totalCajonesSalidos;
                        worksheet.Cells[rowData, 4].Style.Numberformat.Format = "#,##0";
                        worksheet.Cells[rowData, 4].Style.Font.Bold = true;
                        worksheet.Cells[rowData, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells[rowData, 4].Style.Font.Color.SetColor(Color.DarkRed);
                        worksheet.Cells[rowData, 4].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[rowData, 4].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 220, 220));

                        worksheet.Cells[rowData, 5].Value = totalEntradas;
                        worksheet.Cells[rowData, 5].Style.Numberformat.Format = "#,##0";
                        worksheet.Cells[rowData, 5].Style.Font.Bold = true;
                        worksheet.Cells[rowData, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                        worksheet.Cells[rowData, 6].Value = totalSalidas;
                        worksheet.Cells[rowData, 6].Style.Numberformat.Format = "#,##0";
                        worksheet.Cells[rowData, 6].Style.Font.Bold = true;
                        worksheet.Cells[rowData, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells[rowData, 6].Style.Font.Color.SetColor(Color.DarkRed);

                        worksheet.Cells[rowData, 7].Value = totalInventarioFinal;
                        worksheet.Cells[rowData, 7].Style.Numberformat.Format = "#,##0";
                        worksheet.Cells[rowData, 7].Style.Font.Bold = true;
                        worksheet.Cells[rowData, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells[rowData, 7].Style.Font.Color.SetColor(Color.DarkBlue);
                        worksheet.Cells[rowData, 7].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[rowData, 7].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 200));

                        //worksheet.Cells[rowData, 9].Value = totalCosto;
                        //worksheet.Cells[rowData, 9].Style.Numberformat.Format = "$#,##0.00";
                        //worksheet.Cells[rowData, 9].Style.Font.Bold = true;
                        //worksheet.Cells[rowData, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                        // Bordes a toda la fila de totales (7 columnas)
                        for (int col = 1; col <= 7; col++)
                            worksheet.Cells[rowData, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        // ============================================================
                        // 📌 AJUSTAR COLUMNAS AUTOMÁTICAMENTE
                        // ============================================================
                        worksheet.Cells.AutoFitColumns(12);

                        // Limitar anchos máximos para columnas con textos muy largos
                        worksheet.Column(2).Width = Math.Min(worksheet.Column(2).Width, 40);  // Productor
                        worksheet.Column(8).Width = Math.Min(worksheet.Column(8).Width, 35);  // Semáforo

                        // ============================================================
                        // 📌 CONGELAR ENCABEZADO
                        // ============================================================
                        worksheet.View.FreezePanes(rowHeader + 1, 1);

                        // ============================================================
                        // 📌 GUARDAR
                        // ============================================================
                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroFramework.MetroMessageBox.Show(this,
                        "✅ Reporte exportado correctamente.",
                        "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this,
                    $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ================================================================
        // 📊 CARGAR GRID RESUMEN POR PRODUCTOR Y UBICACIÓN
        // ================================================================
        private void CargarGridResumen()
        {
            try
            {
                // ===== 1. OBTENER AÑO SELECCIONADO =====
                int anioSeleccionado = DateTime.Now.Year;

                if (cbb_temporadas.SelectedValue != null)
                {
                    try
                    {
                        anioSeleccionado = Convert.ToInt32(cbb_temporadas.SelectedValue);
                    }
                    catch
                    {
                        if (cbb_temporadas.SelectedItem is DataRowView drv)
                            anioSeleccionado = Convert.ToInt32(drv["anio"]);
                    }
                }

                // ===== 2. CONSULTA SQL =====
                string query = $@"
            SELECT 
                vr.productor,
                COALESCE(vr.ubicacion, 'SIN UBICACIÓN') AS ubicacion,
                SUM(vr.restante) AS cajones_totales,
                MAX(vr.fecha_entrada) AS fecha_ultima_entrada
            FROM v_resumen_entradas_completo vr
            WHERE vr.restante > 0
              AND vr.fecha_entrada IS NOT NULL
              AND EXTRACT(YEAR FROM vr.fecha_entrada) = {anioSeleccionado}
            GROUP BY vr.productor, COALESCE(vr.ubicacion, 'SIN UBICACIÓN')
            HAVING SUM(vr.restante) > 0
            ORDER BY vr.productor ASC, cajones_totales DESC";

                DataTable dtResumen = dbHelper.ExecuteSelectQuery(query);

                if (dtResumen != null && dtResumen.Rows.Count > 0)
                {
                    grid_resumen.DataSource = dtResumen;
                    ConfigurarColumnasGridResumen();
                }
                else
                {
                    grid_resumen.DataSource = null;
                    grid_resumen.Rows.Clear();
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this,
                    $"Error al cargar resumen por productor: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // 🔧 CONFIGURAR COLUMNAS DEL GRID RESUMEN
        // ================================================================
        private void ConfigurarColumnasGridResumen()
        {
            try
            {
                grid_resumen.Columns.Clear();

                var columns = new (string name, string header, string property, int width, bool numeric)[]
                {
            ("productor",             "Productor",         "productor",             300, false),
            ("ubicacion",             "Ubicación",         "ubicacion",             250, false),
            ("cajones_totales",       "Cajones Disponibles","cajones_totales",       150, true),
            ("fecha_ultima_entrada",  "Última Entrada",    "fecha_ultima_entrada",  150, false)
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
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        column.DefaultCellStyle.Format = "N0";
                        column.DefaultCellStyle.Font = new Font(grid_resumen.Font, FontStyle.Bold);
                        column.DefaultCellStyle.ForeColor = Color.DarkBlue;
                    }

                    // ✅ Formato especial para fecha
                    if (col.name == "fecha_ultima_entrada")
                    {
                        column.DefaultCellStyle.Format = "dd/MM/yyyy";
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    // ✅ Productor: negrita
                    if (col.name == "productor")
                    {
                        column.DefaultCellStyle.Font = new Font(grid_resumen.Font, FontStyle.Bold);
                    }

                    grid_resumen.Columns.Add(column);
                }

                grid_resumen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configurando grid_resumen: {ex.Message}");
            }
        }
    }
}