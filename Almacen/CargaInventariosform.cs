using MetroFramework;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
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
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        //private DataTable dtCajones;
        public CargaInventariosform(int idUsuario, string nombreUsuario)
        {
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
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

            //MetroMessageBox.Show(this, "Cajón agregado a la lista", "Agregado",
            //    MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btnAgregarFila_Click(object sender, EventArgs e)
        {
            dgvCajones.Rows.Add();
            lblTotalRegistros.Text = $"Total registros: {dgvCajones.Rows.Count}";
        }

        private void btnEliminarFila_Click(object sender, EventArgs e)
        {
            if (dgvCajones.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvCajones.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        dgvCajones.Rows.RemoveAt(row.Index);
                    }
                }
                lblTotalRegistros.Text = $"Total registros: {dgvCajones.Rows.Count}";
            }
        }

        private void metroButton1_Click(object sender, EventArgs e)
        {
            ProcesarCargaCompleta();
        }
        private void ProcesarCargaCompleta()
        {
            if (dgvCajones.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay registros para procesar. Agregue al menos un cajón.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MetroMessageBox.Show(this,
                $"¿Está seguro de procesar {dgvCajones.Rows.Count} cajones?\n\nEsta acción creará los registros en el inventario del sistema.",
                "Confirmar Carga", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                int registrosProcesados = 0;
                List<string> errores = new List<string>();

                foreach (DataGridViewRow row in dgvCajones.Rows)
                {
                    if (row.IsNewRow) continue;

                    int noCajon = Convert.ToInt32(row.Cells["no_cajon"].Value);
                    string op = row.Cells["op"].Value.ToString();
                    string lote = row.Cells["lote"].Value.ToString();

                    // Construir lista de parámetros
                    var parameters = new List<NpgsqlParameter>();

                    parameters.Add(new NpgsqlParameter("@no_cajon", NpgsqlTypes.NpgsqlDbType.Integer) { Value = noCajon });
                    parameters.Add(new NpgsqlParameter("@op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = op });
                    parameters.Add(new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = lote });
                    parameters.Add(new NpgsqlParameter("@kilos", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = Convert.ToDecimal(row.Cells["kilos"].Value) });
                    parameters.Add(new NpgsqlParameter("@fecha_produccion", NpgsqlTypes.NpgsqlDbType.Date) { Value = Convert.ToDateTime(row.Cells["fecha_produccion"].Value) });
                    parameters.Add(new NpgsqlParameter("@descripcion", NpgsqlTypes.NpgsqlDbType.Text) { Value = row.Cells["descripcion"].Value?.ToString() ?? "" });
                    parameters.Add(new NpgsqlParameter("@id_estado", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Convert.ToInt32(row.Cells["estado_combo"].Value) });
                    parameters.Add(new NpgsqlParameter("@ubicacion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = row.Cells["ubicacion_combo"].Value.ToString() });
                    parameters.Add(new NpgsqlParameter("@tipo_carga", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = row.Cells["tipo_carga"].Value.ToString() });
                    parameters.Add(new NpgsqlParameter("@id_usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual });
                    parameters.Add(new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = $"Carga desde formulario por {nombreUsuarioActual}" });

                    // Costo (opcional)
                    if (row.Cells["costo"].Value == null || row.Cells["costo"].Value == DBNull.Value)
                    {
                        parameters.Add(new NpgsqlParameter("@costo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = DBNull.Value });
                    }
                    else
                    {
                        parameters.Add(new NpgsqlParameter("@costo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = Convert.ToDecimal(row.Cells["costo"].Value) });
                    }

                    // Humedad (opcional)
                    if (row.Cells["humedad"].Value == null || row.Cells["humedad"].Value == DBNull.Value)
                    {
                        parameters.Add(new NpgsqlParameter("@humedad", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = DBNull.Value });
                    }
                    else
                    {
                        parameters.Add(new NpgsqlParameter("@humedad", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = Convert.ToDecimal(row.Cells["humedad"].Value) });
                    }

                    string queryInsert = @"
                INSERT INTO carga_inventario (
                    no_cajon, op, lote, kilos, costo, humedad, 
                    fecha_produccion, descripcion, id_estado, ubicacion, 
                    tipo_carga, id_usuario, observaciones
                ) VALUES (
                    @no_cajon, @op, @lote, @kilos, @costo, @humedad,
                    @fecha_produccion, @descripcion, @id_estado, @ubicacion,
                    @tipo_carga, @id_usuario, @observaciones
                ) RETURNING id_carga";

                    // ✅ Ejecutar INSERT y capturar error si ocurre
                    string errorMessage;
                    int idCargaActual = dbHelper.ExecuteScalarIntWithError(queryInsert, out errorMessage, parameters.ToArray());

                    if (idCargaActual > 0)
                    {
                        // Procesar la carga individual
                        string sqlProcesar = "SELECT procesar_carga_inventario(@p_id_carga)";
                        NpgsqlParameter[] parametersProcesar = new NpgsqlParameter[]
                        {
                    new NpgsqlParameter("@p_id_carga", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idCargaActual }
                        };

                        // ✅ Ejecutar proceso y capturar error si ocurre
                        DataTable resultado = dbHelper.ExecuteSelectQueryWithUserFriendlyError(sqlProcesar, out errorMessage, parametersProcesar);

                        if (resultado == null && !string.IsNullOrEmpty(errorMessage))
                        {
                            errores.Add($"❌ Cajón {noCajon} (OP: {op}, Lote: {lote}): {errorMessage}");
                        }
                        else
                        {
                            registrosProcesados++;
                        }
                    }
                    else if (!string.IsNullOrEmpty(errorMessage))
                    {
                        errores.Add($"❌ Cajón {noCajon} (OP: {op}, Lote: {lote}): {errorMessage}");
                    }
                }

                // ✅ Mostrar resumen final (sin mostrar mensajes individuales durante el proceso)
                string mensajeFinal = $"📊 RESULTADO DE CARGA\n\n";
                mensajeFinal += $"✅ Procesados correctamente: {registrosProcesados} cajones\n";

                if (errores.Count > 0)
                {
                    mensajeFinal += $"❌ Con errores: {errores.Count} cajones\n\n";
                    mensajeFinal += "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
                    mensajeFinal += "📋 DETALLE DE ERRORES:\n";
                    mensajeFinal += "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
                    mensajeFinal += string.Join("\n", errores);
                }
                else
                {
                    mensajeFinal += $"\n✨ El inventario ha sido actualizado exitosamente.";
                    dgvCajones.Rows.Clear();
                    lblTotalRegistros.Text = "Total registros: 0";
                }

                MessageBox.Show(mensajeFinal, "Resultado de Carga",
                    MessageBoxButtons.OK, errores.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

                // Solo preguntar si continuar si no hubo errores o si el usuario quiere intentar de nuevo
                if (registrosProcesados > 0 || errores.Count > 0)
                {
                    DialogResult continuar = MetroMessageBox.Show(this,
                        "¿Desea realizar otra carga de inventario?",
                        "Continuar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (continuar != DialogResult.Yes)
                    {
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error general al procesar la carga: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
