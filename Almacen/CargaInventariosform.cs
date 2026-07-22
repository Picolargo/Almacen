using Almacen.Helpers;
using MetroFramework;
using MetroFramework.Controls;
using MetroFramework.Forms;
using Npgsql;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Almacen
{
    public partial class CargaInventariosform : MetroForm
    {
        // ==================== VARIABLES ====================
        string connectionString = string.Empty;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private Form1 formPrincipal;
        // ✅ Variables para el modo edición
        private bool esModoEdicion = false;
        private DataGridViewRow filaSeleccionada = null;
        public CargaInventariosform(Form1 formPrincipal, int idUsuario, string nombreUsuario, string conexionStringVar)
        {
            this.formPrincipal = formPrincipal;
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            connectionString = conexionStringVar;
            InitializeComponent();
            CargarCombosFiltros();
            CargarCombos();
            CargarInventario();
            // CargarTrazabilidadGeneral(DateTime.Now.AddDays(-30), DateTime.Now, "");
            tabControl.SelectedIndex = 0;
        }

        private void CargarTrazabilidadGeneral(DateTime fechaInicio, DateTime fechaFin, string filtro = "")
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                // ✅ Consulta SIN la columna activo (usando eliminación física)
                string query = @"
            SELECT 
                TO_CHAR(m.fecha_movimiento, 'DD/MM/YYYY HH24:MI:SS') as FECHA_HORA,
                m.clasificacion as CLASIFICACION,
                m.tipo_movimiento as TIPO_MOVIMIENTO,
                c.no_cajon as CAJON,
                c.op as OP,
                c.lote as LOTE,
                c.kilos as KILOS,
                m.responsable as RESPONSABLE,
                m.turno as TURNO,
                m.observaciones as OBSERVACIONES,
                CASE 
                    WHEN m.tipo_movimiento = 'CargaInicial' THEN '📥 Carga Inicial'
                    WHEN m.tipo_movimiento = 'Recepcion' THEN '📥 Recepción/Ajuste'
                    WHEN m.tipo_movimiento = 'Produccion' THEN '📥 Entrada desde Producción'
                    WHEN m.tipo_movimiento = 'Embarques' THEN '📤 Salida a Embarques'
                    WHEN m.tipo_movimiento = 'Eliminacion' THEN '🗑️ ELIMINACIÓN'
                    ELSE m.tipo_movimiento
                END as MOVIMIENTO_DESCRIPCION,
                CASE 
                    WHEN m.tipo_movimiento = 'Eliminacion' THEN '🗑️ ELIMINADO'
                    WHEN c.id_contenedor IS NULL THEN '⚠️ NO ENCONTRADO'
                    ELSE '✅ ACTIVO'
                END as ESTADO_ACTUAL
            FROM movimientos m
            LEFT JOIN contenedores c ON m.id_contenedor = c.id_contenedor
            WHERE m.fecha_movimiento BETWEEN @fechaInicio AND @fechaFin + INTERVAL '1 day'
        ";

                // Agregar filtro de búsqueda si existe
                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    query += @" AND (c.no_cajon::TEXT ILIKE @filtro 
                      OR c.op ILIKE @filtro 
                      OR c.lote ILIKE @filtro
                      OR m.responsable ILIKE @filtro)";
                }

                query += " ORDER BY m.fecha_movimiento DESC";

                var parameters = new List<NpgsqlParameter>
        {
            new NpgsqlParameter("@fechaInicio", NpgsqlTypes.NpgsqlDbType.Date) { Value = fechaInicio.Date },
            new NpgsqlParameter("@fechaFin", NpgsqlTypes.NpgsqlDbType.Date) { Value = fechaFin.Date }
        };

                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    parameters.Add(new NpgsqlParameter("@filtro", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = $"%{filtro}%" });
                }

                dbHelper.LoadDataIntoDataGridView(query, gridTrazabilidadGeneral, parameters.ToArray());

                // Configurar colores según tipo de movimiento
                foreach (DataGridViewRow row in gridTrazabilidadGeneral.Rows)
                {
                    string tipoMovimiento = row.Cells["TIPO_MOVIMIENTO"]?.Value?.ToString();

                    if (tipoMovimiento == "Eliminacion")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                        row.DefaultCellStyle.Font = new Font(gridTrazabilidadGeneral.Font, FontStyle.Bold);
                    }
                    else if (tipoMovimiento == "CargaInicial")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                    else if (tipoMovimiento == "Recepcion")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                    }
                    else if (tipoMovimiento == "Embarques")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightBlue;
                    }
                    else if (tipoMovimiento == "Produccion")
                    {
                        row.DefaultCellStyle.BackColor = Color.Lavender;
                    }
                }

                // Mostrar total de registros
                int totalRegistros = gridTrazabilidadGeneral.Rows.Count;
                int totalEliminaciones = 0;

                foreach (DataGridViewRow row in gridTrazabilidadGeneral.Rows)
                {
                    if (row.Cells["TIPO_MOVIMIENTO"]?.Value?.ToString() == "Eliminacion")
                        totalEliminaciones++;
                }

                this.tabTrazabilidad.Text = $"📜 TRAZABILIDAD ({totalRegistros} movimientos - {totalEliminaciones} eliminaciones)";

                gridTrazabilidadGeneral.ClearSelection();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar trazabilidad: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CargarInventario()
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                // ======================================================== //
                // ✅ CONSULTA CORREGIDA: Filtrar solo inventario de Almacén //
                // ======================================================== //
                string query = @"
SELECT 
    v.no_cajon as CAJON,
    v.op as OP,
    v.lote as LOTE,
    v.kilos as KILOS,
    tc.nombre as TIPO_CONTENEDOR,
    v.costo as COSTO,
    v.humedad as HUMEDAD,
    v.estado_nombre as ESTADO,
    v.ubicacion as UBICACION,
    TO_CHAR(v.fecha_produccion, 'DD/MM/YYYY') as FECHA_PRODUCCION,
    TO_CHAR(v.fecha_estado, 'DD/MM/YYYY HH24:MI') as ULTIMO_CAMBIO
FROM v_estado_actual v
LEFT JOIN cat_tipos_contenedor tc ON tc.id_tipo_contenedor = v.id_tipo_contenedor
WHERE v.activo = true
  -- ✅ FILTRO CLAVE: Solo inventarios en Almacén (excluye Embarques y otros)
  AND v.estado_tipo NOT IN ('embarques', 'produccion')
ORDER BY v.fecha_produccion ASC, v.no_cajon ASC";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    grid_Inventario.DataSource = dt;
                    lblTotalRegistros.Text = $"Total: {dt.Rows.Count} registros";
                }
                else
                {
                    grid_Inventario.DataSource = null;
                    lblTotalRegistros.Text = "Total: 0 registros";
                }

                ConfigurarColumnasInventario();
                grid_Inventario.ClearSelection();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar inventario: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasInventario()
        {
            if (grid_Inventario.Columns.Contains("CAJON"))
            {
                grid_Inventario.Columns["CAJON"].HeaderText = "Cajón";
            }

            if (grid_Inventario.Columns.Contains("OP"))
            {
                grid_Inventario.Columns["OP"].HeaderText = "OP";
            }

            if (grid_Inventario.Columns.Contains("LOTE"))
            {
                grid_Inventario.Columns["LOTE"].HeaderText = "Lote";
            }

            if (grid_Inventario.Columns.Contains("KILOS"))
            {
                grid_Inventario.Columns["KILOS"].HeaderText = "Kilos";
                grid_Inventario.Columns["KILOS"].DefaultCellStyle.Format = "N2";
                grid_Inventario.Columns["KILOS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            // ✅ Nueva columna: Tipo Contenedor
            if (grid_Inventario.Columns.Contains("TIPO_CONTENEDOR"))
            {
                grid_Inventario.Columns["TIPO_CONTENEDOR"].HeaderText = "Tipo Contenedor";
                grid_Inventario.Columns["TIPO_CONTENEDOR"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (grid_Inventario.Columns.Contains("COSTO"))
            {
                grid_Inventario.Columns["COSTO"].HeaderText = "Costo";
                grid_Inventario.Columns["COSTO"].DefaultCellStyle.Format = "N2";
                grid_Inventario.Columns["COSTO"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (grid_Inventario.Columns.Contains("HUMEDAD"))
            {
                grid_Inventario.Columns["HUMEDAD"].HeaderText = "Humedad";
                grid_Inventario.Columns["HUMEDAD"].DefaultCellStyle.Format = "N2";
                grid_Inventario.Columns["HUMEDAD"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (grid_Inventario.Columns.Contains("ESTADO"))
            {
                grid_Inventario.Columns["ESTADO"].HeaderText = "Estado";
            }

            if (grid_Inventario.Columns.Contains("UBICACION"))
            {
                grid_Inventario.Columns["UBICACION"].HeaderText = "Ubicación";
            }

            if (grid_Inventario.Columns.Contains("FECHA_PRODUCCION"))
            {
                grid_Inventario.Columns["FECHA_PRODUCCION"].HeaderText = "Fecha Producción";
                grid_Inventario.Columns["FECHA_PRODUCCION"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (grid_Inventario.Columns.Contains("ULTIMO_CAMBIO"))
            {
                grid_Inventario.Columns["ULTIMO_CAMBIO"].HeaderText = "Último Cambio";
                grid_Inventario.Columns["ULTIMO_CAMBIO"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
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
            DataTable dtEstados = dbHelper.ExecuteSelectQuery(queryEstados);

            // Cargar cmbEstado (formulario)
            if (dtEstados != null && dtEstados.Rows.Count > 0)
            {
                cmbEstado.DataSource = dtEstados;
                cmbEstado.DisplayMember = "nombre";
                cmbEstado.ValueMember = "id_estado";
                cmbEstado.SelectedIndex = -1;
            }

            // ✅ Configurar estado_combo en el DataGridView
            DataGridViewComboBoxColumn cmbEstadoGrid = dgvCajones.Columns["estado_combo"] as DataGridViewComboBoxColumn;
            if (cmbEstadoGrid != null && dtEstados != null && dtEstados.Rows.Count > 0)
            {
                // Crear una copia del DataTable para evitar problemas de referencia
                DataTable dtEstadosGrid = dtEstados.Copy();
                cmbEstadoGrid.DataSource = dtEstadosGrid;
                cmbEstadoGrid.DisplayMember = "nombre";
                cmbEstadoGrid.ValueMember = "id_estado";
                cmbEstadoGrid.DataPropertyName = "id_estado";  // ✅ Importante: enlazar con la columna id_estado
            }

            // ==================== 2. Cargar Ubicaciones ====================
            string queryUbicaciones = @"SELECT id_ubicacion, nombre FROM cat_ubicaciones WHERE activo = TRUE ORDER BY nombre";
            DataTable dtUbicaciones = dbHelper.ExecuteSelectQuery(queryUbicaciones);

            // Cargar cmbUbicacion (formulario)
            if (dtUbicaciones != null && dtUbicaciones.Rows.Count > 0)
            {
                cmbUbicacion.DataSource = dtUbicaciones;
                cmbUbicacion.DisplayMember = "nombre";
                cmbUbicacion.ValueMember = "id_ubicacion";
                cmbUbicacion.SelectedIndex = -1;
            }

            // ✅ Configurar ubicacion_combo en el DataGridView
            DataGridViewComboBoxColumn cmbUbicacionGrid = dgvCajones.Columns["ubicacion_combo"] as DataGridViewComboBoxColumn;
            if (cmbUbicacionGrid != null && dtUbicaciones != null && dtUbicaciones.Rows.Count > 0)
            {
                DataTable dtUbicacionesGrid = dtUbicaciones.Copy();
                cmbUbicacionGrid.DataSource = dtUbicacionesGrid;
                cmbUbicacionGrid.DisplayMember = "nombre";
                cmbUbicacionGrid.ValueMember = "id_ubicacion";
                cmbUbicacionGrid.DataPropertyName = "ubicacion_id";  // ✅ Enlazar con la columna de ubicación
            }

            // ==================== 3. Cargar Tipos de Contenedor ====================
            string queryTiposContenedor = @"SELECT id_tipo_contenedor, nombre FROM cat_tipos_contenedor WHERE activo = TRUE ORDER BY nombre";
            DataTable dtTiposContenedor = dbHelper.ExecuteSelectQuery(queryTiposContenedor);

            // Cargar cmbTipoContenedor (formulario)
            if (dtTiposContenedor != null && dtTiposContenedor.Rows.Count > 0)
            {
                cmbTipoContenedor.DataSource = dtTiposContenedor;
                cmbTipoContenedor.DisplayMember = "nombre";
                cmbTipoContenedor.ValueMember = "id_tipo_contenedor";
                cmbTipoContenedor.SelectedIndex = -1;

                // ✅ Configurar contenedor_combo en el DataGridView
                DataGridViewComboBoxColumn cmbContenedorGrid = dgvCajones.Columns["contenedor_combo"] as DataGridViewComboBoxColumn;
                if (cmbContenedorGrid != null)
                {
                    DataTable dtTiposGrid = dtTiposContenedor.Copy();
                    cmbContenedorGrid.DataSource = dtTiposGrid;
                    cmbContenedorGrid.DisplayMember = "nombre";
                    cmbContenedorGrid.ValueMember = "id_tipo_contenedor";
                    cmbContenedorGrid.DataPropertyName = "id_tipo_contenedor";
                }

                // ✅ Configurar cmbFiltroTipoContenedor con opción "Todos"
                DataTable dtFiltroTipos = dtTiposContenedor.Copy();
                DataRow row = dtFiltroTipos.NewRow();
                row["id_tipo_contenedor"] = 0;
                row["nombre"] = "Todos";
                dtFiltroTipos.Rows.InsertAt(row, 0);

                cmbFiltroTipoContenedor.DataSource = dtFiltroTipos;
                cmbFiltroTipoContenedor.DisplayMember = "nombre";
                cmbFiltroTipoContenedor.ValueMember = "id_tipo_contenedor";
                cmbFiltroTipoContenedor.SelectedIndex = 0;
            }

            // ==================== 4. Configurar tipo_carga en DataGridView ====================
            DataGridViewComboBoxColumn cmbTipoCargaGrid = dgvCajones.Columns["tipo_carga"] as DataGridViewComboBoxColumn;
            if (cmbTipoCargaGrid != null)
            {
                cmbTipoCargaGrid.Items.Clear();
                cmbTipoCargaGrid.Items.AddRange(new object[] { "inicial", "adicional", "ajuste" });
            }

            // ==================== 5. Configurar turno_combo en DataGridView ====================
            DataGridViewComboBoxColumn cmbTurnoGrid = dgvCajones.Columns["turno_combo"] as DataGridViewComboBoxColumn;
            if (cmbTurnoGrid != null)
            {
                cmbTurnoGrid.Items.Clear();
                cmbTurnoGrid.Items.AddRange(new object[] { "1", "2", "3" });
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

                // 1. Obtener id_contenedor y datos actuales
                string queryGetId = @"
            SELECT c.id_contenedor, c.id_tipo_contenedor, c.kilos, c.costo, c.humedad, 
                   c.fecha_produccion, c.descripcion, c.costo_historico
            FROM contenedores c
            WHERE c.no_cajon = @no_cajon AND c.op = @op AND c.lote = @lote AND c.activo = TRUE";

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

                // 2. Obtener nuevo estado y ubicación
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

                // 3. Obtener nuevo tipo de contenedor
                int nuevoIdTipoContenedor = idTipoContenedorOriginal;
                if (cmbTipoContenedor.SelectedItem != null)
                {
                    if (cmbTipoContenedor.SelectedItem is ComboBoxItem item)
                        nuevoIdTipoContenedor = item.Id;
                    else if (cmbTipoContenedor.SelectedItem is DataRowView drv)
                        nuevoIdTipoContenedor = Convert.ToInt32(drv["id_tipo_contenedor"]);
                }

                // 4. Calcular costo y humedad
                decimal? costo = null;
                if (!string.IsNullOrWhiteSpace(txtCosto.Text) && decimal.TryParse(txtCosto.Text, out decimal costoValue))
                    costo = costoValue;

                decimal? humedad = null;
                if (!string.IsNullOrWhiteSpace(txtHumedad.Text) && decimal.TryParse(txtHumedad.Text, out decimal humedadValue))
                    humedad = humedadValue;

                // 5. Obtener fecha_produccion de la carga_inventario más reciente para este contenedor
                string queryGetFechaProduccion = @"
            SELECT fecha_produccion 
            FROM carga_inventario 
            WHERE no_cajon = @no_cajon AND op = @op AND lote = @lote
            ORDER BY fecha_carga DESC 
            LIMIT 1";

                NpgsqlParameter[] parametersFecha = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@no_cajon", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Convert.ToInt32(cajonOriginal) },
            new NpgsqlParameter("@op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = opOriginal },
            new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = loteOriginal }
                };

                DataTable dtFecha = dbHelper.ExecuteSelectQuery(queryGetFechaProduccion, parametersFecha);
                DateTime fechaProduccion = dtpFechaProduccion.Value;

                if (dtFecha != null && dtFecha.Rows.Count > 0 && dtFecha.Rows[0]["fecha_produccion"] != DBNull.Value)
                {
                    fechaProduccion = Convert.ToDateTime(dtFecha.Rows[0]["fecha_produccion"]);
                }

                // 6. ✅ ACTUALIZAR CONTENEDOR (UPDATE en lugar de INSERT)
                string queryUpdateContenedor = @"
            UPDATE contenedores 
            SET kilos = @kilos,
                costo = @costo,
                humedad = @humedad,
                descripcion = @descripcion,
                id_tipo_contenedor = @id_tipo_contenedor
            WHERE id_contenedor = @id_contenedor";

                NpgsqlParameter[] parametersUpdate = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@id_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idContenedor },
            new NpgsqlParameter("@kilos", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = kilos },
            new NpgsqlParameter("@costo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = costo.HasValue ? (object)costo.Value : DBNull.Value },
            new NpgsqlParameter("@humedad", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = humedad.HasValue ? (object)humedad.Value : DBNull.Value },
            new NpgsqlParameter("@descripcion", NpgsqlTypes.NpgsqlDbType.Text) { Value = txtDescripcion.Text },
            new NpgsqlParameter("@id_tipo_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = nuevoIdTipoContenedor }
                };

                int filasActualizadas = dbHelper.ExecuteNonQuery(queryUpdateContenedor, parametersUpdate);

                if (filasActualizadas > 0)
                {
                    // 7. ✅ DESACTIVAR ESTADO ACTUAL ANTERIOR
                    string queryDesactivarEstado = @"
                UPDATE estados_contenedor 
                SET es_actual = FALSE 
                WHERE id_contenedor = @id_contenedor AND es_actual = TRUE";

                    NpgsqlParameter[] parametersDesactivar = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@id_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idContenedor }
                    };

                    dbHelper.ExecuteNonQuery(queryDesactivarEstado, parametersDesactivar);

                    // 8. ✅ INSERTAR NUEVO ESTADO ACTUAL
                    string queryInsertEstado = @"
                INSERT INTO estados_contenedor (id_contenedor, id_estado, ubicacion, es_actual)
                VALUES (@id_contenedor, @id_estado, @ubicacion, TRUE)";

                    NpgsqlParameter[] parametersEstado = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@id_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idContenedor },
                new NpgsqlParameter("@id_estado", NpgsqlTypes.NpgsqlDbType.Integer) { Value = nuevoIdEstado },
                new NpgsqlParameter("@ubicacion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nuevaUbicacion }
                    };

                    dbHelper.ExecuteNonQuery(queryInsertEstado, parametersEstado);

                    // 9. ✅ REGISTRAR MOVIMIENTO DE EDICIÓN (SOLO PARA TRAZABILIDAD)
                    string turnoValue = ObtenerTurnoActual();
                    string queryMovimiento = @"
                INSERT INTO movimientos (id_contenedor, clasificacion, tipo_movimiento, responsable, observaciones, turno)
                VALUES (@id_contenedor, 'Entrada', 'Recepcion', @responsable, @observaciones, @turno)";

                    string observaciones = $"✏️ EDITADO por {nombreUsuarioActual}\n" +
                                           $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                                           $"📦 Cajón: {cajonOriginal}\n" +
                                           $"🏷️ OP: {opOriginal}\n" +
                                           $"📋 Lote: {loteOriginal}\n" +
                                           $"⚖️ Kilos: {kilosOriginal} → {kilos} kg\n" +
                                           $"📌 Estado: {estadoOriginal} → {nuevoEstado}\n" +
                                           $"📍 Ubicación: {ubicacionOriginal} → {nuevaUbicacion}\n" +
                                           $"🕒 Fecha: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";

                    NpgsqlParameter[] parametersMovimiento = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@id_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idContenedor },
                new NpgsqlParameter("@responsable", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreUsuarioActual },
                new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = observaciones },
                new NpgsqlParameter("@turno", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = turnoValue }
                    };

                    dbHelper.ExecuteNonQuery(queryMovimiento, parametersMovimiento);

                    // 10. ✅ ACTUALIZAR CARGA_INVENTARIO (actualizar la última carga)
                    // En lugar de insertar una nueva, actualizamos la última carga del contenedor
                    string queryUpdateCarga = @"
                UPDATE carga_inventario 
                SET kilos = @kilos,
                    costo = @costo,
                    humedad = @humedad,
                    descripcion = @descripcion,
                    id_estado = @id_estado,
                    ubicacion = @ubicacion,
                    id_tipo_contenedor = @id_tipo_contenedor,
                    observaciones = @observaciones
                WHERE no_cajon = @no_cajon 
                  AND op = @op 
                  AND lote = @lote
                  AND fecha_carga = (
                      SELECT MAX(fecha_carga) 
                      FROM carga_inventario ci2 
                      WHERE ci2.no_cajon = @no_cajon 
                        AND ci2.op = @op 
                        AND ci2.lote = @lote
                  )";

                    NpgsqlParameter[] parametersCarga = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@no_cajon", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Convert.ToInt32(cajonOriginal) },
                new NpgsqlParameter("@op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = opOriginal },
                new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = loteOriginal },
                new NpgsqlParameter("@kilos", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = kilos },
                new NpgsqlParameter("@costo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = costo.HasValue ? (object)costo.Value : DBNull.Value },
                new NpgsqlParameter("@humedad", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = humedad.HasValue ? (object)humedad.Value : DBNull.Value },
                new NpgsqlParameter("@id_estado", NpgsqlTypes.NpgsqlDbType.Integer) { Value = nuevoIdEstado },
                new NpgsqlParameter("@ubicacion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nuevaUbicacion },
                new NpgsqlParameter("@id_tipo_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = nuevoIdTipoContenedor },
                new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = $"✏️ EDITADO: {observaciones}" }
                    };

                    dbHelper.ExecuteNonQuery(queryUpdateCarga, parametersCarga);

                    // 11. ✅ Mostrar mensaje de éxito
                    string mensajeExito =
                        $"✅ REGISTRO ACTUALIZADO CORRECTAMENTE\n\n" +
                        $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                        $"📦 Cajón: {cajonOriginal}\n" +
                        $"🏷️ OP: {opOriginal}\n" +
                        $"📋 Lote: {loteOriginal}\n" +
                        $"⚖️ Kilos: {kilosOriginal} kg → {kilos} kg\n" +
                        $"📌 Estado: {estadoOriginal} → {nuevoEstado}\n" +
                        $"📍 Ubicación: {ubicacionOriginal} → {nuevaUbicacion}\n" +
                        $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                        $"👤 Editado por: {nombreUsuarioActual}\n" +
                        $"🕒 Fecha/Hora: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n" +
                        $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        $"✅ El registro ha sido actualizado correctamente.\n" +
                        $"La edición quedó registrada en la trazabilidad.";

                    MetroMessageBox.Show(this, mensajeExito, "Actualización Exitosa",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 12. ✅ Recargar inventario y salir del modo edición
                    CargarInventario();
                    SalirModoEdicion();
                }
                else
                {
                    MetroMessageBox.Show(this, "No se pudo actualizar el registro. Intente nuevamente.", "Error",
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

            // ✅ Asignar Estado (ID)
            if (cmbEstado.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cmbEstado.SelectedItem;
                int idEstado = Convert.ToInt32(drv["id_estado"]);
                row.Cells["id_estado"].Value = idEstado;  // ✅ Columna oculta
                row.Cells["estado_combo"].Value = idEstado;  // ✅ ComboBox visible
            }

            // ✅ Asignar Ubicación (ID)
            if (cmbUbicacion.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cmbUbicacion.SelectedItem;
                int idUbicacion = Convert.ToInt32(drv["id_ubicacion"]);
                row.Cells["ubicacion_combo"].Value = idUbicacion;
            }

            // ✅ Asignar Tipo de Contenedor (ID)
            if (cmbTipoContenedor.SelectedItem != null)
            {
                if (cmbTipoContenedor.SelectedItem is DataRowView drv)
                {
                    int idTipo = Convert.ToInt32(drv["id_tipo_contenedor"]);
                    row.Cells["contenedor_combo"].Value = idTipo;
                }
                else if (cmbTipoContenedor.SelectedItem is ComboBoxItem item)
                {
                    row.Cells["contenedor_combo"].Value = item.Id;
                }
            }

            // ✅ Asignar Tipo de Carga
            if (cmbTipoCarga.SelectedItem != null)
            {
                row.Cells["tipo_carga"].Value = cmbTipoCarga.Text;
            }

            // ✅ Asignar Turno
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

            // ✅ Restaurar botones
            btnAgregar.Visible = true;
            btnLimpiar.Visible = true;
            btnGuardarEdicion.Visible = false;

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
            try
            {
                // Verificar si hay filas en el DataGridView
                if (dgvCajones.Rows.Count == 0)
                {
                    // Si no hay filas, agregar una nueva con "No. Cajón" = 1
                    int rowIndex = dgvCajones.Rows.Add();
                    dgvCajones.Rows[rowIndex].Cells["no_cajon"].Value = 1;
                }
                else
                {
                    // Obtener la última fila (la más reciente)
                    DataGridViewRow ultimaFila = dgvCajones.Rows[dgvCajones.Rows.Count - 1];

                    // Obtener el valor actual de "No. Cajón" de la última fila
                    int ultimoNumeroCajon = 0;
                    if (ultimaFila.Cells["no_cajon"].Value != null &&
                        ultimaFila.Cells["no_cajon"].Value != DBNull.Value &&
                        !string.IsNullOrEmpty(ultimaFila.Cells["no_cajon"].Value.ToString()))
                    {
                        int.TryParse(ultimaFila.Cells["no_cajon"].Value.ToString(), out ultimoNumeroCajon);
                    }

                    // Agregar nueva fila
                    int rowIndex = dgvCajones.Rows.Add();
                    DataGridViewRow nuevaFila = dgvCajones.Rows[rowIndex];

                    // Asignar "No. Cajón" = último + 1
                    nuevaFila.Cells["no_cajon"].Value = ultimoNumeroCajon + 1;

                    // Función auxiliar para copiar valores de forma segura
                    CopiarValorCelda(ultimaFila, nuevaFila, "op");
                    CopiarValorCelda(ultimaFila, nuevaFila, "contenedor_combo");
                    CopiarValorCelda(ultimaFila, nuevaFila, "lote");
                    CopiarValorCelda(ultimaFila, nuevaFila, "fecha_produccion");
                    CopiarValorCelda(ultimaFila, nuevaFila, "tipo_carga");
                    CopiarValorCelda(ultimaFila, nuevaFila, "estado_combo");
                    CopiarValorCelda(ultimaFila, nuevaFila, "turno_combo");

                    // Opcional: Copiar también kilos, costo, etc.
                    // CopiarValorCelda(ultimaFila, nuevaFila, "kilos");
                    // CopiarValorCelda(ultimaFila, nuevaFila, "costo");
                }

                // Actualizar el contador de registros
                lblTotalRegistros.Text = $"Total registros: {dgvCajones.Rows.Count}";

                // Hacer scroll y seleccionar la nueva fila
                int nuevaFilaIndex = dgvCajones.Rows.Count - 1;
                dgvCajones.FirstDisplayedScrollingRowIndex = nuevaFilaIndex;
                dgvCajones.Rows[nuevaFilaIndex].Selected = true;
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this,
                    $"Error al agregar la fila: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        // Método auxiliar para copiar valores de forma segura
        private void CopiarValorCelda(DataGridViewRow filaOrigen, DataGridViewRow filaDestino, string nombreColumna)
        {
            if (filaOrigen.Cells[nombreColumna] != null &&
                filaOrigen.Cells[nombreColumna].Value != null &&
                filaOrigen.Cells[nombreColumna].Value != DBNull.Value)
            {
                filaDestino.Cells[nombreColumna].Value = filaOrigen.Cells[nombreColumna].Value;
            }
            else
            {
                // Si el valor es nulo, dejar la celda vacía o con un valor predeterminado
                filaDestino.Cells[nombreColumna].Value = null;
            }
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

        // Método para actualizar el grid del Form1
        private void ActualizarGridPrincipal()
        {
            if (formPrincipal != null && !formPrincipal.IsDisposed)
            {
                // Llamar al método público de Form1 para recargar el inventario
                formPrincipal.CargarInventario();
            }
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

        private void grid_Inventario_SelectionChanged(object sender, EventArgs e)
        {
            if (grid_Inventario.SelectedRows.Count > 0)
            {
                filaSeleccionada = grid_Inventario.SelectedRows[0];
            }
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
                return "3";      // Turno Nocturno//////////////////////////////////////////////////////////////////////////////
        }


        private void btnFiltrarTrazabilidad_Click(object sender, EventArgs e)
        {
            CargarTrazabilidadGeneral(dtpFechaInicio.Value, dtpFechaFin.Value, txtBuscarTrazabilidad.Text);
        }

        private void btnExportarTrazabilidad_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = "Exportar Trazabilidad";
                saveFileDialog.FileName = $"Trazabilidad_Completa_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    // Configurar licencia de EPPlus
                    ExcelPackage.License.SetNonCommercialPersonal("Reporte");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Trazabilidad");

                        // TÍTULO
                        worksheet.Cells["A1"].Value = "REPORTE DE TRAZABILIDAD";
                        worksheet.Cells["A1:L1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 16;
                        worksheet.Cells["A1"].Style.Font.Bold = true;
                        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                        // FECHA
                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                        worksheet.Cells["A2:L2"].Merge = true;
                        worksheet.Cells["A2"].Style.Font.Size = 10;
                        worksheet.Cells["A2"].Style.Font.Italic = true;

                        // ENCABEZADOS
                        int rowHeader = 4;
                        for (int i = 0; i < gridTrazabilidadGeneral.Columns.Count; i++)
                        {
                            var cell = worksheet.Cells[rowHeader, i + 1];
                            cell.Value = gridTrazabilidadGeneral.Columns[i].HeaderText;
                            cell.Style.Font.Bold = true;
                            cell.Style.Font.Color.SetColor(Color.White);
                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 174, 219));
                            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        // DATOS
                        int rowData = rowHeader + 1;
                        foreach (DataGridViewRow row in gridTrazabilidadGeneral.Rows)
                        {
                            if (row.IsNewRow) continue;

                            for (int i = 0; i < gridTrazabilidadGeneral.Columns.Count; i++)
                            {
                                var cell = worksheet.Cells[rowData, i + 1];
                                string valor = row.Cells[i].Value?.ToString() ?? "";
                                cell.Value = valor;

                                // Color según estado
                                if (gridTrazabilidadGeneral.Columns[i].Name == "estado_actual")
                                {
                                    if (valor.Contains("ACTIVO"))
                                    {
                                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(198, 239, 206));
                                    }
                                    else if (valor.Contains("ELIMINADO"))
                                    {
                                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 199, 206));
                                    }
                                }
                            }
                            rowData++;
                        }

                        // AJUSTAR COLUMNAS
                        worksheet.Cells.AutoFitColumns();

                        // GUARDAR
                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroMessageBox.Show(this,
                        $"✅ Trazabilidad exportada correctamente",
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

        private void btnBorrarFiltro_Click(object sender, EventArgs e)
        {
            // Limpiar los controles de filtro (ajusta según tus controles)
            txtBuscarTrazabilidad.Text = string.Empty;
            dtpFechaInicio.Value = DateTime.Now.AddDays(-30);
            dtpFechaFin.Value = DateTime.Now;

            // Cargar todas las trazabilidades
            CargarTrazabilidadGeneral(DateTime.Now.AddDays(-30), DateTime.Now, "");
        }

        private void CargaInventariosform_Load(object sender, EventArgs e)
        {
            // Cargar todas las trazabilidades
            CargarTrazabilidadGeneral(DateTime.Now.AddDays(-30), DateTime.Now, "");
        }

        private void txtNoCajon_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite solo dígitos y control
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

            // Opcional: Evita que comience con cero
            if (e.KeyChar == '0' && txtNoCajon.Text.Length == 0)
            {
                e.Handled = true;
            }
        }

        private void txtKilos_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ✅ Permitir solo números, punto decimal y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Bloquea el carácter
            }

            // ✅ Evitar múltiples puntos decimales
            if (e.KeyChar == '.' && (sender as MetroTextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtHumedad_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ✅ Permitir solo números, punto decimal y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Bloquea el carácter
            }

            // ✅ Evitar múltiples puntos decimales
            if (e.KeyChar == '.' && (sender as MetroTextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }
        private void btnGuardarEdicion_Click(object sender, EventArgs e)
        {
            // Llamar al método ActualizarInventario
            ActualizarInventario();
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

            txtDescripcion.Text = $"EDITADO: Registro original del cajón {cajonOriginal} (OP: {opOriginal}, Lote: {loteOriginal})";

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

            // ✅ Ocultar botón "AGREGAR A LISTA" y mostrar "GUARDAR EDICIÓN"
            btnAgregar.Visible = false;
            btnLimpiar.Visible = false;
            btnGuardarEdicion.Visible = true;

            // Deshabilitar campos que no deben editarse
            txtNoCajon.Enabled = false;
            txtOP.Enabled = false;
            txtLote.Enabled = false;

            MessageBox.Show($"Editando registro:\nCajón: {cajonOriginal}\nOP: {opOriginal}\nLote: {loteOriginal}\n\nComplete los cambios y presione 'GUARDAR EDICIÓN'.",
                "Modo Edición", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btn_delete_inventario_Click(object sender, EventArgs e)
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
            string kilos = filaSeleccionada.Cells["KILOS"].Value?.ToString();

            DialogResult result = MessageBox.Show(
                $"⚠️ ¿Está SEGURO de eliminar el siguiente registro?\n\n" +
                $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                $"📦 Cajón: {cajon}\n" +
                $"🏷️ OP: {op}\n" +
                $"📋 Lote: {lote}\n" +
                $"⚖️ Kilos: {kilos}\n" +
                $"📌 Estado actual: {estado}\n" +
                $"📍 Ubicación: {ubicacion}\n" +
                $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                $"❌ ESTA ACCIÓN ES IRREVERSIBLE\n" +
                $"Se marcará como ELIMINADO (no será visible en inventario activo).\n" +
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

                // 1. Obtener el id_contenedor
                string queryGetId = @"
 SELECT id_contenedor 
 FROM contenedores 
 WHERE no_cajon = @no_cajon AND op = @op AND lote = @lote AND (activo IS NULL OR activo = TRUE)";

                NpgsqlParameter[] parametersGetId = new NpgsqlParameter[]
                {
 new NpgsqlParameter("@no_cajon", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Convert.ToInt32(cajon) },
 new NpgsqlParameter("@op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = op },
 new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = lote }
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(queryGetId, parametersGetId);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this, "No se encontró el registro en la base de datos.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int idContenedor = Convert.ToInt32(dt.Rows[0]["id_contenedor"]);
                string turnoEliminacion = ObtenerTurnoActual();

                // ✅ 2. Obtener datos del contenedor (CORREGIDO - sin id_estado)
                string queryGetDatos = @"
 SELECT c.costo, c.humedad, c.fecha_produccion, c.descripcion, c.id_tipo_contenedor,
        ec.id_estado, ec.ubicacion
 FROM contenedores c
 LEFT JOIN estados_contenedor ec ON c.id_contenedor = ec.id_contenedor AND ec.es_actual = TRUE
 WHERE c.id_contenedor = @id_contenedor";

                NpgsqlParameter[] parametersGetDatos = new NpgsqlParameter[]
                {
 new NpgsqlParameter("@id_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idContenedor }
                };

                DataTable dtDatos = dbHelper.ExecuteSelectQuery(queryGetDatos, parametersGetDatos);

                object costo = DBNull.Value;
                object humedad = DBNull.Value;
                object fechaProduccion = DBNull.Value;
                string descripcion = "";
                int idEstado = 1; // Valor por defecto
                object idTipoContenedor = DBNull.Value;
                string ubicacionActual = ubicacion;

                if (dtDatos != null && dtDatos.Rows.Count > 0)
                {
                    costo = dtDatos.Rows[0]["costo"] ?? DBNull.Value;
                    humedad = dtDatos.Rows[0]["humedad"] ?? DBNull.Value;
                    fechaProduccion = dtDatos.Rows[0]["fecha_produccion"] ?? DateTime.Now.Date;
                    descripcion = dtDatos.Rows[0]["descripcion"]?.ToString() ?? "";
                    idEstado = dtDatos.Rows[0]["id_estado"] != DBNull.Value ? Convert.ToInt32(dtDatos.Rows[0]["id_estado"]) : 1;
                    idTipoContenedor = dtDatos.Rows[0]["id_tipo_contenedor"] ?? DBNull.Value;
                    if (dtDatos.Rows[0]["ubicacion"] != DBNull.Value)
                        ubicacionActual = dtDatos.Rows[0]["ubicacion"].ToString();
                }

                // ✅ 3. Registrar en carga_inventario como ajuste (trazabilidad histórica)
                string queryInsertCarga = @"
 INSERT INTO carga_inventario (
     no_cajon, op, lote, kilos, costo, humedad, 
     fecha_produccion, descripcion, id_estado, ubicacion, 
     tipo_carga, id_usuario, observaciones, id_tipo_contenedor, turno
 ) VALUES (
     @no_cajon, @op, @lote, @kilos, @costo, @humedad,
     @fecha_produccion, @descripcion, @id_estado, @ubicacion,
     'ajuste', @id_usuario, @observaciones, @id_tipo_contenedor, @turno
 )";

                string observaciones = $"🗑️ ELIMINACIÓN LÓGICA por {nombreUsuarioActual}\n" +
                                       $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                                       $"📦 Cajón: {cajon}\n" +
                                       $"🏷️ OP: {op}\n" +
                                       $"📋 Lote: {lote}\n" +
                                       $"⚖️ Kilos: {kilos}\n" +
                                       $"📌 Estado al eliminar: {estado}\n" +
                                       $"📍 Ubicación al eliminar: {ubicacionActual}\n" +
                                       $"🕒 Fecha eliminación: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";

                NpgsqlParameter[] parametersCarga = new NpgsqlParameter[]
                {
 new NpgsqlParameter("@no_cajon", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Convert.ToInt32(cajon) },
 new NpgsqlParameter("@op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = op },
 new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = lote },
 new NpgsqlParameter("@kilos", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = Convert.ToDecimal(kilos) },
 new NpgsqlParameter("@costo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = costo },
 new NpgsqlParameter("@humedad", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = humedad },
 new NpgsqlParameter("@fecha_produccion", NpgsqlTypes.NpgsqlDbType.Date) { Value = fechaProduccion },
 new NpgsqlParameter("@descripcion", NpgsqlTypes.NpgsqlDbType.Text) { Value = $"ELIMINADO: {descripcion}" },
 new NpgsqlParameter("@id_estado", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEstado },
 new NpgsqlParameter("@ubicacion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = ubicacionActual },
 new NpgsqlParameter("@id_usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
 new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = observaciones },
 new NpgsqlParameter("@id_tipo_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idTipoContenedor },
 new NpgsqlParameter("@turno", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = turnoEliminacion }
                };

                dbHelper.ExecuteNonQuery(queryInsertCarga, parametersCarga);

                // 4. Registrar movimiento de ELIMINACIÓN
                string queryMovimiento = @"
 INSERT INTO movimientos (
     id_contenedor, clasificacion, tipo_movimiento, responsable, observaciones, turno
 ) VALUES (
     @id_contenedor, 'Salida', 'Eliminacion', @responsable, @observaciones, @turno
 )";

                NpgsqlParameter[] parametersMovimiento = new NpgsqlParameter[]
                {
 new NpgsqlParameter("@id_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idContenedor },
 new NpgsqlParameter("@responsable", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreUsuarioActual },
 new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = observaciones },
 new NpgsqlParameter("@turno", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = turnoEliminacion }
                };

                dbHelper.ExecuteNonQuery(queryMovimiento, parametersMovimiento);

                // 5. Desactivar el estado actual
                string queryDesactivarEstado = @"
 UPDATE estados_contenedor 
 SET es_actual = FALSE 
 WHERE id_contenedor = @id_contenedor AND es_actual = TRUE";

                NpgsqlParameter[] parametersDesactivar = new NpgsqlParameter[]
                {
 new NpgsqlParameter("@id_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idContenedor }
                };

                dbHelper.ExecuteNonQuery(queryDesactivarEstado, parametersDesactivar);

                // 6. Marcar contenedor como INACTIVO (eliminación lógica)
                string queryUpdateActivo = @"
 UPDATE contenedores 
 SET activo = FALSE 
 WHERE id_contenedor = @id_contenedor";

                NpgsqlParameter[] parametersUpdate = new NpgsqlParameter[]
                {
 new NpgsqlParameter("@id_contenedor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idContenedor }
                };

                int filasAfectadas = dbHelper.ExecuteNonQuery(queryUpdateActivo, parametersUpdate);

                if (filasAfectadas > 0)
                {
                    string mensajeExito =
                        $"✅ ELIMINACIÓN LÓGICA EXITOSA\n\n" +
                        $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                        $"📦 Cajón: {cajon}\n" +
                        $"🏷️ OP: {op}\n" +
                        $"📋 Lote: {lote}\n" +
                        $"⚖️ Kilos: {kilos} kg\n" +
                        $"📌 Estado: {estado}\n" +
                        $"📍 Ubicación: {ubicacionActual}\n" +
                        $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                        $"👤 Eliminado por: {nombreUsuarioActual}\n" +
                        $"🕒 Fecha: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n" +
                        $"🔄 Turno: {turnoEliminacion}\n" +
                        $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                        $"🗑️ El registro ha sido marcado como ELIMINADO.\n" +
                        $"Ya no será visible en el inventario activo,\n" +
                        $"pero permanece en la trazabilidad para auditoría.";

                    MessageBox.Show(mensajeExito, "Eliminación Exitosa",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Recargar inventario (solo activos)
                    CargarInventario();

                    // Recargar trazabilidad (todos)
                    if (tabTrazabilidad != null)
                    {
                        CargarTrazabilidadGeneral(dtpFechaInicio.Value, dtpFechaFin.Value, txtBuscarTrazabilidad.Text);
                    }

                    filaSeleccionada = null;
                }
                else
                {
                    MetroMessageBox.Show(this, "No se pudo eliminar el registro. Intente nuevamente.", "Error",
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

        private void btn_expo_excel_Click(object sender, EventArgs e)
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
                saveFileDialog.Title = "Exportar Inventario";
                saveFileDialog.FileName = $"Inventario_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("Inventario");
                    int totalRegistros = 0;
                    decimal totalKilos = 0;
                    decimal totalCosto = 0;
                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Inventario");

                        // ========== TÍTULO ==========
                        worksheet.Cells["A1"].Value = "📦 REPORTE DE INVENTARIO";
                        worksheet.Cells["A1:K1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 18;
                        worksheet.Cells["A1"].Style.Font.Bold = true;
                        worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                        worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Row(1).Height = 35;

                        // ========== SUBTÍTULO CON FECHA ==========
                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                        worksheet.Cells["A2:K2"].Merge = true;
                        worksheet.Cells["A2"].Style.Font.Size = 10;
                        worksheet.Cells["A2"].Style.Font.Italic = true;
                        worksheet.Row(2).Height = 20;

                        // ========== ENCABEZADOS ==========
                        int rowHeader = 4;
                        string[] headers = { "Cajón", "OP", "Lote", "Kilos", "Costo", "Humedad", "Estado", "Ubicación", "Fecha Producción", "Último Cambio" };
                        string[] columns = { "CAJON", "OP", "LOTE", "KILOS", "COSTO", "HUMEDAD", "ESTADO", "UBICACION", "FECHA_PRODUCCION", "ULTIMO_CAMBIO" };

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

                            // Verificar si es la fila de total
                            bool esTotal = row.Cells["CAJON"]?.Value?.ToString()?.Contains("TOTAL") == true ||
                                           row.Cells["OP"]?.Value?.ToString()?.Contains("TOTAL") == true;

                            for (int i = 0; i < columns.Length; i++)
                            {
                                var cell = worksheet.Cells[rowData, i + 1];
                                object valor = row.Cells[columns[i]].Value;
                                string colName = columns[i];

                                if (valor == null || valor == DBNull.Value)
                                {
                                    cell.Value = "";
                                }
                                else
                                {
                                    cell.Value = valor;
                                }

                                // Alineación y formato según el tipo de columna
                                if (colName == "KILOS" || colName == "COSTO" || colName == "HUMEDAD")
                                {
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                    if (colName == "KILOS")
                                        cell.Style.Numberformat.Format = "#,##0.00";
                                    else if (colName == "COSTO")
                                        cell.Style.Numberformat.Format = "#,##0.00";
                                    else if (colName == "HUMEDAD")
                                        cell.Style.Numberformat.Format = "#,##0.00";
                                }
                                else if (colName == "FECHA_PRODUCCION" || colName == "ULTIMO_CAMBIO")
                                {
                                    if (DateTime.TryParse(valor?.ToString(), out DateTime fecha))
                                    {
                                        cell.Value = fecha;
                                        cell.Style.Numberformat.Format = "dd/MM/yyyy";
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
                                // Color según estado
                                else if (colName == "ESTADO")
                                {
                                    string estado = valor?.ToString() ?? "";
                                    if (estado.Contains("Liberado"))
                                    {
                                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(198, 239, 206));
                                    }
                                    else if (estado.Contains("Polilla"))
                                    {
                                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 199, 206));
                                    }
                                    else if (estado.Contains("Fumigado"))
                                    {
                                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 235, 156));
                                    }
                                    else if (estado.Contains("Rechazado"))
                                    {
                                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 199, 206));
                                    }
                                }
                            }

                            // Sumar totales (excepto fila de total)
                            if (!esTotal)
                            {
                                totalRegistros++;
                                if (decimal.TryParse(row.Cells["KILOS"]?.Value?.ToString(), out decimal kilos))
                                    totalKilos += kilos;
                                if (decimal.TryParse(row.Cells["COSTO"]?.Value?.ToString(), out decimal costo))
                                    totalCosto += costo;
                            }

                            rowData++;
                        }

                        // ========== PIE DE PÁGINA CON RESUMEN ==========
                        int rowFooter = rowData + 2;
                        worksheet.Cells[$"A{rowFooter}"].Value = "📊 RESUMEN";
                        worksheet.Cells[$"A{rowFooter}:K{rowFooter}"].Merge = true;
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Size = 12;

                        rowFooter++;
                        worksheet.Cells[$"A{rowFooter}"].Value = $"Total de registros: {totalRegistros}";
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"B{rowFooter}"].Value = $"Total Kilos: {totalKilos:N2}";
                        worksheet.Cells[$"B{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"C{rowFooter}"].Value = $"Total Costo: ${totalCosto:N2}";
                        worksheet.Cells[$"C{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"D{rowFooter}"].Value = $"Generado por: {nombreUsuarioActual}";
                        worksheet.Cells[$"D{rowFooter}"].Style.Font.Bold = true;

                        // ========== AJUSTAR COLUMNAS ==========
                        worksheet.Cells.AutoFitColumns();

                        // ========== GUARDAR ==========
                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroMessageBox.Show(this,
                        $"✅ Inventario exportado correctamente a Excel.\n\n" +
                        $"📊 {totalRegistros} registros exportados\n" +
                        $"⚖️ {totalKilos:N2} kilos totales\n" +
                        $"💰 ${totalCosto:N2} costo total",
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

        private void btnFiltrarInventario_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                string query = @"
SELECT 
    v.no_cajon as CAJON,
    v.op as OP,
    v.lote as LOTE,
    v.kilos as KILOS,
    tc.nombre as TIPO_CONTENEDOR,
    v.costo as COSTO,
    v.humedad as HUMEDAD,
    v.estado_nombre as ESTADO,
    v.ubicacion as UBICACION,
    TO_CHAR(v.fecha_produccion, 'DD/MM/YYYY') as FECHA_PRODUCCION,
    TO_CHAR(v.fecha_estado, 'DD/MM/YYYY HH24:MI') as ULTIMO_CAMBIO
FROM v_estado_actual v
LEFT JOIN cat_tipos_contenedor tc ON tc.id_tipo_contenedor = v.id_tipo_contenedor
WHERE v.activo = true
  AND v.estado_tipo NOT IN ('embarques', 'produccion')";

                // ========== CONSTRUIR FILTROS ==========
                // Filtro por Cajón
                if (!string.IsNullOrWhiteSpace(txtFiltroCajon_filtro.Text))
                {
                    if (int.TryParse(txtFiltroCajon_filtro.Text, out int cajon))
                        query += $" AND v.no_cajon = {cajon}";
                    else
                        query += $" AND v.no_cajon::TEXT ILIKE '%{txtFiltroCajon_filtro.Text}%'";
                }

                // Filtro por OP
                if (!string.IsNullOrWhiteSpace(txtFiltroOP_filtro.Text))
                {
                    query += $" AND v.op ILIKE '%{txtFiltroOP_filtro.Text}%'";
                }

                // Filtro por Lote
                if (!string.IsNullOrWhiteSpace(txtFiltroLote_filtro.Text))
                {
                    query += $" AND v.lote ILIKE '%{txtFiltroLote_filtro.Text}%'";
                }

                // Filtro por Kilos (rango)
                if (!string.IsNullOrWhiteSpace(txtFiltroKilosMin_filtro.Text))
                {
                    if (decimal.TryParse(txtFiltroKilosMin_filtro.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal kilosMin))
                        query += $" AND v.kilos >= {kilosMin.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
                }
                if (!string.IsNullOrWhiteSpace(txtFiltroKilosMax_filtro.Text))
                {
                    if (decimal.TryParse(txtFiltroKilosMax_filtro.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal kilosMax))
                        query += $" AND v.kilos <= {kilosMax.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
                }

                // Filtro por Costo (rango)
                if (!string.IsNullOrWhiteSpace(txtFiltroCostoMin_filtro.Text))
                {
                    if (decimal.TryParse(txtFiltroCostoMin_filtro.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal costoMin))
                        query += $" AND v.costo >= {costoMin.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
                }
                if (!string.IsNullOrWhiteSpace(txtFiltroCostoMax_filtro.Text))
                {
                    if (decimal.TryParse(txtFiltroCostoMax_filtro.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal costoMax))
                        query += $" AND v.costo <= {costoMax.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
                }

                // Filtro por Humedad (rango)
                if (!string.IsNullOrWhiteSpace(txtFiltroHumedadMin_filtro.Text))
                {
                    if (decimal.TryParse(txtFiltroHumedadMin_filtro.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal humedadMin))
                        query += $" AND v.humedad >= {humedadMin.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
                }
                if (!string.IsNullOrWhiteSpace(txtFiltroHumedadMax_filtro.Text))
                {
                    if (decimal.TryParse(txtFiltroHumedadMax_filtro.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal humedadMax))
                        query += $" AND v.humedad <= {humedadMax.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
                }

                // Filtro por Estado
                if (cmbFiltroEstado_filtro.SelectedItem != null && cmbFiltroEstado_filtro.Text != "Todos")
                {
                    query += $" AND v.estado_nombre = '{cmbFiltroEstado_filtro.Text}'";
                }

                // Filtro por Ubicación (como texto)
                if (cmbFiltroUbicacion_filtro.SelectedItem != null)
                {
                    string ubicacion = cmbFiltroUbicacion_filtro.Text;
                    if (ubicacion != "Todas" && ubicacion != "Todos")
                    {
                        query += $" AND v.ubicacion = '{ubicacion}'";
                    }
                }

                // Filtro por Tipo de Contenedor
                if (cmbFiltroTipoContenedor.SelectedItem != null)
                {
                    if (cmbFiltroTipoContenedor.SelectedItem is DataRowView drvTipo)
                    {
                        int idTipoContenedor = Convert.ToInt32(drvTipo["id_tipo_contenedor"]);
                        if (idTipoContenedor > 0)
                        {
                            query += $" AND tc.id_tipo_contenedor = {idTipoContenedor}";
                        }
                    }
                    else if (cmbFiltroTipoContenedor.SelectedItem is ComboBoxItem itemTipo)
                    {
                        if (itemTipo.Id > 0)
                        {
                            query += $" AND tc.id_tipo_contenedor = {itemTipo.Id}";
                        }
                    }
                }

                // Filtro por Fecha Producción (rango)
                if (dtpFiltroFechaProdDesde_filtro.Checked)
                {
                    query += $" AND v.fecha_produccion >= '{dtpFiltroFechaProdDesde_filtro.Value:yyyy-MM-dd}'";
                }
                if (dtpFiltroFechaProdHasta_filtro.Checked)
                {
                    query += $" AND v.fecha_produccion <= '{dtpFiltroFechaProdHasta_filtro.Value:yyyy-MM-dd}'";
                }

                query += @"
ORDER BY v.fecha_produccion ASC, v.no_cajon ASC";

                dbHelper.LoadDataIntoDataGridView(query, grid_Inventario);
                Application.DoEvents();
                ConfigurarColumnasInventario();

                int totalRegistros = grid_Inventario.Rows.Count;
                lblFiltrosInfo_filtro.Text = $"📊 {totalRegistros} registros encontrados";
                lblFiltrosInfo_filtro.Visible = true;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al aplicar filtros: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarFiltrosInventario_filtro_Click(object sender, EventArgs e)
        {
            // Limpiar todos los campos de filtro
            txtFiltroCajon_filtro.Clear();
            txtFiltroOP_filtro.Clear();
            txtFiltroLote_filtro.Clear();
            txtFiltroKilosMin_filtro.Clear();
            txtFiltroKilosMax_filtro.Clear();
            txtFiltroCostoMin_filtro.Clear();
            txtFiltroCostoMax_filtro.Clear();
            txtFiltroHumedadMin_filtro.Clear();
            txtFiltroHumedadMax_filtro.Clear();

            // Restablecer combos
            if (cmbFiltroEstado_filtro.Items.Count > 0)
                cmbFiltroEstado_filtro.SelectedIndex = 0;
            if (cmbFiltroUbicacion_filtro.Items.Count > 0)
                cmbFiltroUbicacion_filtro.SelectedIndex = 0;

            // ✅ Restablecer combo de Tipo Contenedor
            if (cmbFiltroTipoContenedor.Items.Count > 0)
                cmbFiltroTipoContenedor.SelectedIndex = 0;

            // Desmarcar fechas
            dtpFiltroFechaProdDesde_filtro.Checked = false;
            dtpFiltroFechaProdHasta_filtro.Checked = false;

            CargarInventario();
            lblFiltrosInfo_filtro.Text = "🧹 Filtros limpiados";
            lblFiltrosInfo_filtro.Visible = true;
        }
        private void CargarCombosFiltros()
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                // ✅ Cargar estados desde v_estado_actual (usando estado_nombre)
                string queryEstados = @"SELECT DISTINCT estado_nombre FROM v_estado_actual ORDER BY estado_nombre";
                DataTable dtEstados = dbHelper.ExecuteSelectQuery(queryEstados);

                if (dtEstados != null && dtEstados.Rows.Count > 0)
                {
                    DataRow row = dtEstados.NewRow();
                    row["estado_nombre"] = "Todos";
                    dtEstados.Rows.InsertAt(row, 0);

                    cmbFiltroEstado_filtro.DataSource = dtEstados;
                    cmbFiltroEstado_filtro.DisplayMember = "estado_nombre";
                    cmbFiltroEstado_filtro.ValueMember = "estado_nombre";
                    cmbFiltroEstado_filtro.SelectedIndex = 0;
                }

                // Cargar ubicaciones desde cat_ubicaciones
                string queryUbicaciones = @"SELECT id_ubicacion, nombre FROM cat_ubicaciones WHERE activo = TRUE ORDER BY nombre";
                DataTable dtUbicaciones = dbHelper.ExecuteSelectQuery(queryUbicaciones);

                if (dtUbicaciones != null && dtUbicaciones.Rows.Count > 0)
                {
                    DataRow row = dtUbicaciones.NewRow();
                    row["id_ubicacion"] = 0;
                    row["nombre"] = "Todas";
                    dtUbicaciones.Rows.InsertAt(row, 0);

                    cmbFiltroUbicacion_filtro.DataSource = dtUbicaciones;
                    cmbFiltroUbicacion_filtro.DisplayMember = "nombre";
                    cmbFiltroUbicacion_filtro.ValueMember = "id_ubicacion";
                    cmbFiltroUbicacion_filtro.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al cargar combos de filtros: {ex.Message}");
            }
        }

        private void dgvCajones_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // Ignorar errores de ComboBox cuando el valor no existe
            if (e.Exception is ArgumentException && e.ColumnIndex >= 0 && e.RowIndex >= 0)
            {
                // Si el error es de ComboBox, establecer un valor por defecto
                try
                {
                    if (dgvCajones.Columns[e.ColumnIndex] is DataGridViewComboBoxColumn)
                    {
                        // Si hay error, dejar la celda vacía
                        e.ThrowException = false;
                        return;
                    }
                }
                catch { }
            }

            // Para otros errores, mostrar mensaje
            e.ThrowException = false;
            // MetroMessageBox.Show(this, $"Error en celda: {e.Exception.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btn_procesar2_Click(object sender, EventArgs e)
        {
            ProcesarCargaCompleta();
            CargarTrazabilidadGeneral(DateTime.Now.AddDays(-30), DateTime.Now, "");
            CargarInventario();
            // Actualizar el grid del Form1
            ActualizarGridPrincipal();
        }

        private void CargaInventariosform_Shown(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BringToFront();
        }

        private void txtFiltroCajon_filtro_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ✅ Solo permitir números y teclas de control (Backspace, Enter, etc.)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Bloquea el carácter
            }
        }

        private void txtFiltroKilosMin_filtro_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ✅ Permitir solo números, punto decimal y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Bloquea el carácter
            }

            // ✅ Evitar múltiples puntos decimales
            if (e.KeyChar == '.' && (sender as MetroTextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtFiltroKilosMax_filtro_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ✅ Permitir solo números, punto decimal y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Bloquea el carácter
            }

            // ✅ Evitar múltiples puntos decimales
            if (e.KeyChar == '.' && (sender as MetroTextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtFiltroCostoMin_filtro_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ✅ Permitir solo números, punto decimal y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Bloquea el carácter
            }

            // ✅ Evitar múltiples puntos decimales
            if (e.KeyChar == '.' && (sender as MetroTextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtFiltroCostoMax_filtro_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ✅ Permitir solo números, punto decimal y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Bloquea el carácter
            }

            // ✅ Evitar múltiples puntos decimales
            if (e.KeyChar == '.' && (sender as MetroTextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtFiltroHumedadMin_filtro_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ✅ Permitir solo números, punto decimal y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Bloquea el carácter
            }

            // ✅ Evitar múltiples puntos decimales
            if (e.KeyChar == '.' && (sender as MetroTextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtFiltroHumedadMax_filtro_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ✅ Permitir solo números, punto decimal y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Bloquea el carácter
            }

            // ✅ Evitar múltiples puntos decimales
            if (e.KeyChar == '.' && (sender as MetroTextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtCosto_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ✅ Permitir solo números, punto decimal y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Bloquea el carácter
            }

            // ✅ Evitar múltiples puntos decimales
            if (e.KeyChar == '.' && (sender as MetroTextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }
    }
}