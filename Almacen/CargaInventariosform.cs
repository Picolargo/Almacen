using MetroFramework;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Almacen
{
    public partial class CargaInventariosform : MetroForm
    {
        // ==================== VARIABLES ====================
        string connectionString = $"Host=localhost;Database=Almacen;Port=5433;Username=postgres;Password=Picolargo789";
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        // ✅ Variables para el modo edición
        private bool esModoEdicion = false;
        private DataGridViewRow filaSeleccionada = null;
        public CargaInventariosform(int idUsuario, string nombreUsuario)
        {
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            InitializeComponent();
            CargarCombos();

            CargarInventario();

            if (tabControl.SelectedIndex == 0)
            {
                pnlInferior.Visible = false;
            }
            else
            {
                pnlInferior.Visible = true;
            }

        }
        private void CargarInventario()
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                string query = @"
    SELECT 
        no_cajon as CAJON,
        op as OP,
        lote as LOTE,
        kilos as KILOS,
        costo as COSTO,
        humedad as HUMEDAD,
        estado as ESTADO,
        ubicacion as UBICACION,
        TO_CHAR(ultimo_cambio, 'DD/MM/YYYY HH24:MI') as ULTIMO_CAMBIO,
        tipo_movimiento as TIPO_MOVIMIENTO,
        ultimo_usuario as ULTIMO_USUARIO
    FROM v_inventario_trazabilidad
    ORDER BY ultimo_cambio ASC";

                dbHelper.LoadDataIntoDataGridView(query, grid_Inventario);

                // Opcional: Dar formato a la columna TIPO_MOVIMIENTO
                if (grid_Inventario.Columns.Contains("TIPO_MOVIMIENTO"))
                {
                    grid_Inventario.Columns["TIPO_MOVIMIENTO"].Width = 200;
                }

                if (grid_Inventario.Columns.Contains("ULTIMO_USUARIO"))
                {
                    grid_Inventario.Columns["ULTIMO_USUARIO"].Width = 180;
                }

                grid_Inventario.ClearSelection();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar inventario: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ==================== CLASE AUXILIAR ====================
        public class ComboBoxItem
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public override string ToString() => Nombre;
        }

        // ==================== CARGAR COMBOS ====================
        private void CargarCombos()
        {
            DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

            // ==================== 1. Cargar Estados ====================
            string queryEstados = @"SELECT id_estado, nombre FROM cat_estados WHERE activo = TRUE ORDER BY nombre";
            dbHelper.LoadDataIntoComboBox(queryEstados, cmbEstado, "nombre", "id_estado");

            DataTable dtEstados = dbHelper.ExecuteSelectQuery(queryEstados);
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

            // ==================== 2. Cargar Ubicaciones ====================
            string queryUbicaciones = @"SELECT id_ubicacion, nombre FROM cat_ubicaciones WHERE activo = TRUE ORDER BY nombre";
            dbHelper.LoadDataIntoComboBox(queryUbicaciones, cmbUbicacion, "nombre", "id_ubicacion");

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

            // ==================== 3. Cargar Tipos de Contenedor (para el ComboBox individual) ====================
            string queryTiposContenedor = @"SELECT id_tipo_contenedor, nombre FROM cat_tipos_contenedor WHERE activo = TRUE ORDER BY nombre";
            DataTable dtTiposContenedor = dbHelper.ExecuteSelectQuery(queryTiposContenedor);

            // Cargar cmbTipoContenedor individual
            if (dtTiposContenedor != null && dtTiposContenedor.Rows.Count > 0)
            {
                cmbTipoContenedor.DataSource = dtTiposContenedor;
                cmbTipoContenedor.DisplayMember = "nombre";
                cmbTipoContenedor.ValueMember = "id_tipo_contenedor";
            }
            else
            {
                // Si no hay datos, agregar opciones manuales
                cmbTipoContenedor.Items.Clear();
                cmbTipoContenedor.Items.Add(new ComboBoxItem { Id = 1, Nombre = "Cajón" });
                cmbTipoContenedor.Items.Add(new ComboBoxItem { Id = 2, Nombre = "Caja" });
                cmbTipoContenedor.Items.Add(new ComboBoxItem { Id = 3, Nombre = "Bolsa" });
                cmbTipoContenedor.Items.Add(new ComboBoxItem { Id = 4, Nombre = "Pallet" });
                cmbTipoContenedor.DisplayMember = "Nombre";
                cmbTipoContenedor.ValueMember = "Id";
            }

            // Configurar el DataGridViewComboBoxColumn de tipos de contenedor
            if (dtTiposContenedor != null && dtTiposContenedor.Rows.Count > 0)
            {
                DataGridViewComboBoxColumn cmbContenedorGrid = dgvCajones.Columns["contenedor_combo"] as DataGridViewComboBoxColumn;
                if (cmbContenedorGrid != null)
                {
                    cmbContenedorGrid.DataSource = dtTiposContenedor;
                    cmbContenedorGrid.DisplayMember = "nombre";
                    cmbContenedorGrid.ValueMember = "id_tipo_contenedor";
                }
            }
            else
            {
                // Configurar manualmente con los mismos items
                DataGridViewComboBoxColumn cmbContenedorGrid = dgvCajones.Columns["contenedor_combo"] as DataGridViewComboBoxColumn;
                if (cmbContenedorGrid != null)
                {
                    cmbContenedorGrid.Items.Clear();
                    cmbContenedorGrid.Items.Add(new ComboBoxItem { Id = 1, Nombre = "Cajón" });
                    cmbContenedorGrid.Items.Add(new ComboBoxItem { Id = 2, Nombre = "Caja" });
                    cmbContenedorGrid.Items.Add(new ComboBoxItem { Id = 3, Nombre = "Bolsa" });
                    cmbContenedorGrid.Items.Add(new ComboBoxItem { Id = 4, Nombre = "Pallet" });
                    cmbContenedorGrid.DisplayMember = "Nombre";
                    cmbContenedorGrid.ValueMember = "Id";
                }
            }
        }

        // ==================== AGREGAR CAJÓN ====================
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (esModoEdicion)
            {
                // Modo edición - Actualizar inventario existente
                ActualizarInventario();
            }
            else
            {
                // Modo normal - Agregar nuevo registro
                AgregarNuevoRegistro();
            }
        }
        // ==================== ACTUALIZAR INVENTARIO (EDITAR) ====================
        private async void ActualizarInventario()
        {
            if (filaSeleccionada == null)
            {
                MetroMessageBox.Show(this, "No hay registro seleccionado para actualizar.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar campos
            if (string.IsNullOrWhiteSpace(txtKilos.Text))
            {
                MetroMessageBox.Show(this, "Los kilos son obligatorios", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtKilos.Text, out decimal kilos))
            {
                MetroMessageBox.Show(this, "Los kilos deben ser un valor numérico", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string cajonOriginal = filaSeleccionada.Cells["CAJON"].Value?.ToString();
            string opOriginal = filaSeleccionada.Cells["OP"].Value?.ToString();
            string loteOriginal = filaSeleccionada.Cells["LOTE"].Value?.ToString();
            string estadoOriginal = filaSeleccionada.Cells["ESTADO"].Value?.ToString();
            string ubicacionOriginal = filaSeleccionada.Cells["UBICACION"].Value?.ToString();
            decimal kilosOriginal = Convert.ToDecimal(filaSeleccionada.Cells["KILOS"].Value);

            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                // Obtener id_contenedor
                string queryGetId = @"
            SELECT c.id_contenedor, c.id_tipo_contenedor
            FROM contenedores c
            WHERE c.no_cajon = @no_cajon AND c.op = @op AND c.lote = @lote";

                NpgsqlParameter[] parametersGetId = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@no_cajon", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Convert.ToInt32(cajonOriginal) },
            new NpgsqlParameter("@op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = opOriginal },
            new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = loteOriginal }
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(queryGetId, parametersGetId);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this, "No se encontró el registro en la base de datos.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int idContenedor = Convert.ToInt32(dt.Rows[0]["id_contenedor"]);
                int idTipoContenedorOriginal = dt.Rows[0]["id_tipo_contenedor"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["id_tipo_contenedor"]) : 0;

                // Obtener nuevo estado y ubicación
                int nuevoIdEstado = 0;
                string nuevoEstado = "";
                if (cmbEstado.SelectedItem != null)
                {
                    DataRowView drv = (DataRowView)cmbEstado.SelectedItem;
                    nuevoIdEstado = Convert.ToInt32(drv["id_estado"]);
                    nuevoEstado = drv["nombre"].ToString();
                }

                int nuevoIdUbicacion = 0;
                string nuevaUbicacion = "";
                if (cmbUbicacion.SelectedItem != null)
                {
                    DataRowView drv = (DataRowView)cmbUbicacion.SelectedItem;
                    nuevoIdUbicacion = Convert.ToInt32(drv["id_ubicacion"]);
                    nuevaUbicacion = drv["nombre"].ToString();
                }

                // Obtener nuevo tipo de contenedor
                int nuevoIdTipoContenedor = idTipoContenedorOriginal;
                if (cmbTipoContenedor.SelectedItem != null)
                {
                    if (cmbTipoContenedor.SelectedItem is ComboBoxItem item)
                        nuevoIdTipoContenedor = item.Id;
                    else if (cmbTipoContenedor.SelectedItem is DataRowView drv)
                        nuevoIdTipoContenedor = Convert.ToInt32(drv["id_tipo_contenedor"]);
                }

                // ✅ REGISTRAR EN CARGA_INVENTARIO COMO AJUSTE
                string queryInsertAjuste = @"
            INSERT INTO carga_inventario (
                no_cajon, op, lote, kilos, costo, humedad, 
                fecha_produccion, descripcion, id_estado, ubicacion, 
                tipo_carga, id_usuario, observaciones, id_tipo_contenedor, turno
            ) VALUES (
                @no_cajon, @op, @lote, @kilos, @costo, @humedad,
                @fecha_produccion, @descripcion, @id_estado, @ubicacion,
                @tipo_carga, @id_usuario, @observaciones, @id_tipo_contenedor, @turno
            ) RETURNING id_carga";

                decimal? costo = null;
                if (!string.IsNullOrWhiteSpace(txtCosto.Text) && decimal.TryParse(txtCosto.Text, out decimal costoValue))
                    costo = costoValue;

                decimal? humedad = null;
                if (!string.IsNullOrWhiteSpace(txtHumedad.Text) && decimal.TryParse(txtHumedad.Text, out decimal humedadValue))
                    humedad = humedadValue;

                var parametersAjuste = new List<NpgsqlParameter>
        {
            new NpgsqlParameter("@no_cajon", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Convert.ToInt32(cajonOriginal) },
            new NpgsqlParameter("@op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = opOriginal },
            new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = loteOriginal },
            new NpgsqlParameter("@kilos", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = kilos },
            new NpgsqlParameter("@fecha_produccion", NpgsqlTypes.NpgsqlDbType.Date) { Value = dtpFechaProduccion.Value },
            new NpgsqlParameter("@descripcion", NpgsqlTypes.NpgsqlDbType.Text) { Value = txtDescripcion.Text },
            new NpgsqlParameter("@id_estado", NpgsqlTypes.NpgsqlDbType.Integer) { Value = nuevoIdEstado },
            new NpgsqlParameter("@ubicacion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nuevaUbicacion },
            new NpgsqlParameter("@tipo_carga", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = "ajuste" },
            new NpgsqlParameter("@id_usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
            new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = $"AJUSTE EDITADO por {nombreUsuarioActual}: Cajón {cajonOriginal} (OP:{opOriginal}, Lote:{loteOriginal}) - Kilos: {kilosOriginal} → {kilos} - Estado: {estadoOriginal} → {nuevoEstado} - Ubicación: {ubicacionOriginal} → {nuevaUbicacion}" },
            new NpgsqlParameter("@id_tipo_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = nuevoIdTipoContenedor },
            new NpgsqlParameter("@turno", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = ! string.IsNullOrWhiteSpace(cmbTurno.Text) ? cmbTurno.Text :(DateTime.Now.Hour < 12 ? "1" :(DateTime.Now.Hour < 18 ? "2" : "3")) }
        };

                // Agregar costo y humedad si tienen valor
                parametersAjuste.Add(new NpgsqlParameter("@costo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = costo.HasValue ? (object)costo.Value : DBNull.Value });
                parametersAjuste.Add(new NpgsqlParameter("@humedad", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = humedad.HasValue ? (object)humedad.Value : DBNull.Value });

                string errorMessage;
                int idCargaActual = dbHelper.ExecuteScalarIntWithError(queryInsertAjuste, out errorMessage, parametersAjuste.ToArray());

                if (idCargaActual > 0)
                {
                    // Procesar la carga de ajuste
                    string sqlProcesar = "SELECT procesar_carga_inventario(@p_id_carga)";
                    NpgsqlParameter[] parametersProcesar = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@p_id_carga", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idCargaActual }
                    };

                    DataTable resultado = dbHelper.ExecuteSelectQueryWithUserFriendlyError(sqlProcesar, out errorMessage, parametersProcesar);

                    if (resultado != null || string.IsNullOrEmpty(errorMessage))
                    {
                        // También registrar movimiento de edición
                        string queryMovimiento = @"
                    INSERT INTO movimientos (id_contenedor, clasificacion, tipo_movimiento, responsable, observaciones, turno)
                    VALUES (@id_contenedor, 'Entrada', 'Recepcion', @responsable, @observaciones, @turno)";

                        NpgsqlParameter[] parametersMovimiento = new NpgsqlParameter[]
                        {
                    new NpgsqlParameter("@id_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idContenedor },
                    new NpgsqlParameter("@responsable", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = $"{nombreUsuarioActual} (Edición)" },
                    new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = $"AJUSTE EDITADO por {nombreUsuarioActual}: {txtDescripcion.Text}" },
                    new NpgsqlParameter("@turno", NpgsqlTypes.NpgsqlDbType.Varchar)
{
    Value = !string.IsNullOrWhiteSpace(cmbTurno.Text)
        ? cmbTurno.Text
        : (DateTime.Now.Hour < 12 ? "1" : (DateTime.Now.Hour < 18 ? "2" : "3"))
}
                        };

                        dbHelper.ExecuteNonQuery(queryMovimiento, parametersMovimiento);

                        MetroMessageBox.Show(this,
                            $"✅ Registro actualizado correctamente.\n\n" +
                            $"📦 Cajón: {cajonOriginal}\n" +
                            $"🏷️ OP: {opOriginal}\n" +
                            $"📋 Lote: {loteOriginal}\n" +
                            $"⚖️ Kilos: {kilosOriginal} kg → {kilos} kg\n" +
                            $"📌 Estado: {estadoOriginal} → {nuevoEstado}\n" +
                            $"📍 Ubicación: {ubicacionOriginal} → {nuevaUbicacion}\n\n" +
                            $"👤 Editado por: {nombreUsuarioActual}\n" +
                            $"🕒 Fecha/Hora: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n\n" +
                            $"Tipo de movimiento registrado como AJUSTE en trazabilidad.",
                            "Actualización Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Recargar inventario
                        CargarInventario();

                        // Salir del modo edición
                        SalirModoEdicion();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, $"Error al procesar el ajuste: {errorMessage}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MetroMessageBox.Show(this, $"Error al registrar el ajuste: {errorMessage}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al actualizar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== AGREGAR NUEVO REGISTRO (CÓDIGO ORIGINAL MODIFICADO) ====================
        private void AgregarNuevoRegistro()
        {
            // Validar campos obligatorios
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

            // Estado: Guardar el ID
            if (cmbEstado.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cmbEstado.SelectedItem;
                int idEstado = Convert.ToInt32(drv["id_estado"]);
                row.Cells["estado_combo"].Value = idEstado;
            }

            // Ubicación: Guardar el ID
            if (cmbUbicacion.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cmbUbicacion.SelectedItem;
                int idUbicacion = Convert.ToInt32(drv["id_ubicacion"]);
                row.Cells["ubicacion_combo"].Value = idUbicacion;
            }

            row.Cells["tipo_carga"].Value = cmbTipoCarga.Text;

            // Tipo de Contenedor: Guardar el ID
            if (cmbTipoContenedor.SelectedItem != null)
            {
                if (cmbTipoContenedor.SelectedItem is ComboBoxItem item)
                {
                    row.Cells["contenedor_combo"].Value = item.Id;
                }
                else if (cmbTipoContenedor.SelectedItem is DataRowView drv)
                {
                    row.Cells["contenedor_combo"].Value = Convert.ToInt32(drv["id_tipo_contenedor"]);
                }
            }

            // Turno: Guardar el valor seleccionado
            if (cmbTurno.SelectedItem != null)
            {
                row.Cells["turno_combo"].Value = cmbTurno.Text;
            }

            // Actualizar contador
            lblTotalRegistros.Text = $"Total registros: {dgvCajones.Rows.Count}";

            // Limpiar formulario
            LimpiarFormulario();

            // Cambiar a la tab de carga masiva
            tabControl.SelectedTab = tabMasiva;
        }
        // ==================== LIMPIAR FORMULARIO COMPLETO ====================
        private void LimpiarFormulario()
        {
            txtNoCajon.Text = "";
            txtOP.Text = "";
            txtLote.Text = "";
            txtKilos.Text = "";
            txtCosto.Text = "";
            txtHumedad.Text = "";
            dtpFechaProduccion.Value = DateTime.Now;
            txtDescripcion.Text = "";
            lblCostoReferencia.Text = "";
            cmbTipoCarga.SelectedIndex = 0;
            if (cmbTipoContenedor.SelectedIndex >= 0) cmbTipoContenedor.SelectedIndex = 0;
            if (cmbTurno.SelectedIndex >= 0) cmbTurno.SelectedIndex = 0;
            txtNoCajon.Focus();
        }
        // ==================== SALIR DEL MODO EDICIÓN ====================
        private void SalirModoEdicion()
        {
            esModoEdicion = false;
            filaSeleccionada = null;

            // Restaurar botón
            btnAgregar.Text = "➕ AGREGAR A LISTA";
            btnAgregar.Style = MetroFramework.MetroColorStyle.Default;

            // Habilitar campos
            txtNoCajon.Enabled = true;
            txtOP.Enabled = true;
            txtLote.Enabled = true;

            // Restaurar tipo de carga
            cmbTipoCarga.Enabled = true;
            cmbTipoCarga.SelectedIndex = 0;

            // Limpiar formulario
            LimpiarFormulario();

            // Volver a la pestaña de carga masiva
            tabControl.SelectedTab = tabMasiva;
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNoCajon.Text = "";
            txtOP.Text = "";
            txtLote.Text = "";
            txtKilos.Text = "";
            txtCosto.Text = "";
            txtHumedad.Text = "";
            dtpFechaProduccion.Value = DateTime.Now;
            txtDescripcion.Text = "";
            lblCostoReferencia.Text = "";
            cmbTipoCarga.SelectedIndex = 0;
            if (cmbTipoContenedor.SelectedIndex >= 0) cmbTipoContenedor.SelectedIndex = 0;
            if (cmbTurno.SelectedIndex >= 0) cmbTurno.SelectedIndex = 0;

            if (sender != null)
            {
                dgvCajones.Rows.Clear();
                lblTotalRegistros.Text = "Total registros: 0";
            }

            txtNoCajon.Focus();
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
                    parameters.Add(new NpgsqlParameter("@turno", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = row.Cells["turno_combo"].Value?.ToString() ?? "" });

                    // ✅ Costo (opcional)
                    if (row.Cells["costo"].Value == null || row.Cells["costo"].Value == DBNull.Value)
                        parameters.Add(new NpgsqlParameter("@costo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = DBNull.Value });
                    else
                        parameters.Add(new NpgsqlParameter("@costo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = Convert.ToDecimal(row.Cells["costo"].Value) });

                    // ✅ Humedad (opcional)
                    if (row.Cells["humedad"].Value == null || row.Cells["humedad"].Value == DBNull.Value)
                        parameters.Add(new NpgsqlParameter("@humedad", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = DBNull.Value });
                    else
                        parameters.Add(new NpgsqlParameter("@humedad", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = Convert.ToDecimal(row.Cells["humedad"].Value) });

                    // ✅ Tipo de Contenedor (ID)
                    if (row.Cells["contenedor_combo"].Value == null || row.Cells["contenedor_combo"].Value == DBNull.Value)
                        parameters.Add(new NpgsqlParameter("@id_tipo_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = DBNull.Value });
                    else
                        parameters.Add(new NpgsqlParameter("@id_tipo_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Convert.ToInt32(row.Cells["contenedor_combo"].Value) });

                    string queryInsert = @"
                        INSERT INTO carga_inventario (
                            no_cajon, op, lote, kilos, costo, humedad, 
                            fecha_produccion, descripcion, id_estado, ubicacion, 
                            tipo_carga, id_usuario, observaciones, id_tipo_contenedor, turno
                        ) VALUES (
                            @no_cajon, @op, @lote, @kilos, @costo, @humedad,
                            @fecha_produccion, @descripcion, @id_estado, @ubicacion,
                            @tipo_carga, @id_usuario, @observaciones, @id_tipo_contenedor, @turno
                        ) RETURNING id_carga";

                    string errorMessage;
                    int idCargaActual = dbHelper.ExecuteScalarIntWithError(queryInsert, out errorMessage, parameters.ToArray());

                    if (idCargaActual > 0)
                    {
                        string sqlProcesar = "SELECT procesar_carga_inventario(@p_id_carga)";
                        NpgsqlParameter[] parametersProcesar = new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@p_id_carga", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idCargaActual }
                        };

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

        private void metroButton1_Click(object sender, EventArgs e)
        {
            ProcesarCargaCompleta();
        }

        private void txtOP_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOP.Text))
            {
                lblCostoReferencia.Text = "";
                return;
            }

            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                string sql = "SELECT public.obtener_costo_op(@op, CURRENT_DATE) as costo";
                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
                        new NpgsqlParameter("@op", txtOP.Text.Trim())
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(sql, parameters);
                if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["costo"] != DBNull.Value)
                {
                    decimal costo = Convert.ToDecimal(dt.Rows[0]["costo"]);
                    if (costo > 0)
                    {
                        lblCostoReferencia.Text = $"💰 Costo referencial: ${costo:F2}/kg";
                        lblCostoReferencia.ForeColor = Color.Green;

                        if (string.IsNullOrWhiteSpace(txtCosto.Text))
                        {
                            txtCosto.Text = costo.ToString("F2");
                        }
                    }
                    else
                    {
                        lblCostoReferencia.Text = "⚠️ No hay costo registrado para esta OP";
                        lblCostoReferencia.ForeColor = Color.Orange;
                    }
                }
                else
                {
                    lblCostoReferencia.Text = "⚠️ No hay costo registrado para esta OP";
                    lblCostoReferencia.ForeColor = Color.Orange;
                }
            }
            catch (Exception ex)
            {
                lblCostoReferencia.Text = "Error al consultar costo";
                lblCostoReferencia.ForeColor = Color.Red;
            }
        }

        private void txtOP_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOP.Text))
            {
                txtCosto.Text = "";
                lblCostoReferencia.Text = "";
            }
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(tabControl.SelectedIndex == 0) 
            {
                pnlInferior.Visible = false;
            }
            else 
            {
                pnlInferior.Visible = true;
            }
        }

        private void grid_Inventario_SelectionChanged(object sender, EventArgs e)
        {
            if (grid_Inventario.SelectedRows.Count > 0)
            {
                filaSeleccionada = grid_Inventario.SelectedRows[0];
            }
        }

        private void btn_edit_inventario_Click(object sender, EventArgs e)
        {
            if (filaSeleccionada == null)
            {
                MetroMessageBox.Show(this, "Seleccione un registro del inventario para editar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Guardar datos originales para trazabilidad
            string cajonOriginal = filaSeleccionada.Cells["CAJON"].Value?.ToString();
            string opOriginal = filaSeleccionada.Cells["OP"].Value?.ToString();
            string loteOriginal = filaSeleccionada.Cells["LOTE"].Value?.ToString();
            string estadoOriginal = filaSeleccionada.Cells["ESTADO"].Value?.ToString();
            string ubicacionOriginal = filaSeleccionada.Cells["UBICACION"].Value?.ToString();
            decimal kilosOriginal = Convert.ToDecimal(filaSeleccionada.Cells["KILOS"].Value);
            string costoOriginal = filaSeleccionada.Cells["COSTO"].Value?.ToString();
            string humedadOriginal = filaSeleccionada.Cells["HUMEDAD"].Value?.ToString();

            // Cambiar a pestaña individual
            tabControl.SelectedTab = tabIndividual;

            // Activar modo edición
            esModoEdicion = true;

            // Llenar controles con los datos seleccionados
            txtNoCajon.Text = cajonOriginal;
            txtOP.Text = opOriginal;
            txtLote.Text = loteOriginal;

            if (filaSeleccionada.Cells["KILOS"].Value != null)
                txtKilos.Text = kilosOriginal.ToString();

            if (!string.IsNullOrEmpty(costoOriginal) && costoOriginal != "0" && costoOriginal != "0.00")
                txtCosto.Text = costoOriginal;
            else
                txtCosto.Text = "";

            if (!string.IsNullOrEmpty(humedadOriginal) && humedadOriginal != "0" && humedadOriginal != "0.00")
                txtHumedad.Text = humedadOriginal;
            else
                txtHumedad.Text = "";

            txtDescripcion.Text = $"EDITADO: Registro original del cajón {cajonOriginal} (OP: {opOriginal}, Lote: {loteOriginal}) - Estado anterior: {estadoOriginal}, Ubicación anterior: {ubicacionOriginal}";

            // ✅ Forzar tipo de carga a "ajuste" y deshabilitar
            cmbTipoCarga.SelectedItem = "ajuste";
            cmbTipoCarga.Enabled = false;

            // ✅ Establecer el estado seleccionado si es posible
            if (!string.IsNullOrEmpty(estadoOriginal))
            {
                foreach (var item in cmbEstado.Items)
                {
                    DataRowView drv = item as DataRowView;
                    if (drv != null && drv["nombre"].ToString() == estadoOriginal)
                    {
                        cmbEstado.SelectedItem = item;
                        break;
                    }
                }
            }

            // ✅ Establecer la ubicación seleccionada si es posible
            if (!string.IsNullOrEmpty(ubicacionOriginal))
            {
                foreach (var item in cmbUbicacion.Items)
                {
                    DataRowView drv = item as DataRowView;
                    if (drv != null && drv["nombre"].ToString() == ubicacionOriginal)
                    {
                        cmbUbicacion.SelectedItem = item;
                        break;
                    }
                }
            }

            // Cambiar texto del botón Agregar
            btnAgregar.Text = "✏️ ACTUALIZAR INVENTARIO";
            btnAgregar.Style = MetroFramework.MetroColorStyle.Orange;

            // Deshabilitar campos que no deben editarse
            txtNoCajon.Enabled = false;
            txtOP.Enabled = false;
            txtLote.Enabled = false;

            MetroMessageBox.Show(this, $"Editando registro:\nCajón: {cajonOriginal}\nOP: {opOriginal}\nLote: {loteOriginal}\n\nComplete los cambios y presione 'ACTUALIZAR INVENTARIO'.\nEl tipo de carga será 'ajuste' para mantener trazabilidad.",
                "Modo Edición", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

       
        // ==================== OBTENER TURNO ACTUAL ====================
        private string ObtenerTurnoActual()
        {
            // Si hay un turno seleccionado en el combobox, usarlo
            if (cmbTurno != null && !string.IsNullOrWhiteSpace(cmbTurno.Text))
                return cmbTurno.Text;

            // Si no, calcular según la hora actual
            int hora = DateTime.Now.Hour;
            if (hora < 12)
                return "1";      // Turno Matutino
            else if (hora < 18)
                return "2";      // Turno Vespertino
            else
                return "3";      // Turno Nocturno
        }

        // ==================== ELIMINAR INVENTARIO ====================
        private async void btn_delete_inventario_Click(object sender, EventArgs e)
        {
            if (filaSeleccionada == null)
            {
                MetroMessageBox.Show(this, "Seleccione un registro del inventario para eliminar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string cajon = filaSeleccionada.Cells["CAJON"].Value?.ToString();
            string op = filaSeleccionada.Cells["OP"].Value?.ToString();
            string lote = filaSeleccionada.Cells["LOTE"].Value?.ToString();
            string estado = filaSeleccionada.Cells["ESTADO"].Value?.ToString();
            string ubicacion = filaSeleccionada.Cells["UBICACION"].Value?.ToString();

            DialogResult result = MetroMessageBox.Show(this,
                $"⚠️ ¿Está SEGURO de eliminar el siguiente registro?\n\n" +
                $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                $"📦 Cajón: {cajon}\n" +
                $"🏷️ OP: {op}\n" +
                $"📋 Lote: {lote}\n" +
                $"⚖️ Kilos: {filaSeleccionada.Cells["KILOS"].Value}\n" +
                $"📌 Estado actual: {estado}\n" +
                $"📍 Ubicación: {ubicacion}\n" +
                $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                $"❌ ESTA ACCIÓN ES IRREVERSIBLE\n" +
                $"Se eliminará el contenedor y todo su historial de movimientos.\n" +
                $"La eliminación quedará registrada en la trazabilidad con tipo 'Eliminacion'.\n\n" +
                $"¿Desea continuar?",
                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            // Deshabilitar botones durante la operación
            btn_delete_inventario.Enabled = false;
            btn_edit_inventario.Enabled = false;

            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                // Usar la función de PostgreSQL para eliminar con trazabilidad
                string sqlEliminar = "SELECT public.eliminar_contenedor(@p_no_cajon, @p_op, @p_lote, @p_id_usuario, @p_observaciones)";

                string observaciones = $"Eliminación solicitada por {nombreUsuarioActual}\n" +
                                       $"Estado al eliminar: {estado}\n" +
                                       $"Ubicación al eliminar: {ubicacion}";

                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@p_no_cajon", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Convert.ToInt32(cajon) },
            new NpgsqlParameter("@p_op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = op },
            new NpgsqlParameter("@p_lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = lote },
            new NpgsqlParameter("@p_id_usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
            new NpgsqlParameter("@p_observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = observaciones }
                };

                string errorMessage;
                DataTable resultado = dbHelper.ExecuteSelectQueryWithUserFriendlyError(sqlEliminar, out errorMessage, parameters);

                if (resultado != null && resultado.Rows.Count > 0)
                {
                    string mensaje = resultado.Rows[0][0].ToString();

                    if (mensaje.StartsWith("✅"))
                    {
                        MetroMessageBox.Show(this, mensaje, "Eliminación Exitosa",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Recargar inventario
                        CargarInventario();
                        filaSeleccionada = null;
                    }
                    else
                    {
                        MetroMessageBox.Show(this, mensaje, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (!string.IsNullOrEmpty(errorMessage))
                {
                    MetroMessageBox.Show(this, $"Error al eliminar: {errorMessage}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Rehabilitar botones
                btn_delete_inventario.Enabled = true;
                btn_edit_inventario.Enabled = true;
            }
        }
    }
}