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
            // ✅ Seleccionar la temporada activa por defecto
            SeleccionarTemporadaActiva();
            CargarReporte();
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
                    // Buscar la temporada activa
                    foreach (DataRow row in dtTemporadas.Rows)
                    {
                        if (Convert.ToBoolean(row["activo"]))
                        {
                            cbb_temporadas.SelectedValue = Convert.ToInt32(row["id_temporada"]);
                            return;
                        }
                    }

                    // Si no hay temporada activa, seleccionar la más reciente
                    cbb_temporadas.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al seleccionar temporada activa: {ex.Message}");
            }
        }

        // ================================================================
        // 📊 CARGA DE REPORTE POR TEMPORADA (ACTUALIZADO CON ÓRDENES DE SALIDA)
        // ================================================================

        private void CargarReporte()
        {
            try
            {
                // ✅ OBTENER LA TEMPORADA SELECCIONADA
                int? idTemporadaSeleccionada = null;
                DateTime fechaInicioTemporada;
                DateTime fechaFinTemporada;

                if (cbb_temporadas.SelectedValue != null && cbb_temporadas.SelectedValue is int)
                {
                    idTemporadaSeleccionada = (int)cbb_temporadas.SelectedValue;

                    string queryFechas = @"
                SELECT fecha_inicio, fecha_fin 
                FROM cat_temporadas 
                WHERE id_temporada = @id_temporada";

                    Npgsql.NpgsqlParameter[] parameters = new Npgsql.NpgsqlParameter[]
                    {
                new Npgsql.NpgsqlParameter("@id_temporada", NpgsqlTypes.NpgsqlDbType.Integer)
                    { Value = idTemporadaSeleccionada }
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

                string filtroTemporada = $@"
            AND m.fecha_entrada >= '{fechaInicioTemporada:yyyy-MM-dd}' 
            AND m.fecha_entrada <= '{fechaFinTemporada:yyyy-MM-dd}'";

                // ============================================================
                // SEMÁFOROS (sin cambios)
                // ============================================================
                string querySemaforos = $@"
            SELECT 
                COALESCE(SUM(CASE WHEN semaforo = 'EN ESPERA DE ANALISIS' THEN entrada_cajones ELSE 0 END), 0) AS pendiente,
                COALESCE(SUM(CASE WHEN semaforo = 'ROJO' THEN entrada_cajones ELSE 0 END), 0) AS rojo,
                COALESCE(SUM(CASE WHEN semaforo = 'NARANJA' THEN entrada_cajones ELSE 0 END), 0) AS naranja,
                COALESCE(SUM(CASE WHEN semaforo = 'AMARILLO' THEN entrada_cajones ELSE 0 END), 0) AS amarillo
            FROM materia_prima_entrada m
            WHERE 1=1 {filtroTemporada}";

                DataTable dtSemaforos = dbHelper.ExecuteSelectQuery(querySemaforos);

                if (dtSemaforos != null && dtSemaforos.Rows.Count > 0)
                {
                    lblValorPendiente.Text = dtSemaforos.Rows[0]["pendiente"].ToString();
                    lblValorRojo.Text = dtSemaforos.Rows[0]["rojo"].ToString();
                    lblValorNaranja.Text = dtSemaforos.Rows[0]["naranja"].ToString();
                    lblValorAmarillo.Text = dtSemaforos.Rows[0]["amarillo"].ToString();
                }

                // ============================================================
                // TAMAÑOS (sin cambios)
                // ============================================================
                string queryTamanios = $@"
            SELECT 
                COALESCE(SUM(CASE WHEN tamanio = 'GRANDE' THEN entrada_cajones ELSE 0 END), 0) AS grande,
                COALESCE(SUM(CASE WHEN tamanio = 'MIXTA' THEN entrada_cajones ELSE 0 END), 0) AS mixta,
                COALESCE(SUM(CASE WHEN tamanio = 'CHICA' THEN entrada_cajones ELSE 0 END), 0) AS chica,
                COALESCE(SUM(CASE WHEN tamanio = 'CANICA' THEN entrada_cajones ELSE 0 END), 0) AS canica
            FROM materia_prima_entrada m
            WHERE 1=1 {filtroTemporada}";

                DataTable dtTamanios = dbHelper.ExecuteSelectQuery(queryTamanios);

                if (dtTamanios != null && dtTamanios.Rows.Count > 0)
                {
                    lblValorGrande.Text = dtTamanios.Rows[0]["grande"].ToString();
                    lblValorMixta.Text = dtTamanios.Rows[0]["mixta"].ToString();
                    lblValorChica.Text = dtTamanios.Rows[0]["chica"].ToString();
                    lblValorCanica.Text = dtTamanios.Rows[0]["canica"].ToString();
                }

                // ============================================================
                // MERMA (sin cambios)
                // ============================================================
                string queryMerma = $@"
            SELECT COALESCE(SUM(sm.cantidad_cajones), 0) AS total_merma
            FROM salidas_merma sm
            INNER JOIN materia_prima_entrada m ON sm.id_entrada_materia_prima = m.id_entrada
            WHERE 1=1 {filtroTemporada}
              AND sm.activo = true";

                DataTable dtMerma = dbHelper.ExecuteSelectQuery(queryMerma);

                if (dtMerma != null && dtMerma.Rows.Count > 0)
                {
                    lblValorMerma.Text = dtMerma.Rows[0]["total_merma"].ToString();
                }

                // ============================================================
                // TOTAL (sin cambios)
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
                // ✅ TABLA DETALLADA (ACTUALIZADA CON ÓRDENES DE SALIDA)
                // ============================================================
                string queryDetalle = $@"
            SELECT 
                (CURRENT_DATE - m.fecha_entrada) || ' días' AS tiempo_anaquel,
                m.lote,
                p.nombre AS productor,
                m.fecha_entrada,
                COALESCE(SUM(CASE WHEN m.tamanio = 'GRANDE' THEN m.entrada_cajones ELSE 0 END), 0) AS grande,
                COALESCE(SUM(CASE WHEN m.tamanio = 'MIXTA' THEN m.entrada_cajones ELSE 0 END), 0) AS mixta,
                COALESCE(SUM(CASE WHEN m.tamanio = 'CHICA' THEN m.entrada_cajones ELSE 0 END), 0) AS chica,
                COALESCE(SUM(CASE WHEN m.tamanio = 'CANICA' THEN m.entrada_cajones ELSE 0 END), 0) AS canica,
                COALESCE(
                    (SELECT SUM(sm.cantidad_cajones) 
                     FROM salidas_merma sm 
                     WHERE sm.id_entrada_materia_prima = m.id_entrada 
                       AND sm.activo = true), 0
                ) AS merma,
                -- ✅ NUEVO: Órdenes de salida
                COALESCE(
                    (SELECT SUM(osd.cantidad_cajones) 
                     FROM ordenes_salida_detalle osd 
                     WHERE osd.id_entrada_materia_prima = m.id_entrada), 0
                ) AS ordenes_salida,
                m.semaforo,
                m.observaciones AS descripcion,
                m.sugerencia_produccion AS uso
            FROM materia_prima_entrada m
            LEFT JOIN cat_productores p ON m.id_productor = p.id_productor
            WHERE 1=1 {filtroTemporada}
            GROUP BY m.id_entrada, m.fecha_entrada, m.lote, p.nombre, m.semaforo, m.observaciones, m.sugerencia_produccion
            HAVING 
                -- ✅ Restante considerando todas las salidas (requisiciones, merma, órdenes de salida)
                (m.entrada_cajones - 
                    COALESCE(
                        (SELECT SUM(rmpd.cantidad_cajones) 
                         FROM requisiciones_materia_prima_detalle rmpd 
                         WHERE rmpd.id_entrada_materia_prima = m.id_entrada), 0
                    ) - 
                    COALESCE(
                        (SELECT SUM(sm.cantidad_cajones) 
                         FROM salidas_merma sm 
                         WHERE sm.id_entrada_materia_prima = m.id_entrada 
                           AND sm.activo = true), 0
                    ) - 
                    COALESCE(
                        (SELECT SUM(osd.cantidad_cajones) 
                         FROM ordenes_salida_detalle osd 
                         WHERE osd.id_entrada_materia_prima = m.id_entrada), 0
                    )
                ) > 0
                -- ✅ O que tenga merma acumulada (para mostrar entradas que ya se terminaron pero tuvieron merma)
                OR COALESCE(
                    (SELECT SUM(sm.cantidad_cajones) 
                     FROM salidas_merma sm 
                     WHERE sm.id_entrada_materia_prima = m.id_entrada 
                       AND sm.activo = true), 0
                ) > 0
            ORDER BY m.fecha_entrada DESC";

                dtDetalle = dbHelper.ExecuteSelectQuery(queryDetalle);

                if (dtDetalle != null && dtDetalle.Rows.Count > 0)
                {
                    gridDetalle.DataSource = dtDetalle;
                    ConfigurarColumnasDetalle();

                    // ✅ Agregar columna "Órdenes" si no existe
                    //if (gridDetalle.Columns["ordenes_salida"] == null)
                    //{
                    //    gridDetalle.Columns.Add(new DataGridViewTextBoxColumn
                    //    {
                    //        Name = "ordenes_salida",
                    //        HeaderText = "Órdenes",
                    //        DataPropertyName = "ordenes_salida",
                    //        FillWeight = 5,
                    //        DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
                    //    });
                    //}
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
                    ("tiempo_anaquel", "Tiempo en Planta", "tiempo_anaquel", 120, false),
                    ("lote", "Lote", "lote", 100, false),
                    ("productor", "Productor", "productor", 150, false),
                    ("grande", "GRANDE", "grande", 80, true),
                    ("mixta", "MIXTA", "mixta", 80, true),
                    ("chica", "CHICA", "chica", 80, true),
                    ("canica", "CANICA", "canica", 80, true),
                    ("merma", "MERMA", "merma", 80, true),
                    ("semaforo", "Semáforo", "semaforo", 100, false),
                    ("descripcion", "Descripción", "descripcion", 150, false),
                    ("uso", "Uso", "uso", 100, false)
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

        private void btnExportarExcel_Click(object sender, EventArgs e)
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
                    saveFileDialog.FileName = $"Reporte_Resumen_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        // ✅ CONFIGURAR LICENCIA DE EPPlus
                        ExcelPackage.License.SetNonCommercialPersonal("ReporteResumen");

                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("RESUMEN");

                            // ============================================================
                            // 📌 TÍTULO PRINCIPAL
                            // ============================================================
                            worksheet.Cells["A1"].Value = "📦 INVENTARIO DE MATERIA PRIMA";
                            worksheet.Cells["A1:L1"].Merge = true;
                            worksheet.Cells["A1"].Style.Font.Size = 18;
                            worksheet.Cells["A1"].Style.Font.Bold = true;
                            worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                            worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                            worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            worksheet.Row(1).Height = 35;

                            // Subtítulo con información de la temporada
                            string nombreTemporada = cbb_temporadas.Text;
                            worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Usuario: {nombreUsuarioActual} | Temporada: {nombreTemporada}";
                            worksheet.Cells["A2:L2"].Merge = true;
                            worksheet.Cells["A2"].Style.Font.Size = 10;
                            worksheet.Cells["A2"].Style.Font.Italic = true;
                            worksheet.Row(2).Height = 20;

                            // ============================================================
                            // 📊 SEMÁFOROS Y TAMAÑOS
                            // ============================================================
                            int rowResumen = 4;

                            // ✅ OBTENER VALORES COMO NÚMEROS (limpiando comas)
                            int pendiente = string.IsNullOrEmpty(lblValorPendiente.Text) ? 0 : Convert.ToInt32(lblValorPendiente.Text.Replace(",", ""));
                            int rojo = string.IsNullOrEmpty(lblValorRojo.Text) ? 0 : Convert.ToInt32(lblValorRojo.Text.Replace(",", ""));
                            int naranja = string.IsNullOrEmpty(lblValorNaranja.Text) ? 0 : Convert.ToInt32(lblValorNaranja.Text.Replace(",", ""));
                            int amarillo = string.IsNullOrEmpty(lblValorAmarillo.Text) ? 0 : Convert.ToInt32(lblValorAmarillo.Text.Replace(",", ""));

                            int grande = string.IsNullOrEmpty(lblValorGrande.Text) ? 0 : Convert.ToInt32(lblValorGrande.Text.Replace(",", ""));
                            int mixta = string.IsNullOrEmpty(lblValorMixta.Text) ? 0 : Convert.ToInt32(lblValorMixta.Text.Replace(",", ""));
                            int chica = string.IsNullOrEmpty(lblValorChica.Text) ? 0 : Convert.ToInt32(lblValorChica.Text.Replace(",", ""));
                            int canica = string.IsNullOrEmpty(lblValorCanica.Text) ? 0 : Convert.ToInt32(lblValorCanica.Text.Replace(",", ""));
                            int mermaVal = string.IsNullOrEmpty(lblValorMerma.Text) ? 0 : Convert.ToInt32(lblValorMerma.Text.Replace(",", ""));
                            int totalGeneral = string.IsNullOrEmpty(lblValorTotal.Text) ? 0 : Convert.ToInt32(lblValorTotal.Text.Replace(",", ""));

                            // ============================================================
                            // SEMÁFOROS
                            // ============================================================
                            string[] semaforos = { "PENDIENTE", "ROJO", "NARANJA", "AMARILLO" };
                            int[] valoresSemaforos = { pendiente, rojo, naranja, amarillo };
                            Color[] coloresSemaforos = {
                                Color.FromArgb(255, 255, 200),
                                Color.FromArgb(255, 200, 200),
                                Color.FromArgb(255, 220, 180),
                                Color.FromArgb(255, 255, 180)
                            };

                            for (int i = 0; i < semaforos.Length; i++)
                            {
                                int col = i + 1;

                                // Encabezado
                                worksheet.Cells[rowResumen, col].Value = semaforos[i];
                                worksheet.Cells[rowResumen, col].Style.Font.Bold = true;
                                worksheet.Cells[rowResumen, col].Style.Font.Size = 10;
                                worksheet.Cells[rowResumen, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[rowResumen, col].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 174, 219));
                                worksheet.Cells[rowResumen, col].Style.Font.Color.SetColor(Color.White);
                                worksheet.Cells[rowResumen, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[rowResumen, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Valor como número
                                worksheet.Cells[rowResumen + 1, col].Value = valoresSemaforos[i];
                                worksheet.Cells[rowResumen + 1, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[rowResumen + 1, col].Style.Fill.BackgroundColor.SetColor(coloresSemaforos[i]);
                                worksheet.Cells[rowResumen + 1, col].Style.Font.Bold = true;
                                worksheet.Cells[rowResumen + 1, col].Style.Font.Size = 12;
                                worksheet.Cells[rowResumen + 1, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[rowResumen + 1, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                worksheet.Cells[rowResumen + 1, col].Style.Numberformat.Format = "#,##0";
                            }

                            // ============================================================
                            // TAMAÑOS
                            // ============================================================
                            string[] tamanios = { "GRANDE", "MIXTA", "CHICA", "CANICA", "MERMA", "TOTAL" };
                            int[] valoresTamanios = { grande, mixta, chica, canica, mermaVal, totalGeneral };

                            for (int i = 0; i < tamanios.Length; i++)
                            {
                                int col = i + 5;

                                // Encabezado
                                worksheet.Cells[rowResumen, col].Value = tamanios[i];
                                worksheet.Cells[rowResumen, col].Style.Font.Bold = true;
                                worksheet.Cells[rowResumen, col].Style.Font.Size = 10;
                                worksheet.Cells[rowResumen, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[rowResumen, col].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 174, 219));
                                worksheet.Cells[rowResumen, col].Style.Font.Color.SetColor(Color.White);
                                worksheet.Cells[rowResumen, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[rowResumen, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Valor como número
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
                            // 📋 TABLA DETALLADA
                            // ============================================================
                            int startRow = rowResumen + 4;

                            string[] headers = { "Tiempo en Planta", "Lote", "Productor", "GRANDE", "MIXTA",
                                                "CHICA", "CANICA", "MERMA", "Semáforo", "Descripción", "Uso" };

                            // Encabezados de la tabla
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

                            // Datos
                            int row = startRow + 1;
                            int totalGrande = 0;
                            int totalMixta = 0;
                            int totalChica = 0;
                            int totalCanica = 0;
                            int totalMerma = 0;

                            foreach (DataRow dr in dtDetalle.Rows)
                            {
                                int grandeVal = Convert.ToInt32(dr["grande"]);
                                int mixtaVal = Convert.ToInt32(dr["mixta"]);
                                int chicaVal = Convert.ToInt32(dr["chica"]);
                                int canicaVal = Convert.ToInt32(dr["canica"]);
                                int mermaValRow = Convert.ToInt32(dr["merma"]);

                                totalGrande += grandeVal;
                                totalMixta += mixtaVal;
                                totalChica += chicaVal;
                                totalCanica += canicaVal;
                                totalMerma += mermaValRow;

                                // Columna 1: Tiempo en Planta (TEXTO)
                                worksheet.Cells[row, 1].Value = dr["tiempo_anaquel"].ToString();
                                worksheet.Cells[row, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // ✅ Columna 2: Lote (NÚMERO)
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
                                worksheet.Cells[row, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[row, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Columna 3: Productor (TEXTO)
                                worksheet.Cells[row, 3].Value = dr["productor"].ToString();
                                worksheet.Cells[row, 3].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Columnas 4-8: NÚMEROS (GRANDE, MIXTA, CHICA, CANICA, MERMA)
                                int[] valores = { grandeVal, mixtaVal, chicaVal, canicaVal, mermaValRow };
                                for (int col = 4; col <= 8; col++)
                                {
                                    int idx = col - 4;
                                    worksheet.Cells[row, col].Value = valores[idx];
                                    worksheet.Cells[row, col].Style.Numberformat.Format = "#,##0";
                                    worksheet.Cells[row, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                    worksheet.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                    if (col == 8 && valores[idx] > 0) // MERMA
                                    {
                                        worksheet.Cells[row, col].Style.Font.Color.SetColor(Color.DarkRed);
                                        worksheet.Cells[row, col].Style.Font.Bold = true;
                                    }
                                }

                                // Columna 9: Semáforo (TEXTO)
                                worksheet.Cells[row, 9].Value = dr["semaforo"].ToString();
                                worksheet.Cells[row, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[row, 9].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Columna 10: Descripción (TEXTO)
                                worksheet.Cells[row, 10].Value = dr["descripcion"] != DBNull.Value ? dr["descripcion"].ToString() : "";
                                worksheet.Cells[row, 10].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Columna 11: Uso (TEXTO)
                                worksheet.Cells[row, 11].Value = dr["uso"] != DBNull.Value ? dr["uso"].ToString() : "";
                                worksheet.Cells[row, 11].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                row++;
                            }

                            // ============================================================
                            // 📊 FILA DE TOTALES EN LA TABLA
                            // ============================================================
                            worksheet.Cells[row, 1].Value = "📊 TOTAL GENERAL";
                            worksheet.Cells[row, 1].Style.Font.Bold = true;
                            worksheet.Cells[row, 1].Style.Font.Size = 11;
                            worksheet.Cells[row, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            worksheet.Cells[row, 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 235, 156));
                            worksheet.Cells[row, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            worksheet.Cells[row, 1, row, 3].Merge = true;
                            worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            int[] totales = { totalGrande, totalMixta, totalChica, totalCanica, totalMerma };
                            for (int col = 4; col <= 8; col++)
                            {
                                worksheet.Cells[row, col].Value = totales[col - 4];
                                worksheet.Cells[row, col].Style.Numberformat.Format = "#,##0";
                                worksheet.Cells[row, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[row, col].Style.Font.Bold = true;
                                worksheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[row, col].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 235, 156));
                                worksheet.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                if (col == 8 && totalMerma > 0)
                                {
                                    worksheet.Cells[row, col].Style.Font.Color.SetColor(Color.DarkRed);
                                }
                            }

                            // ============================================================
                            // 📊 RESUMEN FINAL
                            // ============================================================
                            int rowFooter = row + 3;
                            worksheet.Cells[rowFooter, 1].Value = "📊 RESUMEN DE LA TEMPORADA";
                            worksheet.Cells[rowFooter, 1, rowFooter, 6].Merge = true;
                            worksheet.Cells[rowFooter, 1].Style.Font.Bold = true;
                            worksheet.Cells[rowFooter, 1].Style.Font.Size = 14;
                            worksheet.Cells[rowFooter, 1].Style.Font.Color.SetColor(Color.FromArgb(0, 83, 141));

                            rowFooter++;
                            worksheet.Cells[rowFooter, 1].Value = $"Total de registros: {dtDetalle.Rows.Count}";
                            worksheet.Cells[rowFooter, 1].Style.Font.Bold = true;

                            int totalCajonesGeneral = totalGrande + totalMixta + totalChica + totalCanica + totalMerma;
                            worksheet.Cells[rowFooter, 3].Value = totalCajonesGeneral;
                            worksheet.Cells[rowFooter, 3].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[rowFooter, 3].Style.Font.Bold = true;

                            worksheet.Cells[rowFooter, 5].Value = totalMerma;
                            worksheet.Cells[rowFooter, 5].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[rowFooter, 5].Style.Font.Bold = true;
                            worksheet.Cells[rowFooter, 5].Style.Font.Color.SetColor(Color.DarkRed);

                            // ============================================================
                            // 🔧 AJUSTAR COLUMNAS
                            // ============================================================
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
                CargarReporte();
            }
        }
    }
}