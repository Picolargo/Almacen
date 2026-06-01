using MaterialSkin;
using MaterialSkin.Controls;
using MetroFramework;
using MetroFramework.Controls;
using MetroFramework.Forms;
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
        string connectionString = $"Host=localhost;Database=Almacen;Port=5433;Username=postgres;Password=Picolargo789";
        public Form1()
        {
            InitializeComponent();
            CrearTarjetas();
        }
        private void CrearTarjetas()
        {
            // ==================== TARJETA 1: TOTAL ====================
            tileTotal.Style = MetroColorStyle.Blue;
            tileTotal.Text = "📦 156\nCAJONES TOTALES";
            tileTotal.TextAlign = ContentAlignment.MiddleRight;
            tileTotal.Font = new Font("Segoe UI", 18, FontStyle.Bold);

            // ==================== TARJETA 2: LIBERADOS ====================
            tileLiberados.Style = MetroColorStyle.Green;
            tileLiberados.Text = "✅ 98\nLIBERADOS";
            tileLiberados.TextAlign = ContentAlignment.MiddleRight;
            tileLiberados.Font = new Font("Segoe UI", 18, FontStyle.Bold);

            // ==================== TARJETA 3: POLILLA ====================
            tilePolilla.Style = MetroColorStyle.Orange;
            tilePolilla.Text = "🐛 23\nCON POLILLA";
            tilePolilla.TextAlign = ContentAlignment.MiddleRight;
            tilePolilla.Font = new Font("Segoe UI", 18, FontStyle.Bold);

            // ==================== TARJETA 4: DETECTOR ====================
            tileDetector.Style = MetroColorStyle.Purple;
            tileDetector.Text = "🔍 35\nEN DETECTOR DE METALES";
            tileDetector.TextAlign = ContentAlignment.MiddleRight;
            tileDetector.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        }

        private void inventarioToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // Valores de prueba (después reemplázalos con los reales del login)
            int idUsuario = 1;  // ID del usuario que inició sesión
            string nombreUsuario = "María López";  // Nombre del usuario

            //frmCargaInventario inventarioForm = new frmCargaInventario(idUsuario, nombreUsuario);
            //inventarioForm.Show();

            CargaInventariosform inventariosform2 = new CargaInventariosform(idUsuario, nombreUsuario);
            inventariosform2.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarInventario();
        }
        private void CargarInventario()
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
                v.ubicacion as UBICACION,
                TO_CHAR(v.ultimo_cambio, 'DD/MM/YYYY HH24:MI') as ULTIMO_CAMBIO,
                c.color_hex as COLOR_HEX
            FROM v_estado_actual v
            INNER JOIN cat_estados c ON v.estado = c.nombre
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

        /// <summary>
        /// Determina si un color es oscuro para elegir texto blanco o negro
        /// </summary>
        private bool EsColorOscuro(Color color)
        {
            // Fórmula de luminosidad
            double luminosidad = (0.299 * color.R + 0.587 * color.G + 0.114 * color.B) / 255;
            return luminosidad < 0.5;
        }
    }
}
