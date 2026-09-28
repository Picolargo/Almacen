using MetroFramework;
using MetroFramework.Controls;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Almacen
{
    public partial class RegistrarRetornoVentasForm : MetroForm
    {
        // ================================================================
        // VARIABLES
        // ================================================================
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;

        private DataTable dtVentasPendientes;

        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public RegistrarRetornoVentasForm(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();

            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            this.StartPosition = FormStartPosition.CenterParent;

            ConfigurarEstilos();
            ConfigurarToolTips();
            CargarVentasPendientes();
        }

        // ================================================================
        // CONFIGURACIÓN
        // ================================================================
        private void ConfigurarEstilos()
        {
            gridVentasPendientes.AutoGenerateColumns = false;
            gridVentasPendientes.AllowUserToAddRows = false;
            gridVentasPendientes.AllowUserToDeleteRows = false;
            gridVentasPendientes.ReadOnly = true;
            gridVentasPendientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridVentasPendientes.MultiSelect = false;
            gridVentasPendientes.RowHeadersVisible = false;
            gridVentasPendientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dtpFechaRetorno.Value = DateTime.Now;

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 999999;
            nudCantidad.Value = 1;
        }

        private void ConfigurarToolTips()
        {
            var toolTip = new ToolTip();
            toolTip.SetToolTip(txtFolioRetorno, "Folio único del retorno (ej. RTN-0001)");
            toolTip.SetToolTip(txtFolioVenta, "Folio de la venta original (opcional)");
            toolTip.SetToolTip(nudCantidad, "Cantidad de cajones que regresan");
            toolTip.SetToolTip(txtEntregadoPor, "Nombre de quien devuelve los cajones");
            toolTip.SetToolTip(btnGuardar, "Registrar el retorno en el sistema");
            toolTip.SetToolTip(btnCancelar, "Cancelar y cerrar el formulario");
        }

        // ================================================================
        // CARGA DE DATOS
        // ================================================================

        private void CargarVentasPendientes()
        {
            try
            {
                string query = @"
                    SELECT 
                        id_orden_salida,
                        folio_venta,
                        fecha_salida,
                        vendido_a,
                        logo,
                        cajones_vendidos,
                        cajones_retornados,
                        pendientes_retorno
                    FROM v_ventas_picolargo_pendientes_retorno
                    ORDER BY fecha_salida DESC";

                dtVentasPendientes = dbHelper.ExecuteSelectQuery(query);

                if (dtVentasPendientes != null && dtVentasPendientes.Rows.Count > 0)
                {
                    gridVentasPendientes.DataSource = dtVentasPendientes;
                    ConfigurarColumnasGrid();
                    gridVentasPendientes.Columns[0].Visible = false;
                }
                else
                {
                    gridVentasPendientes.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al cargar ventas pendientes: {ex.Message}");
            }
        }

        private void ConfigurarColumnasGrid()
        {
            gridVentasPendientes.Columns.Clear();

            var columns = new (string name, string header, string property, int fillWeight, bool numeric)[]
            {
                ("id_orden_salida", "ID", "id_orden_salida", 0, false),
                ("folio_venta", "Folio Venta", "folio_venta", 10, false),
                ("fecha_salida", "Fecha", "fecha_salida", 12, false),
                ("vendido_a", "Cliente", "vendido_a", 20, false),
                ("logo", "Logo", "logo", 15, false),
                ("cajones_vendidos", "Vendidos", "cajones_vendidos", 10, true),
                ("cajones_retornados", "Retornados", "cajones_retornados", 10, true),
                ("pendientes_retorno", "Pendientes", "pendientes_retorno", 10, true)
            };

            foreach (var col in columns)
            {
                if (!col.numeric && col.fillWeight == 0)
                {
                    gridVentasPendientes.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
                        Visible = false
                    });
                }
                else
                {
                    var column = new DataGridViewTextBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
                        FillWeight = col.fillWeight
                    };

                    if (col.numeric)
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        column.DefaultCellStyle.Format = "N0";
                    }

                    gridVentasPendientes.Columns.Add(column);
                }
            }

            if (gridVentasPendientes.Columns["fecha_salida"] != null)
            {
                gridVentasPendientes.Columns["fecha_salida"].DefaultCellStyle.Format = "dd/MM/yyyy";
                gridVentasPendientes.Columns["fecha_salida"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }
        }

        // ================================================================
        // EVENTOS
        // ================================================================
        private void gridVentasPendientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = gridVentasPendientes.Rows[e.RowIndex];
                if (row.DataBoundItem == null) return;

                DataRowView drv = (DataRowView)row.DataBoundItem;

                string folioVenta = drv["folio_venta"]?.ToString() ?? "";
                string logo = drv["logo"]?.ToString() ?? "";
                string cliente = drv["vendido_a"]?.ToString() ?? "";
                int pendientes = drv["pendientes_retorno"] != DBNull.Value
                    ? Convert.ToInt32(drv["pendientes_retorno"]) : 0;

                txtFolioVenta.Text = folioVenta;
                txtEntregadoPor.Text = cliente;
                TxtLogo.Text = logo;

                // Sugerir cantidad pendiente como máximo
                if (pendientes > 0)
                {
                    nudCantidad.Value = pendientes;
                    nudCantidad.Maximum = pendientes;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al seleccionar venta: {ex.Message}");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            RegistrarRetorno();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnActualizarVentas_Click(object sender, EventArgs e)
        {
            CargarVentasPendientes();
        }

        // ================================================================
        // REGISTRAR RETORNO
        // ================================================================
        private void RegistrarRetorno()
        {
            try
            {
                // ================================================================
                // VALIDACIONES
                // ================================================================

                if (string.IsNullOrWhiteSpace(txtFolioRetorno.Text))
                {
                    MetroMessageBox.Show(this, "El folio del retorno es obligatorio.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFolioRetorno.Focus();
                    return;
                }

                int cantidad = (int)nudCantidad.Value;
                if (cantidad <= 0)
                {
                    MetroMessageBox.Show(this, "La cantidad debe ser mayor a 0.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudCantidad.Focus();
                    return;
                }

                string folioRetorno = txtFolioRetorno.Text.Trim();
                string folioVentaOrigen = txtFolioVenta.Text.Trim();
                string entregadoPor = txtEntregadoPor.Text.Trim();
                string observaciones = txtObservaciones.Text.Trim();
                DateTime fechaRetorno = dtpFechaRetorno.Value;

                // ================================================================
                // DETERMINAR SI AFECTA inventario_cajones_vacios_picolargo
                // ================================================================
                bool esPicolargo = TxtLogo.Text.ToUpper().Contains("PICOLARGO");

                string mensajeConfirmacion = esPicolargo
                    ? "\n\n✅ Al ser Picolargo, se sumarán al inventario de cajones vacíos."
                    : "\n\nℹ️ Al no ser Picolargo, solo se registrará el retorno (no afecta inventario).";

                var confirm = MessageBox.Show(
                    $"¿Registrar retorno de cajones vacíos?\n\n" +
                    $"Folio retorno: {folioRetorno}\n" +
                    $"Folio venta origen: {(string.IsNullOrEmpty(folioVentaOrigen) ? "N/A" : folioVentaOrigen)}\n" +
                    $"Logo: {TxtLogo.Text}\n" +
                    $"Cantidad: {cantidad:N0} cajones\n" +
                    $"Entregado por: {(string.IsNullOrEmpty(entregadoPor) ? "N/A" : entregadoPor)}\n" +
                    $"Fecha: {fechaRetorno:dd/MM/yyyy}" +
                    mensajeConfirmacion,
                    "Confirmar retorno", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                // ================================================================
                // TRANSACCIÓN
                // ================================================================
                List<(string, NpgsqlParameter[])> commands = new List<(string, NpgsqlParameter[])>();

                // ✅ SOLO si es Picolargo: sumar a inventario
                if (esPicolargo)
                {
                    // Buscar el id del cajón en el inventario
                    string qSelect = @"
                        SELECT id_cajon_vacio 
                        FROM inventario_cajones_vacios_picolargo
                        WHERE logo = @logo AND activo = true 
                        LIMIT 1";

                    NpgsqlParameter[] selectParams = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = TxtLogo.Text.Trim() }
                    };

                    DataTable dt = dbHelper.ExecuteSelectQuery(qSelect, selectParams);
                    int idCajonVacio = 0;

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        idCajonVacio = Convert.ToInt32(dt.Rows[0]["id_cajon_vacio"]);
                    }

                    if (idCajonVacio > 0)
                    {
                        // UPDATE
                        string qUpdate = @"
                            UPDATE inventario_cajones_vacios_picolargo
                            SET cantidad = cantidad + @cantidad,
                                fecha_actualizacion = NOW(),
                                actualizado_por = @usuario
                            WHERE id_cajon_vacio = @id";

                        NpgsqlParameter[] updateParams = new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad },
                            new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                            new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idCajonVacio }
                        };
                        commands.Add((qUpdate, updateParams));
                    }
                    else
                    {
                        // INSERT (por si acaso el logo no existía en el inventario)
                        string qInsertCajon = @"
                            INSERT INTO inventario_cajones_vacios_picolargo
                                (logo, cantidad, created_at, created_by, activo, actualizado_por)
                            VALUES (@logo, @cantidad, NOW(), @usuario, true, @usuario)";

                        NpgsqlParameter[] insertCajonParams = new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = TxtLogo.Text.Trim() },
                            new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad },
                            new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual }
                        };
                        commands.Add((qInsertCajon, insertCajonParams));
                    }
                }
                // Si NO es Picolargo, no se ejecuta nada sobre inventario_cajones_vacios_picolargo

                // ================================================================
                // SIEMPRE: registrar el retorno en retornos_ventas_picolargo
                // ================================================================
                string qInsertRetorno = @"
                    INSERT INTO retornos_ventas_picolargo (
                        folio, folio_venta_origen, fecha_retorno,
                        logo, cantidad_cajones, entregado_por,
                        observaciones, id_usuario_registro, nombre_usuario, created_by
                    ) VALUES (
                        @folio, @folioVenta, @fecha,
                        @logo, @cantidad, @entregadoPor,
                        @observaciones, @usuario, @nombreUsuario, @usuario
                    )";

                NpgsqlParameter[] insertRetornoParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@folio", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = folioRetorno },
                    new NpgsqlParameter("@folioVenta", NpgsqlTypes.NpgsqlDbType.Varchar)
                        { Value = string.IsNullOrEmpty(folioVentaOrigen) ? (object)DBNull.Value : folioVentaOrigen },
                    new NpgsqlParameter("@fecha", NpgsqlTypes.NpgsqlDbType.Timestamp) { Value = fechaRetorno },
                    new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = TxtLogo.Text.Trim() },
                    new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad },
                    new NpgsqlParameter("@entregadoPor", NpgsqlTypes.NpgsqlDbType.Varchar)
                        { Value = string.IsNullOrEmpty(entregadoPor) ? (object)DBNull.Value : entregadoPor },
                    new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text)
                        { Value = string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones },
                    new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                    new NpgsqlParameter("@nombreUsuario", NpgsqlTypes.NpgsqlDbType.Varchar)
                        { Value = string.IsNullOrEmpty(nombreUsuarioActual) ? (object)DBNull.Value : nombreUsuarioActual }
                };
                commands.Add((qInsertRetorno, insertRetornoParams));

                // ================================================================
                // EJECUTAR TRANSACCIÓN
                // ================================================================
                if (!dbHelper.ExecuteInTransaction(commands, out string errorTx))
                {
                    MetroMessageBox.Show(this, $"Error al registrar el retorno: {errorTx}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string mensajeFinal = esPicolargo
                    ? "\n\n✅ Los cajones se sumaron al inventario Picolargo."
                    : "\n\nℹ️ El retorno quedó registrado (cajón no Picolargo, no afecta inventario).";

                MessageBox.Show(
                    $"✅ Retorno registrado correctamente.\n\n" +
                    $"Folio: {folioRetorno}\n" +
                    $"Logo: {TxtLogo.Text.Trim()}\n" +
                    $"Cantidad: {cantidad:N0} cajones" +
                    mensajeFinal,
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refrescar y cerrar
                CargarVentasPendientes();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al registrar retorno: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // VALIDACIONES DE TECLADO
        // ================================================================
        private void txtFolioRetorno_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }
    }
}