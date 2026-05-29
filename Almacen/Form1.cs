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

            CargaInventariosform inventariosform2 = new CargaInventariosform();
            inventariosform2.Show();
        }
    }
}
