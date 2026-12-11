using MetroFramework;
using MetroFramework.Controls;
using MetroFramework.Forms;
using Npgsql;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Almacen
{
    public partial class ReportesNivelForm : MetroForm
    {
        private DatabaseHelper dbHelper;
        private string connectionString;
        private string nombreUsuarioActual;
        private int idUsuarioActual;

        private DataTable dtReporteActual;
        private DataTable dtReporteOriginal; // Copia sin filtro
        private ReporteDefinicion reporteSeleccionado;

        private Dictionary<string, ReporteDefinicion> reportes;
        // ================================================================
        // ORDEN VISUAL DE LOS REPORTES EN EL COMBO
        // ================================================================
        private readonly string[] ORDEN_REPORTES = new[]
        {
        "Reporte Resumen General (Industrial)",
        "Entradas / Salidas por Lote y Productor (Industrial)",
        "Orden de Productores por Cámaras y Estibado (Refrigeración Rentada)",
        "Movimientos de cajones (Refrigeración Rentada)"
    };

        // Reporte que se selecciona por defecto al abrir el formulario
        private const string REPORTE_POR_DEFECTO =
            "Orden de Productores por Cámaras y Estibado (Refrigeración Rentada)";

        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public ReportesNivelForm(string nombreUsuario, int idUsuario, string connString)
        {
            InitializeComponent();

            this.nombreUsuarioActual = nombreUsuario;
            this.idUsuarioActual = idUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            ConfigurarFormulario();
            InicializarCatalogoReportes();
            CargarAnios();
            CargarComboReportes();
        }

        // ================================================================
        // CONFIGURACIÓN
        // ================================================================
        private void ConfigurarFormulario()
        {
            this.Style = MetroFramework.MetroColorStyle.Blue;
            this.Text = "📊 Reportes del Sistema";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            dtpFechaDesde.Value = DateTime.Now.AddMonths(-1);
            dtpFechaHasta.Value = DateTime.Now;

            panelResumenReporte.Visible = false;
        }

        // ================================================================
        // CATÁLOGO DE REPORTES — SOLO LOS 3 QUE PIDES
        // ================================================================
        private void InicializarCatalogoReportes()
        {
            reportes = new Dictionary<string, ReporteDefinicion>();

            // ------------------------------------------------------------
            // 1) MOVIMIENTOS DE CAJONES (REFRIGERACIÓN RENTADA)
            //    Es la misma query de CargarInventario() en InventarioCajonesForm
            // ------------------------------------------------------------
            reportes["Movimientos de cajones (Refrigeración Rentada)"] = new ReporteDefinicion
            {
                Nombre = "Movimientos de cajones (Refrigeración Rentada)",
                Descripcion = "Entradas y salidas de cajones de refrigeración rentada (industrial).",
                TieneFiltroFechas = false,
                TieneFiltroAnio = false,
                MostrarPanelResumen = false,
                ColumnasOcultas = new[] { "id_inventario", "id_productor", "id_variedad", "id_entrada_origen" },
                ColumnasFiltrables = new[] { "fecha", "folio", "productor", "variedad", "logo",
                                              "tipo_almacenamiento", "ubicacion", "tipo_carga",
                                              "movimiento_descripcion", "tipo_cajon", "destino",
                                              "procedencia", "chofer", "observaciones", "folio_origen" },
                TipoExportacionEspecial = null,
                Query = @"
                    SELECT 
                        id_inventario, fecha, folio, productor, id_productor, id_variedad,
                        variedad, logo, tipo_almacenamiento, tipo_movimiento,
                        entrada, salida, tipo_carga, tipo_cajon, movimiento_descripcion,
                        CASE WHEN tipo_movimiento = 'ENTRADA' THEN entrada ELSE salida END AS cantidad,
                        destino, procedencia, chofer, observaciones, fecha_registro,
                        folio_origen, id_entrada_origen, ubicacion
                    FROM v_movimientos_cajones
                    ORDER BY fecha DESC, id_inventario DESC"
            };

            // ------------------------------------------------------------
            // 2) ORDEN DE PRODUCTORES POR CÁMARAS Y ESTIBADO
            //    Es la query de ExportarCamarasEstibado()
            // ------------------------------------------------------------
            reportes["Orden de Productores por Cámaras y Estibado (Refrigeración Rentada)"] = new ReporteDefinicion
            {
                Nombre = "Orden de Productores por Cámaras y Estibado",
                Descripcion = "Cajones disponibles agrupados por ubicación (cámara), productor, variedad y tipo de refrigeración.",
                TieneFiltroFechas = false,
                TieneFiltroAnio = false,
                MostrarPanelResumen = false,
                ColumnasOcultas = new string[0],
                ColumnasFiltrables = new[] { "ubicacion", "productor", "variedad", "tipo_refrigeracion" },
                TipoExportacionEspecial = null,
                Query = @"
                    SELECT
                        COALESCE(NULLIF(TRIM(ve.ubicacion), ''), 'SIN UBICACIÓN') AS ubicacion,
                        ve.productor,
                        SUM(ve.saldo_disponible)::integer AS cajones,
                        COALESCE(NULLIF(TRIM(ve.variedad), ''), 'N/A') AS variedad,
                        COALESCE(NULLIF(TRIM(ve.tipo_almacenamiento), ''), 'CONVENCIONAL') AS tipo_refrigeracion,
                        MIN(ve.fecha) AS fecha_inicio,
                        MAX(ve.fecha) AS fecha_fin
                    FROM v_entradas_disponibles ve
                    WHERE ve.saldo_disponible > 0
                    GROUP BY
                        COALESCE(NULLIF(TRIM(ve.ubicacion), ''), 'SIN UBICACIÓN'),
                        ve.productor,
                        COALESCE(NULLIF(TRIM(ve.variedad), ''), 'N/A'),
                        COALESCE(NULLIF(TRIM(ve.tipo_almacenamiento), ''), 'CONVENCIONAL')
                    HAVING SUM(ve.saldo_disponible) > 0
                    ORDER BY ubicacion ASC, ve.productor ASC, variedad ASC"
            };

            // ------------------------------------------------------------
            // 4) REPORTE RESUMEN GENERAL (con panel superior + panelResumen)
            //    = tabPage1 de ReporteResumenFormNuevo
            // ------------------------------------------------------------
            reportes["Reporte Resumen General (Industrial)"] = new ReporteDefinicion
            {
                Nombre = "Reporte Resumen General (Industrial)",
                Descripcion = "Resumen general con entradas, salidas y merma del año seleccionado.",
                TieneFiltroFechas = false,
                TieneFiltroAnio = true,       // ⭐ Sí usa @anioSeleccionado / @anioSalida / @anioMerma
                MostrarPanelResumen = true,   // ⭐ Sí muestra el panel resumen
                // Igual que tabPage1 de ReporteResumenFormNuevo: la columna
                // id_referencia viaja en la consulta pero NO se muestra en el grid.
                ColumnasOcultas = new[] { "id_referencia" },
                ColumnasFiltrables = new[] { "tipo", "lote", "productor", "logo",
                                              "semaforo", "descripcion", "uso" },
                TipoExportacionEspecial = "E_S_GENERAL",
                // ⭐ Misma consulta que CargarReporte() -> queryDetalle en
                //    ReporteResumenFormNuevo (gridDetalle de tabPage1):
                //    ENTRADA + SALIDA (ordenes de salida) + Salida a Merma,
                //    ordenado por fecha_movimiento DESC, tipo ASC.
                //    Antes aquí solo existía el bloque ENTRADA, por eso al
                //    desplegar este reporte faltaban todas las SALIDAS y
                //    las mermas del grid. Los parámetros @anioSalida /
                //    @anioMerma se agregan en CargarReporte() cuando la
                //    consulta los contiene.
                Query = @"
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
                    WHERE EXTRACT(YEAR FROM m.fecha_entrada) = @anioSeleccionado
                      AND m.eliminado_por IS NULL
                      AND m.entrada_cajones > 0
                      AND vr.restante > 0
                    GROUP BY m.id_entrada, m.fecha_entrada, m.lote, p.nombre, m.semaforo,
                             m.observaciones, m.sugerencia_produccion, m.costo, m.tamanio,
                             vr.restante, m.logo, m.entrada_cajones

                    UNION ALL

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
                    WHERE EXTRACT(YEAR FROM os.fecha_salida) = @anioSalida
                      AND os.activo = true
                      AND os.eliminado_por IS NULL

                    UNION ALL

                    SELECT
                        'Salida a Merma' AS tipo,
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
                    WHERE EXTRACT(YEAR FROM sm.fecha_salida) = @anioMerma
                      AND sm.activo = true

                    ORDER BY fecha_movimiento DESC, tipo ASC"
            };

            // ------------------------------------------------------------
            // 5) ENTRADAS / SALIDAS POR LOTE Y PRODUCTOR
            //    = tabPage3 de ReporteResumenFormNuevo
            // ------------------------------------------------------------
            reportes["Entradas / Salidas por Lote y Productor (Industrial)"] = new ReporteDefinicion
            {
                Nombre = "Entradas / Salidas por Lote y Productor",
                Descripcion = "Cajones de entrada, salidos e inventario final agrupados por lote y productor.",
                TieneFiltroFechas = false,
                TieneFiltroAnio = true,       // ⭐ Sí usa @anioSeleccionado
                MostrarPanelResumen = false,
                ColumnasOcultas = new string[0],
                ColumnasFiltrables = new[] { "lote", "productor", "semaforo" },
                TipoExportacionEspecial = "E_S_LOTE_PRODUCTOR",
                Query = @"
                    SELECT 
                        m.lote,
                        p.nombre AS productor,
                        SUM(m.entrada_cajones) AS entrada_inicial,
                        COUNT(*) AS entradas,
                        (COALESCE((SELECT COUNT(*) FROM ordenes_salida_detalle osd WHERE osd.lote = m.lote), 0)
                         + COALESCE((SELECT COUNT(*) FROM salidas_merma sm WHERE sm.lote = m.lote AND sm.activo = true), 0)) AS salidas,
                        (COALESCE((SELECT SUM(osd.cantidad_cajones) FROM ordenes_salida_detalle osd WHERE osd.lote = m.lote), 0)
                         + COALESCE((SELECT SUM(sm.cantidad_cajones) FROM salidas_merma sm WHERE sm.lote = m.lote AND sm.activo = true), 0)) AS total_cajones_salidos,
                        SUM(vr.restante) AS inventario_final,
                        MAX(m.semaforo) AS semaforo,
                        COALESCE(MAX(m.costo), 0) AS costo
                    FROM materia_prima_entrada m
                    LEFT JOIN cat_productores p ON m.id_productor = p.id_productor
                    INNER JOIN v_resumen_entradas_completo vr ON m.id_entrada = vr.id_entrada
                    WHERE EXTRACT(YEAR FROM m.fecha_entrada) = @anioSeleccionado
                      AND m.eliminado_por IS NULL
                      AND m.entrada_cajones > 0
                    GROUP BY m.lote, p.nombre
                    ORDER BY m.lote DESC"
            };
        }

        // ================================================================
        // CARGA DE AÑOS (para el combo cbAnio)
        // ================================================================
        private void CargarAnios()
        {
            try
            {
                cbAnio.Items.Clear();

                string query = @"
                    SELECT DISTINCT EXTRACT(YEAR FROM fecha_entrada)::integer AS anio
                    FROM materia_prima_entrada
                    WHERE eliminado_por IS NULL
                    ORDER BY anio DESC";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                        cbAnio.Items.Add(Convert.ToInt32(row["anio"]));
                }
                else
                {
                    cbAnio.Items.Add(DateTime.Now.Year);
                }

                // Seleccionar el año actual si existe, si no el primero
                int anioActual = DateTime.Now.Year;
                if (cbAnio.Items.Contains(anioActual))
                    cbAnio.SelectedItem = anioActual;
                else if (cbAnio.Items.Count > 0)
                    cbAnio.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar años: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // CARGA DEL COMBO DE REPORTES
        // ================================================================
        private void CargarComboReportes()
        {
            cbReporte.Items.Clear();

            // ✅ Iterar en el ORDEN que definimos en ORDEN_REPORTES
            //    Solo agregar los que existan en el diccionario
            foreach (string key in ORDEN_REPORTES)
            {
                if (reportes.ContainsKey(key))
                    cbReporte.Items.Add(key);
            }

            // (Opcional) Si algún reporte quedó fuera de la lista por error,
            // lo agregamos al final para no perderlo
            foreach (var kvp in reportes)
            {
                if (!cbReporte.Items.Contains(kvp.Key))
                    cbReporte.Items.Add(kvp.Key);
            }

            // ✅ Seleccionar el reporte por defecto
            if (cbReporte.Items.Count > 0)
            {
                int idx = cbReporte.Items.IndexOf(REPORTE_POR_DEFECTO);
                cbReporte.SelectedIndex = idx >= 0 ? idx : 0;
            }
        }
        // ================================================================
        // CAMBIO DE REPORTE
        // ================================================================
        private void CbReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbReporte.SelectedIndex < 0) return;

            string key = cbReporte.SelectedItem.ToString();
            if (!reportes.ContainsKey(key)) return;

            reporteSeleccionado = reportes[key];

            lblDescripcion.Text = reporteSeleccionado.Descripcion;

            // Filtro de fechas
            bool usaFechas = reporteSeleccionado.TieneFiltroFechas;
            panelFechas.Visible = usaFechas;

            // Filtro de año
            bool usaAnio = reporteSeleccionado.TieneFiltroAnio;
            panelAnio.Visible = usaAnio;

            // Panel de resumen
            panelResumenReporte.Visible = reporteSeleccionado.MostrarPanelResumen;

            // Limpiar búsqueda
            txtBuscarGrid.Text = "";

            // Cargar
            CargarReporte();
        }

        // ================================================================
        // CARGA DEL REPORTE
        // ================================================================
        private void CargarReporte()
        {
            if (reporteSeleccionado == null) return;

            try
            {
                //this.Cursor = Cursors.WaitCursor;

                var parametros = new List<NpgsqlParameter>();

                if (reporteSeleccionado.TieneFiltroFechas)
                {
                    parametros.Add(new NpgsqlParameter("@fechaDesde", NpgsqlTypes.NpgsqlDbType.Date)
                    {
                        Value = dtpFechaDesde.Value.Date
                    });
                    parametros.Add(new NpgsqlParameter("@fechaHasta", NpgsqlTypes.NpgsqlDbType.Date)
                    {
                        Value = dtpFechaHasta.Value.Date
                    });
                }

                if (reporteSeleccionado.TieneFiltroAnio)
                {
                    int anio = cbAnio.SelectedItem != null
                        ? Convert.ToInt32(cbAnio.SelectedItem)
                        : DateTime.Now.Year;

                    parametros.Add(new NpgsqlParameter("@anioSeleccionado", NpgsqlTypes.NpgsqlDbType.Integer)
                    {
                        Value = anio
                    });

                    // Reporte Resumen General (Industrial): su consulta UNION ALL
                    // tiene un bloque por tipo de movimiento con su propio
                    // parámetro de año. Se agregan solo si la consulta los usa
                    // (el resto de los reportes no se ve afectado).
                    if (reporteSeleccionado.Query.Contains("@anioSalida"))
                    {
                        parametros.Add(new NpgsqlParameter("@anioSalida", NpgsqlTypes.NpgsqlDbType.Integer)
                        {
                            Value = anio
                        });
                    }

                    if (reporteSeleccionado.Query.Contains("@anioMerma"))
                    {
                        parametros.Add(new NpgsqlParameter("@anioMerma", NpgsqlTypes.NpgsqlDbType.Integer)
                        {
                            Value = anio
                        });
                    }
                }

                dtReporteActual = dbHelper.ExecuteSelectQuery(
                    reporteSeleccionado.Query,
                    parametros.ToArray());

                // Copia original para el filtro en memoria
                dtReporteOriginal = dtReporteActual?.Copy();

                gridReporte.DataSource = dtReporteActual;
                gridReporte.AutoGenerateColumns = true;

                // Ocultar columnas
                if (reporteSeleccionado.ColumnasOcultas != null)
                {
                    foreach (string col in reporteSeleccionado.ColumnasOcultas)
                    {
                        if (gridReporte.Columns.Contains(col))
                            gridReporte.Columns[col].Visible = false;
                    }
                }

                AjustarGrid();

                // Cargar combo de columnas para el filtro de búsqueda
                CargarComboColumnasFiltro();

                // Actualizar total
                int total = dtReporteActual?.Rows.Count ?? 0;
                lblTotal.Text = $"Total: {total:N0} registros";

                // Si el reporte pide panel resumen, calcularlo
                if (reporteSeleccionado.MostrarPanelResumen && reporteSeleccionado.TieneFiltroAnio)
                {
                    CargarPanelResumen();
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this,
                    $"Error al cargar el reporte:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        // ================================================================
        // CARGA DEL COMBO DE COLUMNAS PARA EL FILTRO
        // ================================================================
        private void CargarComboColumnasFiltro()
        {
            cbColumnaFiltro.Items.Clear();
            cbColumnaFiltro.Items.Add("Todas las columnas");

            if (dtReporteActual == null) return;

            if (reporteSeleccionado.ColumnasFiltrables != null)
            {
                foreach (var colName in reporteSeleccionado.ColumnasFiltrables)
                {
                    if (dtReporteActual.Columns.Contains(colName))
                    {
                        // Mostrar el header del grid si existe
                        string display = colName;
                        if (gridReporte.Columns.Contains(colName) &&
                            !string.IsNullOrEmpty(gridReporte.Columns[colName].HeaderText))
                            display = gridReporte.Columns[colName].HeaderText;

                        cbColumnaFiltro.Items.Add(display);
                    }
                }
            }
            else
            {
                // Fallback: todas las columnas de texto
                foreach (DataColumn col in dtReporteActual.Columns)
                {
                    if (col.DataType == typeof(string))
                        cbColumnaFiltro.Items.Add(col.ColumnName);
                }
            }

            if (cbColumnaFiltro.Items.Count > 0)
                cbColumnaFiltro.SelectedIndex = 0;
        }

        // ================================================================
        // AJUSTE DEL GRID
        // ================================================================
        private void AjustarGrid()
        {
            foreach (DataGridViewColumn col in gridReporte.Columns)
            {
                if (col.ValueType == typeof(DateTime))
                {
                    col.DefaultCellStyle.Format = "dd/MM/yyyy";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                else if (col.ValueType == typeof(int) || col.ValueType == typeof(long))
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.DefaultCellStyle.Format = "N0";
                }
                else if (col.ValueType == typeof(decimal) || col.ValueType == typeof(double))
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    col.DefaultCellStyle.Format = "N2";
                }
            }
            gridReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ================================================================
        // FILTRO EN MEMORIA
        // ================================================================
        private void TxtBuscarGrid_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltroEnMemoria();
        }

        private void AplicarFiltroEnMemoria()
        {
            if (dtReporteOriginal == null) return;

            string filtro = txtBuscarGrid.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                // Sin filtro: restaurar
                dtReporteActual = dtReporteOriginal.Copy();
                gridReporte.DataSource = dtReporteActual;
                ReaplicarColumnasOcultas();
                lblTotal.Text = $"Total: {dtReporteActual.Rows.Count:N0} registros";
                return;
            }

            string colSeleccionada = cbColumnaFiltro.SelectedItem?.ToString() ?? "Todas las columnas";
            string f = filtro.Replace("'", "''");

            DataView dv = dtReporteOriginal.DefaultView;

            if (colSeleccionada == "Todas las columnas")
            {
                var condiciones = new List<string>();
                foreach (DataColumn col in dtReporteOriginal.Columns)
                {
                    if (col.DataType == typeof(string))
                        condiciones.Add($"{col.ColumnName} LIKE '%{f}%'");
                    else if (col.DataType == typeof(int) || col.DataType == typeof(long)
                          || col.DataType == typeof(decimal) || col.DataType == typeof(double)
                          || col.DataType == typeof(DateTime))
                        condiciones.Add($"CONVERT({col.ColumnName}, 'System.String') LIKE '%{f}%'");
                }

                dv.RowFilter = condiciones.Count > 0
                    ? string.Join(" OR ", condiciones)
                    : "";
            }
            else
            {
                // Buscar el nombre real de la columna a partir del header
                string realCol = colSeleccionada;
                if (gridReporte.Columns.Contains(colSeleccionada) &&
                    !string.IsNullOrEmpty(gridReporte.Columns[colSeleccionada].DataPropertyName))
                    realCol = gridReporte.Columns[colSeleccionada].DataPropertyName;

                if (dtReporteOriginal.Columns.Contains(realCol))
                {
                    DataColumn col = dtReporteOriginal.Columns[realCol];
                    if (col.DataType == typeof(string))
                        dv.RowFilter = $"{realCol} LIKE '%{f}%'";
                    else
                        dv.RowFilter = $"CONVERT({realCol}, 'System.String') LIKE '%{f}%'";
                }
            }

            dtReporteActual = dv.ToTable();
            gridReporte.DataSource = dtReporteActual;
            ReaplicarColumnasOcultas();
            lblTotal.Text = $"Total: {dtReporteActual.Rows.Count:N0} registros (filtrado)";
        }

        private void ReaplicarColumnasOcultas()
        {
            if (reporteSeleccionado?.ColumnasOcultas == null) return;
            foreach (string col in reporteSeleccionado.ColumnasOcultas)
            {
                if (gridReporte.Columns.Contains(col))
                    gridReporte.Columns[col].Visible = false;
            }
        }

        // ================================================================
        // PANEL DE RESUMEN (solo Reporte Resumen General)
        // ================================================================
        private void CargarPanelResumen()
        {
            try
            {
                int anio = cbAnio.SelectedItem != null
                    ? Convert.ToInt32(cbAnio.SelectedItem)
                    : DateTime.Now.Year;

                // Semáforos
                string qSemaforos = $@"
                    SELECT 
                        COALESCE(SUM(CASE WHEN semaforo = 'EN ESPERA DE ANALISIS' THEN restante ELSE 0 END), 0) AS pendiente,
                        COALESCE(SUM(CASE WHEN semaforo = 'ROJO' THEN restante ELSE 0 END), 0) AS rojo,
                        COALESCE(SUM(CASE WHEN semaforo = 'AMARILLO' THEN restante ELSE 0 END), 0) AS amarillo,
                        COALESCE(SUM(CASE WHEN semaforo = 'VERDE' THEN restante ELSE 0 END), 0) AS verde,
                        COALESCE(SUM(CASE WHEN semaforo = 'SIN ANÁLISIS' THEN restante ELSE 0 END), 0) AS sin_analisis
                    FROM v_resumen_entradas_completo
                    WHERE EXTRACT(YEAR FROM fecha_entrada) = {anio}
                      AND restante > 0";

                DataTable dtSem = dbHelper.ExecuteSelectQuery(qSemaforos);
                if (dtSem != null && dtSem.Rows.Count > 0)
                {
                    lblValorPendienteRpt.Text = dtSem.Rows[0]["pendiente"].ToString();
                    lblValorRojoRpt.Text = dtSem.Rows[0]["rojo"].ToString();
                    lblValorAmarilloRpt.Text = dtSem.Rows[0]["amarillo"].ToString();
                    lblValorVerdeRpt.Text = dtSem.Rows[0]["verde"].ToString();
                    lblValorSinAnalisisRpt.Text = dtSem.Rows[0]["sin_analisis"].ToString();
                }

                // Tamaños
                string qTam = $@"
                    SELECT 
                        COALESCE(SUM(CASE WHEN tamanio = 'GRANDE' THEN restante ELSE 0 END), 0) AS grande,
                        COALESCE(SUM(CASE WHEN tamanio = 'MIXTA' THEN restante ELSE 0 END), 0) AS mixta,
                        COALESCE(SUM(CASE WHEN tamanio = 'CHICA' THEN restante ELSE 0 END), 0) AS chica,
                        COALESCE(SUM(CASE WHEN tamanio = 'CANICA' THEN restante ELSE 0 END), 0) AS canica
                    FROM v_resumen_entradas_completo
                    WHERE EXTRACT(YEAR FROM fecha_entrada) = {anio}
                      AND restante > 0";

                DataTable dtTam = dbHelper.ExecuteSelectQuery(qTam);
                if (dtTam != null && dtTam.Rows.Count > 0)
                {
                    lblValorGrandeRpt.Text = dtTam.Rows[0]["grande"].ToString();
                    lblValorMixtaRpt.Text = dtTam.Rows[0]["mixta"].ToString();
                    lblValorChicaRpt.Text = dtTam.Rows[0]["chica"].ToString();
                    lblValorCanicaRpt.Text = dtTam.Rows[0]["canica"].ToString();
                }

                // Merma
                string qMerma = $@"
                    SELECT COALESCE(SUM(sm.cantidad_cajones), 0) AS total_merma
                    FROM salidas_merma sm
                    INNER JOIN materia_prima_entrada m ON sm.id_entrada_materia_prima = m.id_entrada
                    WHERE EXTRACT(YEAR FROM sm.fecha_salida) = {anio}
                      AND sm.activo = true";

                DataTable dtMerma = dbHelper.ExecuteSelectQuery(qMerma);
                if (dtMerma != null && dtMerma.Rows.Count > 0)
                    lblValorMermaRpt.Text = dtMerma.Rows[0]["total_merma"].ToString();

                // Total: suma SOLO los tamaños del inventario actual
                // (GRANDE + MIXTA + CHICA + CANICA), igual que en
                // ReporteResumenFormNuevo.CargarReporte().
                // La MERMA se muestra arriba solo como dato informativo:
                // esos cajones ya salieron del inventario (el restante de
                // v_resumen_entradas_completo ya los descuenta), así que
                // sumarla inflaba el total (1,116 en vez de 1,104).
                int total = 0;
                if (dtTam != null && dtTam.Rows.Count > 0)
                {
                    total += Convert.ToInt32(dtTam.Rows[0]["grande"]);
                    total += Convert.ToInt32(dtTam.Rows[0]["mixta"]);
                    total += Convert.ToInt32(dtTam.Rows[0]["chica"]);
                    total += Convert.ToInt32(dtTam.Rows[0]["canica"]);
                }

                lblValorTotalRpt.Text = total.ToString("N0");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al cargar panel resumen: {ex.Message}");
            }
        }

        // ================================================================
        // BOTONES
        // ================================================================
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            CargarReporte();
        }

        private void BtnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            txtBuscarGrid.Text = "";
            if (cbColumnaFiltro.Items.Count > 0)
                cbColumnaFiltro.SelectedIndex = 0;

            if (dtReporteOriginal != null)
            {
                dtReporteActual = dtReporteOriginal.Copy();
                gridReporte.DataSource = dtReporteActual;
                ReaplicarColumnasOcultas();
                lblTotal.Text = $"Total: {dtReporteActual.Rows.Count:N0} registros";
            }
        }

        private void BtnRefrescar_Click(object sender, EventArgs e)
        {
            CargarReporte();
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            if (MetroMessageBox.Show(this,
                "¿Cerrar sesión y salir de la aplicación?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // ================================================================
        // EXPORTAR A EXCEL
        // ================================================================
        private void BtnExportarExcel_Click(object sender, EventArgs e)
        {
            if (dtReporteActual == null || dtReporteActual.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay datos para exportar.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Si es un reporte especial, delega
            if (reporteSeleccionado.TipoExportacionEspecial == "E_S_GENERAL")
            {
                Exportar_Reporte_Resumen_General();
                return;
            }

            if (reporteSeleccionado.TipoExportacionEspecial == "E_S_LOTE_PRODUCTOR")
            {
                Exportar_Reporte_Lote_Productor();
                return;
            }

            ExportarGenerico();
        }

        // ================================================================
        // EXPORTACIÓN GENÉRICA
        // ================================================================
        private void ExportarGenerico()
        {
            try
            {
                using (var sfd = new SaveFileDialog())
                {
                    string nombreArchivo = reporteSeleccionado.Nombre
                        .Replace(" ", "_").Replace("/", "_");

                    sfd.Filter = "Excel|*.xlsx";
                    sfd.FileName = $"{nombreArchivo}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    ExcelPackage.License.SetNonCommercialPersonal("ReportesNivel");

                    using (var pkg = new ExcelPackage())
                    {
                        var ws = pkg.Workbook.Worksheets.Add("Reporte");

                        var columnasVisibles = new List<DataGridViewColumn>();
                        foreach (DataGridViewColumn col in gridReporte.Columns)
                            if (col.Visible) columnasVisibles.Add(col);

                        ws.Cells["A1"].Value = $"📊 {reporteSeleccionado.Nombre}";
                        ws.Cells[1, 1, 1, columnasVisibles.Count].Merge = true;
                        ws.Cells["A1"].Style.Font.Size = 16;
                        ws.Cells["A1"].Style.Font.Bold = true;
                        ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        ws.Cells["A1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        ws.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                        ws.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                        ws.Row(1).Height = 30;

                        string sub = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm} | Usuario: {nombreUsuarioActual}";
                        if (reporteSeleccionado.TieneFiltroAnio && cbAnio.SelectedItem != null)
                            sub += $" | Año: {cbAnio.SelectedItem}";
                        ws.Cells["A2"].Value = sub;
                        ws.Cells[2, 1, 2, columnasVisibles.Count].Merge = true;
                        ws.Cells["A2"].Style.Font.Italic = true;
                        ws.Cells["A2"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                        int rowHeader = 4;
                        for (int i = 0; i < columnasVisibles.Count; i++)
                        {
                            var cell = ws.Cells[rowHeader, i + 1];
                            cell.Value = columnasVisibles[i].HeaderText;
                            cell.Style.Font.Bold = true;
                            cell.Style.Font.Color.SetColor(Color.White);
                            cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 102, 178));
                            cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            cell.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                            cell.Style.WrapText = true;
                        }
                        ws.Row(rowHeader).Height = 30;

                        int row = rowHeader + 1;
                        foreach (DataRow dr in dtReporteActual.Rows)
                        {
                            for (int i = 0; i < columnasVisibles.Count; i++)
                            {
                                var col = columnasVisibles[i];
                                string propName = col.DataPropertyName;
                                if (string.IsNullOrEmpty(propName)) propName = col.Name;

                                object valor = dtReporteActual.Columns.Contains(propName)
                                    ? dr[propName] : null;

                                var cell = ws.Cells[row, i + 1];

                                if (valor == null || valor == DBNull.Value)
                                    cell.Value = "";
                                else if (valor is DateTime fecha)
                                {
                                    cell.Value = fecha;
                                    cell.Style.Numberformat.Format = "dd/MM/yyyy";
                                    cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                }
                                else if (valor is int || valor is long)
                                {
                                    cell.Value = Convert.ToInt64(valor);
                                    cell.Style.Numberformat.Format = "#,##0";
                                    cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                }
                                else if (valor is decimal || valor is double)
                                {
                                    cell.Value = Convert.ToDouble(valor);
                                    cell.Style.Numberformat.Format = "#,##0.00";
                                    cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                                }
                                else
                                    cell.Value = valor.ToString();

                                cell.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                            }
                            row++;
                        }

                        ws.Cells.AutoFitColumns();

                        int rowFirma = row + 2;
                        ws.Cells[rowFirma, 1].Value =
                            $"Generado por: {nombreUsuarioActual} | {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                        ws.Cells[rowFirma, 1, rowFirma, columnasVisibles.Count].Merge = true;
                        ws.Cells[rowFirma, 1].Style.Font.Italic = true;
                        ws.Cells[rowFirma, 1].Style.Font.Size = 9;

                        pkg.SaveAs(new FileInfo(sfd.FileName));
                    }

                    MetroMessageBox.Show(this, "✅ Reporte exportado correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // EXPORTACIÓN ESPECIAL: REPORTE RESUMEN GENERAL (tabPage1)
        // ================================================================
        private void Exportar_Reporte_Resumen_General()
        {
            // Adaptación del método export_E_S_General() de ReporteResumenFormNuevo
            try
            {
                int anioSeleccionado = cbAnio.SelectedItem != null
                    ? Convert.ToInt32(cbAnio.SelectedItem)
                    : DateTime.Now.Year;

                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel|*.xlsx";
                    sfd.Title = "Exportar Reporte Resumen General";
                    sfd.FileName = $"Inventario_Industrial_{anioSeleccionado}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    ExcelPackage.License.SetNonCommercialPersonal("ReporteResumen");

                    using (var pkg = new ExcelPackage())
                    {
                        var ws = pkg.Workbook.Worksheets.Add("RESUMEN");

                        ws.Cells["A1"].Value = "📦 INVENTARIO DE CAJONES INDUSTRIAL";
                        ws.Cells["A1:P1"].Merge = true;
                        ws.Cells["A1"].Style.Font.Size = 18;
                        ws.Cells["A1"].Style.Font.Bold = true;
                        ws.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                        ws.Cells["A1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        ws.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                        ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        ws.Row(1).Height = 35;

                        ws.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Usuario: {nombreUsuarioActual} | Temporada {anioSeleccionado}";
                        ws.Cells["A2:P2"].Merge = true;
                        ws.Cells["A2"].Style.Font.Size = 10;
                        ws.Cells["A2"].Style.Font.Italic = true;

                        // ===== PANEL DE RESUMEN (semáforos y tamaños) =====
                        ws.Cells["A4"].Value = "Totales por Semáforo";
                        ws.Cells["A4:E4"].Merge = true;
                        ws.Cells["A4"].Style.Font.Bold = true;
                        ws.Cells["A4"].Style.Font.Size = 12;
                        ws.Cells["A4"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        ws.Cells["A4"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 174, 219));
                        ws.Cells["A4"].Style.Font.Color.SetColor(Color.White);
                        ws.Cells["A4"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                        int rowResumen = 5;

                        int pendiente = ParseIntSeguro(lblValorPendienteRpt.Text);
                        int rojo = ParseIntSeguro(lblValorRojoRpt.Text);
                        int amarillo = ParseIntSeguro(lblValorAmarilloRpt.Text);
                        int verde = ParseIntSeguro(lblValorVerdeRpt.Text);
                        int sinAnalisis = ParseIntSeguro(lblValorSinAnalisisRpt.Text);
                        int grande = ParseIntSeguro(lblValorGrandeRpt.Text);
                        int mixta = ParseIntSeguro(lblValorMixtaRpt.Text);
                        int chica = ParseIntSeguro(lblValorChicaRpt.Text);
                        int canica = ParseIntSeguro(lblValorCanicaRpt.Text);
                        int merma = ParseIntSeguro(lblValorMermaRpt.Text);
                        int totalGen = ParseIntSeguro(lblValorTotalRpt.Text);

                        string[] semaforos = { "PENDIENTE", "ROJO", "AMARILLO", "VERDE", "SIN ANÁLISIS" };
                        int[] valoresSem = { pendiente, rojo, amarillo, verde, sinAnalisis };
                        Color[] coloresSem = {
                            Color.FromArgb(255, 255, 200),
                            Color.FromArgb(255, 200, 200),
                            Color.FromArgb(255, 255, 180),
                            Color.FromArgb(200, 255, 200),
                            Color.FromArgb(220, 220, 220)
                        };

                        for (int i = 0; i < semaforos.Length; i++)
                        {
                            int col = i + 1;
                            ws.Cells[rowResumen, col].Value = semaforos[i];
                            ws.Cells[rowResumen, col].Style.Font.Bold = true;
                            ws.Cells[rowResumen, col].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            ws.Cells[rowResumen, col].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 174, 219));
                            ws.Cells[rowResumen, col].Style.Font.Color.SetColor(Color.White);
                            ws.Cells[rowResumen, col].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                            ws.Cells[rowResumen + 1, col].Value = valoresSem[i];
                            ws.Cells[rowResumen + 1, col].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            ws.Cells[rowResumen + 1, col].Style.Fill.BackgroundColor.SetColor(coloresSem[i]);
                            ws.Cells[rowResumen + 1, col].Style.Font.Bold = true;
                            ws.Cells[rowResumen + 1, col].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            ws.Cells[rowResumen + 1, col].Style.Numberformat.Format = "#,##0";
                        }

                        ws.Cells["G4"].Value = "Totales por Tamaño";
                        ws.Cells["G4:L4"].Merge = true;
                        ws.Cells["G4"].Style.Font.Bold = true;
                        ws.Cells["G4"].Style.Font.Size = 12;
                        ws.Cells["G4"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        ws.Cells["G4"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 174, 219));
                        ws.Cells["G4"].Style.Font.Color.SetColor(Color.White);
                        ws.Cells["G4"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                        string[] tamanios = { "GRANDE", "MIXTA", "CHICA", "CANICA", "MERMA", "TOTAL" };
                        int[] valoresTam = { grande, mixta, chica, canica, merma, totalGen };

                        for (int i = 0; i < tamanios.Length; i++)
                        {
                            int col = i + 7;
                            ws.Cells[rowResumen, col].Value = tamanios[i];
                            ws.Cells[rowResumen, col].Style.Font.Bold = true;
                            ws.Cells[rowResumen, col].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            ws.Cells[rowResumen, col].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 174, 219));
                            ws.Cells[rowResumen, col].Style.Font.Color.SetColor(Color.White);
                            ws.Cells[rowResumen, col].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                            ws.Cells[rowResumen + 1, col].Value = valoresTam[i];
                            ws.Cells[rowResumen + 1, col].Style.Font.Bold = true;

                            if (tamanios[i] == "MERMA")
                                ws.Cells[rowResumen + 1, col].Style.Font.Color.SetColor(Color.DarkRed);
                            else if (tamanios[i] == "TOTAL")
                                ws.Cells[rowResumen + 1, col].Style.Font.Color.SetColor(Color.DarkBlue);

                            ws.Cells[rowResumen + 1, col].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            ws.Cells[rowResumen + 1, col].Style.Numberformat.Format = "#,##0";
                        }

                        // ===== TABLA DETALLADA =====
                        int startRow = rowResumen + 4;

                        string[] headers = { "Tipo", "Tiempo en Planta", "Lote", "Fecha Movimiento", "Productor",
                                             "Logo", "Entrada Inicial",
                                             "GRANDE", "MIXTA", "CHICA", "CANICA", "MERMA",
                                             "Semáforo", "Descripción", "Uso", "Costo" };

                        for (int i = 0; i < headers.Length; i++)
                        {
                            int col = i + 1;
                            ws.Cells[startRow, col].Value = headers[i];
                            ws.Cells[startRow, col].Style.Font.Bold = true;
                            ws.Cells[startRow, col].Style.Font.Color.SetColor(Color.White);
                            ws.Cells[startRow, col].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            ws.Cells[startRow, col].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 102, 178));
                            ws.Cells[startRow, col].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            ws.Cells[startRow, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                        }

                        int row = startRow + 1;
                        foreach (DataRow dr in dtReporteActual.Rows)
                        {
                            ws.Cells[row, 1].Value = dr["tipo"]?.ToString() ?? "";
                            ws.Cells[row, 2].Value = dr["tiempo_anaquel"]?.ToString() ?? "";

                            string loteTxt = dr["lote"]?.ToString() ?? "";
                            if (int.TryParse(loteTxt, out int loteNum))
                            {
                                ws.Cells[row, 3].Value = loteNum;
                                ws.Cells[row, 3].Style.Numberformat.Format = "0";
                            }
                            else ws.Cells[row, 3].Value = loteTxt;

                            DateTime fecha;
                            if (DateTime.TryParse(dr["fecha_movimiento"]?.ToString(), out fecha))
                            {
                                ws.Cells[row, 4].Value = fecha;
                                ws.Cells[row, 4].Style.Numberformat.Format = "dd/MM/yyyy";
                            }
                            else ws.Cells[row, 4].Value = dr["fecha_movimiento"]?.ToString() ?? "";

                            ws.Cells[row, 5].Value = dr["productor"]?.ToString() ?? "";
                            ws.Cells[row, 6].Value = dr["logo"] == DBNull.Value ? "" : dr["logo"].ToString();
                            ws.Cells[row, 7].Value = dr["entrada_inicial"] != DBNull.Value
                                ? Convert.ToInt32(dr["entrada_inicial"]) : 0;

                            for (int c = 8; c <= 12; c++)
                            {
                                string[] cols = { "grande", "mixta", "chica", "canica", "merma" };
                                int idx = c - 8;
                                ws.Cells[row, c].Value = dr[cols[idx]] != DBNull.Value
                                    ? Convert.ToInt32(dr[cols[idx]]) : 0;
                                ws.Cells[row, c].Style.Numberformat.Format = "#,##0";
                            }

                            ws.Cells[row, 13].Value = dr["semaforo"]?.ToString() ?? "";
                            ws.Cells[row, 14].Value = dr["descripcion"] == DBNull.Value ? "" : dr["descripcion"].ToString();
                            ws.Cells[row, 15].Value = dr["uso"] == DBNull.Value ? "" : dr["uso"].ToString();

                            decimal costo = dr["costo"] != DBNull.Value ? Convert.ToDecimal(dr["costo"]) : 0;
                            ws.Cells[row, 16].Value = costo;
                            ws.Cells[row, 16].Style.Numberformat.Format = "$#,##0.00";

                            // Bordes
                            for (int c = 1; c <= 16; c++)
                                ws.Cells[row, c].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                            row++;
                        }

                        ws.Cells.AutoFitColumns();
                        pkg.SaveAs(new FileInfo(sfd.FileName));
                    }

                    MetroMessageBox.Show(this, "✅ Reporte Resumen General exportado.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // EXPORTACIÓN ESPECIAL: E/S POR LOTE Y PRODUCTOR (tabPage3)
        // ================================================================
        private void Exportar_Reporte_Lote_Productor()
        {
            try
            {
                int anioSeleccionado = cbAnio.SelectedItem != null
                    ? Convert.ToInt32(cbAnio.SelectedItem)
                    : DateTime.Now.Year;

                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel|*.xlsx";
                    sfd.Title = "Exportar E/S por Lote y Productor";
                    sfd.FileName = $"Entradas_Salidas_Lote_Productor_{anioSeleccionado}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    ExcelPackage.License.SetNonCommercialPersonal("ReporteResumen");

                    using (var pkg = new ExcelPackage())
                    {
                        var ws = pkg.Workbook.Worksheets.Add("E_S_LOTE_PRODUCTOR");

                        ws.Cells["A1"].Value = "📊 ENTRADAS / SALIDAS POR LOTE Y PRODUCTOR";
                        ws.Cells["A1:I1"].Merge = true;
                        ws.Cells["A1"].Style.Font.Size = 16;
                        ws.Cells["A1"].Style.Font.Bold = true;
                        ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        ws.Cells["A1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        ws.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                        ws.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                        ws.Row(1).Height = 35;

                        ws.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Usuario: {nombreUsuarioActual} | Temporada {anioSeleccionado}";
                        ws.Cells["A2:I2"].Merge = true;
                        ws.Cells["A2"].Style.Font.Size = 10;
                        ws.Cells["A2"].Style.Font.Italic = true;
                        ws.Cells["A2"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                        string[] headers = {
                            "Lote", "Productor", "Cajones Iniciales",
                            "Cajones Salidos", "N° Entradas", "N° Salidas",
                            "Inventario Final", "Semáforo", "Costo"
                        };
                        int rowHeader = 4;

                        for (int i = 0; i < headers.Length; i++)
                        {
                            var cell = ws.Cells[rowHeader, i + 1];
                            cell.Value = headers[i];
                            cell.Style.Font.Bold = true;
                            cell.Style.Font.Color.SetColor(Color.White);
                            cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 102, 178));
                            cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            cell.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                        }
                        ws.Row(rowHeader).Height = 30;

                        int rowData = rowHeader + 1;
                        int totalEntrada = 0, totalSalidos = 0, totalEntradas = 0,
                            totalSalidas = 0, totalInventario = 0;

                        foreach (DataRow row in dtReporteActual.Rows)
                        {
                            string lote = row["lote"]?.ToString() ?? "";
                            string prod = row["productor"]?.ToString() ?? "";
                            int entradaIni = row["entrada_inicial"] != DBNull.Value ? Convert.ToInt32(row["entrada_inicial"]) : 0;
                            int cajonesSal = row["total_cajones_salidos"] != DBNull.Value ? Convert.ToInt32(row["total_cajones_salidos"]) : 0;
                            int entradas = row["entradas"] != DBNull.Value ? Convert.ToInt32(row["entradas"]) : 0;
                            int salidas = row["salidas"] != DBNull.Value ? Convert.ToInt32(row["salidas"]) : 0;
                            int invFinal = row["inventario_final"] != DBNull.Value ? Convert.ToInt32(row["inventario_final"]) : 0;
                            string semaforo = row["semaforo"]?.ToString() ?? "";
                            decimal costo = row["costo"] != DBNull.Value ? Convert.ToDecimal(row["costo"]) : 0;

                            totalEntrada += entradaIni;
                            totalSalidos += cajonesSal;
                            totalEntradas += entradas;
                            totalSalidas += salidas;
                            totalInventario += invFinal;

                            ws.Cells[rowData, 1].Value = lote;
                            ws.Cells[rowData, 2].Value = prod;
                            ws.Cells[rowData, 3].Value = entradaIni;
                            ws.Cells[rowData, 4].Value = cajonesSal;
                            ws.Cells[rowData, 5].Value = entradas;
                            ws.Cells[rowData, 6].Value = salidas;
                            ws.Cells[rowData, 7].Value = invFinal;
                            ws.Cells[rowData, 8].Value = semaforo;
                            ws.Cells[rowData, 9].Value = costo;

                            for (int c = 1; c <= 9; c++)
                                ws.Cells[rowData, c].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                            ws.Cells[rowData, 3].Style.Numberformat.Format = "#,##0";
                            ws.Cells[rowData, 4].Style.Numberformat.Format = "#,##0";
                            ws.Cells[rowData, 5].Style.Numberformat.Format = "#,##0";
                            ws.Cells[rowData, 6].Style.Numberformat.Format = "#,##0";
                            ws.Cells[rowData, 7].Style.Numberformat.Format = "#,##0";
                            ws.Cells[rowData, 9].Style.Numberformat.Format = "$#,##0.00";

                            rowData++;
                        }

                        // Totales
                        rowData++;
                        ws.Cells[rowData, 1].Value = "TOTAL";
                        ws.Cells[rowData, 1].Style.Font.Bold = true;
                        ws.Cells[rowData, 3].Value = totalEntrada;
                        ws.Cells[rowData, 4].Value = totalSalidos;
                        ws.Cells[rowData, 5].Value = totalEntradas;
                        ws.Cells[rowData, 6].Value = totalSalidas;
                        ws.Cells[rowData, 7].Value = totalInventario;

                        for (int c = 1; c <= 9; c++)
                        {
                            ws.Cells[rowData, c].Style.Font.Bold = true;
                            ws.Cells[rowData, c].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                            ws.Cells[rowData, c].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            ws.Cells[rowData, c].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 200));
                        }

                        ws.Cells.AutoFitColumns();
                        pkg.SaveAs(new FileInfo(sfd.FileName));
                    }

                    MetroMessageBox.Show(this, "✅ Reporte E/S por Lote y Productor exportado.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int ParseIntSeguro(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            int.TryParse(s.Replace(",", "").Replace(".", ""), out int result);
            return result;
        }

        // ================================================================
        // LOAD
        // ================================================================
        private void ReportesNivelForm_Load(object sender, EventArgs e)
        {
            // Ya todo cargado en el constructor
        }
    }
}