using MetroFramework;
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
using static Almacen.frmCargaInventario;

namespace Almacen
{
    public partial class CargaInventariosform : MetroForm
    {
        // ==================== VARIABLES ====================
        string connectionString = $"Host=localhost;Database=Almacen;Port=5433;Username=postgres;Password=Picolargo789";
        private string connString = "Host=localhost;Database=Almacen;Port=5433;Username=postgres;Password=Picolargo789";
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private DataTable dtCajones;
        public CargaInventariosform()
        {
            InitializeComponent();
            CargarCombos();
        }
        // ==================== MÉTODOS AUXILIARES ====================
        // Clase auxiliar para los items del ComboBox
        public class ComboBoxItem
        {
            public int Id { get; set; }
            public string Nombre { get; set; }

            public override string ToString()
            {
                return Nombre;
            }
        }

        private void CargarCombos()
        {
            DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

            // Cargar estados
            string query = @"SELECT id_estado, nombre FROM cat_estados WHERE activo = TRUE ORDER BY nombre";
            dbHelper.LoadDataIntoComboBox(query, cmbEstado, "nombre", "id_estado");

            // Configurar el DataGridViewComboBoxColumn de estados
            DataTable dtEstados = dbHelper.ExecuteSelectQuery(query);
            if (dtEstados != null && dtEstados.Rows.Count > 0)
            {
                DataGridViewComboBoxColumn cmbEstadoGrid = dgvCajones.Columns["estado_combo"] as DataGridViewComboBoxColumn;
                if (cmbEstadoGrid != null)
                {
                    cmbEstadoGrid.DataSource = dtEstados;
                    cmbEstadoGrid.DisplayMember = "nombre";
                    cmbEstadoGrid.ValueMember = "id_estado";
                }
            }

            // Cargar ubicaciones
            string queryUbicaciones = @"SELECT id_ubicacion, nombre FROM cat_ubicaciones WHERE activo = TRUE ORDER BY nombre";
            dbHelper.LoadDataIntoComboBox(queryUbicaciones, cmbUbicacion, "nombre", "id_ubicacion");

            // Configurar el DataGridViewComboBoxColumn de ubicaciones
            DataTable dtUbicaciones = dbHelper.ExecuteSelectQuery(queryUbicaciones);
            if (dtUbicaciones != null && dtUbicaciones.Rows.Count > 0)
            {
                DataGridViewComboBoxColumn cmbUbicacionGrid = dgvCajones.Columns["ubicacion_combo"] as DataGridViewComboBoxColumn;
                if (cmbUbicacionGrid != null)
                {
                    cmbUbicacionGrid.DataSource = dtUbicaciones;
                    cmbUbicacionGrid.DisplayMember = "nombre";
                    cmbUbicacionGrid.ValueMember = "id_ubicacion";
                }
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validar campos
            if (string.IsNullOrWhiteSpace(txtNoCajon.Text) || string.IsNullOrWhiteSpace(txtOP.Text) ||
                string.IsNullOrWhiteSpace(txtLote.Text) || string.IsNullOrWhiteSpace(txtKilos.Text))
            {
                MetroMessageBox.Show(this, "Complete los campos obligatorios: Cajón, OP, Lote y Kilos", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar números
            if (!int.TryParse(txtNoCajon.Text, out int noCajon))
            {
                MetroMessageBox.Show(this, "El número de cajón debe ser un valor numérico", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtKilos.Text, out decimal kilos))
            {
                MetroMessageBox.Show(this, "Los kilos deben ser un valor numérico", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Agregar fila directamente al DataGridView
            int rowIndex = dgvCajones.Rows.Add();
            DataGridViewRow row = dgvCajones.Rows[rowIndex];

            // Asignar valores a las celdas
            row.Cells["no_cajon"].Value = noCajon;
            row.Cells["op"].Value = txtOP.Text;
            row.Cells["lote"].Value = txtLote.Text;
            row.Cells["kilos"].Value = kilos;

            // Costo (opcional)
            if (string.IsNullOrWhiteSpace(txtCosto.Text))
                row.Cells["costo"].Value = DBNull.Value;
            else
                row.Cells["costo"].Value = Convert.ToDecimal(txtCosto.Text);

            // Humedad (opcional)
            if (string.IsNullOrWhiteSpace(txtHumedad.Text))
                row.Cells["humedad"].Value = DBNull.Value;
            else
                row.Cells["humedad"].Value = Convert.ToDecimal(txtHumedad.Text);

            row.Cells["fecha_produccion"].Value = dtpFechaProduccion.Value;
            row.Cells["descripcion"].Value = txtDescripcion.Text;

            // ✅ Estado: Guardar el ID
            if (cmbEstado.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cmbEstado.SelectedItem;
                int idEstado = Convert.ToInt32(drv["id_estado"]);
                row.Cells["estado_combo"].Value = idEstado;
            }

            // ✅ Ubicación: Guardar el ID (NO el nombre)
            if (cmbUbicacion.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cmbUbicacion.SelectedItem;
                int idUbicacion = Convert.ToInt32(drv["id_ubicacion"]);
                row.Cells["ubicacion_combo"].Value = idUbicacion;
            }

            row.Cells["tipo_carga"].Value = cmbTipoCarga.Text;

            // Actualizar contador
            lblTotalRegistros.Text = $"Total registros: {dgvCajones.Rows.Count}";

            // Limpiar formulario
            btnLimpiar_Click(null, null);

            // Cambiar a la tab de carga masiva
            tabControl.SelectedTab = tabMasiva;

            MetroMessageBox.Show(this, "Cajón agregado a la lista", "Agregado",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar los campos del formulario individual
            txtNoCajon.Text = "";
            txtOP.Text = "";
            txtLote.Text = "";
            txtKilos.Text = "";
            txtCosto.Text = "";
            txtHumedad.Text = "";
            dtpFechaProduccion.Value = DateTime.Now;
            txtDescripcion.Text = "";
            cmbTipoCarga.SelectedIndex = 0;

            // Si quieres limpiar también el DataGridView (carga masiva)
            if (sender != null) // Si no viene del botón "Limpiar" del individual
            {
                dgvCajones.Rows.Clear();
                lblTotalRegistros.Text = "Total registros: 0";
            }
        }
    }
}
