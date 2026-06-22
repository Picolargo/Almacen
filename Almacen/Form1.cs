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
            // Cargar tarjetas al iniciar el formulario
            CargarTarjetasEstados();
        }
        /// <summary>
        /// Carga dinámicamente las tarjetas (MetroTile) en el panel pnl_categorias
        /// basado en TODOS los estados activos de la tabla cat_estados
        /// </summary>
        private void CargarTarjetasEstados()
        {
            try
            {
                // 1. Obtener TODOS los estados activos
                DataTable dtEstados = ObtenerEstadosConColores();

                if (dtEstados == null || dtEstados.Rows.Count == 0)
                {
                    MostrarMensajeSinDatos();
                    return;
                }

                // 2. Obtener el conteo de cajones por estado
                Dictionary<string, int> conteoPorEstado = ObtenerConteoPorEstado();

                // 3. Obtener el total de cajones en inventario
                int totalCajones = ObtenerTotalCajones();

                // 4. Limpiar el panel antes de agregar nuevas tarjetas
                pnl_categorias.Controls.Clear();

                // 5. Variables para posicionamiento
                int x = 10;
                int y = 5;
                int ancho = 230;
                int alto = 90;
                int espacio = 15;

                // 6. Crear tarjeta de TOTAL
                CrearTarjetaTotal(x, y, ancho, alto, totalCajones);
                x += ancho + espacio;

                // 7. Crear tarjetas para CADA estado activo
                foreach (DataRow row in dtEstados.Rows)
                {
                    string nombreEstado = row["nombre"].ToString();
                    string colorHex = row["color_hex"]?.ToString();

                    int cantidad = conteoPorEstado.ContainsKey(nombreEstado) ? conteoPorEstado[nombreEstado] : 0;

                    // Verificar si hay espacio en la fila actual
                    if (x + ancho > pnl_categorias.Width - 20)
                    {
                        x = 10;
                        y += alto + espacio;
                    }

                    CrearTarjetaEstado(x, y, ancho, alto, nombreEstado, cantidad, colorHex);
                    x += ancho + espacio;
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, $"Error al cargar tarjetas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Obtiene TODOS los estados activos desde cat_estados
        /// </summary>
        private DataTable ObtenerEstadosConColores()
        {
            string query = @"
                SELECT 
                    id_estado, 
                    nombre, 
                    tipo, 
                    color_hex
                FROM cat_estados 
                WHERE activo = TRUE 
                ORDER BY nombre";

            return dbHelper.ExecuteSelectQuery(query);
        }

        /// <summary>
        /// Obtiene el conteo de cajones por estado actual
        /// </summary>
        private Dictionary<string, int> ObtenerConteoPorEstado()
        {
            Dictionary<string, int> conteo = new Dictionary<string, int>();

            string query = @"
                SELECT est.nombre as estado, COUNT(*) as cantidad
                FROM estados_contenedor ec
                JOIN cat_estados est ON ec.id_estado = est.id_estado
                WHERE ec.es_actual = TRUE
                GROUP BY est.nombre";

            DataTable dt = dbHelper.ExecuteSelectQuery(query);

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string estado = row["estado"].ToString();
                    int cantidad = Convert.ToInt32(row["cantidad"]);
                    conteo[estado] = cantidad;
                }
            }

            return conteo;
        }

        /// <summary>
        /// Obtiene el total de cajones en inventario
        /// </summary>
        private int ObtenerTotalCajones()
        {
            string query = @"
                SELECT COUNT(*) as total
                FROM estados_contenedor
                WHERE es_actual = TRUE";

            DataTable dt = dbHelper.ExecuteSelectQuery(query);

            if (dt != null && dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0]["total"]);
            }

            return 0;
        }

        /// <summary>
        /// Crea la tarjeta especial de TOTAL
        /// </summary>
        private void CrearTarjetaTotal(int x, int y, int ancho, int alto, int total)
        {
            MetroTile tile = new MetroTile();
            tile.Size = new Size(ancho, alto);
            tile.Location = new Point(x, y);
            tile.Style = MetroFramework.MetroColorStyle.Blue;
            tile.Text = $"{total}\nCAJONES TOTALES";
            tile.TextAlign = ContentAlignment.MiddleCenter;
            tile.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            tile.UseTileImage = false;

            tile.Click += (s, e) => MostrarInventarioPorEstado("TODOS");

            pnl_categorias.Controls.Add(tile);
        }

        /// <summary>
        /// Crea una tarjeta de estado (MetroTile) dinámicamente
        /// </summary>
        private void CrearTarjetaEstado(int x, int y, int ancho, int alto, string estado, int cantidad, string colorHex)
        {
            MetroTile tile = new MetroTile();
            tile.Size = new Size(ancho, alto);
            tile.Location = new Point(x, y);
            tile.Text = $"{cantidad}\n{estado.ToUpper()}";
            tile.TextAlign = ContentAlignment.MiddleCenter;
            tile.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            tile.UseTileImage = false;

            // Configurar color según color_hex de la BD
            if (!string.IsNullOrEmpty(colorHex))
            {
                try
                {
                    Color color = ColorTranslator.FromHtml(colorHex);
                    tile.BackColor = color;
                    tile.UseCustomBackColor = true;

                    // Texto blanco si el color es oscuro
                    if (EsColorOscuro(color))
                        tile.ForeColor = Color.White;
                    else
                        tile.ForeColor = Color.Black;
                }
                catch
                {
                    tile.Style = MetroFramework.MetroColorStyle.Blue;
                }
            }
            else
            {
                tile.Style = MetroFramework.MetroColorStyle.Blue;
            }

            // Evento click para filtrar inventario por este estado
            tile.Click += (s, e) => MostrarInventarioPorEstado(estado);

            // Tooltip con información adicional
            //MetroFramework.MetroToolTip toolTip = new MetroFramework.MetroToolTip();
            toolTip.SetToolTip(tile, $"Ver todos los cajones con estado: {estado}\nCantidad: {cantidad} cajones");

            pnl_categorias.Controls.Add(tile);
        }

        /// <summary>
        /// Determina si un color es oscuro (para elegir texto blanco o negro)
        /// </summary>
        private bool EsColorOscuro(Color color)
        {
            // Fórmula de luminosidad perceptiva
            double luminosidad = (0.299 * color.R + 0.587 * color.G + 0.114 * color.B) / 255;
            return luminosidad < 0.5;
        }

        /// <summary>
        /// Muestra mensaje cuando no hay estados configurados
        /// </summary>
        private void MostrarMensajeSinDatos()
        {
            Label lblMensaje = new Label();
            lblMensaje.Text = "No hay estados configurados en el catálogo.\nPor favor, agregue estados a la tabla cat_estados.";
            lblMensaje.TextAlign = ContentAlignment.MiddleCenter;
            lblMensaje.Location = new Point(10, 10);
            lblMensaje.Size = new Size(pnl_categorias.Width - 20, 100);
            lblMensaje.Font = new Font("Segoe UI", 10);
            lblMensaje.ForeColor = Color.Gray;
            pnl_categorias.Controls.Add(lblMensaje);
        }

        /// <summary>
        /// Filtra el inventario por el estado seleccionado o muestra todos
        /// </summary>
        /// <param name="estado">Nombre del estado o "TODOS" para mostrar todo</param>
        private void MostrarInventarioPorEstado(string estado)
        {
            try
            {
                if (estado == "TODOS")
                {
                    // Recargar todo el inventario sin filtro
                    CargarInventario();
                }
                else
                {
                    // Filtrar el inventario por el estado seleccionado
                    FiltrarInventarioPorEstado(estado);
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, $"Error al filtrar inventario: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Filtra el inventario por un estado específico
        /// </summary>
        private void FiltrarInventarioPorEstado(string estado)
        {
            try
            {
                string query = @"
            SELECT 
                v.no_cajon as CAJON,
                v.op as OP,
                v.lote as LOTE,
                v.kilos as KILOS,
                v.costo as COSTO,
                v.humedad as HUMEDAD,
                v.estado as ESTADO,
                v.ubicacion as UBICACION,
                TO_CHAR(v.ultimo_cambio, 'DD/MM/YYYY HH24:MI') as ULTIMO_CAMBIO,
                c.color_hex as COLOR_HEX
            FROM v_estado_actual v
            INNER JOIN cat_estados c ON v.estado = c.nombre
            WHERE v.estado = @estado
            ORDER BY v.ultimo_cambio ASC";

                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@estado", estado)
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(query, parameters);

                if (dt != null && dt.Rows.Count > 0)
                {
                    grid_Inventario.DataSource = dt;

                    // Configurar cabeceras
                    ConfigurarCabecerasInventario();

                    // Aplicar colores
                    AplicarColoresFiltrados(dt);

                    // Mostrar mensaje con el total de registros
                   // toolStripStatusLabel1.Text = $"📊 Mostrando: {estado} | Total: {dt.Rows.Count} cajones";
                }
                else
                {
                    grid_Inventario.DataSource = null;
                    //toolStripStatusLabel1.Text = $"📊 Mostrando: {estado} | Total: 0 cajones";

                    MetroFramework.MetroMessageBox.Show(this, $"No hay cajones con el estado '{estado}'",
                        "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Limpiar selección
                grid_Inventario.ClearSelection();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al filtrar por estado: {ex.Message}", ex);
            }
        }
        /// <summary>
        /// Aplica colores a las filas filtradas
        /// </summary>
        private void AplicarColoresFiltrados(DataTable dt)
        {
            foreach (DataGridViewRow row in grid_Inventario.Rows)
            {
                if (row.Cells["COLOR_HEX"].Value != null && row.Cells["COLOR_HEX"].Value != DBNull.Value)
                {
                    string colorHex = row.Cells["COLOR_HEX"].Value.ToString();

                    if (!string.IsNullOrEmpty(colorHex))
                    {
                        try
                        {
                            Color colorFondo = ColorTranslator.FromHtml(colorHex);
                            row.DefaultCellStyle.BackColor = colorFondo;
                            row.DefaultCellStyle.ForeColor = EsColorOscuro(colorFondo) ? Color.White : Color.Black;
                        }
                        catch
                        {
                            row.DefaultCellStyle.BackColor = Color.White;
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Configura las cabeceras del grid de inventario
        /// </summary>
        private void ConfigurarCabecerasInventario()
        {
            if (grid_Inventario.Columns.Contains("CAJON"))
                grid_Inventario.Columns["CAJON"].HeaderText = "CAJÓN";

            if (grid_Inventario.Columns.Contains("OP"))
                grid_Inventario.Columns["OP"].HeaderText = "OP";

            if (grid_Inventario.Columns.Contains("LOTE"))
                grid_Inventario.Columns["LOTE"].HeaderText = "LOTE";

            if (grid_Inventario.Columns.Contains("KILOS"))
                grid_Inventario.Columns["KILOS"].HeaderText = "KILOS";

            if (grid_Inventario.Columns.Contains("ESTADO"))
                grid_Inventario.Columns["ESTADO"].HeaderText = "ESTADO";

            if (grid_Inventario.Columns.Contains("UBICACION"))
                grid_Inventario.Columns["UBICACION"].HeaderText = "UBICACIÓN";

            if (grid_Inventario.Columns.Contains("ULTIMO_CAMBIO"))
                grid_Inventario.Columns["ULTIMO_CAMBIO"].HeaderText = "ÚLTIMO CAMBIO";

            // Ocultar columna de color
            if (grid_Inventario.Columns.Contains("COLOR_HEX"))
                grid_Inventario.Columns["COLOR_HEX"].Visible = false;

            // Ajustar anchos
            if (grid_Inventario.Columns.Contains("CAJON"))
                grid_Inventario.Columns["CAJON"].Width = 70;

            if (grid_Inventario.Columns.Contains("OP"))
                grid_Inventario.Columns["OP"].Width = 80;

            if (grid_Inventario.Columns.Contains("LOTE"))
                grid_Inventario.Columns["LOTE"].Width = 100;

            if (grid_Inventario.Columns.Contains("KILOS"))
                grid_Inventario.Columns["KILOS"].Width = 70;

            if (grid_Inventario.Columns.Contains("ESTADO"))
                grid_Inventario.Columns["ESTADO"].Width = 130;

            if (grid_Inventario.Columns.Contains("UBICACION"))
                grid_Inventario.Columns["UBICACION"].Width = 120;

            if (grid_Inventario.Columns.Contains("ULTIMO_CAMBIO"))
                grid_Inventario.Columns["ULTIMO_CAMBIO"].Width = 130;
        }
        private void inventarioToolStripMenuItem1_Click(object sender, EventArgs e)
        {

            //frmCargaInventario inventarioForm = new frmCargaInventario(idUsuario, nombreUsuario);
            //inventarioForm.Show();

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

                // ✅ Incluir el color_hex en la consulta
                string query = @"
            SELECT 
    v.no_cajon as CAJON,
    v.op as OP,
    v.lote as LOTE,
    v.kilos as KILOS,
    v.costo as COSTO,
    v.humedad as HUMEDAD,
    v.estado as ESTADO,
    u.nombre as UBICACION,
    TO_CHAR(v.ultimo_cambio, 'DD/MM/YYYY HH24:MI') as ULTIMO_CAMBIO,
    c.color_hex as COLOR_HEX
FROM v_estado_actual v
INNER JOIN cat_estados c ON v.estado = c.nombre
INNER JOIN cat_ubicaciones u ON v.ubicacion::integer = u.id_ubicacion
ORDER BY v.ultimo_cambio ASC";

                dbHelper.LoadDataIntoDataGridView(query, grid_Inventario);
                grid_Inventario.ClearSelection();

                // ✅ Configurar colores usando color_hex
                ConfigurarColoresDesdeBD();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar inventario: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColoresDesdeBD()
        {
            // Verificar que la columna COLOR_HEX existe
            if (!grid_Inventario.Columns.Contains("COLOR_HEX"))
                return;

            // Ocultar la columna de color (no es necesario mostrarla al usuario)
            if (grid_Inventario.Columns.Contains("COLOR_HEX"))
                grid_Inventario.Columns["COLOR_HEX"].Visible = false;

            // Aplicar colores a cada fila
            foreach (DataGridViewRow row in grid_Inventario.Rows)
            {
                if (row.Cells["COLOR_HEX"].Value != null && row.Cells["COLOR_HEX"].Value != DBNull.Value)
                {
                    string colorHex = row.Cells["COLOR_HEX"].Value.ToString();

                    if (!string.IsNullOrEmpty(colorHex))
                    {
                        try
                        {
                            // Convertir el color hex a Color de .NET
                            Color colorFondo = ColorTranslator.FromHtml(colorHex);
                            row.DefaultCellStyle.BackColor = colorFondo;

                            // Ajustar color de texto según el fondo (blanco o negro)
                            if (EsColorOscuro(colorFondo))
                                row.DefaultCellStyle.ForeColor = Color.White;
                            else
                                row.DefaultCellStyle.ForeColor = Color.Black;
                        }
                        catch
                        {
                            // Si falla la conversión, usar color por defecto
                            row.DefaultCellStyle.BackColor = Color.White;
                        }
                    }
                }
            }
        }
        private void btnActualizarTarjetas_Click_1(object sender, EventArgs e)
        {
            CargarTarjetasEstados();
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
    }
}
