using Almacen.Helpers;
using MaterialSkin;
using MaterialSkin.Controls;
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
using static Almacen.GlobalVariables;

namespace Almacen
{
    public partial class Form1 : MetroForm
    {
        private string connectionString = string.Empty;
        private string no_empledo;
        private string nom_empledo;
        private int ID_usuario_var;
        private string nivel_var;
        private string conexionstring_emp = string.Empty;
        private DatabaseHelper dbHelper;
        private DataTable dtEntradas;
        private readonly MaterialSkinManager materialSkinManager;
        public Form1(string var_no_empledo, string var_nom_empledo, int ID_usuario, string nivel, string conexionstring_var, string conexionstring_empleados)
        {
            InitializeComponent();

            // ✅ Inicializar MaterialSkinManager (SIN AddFormToManage)
            materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.BlueGrey800,
                Primary.BlueGrey900,
                Primary.BlueGrey500,
                Accent.LightBlue200,
                TextShade.WHITE
            );
            //// Aplicar el tema al control (sin AddFormToManage)
            //materialSkinManager.ColorScheme = new ColorScheme(
            //    Primary.BlueGrey800,
            //    Primary.BlueGrey900,
            //    Primary.BlueGrey500,
            //    Accent.LightBlue200,
            //    TextShade.WHITE
            //);

            no_empledo = var_no_empledo;
            nom_empledo=var_nom_empledo;
            ID_usuario_var = ID_usuario;
            nivel_var = nivel;
            connectionString = conexionstring_var;
            conexionstring_emp = conexionstring_empleados;
            dbHelper = new DatabaseHelper(connectionString);
            ConfigurarEstilos_MP();
            CargarEntradas_MP();
            ConfigurarTemaPersonalizadoAvanzado();
            CargarResumenMovimientosCajones();
        }
        // ===== MOSTRAR TOTALES DEL REPORTE STORAGE TYPE =====
        // ===== MOSTRAR TOTALES DEL REPORTE =====
        private void MostrarTotalesStorageType(DataTable dt)
        {
            try
            {
                int totalCajones = 0;

                foreach (DataRow row in dt.Rows)
                {
                    totalCajones += Convert.ToInt32(row["total_cajones"]);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al calcular totales: {ex.Message}");
            }
        }
        // ===== CONFIGURAR COLUMNAS DEL GRID STORAGE TYPE =====
        private void ConfigurarColumnasStorageType()
        {
            try
            {
                // Configurar columnas si no existen
                if (grid_storage_type.Columns.Count == 0)
                {
                    grid_storage_type.Columns.Clear();
                    grid_storage_type.Columns.Add("productor", "Productor");
                    grid_storage_type.Columns.Add("tipo_almacenamiento", "Tipo Almacenamiento");
                    grid_storage_type.Columns.Add("total_cajones", "Total Cajones");
                }

                grid_storage_type.Columns["productor"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                grid_storage_type.Columns["tipo_almacenamiento"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                grid_storage_type.Columns["total_cajones"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                grid_storage_type.Columns["productor"].HeaderText = "Productor";
                grid_storage_type.Columns["tipo_almacenamiento"].HeaderText = "Tipo Almacenamiento";
                grid_storage_type.Columns["total_cajones"].HeaderText = "Total Cajones";

                grid_storage_type.Columns["total_cajones"].DefaultCellStyle.Format = "N0";
                grid_storage_type.Columns["total_cajones"].DefaultCellStyle.Font =
                    new Font(grid_storage_type.Font, FontStyle.Bold);
                grid_storage_type.Columns["total_cajones"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                // Color de fondo alternado
                grid_storage_type.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);

                // AutoSize
                grid_storage_type.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid_storage_type.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al configurar columnas: {ex.Message}");
            }
        }
        // ===== MÉTODO PARA CARGAR REPORTE POR TIPO DE ALMACENAMIENTO =====
        public void CargarResumenStorageType()
        {
            try
            {
                string query = @"
            SELECT 
                p.nombre AS productor,
                COALESCE(s.tipo_almacenamiento, 'SIN ESPECIFICAR') AS tipo_almacenamiento,
                SUM(s.cajones_llenos + s.cajones_vacios) AS total_cajones
            FROM inventario_saldos s
            INNER JOIN cat_productores p ON s.id_productor = p.id_productor
            WHERE p.activo = TRUE
              AND (s.cajones_llenos > 0 OR s.cajones_vacios > 0)
            GROUP BY p.id_productor, p.nombre, s.tipo_almacenamiento
            ORDER BY p.nombre, s.tipo_almacenamiento";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    grid_storage_type.DataSource = dt;
                    ConfigurarColumnasStorageType();
                    MostrarTotalesStorageType(dt);
                }
                else
                {
                    // Mostrar mensaje de que no hay datos
                    DataTable emptyDt = new DataTable();
                    emptyDt.Columns.Add("productor", typeof(string));
                    emptyDt.Columns.Add("tipo_almacenamiento", typeof(string));
                    emptyDt.Columns.Add("total_cajones", typeof(int));

                    DataRow emptyRow = emptyDt.NewRow();
                    emptyRow["productor"] = "📭 Sin datos de almacenamiento";
                    emptyRow["tipo_almacenamiento"] = "";
                    emptyRow["total_cajones"] = 0;
                    emptyDt.Rows.Add(emptyRow);

                    grid_storage_type.DataSource = emptyDt;
                    ConfigurarColumnasStorageType();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar resumen: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Carga el resumen de movimientos de cajones (entradas/salidas por tipo) en el Grid_vacios_llenos
        /// </summary>
        public void CargarResumenMovimientosCajones()
        {
            try
            {
                string query = @"
            SELECT 
                p.nombre AS productor,
                SUM(CASE 
                    WHEN ic.tipo_movimiento = 'ENTRADA' AND ic.tipo_carga = 'LLENOS' THEN ic.entrada 
                    ELSE 0 
                END) AS entradas_llenos,
                SUM(CASE 
                    WHEN ic.tipo_movimiento = 'ENTRADA' AND ic.tipo_carga = 'VACIOS' THEN ic.entrada 
                    ELSE 0 
                END) AS entradas_vacios,
                SUM(CASE 
                    WHEN ic.tipo_movimiento = 'SALIDA' AND ic.tipo_carga = 'LLENOS' THEN ic.salida 
                    ELSE 0 
                END) AS salidas_llenos,
                SUM(CASE 
                    WHEN ic.tipo_movimiento = 'SALIDA' AND ic.tipo_carga = 'VACIOS' THEN ic.salida 
                    ELSE 0 
                END) AS salidas_vacios
            FROM inventario_cajones ic
            INNER JOIN cat_productores p ON ic.id_productor = p.id_productor
            WHERE p.activo = true
              AND (ic.tipo_carga IN ('LLENOS', 'VACIOS'))
            GROUP BY p.id_productor, p.nombre
            HAVING 
                SUM(CASE 
                    WHEN ic.tipo_movimiento = 'ENTRADA' AND ic.tipo_carga = 'LLENOS' THEN ic.entrada 
                    ELSE 0 
                END) > 0
                OR SUM(CASE 
                    WHEN ic.tipo_movimiento = 'ENTRADA' AND ic.tipo_carga = 'VACIOS' THEN ic.entrada 
                    ELSE 0 
                END) > 0
                OR SUM(CASE 
                    WHEN ic.tipo_movimiento = 'SALIDA' AND ic.tipo_carga = 'LLENOS' THEN ic.salida 
                    ELSE 0 
                END) > 0
                OR SUM(CASE 
                    WHEN ic.tipo_movimiento = 'SALIDA' AND ic.tipo_carga = 'VACIOS' THEN ic.salida 
                    ELSE 0 
                END) > 0
            ORDER BY p.nombre";

                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                // Crear DataTable con estructura para mostrar
                DataTable dtResumen = new DataTable();
                dtResumen.Columns.Add("Productor", typeof(string));
                dtResumen.Columns.Add("Entradas LLENOS", typeof(int));
                dtResumen.Columns.Add("Entradas VACIOS", typeof(int));
                dtResumen.Columns.Add("Salidas LLENOS", typeof(int));
                dtResumen.Columns.Add("Salidas VACIOS", typeof(int));

                int totalEntradasLlenos = 0;
                int totalEntradasVacios = 0;
                int totalSalidasLlenos = 0;
                int totalSalidasVacios = 0;

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        DataRow newRow = dtResumen.NewRow();
                        newRow["Productor"] = row["productor"].ToString();
                        newRow["Entradas LLENOS"] = Convert.ToInt32(row["entradas_llenos"]);
                        newRow["Entradas VACIOS"] = Convert.ToInt32(row["entradas_vacios"]);
                        newRow["Salidas LLENOS"] = Convert.ToInt32(row["salidas_llenos"]);
                        newRow["Salidas VACIOS"] = Convert.ToInt32(row["salidas_vacios"]);
                        dtResumen.Rows.Add(newRow);

                        totalEntradasLlenos += Convert.ToInt32(row["entradas_llenos"]);
                        totalEntradasVacios += Convert.ToInt32(row["entradas_vacios"]);
                        totalSalidasLlenos += Convert.ToInt32(row["salidas_llenos"]);
                        totalSalidasVacios += Convert.ToInt32(row["salidas_vacios"]);
                    }

                    // ✅ Agregar fila de totales
                    DataRow totalRow = dtResumen.NewRow();
                    totalRow["Productor"] = "📊 TOTAL GENERAL";
                    totalRow["Entradas LLENOS"] = totalEntradasLlenos;
                    totalRow["Entradas VACIOS"] = totalEntradasVacios;
                    totalRow["Salidas LLENOS"] = totalSalidasLlenos;
                    totalRow["Salidas VACIOS"] = totalSalidasVacios;
                    dtResumen.Rows.Add(totalRow);
                }
                else
                {
                    // Sin datos
                    DataRow emptyRow = dtResumen.NewRow();
                    emptyRow["Productor"] = "📭 Sin movimientos de cajones";
                    emptyRow["Entradas LLENOS"] = 0;
                    emptyRow["Entradas VACIOS"] = 0;
                    emptyRow["Salidas LLENOS"] = 0;
                    emptyRow["Salidas VACIOS"] = 0;
                    dtResumen.Rows.Add(emptyRow);
                }

                // ✅ Asignar al grid
                Grid_vacios_llenos.DataSource = dtResumen;
                ConfigurarGridMovimientosCajones();
                Grid_vacios_llenos.ClearSelection();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar resumen de movimientos de cajones: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Configura las columnas del Grid_vacios_llenos
        /// </summary>
        private void ConfigurarGridMovimientosCajones()
        {
            if (Grid_vacios_llenos.Columns.Contains("Productor"))
            {
                Grid_vacios_llenos.Columns["Productor"].HeaderText = "Productor";
                Grid_vacios_llenos.Columns["Productor"].DefaultCellStyle.Font =
                    new Font(Grid_vacios_llenos.Font, FontStyle.Regular);
                Grid_vacios_llenos.Columns["Productor"].FillWeight = 30;
            }

            if (Grid_vacios_llenos.Columns.Contains("Entradas LLENOS"))
            {
                Grid_vacios_llenos.Columns["Entradas LLENOS"].HeaderText = "Entradas LLENOS";
                Grid_vacios_llenos.Columns["Entradas LLENOS"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
                Grid_vacios_llenos.Columns["Entradas LLENOS"].DefaultCellStyle.Format = "N0";
                Grid_vacios_llenos.Columns["Entradas LLENOS"].FillWeight = 17;
                Grid_vacios_llenos.Columns["Entradas LLENOS"].DefaultCellStyle.BackColor = Color.FromArgb(220, 240, 220);
            }

            if (Grid_vacios_llenos.Columns.Contains("Entradas VACIOS"))
            {
                Grid_vacios_llenos.Columns["Entradas VACIOS"].HeaderText = "Entradas VACIOS";
                Grid_vacios_llenos.Columns["Entradas VACIOS"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
                Grid_vacios_llenos.Columns["Entradas VACIOS"].DefaultCellStyle.Format = "N0";
                Grid_vacios_llenos.Columns["Entradas VACIOS"].FillWeight = 17;
                Grid_vacios_llenos.Columns["Entradas VACIOS"].DefaultCellStyle.BackColor = Color.FromArgb(220, 235, 255);
            }

            if (Grid_vacios_llenos.Columns.Contains("Salidas LLENOS"))
            {
                Grid_vacios_llenos.Columns["Salidas LLENOS"].HeaderText = "Salidas LLENOS";
                Grid_vacios_llenos.Columns["Salidas LLENOS"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
                Grid_vacios_llenos.Columns["Salidas LLENOS"].DefaultCellStyle.Format = "N0";
                Grid_vacios_llenos.Columns["Salidas LLENOS"].FillWeight = 17;
                Grid_vacios_llenos.Columns["Salidas LLENOS"].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 220);
            }

            if (Grid_vacios_llenos.Columns.Contains("Salidas VACIOS"))
            {
                Grid_vacios_llenos.Columns["Salidas VACIOS"].HeaderText = "Salidas VACIOS";
                Grid_vacios_llenos.Columns["Salidas VACIOS"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
                Grid_vacios_llenos.Columns["Salidas VACIOS"].DefaultCellStyle.Format = "N0";
                Grid_vacios_llenos.Columns["Salidas VACIOS"].FillWeight = 17;
                Grid_vacios_llenos.Columns["Salidas VACIOS"].DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 235);
            }

            // ✅ Estilo especial para la fila de total
            foreach (DataGridViewRow row in Grid_vacios_llenos.Rows)
            {
                if (row.Cells["Productor"].Value?.ToString()?.Contains("TOTAL GENERAL") == true)
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                    row.DefaultCellStyle.Font = new Font(Grid_vacios_llenos.Font, FontStyle.Bold);
                    row.DefaultCellStyle.ForeColor = Color.DarkBlue;
                    break;
                }
            }

            // ✅ Establecer altura del header
            Grid_vacios_llenos.ColumnHeadersHeight = 45;
            Grid_vacios_llenos.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
        }

        /// <summary>
        /// Crea un tema personalizado con el color #00aedb
        /// </summary>
        private void ConfigurarTemaPersonalizadoAvanzado()
        {
            // Convertir #00aedb a Color
            Color primaryColor = Color.FromArgb(0, 174, 219); // #00aedb
            Color primaryDarkColor = Color.FromArgb(0, 130, 170);
            Color primaryLightColor = Color.FromArgb(100, 210, 240);
            Color accentColor = Color.FromArgb(0, 200, 250);
            Color textColor = Color.White;
            Color backgroundColor = Color.FromArgb(240, 248, 255);

            // Inicializar MaterialSkinManager
            //materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;

            // ✅ USAR UN COLOR PREDEFINIDO Y LUEGO SOBRESCRIBIR
            // MaterialSkin no permite colores personalizados directamente,
            // pero podemos usar el más cercano y luego hacer override en los controles
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.LightBlue700,
                Primary.LightBlue900,
                Primary.LightBlue500,
                Accent.LightBlue200,
                TextShade.WHITE
            );

            // ✅ Personalizar colores específicos después de la inicialización
            // Nota: Esto requiere que los controles sean accesibles
            this.BackColor = backgroundColor;
        }

        /// <summary>
        /// Aplica colores personalizados a todos los controles (recursivo)
        /// </summary>
        private void AplicarColoresPersonalizados(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                // Cambiar color de fondo de labels, buttons, etc.
                if (control is MaterialLabel label)
                {
                    label.ForeColor = Color.FromArgb(0, 174, 219);
                }
                else if (control is MaterialButton button)
                {
                    button.BackColor = Color.FromArgb(0, 174, 219);
                    button.ForeColor = Color.White;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 0;
                }
                else if (control is MaterialTabSelector selector)
                {
                    selector.BackColor = Color.FromArgb(0, 174, 219);
                    selector.ForeColor = Color.White;
                }

                // Recursivo para controles hijos
                if (control.HasChildren)
                {
                    AplicarColoresPersonalizados(control);
                }
            }
        }
        private void ConfigurarEstilos_MP()
        {
            gridEntradas.AutoGenerateColumns = false;
            gridEntradas.AllowUserToAddRows = false;
            gridEntradas.AllowUserToDeleteRows = false;
            gridEntradas.ReadOnly = true;
            gridEntradas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridEntradas.MultiSelect = false;
            gridEntradas.RowHeadersVisible = false;
            gridEntradas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        /// <summary>
        /// Carga el resumen de cajones por productor en el Grid_resumen_cajones
        /// </summary>
        public void CargarResumenCajones()
        {
            try
            {
                string query = @"
            SELECT 
                p.nombre AS productor,
                SUM(s.cajones_prestados) AS cajones_prestados,
                SUM(s.cajones_adeudo) AS cajones_adeudo
            FROM inventario_saldos s
            INNER JOIN cat_productores p ON s.id_productor = p.id_productor
            WHERE p.activo = true
              AND (s.cajones_prestados > 0 OR s.cajones_adeudo > 0)
            GROUP BY p.id_productor, p.nombre
            ORDER BY p.nombre";

                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                // Crear DataTable con estructura para mostrar
                DataTable dtResumen = new DataTable();
                dtResumen.Columns.Add("Productor", typeof(string));
                dtResumen.Columns.Add("Cajones Prestados", typeof(int));
                dtResumen.Columns.Add("Cajones en Adeudo", typeof(int));

                int totalPrestados = 0;
                int totalAdeudo = 0;

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        DataRow newRow = dtResumen.NewRow();
                        newRow["Productor"] = row["productor"].ToString();
                        newRow["Cajones Prestados"] = Convert.ToInt32(row["cajones_prestados"]);
                        newRow["Cajones en Adeudo"] = Convert.ToInt32(row["cajones_adeudo"]);
                        dtResumen.Rows.Add(newRow);

                        totalPrestados += Convert.ToInt32(row["cajones_prestados"]);
                        totalAdeudo += Convert.ToInt32(row["cajones_adeudo"]);
                    }

                    // ✅ Agregar fila de totales
                    DataRow totalRow = dtResumen.NewRow();
                    totalRow["Productor"] = "📊 TOTAL GENERAL";
                    totalRow["Cajones Prestados"] = totalPrestados;
                    totalRow["Cajones en Adeudo"] = totalAdeudo;
                    dtResumen.Rows.Add(totalRow);
                }
                else
                {
                    // Sin datos
                    DataRow emptyRow = dtResumen.NewRow();
                    emptyRow["Productor"] = "📭 Sin movimientos de cajones";
                    emptyRow["Cajones Prestados"] = 0;
                    emptyRow["Cajones en Adeudo"] = 0;
                    dtResumen.Rows.Add(emptyRow);
                }

                // ✅ Asignar al grid
                Grid_resumen_cajones.DataSource = dtResumen;
                ConfigurarGridResumenCajones();
                Grid_resumen_cajones.ClearSelection();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar resumen de cajones: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Configura las columnas del Grid_resumen_cajones
        /// </summary>
        private void ConfigurarGridResumenCajones()
        {
            if (Grid_resumen_cajones.Columns.Contains("Productor"))
            {
                Grid_resumen_cajones.Columns["Productor"].HeaderText = "Productor";
                Grid_resumen_cajones.Columns["Productor"].DefaultCellStyle.Font =
                    new Font(Grid_resumen_cajones.Font, FontStyle.Regular);
                //Grid_resumen_cajones.Columns["Productor"].FillWeight = 40;
            }

            if (Grid_resumen_cajones.Columns.Contains("Cajones Prestados"))
            {
                Grid_resumen_cajones.Columns["Cajones Prestados"].HeaderText = "Cajones Prestados";
                Grid_resumen_cajones.Columns["Cajones Prestados"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
                Grid_resumen_cajones.Columns["Cajones Prestados"].DefaultCellStyle.Format = "N0";
                //Grid_resumen_cajones.Columns["Cajones Prestados"].FillWeight = 30;
            }

            if (Grid_resumen_cajones.Columns.Contains("Cajones en Adeudo"))
            {
                Grid_resumen_cajones.Columns["Cajones en Adeudo"].HeaderText = "Cajones en Adeudo";
                Grid_resumen_cajones.Columns["Cajones en Adeudo"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
                Grid_resumen_cajones.Columns["Cajones en Adeudo"].DefaultCellStyle.Format = "N0";
                //Grid_resumen_cajones.Columns["Cajones en Adeudo"].FillWeight = 30;
            }

            // ✅ Estilo especial para la fila de total
            foreach (DataGridViewRow row in Grid_resumen_cajones.Rows)
            {
                if (row.Cells["Productor"].Value?.ToString()?.Contains("TOTAL GENERAL") == true)
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                    row.DefaultCellStyle.Font = new Font(Grid_resumen_cajones.Font, FontStyle.Bold);
                    row.DefaultCellStyle.ForeColor = Color.DarkBlue;
                    break;
                }
            }

            // ✅ Establecer altura del header
            Grid_resumen_cajones.ColumnHeadersHeight = 45;
            Grid_resumen_cajones.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
        }
        public void CargarEntradas_MP()
        {
            try
            {
                string query = @"
            SELECT 
                m.id_entrada,
                m.fecha_entrada,
                m.lote,
                m.id_productor,
                p.nombre AS productor,
                m.id_variedad,
                v.nombre AS variedad,
                m.id_procedencia,
                m.procedencia,
                m.id_chofer,
                m.nombre_chofer AS chofer,
                m.logo,
                m.trailer,
                m.entrada_cajones,
                m.peso_bruto,
                m.peso_tara,
                m.peso_neto,
                m.peso_promedio,
                m.peso_tara_unidad,
                m.peso_pico_largo,
                m.diferencia_kg,
                m.tamanio,
                m.apuro,
                m.etiqueta,
                m.semaforo,
                m.sugerencia_produccion,
                m.ubicacion,
                m.costo,
                m.observaciones,
                COALESCE(SUM(rmpd.cantidad_cajones), 0) AS entregas,
                COALESCE(
                    (SELECT SUM(sm.cantidad_cajones) 
                     FROM salidas_merma sm 
                     WHERE sm.id_entrada_materia_prima = m.id_entrada 
                       AND sm.activo = true), 0
                ) AS merma_acumulada,
                (m.entrada_cajones - COALESCE(SUM(rmpd.cantidad_cajones), 0) - 
                 COALESCE(
                    (SELECT SUM(sm.cantidad_cajones) 
                     FROM salidas_merma sm 
                     WHERE sm.id_entrada_materia_prima = m.id_entrada 
                       AND sm.activo = true), 0
                 )) AS restante,
                TO_CHAR(m.fecha_registro, 'DD/MM/YYYY HH24:MI') AS fecha_registro,
                (CURRENT_DATE - m.fecha_entrada) AS dias_anaquel,
                (CURRENT_DATE - m.fecha_entrada) || ' días' AS tiempo_anaquel
            FROM materia_prima_entrada m
            LEFT JOIN cat_productores p ON m.id_productor = p.id_productor
            LEFT JOIN cat_variedades v ON m.id_variedad = v.id_variedad
            LEFT JOIN requisiciones_materia_prima_detalle rmpd 
                ON m.id_entrada = rmpd.id_entrada_materia_prima
            WHERE 1=1
            GROUP BY m.id_entrada, m.fecha_entrada, m.lote, m.id_productor, p.nombre, 
                     m.id_variedad, v.nombre, m.id_procedencia, m.procedencia, 
                     m.id_chofer, m.nombre_chofer, m.logo, m.trailer, 
                     m.entrada_cajones, m.peso_promedio, m.peso_tara_unidad,
                     m.peso_bruto, m.peso_tara, m.peso_neto, m.peso_pico_largo, 
                     m.diferencia_kg, m.tamanio, m.apuro, m.etiqueta,
                     m.semaforo, m.sugerencia_produccion, m.ubicacion,
                     m.costo, m.observaciones, m.fecha_registro
            ORDER BY m.fecha_entrada DESC, m.id_entrada DESC";

                dtEntradas = dbHelper.ExecuteSelectQuery(query);

                if (dtEntradas != null)
                {
                    gridEntradas.DataSource = dtEntradas;
                    ConfigurarColumnasGrid();
                    gridEntradas.Columns[0].Visible = false; // Mostrar ID de entrada
                }
                else
                {
                    gridEntradas.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar entradas: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasGrid()
        {
            gridEntradas.Columns.Clear();

            var columns = new (string name, string header, string property, int fillWeight, bool visible)[]
            {
        // Columnas ocultas (ID)
        ("id_entrada", "ID", "id_entrada", 10, false),
        ("id_productor", "ID Productor", "id_productor", 0, false),
        ("id_variedad", "ID Variedad", "id_variedad", 0, false),
        ("id_procedencia", "ID Procedencia", "id_procedencia", 0, false),
        ("id_chofer", "ID Chofer", "id_chofer", 0, false),
        ("dias_anaquel", "Días", "dias_anaquel", 0, false),

        // Columnas visibles
        ("fecha_entrada", "Fecha", "fecha_entrada", 8, true),
        ("tiempo_anaquel", "Tiempo Anaquel", "tiempo_anaquel", 8, true),
        ("lote", "Lote", "lote", 4, true),
        ("productor", "Productor", "productor", 10, true),
        ("variedad", "Variedad", "variedad", 8, true),
        ("logo", "Logo", "logo", 8, true),
        ("trailer", "Tráiler", "trailer", 6, true),
        ("entrada_cajones", "Cajones", "entrada_cajones", 5, true),
        ("entregas", "Entregas", "entregas", 5, true),
        ("restante", "Restante", "restante", 5, true),
        ("peso_neto", "Kilos", "peso_neto", 7, true),
        ("peso_pico_largo", "Kilos(Pico Largo)", "peso_pico_largo", 7, true),
        ("tamanio", "Tamaño", "tamanio", 6, true),
        ("etiqueta", "Etiqueta", "etiqueta", 6, true),
        ("sugerencia_produccion", "Sugerencia", "sugerencia_produccion", 8, true),
        ("ubicacion", "Ubicación", "ubicacion", 8, true),
        ("semaforo", "Semáforo", "semaforo", 8, true)
            };

            foreach (var col in columns)
            {
                if (!col.visible)
                {
                    gridEntradas.Columns.Add(new DataGridViewTextBoxColumn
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
                    gridEntradas.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
                        FillWeight = col.fillWeight
                    });
                }
            }

            gridEntradas.ColumnHeadersHeight = 45;
            gridEntradas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
        }
        private void inventarioToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CargaInventariosform inventariosform2 = new CargaInventariosform(this, ID_usuario_var, nom_empledo, connectionString);
            inventariosform2.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarInventario();
            CargarResumenCajones();
            CargarResumenStorageType();
            gridEntradas.ClearSelection();
        }
        public void CargarInventario()
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                string query = @"
            SELECT 
                c.op as OP,
                SUM(c.kilos) as TOTAL_KILOS,
                COUNT(c.no_cajon) as TOTAL_CAJONES,
                MIN(c.fecha_produccion) as MAS_ANTIGUO,
                MAX(c.fecha_produccion) as MAS_RECIENTE
            FROM contenedores c
            INNER JOIN estados_contenedor ec ON c.id_contenedor = ec.id_contenedor AND ec.es_actual = TRUE
            INNER JOIN cat_estados e ON ec.id_estado = e.id_estado
            WHERE c.activo = TRUE
              AND e.tipo NOT IN ('embarques', 'produccion')
            GROUP BY c.op
            HAVING SUM(c.kilos) > 0
            ORDER BY c.op ASC";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                if (dt == null || dt.Rows.Count == 0)
                {
                    DataTable emptyDt = new DataTable();
                    emptyDt.Columns.Add("OP", typeof(string));
                    emptyDt.Columns.Add("TOTAL_KILOS", typeof(decimal));
                    emptyDt.Columns.Add("TOTAL_CAJONES", typeof(int));
                    emptyDt.Columns.Add("MAS_ANTIGUO", typeof(DateTime));
                    emptyDt.Columns.Add("MAS_RECIENTE", typeof(DateTime));

                    DataRow emptyRow = emptyDt.NewRow();
                    emptyRow["OP"] = "📭 Sin inventario en almacén";
                    emptyRow["TOTAL_KILOS"] = 0;
                    emptyRow["TOTAL_CAJONES"] = 0;
                    emptyRow["MAS_ANTIGUO"] = DBNull.Value;
                    emptyRow["MAS_RECIENTE"] = DBNull.Value;
                    emptyDt.Rows.Add(emptyRow);

                    grid_Inventario.DataSource = emptyDt;
                    ConfigurarGridResumen();
                    return;
                }

                // Crear DataTable con total
                DataTable dtConTotal = new DataTable();
                dtConTotal.Columns.Add("OP", typeof(string));
                dtConTotal.Columns.Add("TOTAL_KILOS", typeof(decimal));
                dtConTotal.Columns.Add("TOTAL_CAJONES", typeof(int));
                dtConTotal.Columns.Add("MAS_ANTIGUO", typeof(DateTime));
                dtConTotal.Columns.Add("MAS_RECIENTE", typeof(DateTime));

                decimal totalKilos = 0;
                int totalCajones = 0;

                foreach (DataRow row in dt.Rows)
                {
                    DataRow newRow = dtConTotal.NewRow();
                    newRow["OP"] = row["OP"].ToString();
                    newRow["TOTAL_KILOS"] = Convert.ToDecimal(row["TOTAL_KILOS"]);
                    newRow["TOTAL_CAJONES"] = Convert.ToInt32(row["TOTAL_CAJONES"]);
                    newRow["MAS_ANTIGUO"] = row["MAS_ANTIGUO"] != DBNull.Value ? Convert.ToDateTime(row["MAS_ANTIGUO"]) : (object)DBNull.Value;
                    newRow["MAS_RECIENTE"] = row["MAS_RECIENTE"] != DBNull.Value ? Convert.ToDateTime(row["MAS_RECIENTE"]) : (object)DBNull.Value;
                    dtConTotal.Rows.Add(newRow);

                    totalKilos += Convert.ToDecimal(row["TOTAL_KILOS"]);
                    totalCajones += Convert.ToInt32(row["TOTAL_CAJONES"]);
                }

                DataRow totalRow = dtConTotal.NewRow();
                totalRow["OP"] = "📊 TOTAL GENERAL";
                totalRow["TOTAL_KILOS"] = totalKilos;
                totalRow["TOTAL_CAJONES"] = totalCajones;
                totalRow["MAS_ANTIGUO"] = DBNull.Value;
                totalRow["MAS_RECIENTE"] = DBNull.Value;
                dtConTotal.Rows.Add(totalRow);

                grid_Inventario.DataSource = dtConTotal;
                grid_Inventario.ClearSelection();
                ConfigurarGridResumen();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar inventario: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarGridResumen()
        {
            if (grid_Inventario.Columns.Contains("OP"))
            {
                grid_Inventario.Columns["OP"].HeaderText = "OP";
                grid_Inventario.Columns["OP"].DefaultCellStyle.Font = new Font(grid_Inventario.Font, FontStyle.Regular);
            }

            if (grid_Inventario.Columns.Contains("TOTAL_KILOS"))
            {
                grid_Inventario.Columns["TOTAL_KILOS"].HeaderText = "Total Kilos";
                grid_Inventario.Columns["TOTAL_KILOS"].DefaultCellStyle.Format = "N2";
                grid_Inventario.Columns["TOTAL_KILOS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (grid_Inventario.Columns.Contains("TOTAL_CAJONES"))
            {
                grid_Inventario.Columns["TOTAL_CAJONES"].HeaderText = "Cajones";
                grid_Inventario.Columns["TOTAL_CAJONES"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (grid_Inventario.Columns.Contains("MAS_ANTIGUO"))
            {
                grid_Inventario.Columns["MAS_ANTIGUO"].HeaderText = "Producción Más Antigua";
                grid_Inventario.Columns["MAS_ANTIGUO"].DefaultCellStyle.Format = "dd/MM/yyyy";
                grid_Inventario.Columns["MAS_ANTIGUO"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (grid_Inventario.Columns.Contains("MAS_RECIENTE"))
            {
                grid_Inventario.Columns["MAS_RECIENTE"].HeaderText = "Producción Más Reciente";
                grid_Inventario.Columns["MAS_RECIENTE"].DefaultCellStyle.Format = "dd/MM/yyyy";
                grid_Inventario.Columns["MAS_RECIENTE"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // ✅ Estilo especial para la fila de total
            foreach (DataGridViewRow row in grid_Inventario.Rows)
            {
                if (row.Cells["OP"].Value?.ToString()?.Contains("TOTAL GENERAL") == true)
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                    row.DefaultCellStyle.Font = new Font(grid_Inventario.Font, FontStyle.Bold);
                    row.DefaultCellStyle.ForeColor = Color.DarkBlue;
                    row.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                    // Centrar los valores numéricos
                    row.Cells["TOTAL_KILOS"].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    row.Cells["TOTAL_CAJONES"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    break;
                }
            }
        }

        private void categoriaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            categorias_form categoriasForm = new categorias_form(connectionString);
            categoriasForm.Show();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void materialToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CatUbicacionesForm catUbicacionesForm = new CatUbicacionesForm(ID_usuario_var, nom_empledo, connectionString);
            catUbicacionesForm.Show();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CostosOPForm costosOPForm = new CostosOPForm(ID_usuario_var, nom_empledo, connectionString);
            costosOPForm.Show();
        }

        private void cmbTipoFiltroInventario_SelectedIndexChanged(object sender, EventArgs e)
        {
            string seleccion = cmbTipoFiltroInventario.SelectedItem?.ToString() ?? "Todos los registros";

            switch (seleccion)
            {
                case "Todos los registros":
                    txtFiltroOPInventario.Enabled = false;
                    dtpFechaDesdeInventario.Enabled = false;
                    dtpFechaHastaInventario.Enabled = false;
                    txtFiltroOPInventario.Clear();
                    break;

                case "Por OP":
                    txtFiltroOPInventario.Enabled = true;
                    dtpFechaDesdeInventario.Enabled = false;
                    dtpFechaHastaInventario.Enabled = false;
                    txtFiltroOPInventario.Focus();
                    break;

                case "Por rango de fechas":
                    txtFiltroOPInventario.Enabled = false;
                    dtpFechaDesdeInventario.Enabled = true;
                    dtpFechaHastaInventario.Enabled = true;
                    dtpFechaDesdeInventario.Focus();
                    break;

                case "Por OP y rango de fechas":
                    txtFiltroOPInventario.Enabled = true;
                    dtpFechaDesdeInventario.Enabled = true;
                    dtpFechaHastaInventario.Enabled = true;
                    txtFiltroOPInventario.Focus();
                    break;
            }
        }

        private void btnFiltrarInventario_Click(object sender, EventArgs e)
        {
            string seleccion = cmbTipoFiltroInventario.SelectedItem?.ToString() ?? "Todos los registros";
            string opFiltro = "";
            DateTime? fechaDesde = null;
            DateTime? fechaHasta = null;

            switch (seleccion)
            {
                case "Todos los registros":
                    break;

                case "Por OP":
                    opFiltro = txtFiltroOPInventario.Text.Trim();
                    if (string.IsNullOrWhiteSpace(opFiltro))
                    {
                        MetroMessageBox.Show(this, "Ingrese una OP para filtrar.", "Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtFiltroOPInventario.Focus();
                        return;
                    }
                    break;

                case "Por rango de fechas":
                    fechaDesde = dtpFechaDesdeInventario.Value;
                    fechaHasta = dtpFechaHastaInventario.Value;
                    if (fechaDesde > fechaHasta)
                    {
                        MetroMessageBox.Show(this, "La fecha 'Desde' no puede ser mayor que 'Hasta'.", "Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dtpFechaDesdeInventario.Focus();
                        return;
                    }
                    break;

                case "Por OP y rango de fechas":
                    opFiltro = txtFiltroOPInventario.Text.Trim();
                    if (string.IsNullOrWhiteSpace(opFiltro))
                    {
                        MetroMessageBox.Show(this, "Ingrese una OP para filtrar.", "Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtFiltroOPInventario.Focus();
                        return;
                    }

                    fechaDesde = dtpFechaDesdeInventario.Value;
                    fechaHasta = dtpFechaHastaInventario.Value;
                    if (fechaDesde > fechaHasta)
                    {
                        MetroMessageBox.Show(this, "La fecha 'Desde' no puede ser mayor que 'Hasta'.", "Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dtpFechaDesdeInventario.Focus();
                        return;
                    }
                    break;
            }

            CargarInventarioConFiltros(opFiltro, fechaDesde, fechaHasta);
        }

        private void btnLimpiarFiltrosInventario_Click(object sender, EventArgs e)
        {
            cmbTipoFiltroInventario.SelectedIndex = 0;
            txtFiltroOPInventario.Clear();
            dtpFechaDesdeInventario.Value = DateTime.Now.AddYears(-1);
            dtpFechaHastaInventario.Value = DateTime.Now;

            txtFiltroOPInventario.Enabled = false;
            dtpFechaDesdeInventario.Enabled = false;
            dtpFechaHastaInventario.Enabled = false;

            CargarInventario();
        }
        public void CargarInventarioConFiltros(string opFiltro = "", DateTime? fechaDesde = null, DateTime? fechaHasta = null)
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                string query = @"
            SELECT 
                c.op as OP,
                SUM(c.kilos) as TOTAL_KILOS,
                COUNT(c.no_cajon) as TOTAL_CAJONES,
                MIN(c.fecha_produccion) as MAS_ANTIGUO,
                MAX(c.fecha_produccion) as MAS_RECIENTE
            FROM contenedores c
            INNER JOIN estados_contenedor ec ON c.id_contenedor = ec.id_contenedor AND ec.es_actual = TRUE
            INNER JOIN cat_estados e ON ec.id_estado = e.id_estado
            WHERE c.activo = TRUE
              AND e.tipo NOT IN ('embarques', 'produccion')";

                if (!string.IsNullOrWhiteSpace(opFiltro))
                {
                    query += $" AND c.op ILIKE '%{opFiltro.Replace("'", "''")}%'";
                }

                if (fechaDesde.HasValue)
                {
                    query += $" AND c.fecha_produccion >= '{fechaDesde.Value:yyyy-MM-dd}'";
                }

                if (fechaHasta.HasValue)
                {
                    query += $" AND c.fecha_produccion <= '{fechaHasta.Value:yyyy-MM-dd}'";
                }

                query += @"
            GROUP BY c.op
            HAVING SUM(c.kilos) > 0
            ORDER BY c.op ASC";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                DataTable dtConTotal = new DataTable();
                dtConTotal.Columns.Add("OP", typeof(string));
                dtConTotal.Columns.Add("TOTAL_KILOS", typeof(decimal));
                dtConTotal.Columns.Add("TOTAL_CAJONES", typeof(int));
                dtConTotal.Columns.Add("MAS_ANTIGUO", typeof(DateTime));
                dtConTotal.Columns.Add("MAS_RECIENTE", typeof(DateTime));

                decimal totalKilos = 0;
                int totalCajones = 0;

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        DataRow newRow = dtConTotal.NewRow();
                        newRow["OP"] = row["OP"].ToString();
                        newRow["TOTAL_KILOS"] = Convert.ToDecimal(row["TOTAL_KILOS"]);
                        newRow["TOTAL_CAJONES"] = Convert.ToInt32(row["TOTAL_CAJONES"]);
                        newRow["MAS_ANTIGUO"] = row["MAS_ANTIGUO"] != DBNull.Value ? Convert.ToDateTime(row["MAS_ANTIGUO"]) : (object)DBNull.Value;
                        newRow["MAS_RECIENTE"] = row["MAS_RECIENTE"] != DBNull.Value ? Convert.ToDateTime(row["MAS_RECIENTE"]) : (object)DBNull.Value;
                        dtConTotal.Rows.Add(newRow);

                        totalKilos += Convert.ToDecimal(row["TOTAL_KILOS"]);
                        totalCajones += Convert.ToInt32(row["TOTAL_CAJONES"]);
                    }

                    DataRow totalRow = dtConTotal.NewRow();
                    totalRow["OP"] = "📊 TOTAL GENERAL";
                    totalRow["TOTAL_KILOS"] = totalKilos;
                    totalRow["TOTAL_CAJONES"] = totalCajones;
                    totalRow["MAS_ANTIGUO"] = DBNull.Value;
                    totalRow["MAS_RECIENTE"] = DBNull.Value;
                    dtConTotal.Rows.Add(totalRow);
                }
                else
                {
                    DataRow emptyRow = dtConTotal.NewRow();
                    emptyRow["OP"] = "📭 Sin inventario en almacén";
                    emptyRow["TOTAL_KILOS"] = 0;
                    emptyRow["TOTAL_CAJONES"] = 0;
                    emptyRow["MAS_ANTIGUO"] = DBNull.Value;
                    emptyRow["MAS_RECIENTE"] = DBNull.Value;
                    dtConTotal.Rows.Add(emptyRow);
                }

                grid_Inventario.DataSource = dtConTotal;
                grid_Inventario.ClearSelection();
                ConfigurarGridResumen();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar inventario: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportarExcelInventario_Click(object sender, EventArgs e)
        {
            if (grid_Inventario.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay datos para exportar.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = "Exportar Inventario por OP";
                saveFileDialog.FileName = $"Inventario_OP_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("InventarioOP");
                    int totalRegistros = 0;
                    decimal sumatoriaKilos = 0;
                    int sumatoriaCajones = 0;
                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Inventario por OP");

                        // ========== TÍTULO ==========
                        worksheet.Cells["A1"].Value = "📦 INVENTARIO POR OP";
                        worksheet.Cells["A1:E1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 18;
                        worksheet.Cells["A1"].Style.Font.Bold = true;
                        worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                        worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Row(1).Height = 35;

                        // ========== SUBTÍTULO CON FILTROS ==========
                        string filtros = "Todos los registros";
                        string seleccion = cmbTipoFiltroInventario.SelectedItem?.ToString() ?? "Todos los registros";
                        if (!string.IsNullOrWhiteSpace(txtFiltroOPInventario.Text))
                            filtros = $"OP: {txtFiltroOPInventario.Text}";
                        if (dtpFechaDesdeInventario.Value != DateTime.Now.AddYears(-1) || dtpFechaHastaInventario.Value != DateTime.Now)
                            filtros += $" | Fechas: {dtpFechaDesdeInventario.Value:dd/MM/yyyy} - {dtpFechaHastaInventario.Value:dd/MM/yyyy}";

                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Filtros aplicados: {filtros}";
                        worksheet.Cells["A2:E2"].Merge = true;
                        worksheet.Cells["A2"].Style.Font.Size = 10;
                        worksheet.Cells["A2"].Style.Font.Italic = true;
                        worksheet.Row(2).Height = 20;

                        // ========== ENCABEZADOS ==========
                        int rowHeader = 4;
                        string[] headers = { "OP", "Total Kilos", "Cajones", "Más Antiguo", "Más Reciente" };
                        string[] columns = { "OP", "TOTAL_KILOS", "TOTAL_CAJONES", "MAS_ANTIGUO", "MAS_RECIENTE" };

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
                        

                        foreach (DataGridViewRow row in grid_Inventario.Rows)
                        {
                            if (row.IsNewRow) continue;

                            string op = row.Cells["OP"].Value?.ToString() ?? "";
                            bool esTotal = op.Contains("TOTAL GENERAL");

                            for (int i = 0; i < columns.Length; i++)
                            {
                                var cell = worksheet.Cells[rowData, i + 1];
                                object valor = row.Cells[columns[i]].Value;

                                if (valor == null || valor == DBNull.Value)
                                {
                                    cell.Value = "";
                                }
                                else
                                {
                                    cell.Value = valor;
                                }

                                // Alineación
                                if (i == 1 || i == 2) // Kilos y Cajones
                                {
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                    if (i == 1)
                                        cell.Style.Numberformat.Format = "#,##0.00";
                                }
                                else if (i == 3 || i == 4) // Fechas
                                {
                                    if (valor != null && valor != DBNull.Value && DateTime.TryParse(valor.ToString(), out DateTime fecha))
                                    {
                                        cell.Value = fecha;
                                        cell.Style.Numberformat.Format = "dd/MM/yyyy HH:mm";
                                    }
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                }
                                else
                                {
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                                }

                                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                                // Estilo para la fila de total
                                if (esTotal)
                                {
                                    cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 235, 156));
                                    cell.Style.Font.Bold = true;
                                }
                            }

                            if (!esTotal)
                            {
                                totalRegistros++;
                                if (decimal.TryParse(row.Cells["TOTAL_KILOS"].Value?.ToString(), out decimal kilos))
                                    sumatoriaKilos += kilos;
                                if (int.TryParse(row.Cells["TOTAL_CAJONES"].Value?.ToString(), out int cajones))
                                    sumatoriaCajones += cajones;
                            }

                            rowData++;
                        }

                        // ========== PIE DE PÁGINA CON RESUMEN ==========
                        int rowFooter = rowData + 2;
                        worksheet.Cells[$"A{rowFooter}"].Value = "📊 RESUMEN";
                        worksheet.Cells[$"A{rowFooter}:E{rowFooter}"].Merge = true;
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Size = 12;

                        rowFooter++;
                        worksheet.Cells[$"A{rowFooter}"].Value = $"Total de OPs: {totalRegistros}";
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"B{rowFooter}"].Value = $"Total Kilos: {sumatoriaKilos:N2}";
                        worksheet.Cells[$"B{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"C{rowFooter}"].Value = $"Total Cajones: {sumatoriaCajones}";
                        worksheet.Cells[$"C{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"D{rowFooter}"].Value = $"Generado por: {nom_empledo}";
                        worksheet.Cells[$"D{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells.AutoFitColumns();
                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroMessageBox.Show(this,
                        $"✅ Inventario exportado correctamente a Excel.\n\n" +
                        $"📊 {totalRegistros} OPs exportadas\n" +
                        $"📦 {sumatoriaCajones} cajones\n" +
                        $"⚖️ {sumatoriaKilos:N2} kg totales",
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

        private void grid_Inventario_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Validar que se haya hecho clic en una fila válida
            if (e.RowIndex < 0) return;

            DataGridViewRow row = grid_Inventario.Rows[e.RowIndex];

            // Verificar que no sea la fila de total
            string op = row.Cells["OP"].Value?.ToString();
            if (string.IsNullOrEmpty(op) || op.Contains("TOTAL"))
            {
                MetroMessageBox.Show(this, "Seleccione una OP válida para ver los detalles.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Abrir el formulario de detalles
            DetalleOPForm frmDetalle = new DetalleOPForm(connectionString, op, nom_empledo);
            frmDetalle.TopMost = true;  // <-- Forzar al frente
            frmDetalle.Show();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            CatClientesForm catClientesForm = new CatClientesForm(ID_usuario_var, nom_empledo, connectionString);
            catClientesForm.Show();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {


            // Abrir el formulario
            var form = new CatProductoresForm(
                ID_usuario_var,
                nom_empledo,
                connectionString
            );
            form.Show();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            var form = new CatVariedadesForm(
                ID_usuario_var,
                nom_empledo,
                connectionString
            );
            form.Show();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            var form = new CatMotivosSalidaForm(
                ID_usuario_var,
                nom_empledo,
                connectionString
            );
            form.Show();
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            var formProcedencia = new CatProcedenciasForm(
                ID_usuario_var,
                nom_empledo,
                connectionString
            );
            formProcedencia.Show();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            var formChoferes = new CatChoferesForm(
                ID_usuario_var,
                nom_empledo,
                connectionString
            );
            formChoferes.Show();
        }

        private void btn_Admin_MP_Click(object sender, EventArgs e)
        {
            var formmateriaprima = new MateriaPrimaEntradaForm(
                ID_usuario_var,
                nom_empledo,
                connectionString
            );
            formmateriaprima.Show();
        }

        /// <summary>
        /// Filtrar los datos según los criterios seleccionados
        /// </summary>
        private void btnFiltrar_MP_Click(object sender, EventArgs e)
        {
            try
            {
                string filtroTexto = txtBuscar_MP.Text.Trim().ToLower();
                bool filtrarPorFecha = check_rango_fechas_mp.CheckState == CheckState.Checked;

                if (string.IsNullOrEmpty(filtroTexto) && !filtrarPorFecha)
                {
                    MetroMessageBox.Show(this,
                        "No hay filtros aplicados.\n\n" +
                        "Escriba un texto para buscar o active el filtro por fechas.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // ✅ OBTENER EL DataTable ORIGINAL (sin filtrar)
                DataTable dtOriginal = (DataTable)gridEntradas.DataSource;
                if (dtOriginal == null)
                {
                    MetroMessageBox.Show(this,
                        "No hay datos para filtrar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // ✅ CREAR UN DataView PARA FILTRAR
                DataView dv = dtOriginal.DefaultView;
                List<string> filtros = new List<string>();

                // ✅ FILTRO POR FECHA
                if (filtrarPorFecha)
                {
                    DateTime fechaInicio = dt_inicio_MP.Value.Date;
                    DateTime fechaFin = dt_final_MP.Value.Date;

                    if (fechaInicio > fechaFin)
                    {
                        MetroMessageBox.Show(this,
                            "❌ La fecha de inicio no puede ser mayor a la fecha final.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // ✅ FILTRO POR FECHA EN EL DATAVIEW
                    filtros.Add($"fecha_entrada >= #{fechaInicio:yyyy-MM-dd}# AND fecha_entrada <= #{fechaFin:yyyy-MM-dd}#");
                }

                // ✅ FILTRO POR TEXTO EN TODAS LAS COLUMNAS
                if (!string.IsNullOrEmpty(filtroTexto))
                {
                    List<string> condicionesTexto = new List<string>();

                    // ✅ Columnas de texto
                    string[] columnasTexto = {
                "productor", "lote", "procedencia", "chofer", "logo",
                "variedad", "ubicacion", "trailer", "sugerencia_produccion",
                "observaciones", "tamanio", "etiqueta", "semaforo"
            };

                    foreach (string col in columnasTexto)
                    {
                        if (dtOriginal.Columns.Contains(col))
                        {
                            condicionesTexto.Add($"{col} LIKE '%{filtroTexto}%'");
                        }
                    }

                    // ✅ Columnas numéricas (convertir a string para buscar)
                    string[] columnasNumericas = {
                "entrada_cajones", "apuro", "restante", "entregas",
                "peso_neto", "peso_bruto", "peso_tara", "peso_promedio"
            };

                    foreach (string col in columnasNumericas)
                    {
                        if (dtOriginal.Columns.Contains(col))
                        {
                            condicionesTexto.Add($"CONVERT({col}, 'System.String') LIKE '%{filtroTexto}%'");
                        }
                    }

                    // ✅ Columna Tiempo Anaquel (texto)
                    if (dtOriginal.Columns.Contains("tiempo_anaquel"))
                    {
                        condicionesTexto.Add($"tiempo_anaquel LIKE '%{filtroTexto}%'");
                    }

                    // ✅ Columna Tiempo Anaquel (número de días)
                    if (dtOriginal.Columns.Contains("dias_anaquel"))
                    {
                        if (int.TryParse(filtroTexto, out int numero))
                        {
                            condicionesTexto.Add($"dias_anaquel = {numero}");
                        }
                    }

                    // ✅ Agregar al filtro principal
                    if (condicionesTexto.Count > 0)
                    {
                        filtros.Add("(" + string.Join(" OR ", condicionesTexto) + ")");
                    }
                }

                // ✅ APLICAR FILTRO
                if (filtros.Count > 0)
                {
                    dv.RowFilter = string.Join(" AND ", filtros);
                }

                // ✅ MOSTRAR RESULTADOS
                if (dv.Count > 0)
                {
                    gridEntradas.DataSource = dv;
                    lblTotalRegistros.Text = $"Total: {dv.Count} registros (Filtrado)";

                    // ✅ Configurar columnas (si es necesario)
                    ConfigurarColumnasGrid();
                    gridEntradas.Columns[0].Visible = false;
                }
                else
                {
                    gridEntradas.DataSource = null;
                    MetroMessageBox.Show(this,
                        "❌ No se encontraron registros con los filtros aplicados.\n\n" +
                        "Intente con otros criterios de búsqueda.",
                        "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblTotalRegistros.Text = "Total: 0 registros (Sin resultados)";
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al filtrar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Limpiar todos los filtros y recargar todos los datos
        /// </summary>
        private void btnLimpiarFiltros_MP_Click(object sender, EventArgs e)
        {
            // ✅ LIMPIAR CONTROLES
            txtBuscar_MP.Clear();
            check_rango_fechas_mp.CheckState = CheckState.Unchecked;
            dt_inicio_MP.Enabled = false;
            dt_final_MP.Enabled = false;
            dt_inicio_MP.Value = DateTime.Now.AddDays(-30);
            dt_final_MP.Value = DateTime.Now;

            // ✅ RECARGAR TODOS LOS DATOS
            CargarEntradas_MP();
        }

        private void btnExportarExcel_MP_Click(object sender, EventArgs e)
        {
            if (gridEntradas.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay datos para exportar.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = "Exportar Entradas de Materia Prima";
                saveFileDialog.FileName = $"MateriaPrima_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("MateriaPrimaEntrada");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("MateriaPrima");

                        // Título
                        worksheet.Cells["A1"].Value = "📦 ENTRADAS DE MATERIA PRIMA";
                        worksheet.Cells["A1:Q1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 18;
                        worksheet.Cells["A1"].Style.Font.Bold = true;
                        worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                        worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Row(1).Height = 35;

                        // Subtítulo
                        string filtros = "Todos los registros";
                        if (!string.IsNullOrWhiteSpace(txtBuscar_MP.Text))
                            filtros = $"Búsqueda: {txtBuscar_MP.Text}";

                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Filtros aplicados: {filtros}";
                        worksheet.Cells["A2:Q2"].Merge = true;
                        worksheet.Cells["A2"].Style.Font.Size = 10;
                        worksheet.Cells["A2"].Style.Font.Italic = true;
                        worksheet.Row(2).Height = 20;

                        // ================================================================
                        // ENCABEZADOS
                        // ================================================================
                        int rowHeader = 4;
                        string[] headers = {
                    "Fecha",
                    "Tiempo Anaquel (Días)",  // ✅ NUEVO ENCABEZADO
                    "Lote", "Productor", "Variedad", "Logo",
                    "Tráiler", "Cajones", "Entregas", "Restante",
                    "Peso Bruto", "Tara", "Peso Neto", "Promedio",
                    "Tamaño", "Apuro", "Etiqueta", "Semáforo",
                    "Sugerencia", "Ubicación"
                };

                        string[] columnNames = {
                    "fecha_entrada",
                    "dias_anaquel",  // ✅ AHORA USA LA COLUMNA DE ENTEROS
                    "lote", "productor", "variedad", "logo",
                    "trailer", "entrada_cajones", "entregas", "restante",
                    "peso_bruto", "peso_tara", "peso_neto", "peso_promedio",
                    "tamanio", "apuro", "etiqueta", "semaforo",
                    "sugerencia_produccion", "ubicacion"
                };

                        // ✅ Definir qué columnas son numéricas
                        bool[] numericColumns = {
                    false, // fecha_entrada
                    true,  // dias_anaquel (✅ AHORA ES NUMÉRICO)
                    false, // lote
                    false, // productor
                    false, // variedad
                    false, // logo
                    true,  // trailer
                    true,  // entrada_cajones
                    true,  // entregas
                    true,  // restante
                    true,  // peso_bruto
                    true,  // peso_tara
                    true,  // peso_neto
                    true,  // peso_promedio
                    false, // tamanio
                    true,  // apuro
                    false, // etiqueta
                    false, // semaforo
                    false, // sugerencia_produccion
                    false  // ubicacion
                };

                        // Configurar encabezados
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

                        // ================================================================
                        // DATOS
                        // ================================================================
                        int rowData = rowHeader + 1;
                        int totalRegistros = 0;
                        int totalCajones = 0;
                        int totalEntregas = 0;
                        decimal totalKilos = 0;

                        DataTable dt = (DataTable)gridEntradas.DataSource;

                        foreach (DataRow row in dt.Rows)
                        {
                            for (int i = 0; i < columnNames.Length; i++)
                            {
                                var cell = worksheet.Cells[rowData, i + 1];
                                object value = row[columnNames[i]];

                                // ✅ COLUMNA FECHA - Formato de fecha sin hora
                                if (columnNames[i] == "fecha_entrada")
                                {
                                    if (value != DBNull.Value && value != null)
                                    {
                                        if (DateTime.TryParse(value.ToString(), out DateTime fecha))
                                        {
                                            cell.Value = fecha;
                                            cell.Style.Numberformat.Format = "dd/MM/yyyy";
                                        }
                                        else
                                        {
                                            cell.Value = value.ToString();
                                        }
                                    }
                                }
                                // ✅ COLUMNA TIEMPO ANAQUEL - SOLO NÚMERO (dias_anaquel)
                                else if (columnNames[i] == "dias_anaquel")
                                {
                                    if (value != DBNull.Value && value != null)
                                    {
                                        // ✅ OBTENER SOLO EL NÚMERO DE DÍAS
                                        int dias = Convert.ToInt32(value);
                                        cell.Value = dias;  // ✅ SOLO EL NÚMERO
                                        cell.Style.Numberformat.Format = "0";  // ✅ SIN DECIMALES

                                        // ✅ APLICAR COLOR SEGÚN DIAS
                                        if (dias <= 20)
                                        {
                                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                            cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(200, 255, 200));
                                            cell.Style.Font.Color.SetColor(Color.DarkGreen);
                                            cell.Style.Font.Bold = true;
                                        }
                                        else if (dias <= 30)
                                        {
                                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                            cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 200));
                                            cell.Style.Font.Color.SetColor(Color.FromArgb(184, 134, 11));
                                            cell.Style.Font.Bold = true;
                                        }
                                        else
                                        {
                                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                            cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 200, 200));
                                            cell.Style.Font.Color.SetColor(Color.DarkRed);
                                            cell.Style.Font.Bold = true;
                                        }
                                        cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                    }
                                }
                                // ✅ COLUMNAS NUMÉRICAS
                                else if (numericColumns[i] && value != DBNull.Value && !string.IsNullOrEmpty(value?.ToString()))
                                {
                                    if (decimal.TryParse(value.ToString(), out decimal numero))
                                    {
                                        cell.Value = numero;
                                        cell.Style.Numberformat.Format = "#,##0.00";
                                    }
                                    else
                                    {
                                        cell.Value = value?.ToString() ?? "";
                                    }
                                }
                                // ✅ OTRAS COLUMNAS DE TEXTO
                                else
                                {
                                    cell.Value = value?.ToString() ?? "";
                                }

                                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                cell.Style.HorizontalAlignment = (i >= 6 && i <= 15) ? ExcelHorizontalAlignment.Center : ExcelHorizontalAlignment.Left;
                            }

                            totalRegistros++;
                            totalCajones += Convert.ToInt32(row["entrada_cajones"]);
                            totalEntregas += Convert.ToInt32(row["entregas"]);
                            totalKilos += Convert.ToDecimal(row["peso_neto"]);
                            rowData++;
                        }

                        // ✅ Configurar formato de números para las columnas numéricas
                        for (int i = 0; i < numericColumns.Length; i++)
                        {
                            if (numericColumns[i])
                            {
                                string columna = GetExcelColumnName(i + 1);
                                worksheet.Cells[$"{columna}{rowHeader + 1}:{columna}{rowData - 1}"]
                                    .Style.Numberformat.Format = "#,##0.00";
                            }
                        }

                        // ================================================================
                        // RESUMEN
                        // ================================================================
                        int rowFooter = rowData + 2;
                        worksheet.Cells[$"A{rowFooter}"].Value = "📊 RESUMEN";
                        worksheet.Cells[$"A{rowFooter}:R{rowFooter}"].Merge = true;
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Size = 12;

                        rowFooter++;
                        worksheet.Cells[$"A{rowFooter}"].Value = $"Total registros: {totalRegistros}";
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"C{rowFooter}"].Value = $"Total cajones: {totalCajones}";
                        worksheet.Cells[$"C{rowFooter}"].Style.Font.Bold = true;
                        worksheet.Cells[$"C{rowFooter}"].Style.Numberformat.Format = "#,##0";

                        worksheet.Cells[$"E{rowFooter}"].Value = $"Total entregas: {totalEntregas}";
                        worksheet.Cells[$"E{rowFooter}"].Style.Font.Bold = true;
                        worksheet.Cells[$"E{rowFooter}"].Style.Numberformat.Format = "#,##0";

                        worksheet.Cells[$"G{rowFooter}"].Value = $"Total kilos: {totalKilos:N2}";
                        worksheet.Cells[$"G{rowFooter}"].Style.Font.Bold = true;
                        worksheet.Cells[$"G{rowFooter}"].Style.Numberformat.Format = "#,##0.00";

                        worksheet.Cells[$"I{rowFooter}"].Value = $"Generado por: {nom_empledo}";
                        worksheet.Cells[$"I{rowFooter}"].Style.Font.Bold = true;

                        // ✅ Ajustar ancho de columnas
                        worksheet.Cells.AutoFitColumns();

                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroMessageBox.Show(this, "✅ Entradas exportadas correctamente a Excel.",
                        "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Convierte un número de columna (1-based) a nombre de columna de Excel (A, B, C, ..., Z, AA, AB, ...)
        /// </summary>
        private string GetExcelColumnName(int columnNumber)
        {
            string columnName = "";
            while (columnNumber > 0)
            {
                int modulo = (columnNumber - 1) % 26;
                columnName = Convert.ToChar('A' + modulo) + columnName;
                columnNumber = (columnNumber - modulo) / 26;
            }
            return columnName;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            //_scaler?.AplicarEscala();
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BringToFront();
        }

        private void btn_Conv_Adm_Click(object sender, EventArgs e)
        {
            var formInventarioCajones = new InventarioCajonesForm(
                ID_usuario_var,
                nom_empledo,
                connectionString
            );
            formInventarioCajones.Show();
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            var CajonesVaciosPicolargoForm = new CajonesVaciosPicolargoForm(
                ID_usuario_var,
                nom_empledo,
                connectionString,
                conexionstring_emp
            );
            CajonesVaciosPicolargoForm.Show();
        }

        private void gridEntradas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // ✅ SOLO APLICAR A LA COLUMNA "tiempo_anaquel"
            if (e.ColumnIndex >= 0 && e.RowIndex >= 0 &&
                gridEntradas.Columns[e.ColumnIndex].Name == "tiempo_anaquel")
            {
                if (e.Value != null && e.Value != DBNull.Value)
                {
                    string tiempoStr = e.Value.ToString();

                    // Extraer el número del string "X días"
                    string numeroStr = System.Text.RegularExpressions.Regex.Match(tiempoStr, @"\d+").Value;

                    if (!string.IsNullOrEmpty(numeroStr) && int.TryParse(numeroStr, out int dias))
                    {
                        // ✅ COLORES SOLO PARA ESTA CELDA
                        if (dias <= 20)
                        {
                            e.CellStyle.BackColor = Color.FromArgb(200, 255, 200);
                            e.CellStyle.ForeColor = Color.DarkGreen;
                            e.CellStyle.Font = new Font(gridEntradas.Font, FontStyle.Bold);
                        }
                        else if (dias <= 30)
                        {
                            e.CellStyle.BackColor = Color.FromArgb(255, 255, 200);
                            e.CellStyle.ForeColor = Color.FromArgb(184, 134, 11);
                            e.CellStyle.Font = new Font(gridEntradas.Font, FontStyle.Bold);
                        }
                        else
                        {
                            e.CellStyle.BackColor = Color.FromArgb(255, 200, 200);
                            e.CellStyle.ForeColor = Color.DarkRed;
                            e.CellStyle.Font = new Font(gridEntradas.Font, FontStyle.Bold);
                        }

                        // ✅ ALINEACIÓN CENTRADA
                        e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }
            }
        }

        private void gridEntradas_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.RowIndex < 0) return;

            // Solo para la columna "tiempo_anaquel"
            if (gridEntradas.Columns[e.ColumnIndex].Name == "tiempo_anaquel")
            {
                if (e.Value != null && e.Value != DBNull.Value)
                {
                    string tiempoStr = e.Value.ToString();
                    string numeroStr = System.Text.RegularExpressions.Regex.Match(tiempoStr, @"\d+").Value;
                }
            }
        }

        private void txtBuscar_MP_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnFiltrar_MP.PerformClick();
                e.Handled = true;
            }
        }

        private void check_rango_fechas_mp_CheckedChanged(object sender, EventArgs e)
        {
            bool habilitar = check_rango_fechas_mp.CheckState == CheckState.Checked;
            dt_inicio_MP.Enabled = habilitar;
            dt_final_MP.Enabled = habilitar;

            if (habilitar)
            {
                // Establecer fechas por defecto si no tienen valor
                if (dt_inicio_MP.Value == DateTime.MinValue)
                    dt_inicio_MP.Value = DateTime.Now.AddDays(-30);
                if (dt_final_MP.Value == DateTime.MinValue)
                    dt_final_MP.Value = DateTime.Now;

                dt_inicio_MP.Focus();
            }
        }

        /// <summary>
        /// Exporta a Excel el grid correspondiente según la pestaña seleccionada en tap_cajones
        /// </summary>
        private void btn_canojes_exp_excel_Click(object sender, EventArgs e)
        {
            try
            {
                // ✅ Determinar qué pestaña está seleccionada
                int selectedIndex = tap_cajones.SelectedIndex;

                // ✅ Si es la pestaña de Tipo Almacenamiento
                if (selectedIndex == 2) // Ajusta el índice según tu TabControl
                {
                    if (grid_storage_type.Rows.Count == 0 ||
                        (grid_storage_type.Rows.Count == 1 &&
                         grid_storage_type.Rows[0].Cells["Productor"].Value?.ToString()?.Contains("No hay datos") == true))
                    {
                        MetroMessageBox.Show(this, "No hay datos en 'Tipo Almacenamiento' para exportar.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    ExportarGridAExcel(grid_storage_type, "Tipo_Almacenamiento", "Cajones por Tipo de Almacenamiento");
                    return;
                }

                // ✅ Si es la pestaña de Adeudos Productores
                if (selectedIndex == 0)
                {
                    if (Grid_resumen_cajones.Rows.Count == 0 ||
                        (Grid_resumen_cajones.Rows.Count == 1 &&
                         Grid_resumen_cajones.Rows[0].Cells["Productor"].Value?.ToString()?.Contains("Sin movimientos") == true))
                    {
                        MetroMessageBox.Show(this, "No hay datos en 'Adeudos Productores' para exportar.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    ExportarGridAExcel(Grid_resumen_cajones, "Adeudos_Productores", "Adeudos Productores");
                }
                // ✅ Si es la pestaña de Cajones vacios y/o Llenos
                else if (selectedIndex == 1)
                {
                    if (Grid_vacios_llenos.Rows.Count == 0 ||
                        (Grid_vacios_llenos.Rows.Count == 1 &&
                         Grid_vacios_llenos.Rows[0].Cells["Productor"].Value?.ToString()?.Contains("Sin movimientos") == true))
                    {
                        MetroMessageBox.Show(this, "No hay datos en 'Cajones vacios y/o Llenos' para exportar.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    ExportarGridAExcel(Grid_vacios_llenos, "Movimientos_Cajones", "Movimientos de Cajones");
                }
                else
                {
                    MetroMessageBox.Show(this, "Seleccione una pestaña válida para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Exporta un DataGridView a Excel (Versión mejorada)
        /// </summary>
        private void ExportarGridAExcel(DataGridView grid, string nombreArchivo, string titulo)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = $"Exportar {titulo}";
                saveFileDialog.FileName = $"{nombreArchivo}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                ExcelPackage.License.SetNonCommercialPersonal("AlmacenExport");

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Reporte");

                    // ========== TÍTULO ==========
                    worksheet.Cells["A1"].Value = $"📊 {titulo}";
                    worksheet.Cells["A1:F1"].Merge = true;
                    worksheet.Cells["A1"].Style.Font.Size = 16;
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                    worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Row(1).Height = 35;

                    // ========== SUBTÍTULO ==========
                    string periodo = tap_cajones.SelectedIndex == 0 ? "Resumen de Adeudos y Préstamos" : "Resumen de Movimientos de Cajones";
                    worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | {periodo}";
                    worksheet.Cells["A2:F2"].Merge = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.Font.Italic = true;
                    worksheet.Row(2).Height = 20;

                    // ========== OBTENER COLUMNAS VISIBLES ==========
                    var columnasVisibles = new List<DataGridViewColumn>();
                    foreach (DataGridViewColumn col in grid.Columns)
                    {
                        if (col.Visible)
                            columnasVisibles.Add(col);
                    }

                    if (columnasVisibles.Count == 0)
                    {
                        MetroMessageBox.Show(this, "No hay columnas visibles para exportar.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // ========== ENCABEZADOS ==========
                    int rowHeader = 4;
                    for (int i = 0; i < columnasVisibles.Count; i++)
                    {
                        var cell = worksheet.Cells[rowHeader, i + 1];
                        cell.Value = columnasVisibles[i].HeaderText;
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
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (row.IsNewRow) continue;

                        for (int i = 0; i < columnasVisibles.Count; i++)
                        {
                            var cell = worksheet.Cells[rowData, i + 1];
                            object valor = row.Cells[columnasVisibles[i].Index].Value;

                            if (valor == null || valor == DBNull.Value)
                            {
                                cell.Value = "";
                            }
                            else
                            {
                                // ✅ Verificar si es numérico para aplicar formato
                                if (valor is int)
                                {
                                    cell.Value = Convert.ToInt32(valor);
                                    cell.Style.Numberformat.Format = "#,##0";
                                }
                                else if (valor is decimal || valor is double)
                                {
                                    cell.Value = Convert.ToDouble(valor);
                                    cell.Style.Numberformat.Format = "#,##0";
                                }
                                else if (valor is DateTime fecha)
                                {
                                    cell.Value = fecha;
                                    cell.Style.Numberformat.Format = "dd/MM/yyyy";
                                }
                                else
                                {
                                    cell.Value = valor.ToString();
                                }
                            }

                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            // ✅ Alineación
                            if (i == 0)
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                            else
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        }
                        rowData++;
                    }

                    // ========== AUTO AJUSTAR COLUMNAS ==========
                    worksheet.Cells.AutoFitColumns();

                    // ========== GUARDAR ==========
                    package.SaveAs(new FileInfo(saveFileDialog.FileName));
                }

                MetroMessageBox.Show(this, $"✅ {titulo} exportado correctamente a Excel.",
                    "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
