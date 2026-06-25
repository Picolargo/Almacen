using MaterialSkin;
using MaterialSkin.Controls;
using MetroFramework;
using MetroFramework.Controls;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Almacen
{
    public partial class Form1 : MetroForm
    {
        //string connectionString = $"Host=localhost;Database=Almacen;Port=5433;Username=postgres;Password=Picolargo789";
        private string connectionString = string.Empty;
        private string no_empledo;
        private string nom_empledo;
        private int ID_usuario_var;
        private string nivel_var;
        private DatabaseHelper dbHelper;
        public Form1(string var_no_empledo, string var_nom_empledo, int ID_usuario, string nivel, string conexionstring_var)
        {
            InitializeComponent();
            no_empledo = var_no_empledo;
            nom_empledo=var_nom_empledo;
            ID_usuario_var = ID_usuario;
            nivel_var = nivel;
            connectionString = conexionstring_var;
            dbHelper = new DatabaseHelper(connectionString);
        }
        private void inventarioToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CargaInventariosform inventariosform2 = new CargaInventariosform(this, ID_usuario_var, nom_empledo);
            inventariosform2.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarInventario();

        }
        public void CargarInventario()
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                // ✅ Consulta para obtener los datos agrupados por OP
                string query = @"
            SELECT 
                v.op as OP,
                SUM(v.kilos) as TOTAL_KILOS,
                COUNT(v.no_cajon) as TOTAL_CAJONES,
                MIN(v.ultimo_cambio) as MAS_ANTIGUO,
                MAX(v.ultimo_cambio) as MAS_RECIENTE
            FROM v_estado_actual v
            INNER JOIN cat_estados c ON v.estado = c.nombre
            INNER JOIN cat_ubicaciones u ON v.ubicacion::integer = u.id_ubicacion
            WHERE v.estado = 'Liberado'
              AND NOT EXISTS (
                  SELECT 1 
                  FROM requisicion_detalle rd
                  INNER JOIN requisiciones r ON rd.id_requisicion = r.id_requisicion
                  WHERE rd.id_contenedor = (
                      SELECT id_contenedor 
                      FROM contenedores 
                      WHERE no_cajon = v.no_cajon 
                        AND op = v.op 
                        AND lote = v.lote
                  )
                  AND r.estado_requisicion IN ('Pendiente', 'En preparacion', 'Entregada')
              )
            GROUP BY v.op
            HAVING SUM(v.kilos) > 0
            ORDER BY v.op ASC";

                // ✅ Obtener datos en un DataTable
                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                // ✅ Crear un nuevo DataTable con la misma estructura para agregar la fila de total
                DataTable dtConTotal = new DataTable();

                // Agregar las mismas columnas que la consulta
                dtConTotal.Columns.Add("OP", typeof(string));
                dtConTotal.Columns.Add("TOTAL_KILOS", typeof(decimal));
                dtConTotal.Columns.Add("TOTAL_CAJONES", typeof(int));
                dtConTotal.Columns.Add("MAS_ANTIGUO", typeof(DateTime));
                dtConTotal.Columns.Add("MAS_RECIENTE", typeof(DateTime));

                decimal totalKilos = 0;
                int totalCajones = 0;

                // ✅ Copiar los datos al nuevo DataTable y calcular totales
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        // Copiar fila
                        DataRow newRow = dtConTotal.NewRow();
                        newRow["OP"] = row["OP"].ToString();
                        newRow["TOTAL_KILOS"] = Convert.ToDecimal(row["TOTAL_KILOS"]);
                        newRow["TOTAL_CAJONES"] = Convert.ToInt32(row["TOTAL_CAJONES"]);
                        newRow["MAS_ANTIGUO"] = row["MAS_ANTIGUO"] != DBNull.Value ? Convert.ToDateTime(row["MAS_ANTIGUO"]) : (object)DBNull.Value;
                        newRow["MAS_RECIENTE"] = row["MAS_RECIENTE"] != DBNull.Value ? Convert.ToDateTime(row["MAS_RECIENTE"]) : (object)DBNull.Value;
                        dtConTotal.Rows.Add(newRow);

                        // Sumar totales
                        totalKilos += Convert.ToDecimal(row["TOTAL_KILOS"]);
                        totalCajones += Convert.ToInt32(row["TOTAL_CAJONES"]);
                    }

                    // ✅ Agregar fila de total al DataTable
                    DataRow totalRow = dtConTotal.NewRow();
                    totalRow["OP"] = "📊 TOTAL GENERAL";
                    totalRow["TOTAL_KILOS"] = totalKilos;
                    totalRow["TOTAL_CAJONES"] = totalCajones;
                    totalRow["MAS_ANTIGUO"] = DBNull.Value;
                    totalRow["MAS_RECIENTE"] = DBNull.Value;
                    dtConTotal.Rows.Add(totalRow);
                }

                // ✅ Asignar el DataTable al grid
                grid_Inventario.DataSource = dtConTotal;
                grid_Inventario.ClearSelection();

                // ✅ Configurar diseño del grid
                ConfigurarGridResumen();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar inventario: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                grid_Inventario.Columns["MAS_ANTIGUO"].HeaderText = "Más Antiguo";
                grid_Inventario.Columns["MAS_ANTIGUO"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                grid_Inventario.Columns["MAS_ANTIGUO"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (grid_Inventario.Columns.Contains("MAS_RECIENTE"))
            {
                grid_Inventario.Columns["MAS_RECIENTE"].HeaderText = "Más Reciente";
                grid_Inventario.Columns["MAS_RECIENTE"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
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
            categorias_form categoriasForm = new categorias_form();
            categoriasForm.Show();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void materialToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CatUbicacionesForm catUbicacionesForm = new CatUbicacionesForm(ID_usuario_var, nom_empledo);
            catUbicacionesForm.Show();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CostosOPForm costosOPForm = new CostosOPForm(ID_usuario_var, nom_empledo);
            costosOPForm.Show();
        }
    }
}
