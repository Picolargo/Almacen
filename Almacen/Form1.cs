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
using Newtonsoft.Json;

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
        private DataTable dtCalidad;
        private DataTable dtAdeudosIndustrialBase;
        private readonly MaterialSkinManager materialSkinManager;

        // Variables para Calidad
        private int currentIdEntradaCalidad = -1;
        private int currentIdCalidad = -1;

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

            no_empledo = var_no_empledo;
            nom_empledo = var_nom_empledo;
            ID_usuario_var = ID_usuario;
            nivel_var = nivel;
            connectionString = conexionstring_var;
            conexionstring_emp = conexionstring_empleados;
            dbHelper = new DatabaseHelper(connectionString);


            if (nivel_var == "Administrador" || nivel_var == "Super Administrador" || nivel_var == "MP")
            {
                ConfigurarEstilos_MP();
                CargarEntradas_MP();
                ConfigurarTemaPersonalizadoAvanzado();
                CargarResumenMovimientosCajones();
                CargarAdeudosIndustrial();
            }
            else if (nivel_var == "Calidad")
            {
                // ✅ Configurar Calidad
                ConfigurarGridCalidad();
                CargarDatosCalidad();
                menuStrip1.Visible = false;
            }


        }

        #region ===== MÉTODOS EXISTENTES =====

        // ===== MOSTRAR TOTALES DEL REPORTE STORAGE TYPE =====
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
                grid_storage_type.Columns["total_cajones"].DefaultCellStyle.Font = new Font(grid_storage_type.Font, FontStyle.Bold);
                grid_storage_type.Columns["total_cajones"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                grid_storage_type.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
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
                // ================================================================
                // ✅ MISMA FUENTE QUE ExportarCamarasEstibado()
                //    v_entradas_disponibles ya calcula el saldo real (entrada - salida)
                //    de los cajones LLENOS con saldo > 0.
                //    Agrupamos por productor + tipo_almacenamiento para el resumen.
                // ================================================================
                string query = @"
            SELECT
                ve.productor,
                COALESCE(NULLIF(TRIM(ve.tipo_almacenamiento), ''), 'SIN ESPECIFICAR') AS tipo_almacenamiento,
                SUM(ve.saldo_disponible)::integer AS total_cajones
            FROM v_entradas_disponibles ve
            WHERE ve.saldo_disponible > 0
            GROUP BY
                ve.productor,
                COALESCE(NULLIF(TRIM(ve.tipo_almacenamiento), ''), 'SIN ESPECIFICAR')
            HAVING SUM(ve.saldo_disponible) > 0
            ORDER BY ve.productor ASC, tipo_almacenamiento ASC";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    grid_storage_type.DataSource = dt;
                    ConfigurarColumnasStorageType();
                    MostrarTotalesStorageType(dt);
                }
                else
                {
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
                MessageBox.Show($"Error al cargar resumen: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== CARGAR RESUMEN MOVIMIENTOS CAJONES =====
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
                        SUM(CASE WHEN ic.tipo_movimiento = 'ENTRADA' AND ic.tipo_carga = 'LLENOS' THEN ic.entrada ELSE 0 END) > 0
                        OR SUM(CASE WHEN ic.tipo_movimiento = 'ENTRADA' AND ic.tipo_carga = 'VACIOS' THEN ic.entrada ELSE 0 END) > 0
                        OR SUM(CASE WHEN ic.tipo_movimiento = 'SALIDA' AND ic.tipo_carga = 'LLENOS' THEN ic.salida ELSE 0 END) > 0
                        OR SUM(CASE WHEN ic.tipo_movimiento = 'SALIDA' AND ic.tipo_carga = 'VACIOS' THEN ic.salida ELSE 0 END) > 0
                    ORDER BY p.nombre";

                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                DataTable dt = dbHelper.ExecuteSelectQuery(query);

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
                    DataRow emptyRow = dtResumen.NewRow();
                    emptyRow["Productor"] = "📭 Sin movimientos de cajones";
                    emptyRow["Entradas LLENOS"] = 0;
                    emptyRow["Entradas VACIOS"] = 0;
                    emptyRow["Salidas LLENOS"] = 0;
                    emptyRow["Salidas VACIOS"] = 0;
                    dtResumen.Rows.Add(emptyRow);
                }

                Grid_vacios_llenos.DataSource = dtResumen;
                ConfigurarGridMovimientosCajones();
                Grid_vacios_llenos.ClearSelection();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar resumen de movimientos de cajones: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarGridMovimientosCajones()
        {
            if (Grid_vacios_llenos.Columns.Contains("Productor"))
            {
                Grid_vacios_llenos.Columns["Productor"].HeaderText = "Productor";
                Grid_vacios_llenos.Columns["Productor"].DefaultCellStyle.Font = new Font(Grid_vacios_llenos.Font, FontStyle.Regular);
                Grid_vacios_llenos.Columns["Productor"].FillWeight = 30;
            }

            if (Grid_vacios_llenos.Columns.Contains("Entradas LLENOS"))
            {
                Grid_vacios_llenos.Columns["Entradas LLENOS"].HeaderText = "Entradas LLENOS";
                Grid_vacios_llenos.Columns["Entradas LLENOS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                Grid_vacios_llenos.Columns["Entradas LLENOS"].DefaultCellStyle.Format = "N0";
                Grid_vacios_llenos.Columns["Entradas LLENOS"].FillWeight = 17;
                Grid_vacios_llenos.Columns["Entradas LLENOS"].DefaultCellStyle.BackColor = Color.FromArgb(220, 240, 220);
            }

            if (Grid_vacios_llenos.Columns.Contains("Entradas VACIOS"))
            {
                Grid_vacios_llenos.Columns["Entradas VACIOS"].HeaderText = "Entradas VACIOS";
                Grid_vacios_llenos.Columns["Entradas VACIOS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                Grid_vacios_llenos.Columns["Entradas VACIOS"].DefaultCellStyle.Format = "N0";
                Grid_vacios_llenos.Columns["Entradas VACIOS"].FillWeight = 17;
                Grid_vacios_llenos.Columns["Entradas VACIOS"].DefaultCellStyle.BackColor = Color.FromArgb(220, 235, 255);
            }

            if (Grid_vacios_llenos.Columns.Contains("Salidas LLENOS"))
            {
                Grid_vacios_llenos.Columns["Salidas LLENOS"].HeaderText = "Salidas LLENOS";
                Grid_vacios_llenos.Columns["Salidas LLENOS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                Grid_vacios_llenos.Columns["Salidas LLENOS"].DefaultCellStyle.Format = "N0";
                Grid_vacios_llenos.Columns["Salidas LLENOS"].FillWeight = 17;
                Grid_vacios_llenos.Columns["Salidas LLENOS"].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 220);
            }

            if (Grid_vacios_llenos.Columns.Contains("Salidas VACIOS"))
            {
                Grid_vacios_llenos.Columns["Salidas VACIOS"].HeaderText = "Salidas VACIOS";
                Grid_vacios_llenos.Columns["Salidas VACIOS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                Grid_vacios_llenos.Columns["Salidas VACIOS"].DefaultCellStyle.Format = "N0";
                Grid_vacios_llenos.Columns["Salidas VACIOS"].FillWeight = 17;
                Grid_vacios_llenos.Columns["Salidas VACIOS"].DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 235);
            }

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

            Grid_vacios_llenos.ColumnHeadersHeight = 45;
            Grid_vacios_llenos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
        }

        private void ConfigurarTemaPersonalizadoAvanzado()
        {
            Color primaryColor = Color.FromArgb(0, 174, 219);
            Color primaryDarkColor = Color.FromArgb(0, 130, 170);
            Color primaryLightColor = Color.FromArgb(100, 210, 240);
            Color accentColor = Color.FromArgb(0, 200, 250);
            Color textColor = Color.White;
            Color backgroundColor = Color.FromArgb(240, 248, 255);

            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.LightBlue700,
                Primary.LightBlue900,
                Primary.LightBlue500,
                Accent.LightBlue200,
                TextShade.WHITE
            );

            this.BackColor = backgroundColor;
        }

        private void AplicarColoresPersonalizados(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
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

        // ===== CARGAR RESUMEN CAJONES =====
        // En Form1.cs, reemplaza el método CargarResumenCajones con este:
        public void CargarResumenCajones()
        {
            try
            {
                // ✅ PASO 1: Recalcular PRIMERO (antes de cualquier consulta)
                string resultadoRecalc = dbHelper.RecalcularInventarioSaldos();
                System.Diagnostics.Debug.WriteLine($"Recálculo: {resultadoRecalc}");

                // ✅ PASO 2: Consultar los saldos ya calculados
                //    Sumamos por productor (porque puede haber varios logos)
                //    ⚠️ La lista de productores sale de los DISTINCT de
                //    inventario_cajones (la misma tabla que llena
                //    gridMovimientos en InventarioCajonesForm), NO de
                //    inventario_saldos ni filtrada por p.activo: así aparece
                //    TODO productor con movimientos, aunque su saldo neto
                //    sea 0 en ambas columnas (ej. GONZALO RIVAS 150-150,
                //    JOEL ANTILLON -30+30, LUCIA MARQUEZ 15+13-28) y aunque
                //    este desactivado en el catalogo o aun no tenga fila en
                //    inventario_saldos. Antes lo ocultaban el HAVING por
                //    productor de esta query y el HAVING por (productor,logo)
                //    de recalcular_inventario_saldos().
                // ⭐ Desglose fusionado de Grid_vacios_llenos: entradas/salidas
                //    por tipo de carga desde inventario_cajones, para que el
                //    usuario compare salidas vs entradas y valide el saldo.
                //    Las fórmulas de Cajones Picolargo/Ajenos NO cambian.
                string query = @"
            WITH productores_mov AS (
                SELECT DISTINCT id_productor
                FROM inventario_cajones
                WHERE id_productor IS NOT NULL
            ),
            desglose AS (
                SELECT
                    ic.id_productor,
                    SUM(CASE WHEN ic.tipo_movimiento = 'ENTRADA' AND ic.tipo_carga = 'LLENOS' THEN ic.entrada ELSE 0 END) AS entradas_llenos,
                    SUM(CASE WHEN ic.tipo_movimiento = 'ENTRADA' AND ic.tipo_carga = 'VACIOS' THEN ic.entrada ELSE 0 END) AS entradas_vacios,
                    SUM(CASE WHEN ic.tipo_movimiento = 'SALIDA'  AND ic.tipo_carga = 'LLENOS' THEN ic.salida  ELSE 0 END) AS salidas_llenos,
                    SUM(CASE WHEN ic.tipo_movimiento = 'SALIDA'  AND ic.tipo_carga = 'VACIOS' THEN ic.salida  ELSE 0 END) AS salidas_vacios
                FROM inventario_cajones ic
                WHERE ic.tipo_carga IN ('LLENOS', 'VACIOS')
                GROUP BY ic.id_productor
            )
            SELECT
                COALESCE(NULLIF(TRIM(p.nombre), ''), 'SIN NOMBRE (id ' || mov.id_productor || ')') AS productor,
                COALESCE(SUM(s.cajones_prestados), 0)::integer AS cajones_picolargo,
                COALESCE(SUM(s.cajones_adeudo), 0)::integer AS cajones_ajenos,
                COALESCE(MAX(d.entradas_llenos), 0)::integer AS entradas_llenos,
                COALESCE(MAX(d.entradas_vacios), 0)::integer AS entradas_vacios,
                COALESCE(MAX(d.salidas_llenos), 0)::integer AS salidas_llenos,
                COALESCE(MAX(d.salidas_vacios), 0)::integer AS salidas_vacios
            FROM productores_mov mov
            LEFT JOIN cat_productores p ON p.id_productor = mov.id_productor
            LEFT JOIN inventario_saldos s ON s.id_productor = mov.id_productor
            LEFT JOIN desglose d ON d.id_productor = mov.id_productor
            GROUP BY mov.id_productor, p.nombre
            ORDER BY productor";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                DataTable dtResumen = new DataTable();
                dtResumen.Columns.Add("Productor", typeof(string));
                dtResumen.Columns.Add("Cajones Picolargo", typeof(int));
                dtResumen.Columns.Add("Cajones Ajenos", typeof(int));
                dtResumen.Columns.Add("Entradas LLENOS", typeof(int));
                dtResumen.Columns.Add("Entradas VACIOS", typeof(int));
                dtResumen.Columns.Add("Salidas LLENOS", typeof(int));
                dtResumen.Columns.Add("Salidas VACIOS", typeof(int));

                int totalPicolargo = 0;
                int totalAjenos = 0;
                int totalEntradasLlenos = 0;
                int totalEntradasVacios = 0;
                int totalSalidasLlenos = 0;
                int totalSalidasVacios = 0;

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        int cajonesPicolargo = row["cajones_picolargo"] != DBNull.Value
                            ? Convert.ToInt32(row["cajones_picolargo"]) : 0;
                        int cajonesAjenos = row["cajones_ajenos"] != DBNull.Value
                            ? Convert.ToInt32(row["cajones_ajenos"]) : 0;
                        int entradasLlenos = row["entradas_llenos"] != DBNull.Value
                            ? Convert.ToInt32(row["entradas_llenos"]) : 0;
                        int entradasVacios = row["entradas_vacios"] != DBNull.Value
                            ? Convert.ToInt32(row["entradas_vacios"]) : 0;
                        int salidasLlenos = row["salidas_llenos"] != DBNull.Value
                            ? Convert.ToInt32(row["salidas_llenos"]) : 0;
                        int salidasVacios = row["salidas_vacios"] != DBNull.Value
                            ? Convert.ToInt32(row["salidas_vacios"]) : 0;

                        DataRow newRow = dtResumen.NewRow();
                        newRow["Productor"] = row["productor"].ToString();
                        newRow["Cajones Picolargo"] = cajonesPicolargo;
                        newRow["Cajones Ajenos"] = cajonesAjenos;
                        newRow["Entradas LLENOS"] = entradasLlenos;
                        newRow["Entradas VACIOS"] = entradasVacios;
                        newRow["Salidas LLENOS"] = salidasLlenos;
                        newRow["Salidas VACIOS"] = salidasVacios;
                        dtResumen.Rows.Add(newRow);

                        totalPicolargo += cajonesPicolargo;
                        totalAjenos += cajonesAjenos;
                        totalEntradasLlenos += entradasLlenos;
                        totalEntradasVacios += entradasVacios;
                        totalSalidasLlenos += salidasLlenos;
                        totalSalidasVacios += salidasVacios;
                    }

                    DataRow totalRow = dtResumen.NewRow();
                    totalRow["Productor"] = "📊 TOTAL GENERAL";
                    totalRow["Cajones Picolargo"] = totalPicolargo;
                    totalRow["Cajones Ajenos"] = totalAjenos;
                    totalRow["Entradas LLENOS"] = totalEntradasLlenos;
                    totalRow["Entradas VACIOS"] = totalEntradasVacios;
                    totalRow["Salidas LLENOS"] = totalSalidasLlenos;
                    totalRow["Salidas VACIOS"] = totalSalidasVacios;
                    dtResumen.Rows.Add(totalRow);
                }
                else
                {
                    DataRow emptyRow = dtResumen.NewRow();
                    emptyRow["Productor"] = "📭 Sin movimientos de cajones";
                    emptyRow["Cajones Picolargo"] = 0;
                    emptyRow["Cajones Ajenos"] = 0;
                    emptyRow["Entradas LLENOS"] = 0;
                    emptyRow["Entradas VACIOS"] = 0;
                    emptyRow["Salidas LLENOS"] = 0;
                    emptyRow["Salidas VACIOS"] = 0;
                    dtResumen.Rows.Add(emptyRow);
                }

                Grid_resumen_cajones.DataSource = dtResumen;
                ConfigurarGridResumenCajones();
                Grid_resumen_cajones.ClearSelection();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar resumen de cajones: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // También actualiza el método de configuración del grid para los nuevos encabezados
        private void ConfigurarGridResumenCajones()
        {
            if (Grid_resumen_cajones.Columns.Contains("Productor"))
            {
                Grid_resumen_cajones.Columns["Productor"].HeaderText = "Productor";
                Grid_resumen_cajones.Columns["Productor"].DefaultCellStyle.Font = new Font(Grid_resumen_cajones.Font, FontStyle.Regular);
            }

            if (Grid_resumen_cajones.Columns.Contains("Cajones Picolargo"))
            {
                Grid_resumen_cajones.Columns["Cajones Picolargo"].HeaderText = "Cajones Picolargo (Nos Deben)";
                Grid_resumen_cajones.Columns["Cajones Picolargo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                Grid_resumen_cajones.Columns["Cajones Picolargo"].DefaultCellStyle.Format = "N0";
                Grid_resumen_cajones.Columns["Cajones Picolargo"].DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 240); // Rojo claro
            }

            if (Grid_resumen_cajones.Columns.Contains("Cajones Ajenos"))
            {
                Grid_resumen_cajones.Columns["Cajones Ajenos"].HeaderText = "Cajones Ajenos (Les Debemos)";
                Grid_resumen_cajones.Columns["Cajones Ajenos"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                Grid_resumen_cajones.Columns["Cajones Ajenos"].DefaultCellStyle.Format = "N0";
                Grid_resumen_cajones.Columns["Cajones Ajenos"].DefaultCellStyle.BackColor = Color.FromArgb(240, 255, 240); // Verde claro
            }

            // ⭐ Desglose (fusionado de Grid_vacios_llenos): mismos colores
            if (Grid_resumen_cajones.Columns.Contains("Entradas LLENOS"))
            {
                Grid_resumen_cajones.Columns["Entradas LLENOS"].HeaderText = "Entradas LLENOS";
                Grid_resumen_cajones.Columns["Entradas LLENOS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                Grid_resumen_cajones.Columns["Entradas LLENOS"].DefaultCellStyle.Format = "N0";
                Grid_resumen_cajones.Columns["Entradas LLENOS"].DefaultCellStyle.BackColor = Color.FromArgb(220, 240, 220);
            }

            if (Grid_resumen_cajones.Columns.Contains("Entradas VACIOS"))
            {
                Grid_resumen_cajones.Columns["Entradas VACIOS"].HeaderText = "Entradas VACIOS";
                Grid_resumen_cajones.Columns["Entradas VACIOS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                Grid_resumen_cajones.Columns["Entradas VACIOS"].DefaultCellStyle.Format = "N0";
                Grid_resumen_cajones.Columns["Entradas VACIOS"].DefaultCellStyle.BackColor = Color.FromArgb(220, 235, 255);
            }

            if (Grid_resumen_cajones.Columns.Contains("Salidas LLENOS"))
            {
                Grid_resumen_cajones.Columns["Salidas LLENOS"].HeaderText = "Salidas LLENOS";
                Grid_resumen_cajones.Columns["Salidas LLENOS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                Grid_resumen_cajones.Columns["Salidas LLENOS"].DefaultCellStyle.Format = "N0";
                Grid_resumen_cajones.Columns["Salidas LLENOS"].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 220);
            }

            if (Grid_resumen_cajones.Columns.Contains("Salidas VACIOS"))
            {
                Grid_resumen_cajones.Columns["Salidas VACIOS"].HeaderText = "Salidas VACIOS";
                Grid_resumen_cajones.Columns["Salidas VACIOS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                Grid_resumen_cajones.Columns["Salidas VACIOS"].DefaultCellStyle.Format = "N0";
                Grid_resumen_cajones.Columns["Salidas VACIOS"].DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 235);
            }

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

            Grid_resumen_cajones.ColumnHeadersHeight = 45;
            Grid_resumen_cajones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
        }

        // ===== CARGAR ENTRADAS MATERIA PRIMA =====
        public void CargarEntradas_MP()
        {
            try
            {
                string query = @"
                    SELECT 
                        m.id_entrada,
                        p.nombre AS productor,
                        m.lote,
                        m.restante,
                        m.semaforo,
                        m.sugerencia_produccion,
                        m.fecha_entrada
                    FROM v_resumen_entradas_completo m
                    INNER JOIN cat_productores p ON m.id_productor = p.id_productor
                    WHERE m.restante > 0
                    ORDER BY p.nombre, m.fecha_entrada DESC, m.id_entrada DESC";

                dtEntradas = dbHelper.ExecuteSelectQuery(query);

                if (dtEntradas != null && dtEntradas.Rows.Count > 0)
                {
                    gridEntradas.DataSource = dtEntradas;
                    ConfigurarColumnasGrid();

                    int totalRestante = 0;
                    foreach (DataRow row in dtEntradas.Rows)
                    {
                        totalRestante += Convert.ToInt32(row["restante"]);
                    }

                    lblTotalRegistros.Text = $"📊 Total cajones disponibles: {totalRestante:N0}";
                }
                else
                {
                    gridEntradas.DataSource = null;
                    lblTotalRegistros.Text = "📊 Total cajones disponibles: 0";

                    DataTable emptyDt = new DataTable();
                    emptyDt.Columns.Add("productor", typeof(string));
                    emptyDt.Columns.Add("lote", typeof(string));
                    emptyDt.Columns.Add("restante", typeof(int));
                    emptyDt.Columns.Add("semaforo", typeof(string));
                    emptyDt.Columns.Add("sugerencia_produccion", typeof(string));
                    emptyDt.Columns.Add("fecha_entrada", typeof(DateTime));

                    DataRow emptyRow = emptyDt.NewRow();
                    emptyRow["productor"] = "📭 Sin cajones disponibles";
                    emptyRow["lote"] = "";
                    emptyRow["restante"] = 0;
                    emptyRow["semaforo"] = "";
                    emptyRow["sugerencia_produccion"] = "";
                    emptyRow["fecha_entrada"] = DBNull.Value;
                    emptyDt.Rows.Add(emptyRow);

                    gridEntradas.DataSource = emptyDt;
                    ConfigurarColumnasGrid();
                }
                gridEntradas.Columns[0].Visible = false;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar entradas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasGrid()
        {
            gridEntradas.Columns.Clear();

            var columns = new (string name, string header, string property, int fillWeight, bool visible)[]
            {
                ("id_entrada", "ID", "id_entrada", 0, false),
                ("productor", "Productor", "productor", 25, true),
                ("lote", "Lote", "lote", 12, true),
                ("restante", "Cajones", "restante", 12, true),
                ("semaforo", "Semáforo", "semaforo", 18, true),
                ("sugerencia_produccion", "Recomendación de Uso", "sugerencia_produccion", 18, true),
                ("fecha_entrada", "Fecha Entrada", "fecha_entrada", 15, true)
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

            if (gridEntradas.Columns.Contains("restante"))
            {
                gridEntradas.Columns["restante"].DefaultCellStyle.Format = "N0";
                gridEntradas.Columns["restante"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridEntradas.Columns["restante"].DefaultCellStyle.Font = new Font(gridEntradas.Font, FontStyle.Bold);
            }

            if (gridEntradas.Columns.Contains("semaforo"))
            {
                gridEntradas.Columns["semaforo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (gridEntradas.Columns.Contains("sugerencia_produccion"))
            {
                gridEntradas.Columns["sugerencia_produccion"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            if (gridEntradas.Columns.Contains("lote"))
            {
                gridEntradas.Columns["lote"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (gridEntradas.Columns.Contains("fecha_entrada"))
            {
                gridEntradas.Columns["fecha_entrada"].DefaultCellStyle.Format = "dd/MM/yyyy";
                gridEntradas.Columns["fecha_entrada"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            gridEntradas.ColumnHeadersHeight = 45;
            gridEntradas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
        }

        // ===== EVENTOS DE Form1 =====

        private void Form1_Load(object sender, EventArgs e)
        {
            if (nivel_var == "Administrador" || nivel_var == "Super Administrador" || nivel_var == "MP")
            {
                CargarResumenCajones();
                CargarResumenStorageType();
                CargarAdeudosIndustrial();
                gridEntradas.ClearSelection();
                tab_principal.TabPages.RemoveAt(2);
                dbHelper.RecalcularInventarioSaldos();
            }
            else if (nivel_var == "Calidad")
            {
                tab_principal.TabPages.RemoveAt(1);
                menuStrip1.Visible = false;
            }

            // La pestaña de Calidad se muestra automáticamente
            tab_principal.TabPages.RemoveAt(0);
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BringToFront();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            //_scaler?.AplicarEscala();
        }

        // ===== EVENTOS DEL MENÚ =====

        private void inventarioToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CargaInventariosform inventariosform2 = new CargaInventariosform(this, ID_usuario_var, nom_empledo, connectionString);
            inventariosform2.Show();
        }

        private void categoriaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            categorias_form categoriasForm = new categorias_form(connectionString);
            categoriasForm.Show();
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

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            CatClientesForm catClientesForm = new CatClientesForm(ID_usuario_var, nom_empledo, connectionString);
            catClientesForm.Show();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            var form = new CatProductoresForm(ID_usuario_var, nom_empledo, connectionString);
            form.Show();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            var form = new CatVariedadesForm(ID_usuario_var, nom_empledo, connectionString);
            form.Show();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            var form = new CatMotivosSalidaForm(ID_usuario_var, nom_empledo, connectionString);
            form.Show();
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            var formProcedencia = new CatProcedenciasForm(ID_usuario_var, nom_empledo, connectionString);
            formProcedencia.Show();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            var formChoferes = new CatChoferesForm(ID_usuario_var, nom_empledo, connectionString);
            formChoferes.Show();
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            var CajonesVaciosPicolargoForm = new CajonesVaciosPicolargoForm(ID_usuario_var, nom_empledo, connectionString, conexionstring_emp);
            CajonesVaciosPicolargoForm.Show();
        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            var form = new CatAreasForm(ID_usuario_var, nom_empledo, connectionString);
            form.Show();
        }

        // ===== EVENTOS DE MATERIA PRIMA =====

        private void btn_Admin_MP_Click(object sender, EventArgs e)
        {
            var formmateriaprima = new MateriaPrimaEntradaForm(ID_usuario_var, nom_empledo, connectionString);
            formmateriaprima.Show(this);  // ✅ 'this' = Form1 → se asigna como Owner
        }

        private void btnFiltrar_MP_Click(object sender, EventArgs e)
        {
            try
            {
                string filtroTexto = txtBuscar_MP.Text.Trim();
                bool filtrarPorFecha = check_rango_fechas_mp.CheckState == CheckState.Checked;

                string query = @"
                    SELECT 
                        m.id_entrada,
                        p.nombre AS productor,
                        m.lote,
                        m.restante,
                        m.semaforo,
                        m.sugerencia_produccion,
                        m.fecha_entrada
                    FROM v_resumen_entradas_completo m
                    INNER JOIN cat_productores p ON m.id_productor = p.id_productor
                    WHERE m.restante > 0";

                var parameters = new List<Npgsql.NpgsqlParameter>();

                if (filtrarPorFecha)
                {
                    DateTime fechaInicio = dt_inicio_MP.Value.Date;
                    DateTime fechaFin = dt_final_MP.Value.Date;

                    if (fechaInicio > fechaFin)
                    {
                        MetroMessageBox.Show(this, "❌ La fecha de inicio no puede ser mayor a la fecha final.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    query += " AND m.fecha_entrada >= @fechaInicio AND m.fecha_entrada <= @fechaFin";
                    parameters.Add(new Npgsql.NpgsqlParameter("@fechaInicio", NpgsqlTypes.NpgsqlDbType.Date) { Value = fechaInicio });
                    parameters.Add(new Npgsql.NpgsqlParameter("@fechaFin", NpgsqlTypes.NpgsqlDbType.Date) { Value = fechaFin });
                }

                if (!string.IsNullOrEmpty(filtroTexto))
                {
                    string textoFiltro = $"%{filtroTexto}%";
                    query += @" AND (
                        p.nombre ILIKE @filtro OR 
                        m.lote ILIKE @filtro OR 
                        m.semaforo ILIKE @filtro OR 
                        m.sugerencia_produccion ILIKE @filtro OR 
                        CAST(m.restante AS TEXT) ILIKE @filtro
                    )";
                    parameters.Add(new Npgsql.NpgsqlParameter("@filtro", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = textoFiltro });
                }

                query += " ORDER BY p.nombre, m.fecha_entrada DESC, m.id_entrada DESC";

                DataTable dt = dbHelper.ExecuteSelectQuery(query, parameters.ToArray());

                if (dt != null && dt.Rows.Count > 0)
                {
                    gridEntradas.DataSource = dt;
                    ConfigurarColumnasGrid();

                    int totalRestante = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        totalRestante += Convert.ToInt32(row["restante"]);
                    }

                    lblTotalRegistros.Text = $"📊 Total cajones disponibles: {totalRestante:N0} (Filtrado)";
                    gridEntradas.Columns[0].Visible = false;
                }
                else
                {
                    gridEntradas.DataSource = null;
                    lblTotalRegistros.Text = "📊 Total cajones disponibles: 0 (Sin resultados)";

                    MetroMessageBox.Show(this, "❌ No se encontraron registros con los filtros aplicados.\n\nIntente con otros criterios de búsqueda.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al filtrar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarFiltros_MP_Click(object sender, EventArgs e)
        {
            txtBuscar_MP.Clear();
            check_rango_fechas_mp.CheckState = CheckState.Unchecked;
            dt_inicio_MP.Enabled = false;
            dt_final_MP.Enabled = false;
            dt_inicio_MP.Value = DateTime.Now.AddDays(-30);
            dt_final_MP.Value = DateTime.Now;
            CargarEntradas_MP();
        }

        private void btnExportarExcel_MP_Click(object sender, EventArgs e)
        {
            try
            {
                // ===== DECIDIR QUÉ EXPORTAR SEGÚN LA PESTAÑA ACTIVA =====
                if (metroTabControl1.SelectedTab == tabPage4)
                {
                    // ===== PESTAÑA "ADEUDOS INDUSTRIAL" =====
                    if (grid_Adeudos_industrial.Rows.Count == 0 ||
                        (grid_Adeudos_industrial.Rows.Count == 1 &&
                         grid_Adeudos_industrial.Rows[0].Cells["productor"].Value?.ToString()?.Contains("Sin adeudos") == true))
                    {
                        MetroMessageBox.Show(this, "No hay datos en 'Adeudos Industrial' para exportar.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    ExportarAdeudosIndustrialAExcel();
                    return;
                }

                if (metroTabControl1.SelectedTab == tabPage5)
                {
                    // ===== PESTAÑA "SEMAFORO" =====
                    if (gridEntradas.Rows.Count == 0)
                    {
                        MetroMessageBox.Show(this, "No hay datos en 'Semáforo' para exportar.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Reutilizamos el exportador existente de Materia Prima
                    // pero SIN los filtros de fecha, porque gridEntradas ya tiene los filtros aplicados en el DataSource.
                    ExportarGridEntradasSemaforoAExcel();
                    return;
                }

                MetroMessageBox.Show(this, "Seleccione una pestaña válida para exportar.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ExportarAdeudosIndustrialAExcel()
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Libro de Excel|*.xlsx",
                    Title = "Exportar Adeudos Industrial",
                    FileName = $"Adeudos_Industrial_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                ExcelPackage.License.SetNonCommercialPersonal("AdeudosIndustrial");

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Adeudos Industrial");

                    // ============================================================
                    // TÍTULO
                    // ============================================================
                    worksheet.Cells["A1"].Value = "📦 ADEUDOS DE CAJONES POR PRODUCTOR Y LOGO";
                    worksheet.Cells["A1:D1"].Merge = true;
                    worksheet.Cells["A1"].Style.Font.Size = 18;
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                    worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Row(1).Height = 35;

                    // ============================================================
                    // SUBTÍTULO
                    // ============================================================
                    worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Usuario: {nom_empledo}";
                    worksheet.Cells["A2:D2"].Merge = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.Font.Italic = true;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Row(2).Height = 20;

                    // ============================================================
                    // ENCABEZADOS (4 columnas: Productor, Logo, Ajenos, Picolargo)
                    // ============================================================
                    int rowHeader = 4;
                    string[] headers = {
                "Productor",
                "Logo",
                "Cajones Ajenos (Les Debemos)",
                "Cajones Picolargo (Nos Deben)"
            };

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
                    worksheet.Row(rowHeader).Height = 35;

                    // ============================================================
                    // DATOS
                    // ============================================================
                    DataTable dt = null;
                    if (grid_Adeudos_industrial.DataSource is DataTable dataTable)
                        dt = dataTable;
                    else if (grid_Adeudos_industrial.DataSource is DataView dataView)
                        dt = dataView.ToTable();
                    else if (grid_Adeudos_industrial.DataSource is BindingSource bs && bs.DataSource is DataTable bsTable)
                        dt = bsTable;

                    if (dt == null || dt.Rows.Count == 0)
                    {
                        MetroMessageBox.Show(this, "No se pudieron obtener los datos del grid.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    int rowData = rowHeader + 1;
                    int totalAjenos = 0;
                    int totalPicolargo = 0;

                    foreach (DataRow dataRow in dt.Rows)
                    {
                        string productor = dataRow["productor"]?.ToString() ?? "";

                        // Omitir la fila de "Sin adeudos"
                        if (productor.Contains("📭 Sin adeudos"))
                            continue;

                        string logo = dataRow["logo"]?.ToString() ?? "";
                        int cajonesAjenos = dataRow["Cajones ajenos"] != DBNull.Value
                            ? Convert.ToInt32(dataRow["Cajones ajenos"]) : 0;
                        int cajonesPicolargo = dataRow["Cajones Picolargo"] != DBNull.Value
                            ? Convert.ToInt32(dataRow["Cajones Picolargo"]) : 0;

                        // Columna 1: Productor
                        worksheet.Cells[rowData, 1].Value = productor;
                        worksheet.Cells[rowData, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        worksheet.Cells[rowData, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                        // Columna 2: Logo
                        worksheet.Cells[rowData, 2].Value = logo;
                        worksheet.Cells[rowData, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells[rowData, 2].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                        // Columna 3: Cajones ajenos (verde)
                        var cellAjenos = worksheet.Cells[rowData, 3];
                        cellAjenos.Value = cajonesAjenos;
                        cellAjenos.Style.Numberformat.Format = "#,##0";
                        cellAjenos.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        cellAjenos.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                        if (cajonesAjenos > 0)
                        {
                            cellAjenos.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            cellAjenos.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(220, 255, 220));
                            cellAjenos.Style.Font.Color.SetColor(Color.DarkGreen);
                        }

                        // Columna 4: Cajones Picolargo (rojo)
                        var cellPicolargo = worksheet.Cells[rowData, 4];
                        cellPicolargo.Value = cajonesPicolargo;
                        cellPicolargo.Style.Numberformat.Format = "#,##0";
                        cellPicolargo.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        cellPicolargo.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                        if (cajonesPicolargo > 0)
                        {
                            cellPicolargo.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            cellPicolargo.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 240, 240));
                            cellPicolargo.Style.Font.Color.SetColor(Color.FromArgb(184, 50, 50));
                        }

                        // Bordes
                        for (int i = 1; i <= 4; i++)
                            worksheet.Cells[rowData, i].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        totalAjenos += cajonesAjenos;
                        totalPicolargo += cajonesPicolargo;
                        rowData++;
                    }

                    // ============================================================
                    // FILA DE TOTALES
                    // ============================================================
                    worksheet.Cells[rowData, 1].Value = "📊 TOTAL GENERAL";
                    worksheet.Cells[rowData, 2].Value = "";
                    worksheet.Cells[rowData, 3].Value = totalAjenos;
                    worksheet.Cells[rowData, 4].Value = totalPicolargo;

                    for (int i = 1; i <= 4; i++)
                    {
                        var cell = worksheet.Cells[rowData, i];
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 200));
                        cell.Style.Font.Color.SetColor(Color.DarkBlue);
                        cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                        if (i >= 3)
                        {
                            cell.Style.Numberformat.Format = "#,##0";
                            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        }
                        else
                        {
                            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        }
                    }

                    // ============================================================
                    // FIRMA
                    // ============================================================
                    int rowFirma = rowData + 2;
                    worksheet.Cells[$"A{rowFirma}"].Value = $"Generado por: {nom_empledo} | {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                    worksheet.Cells[$"A{rowFirma}:D{rowFirma}"].Merge = true;
                    worksheet.Cells[$"A{rowFirma}"].Style.Font.Italic = true;
                    worksheet.Cells[$"A{rowFirma}"].Style.Font.Size = 9;

                    // ============================================================
                    // AJUSTE DE ANCHO DE COLUMNAS
                    // ============================================================
                    for (int col = 1; col <= 4; col++)
                        worksheet.Cells[rowHeader, col].Style.WrapText = false;

                    worksheet.Cells.AutoFitColumns();

                    worksheet.Column(1).Width = Math.Max(worksheet.Column(1).Width, 28); // Productor
                    worksheet.Column(2).Width = Math.Max(worksheet.Column(2).Width, 22); // Logo
                    worksheet.Column(3).Width = Math.Max(worksheet.Column(3).Width, 34); // Ajenos
                    worksheet.Column(4).Width = Math.Max(worksheet.Column(4).Width, 34); // Picolargo

                    for (int col = 1; col <= 4; col++)
                        worksheet.Cells[rowHeader, col].Style.WrapText = true;

                    worksheet.View.FreezePanes(rowHeader + 1, 1);

                    package.SaveAs(new FileInfo(saveFileDialog.FileName));
                }

                MetroMessageBox.Show(this, "✅ Adeudos Industrial exportados correctamente a Excel.",
                    "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar adeudos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ===== EXPORTAR GRID DE SEMÁFORO A EXCEL (con filtros ya aplicados en el DataSource) =====
        private void ExportarGridEntradasSemaforoAExcel()
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Libro de Excel|*.xlsx",
                    Title = "Exportar Inventario de Materia Prima Industrial",
                    FileName = $"Cajones_Semaforo_Industrial_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                ExcelPackage.License.SetNonCommercialPersonal("InventarioIndustrial");

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Inventario de Materia Prima Industrial");

                    // ===== TÍTULO =====
                    worksheet.Cells["A1"].Value = "📦 CAJONES DISPONIBLES POR PRODUCTOR";
                    worksheet.Cells["A1:F1"].Merge = true;
                    worksheet.Cells["A1"].Style.Font.Size = 18;
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                    worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Row(1).Height = 35;

                    // ===== SUBTÍTULO =====
                    string filtros = "Todos los registros (restante > 0)";
                    if (!string.IsNullOrWhiteSpace(txtBuscar_MP.Text))
                        filtros = $"Búsqueda: {txtBuscar_MP.Text}";
                    if (check_rango_fechas_mp.Checked)
                        filtros += $" | Fechas: {dt_inicio_MP.Value:dd/MM/yyyy} - {dt_final_MP.Value:dd/MM/yyyy}";

                    worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Filtros aplicados: {filtros}";
                    worksheet.Cells["A2:F2"].Merge = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.Font.Italic = true;
                    worksheet.Row(2).Height = 20;

                    // ===== ENCABEZADOS =====
                    int rowHeader = 4;
                    string[] headers = { "Productor", "Lote", "Cajones Disponibles", "Semáforo", "Recomendación de Uso", "Fecha Entrada" };
                    string[] columnNames = { "productor", "lote", "restante", "semaforo", "sugerencia_produccion", "fecha_entrada" };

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

                    // ===== DATOS (desde el DataSource, no desde las celdas del grid) =====
                    DataTable dt = null;
                    if (gridEntradas.DataSource is DataTable dataTable)
                        dt = dataTable;
                    else if (gridEntradas.DataSource is DataView dataView)
                        dt = dataView.ToTable();
                    else if (gridEntradas.DataSource is BindingSource bs && bs.DataSource is DataTable bsTable)
                        dt = bsTable;

                    if (dt == null || dt.Rows.Count == 0)
                    {
                        MetroMessageBox.Show(this, "No se pudieron obtener los datos del grid.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    int rowData = rowHeader + 1;
                    int totalRestante = 0;

                    foreach (DataRow row in dt.Rows)
                    {
                        string productor = row["productor"]?.ToString() ?? "";
                        if (productor.Contains("📭 Sin cajones disponibles"))
                            continue;

                        for (int i = 0; i < columnNames.Length; i++)
                        {
                            var cell = worksheet.Cells[rowData, i + 1];
                            object value = dt.Columns.Contains(columnNames[i]) ? row[columnNames[i]] : null;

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
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }
                            else if (columnNames[i] == "restante")
                            {
                                if (value != DBNull.Value && value != null)
                                {
                                    int cajones = Convert.ToInt32(value);
                                    cell.Value = cajones;
                                    cell.Style.Numberformat.Format = "#,##0";
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                    cell.Style.Font.Bold = true;
                                    totalRestante += cajones;
                                }
                            }
                            else if (columnNames[i] == "semaforo")
                            {
                                string semaforo = value?.ToString()?.ToUpper() ?? "";
                                cell.Value = value?.ToString() ?? "";
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                if (semaforo.Contains("ROJO"))
                                {
                                    cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 200, 200));
                                    cell.Style.Font.Color.SetColor(Color.DarkRed);
                                    cell.Style.Font.Bold = true;
                                }
                                else if (semaforo.Contains("SIN ANÁLISIS"))
                                {
                                    cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(220, 220, 220));
                                    cell.Style.Font.Color.SetColor(Color.Gray);
                                    cell.Style.Font.Italic = true;
                                }
                                else if (semaforo.Contains("AMARILLO"))
                                {
                                    cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 200));
                                    cell.Style.Font.Color.SetColor(Color.FromArgb(184, 134, 11));
                                }
                                else if (semaforo.Contains("EN ESPERA") || semaforo.Contains("ESPERA"))
                                {
                                    cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(200, 200, 255));
                                    cell.Style.Font.Color.SetColor(Color.DarkBlue);
                                    cell.Style.Font.Italic = true;
                                }
                                else // Verde
                                {
                                    cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(200, 255, 200));
                                    cell.Style.Font.Color.SetColor(Color.DarkGreen);
                                    cell.Style.Font.Bold = true;
                                }
                            }
                            else
                            {
                                cell.Value = value?.ToString() ?? "";
                                cell.Style.HorizontalAlignment = (i == 2)
                                    ? ExcelHorizontalAlignment.Center
                                    : ExcelHorizontalAlignment.Left;
                            }

                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }
                        rowData++;
                    }

                    // ===== RESUMEN =====
                    int rowFooter = rowData + 2;
                    worksheet.Cells[$"A{rowFooter}"].Value = "📊 RESUMEN GENERAL";
                    worksheet.Cells[$"A{rowFooter}:F{rowFooter}"].Merge = true;
                    worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;
                    worksheet.Cells[$"A{rowFooter}"].Style.Font.Size = 14;
                    worksheet.Cells[$"A{rowFooter}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[$"A{rowFooter}"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 235, 156));

                    rowFooter++;
                    worksheet.Cells[$"A{rowFooter}"].Value = $"Total cajones disponibles: {totalRestante:N0}";
                    worksheet.Cells[$"A{rowFooter}:F{rowFooter}"].Merge = true;
                    worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;
                    worksheet.Cells[$"A{rowFooter}"].Style.Font.Size = 12;
                    worksheet.Cells[$"A{rowFooter}"].Style.Font.Color.SetColor(Color.DarkGreen);

                    rowFooter++;
                    worksheet.Cells[$"A{rowFooter}"].Value = $"Generado por: {nom_empledo} | {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                    worksheet.Cells[$"A{rowFooter}:F{rowFooter}"].Merge = true;
                    worksheet.Cells[$"A{rowFooter}"].Style.Font.Italic = true;

                    worksheet.Cells.AutoFitColumns();
                    worksheet.View.FreezePanes(rowHeader + 1, 1);

                    package.SaveAs(new FileInfo(saveFileDialog.FileName));
                }

                MetroMessageBox.Show(this, "✅ Inventario de Semáforo exportado correctamente a Excel.",
                    "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar semáforo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== EVENTOS DE GRID ENTRADAS =====

        private void gridEntradas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex >= 0 && e.RowIndex >= 0 && gridEntradas.Columns[e.ColumnIndex].Name == "semaforo")
            {
                if (e.Value != null && e.Value != DBNull.Value)
                {
                    string semaforo = e.Value.ToString().ToUpper().Trim();

                    if (semaforo.Contains("ROJO"))
                    {
                        e.CellStyle.BackColor = Color.FromArgb(255, 200, 200);
                        e.CellStyle.ForeColor = Color.DarkRed;
                        e.CellStyle.Font = new Font(gridEntradas.Font, FontStyle.Bold);
                        e.Value = "🔴 " + e.Value.ToString();
                    }
                    else if (semaforo.Contains("SIN ANÁLISIS"))
                    {
                        e.CellStyle.BackColor = Color.FromArgb(220, 220, 220);  // Gris
                        e.CellStyle.ForeColor = Color.Gray;
                        e.CellStyle.Font = new Font(gridEntradas.Font, FontStyle.Italic);
                        e.Value = "⚪ " + e.Value.ToString();
                    }
                    else if (semaforo.Contains("AMARILLO"))
                    {
                        e.CellStyle.BackColor = Color.FromArgb(255, 255, 200);
                        e.CellStyle.ForeColor = Color.FromArgb(184, 134, 11);
                        e.CellStyle.Font = new Font(gridEntradas.Font, FontStyle.Regular);
                        e.Value = "🟡 " + e.Value.ToString();
                    }
                    else if (semaforo.Contains("EN ESPERA") || semaforo.Contains("ESPERA"))
                    {
                        e.CellStyle.BackColor = Color.FromArgb(200, 200, 255);
                        e.CellStyle.ForeColor = Color.DarkBlue;
                        e.CellStyle.Font = new Font(gridEntradas.Font, FontStyle.Italic);
                        e.Value = "⏳ " + e.Value.ToString();
                    }
                    else
                    {
                        e.CellStyle.BackColor = Color.FromArgb(200, 255, 200);
                        e.CellStyle.ForeColor = Color.DarkGreen;
                        e.CellStyle.Font = new Font(gridEntradas.Font, FontStyle.Bold);
                        e.Value = "🟢 " + e.Value.ToString();
                    }
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }

        private void gridEntradas_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // Mantenido para compatibilidad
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
                if (dt_inicio_MP.Value == DateTime.MinValue)
                    dt_inicio_MP.Value = DateTime.Now.AddDays(-30);
                if (dt_final_MP.Value == DateTime.MinValue)
                    dt_final_MP.Value = DateTime.Now;
                dt_inicio_MP.Focus();
            }
        }

        // ===== EVENTOS DE CAJONES =====

        private void btn_Conv_Adm_Click(object sender, EventArgs e)
        {
            var formInventarioCajones = new InventarioCajonesForm(ID_usuario_var, nom_empledo, connectionString);
            formInventarioCajones.Show();
        }

        private void btn_canojes_exp_excel_Click(object sender, EventArgs e)
        {
            try
            {
                int selectedIndex = tap_cajones.SelectedIndex;

                // ===== PESTAÑA 2: TIPO ALMACENAMIENTO =====
                if (selectedIndex == 2)
                {
                    if (grid_storage_type.Rows.Count == 0 ||
                        (grid_storage_type.Rows.Count == 1 && grid_storage_type.Rows[0].Cells["productor"].Value?.ToString()?.Contains("Sin datos") == true))
                    {
                        MetroMessageBox.Show(this, "No hay datos en 'Tipo Almacenamiento' para exportar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    ExportarGridAExcel(grid_storage_type, "Tipo_Almacenamiento", "Cajones por Tipo de Almacenamiento");
                    return;
                }

                // ===== PESTAÑA 0: ADEUDOS PRODUCTORES =====
                if (selectedIndex == 0)
                {
                    if (Grid_resumen_cajones.Rows.Count == 0 ||
                        (Grid_resumen_cajones.Rows.Count == 1 && Grid_resumen_cajones.Rows[0].Cells["Productor"].Value?.ToString()?.Contains("Sin movimientos") == true))
                    {
                        MetroMessageBox.Show(this, "No hay datos en 'Adeudos Productores' para exportar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    ExportarGridAExcel(Grid_resumen_cajones, "Adeudos_Productores", "Adeudos Productores");
                    return; // ✅ IMPORTANTE: salir para que no evalúe el siguiente if
                }

                // ===== PESTAÑA 1: MOVIMIENTOS CAJONES =====
                if (selectedIndex == 1)
                {
                    if (Grid_vacios_llenos.Rows.Count == 0 ||
                        (Grid_vacios_llenos.Rows.Count == 1 && Grid_vacios_llenos.Rows[0].Cells["Productor"].Value?.ToString()?.Contains("Sin movimientos") == true))
                    {
                        MetroMessageBox.Show(this, "No hay datos en 'Cajones vacíos y/o Llenos' para exportar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    ExportarGridAExcel(Grid_vacios_llenos, "Movimientos_Cajones", "Movimientos de Cajones");
                    return;
                }

                // ===== NINGUNA PESTAÑA VÁLIDA =====
                MetroMessageBox.Show(this, "Seleccione una pestaña válida para exportar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportarGridAExcel(DataGridView grid, string nombreArchivo, string titulo)
        {
            try
            {
                // ✅ 1. VALIDAR QUE HAYA DATOS
                if (grid.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this, "No hay datos para exportar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // ✅ 2. DIÁLOGO PARA GUARDAR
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

                    // ===== TÍTULO =====
                    worksheet.Cells["A1"].Value = $"📊 {titulo}";
                    worksheet.Cells["A1:F1"].Merge = true;
                    worksheet.Cells["A1"].Style.Font.Size = 16;
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                    worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Row(1).Height = 35;

                    // ===== SUBTÍTULO =====
                    string periodo = "";
                    if (tap_cajones.SelectedIndex == 0) periodo = "Resumen de Adeudos y Préstamos";
                    else if (tap_cajones.SelectedIndex == 1) periodo = "Resumen de Movimientos de Cajones";
                    else if (tap_cajones.SelectedIndex == 2) periodo = "Resumen por Tipo de Almacenamiento";

                    worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | {periodo} | Usuario: {nom_empledo}";
                    worksheet.Cells["A2:F2"].Merge = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.Font.Italic = true;
                    worksheet.Row(2).Height = 20;

                    // ===== OBTENER COLUMNAS VISIBLES =====
                    var columnasVisibles = new List<DataGridViewColumn>();
                    foreach (DataGridViewColumn col in grid.Columns)
                    {
                        if (col.Visible)
                            columnasVisibles.Add(col);
                    }

                    if (columnasVisibles.Count == 0)
                    {
                        MetroMessageBox.Show(this, "No hay columnas visibles para exportar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // ===== ENCABEZADOS =====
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
                        cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        cell.Style.WrapText = true;
                    }
                    worksheet.Row(rowHeader).Height = 30;

                    // ===== DATOS =====
                    // ✅ CLAVE: Obtener los datos del DataSource (DataTable o DataView)
                    DataTable dt = null;

                    if (grid.DataSource is DataTable dataTable)
                    {
                        dt = dataTable;
                    }
                    else if (grid.DataSource is DataView dataView)
                    {
                        dt = dataView.ToTable();
                    }
                    else if (grid.DataSource is BindingSource bindingSource && bindingSource.DataSource is DataTable bsTable)
                    {
                        dt = bsTable;
                    }

                    if (dt == null || dt.Rows.Count == 0)
                    {
                        MetroMessageBox.Show(this, "No se pudieron obtener los datos del grid.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    int rowData = rowHeader + 1;

                    // ✅ ITERAR SOBRE EL DATATABLE, NO SOBRE LAS FILAS DEL GRID
                    foreach (DataRow dataRow in dt.Rows)
                    {
                        for (int i = 0; i < columnasVisibles.Count; i++)
                        {
                            var cell = worksheet.Cells[rowData, i + 1];

                            // Obtener el DataPropertyName de la columna para saber qué campo leer
                            string propertyName = columnasVisibles[i].DataPropertyName;

                            // Si no tiene DataPropertyName, usar el Name de la columna
                            if (string.IsNullOrEmpty(propertyName))
                                propertyName = columnasVisibles[i].Name;

                            object valor = null;

                            // Intentar leer del DataTable
                            if (dt.Columns.Contains(propertyName))
                            {
                                valor = dataRow[propertyName];
                            }
                            else
                            {
                                // Fallback: intentar por el nombre de la columna del grid
                                if (dt.Columns.Contains(columnasVisibles[i].Name))
                                {
                                    valor = dataRow[columnasVisibles[i].Name];
                                }
                            }

                            // ===== FORMATEAR Y ESCRIBIR EN LA CELDA =====
                            if (valor == null || valor == DBNull.Value)
                            {
                                cell.Value = "";
                            }
                            else if (valor is int intVal)
                            {
                                cell.Value = intVal;
                                cell.Style.Numberformat.Format = "#,##0";
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }
                            else if (valor is long longVal)
                            {
                                cell.Value = longVal;
                                cell.Style.Numberformat.Format = "#,##0";
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }
                            else if (valor is decimal decVal)
                            {
                                cell.Value = decVal;
                                cell.Style.Numberformat.Format = "#,##0.00";
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }
                            else if (valor is double dblVal)
                            {
                                cell.Value = dblVal;
                                cell.Style.Numberformat.Format = "#,##0.00";
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }
                            else if (valor is DateTime fecha)
                            {
                                cell.Value = fecha;
                                cell.Style.Numberformat.Format = "dd/MM/yyyy";
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }
                            else
                            {
                                cell.Value = valor.ToString();

                                // Alineación: primera columna a la izquierda, resto al centro
                                if (i == 0)
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                                else
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }

                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        // ✅ RESALTAR LA FILA DE TOTALES (si existe)
                        string primerValor = dataRow[0]?.ToString() ?? "";
                        if (primerValor.Contains("TOTAL GENERAL"))
                        {
                            for (int i = 0; i < columnasVisibles.Count; i++)
                            {
                                var cell = worksheet.Cells[rowData, i + 1];
                                cell.Style.Font.Bold = true;
                                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 200)); // Amarillo claro
                                cell.Style.Font.Color.SetColor(Color.DarkBlue);
                            }
                        }

                        rowData++;
                    }

                    // ===== AJUSTAR COLUMNAS Y CONGELAR ENCABEZADO =====
                    worksheet.Cells.AutoFitColumns();
                    worksheet.View.FreezePanes(rowHeader + 1, 1);

                    // ===== FIRMA =====
                    int rowFirma = rowData + 2;
                    worksheet.Cells[$"A{rowFirma}"].Value = $"Generado por: {nom_empledo} | {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                    worksheet.Cells[$"A{rowFirma}:F{rowFirma}"].Merge = true;
                    worksheet.Cells[$"A{rowFirma}"].Style.Font.Italic = true;
                    worksheet.Cells[$"A{rowFirma}"].Style.Font.Size = 9;

                    package.SaveAs(new FileInfo(saveFileDialog.FileName));
                }

                MetroMessageBox.Show(this, $"✅ {titulo} exportado correctamente a Excel.", "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region ===== IMPLEMENTACIÓN DE CALIDAD =====

        private void ConfigurarGridCalidad()
        {
            gridCalidad.AutoGenerateColumns = false;
            gridCalidad.AllowUserToAddRows = false;
            gridCalidad.AllowUserToDeleteRows = false;
            gridCalidad.ReadOnly = true;
            gridCalidad.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCalidad.MultiSelect = false;
            gridCalidad.RowHeadersVisible = false;
            gridCalidad.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            gridCalidad.Columns.Clear();

            // ============================================================
            // COLUMNAS OCULTAS (necesarias para la lógica interna)
            // ============================================================

            // id_calidad — el representante del lote
            gridCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "id_calidad",
                HeaderText = "ID Calidad",
                DataPropertyName = "id_calidad",
                Visible = false
            });

            // id_entrada — el representante del lote
            gridCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "id_entrada",
                HeaderText = "ID Entrada",
                DataPropertyName = "id_entrada",
                Visible = false
            });

            // ids_entrada_lote — array con TODOS los id_entrada del lote
            // (se usa para guardar por lote)
            gridCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ids_entrada_lote",
                HeaderText = "IDs Entrada Lote",
                DataPropertyName = "ids_entrada_lote",
                Visible = false
            });

            // num_entradas — cuántas entradas tiene el lote
            gridCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "num_entradas",
                HeaderText = "N Entradas",
                DataPropertyName = "num_entradas",
                Visible = false
            });

            // ============================================================
            // COLUMNAS VISIBLES
            // ============================================================

            // Lote (columna principal ahora)
            gridCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "lote",
                HeaderText = "Lote",
                DataPropertyName = "lote",
                FillWeight = 12,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // Fecha Entrada
            gridCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "fecha_entrada",
                HeaderText = "Fecha Entrada",
                DataPropertyName = "fecha_entrada",
                FillWeight = 10,
                DefaultCellStyle = { Format = "dd/MM/yyyy", Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // Cajones
            gridCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "entrada_cajones",
                HeaderText = "Cajones",
                DataPropertyName = "entrada_cajones",
                FillWeight = 8,
                DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // Productor
            gridCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "productor",
                HeaderText = "Productor",
                DataPropertyName = "productor",
                FillWeight = 18,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });

            // Semáforo
            gridCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "semaforo",
                HeaderText = "Semáforo",
                DataPropertyName = "semaforo",
                FillWeight = 12,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // Destino
            gridCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "destino",
                HeaderText = "Destino",
                DataPropertyName = "destino",
                FillWeight = 10,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // Fecha Envío Muestra
            gridCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "fecha_envio_muestra",
                HeaderText = "Fecha Envío",
                DataPropertyName = "fecha_envio_muestra",
                FillWeight = 10,
                DefaultCellStyle = { Format = "dd/MM/yyyy", Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // SE
            gridCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "se",
                HeaderText = "SE",
                DataPropertyName = "se",
                FillWeight = 10,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // Resultado
            gridCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "resultado",
                HeaderText = "Resultado",
                DataPropertyName = "resultado",
                FillWeight = 12,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // Observaciones
            gridCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "observaciones",
                HeaderText = "Observaciones",
                DataPropertyName = "observaciones",
                FillWeight = 18,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });

            gridCalidad.ColumnHeadersHeight = 45;
        }

        public void CargarDatosCalidad()
        {
            try
            {
                string query = @"
WITH entradas_por_lote AS (
    SELECT
        m.lote,
        m.id_entrada,
        m.fecha_entrada,
        m.entrada_cajones,
        m.id_productor,
        p.nombre AS productor,
        cr.id_calidad,
        COALESCE(cr.semaforo, m.semaforo, 'EN ESPERA DE ANALISIS') AS semaforo,
        cr.destino,
        cr.fecha_envio_muestra,
        cr.fecha_llegada,
        cr.se,
        cr.resultado,
        cr.observaciones,
        cr.created_at AS calidad_created_at,
        cr.updated_at AS calidad_updated_at,
        (SELECT json_agg(json_build_object(
            'id_pesticida', cp.id_pesticida,
            'nombre', cp.nombre,
            'limite_mexico', cp.limite_mexico,
            'limite_usa', cp.limite_usa,
            'resultado', cp.resultado,
            'tipo_pesticida', cp.tipo_pesticida
        )) FROM calidad_pesticidas cp WHERE cp.id_calidad = cr.id_calidad) AS pesticidas,
        CASE
            WHEN UPPER(COALESCE(p.nombre, '')) LIKE '%PICOLARGO%' THEN 1
            ELSE 0
        END AS prioridad_productor,
        CASE WHEN cr.id_calidad IS NOT NULL THEN 0 ELSE 1 END AS prioridad_calidad
    FROM public.materia_prima_entrada m
    INNER JOIN public.cat_productores p ON m.id_productor = p.id_productor
    LEFT JOIN public.calidad_registros cr ON m.id_entrada = cr.id_entrada
    WHERE m.eliminado_por IS NULL
      AND m.entrada_cajones > 0
      AND m.lote IS NOT NULL
),
lote_resumen AS (
    SELECT
        lote,
        -- ✅ Agrupar también por id_productor para no mezclar cajones de productores distintos
        id_productor,
        SUM(entrada_cajones) AS entrada_cajones,
        MAX(fecha_entrada) AS fecha_entrada,
        (ARRAY_AGG(
            id_entrada
            ORDER BY prioridad_calidad, id_calidad DESC NULLS LAST, id_entrada DESC
        ))[1] AS id_entrada,
        (ARRAY_AGG(id_calidad ORDER BY prioridad_calidad, id_calidad DESC NULLS LAST))[1] AS id_calidad,
        (ARRAY_AGG(productor ORDER BY prioridad_productor, id_entrada DESC))[1] AS productor,
        (ARRAY_AGG(semaforo ORDER BY prioridad_calidad, id_calidad DESC NULLS LAST))[1] AS semaforo,
        (ARRAY_AGG(destino ORDER BY prioridad_calidad, id_calidad DESC NULLS LAST))[1] AS destino,
        (ARRAY_AGG(fecha_envio_muestra ORDER BY prioridad_calidad, id_calidad DESC NULLS LAST))[1] AS fecha_envio_muestra,
        (ARRAY_AGG(fecha_llegada ORDER BY prioridad_calidad, id_calidad DESC NULLS LAST))[1] AS fecha_llegada,
        (ARRAY_AGG(se ORDER BY prioridad_calidad, id_calidad DESC NULLS LAST))[1] AS se,
        (ARRAY_AGG(resultado ORDER BY prioridad_calidad, id_calidad DESC NULLS LAST))[1] AS resultado,
        (ARRAY_AGG(observaciones ORDER BY prioridad_calidad, id_calidad DESC NULLS LAST))[1] AS observaciones,
        (ARRAY_AGG(calidad_created_at ORDER BY prioridad_calidad, id_calidad DESC NULLS LAST))[1] AS calidad_created_at,
        (ARRAY_AGG(calidad_updated_at ORDER BY prioridad_calidad, id_calidad DESC NULLS LAST))[1] AS calidad_updated_at,
        (ARRAY_AGG(pesticidas ORDER BY prioridad_calidad, id_calidad DESC NULLS LAST))[1] AS pesticidas,
        ARRAY_AGG(id_entrada) AS ids_entrada_lote,
        COUNT(*) AS num_entradas
    FROM entradas_por_lote
    GROUP BY lote, id_productor  -- ✅ Agrupar por lote Y productor
)
SELECT
    lote,
    entrada_cajones,
    fecha_entrada,
    id_entrada,
    id_calidad,
    productor,
    semaforo,
    destino,
    fecha_envio_muestra,
    fecha_llegada,
    se,
    resultado,
    observaciones,
    calidad_created_at,
    calidad_updated_at,
    pesticidas,
    ids_entrada_lote,
    num_entradas
FROM lote_resumen
ORDER BY fecha_entrada DESC, lote DESC;";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    if (!dt.Columns.Contains("pesticidas"))
                    {
                        dt.Columns.Add("pesticidas", typeof(string));
                        foreach (DataRow row in dt.Rows)
                        {
                            row["pesticidas"] = "[]";
                        }
                    }

                    dtCalidad = dt;
                    gridCalidad.DataSource = dtCalidad;

                    int totalCajones = 0;
                    foreach (DataRow row in dtCalidad.Rows)
                    {
                        totalCajones += Convert.ToInt32(row["entrada_cajones"]);
                    }
                    lblTotalCalidad.Text = "Total: " + dtCalidad.Rows.Count + " lotes | " + totalCajones.ToString("N0") + " cajones";
                }
                else
                {
                    gridCalidad.DataSource = null;
                    lblTotalCalidad.Text = "Total: 0 registros";
                    dtCalidad = null;
                }

                // Resetear el estado de selección al recargar.
                currentIdEntradaCalidad = -1;
                currentIdCalidad = -1;

                // Limpiar controles del detalle.
                if (cmbSemaforoCalidad != null) cmbSemaforoCalidad.SelectedIndex = -1;
                if (cmbDestinoCalidad != null) cmbDestinoCalidad.SelectedIndex = -1;
                if (txtSECalidad != null) txtSECalidad.Clear();
                if (txtResultadoCalidad != null) txtResultadoCalidad.Clear();
                if (txtObservacionesCalidad != null) txtObservacionesCalidad.Clear();
                if (chk_llegada_muestra != null) chk_llegada_muestra.Checked = false;

                // Limpiar pesticidas.
                if (gridPesticidasCalidad != null) gridPesticidasCalidad.DataSource = null;

                // Deshabilitar botones.
                HabilitarControlesCalidad(false);
                if (btnAgregarPesticidaCalidad != null) btnAgregarPesticidaCalidad.Enabled = false;
                if (btnGuardarPesticidaCalidad != null) btnGuardarPesticidaCalidad.Enabled = false;
                if (btnEliminarPesticidaCalidad != null) btnEliminarPesticidaCalidad.Enabled = false;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, "Error al cargar datos de calidad: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarPesticidasCalidad(int idCalidad)
        {
            try
            {
                string query = @"
                    SELECT 
                        id_pesticida,
                        nombre,
                        limite_mexico,
                        limite_usa,
                        resultado,
                        tipo_pesticida
                    FROM calidad_pesticidas
                    WHERE id_calidad = @idCalidad
                    ORDER BY id_pesticida";

                var parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@idCalidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idCalidad }
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(query, parameters);
                gridPesticidasCalidad.DataSource = dt;
                ConfigurarGridPesticidasCalidad();
                gridPesticidasCalidad.Columns[0].Visible = false;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar pesticidas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarGridPesticidasCalidad()
        {
            if (gridPesticidasCalidad.DataSource == null) return;

            gridPesticidasCalidad.AutoGenerateColumns = false;
            gridPesticidasCalidad.Columns.Clear();

            gridPesticidasCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "id_pesticida",
                HeaderText = "ID",
                DataPropertyName = "id_pesticida",
                Visible = false
            });

            gridPesticidasCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "nombre",
                HeaderText = "Nombre",
                DataPropertyName = "nombre",
                FillWeight = 25
            });

            gridPesticidasCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "limite_mexico",
                HeaderText = "Límite México",
                DataPropertyName = "limite_mexico",
                FillWeight = 15,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            gridPesticidasCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "limite_usa",
                HeaderText = "Límite USA",
                DataPropertyName = "limite_usa",
                FillWeight = 15,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            gridPesticidasCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "resultado",
                HeaderText = "Resultado",
                DataPropertyName = "resultado",
                FillWeight = 15,
                DefaultCellStyle = { Format = "N4", Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            gridPesticidasCalidad.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "tipo_pesticida",
                HeaderText = "Tipo",
                DataPropertyName = "tipo_pesticida",
                FillWeight = 20,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            gridPesticidasCalidad.RowHeadersVisible = false;
            gridPesticidasCalidad.AllowUserToAddRows = false;
            gridPesticidasCalidad.AllowUserToDeleteRows = false;
            gridPesticidasCalidad.ReadOnly = false;
            gridPesticidasCalidad.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridPesticidasCalidad.ColumnHeadersHeight = 35;
        }

        private void GridCalidad_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = gridCalidad.Rows[e.RowIndex];

            if (row.Cells["id_entrada"].Value == null || row.Cells["id_entrada"].Value == DBNull.Value)
            {
                currentIdEntradaCalidad = -1;
                currentIdCalidad = -1;
                return;
            }

            currentIdEntradaCalidad = Convert.ToInt32(row.Cells["id_entrada"].Value);

            if (gridCalidad.Columns.Contains("id_calidad") && row.Cells["id_calidad"].Value != DBNull.Value)
                currentIdCalidad = Convert.ToInt32(row.Cells["id_calidad"].Value);
            else
                currentIdCalidad = -1;

            CargarDatosEnControlesCalidad(row);
        }

        private void CargarDatosEnControlesCalidad(DataGridViewRow row)
        {
            string semaforo = row.Cells["semaforo"].Value?.ToString() ?? "EN ESPERA DE ANALISIS";
            cmbSemaforoCalidad.Text = semaforo;

            string destino = row.Cells["destino"].Value?.ToString() ?? "NACIONAL";
            cmbDestinoCalidad.Text = destino;

            if (row.Cells["fecha_envio_muestra"].Value != DBNull.Value && row.Cells["fecha_envio_muestra"].Value != null)
            {
                dtpFechaEnvioCalidad.Value = Convert.ToDateTime(row.Cells["fecha_envio_muestra"].Value);
            }
            else
            {
                dtpFechaEnvioCalidad.Value = DateTime.Now;
            }

            // ============================================================
            // ✅ CARGAR FECHA DE LLEGADA
            // ============================================================
            if (gridCalidad.Columns.Contains("fecha_llegada") &&
                row.Cells["fecha_llegada"].Value != DBNull.Value &&
                row.Cells["fecha_llegada"].Value != null)
            {
                DateTime fechaLlegada = Convert.ToDateTime(row.Cells["fecha_llegada"].Value);
                dtpFechaLlegadaCalidad.Value = fechaLlegada;
                chk_llegada_muestra.Checked = true;
                dtpFechaLlegadaCalidad.Enabled = true;
            }
            else
            {
                // Si no hay fecha, desmarcar el checkbox
                chk_llegada_muestra.Checked = false;
                dtpFechaLlegadaCalidad.Enabled = false;
                dtpFechaLlegadaCalidad.Value = DateTime.Now; // Valor por defecto
            }

            txtSECalidad.Text = row.Cells["se"].Value?.ToString() ?? "";
            txtResultadoCalidad.Text = row.Cells["resultado"].Value?.ToString() ?? "";
            txtObservacionesCalidad.Text = row.Cells["observaciones"].Value?.ToString() ?? "";

            // ✅ Verificar si existe la columna id_calidad
            if (gridCalidad.Columns.Contains("id_calidad"))
            {
                currentIdCalidad = row.Cells["id_calidad"].Value != DBNull.Value ?
                    Convert.ToInt32(row.Cells["id_calidad"].Value) : -1;
            }
            else
            {
                currentIdCalidad = -1;
            }

            if (currentIdCalidad > 0)
            {
                CargarPesticidasCalidad(currentIdCalidad);
                btnGuardarPesticidaCalidad.Enabled = true;
                btnEliminarPesticidaCalidad.Enabled = true;
            }
            else
            {
                gridPesticidasCalidad.DataSource = null;
                btnGuardarPesticidaCalidad.Enabled = false;
                btnEliminarPesticidaCalidad.Enabled = false;
            }

            HabilitarControlesCalidad(true);
        }

        private void HabilitarControlesCalidad(bool habilitar)
        {
            cmbSemaforoCalidad.Enabled = habilitar;
            cmbDestinoCalidad.Enabled = habilitar;
            dtpFechaEnvioCalidad.Enabled = habilitar;
            txtSECalidad.Enabled = habilitar;
            txtResultadoCalidad.Enabled = habilitar;
            txtObservacionesCalidad.Enabled = habilitar;
            btnGuardarCalidad.Enabled = habilitar;
            btnAgregarPesticidaCalidad.Enabled = habilitar && currentIdEntradaCalidad > 0;
        }

        private void GridCalidad_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex >= 0 && e.RowIndex >= 0 && gridCalidad.Columns[e.ColumnIndex].Name == "semaforo")
            {
                if (e.Value != null && e.Value != DBNull.Value)
                {
                    string semaforo = e.Value.ToString().ToUpper().Trim();

                    if (semaforo.Contains("ROJO"))
                    {
                        e.CellStyle.BackColor = Color.FromArgb(255, 200, 200);
                        e.CellStyle.ForeColor = Color.DarkRed;
                        e.CellStyle.Font = new Font(gridCalidad.Font, FontStyle.Bold);
                        e.Value = "🔴 " + e.Value.ToString();
                    }

                    // ✅ BLOQUE SIN ANÁLISIS
                    else if (semaforo.Contains("SIN ANÁLISIS"))
                    {
                        e.CellStyle.BackColor = Color.FromArgb(200, 200, 200);  // Gris claro
                        e.CellStyle.ForeColor = Color.Gray;
                        e.CellStyle.Font = new Font(gridCalidad.Font, FontStyle.Italic);
                        e.Value = "⚪ " + e.Value.ToString();
                    }
                    else if (semaforo.Contains("AMARILLO"))
                    {
                        e.CellStyle.BackColor = Color.FromArgb(255, 255, 200);
                        e.CellStyle.ForeColor = Color.FromArgb(184, 134, 11);
                        e.Value = "🟡 " + e.Value.ToString();
                    }
                    else if (semaforo.Contains("EN ESPERA"))
                    {
                        e.CellStyle.BackColor = Color.FromArgb(200, 200, 255);
                        e.CellStyle.ForeColor = Color.DarkBlue;
                        e.CellStyle.Font = new Font(gridCalidad.Font, FontStyle.Italic);
                        e.Value = "⏳ " + e.Value.ToString();
                    }
                    else // Verde
                    {
                        e.CellStyle.BackColor = Color.FromArgb(200, 255, 200);
                        e.CellStyle.ForeColor = Color.DarkGreen;
                        e.CellStyle.Font = new Font(gridCalidad.Font, FontStyle.Bold);
                        e.Value = "🟢 " + e.Value.ToString();
                    }
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }

        private void CheckFiltrarLoteCalidad_CheckedChanged(object sender, EventArgs e)
        {
            txtFiltroLoteCalidad.Enabled = checkFiltrarLoteCalidad.Checked;
            if (!checkFiltrarLoteCalidad.Checked)
            {
                txtFiltroLoteCalidad.Clear();
                AplicarFiltrosCalidad();
            }
        }

        private void CheckFiltrarSemaforoCalidad_CheckedChanged(object sender, EventArgs e)
        {
            cmbFiltroSemaforoCalidad.Enabled = checkFiltrarSemaforoCalidad.Checked;
            if (!checkFiltrarSemaforoCalidad.Checked)
            {
                cmbFiltroSemaforoCalidad.SelectedIndex = -1;
                AplicarFiltrosCalidad();
            }
        }

        private void TxtFiltroLoteCalidad_TextChanged(object sender, EventArgs e)
        {
            if (checkFiltrarLoteCalidad.Checked)
                AplicarFiltrosCalidad();
        }

        private void CmbFiltroSemaforoCalidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (checkFiltrarSemaforoCalidad.Checked)
                AplicarFiltrosCalidad();
        }

        private void BtnLimpiarFiltrosCalidad_Click(object sender, EventArgs e)
        {
            checkFiltrarLoteCalidad.Checked = false;
            checkFiltrarSemaforoCalidad.Checked = false;
            checkFiltrarProductorCalidad.Checked = false;

            txtFiltroLoteCalidad.Clear();
            txtFiltroProductorCalidad.Clear();
            cmbFiltroSemaforoCalidad.SelectedIndex = -1;

            txtFiltroLoteCalidad.Enabled = false;
            txtFiltroProductorCalidad.Enabled = false;
            cmbFiltroSemaforoCalidad.Enabled = false;

            AplicarFiltrosCalidad();
        }

        private void AplicarFiltrosCalidad()
        {
            if (dtCalidad == null) return;

            DataView dv = dtCalidad.DefaultView;
            List<string> filtros = new List<string>();

            if (checkFiltrarLoteCalidad.Checked && !string.IsNullOrEmpty(txtFiltroLoteCalidad.Text))
            {
                filtros.Add($"lote LIKE '%{txtFiltroLoteCalidad.Text}%'");
            }

            if (checkFiltrarSemaforoCalidad.Checked && !string.IsNullOrEmpty(cmbFiltroSemaforoCalidad.Text))
            {
                filtros.Add($"semaforo = '{cmbFiltroSemaforoCalidad.Text}'");
            }
            if (checkFiltrarProductorCalidad.Checked && !string.IsNullOrEmpty(txtFiltroProductorCalidad.Text))
            {
                filtros.Add($"productor LIKE '%{txtFiltroProductorCalidad.Text}%'");
            }

            dv.RowFilter = filtros.Count > 0 ? string.Join(" AND ", filtros) : "";
            gridCalidad.DataSource = dv;
            lblTotalCalidad.Text = $"Total: {dv.Count} registros";
        }

        private void BtnRefrescarCalidad_Click(object sender, EventArgs e)
        {
            CargarDatosCalidad();
        }

        private void BtnGuardarCalidad_Click(object sender, EventArgs e)
        {
            if (currentIdEntradaCalidad <= 0)
            {
                MetroMessageBox.Show(this, "Seleccione un lote para guardar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string semaforo = cmbSemaforoCalidad.Text.Trim();
                if (string.IsNullOrEmpty(semaforo))
                {
                    MetroMessageBox.Show(this, "El campo Semáforo es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (ID_usuario_var <= 0)
                {
                    MetroMessageBox.Show(this, "⚠️ Usuario no válido. No se puede guardar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ============================================================
                // 1) Obtener la lista de id_entrada del lote seleccionado
                // ============================================================
                int[] idsEntradaLote = ObtenerIdsEntradaDelLoteSeleccionado();

                if (idsEntradaLote == null || idsEntradaLote.Length == 0)
                {
                    idsEntradaLote = new int[] { currentIdEntradaCalidad };
                }

                // ============================================================
                // 2) Validar fecha de llegada
                // ============================================================
                DateTime? fechaLlegada = chk_llegada_muestra.Checked
                    ? (DateTime?)dtpFechaLlegadaCalidad.Value.Date
                    : null;

                // ============================================================
                // 3) Llamar a la función SQL que guarda por lote (vía DatabaseHelper)
                // ============================================================
                string queryGuardar = @"SELECT public.guardar_calidad_por_lote(
            @ids, @idRef, @semaforo, @destino, @fEnvio, @fLlegada, @se, @resultado, @obs, @usr)";

                var parametersGuardar = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@ids", NpgsqlTypes.NpgsqlDbType.Array | NpgsqlTypes.NpgsqlDbType.Integer)
                { Value = idsEntradaLote },
            new NpgsqlParameter("@idRef", NpgsqlTypes.NpgsqlDbType.Integer)
                { Value = currentIdCalidad > 0 ? (object)currentIdCalidad : DBNull.Value },
            new NpgsqlParameter("@semaforo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = semaforo },
            new NpgsqlParameter("@destino", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = cmbDestinoCalidad.Text },
            new NpgsqlParameter("@fEnvio", NpgsqlTypes.NpgsqlDbType.Date) { Value = dtpFechaEnvioCalidad.Value.Date },
            new NpgsqlParameter("@fLlegada", NpgsqlTypes.NpgsqlDbType.Date)
                { Value = fechaLlegada.HasValue ? (object)fechaLlegada.Value : DBNull.Value },
            new NpgsqlParameter("@se", NpgsqlTypes.NpgsqlDbType.Varchar)
                { Value = string.IsNullOrEmpty(txtSECalidad.Text) ? (object)DBNull.Value : txtSECalidad.Text },
            new NpgsqlParameter("@resultado", NpgsqlTypes.NpgsqlDbType.Varchar)
                { Value = string.IsNullOrEmpty(txtResultadoCalidad.Text) ? (object)DBNull.Value : txtResultadoCalidad.Text },
            new NpgsqlParameter("@obs", NpgsqlTypes.NpgsqlDbType.Text)
                { Value = string.IsNullOrEmpty(txtObservacionesCalidad.Text) ? (object)DBNull.Value : txtObservacionesCalidad.Text },
            new NpgsqlParameter("@usr", NpgsqlTypes.NpgsqlDbType.Integer) { Value = ID_usuario_var }
                };

                int entradasGuardadas = dbHelper.ExecuteScalarInt(queryGuardar, parametersGuardar);

                if (entradasGuardadas < 0)
                {
                    MetroMessageBox.Show(this, "Error al guardar calidad por lote. Revise el log.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ============================================================
                // 4) Mensaje de éxito
                // ============================================================
                MetroMessageBox.Show(this,
                    $"✅ Datos guardados y sincronizados por lote.\n\n" +
                    $"📦 Lote: {ObtenerLoteSeleccionado()}\n" +
                    $"🔗 {entradasGuardadas} entrada(s) actualizada(s) en calidad_registros y materia_prima_entrada.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 5) Recargar
                CargarDatosCalidad();
                CargarEntradas_MP();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Devuelve el array de id_entrada que pertenecen al lote seleccionado actualmente.
        /// </summary>
        private int[] ObtenerIdsEntradaDelLoteSeleccionado()
        {
            if (gridCalidad.CurrentRow == null) return null;

            object valor = gridCalidad.CurrentRow.Cells["ids_entrada_lote"].Value;

            if (valor == null || valor == DBNull.Value) return null;

            // Npgsql devuelve arrays como int[]
            if (valor is int[] arr) return arr;

            // Fallback: si viene como List<int>
            if (valor is List<int> lista) return lista.ToArray();

            // Fallback: si viene como string "1,2,3"
            if (valor is string s)
            {
                return s.Split(',')
                        .Select(x => int.TryParse(x.Trim(), out int n) ? n : 0)
                        .Where(n => n > 0)
                        .ToArray();
            }

            return null;
        }

        /// <summary>
        /// Devuelve el lote de la fila seleccionada.
        /// </summary>
        private string ObtenerLoteSeleccionado()
        {
            if (gridCalidad.CurrentRow == null) return "";
            return gridCalidad.CurrentRow.Cells["lote"].Value?.ToString() ?? "";
        }

        private void SeleccionarFilaCalidadPorId(int idEntrada)
        {
            foreach (DataGridViewRow row in gridCalidad.Rows)
            {
                if (row.Cells["id_entrada"].Value != null && Convert.ToInt32(row.Cells["id_entrada"].Value) == idEntrada)
                {
                    gridCalidad.ClearSelection();
                    row.Selected = true;
                    gridCalidad.FirstDisplayedScrollingRowIndex = row.Index;
                    GridCalidad_CellClick(gridCalidad, new DataGridViewCellEventArgs(0, row.Index));
                    break;
                }
            }
        }

        private void BtnAgregarPesticidaCalidad_Click(object sender, EventArgs e)
        {
            if (currentIdCalidad <= 0)
            {
                MetroMessageBox.Show(this, "Primero guarde los datos del lote.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var form = new PesticidaFormCalidad())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string query = @"
                    INSERT INTO calidad_pesticidas (
                        id_calidad,
                        nombre,
                        limite_mexico,
                        limite_usa,
                        resultado,
                        tipo_pesticida
                    ) VALUES (
                        @idCalidad,
                        @nombre,
                        @limiteMexico,
                        @limiteUSA,
                        @resultado,
                        @tipoPesticida
                    )";

                        var parameters = new NpgsqlParameter[]
                        {
                    new NpgsqlParameter("@idCalidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = currentIdCalidad },
                    new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = form.Nombre },
                    new NpgsqlParameter("@limiteMexico", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = form.LimiteMexico },
                    new NpgsqlParameter("@limiteUSA", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = form.LimiteUSA },
                    new NpgsqlParameter("@resultado", NpgsqlTypes.NpgsqlDbType.Numeric)
                        { Value = form.Resultado.HasValue ? (object)form.Resultado.Value : DBNull.Value },
                    new NpgsqlParameter("@tipoPesticida", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = form.TipoPesticida }
                        };

                        // ✅ Usar sin reintentos: INSERT no idempotente
                        int result = dbHelper.ExecuteNonQuerySinReintentos(query, parameters);

                        if (result > 0)
                        {
                            CargarPesticidasCalidad(currentIdCalidad);

                            int propagadas = PropagarPesticidasPorLote();
                            MetroMessageBox.Show(this,
                                MensajeExitoPesticidas(propagadas),
                                propagadas < 0 ? "Advertencia" : "Éxito",
                                MessageBoxButtons.OK,
                                propagadas < 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
                        }
                        else if (result == 0)
                        {
                            MetroMessageBox.Show(this, "No se insertó ningún registro. Verifique los datos.",
                                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            MetroMessageBox.Show(this, "Error al agregar pesticida. Revise el log.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MetroMessageBox.Show(this, $"Error al agregar pesticida: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnGuardarPesticidaCalidad_Click(object sender, EventArgs e)
        {
            if (gridPesticidasCalidad.DataSource == null || gridPesticidasCalidad.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay pesticidas para guardar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DataTable dt = (DataTable)gridPesticidasCalidad.DataSource;
                List<(string query, NpgsqlParameter[] parameters)> comandos =
                    new List<(string, NpgsqlParameter[])>();

                foreach (DataRow row in dt.Rows)
                {
                    if (row.RowState == DataRowState.Modified)
                    {
                        int idPesticida = Convert.ToInt32(row["id_pesticida"]);
                        string query = @"
                    UPDATE calidad_pesticidas
                    SET 
                        nombre = @nombre,
                        limite_mexico = @limiteMexico,
                        limite_usa = @limiteUSA,
                        resultado = @resultado,
                        tipo_pesticida = @tipoPesticida
                    WHERE id_pesticida = @idPesticida";

                        var parameters = new NpgsqlParameter[]
                        {
                    new NpgsqlParameter("@idPesticida", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idPesticida },
                    new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar)
                        { Value = row["nombre"] != DBNull.Value ? row["nombre"] : (object)DBNull.Value },
                    new NpgsqlParameter("@limiteMexico", NpgsqlTypes.NpgsqlDbType.Varchar)
                        { Value = row["limite_mexico"] != DBNull.Value ? row["limite_mexico"] : (object)DBNull.Value },
                    new NpgsqlParameter("@limiteUSA", NpgsqlTypes.NpgsqlDbType.Varchar)
                        { Value = row["limite_usa"] != DBNull.Value ? row["limite_usa"] : (object)DBNull.Value },
                    new NpgsqlParameter("@resultado", NpgsqlTypes.NpgsqlDbType.Numeric)
                        { Value = row["resultado"] != DBNull.Value ? row["resultado"] : (object)DBNull.Value },
                    new NpgsqlParameter("@tipoPesticida", NpgsqlTypes.NpgsqlDbType.Varchar)
                        { Value = row["tipo_pesticida"] != DBNull.Value ? row["tipo_pesticida"] : (object)DBNull.Value }
                        };

                        comandos.Add((query, parameters));
                    }
                }

                if (comandos.Count == 0)
                {
                    MetroMessageBox.Show(this, "No se detectaron cambios.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // ✅ Ejecutar todo en una transacción usando DatabaseHelper
                if (!dbHelper.ExecuteInTransaction(comandos, out string errorTransaccion))
                {
                    MetroMessageBox.Show(this,
                        $"Error al guardar pesticidas:\n\n{errorTransaccion}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Recargar pesticidas del registro seleccionado
                CargarPesticidasCalidad(currentIdCalidad);

                // ✅ Propagar y reportar
                int propagadas = PropagarPesticidasPorLote();

                string mensaje = $"✅ {comandos.Count} pesticida(s) actualizado(s).\n\n" +
                                 (propagadas > 0
                                     ? $"🔗 Sincronizado en {propagadas} entrada(s) adicional(es) del lote."
                                     : propagadas == 0
                                         ? "ℹ️ No había otras entradas del mismo lote."
                                         : "⚠️ Hubo un problema al sincronizar el resto del lote.");

                MetroMessageBox.Show(this, mensaje,
                    propagadas < 0 ? "Advertencia" : "Éxito",
                    MessageBoxButtons.OK,
                    propagadas < 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar pesticidas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminarPesticidaCalidad_Click(object sender, EventArgs e)
        {
            if (gridPesticidasCalidad.SelectedRows.Count == 0)
            {
                MetroMessageBox.Show(this, "Seleccione un pesticida para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idPesticida = Convert.ToInt32(gridPesticidasCalidad.SelectedRows[0].Cells["id_pesticida"].Value);
            string nombre = gridPesticidasCalidad.SelectedRows[0].Cells["nombre"].Value?.ToString() ?? "";

            var result = MetroMessageBox.Show(this,
                $"¿Está seguro de eliminar el pesticida '{nombre}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM calidad_pesticidas WHERE id_pesticida = @idPesticida";
                    var parameters = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@idPesticida", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idPesticida }
                    };

                    int resultDelete = dbHelper.ExecuteNonQuery(query, parameters);

                    if (resultDelete > 0)
                    {
                        CargarPesticidasCalidad(currentIdCalidad);

                        int propagadas = PropagarPesticidasPorLote();
                        MetroMessageBox.Show(this,
                            MensajeExitoPesticidas(propagadas),
                            propagadas < 0 ? "Advertencia" : "Éxito",
                            MessageBoxButtons.OK,
                            propagadas < 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
                    }
                    else if (resultDelete == 0)
                    {
                        MetroMessageBox.Show(this, "El pesticida ya no existía en la base de datos.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "Error al eliminar pesticida. Revise el log.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MetroMessageBox.Show(this, $"Error al eliminar pesticida: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        /// <summary>
        /// Propaga los pesticidas del lote seleccionado a TODAS las entradas del mismo lote.
        /// Usa la función SQL public.propagar_pesticidas_por_lote() vía DatabaseHelper.
        /// </summary>
        /// <returns>
        /// Número de entradas actualizadas (sin contar la de referencia).
        /// Devuelve -1 si hubo error.
        /// </returns>
        private int PropagarPesticidasPorLote()
        {
            if (currentIdEntradaCalidad <= 0)
                return 0;

            try
            {
                string query = "SELECT public.propagar_pesticidas_por_lote(@idEntrada, @usr)";

                var parameters = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@idEntrada", NpgsqlTypes.NpgsqlDbType.Integer)
                { Value = currentIdEntradaCalidad },
            new NpgsqlParameter("@usr", NpgsqlTypes.NpgsqlDbType.Integer)
                { Value = ID_usuario_var }
                };

                return dbHelper.ExecuteScalarInt(query, parameters);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this,
                    $"⚠️ Error al propagar pesticidas por lote: {ex.Message}",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return -1;
            }
        }
        /// <summary>
        /// Genera el mensaje de éxito según el resultado de la propagación.
        /// </summary>
        private string MensajeExitoPesticidas(int propagadas)
        {
            if (propagadas < 0)
                return "⚠️ El pesticida se guardó, pero hubo un problema al sincronizar el resto del lote.\n\nRevise manualmente las otras entradas.";

            if (propagadas == 0)
                return "✅ Pesticida guardado (no había otras entradas del mismo lote).";

            return $"✅ Pesticida guardado y sincronizado en {propagadas} entrada(s) adicional(es) del lote.";
        }

        private void BtnExportarExcelCalidad_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = "Exportar Reporte de Calidad";
                saveFileDialog.FileName = $"Reporte_Calidad_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("Calidad");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("REPORTE CALIDAD");

                        // ===== TÍTULO =====
                        worksheet.Cells["A1"].Value = "📋 REPORTE DE CALIDAD - ENTRADAS DE MANZANA";
                        worksheet.Cells["A1:O1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 18;
                        worksheet.Cells["A1"].Style.Font.Bold = true;
                        worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                        worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Row(1).Height = 35;

                        // ===== SUBTÍTULO =====
                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Usuario: {nom_empledo}";
                        worksheet.Cells["A2:O2"].Merge = true;
                        worksheet.Cells["A2"].Style.Font.Size = 10;
                        worksheet.Cells["A2"].Style.Font.Italic = true;

                        // ===== ENCABEZADOS =====
                        int rowHeader = 4;
                        string[] headers = {
                    "FECHA DE INGRESO A PLANTA", "# DE CAJONES", "LOTE", "PRODUCTOR",
                    "SEMAFORO", "DESTINO", "FECHA ENVIO DE MUESTRA",
                    "SE", "RESULTADO", "OBSERVACIONES", "PESTICIDAS",
                    "LIMITE MEXICO", "LIMITE USA", "RESULTADO", "TIPO DE PESTICIDAS"
                };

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
                        worksheet.Row(rowHeader).Height = 35;

                        // ===== DATOS - USAR LA VISTA =====
                        int rowData = rowHeader + 1;

                        string query = @"
                    SELECT 
                        id_entrada,
                        fecha_entrada,
                        entrada_cajones,
                        lote,
                        productor,
                        semaforo,
                        destino,
                        fecha_envio_muestra,
                        se,
                        resultado,
                        observaciones,
                        pesticidas
                    FROM v_calidad_reporte_excel
                    ORDER BY fecha_entrada DESC, id_entrada DESC";

                        DataTable dt = dbHelper.ExecuteSelectQuery(query);

                        if (dt == null || dt.Rows.Count == 0)
                        {
                            MetroMessageBox.Show(this, "No hay datos para exportar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        if (!dt.Columns.Contains("pesticidas"))
                        {
                            dt.Columns.Add("pesticidas", typeof(string));
                            foreach (DataRow row in dt.Rows)
                            {
                                row["pesticidas"] = "[]";
                            }
                        }

                        foreach (DataRow row in dt.Rows)
                        {
                            // Obtener los datos del lote
                            DateTime fechaEntrada = Convert.ToDateTime(row["fecha_entrada"]);
                            int cajones = Convert.ToInt32(row["entrada_cajones"]);
                            string lote = row["lote"]?.ToString() ?? "";
                            string productor = row["productor"]?.ToString() ?? "";
                            string semaforo = row["semaforo"]?.ToString() ?? "EN ESPERA DE ANALISIS";
                            string destino = row["destino"]?.ToString() ?? "NACIONAL";
                            DateTime? fechaEnvio = row["fecha_envio_muestra"] != DBNull.Value ? Convert.ToDateTime(row["fecha_envio_muestra"]) : (DateTime?)null;
                            string se = row["se"]?.ToString() ?? "";
                            string resultado = row["resultado"]?.ToString() ?? "";
                            string observaciones = row["observaciones"]?.ToString() ?? "";

                            string pesticidasJson = row["pesticidas"]?.ToString() ?? "[]";
                            List<PesticidaJsonCalidad> pesticidas = null;

                            try
                            {
                                pesticidas = Newtonsoft.Json.JsonConvert.DeserializeObject<List<PesticidaJsonCalidad>>(pesticidasJson);
                            }
                            catch
                            {
                                pesticidas = new List<PesticidaJsonCalidad>();
                            }

                            // ✅ SI HAY PESTICIDAS: una fila por cada pesticida
                            if (pesticidas != null && pesticidas.Count > 0)
                            {
                                for (int p = 0; p < pesticidas.Count; p++)
                                {
                                    int rowPesticida = rowData + p;

                                    // Aplicar bordes a TODAS las celdas de esta fila
                                    for (int col = 1; col <= 15; col++)
                                    {
                                        worksheet.Cells[rowPesticida, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                    }

                                    // Columna 1: Fecha
                                    worksheet.Cells[rowPesticida, 1].Value = fechaEntrada;
                                    worksheet.Cells[rowPesticida, 1].Style.Numberformat.Format = "dd/MM/yyyy";
                                    worksheet.Cells[rowPesticida, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                    // Columna 2: Cajones
                                    worksheet.Cells[rowPesticida, 2].Value = cajones;
                                    worksheet.Cells[rowPesticida, 2].Style.Numberformat.Format = "#,##0";
                                    worksheet.Cells[rowPesticida, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                    // Columna 3: Lote
                                    if (int.TryParse(lote, out int loteNumero))
                                    {
                                        worksheet.Cells[rowPesticida, 3].Value = loteNumero;
                                        worksheet.Cells[rowPesticida, 3].Style.Numberformat.Format = "0";
                                    }
                                    else
                                    {
                                        worksheet.Cells[rowPesticida, 3].Value = lote;
                                    }
                                    worksheet.Cells[rowPesticida, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                    // Columna 4: Productor
                                    worksheet.Cells[rowPesticida, 4].Value = productor;
                                    worksheet.Cells[rowPesticida, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

                                    // Columna 5: Semáforo - ✅ MODIFICADO
                                    var cellSemaforo = worksheet.Cells[rowPesticida, 5];
                                    cellSemaforo.Value = semaforo;
                                    cellSemaforo.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                    cellSemaforo.Style.Font.Bold = true;

                                    if (semaforo.ToUpper().Contains("ROJO"))
                                    {
                                        cellSemaforo.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cellSemaforo.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 200, 200));
                                        cellSemaforo.Style.Font.Color.SetColor(Color.DarkRed);
                                    }
                                    // ✅ NUEVO: SIN ANÁLISIS (Color Gris)
                                    else if (semaforo.ToUpper().Contains("SIN ANÁLISIS"))
                                    {
                                        cellSemaforo.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cellSemaforo.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(220, 220, 220));
                                        cellSemaforo.Style.Font.Color.SetColor(Color.Gray);
                                        cellSemaforo.Style.Font.Italic = true;
                                    }
                                    // ❌ ELIMINADO: BLOQUE NARANJA
                                    // else if (semaforo.ToUpper().Contains("NARANJA")) { ... }
                                    else if (semaforo.ToUpper().Contains("AMARILLO"))
                                    {
                                        cellSemaforo.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cellSemaforo.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 200));
                                        cellSemaforo.Style.Font.Color.SetColor(Color.FromArgb(184, 134, 11));
                                    }
                                    else if (semaforo.ToUpper().Contains("EN ESPERA"))
                                    {
                                        cellSemaforo.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cellSemaforo.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(200, 200, 255));
                                        cellSemaforo.Style.Font.Color.SetColor(Color.DarkBlue);
                                        cellSemaforo.Style.Font.Italic = true;
                                    }
                                    else // Verde
                                    {
                                        cellSemaforo.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cellSemaforo.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(200, 255, 200));
                                        cellSemaforo.Style.Font.Color.SetColor(Color.DarkGreen);
                                    }

                                    // Columna 6: Destino
                                    worksheet.Cells[rowPesticida, 6].Value = destino;
                                    worksheet.Cells[rowPesticida, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                    // Columna 7: Fecha envío muestra
                                    if (fechaEnvio.HasValue)
                                    {
                                        worksheet.Cells[rowPesticida, 7].Value = fechaEnvio.Value;
                                        worksheet.Cells[rowPesticida, 7].Style.Numberformat.Format = "dd/MM/yyyy";
                                    }
                                    worksheet.Cells[rowPesticida, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                    // Columna 8: SE
                                    worksheet.Cells[rowPesticida, 8].Value = se;
                                    worksheet.Cells[rowPesticida, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                    // Columna 9: Resultado
                                    worksheet.Cells[rowPesticida, 9].Value = resultado;
                                    worksheet.Cells[rowPesticida, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                    // Columna 10: Observaciones
                                    worksheet.Cells[rowPesticida, 10].Value = observaciones;
                                    worksheet.Cells[rowPesticida, 10].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

                                    // Columna 11: Nombre del pesticida
                                    worksheet.Cells[rowPesticida, 11].Value = pesticidas[p].nombre ?? "";
                                    worksheet.Cells[rowPesticida, 11].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

                                    // Columna 12: Límite México
                                    worksheet.Cells[rowPesticida, 12].Value = pesticidas[p].limite_mexico ?? "";
                                    worksheet.Cells[rowPesticida, 12].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                    // Columna 13: Límite USA
                                    worksheet.Cells[rowPesticida, 13].Value = pesticidas[p].limite_usa ?? "";
                                    worksheet.Cells[rowPesticida, 13].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                    // Columna 14: Resultado del pesticida
                                    if (pesticidas[p].resultado.HasValue)
                                    {
                                        worksheet.Cells[rowPesticida, 14].Value = pesticidas[p].resultado.Value;
                                        worksheet.Cells[rowPesticida, 14].Style.Numberformat.Format = "#,##0.000";
                                    }
                                    worksheet.Cells[rowPesticida, 14].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                    // Columna 15: Tipo de pesticida
                                    worksheet.Cells[rowPesticida, 15].Value = pesticidas[p].tipo_pesticida ?? "";
                                    worksheet.Cells[rowPesticida, 15].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                }

                                rowData += pesticidas.Count;
                            }
                            else
                            {
                                // ✅ SIN PESTICIDAS: una sola fila con campos vacíos
                                int rowSinPesticidas = rowData;

                                // Aplicar bordes a TODAS las celdas de esta fila
                                for (int col = 1; col <= 15; col++)
                                {
                                    worksheet.Cells[rowSinPesticidas, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                }

                                // Columna 1: Fecha
                                worksheet.Cells[rowSinPesticidas, 1].Value = fechaEntrada;
                                worksheet.Cells[rowSinPesticidas, 1].Style.Numberformat.Format = "dd/MM/yyyy";
                                worksheet.Cells[rowSinPesticidas, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                // Columna 2: Cajones
                                worksheet.Cells[rowSinPesticidas, 2].Value = cajones;
                                worksheet.Cells[rowSinPesticidas, 2].Style.Numberformat.Format = "#,##0";
                                worksheet.Cells[rowSinPesticidas, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                // Columna 3: Lote
                                if (int.TryParse(lote, out int loteNumero))
                                {
                                    worksheet.Cells[rowSinPesticidas, 3].Value = loteNumero;
                                    worksheet.Cells[rowSinPesticidas, 3].Style.Numberformat.Format = "0";
                                }
                                else
                                {
                                    worksheet.Cells[rowSinPesticidas, 3].Value = lote;
                                }
                                worksheet.Cells[rowSinPesticidas, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                // Columna 4: Productor
                                worksheet.Cells[rowSinPesticidas, 4].Value = productor;
                                worksheet.Cells[rowSinPesticidas, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

                                // Columna 5: Semáforo - ✅ MODIFICADO
                                var cellSemaforo = worksheet.Cells[rowSinPesticidas, 5];
                                cellSemaforo.Value = semaforo;
                                cellSemaforo.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                cellSemaforo.Style.Font.Bold = true;

                                if (semaforo.ToUpper().Contains("ROJO"))
                                {
                                    cellSemaforo.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    cellSemaforo.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 200, 200));
                                    cellSemaforo.Style.Font.Color.SetColor(Color.DarkRed);
                                }
                                // ✅ NUEVO: SIN ANÁLISIS (Color Gris)
                                else if (semaforo.ToUpper().Contains("SIN ANÁLISIS"))
                                {
                                    cellSemaforo.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    cellSemaforo.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(220, 220, 220));
                                    cellSemaforo.Style.Font.Color.SetColor(Color.Gray);
                                    cellSemaforo.Style.Font.Italic = true;
                                }
                                // ❌ ELIMINADO: BLOQUE NARANJA
                                // else if (semaforo.ToUpper().Contains("NARANJA")) { ... }
                                else if (semaforo.ToUpper().Contains("AMARILLO"))
                                {
                                    cellSemaforo.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    cellSemaforo.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 200));
                                    cellSemaforo.Style.Font.Color.SetColor(Color.FromArgb(184, 134, 11));
                                }
                                else if (semaforo.ToUpper().Contains("EN ESPERA"))
                                {
                                    cellSemaforo.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    cellSemaforo.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(200, 200, 255));
                                    cellSemaforo.Style.Font.Color.SetColor(Color.DarkBlue);
                                    cellSemaforo.Style.Font.Italic = true;
                                }
                                else // Verde
                                {
                                    cellSemaforo.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    cellSemaforo.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(200, 255, 200));
                                    cellSemaforo.Style.Font.Color.SetColor(Color.DarkGreen);
                                }

                                // Columna 6: Destino
                                worksheet.Cells[rowSinPesticidas, 6].Value = destino;
                                worksheet.Cells[rowSinPesticidas, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                // Columna 7: Fecha envío muestra
                                if (fechaEnvio.HasValue)
                                {
                                    worksheet.Cells[rowSinPesticidas, 7].Value = fechaEnvio.Value;
                                    worksheet.Cells[rowSinPesticidas, 7].Style.Numberformat.Format = "dd/MM/yyyy";
                                }
                                worksheet.Cells[rowSinPesticidas, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                // Columna 8: SE
                                worksheet.Cells[rowSinPesticidas, 8].Value = se;
                                worksheet.Cells[rowSinPesticidas, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                // Columna 9: Resultado
                                worksheet.Cells[rowSinPesticidas, 9].Value = resultado;
                                worksheet.Cells[rowSinPesticidas, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                // Columna 10: Observaciones
                                worksheet.Cells[rowSinPesticidas, 10].Value = observaciones;
                                worksheet.Cells[rowSinPesticidas, 10].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

                                // Columnas 11-15 vacías (ya tienen bordes aplicados arriba)
                                for (int col = 11; col <= 15; col++)
                                {
                                    worksheet.Cells[rowSinPesticidas, col].Value = "";
                                }

                                rowData++;
                            }
                        }

                        // ===== LEYENDA DEL SEMÁFORO =====
                        int rowLegend = rowData + 2;
                        worksheet.Cells[$"A{rowLegend}"].Value = "📊 LEYENDA DEL SEMÁFORO";
                        worksheet.Cells[$"A{rowLegend}:O{rowLegend}"].Merge = true;
                        worksheet.Cells[$"A{rowLegend}"].Style.Font.Bold = true;
                        worksheet.Cells[$"A{rowLegend}"].Style.Font.Size = 14;

                        rowLegend++;
                        worksheet.Cells[$"A{rowLegend}"].Value = "🟢 VERDE";
                        worksheet.Cells[$"A{rowLegend}"].Style.Font.Bold = true;
                        worksheet.Cells[$"A{rowLegend}"].Style.Font.Color.SetColor(Color.DarkGreen);
                        worksheet.Cells[$"B{rowLegend}"].Value = "Pesticidas permitidos dentro de límite.";
                        worksheet.Cells[$"A{rowLegend}:B{rowLegend}"].Merge = true;

                        rowLegend++;
                        worksheet.Cells[$"A{rowLegend}"].Value = "🟡 AMARILLO";
                        worksheet.Cells[$"A{rowLegend}"].Style.Font.Bold = true;
                        worksheet.Cells[$"A{rowLegend}"].Style.Font.Color.SetColor(Color.FromArgb(184, 134, 11));
                        worksheet.Cells[$"B{rowLegend}"].Value = "Pesticidas permitidos fuera de límite.";
                        worksheet.Cells[$"A{rowLegend}:B{rowLegend}"].Merge = true;

                        rowLegend++;
                        worksheet.Cells[$"A{rowLegend}"].Value = "🔴 ROJO";
                        worksheet.Cells[$"A{rowLegend}"].Style.Font.Bold = true;
                        worksheet.Cells[$"A{rowLegend}"].Style.Font.Color.SetColor(Color.DarkRed);
                        worksheet.Cells[$"B{rowLegend}"].Value = "Pesticidas no permitidos.";
                        worksheet.Cells[$"A{rowLegend}:B{rowLegend}"].Merge = true;

                        // ✅ NUEVA ENTRADA EN LA LEYENDA: SIN ANÁLISIS
                        rowLegend++;
                        worksheet.Cells[$"A{rowLegend}"].Value = "⚪ SIN ANÁLISIS";
                        worksheet.Cells[$"A{rowLegend}"].Style.Font.Bold = true;
                        worksheet.Cells[$"A{rowLegend}"].Style.Font.Color.SetColor(Color.Gray);
                        worksheet.Cells[$"A{rowLegend}"].Style.Font.Italic = true;
                        worksheet.Cells[$"B{rowLegend}"].Value = "Lote sin análisis de calidad.";
                        worksheet.Cells[$"A{rowLegend}:B{rowLegend}"].Merge = true;

                        rowLegend++;
                        worksheet.Cells[$"A{rowLegend}"].Value = "⏳ EN ESPERA DE ANALISIS";
                        worksheet.Cells[$"A{rowLegend}"].Style.Font.Bold = true;
                        worksheet.Cells[$"A{rowLegend}"].Style.Font.Color.SetColor(Color.DarkBlue);
                        worksheet.Cells[$"A{rowLegend}"].Style.Font.Italic = true;
                        worksheet.Cells[$"B{rowLegend}"].Value = "Muestra en proceso de análisis.";
                        worksheet.Cells[$"A{rowLegend}:B{rowLegend}"].Merge = true;

                        // ===== AJUSTAR COLUMNAS =====
                        worksheet.Cells.AutoFitColumns();

                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroMessageBox.Show(this, "✅ Reporte exportado correctamente a Excel.", "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void NotificarCambioMateriaPrima()
        {
            CargarDatosCalidad();
        }

        #endregion

        #region ===== CLASE AUXILIAR PARA JSON =====

        private class PesticidaJsonCalidad
        {
            public int id_pesticida { get; set; }
            public string nombre { get; set; }
            public string limite_mexico { get; set; }
            public string limite_usa { get; set; }
            public decimal? resultado { get; set; }
            public string tipo_pesticida { get; set; }
        }

        #endregion

        private void chk_llegada_muestra_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_llegada_muestra.Checked)
            {
                dtpFechaLlegadaCalidad.Enabled = true;
                // Si no tiene fecha, poner la fecha actual
                if (dtpFechaLlegadaCalidad.Value == DateTime.MinValue)
                {
                    dtpFechaLlegadaCalidad.Value = DateTime.Now;
                }
            }
            else
            {
                dtpFechaLlegadaCalidad.Enabled = false;
                dtpFechaLlegadaCalidad.Value = DateTime.Now;
            }
        }

        // ================================================================
        // FORMULARIO: PesticidaFormCalidad (para agregar pesticidas)
        // ================================================================
        public class PesticidaFormCalidad : MetroForm
        {
            public string Nombre { get; private set; }
            public string LimiteMexico { get; private set; }
            public string LimiteUSA { get; private set; }
            public decimal? Resultado { get; private set; }
            public string TipoPesticida { get; private set; }

            private MetroFramework.Controls.MetroTextBox txtNombre;
            private MetroFramework.Controls.MetroTextBox txtLimiteMexico;
            private MetroFramework.Controls.MetroTextBox txtLimiteUSA;
            private MetroFramework.Controls.MetroTextBox txtResultado;
            private MetroFramework.Controls.MetroComboBox cmbTipo;
            private MetroFramework.Controls.MetroButton btnOk;
            private MetroFramework.Controls.MetroButton btnCancel;

            public PesticidaFormCalidad()
            {
                InitializeComponent();
            }

            private void InitializeComponent()
            {
                this.Text = "Agregar Pesticida";
                this.Size = new System.Drawing.Size(400, 320);
                this.StartPosition = FormStartPosition.CenterParent;
                this.Style = MetroFramework.MetroColorStyle.Blue;
                this.Resizable = false;

                var lblNombre = new MetroFramework.Controls.MetroLabel
                {
                    Text = "Nombre del Pesticida:",
                    Location = new System.Drawing.Point(20, 60),
                    Size = new System.Drawing.Size(150, 20)
                };

                txtNombre = new MetroFramework.Controls.MetroTextBox
                {
                    Location = new System.Drawing.Point(20, 85),
                    Size = new System.Drawing.Size(340, 23),
                    WaterMark = "Ej: Chlorpyrifos, Dimethoate..."
                };

                var lblLimiteMexico = new MetroFramework.Controls.MetroLabel
                {
                    Text = "Límite México (o N/A):",
                    Location = new System.Drawing.Point(20, 110),
                    Size = new System.Drawing.Size(150, 20)
                };

                txtLimiteMexico = new MetroFramework.Controls.MetroTextBox
                {
                    Location = new System.Drawing.Point(20, 135),
                    Size = new System.Drawing.Size(160, 23),
                    WaterMark = "Ej: 0.01 o N/A"
                };

                var lblLimiteUSA = new MetroFramework.Controls.MetroLabel
                {
                    Text = "Límite USA (o N/A):",
                    Location = new System.Drawing.Point(200, 110),
                    Size = new System.Drawing.Size(150, 20)
                };

                txtLimiteUSA = new MetroFramework.Controls.MetroTextBox
                {
                    Location = new System.Drawing.Point(200, 135),
                    Size = new System.Drawing.Size(160, 23),
                    WaterMark = "Ej: 0.01 o N/A"
                };

                var lblResultado = new MetroFramework.Controls.MetroLabel
                {
                    Text = "Resultado:",
                    Location = new System.Drawing.Point(20, 160),
                    Size = new System.Drawing.Size(150, 20)
                };

                txtResultado = new MetroFramework.Controls.MetroTextBox
                {
                    Location = new System.Drawing.Point(20, 185),
                    Size = new System.Drawing.Size(160, 23),
                    WaterMark = "Ej: 0.016"
                };

                var lblTipo = new MetroFramework.Controls.MetroLabel
                {
                    Text = "Tipo de Pesticida:",
                    Location = new System.Drawing.Point(200, 160),
                    Size = new System.Drawing.Size(150, 20)
                };

                cmbTipo = new MetroFramework.Controls.MetroComboBox
                {
                    Location = new System.Drawing.Point(200, 185),
                    Size = new System.Drawing.Size(160, 29),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmbTipo.Items.AddRange(new object[] { "SISTEMICO", "CONTACTO", "SISTEMICO y CONTACTO" });

                btnOk = new MetroFramework.Controls.MetroButton
                {
                    Text = "✅ Guardar",
                    Location = new System.Drawing.Point(180, 255),
                    Size = new System.Drawing.Size(90, 30),
                    Style = MetroFramework.MetroColorStyle.Green
                };
                btnOk.Click += BtnOk_Click;

                btnCancel = new MetroFramework.Controls.MetroButton
                {
                    Text = "❌ Cancelar",
                    Location = new System.Drawing.Point(280, 255),
                    Size = new System.Drawing.Size(90, 30),
                    Style = MetroFramework.MetroColorStyle.Red
                };
                btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

                this.Controls.AddRange(new Control[] {
                lblNombre, txtNombre,
                lblLimiteMexico, txtLimiteMexico,
                lblLimiteUSA, txtLimiteUSA,
                lblResultado, txtResultado,
                lblTipo, cmbTipo,
                btnOk, btnCancel
            });
            }

            private void BtnOk_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MetroMessageBox.Show(this, "Ingrese el nombre del pesticida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                if (cmbTipo.SelectedIndex < 0)
                {
                    MetroMessageBox.Show(this, "Seleccione el tipo de pesticida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbTipo.Focus();
                    return;
                }

                Nombre = txtNombre.Text.Trim();
                LimiteMexico = string.IsNullOrWhiteSpace(txtLimiteMexico.Text) ? "---" : txtLimiteMexico.Text.Trim();
                LimiteUSA = string.IsNullOrWhiteSpace(txtLimiteUSA.Text) ? "---" : txtLimiteUSA.Text.Trim();

                if (!string.IsNullOrWhiteSpace(txtResultado.Text))
                {
                    if (decimal.TryParse(txtResultado.Text, out decimal res))
                        Resultado = res;
                    else
                        Resultado = null;
                }

                TipoPesticida = cmbTipo.Text;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void checkFiltrarProductorCalidad_CheckedChanged(object sender, EventArgs e)
        {
            txtFiltroProductorCalidad.Enabled = checkFiltrarProductorCalidad.Checked;
            if (!checkFiltrarProductorCalidad.Checked)
            {
                txtFiltroProductorCalidad.Clear();
                AplicarFiltrosCalidad();
            }
        }

        private void txtFiltroProductorCalidad_TextChanged(object sender, EventArgs e)
        {
            if (checkFiltrarProductorCalidad.Checked)
                AplicarFiltrosCalidad();
        }
        // ===== CARGAR ADEUDOS INDUSTRIAL (v_adeudo_cajones_industrial_por_logo) =====
        public void CargarAdeudosIndustrial()
        {
            try
            {
                string query = @"
            SELECT 
                id_productor,
                productor,
                logo,
                ""Cajones Picolargo"" AS ""Cajones Picolargo"",
                ""Cajones ajenos""    AS ""Cajones ajenos""
            FROM public.v_adeudo_cajones_industrial_por_logo
            ORDER BY productor ASC, logo ASC";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                // ✅ Guardamos la copia base SIEMPRE (incluso si viene vacía)
                dtAdeudosIndustrialBase = dt ?? CrearDataTableAdeudosVacio();

                if (dtAdeudosIndustrialBase.Rows.Count == 0)
                {
                    // Si no hay datos, agregamos la fila de "Sin adeudos"
                    DataRow emptyRow = dtAdeudosIndustrialBase.NewRow();
                    emptyRow["id_productor"] = 0;
                    emptyRow["productor"] = "📭 Sin adeudos registrados";
                    emptyRow["logo"] = "";
                    emptyRow["Cajones Picolargo"] = 0;
                    emptyRow["Cajones ajenos"] = 0;
                    dtAdeudosIndustrialBase.Rows.Add(emptyRow);
                }

                // ✅ Asignamos una COPIA al grid (no la base directamente)
                grid_Adeudos_industrial.DataSource = dtAdeudosIndustrialBase.Copy();
                ConfigurarGridAdeudosIndustrial();

                if (grid_Adeudos_industrial.Columns.Contains("id_productor"))
                    grid_Adeudos_industrial.Columns["id_productor"].Visible = false;

                // ✅ Reaplicar el filtro actual si hay texto en el buscador
                if (!string.IsNullOrWhiteSpace(txtBuscar_MP.Text) &&
                    metroTabControl1.SelectedTab == tabPage4)
                {
                    FiltrarGridAdeudosIndustrial(txtBuscar_MP.Text.Trim());
                }

                grid_Adeudos_industrial.ClearSelection();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar adeudos industrial: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ Helper para crear el DataTable vacío con la estructura correcta
        private DataTable CrearDataTableAdeudosVacio()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("id_productor", typeof(int));
            dt.Columns.Add("productor", typeof(string));
            dt.Columns.Add("logo", typeof(string));
            dt.Columns.Add("Cajones Picolargo", typeof(int));
            dt.Columns.Add("Cajones ajenos", typeof(int));
            return dt;
        }
        // ===== CONFIGURAR GRID ADEUDOS INDUSTRIAL =====
        private void ConfigurarGridAdeudosIndustrial()
        {
            if (grid_Adeudos_industrial.DataSource == null) return;

            // ✅ Si ya está configurado, NO volver a borrar columnas
            if (grid_Adeudos_industrial.Columns.Contains("productor") &&
                grid_Adeudos_industrial.Columns.Contains("logo") &&
                grid_Adeudos_industrial.Columns.Contains("Cajones Picolargo") &&
                grid_Adeudos_industrial.Columns.Contains("Cajones ajenos"))
            {
                return;
            }

            grid_Adeudos_industrial.AutoGenerateColumns = false;
            grid_Adeudos_industrial.Columns.Clear();

            // ID (oculto)
            grid_Adeudos_industrial.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "id_productor",
                HeaderText = "ID",
                DataPropertyName = "id_productor",
                Visible = false
            });

            // Productor
            grid_Adeudos_industrial.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "productor",
                HeaderText = "Productor",
                DataPropertyName = "productor",
                FillWeight = 30,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });

            // Logo
            grid_Adeudos_industrial.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "logo",
                HeaderText = "Logo",
                DataPropertyName = "logo",
                FillWeight = 20,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // Cajones ajenos
            grid_Adeudos_industrial.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cajones ajenos",
                HeaderText = "Cajones Ajenos (Les Debemos)",
                DataPropertyName = "Cajones ajenos",
                FillWeight = 25,
                DefaultCellStyle =
        {
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            Format = "N0",
            BackColor = Color.FromArgb(240, 255, 240)
        }
            });

            // Cajones Picolargo
            grid_Adeudos_industrial.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cajones Picolargo",
                HeaderText = "Cajones Picolargo (Nos Deben)",
                DataPropertyName = "Cajones Picolargo",
                FillWeight = 25,
                DefaultCellStyle =
        {
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            Format = "N0",
            BackColor = Color.FromArgb(255, 240, 240)
        }
            });

            grid_Adeudos_industrial.ColumnHeadersHeight = 45;
            grid_Adeudos_industrial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
        }

        private void metroTabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtBuscar_MP != null)
            {
                txtBuscar_MP.TextChanged -= txtBuscar_MP_TextChanged;
                txtBuscar_MP.Text = string.Empty;
                txtBuscar_MP.TextChanged += txtBuscar_MP_TextChanged;
            }

            if (metroTabControl1.SelectedTab == tabPage5)
            {
                check_rango_fechas_mp.Visible = true;
                dt_inicio_MP.Visible = true;
                dt_final_MP.Visible = true;
                lbl_date_inicio_mp.Visible = true;
                lbl_date_final_mp.Visible = true;
                lblTotalRegistros.Visible = true;
                CargarEntradas_MP();
            }
            else if (metroTabControl1.SelectedTab == tabPage4)
            {
                //hacer invisible el filtro fecha
                check_rango_fechas_mp.Visible = false;
                dt_inicio_MP.Visible = false;
                dt_final_MP.Visible = false;
                lbl_date_inicio_mp.Visible = false;
                lbl_date_final_mp.Visible = false;
                lblTotalRegistros.Visible = false;
                CargarAdeudosIndustrial();
            }
        }
        public void RecargarAdeudosIndustrial()
        {
            CargarAdeudosIndustrial();
        }

        // ===== FILTRO EN VIVO SOBRE EL GRID ACTIVO (Semaforo o Adeudos Industrial) =====
        private void txtBuscar_MP_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string filtro = txtBuscar_MP.Text.Trim();

                // ✅ Decidir sobre qué grid aplicar el filtro
                if (metroTabControl1.SelectedTab == tabPage5)
                {
                    // Semaforo → filtra sobre gridEntradas
                    FiltrarGridEntradas_MP(filtro);
                }
                else if (metroTabControl1.SelectedTab == tabPage4)
                {
                    // Adeudos Industrial → filtra sobre grid_Adeudos_industrial
                    FiltrarGridAdeudosIndustrial(filtro);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al filtrar: {ex.Message}");
            }
        }

        // ===== FILTRAR GRID DE ENTADAS (Semaforo) =====
        private void FiltrarGridEntradas_MP(string filtro)
        {
            if (dtEntradas == null) return;

            DataView dv = dtEntradas.DefaultView;

            if (string.IsNullOrEmpty(filtro))
            {
                dv.RowFilter = "";
            }
            else
            {
                string f = filtro.Replace("'", "''");
                dv.RowFilter = $@"
            productor LIKE '%{f}%' OR
            lote LIKE '%{f}%' OR
            semaforo LIKE '%{f}%' OR
            sugerencia_produccion LIKE '%{f}%' OR
            CONVERT(restante, 'System.String') LIKE '%{f}%'";
            }

            gridEntradas.DataSource = dv;
            gridEntradas.Refresh();

            if (lblTotalRegistros != null)
            {
                int totalCajonesVisible = 0;
                foreach (DataRowView drv in dv)
                {
                    totalCajonesVisible += drv["restante"] != DBNull.Value
                        ? Convert.ToInt32(drv["restante"]) : 0;
                }
                lblTotalRegistros.Text = $"📊 Total cajones disponibles: {totalCajonesVisible:N0}";
            }
        }

        // ===== FILTRAR GRID DE ADEUDOS INDUSTRIAL =====
        private void FiltrarGridAdeudosIndustrial(string filtro)
        {
            // ✅ Usar la copia base, NO el DataSource actual del grid
            if (dtAdeudosIndustrialBase == null) return;

            DataView dv = dtAdeudosIndustrialBase.DefaultView;

            if (string.IsNullOrWhiteSpace(filtro))
            {
                dv.RowFilter = "";
            }
            else
            {
                string f = filtro.Replace("'", "''");
                dv.RowFilter = $@"
            productor LIKE '%{f}%' OR
            logo LIKE '%{f}%' OR
            CONVERT([Cajones Picolargo], 'System.String') LIKE '%{f}%' OR
            CONVERT([Cajones ajenos], 'System.String') LIKE '%{f}%'";
            }

            // ✅ Asignar el DataView al grid (conserva el filtro)
            grid_Adeudos_industrial.DataSource = dv;

            // ✅ Reaplicar formato de columnas (por si el DataView cambió)
            if (!grid_Adeudos_industrial.Columns.Contains("id_productor"))
                ConfigurarGridAdeudosIndustrial();

            if (grid_Adeudos_industrial.Columns.Contains("id_productor"))
                grid_Adeudos_industrial.Columns["id_productor"].Visible = false;
        }
    }
}