using MetroFramework;
using MetroFramework.Forms;
using Npgsql;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Telerik.WinControls.UI;
using Telerik.WinControls.UI.Barcode.Symbology;

namespace Almacen
{
    public partial class InventarioCajonesForm : MetroForm
    {
        // ================================================================
        // VARIABLES PRIVADAS
        // ================================================================
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private DataTable dtInventario;
        private DataTable dtEntradasDisponibles;
        private ToolTip toolTip = new ToolTip();
        private int idEntradaOrigenSeleccionada = 0;
        private DataRowView entradaOrigenSeleccionada = null;
        private string folio_global = string.Empty;
        private string productor_global = string.Empty;
        private string logo_global = string.Empty;
        private int saldoDisponible_global = 0;
        private string tipoCajon_global = string.Empty;
        private string destinoSalida_global = string.Empty;
        private string procedenciaSalida_global = string.Empty;

        private int idVariedadOrigen_global = 0;
        private string variedadOrigen_global = string.Empty;
        private string ubicacionOrigen_global = string.Empty;

        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public InventarioCajonesForm(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();
            this.AutoScrollMinSize = new Size(1350, 840);
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            this.StartPosition = FormStartPosition.CenterParent;

            ConfigurarEstilos();
            CargarCatalogos();
            CargarInventario();
            CargarEntradasDisponibles();
            CargarMultiColumnCombos();
            LimpiarCamposEntrada();
            LimpiarCamposSalida();
            ConfigurarToolTips();
            CargarCombos();
        }

        // ================================================================
        // CONFIGURACIÓN
        // ================================================================

        private void CargarMultiColumnCombos()
        {
            // Cargar ambos MultiColumnComboBox con los logos de AMBAS tablas
            // (picolargo y ajenos) y una columna "origen" para saber de cuál saldrá el stock.
            string query = @"
                SELECT id_cajon_vacio, logo, cantidad, 'PICOLARGO' AS origen FROM public.inventario_cajones_vacios_picolargo
                UNION ALL
                SELECT id_cajon_vacio, logo, cantidad, 'AJENO' AS origen FROM public.inventario_cajones_vacios_ajenos
                ORDER BY logo ASC, id_cajon_vacio ASC";
            string[] columnas = { "id_cajon_vacio", "logo", "cantidad", "origen" };
            string[] headers = { "ID", "Logo", "Cantidad", "Origen" };
            bool[] visibilidad = { false, true, true, true };

            // Cargar en el de SALIDA (segundo)
            dbHelper.LoadDataIntoMultiColumnComboBox(
                query,
                MultiColumnCbLogoSegundo,
                columnas,
                headers,
                visibilidad
            );
            MultiColumnCbLogoSegundo.SelectedIndex = -1;
            MultiColumnCbLogoSegundo.Text = "";
            MultiColumnCbLogoSegundo.Enabled = false; // Solo se habilita para VACIOS

            DatabaseHelper dbHelper2 = new DatabaseHelper(connectionString);

            string query2 = @"
                SELECT id_cajon_vacio, logo FROM public.inventario_cajones_vacios_picolargo
                UNION ALL
                SELECT id_cajon_vacio, logo FROM public.inventario_cajones_vacios_ajenos
                ORDER BY logo ASC, id_cajon_vacio ASC";
            dbHelper2.LoadDataIntoComboBox(query2, CbLogoEntrada, "logo", "id_cajon_vacio");

            CbLogoEntrada.SelectedIndex = -1;
            CbLogoEntrada.Text = "";


        }
        private void CargarCombos()
        {
            string query = @"
                    SELECT DISTINCT
            destino
            FROM v_movimientos_cajones 
            WHERE destino IS NOT NULL AND destino != ''
            ORDER BY destino DESC";

            DataTable dt = dbHelper.ExecuteSelectQuery(query);

            CbbDestinoEntrada.Items.Clear();

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    CbbDestinoEntrada.Items.Add(row["destino"].ToString());
                }
            }

            CbbDestinoEntrada.SelectedIndex = -1;

            query = @"
                    SELECT DISTINCT
                procedencia
                FROM v_movimientos_cajones 
                WHERE procedencia IS NOT NULL AND procedencia != ''
                ORDER BY procedencia DESC   ";

            DataTable dt2 = dbHelper.ExecuteSelectQuery(query);

            CbbProcedenciaEntrada.Items.Clear();

            if (dt2 != null)
            {
                foreach (DataRow row in dt2.Rows)
                {
                    CbbProcedenciaEntrada.Items.Add(row["procedencia"].ToString());
                }
            }
            CbbProcedenciaEntrada.SelectedIndex = -1;

            // Ubicaciones
            string queryUbicaciones = @"
                    SELECT u.id_ubicacion, u.nombre, u.tipo, tu.nombre AS tipo_nombre
                    FROM cat_ubicaciones u
                    JOIN cat_tipos_ubicacion tu ON u.tipo = tu.id_tipo_ubicacion
                    WHERE u.activo = true
                    ORDER BY u.nombre";

            DataTable dtUbicaciones = dbHelper.ExecuteSelectQuery(queryUbicaciones);
            cmbUbicacion.DataSource = dtUbicaciones;
            cmbUbicacion.DisplayMember = "nombre";
            cmbUbicacion.ValueMember = "id_ubicacion";
            cmbUbicacion.SelectedIndex = -1;
        }

        private void ConfigurarEstilos()
        {
            // Grid de movimientos
            gridMovimientos.AutoGenerateColumns = false;
            gridMovimientos.AllowUserToAddRows = false;
            gridMovimientos.AllowUserToDeleteRows = false;
            gridMovimientos.ReadOnly = true;
            gridMovimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridMovimientos.MultiSelect = false;
            gridMovimientos.RowHeadersVisible = false;
            gridMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Grid de entradas disponibles
            gridEntradasDisponibles.AutoGenerateColumns = false;
            gridEntradasDisponibles.AllowUserToAddRows = false;
            gridEntradasDisponibles.AllowUserToDeleteRows = false;
            gridEntradasDisponibles.ReadOnly = true;
            gridEntradasDisponibles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridEntradasDisponibles.MultiSelect = false;
            gridEntradasDisponibles.RowHeadersVisible = false;
            gridEntradasDisponibles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Fechas por defecto
            dtpFechaEntrada.Value = DateTime.Now;
            dtp_fecha_salida.Value = DateTime.Now;
            cmbTipoEntrada.SelectedIndex = -1;
            cmbAlmacenamientoEntrada.SelectedIndex = -1;
            cmbVariedadEntrada.SelectedIndex = -1;
            cmbChoferEntrada.SelectedIndex = -1;
            cmbProductorEntrada.SelectedIndex = -1;
            cbChoferSalida.SelectedIndex = -1;
            cmbTipoSalida.SelectedIndex = -1;

            // Deshabilitar botones de salida inicialmente
            btnRegistrarSalida.Enabled = false;
            nudCantidadSalida.Enabled = false;
            cbChoferSalida.Enabled = false;
            txtObservacionesSalida.Enabled = false;
            txtFolioSalida.Enabled = false;
            btnSeleccionarEntrada.Visible = false;
            gridEntradasDisponibles.Visible = false;
            lblEntradasDisponibles.Visible = false;
            lblEntradaSeleccionada.Visible = false;
            btnEditar.Enabled = false;
        }

        private void ConfigurarToolTips()
        {
            toolTip.SetToolTip(btnRegistrarEntrada, "Registrar una nueva entrada de cajones");
            toolTip.SetToolTip(btnRegistrarSalida, "Registrar una salida de cajones");
            toolTip.SetToolTip(btnSeleccionarEntrada, "Seleccionar la entrada de origen para la salida");
            toolTip.SetToolTip(btnLimpiar, "Limpiar los campos del formulario");
            toolTip.SetToolTip(btnExportarExcel, "Exportar a Excel");
            toolTip.SetToolTip(btnEliminar, "Eliminar el movimiento seleccionado");
            toolTip.SetToolTip(btn_close, "Cerrar el formulario");
        }

        //private void ConfigurarEventosSalida()
        //{
        //    cmbTipoSalida.SelectedIndexChanged += cmbTipoSalida_SelectedIndexChanged;
        //}

        // ================================================================
        // EVENTO: CAMBIO EN TIPO DE SALIDA
        // ================================================================

        private void cmbTipoSalida_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tipoSeleccionado = cmbTipoSalida.SelectedItem?.ToString() ?? "";

            if (tipoSeleccionado == "VACIOS")
            {
                // Modo: Salida de cajones vacíos
                gridEntradasDisponibles.Visible = false;
                lblEntradasDisponibles.Visible = false;
                btnSeleccionarEntrada.Visible = false;
                lblEntradaSeleccionada.Visible = false;

                // ✅ MOSTRAR Y HABILITAR cbProductorSalida
                cbProductorSalida.Visible = true;
                lbl_productor_salida.Visible = true;
                cbProductorSalida.Enabled = true;
                cbProductorSalida.SelectedIndex = -1;
                cbProductorSalida.Text = "";

                // Habilitar MultiColumnComboBox de logos
                MultiColumnCbLogoSegundo.Enabled = true;
                MultiColumnCbLogoSegundo.SelectedIndex = -1;
                MultiColumnCbLogoSegundo.Text = "";

                // Habilitar controles de salida
                btnRegistrarSalida.Enabled = true;
                nudCantidadSalida.Enabled = true;
                cbChoferSalida.Enabled = true;
                txtObservacionesSalida.Enabled = true;
                txtFolioSalida.Enabled = true;

                entradaOrigenSeleccionada = null;
                idEntradaOrigenSeleccionada = 0;

                nudCantidadSalida.Value = 0;
                nudCantidadSalida.Maximum = 99999;

                lblInfoSalida.Text = "📦 Seleccione el Productor, Logo y cantidad de cajones vacíos a retirar.";
                lblInfoSalida.Visible = true;
                lblInfoSalida.ForeColor = Color.DarkBlue;
            }
            else if (tipoSeleccionado == "LLENOS")
            {
                // Modo: Salida de cajones llenos
                MultiColumnCbLogoSegundo.Enabled = false;
                MultiColumnCbLogoSegundo.SelectedIndex = -1;
                MultiColumnCbLogoSegundo.Text = "";

                // ✅ OCULTAR cbProductorSalida (se toma del grid)
                cbProductorSalida.Visible = false;
                lbl_productor_salida.Visible = false;
                cbProductorSalida.Enabled = false;
                cbProductorSalida.SelectedIndex = -1;

                CargarEntradasDisponibles();

                btnRegistrarSalida.Enabled = false;
                nudCantidadSalida.Enabled = false;
                cbChoferSalida.Enabled = false;
                txtObservacionesSalida.Enabled = false;
                txtFolioSalida.Enabled = false;

                lblInfoSalida.Text = "Seleccione una entrada de\n cajones LLENOS de la tabla y\n presione el botón \n'Seleccionar Entrada'.";
                lblInfoSalida.Visible = true;
                lblInfoSalida.ForeColor = Color.DarkGreen;
            }
            else
            {
                // Ninguna selección
                MultiColumnCbLogoSegundo.Enabled = false;
                btnRegistrarSalida.Enabled = false;
                nudCantidadSalida.Enabled = false;
                cbChoferSalida.Enabled = false;
                txtObservacionesSalida.Enabled = false;
                txtFolioSalida.Enabled = false;
                lblInfoSalida.Visible = false;

                // ✅ OCULTAR cbProductorSalida
                cbProductorSalida.Visible = false;
                lbl_productor_salida.Visible = false;
                cbProductorSalida.Enabled = false;
                cbProductorSalida.SelectedIndex = -1;
            }
        }

        // ================================================================
        // EVENTO: SELECCIÓN DE LOGO EN SALIDA DE VACIOS
        // ================================================================

        private void MultiColumnCbLogoSegundo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Obtener el logo seleccionado del texto
                string logoSeleccionado = MultiColumnCbLogoSegundo.Text;

                if (string.IsNullOrWhiteSpace(logoSeleccionado))
                {
                    nudCantidadSalida.Maximum = 99999;
                    nudCantidadSalida.Value = 0;
                    lblInfoSalida.Text = "Seleccione un logo del catálogo.";
                    lblInfoSalida.ForeColor = Color.DarkBlue;
                    return;
                }

                int cantidadDisponible = 0;
                string origen = "";

                // ✅ INTENTAR OBTENER EL DataRowView SELECCIONADO
                DataRowView drv = MultiColumnCbLogoSegundo.SelectedItem as DataRowView;

                if (drv != null)
                {
                    // Si SelectedItem es válido, obtener la cantidad y el origen directamente
                    if (drv.Row.Table.Columns.Contains("cantidad") && drv["cantidad"] != DBNull.Value)
                    {
                        cantidadDisponible = Convert.ToInt32(drv["cantidad"]);
                    }
                    if (drv.Row.Table.Columns.Contains("origen") && drv["origen"] != DBNull.Value)
                    {
                        origen = drv["origen"].ToString();
                    }
                }
                else
                {
                    // ✅ SI SelectedItem es null, BUSCAR EN EL DataSource POR EL TEXTO
                    DataTable dt = MultiColumnCbLogoSegundo.DataSource as DataTable;
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        string logoEsc = logoSeleccionado.Replace("'", "''");
                        DataRow filaConStock = null;
                        DataRow[] rows = dt.Select($"logo = '{logoEsc}'");
                        foreach (DataRow r in rows)
                        {
                            if (r["cantidad"] == DBNull.Value) continue;
                            if (filaConStock == null || Convert.ToInt32(r["cantidad"]) > Convert.ToInt32(filaConStock["cantidad"]))
                                filaConStock = r;
                        }
                        if (filaConStock != null)
                        {
                            cantidadDisponible = Convert.ToInt32(filaConStock["cantidad"]);
                            if (filaConStock.Table.Columns.Contains("origen") && filaConStock["origen"] != DBNull.Value)
                                origen = filaConStock["origen"].ToString();
                        }
                    }
                }

                // Actualizar el máximo de la cantidad
                if (cantidadDisponible > 0)
                {
                    nudCantidadSalida.Maximum = cantidadDisponible;
                    nudCantidadSalida.Value = 0;

                    string etiquetaOrigen = string.IsNullOrWhiteSpace(origen) ? "" : $" [{origen}]";
                    lblInfoSalida.Text = $"✅ Logo: {logoSeleccionado}{etiquetaOrigen} | Disponibles: {cantidadDisponible} cajones";
                    lblInfoSalida.ForeColor = Color.Green;

                    // Guardar el logo seleccionado
                    MultiColumnCbLogoSegundo.Tag = logoSeleccionado;
                }
                else
                {
                    nudCantidadSalida.Maximum = 99999;
                    nudCantidadSalida.Value = 0;
                    lblInfoSalida.Text = $"⚠️ No se pudo encontrar el logo: {logoSeleccionado}";
                    lblInfoSalida.ForeColor = Color.Orange;
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al seleccionar logo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // CARGA DE CATÁLOGOS
        // ================================================================

        private void CargarCatalogos()
        {
            try
            {
                // Productores
                string queryProductores = @"
                    SELECT id_productor, nombre, procedencia 
                    FROM cat_productores 
                    WHERE activo = true 
                    ORDER BY nombre";

                DataTable dtProductores = dbHelper.ExecuteSelectQuery(queryProductores);
                cmbProductorEntrada.DataSource = dtProductores;
                cmbProductorEntrada.DisplayMember = "nombre";
                cmbProductorEntrada.ValueMember = "id_productor";
                cmbProductorEntrada.SelectedIndex = -1;

                // ✅ Copiar la tabla para el ComboBox de SALIDA (independiente)
                cbProductorSalida.DataSource = dtProductores.Copy();
                cbProductorSalida.DisplayMember = "nombre";
                cbProductorSalida.ValueMember = "id_productor";
                cbProductorSalida.SelectedIndex = -1;

                // Variedades
                string queryVariedades = @"
                    SELECT id_variedad, nombre 
                    FROM cat_variedades 
                    WHERE activo = true 
                    ORDER BY nombre";

                DataTable dtVariedades = dbHelper.ExecuteSelectQuery(queryVariedades);
                cmbVariedadEntrada.DataSource = dtVariedades;
                cmbVariedadEntrada.DisplayMember = "nombre";
                cmbVariedadEntrada.ValueMember = "id_variedad";
                cmbVariedadEntrada.SelectedIndex = -1;

                // Choferes para ENTRADA
                string queryChoferes = @"
                    SELECT id_chofer, nombre 
                    FROM cat_choferes 
                    WHERE activo = true 
                    ORDER BY nombre";

                DataTable dtChoferes = dbHelper.ExecuteSelectQuery(queryChoferes);
                cmbChoferEntrada.DataSource = dtChoferes;
                cmbChoferEntrada.DisplayMember = "nombre";
                cmbChoferEntrada.ValueMember = "id_chofer";
                cmbChoferEntrada.SelectedIndex = -1;

                // Choferes para SALIDA
                cbChoferSalida.DataSource = dtChoferes.Copy();
                cbChoferSalida.DisplayMember = "nombre";
                cbChoferSalida.ValueMember = "id_chofer";
                cbChoferSalida.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar catálogos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // CARGAR ENTRADAS DISPONIBLES PARA SALIDAS (MODIFICADO)
        // ================================================================

        private void CargarEntradasDisponibles()
        {
            try
            {
                string query = @"
            SELECT 
                id_entrada,
                fecha,
                folio,
                id_productor,
                productor,
                logo,
                tipo_almacenamiento,
                id_variedad,
                variedad,
                ubicacion,
                entrada,
                saldo_disponible,
                tipo_cajon,
                destino,
                procedencia,
                observaciones
            FROM v_entradas_disponibles
            ORDER BY fecha DESC";

                dtEntradasDisponibles = dbHelper.ExecuteSelectQuery(query);

                if (dtEntradasDisponibles != null && dtEntradasDisponibles.Rows.Count > 0)
                {
                    // ✅ Se asigna el DataTable limpio al grid
                    gridEntradasDisponibles.DataSource = dtEntradasDisponibles;
                    ConfigurarColumnasGridEntradas();
                    gridEntradasDisponibles.Visible = true;
                    lblEntradasDisponibles.Visible = true;
                    btnSeleccionarEntrada.Visible = true;
                    gridEntradasDisponibles.Columns[0].Visible = false;
                    gridEntradasDisponibles.ColumnHeadersHeight = 45;

                    // ✅ Limpiar el buscador de la salida
                    if (txtBuscar_entrada != null && !string.IsNullOrEmpty(txtBuscar_entrada.Text))
                    {
                        txtBuscar_entrada.TextChanged -= txtBuscar_entrada_TextChanged;
                        txtBuscar_entrada.Text = string.Empty;
                        txtBuscar_entrada.TextChanged += txtBuscar_entrada_TextChanged;
                    }
                }
                else
                {
                    gridEntradasDisponibles.DataSource = null;
                    gridEntradasDisponibles.Visible = false;
                    lblEntradasDisponibles.Visible = false;
                    btnSeleccionarEntrada.Visible = false;
                    lblEntradaSeleccionada.Visible = false;
                    btnRegistrarSalida.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this,
                    $"Error al cargar entradas disponibles: {ex.Message}\n\n" +
                    "Verifique que la vista v_entradas_disponibles exista.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                gridEntradasDisponibles.Visible = false;
                lblEntradasDisponibles.Visible = false;
                btnSeleccionarEntrada.Visible = false;
            }
        }

        private void ConfigurarColumnasGridEntradas()
        {
            gridEntradasDisponibles.Columns.Clear();

            var columns = new (string name, string header, string property, int fillWeight, bool visible)[]
   {
        ("id_entrada", "ID", "id_entrada", 0, false),
        ("id_variedad", "ID Variedad", "id_variedad", 0, false), // ✅ NUEVO (oculto)
        ("fecha", "Fecha", "fecha", 7, true),
        ("folio", "Folio", "folio", 6, true),
        ("productor", "Productor", "productor", 12, true),
        ("logo", "Logo", "logo", 18, true),
        ("variedad", "Variedad", "variedad", 6, true),          // ✅ NUEVO
        ("ubicacion", "Ubicación", "ubicacion", 10, false),
        ("tipo_almacenamiento", "Tipo", "tipo_almacenamiento", 7, false),
        ("entrada", "Entrada", "entrada", 6, false),
        ("saldo_disponible", "Disponible", "saldo_disponible", 6, true),
        ("tipo_cajon", "Tipo Cajón", "tipo_cajon", 7, false),
        ("destino", "Destino (Salida)", "destino", 8, false),
        ("procedencia", "Procedencia (Salida)", "procedencia", 8, false),
        ("observaciones", "Observaciones", "observaciones", 18, true)
   };

            foreach (var col in columns)
            {
                if (!col.visible)
                {
                    gridEntradasDisponibles.Columns.Add(new DataGridViewTextBoxColumn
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
                    var column = new DataGridViewTextBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
                        FillWeight = col.fillWeight
                    };

                    if (col.name.Contains("entrada") || col.name.Contains("saldo") || col.name.Contains("disponible"))
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    gridEntradasDisponibles.Columns.Add(column);
                }
            }
        }

        // ================================================================
        // CARGA DE MOVIMIENTOS DE CAJONES DE REFRIGERACION RENTADA ENTRADAS Y SALIDAS
        // ================================================================

        private void CargarInventario()
        {
            try
            {
                string query = @"
            SELECT 
                id_inventario,
                fecha,
                folio,
                productor,
                id_productor,
                id_variedad,
                variedad,
                logo,
                tipo_almacenamiento,
                tipo_movimiento,
                entrada,
                salida,
                tipo_carga,
                tipo_cajon,
                movimiento_descripcion,
                CASE 
                    WHEN tipo_movimiento = 'ENTRADA' THEN entrada
                    ELSE salida
                END AS cantidad,
                destino,
                procedencia,
                chofer,
                observaciones,
                fecha_registro,
                folio_origen,
                id_entrada_origen,
                ubicacion  -- ✅ NUEVA COLUMNA
            FROM v_movimientos_cajones
            ORDER BY fecha DESC, id_inventario DESC";

                dtInventario = dbHelper.ExecuteSelectQuery(query);

                if (dtInventario != null)
                {
                    gridMovimientos.DataSource = dtInventario;
                    ConfigurarColumnasGridMovimientos();
                    OcultarColumnaSiExiste("id_inventario");
                    OcultarColumnaSiExiste("id_productor");
                    OcultarColumnaSiExiste("id_variedad");
                    OcultarColumnaSiExiste("id_chofer");
                    OcultarColumnaSiExiste("id_entrada_origen");
                    lblTotalRegistros.Text = $"Total: {dtInventario.Rows.Count} registros";
                }
                else
                {
                    gridMovimientos.DataSource = null;
                    lblTotalRegistros.Text = "Total: 0 registros";
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar inventario: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void OcultarColumnaSiExiste(string columna)
        {
            if (gridMovimientos.Columns.Contains(columna))
            {
                gridMovimientos.Columns[columna].Visible = false;
            }
        }

        private void ConfigurarColumnasGridMovimientos()
        {
            gridMovimientos.Columns.Clear();

            var columns = new (string name, string header, string property, int fillWeight, bool visible)[]
            {
        ("id_inventario", "ID", "id_inventario", 0, false),
        ("id_productor", "ID Productor", "id_productor", 0, false),
        ("fecha", "Fecha", "fecha", 8, true),
        ("folio", "Folio", "folio", 8, true),
        ("productor", "Productor", "productor", 12, true),
        ("variedad", "Variedad", "variedad", 10, true),
        ("logo", "Logo", "logo", 10, true),
        ("tipo_almacenamiento", "Tipo", "tipo_almacenamiento", 8, true),
        ("ubicacion", "Ubicación", "ubicacion", 10, true), // ✅ NUEVA
        ("tipo_carga", "Tipo Carga", "tipo_carga", 8, true),
        ("movimiento_descripcion", "Movimiento", "movimiento_descripcion", 10, true),
        ("cantidad", "Cantidad", "cantidad", 6, true),
        ("tipo_cajon", "Tipo Cajón", "tipo_cajon", 8, true),
        ("destino", "Destino", "destino", 10, true),
        ("procedencia", "Procedencia", "procedencia", 10, true),
        ("chofer", "Chofer", "chofer", 10, true),
        ("observaciones", "Observaciones", "observaciones", 10, true),
        ("fecha_registro", "Registro", "fecha_registro", 10, true),
        ("folio_origen", "Folio Origen", "folio_origen", 8, true)
            };

            foreach (var col in columns)
            {
                if (!col.visible)
                {
                    gridMovimientos.Columns.Add(new DataGridViewTextBoxColumn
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
                    var column = new DataGridViewTextBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
                        FillWeight = col.fillWeight
                    };

                    if (col.name.Contains("cantidad") || col.name.Contains("entrada") || col.name.Contains("salida"))
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    gridMovimientos.Columns.Add(column);
                }
            }
        }

        // ================================================================
        // VALIDACIÓN DE PRÉSTAMO
        // ================================================================

        private bool EsPrestamo(string logo)
        {
            if (string.IsNullOrEmpty(logo))
                return false;
            return logo.ToUpper().Contains("PICOLARGO");
        }

        // Tabla física de saldos de vacíos según el logo:
        // PICOLARGO = empresa (inventario_cajones_vacios_picolargo),
        // cualquier otro logo = ajeno del productor (inventario_cajones_vacios_ajenos).
        private string TablaVaciosSegunLogo(string logo)
        {
            return EsPrestamo(logo)
                ? "inventario_cajones_vacios_picolargo"
                : "inventario_cajones_vacios_ajenos";
        }

        // ================================================================
        // REGISTRAR ENTRADA (MODIFICADO - SOPORTA VACIOS Y LLENOS)
        // ================================================================

        private void RegistrarEntrada()
        {
            try
            {
                if (!ValidarCamposEntrada())
                    return;

                DateTime fecha = dtpFechaEntrada.Value.Date;
                string folio = txtFolioEntrada.Text.Trim();
                int idProductor = Convert.ToInt32(cmbProductorEntrada.SelectedValue);
                string tipoEntrada = cmbTipoEntrada.SelectedItem?.ToString() ?? "";

                // ================================================================
                // ✅ VALORES SEGÚN TIPO DE ENTRADA
                // ================================================================
                object almacenamiento = DBNull.Value; // NULL por defecto para VACIOS
                object ubicacion = DBNull.Value;      // ✅ NUEVO: NULL por defecto para VACIOS
                int idVariedad = 0;

                if (tipoEntrada == "LLENOS")
                {
                    almacenamiento = cmbAlmacenamientoEntrada.SelectedItem?.ToString() ?? "CONVENCIONAL";
                    idVariedad = cmbVariedadEntrada.SelectedIndex >= 0 ? Convert.ToInt32(cmbVariedadEntrada.SelectedValue) : 0;

                    // ✅ Solo para LLENOS tomamos la ubicación
                    string ubicacionTexto = cmbUbicacion.Text?.Trim() ?? "";
                    ubicacion = string.IsNullOrEmpty(ubicacionTexto) ? (object)DBNull.Value : ubicacionTexto;
                }

                string logo = CbLogoEntrada.Text;
                int idChofer = cmbChoferEntrada.SelectedIndex >= 0 ? Convert.ToInt32(cmbChoferEntrada.SelectedValue) : 0;
                string chofer = cmbChoferEntrada.Text.Trim();
                string destino = CbbDestinoEntrada.Text.Trim();
                string procedencia = CbbProcedenciaEntrada.Text.Trim();
                string observaciones = txtObservacionesEntrada.Text.Trim();
                int cantidad = (int)nudCantidadEntrada.Value;

                bool esPrestamo = EsPrestamo(logo);

                // ================================================================
                // CASO 1: ENTRADA DE CAJONES VACIOS
                // ================================================================
                if (tipoEntrada == "VACIOS")
                {
                    string tablaVacios = TablaVaciosSegunLogo(logo);
                    string queryCheck = $@"SELECT cantidad FROM {tablaVacios} WHERE logo = @logo";
                    NpgsqlParameter[] checkParams = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo }
                    };

                    DataTable dtCheck = dbHelper.ExecuteSelectQuery(queryCheck, checkParams);

                    if (dtCheck != null && dtCheck.Rows.Count > 0)
                    {
                        int cantidadActual = Convert.ToInt32(dtCheck.Rows[0]["cantidad"]);
                        int nuevaCantidad = cantidadActual + cantidad;

                        string queryUpdate = $@"UPDATE {tablaVacios} 
                                      SET cantidad = @cantidad, 
                                          fecha_actualizacion = NOW(), 
                                          actualizado_por = @usuario
                                      WHERE logo = @logo";

                        NpgsqlParameter[] updateParams = new NpgsqlParameter[]
                        {
                    new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = nuevaCantidad },
                    new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                    new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo }
                        };

                        dbHelper.ExecuteNonQuery(queryUpdate, updateParams);
                    }
                    else
                    {
                        string queryInsert = $@"INSERT INTO {tablaVacios} 
                                      (logo, cantidad, created_at, created_by, activo)
                                      VALUES (@logo, @cantidad, NOW(), @usuario, true)";

                        NpgsqlParameter[] insertParams = new NpgsqlParameter[]
                        {
                    new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo },
                    new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad },
                    new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual }
                        };

                        dbHelper.ExecuteNonQuery(queryInsert, insertParams);
                    }
                }

                // ================================================================
                // REGISTRAR ENTRADA EN inventario_cajones
                // ================================================================
                string queryInventario = @"
            INSERT INTO inventario_cajones (
                fecha, folio, id_productor, logo, tipo_almacenamiento,
                id_variedad, id_chofer, nombre_chofer, destino, procedencia,
                observaciones, registrado_por, tipo_movimiento,
                entrada, tipo_carga, es_prestamo,
                ubicacion
            ) VALUES (
                @fecha, @folio, @id_productor, @logo, @tipo_almacenamiento,
                @id_variedad, @id_chofer, @nombre_chofer, @destino, @procedencia,
                @observaciones, @registrado_por, 'ENTRADA',
                @entrada, @tipo_carga, @es_prestamo,
                @ubicacion
            )";

                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@fecha", NpgsqlTypes.NpgsqlDbType.Date) { Value = fecha },
            new NpgsqlParameter("@folio", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = folio },
            new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProductor },
            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo },
            new NpgsqlParameter("@tipo_almacenamiento", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = almacenamiento },
            new NpgsqlParameter("@id_variedad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idVariedad > 0 ? (object)idVariedad : DBNull.Value },
            new NpgsqlParameter("@id_chofer", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idChofer > 0 ? (object)idChofer : DBNull.Value },
            new NpgsqlParameter("@nombre_chofer", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = chofer },
            new NpgsqlParameter("@destino", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(destino) ? (object)DBNull.Value : destino },
            new NpgsqlParameter("@procedencia", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(procedencia) ? (object)DBNull.Value : procedencia },
            new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones },
            new NpgsqlParameter("@registrado_por", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
            new NpgsqlParameter("@entrada", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad },
            new NpgsqlParameter("@tipo_carga", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = tipoEntrada },
            new NpgsqlParameter("@es_prestamo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = esPrestamo },
            new NpgsqlParameter("@ubicacion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = ubicacion }
                };

                int filasAfectadas = dbHelper.ExecuteNonQuery(queryInventario, parameters);

                if (filasAfectadas > 0)
                {
                    // ✅ RECALCULAR SALDOS desde cero
                    dbHelper.RecalcularInventarioSaldos();

                    CargarMultiColumnCombos();
                    CargarInventario();
                    CargarEntradasDisponibles();
                    LimpiarCamposEntrada();

                    // ✅ Refrescar TODOS los grids del Form1 (a través del helper)
                    RefrescarGridsForm1();
                }
                else
                {
                    MetroMessageBox.Show(this, "No se pudo registrar la entrada.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MetroMessageBox.Show(this,
                    "❌ El folio ya existe.\n\n" +
                    "Verifique que el folio no esté duplicado.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al registrar entrada: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // REGISTRAR SALIDA (MODIFICADO - SOPORTA VACIOS Y LLENOS)
        // ================================================================

        private void RegistrarSalida()
        {
            try
            {
                if (!ValidarCamposSalida())
                    return;

                string tipoSalida = cmbTipoSalida.SelectedItem?.ToString() ?? "";
                int cantidadSalida = (int)nudCantidadSalida.Value;
                string folioSalida = txtFolioSalida.Text.Trim();
                int idChoferSalida = cbChoferSalida.SelectedIndex >= 0 ? Convert.ToInt32(cbChoferSalida.SelectedValue) : 0;
                string nombreChoferSalida = cbChoferSalida.Text.Trim();
                string observacionesSalida = txtObservacionesSalida.Text.Trim();
                DateTime fecha = dtp_fecha_salida.Value.Date;

                // ================================================================
                // CASO 1: SALIDA DE CAJONES VACIOS
                // ================================================================
                if (tipoSalida == "VACIOS")
                {
                    // ✅ USAR .Text IGUAL QUE EN RegistrarEntrada()
                    string logoSeleccionado = MultiColumnCbLogoSegundo.Text;

                    if (string.IsNullOrWhiteSpace(logoSeleccionado))
                    {
                        MetroMessageBox.Show(this, "Seleccione un logo del catálogo de cajones vacíos.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // ✅ OBTENER LA CANTIDAD DISPONIBLE Y EL ORIGEN (PICOLARGO o AJENO)
                    int cantidadDisponible = 0;
                    string origenVacio = "";

                    // Primero intentar con SelectedItem
                    DataRowView drvLogo = MultiColumnCbLogoSegundo.SelectedItem as DataRowView;
                    if (drvLogo != null)
                    {
                        if (drvLogo.Row.Table.Columns.Contains("cantidad") && drvLogo["cantidad"] != DBNull.Value)
                            cantidadDisponible = Convert.ToInt32(drvLogo["cantidad"]);
                        if (drvLogo.Row.Table.Columns.Contains("origen") && drvLogo["origen"] != DBNull.Value)
                            origenVacio = drvLogo["origen"].ToString();
                    }
                    else
                    {
                        // Si SelectedItem es null, buscar en el DataSource (preferir la fila con más stock)
                        DataTable dt = MultiColumnCbLogoSegundo.DataSource as DataTable;
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            DataRow filaConStock = null;
                            DataRow[] rows = dt.Select($"logo = '{logoSeleccionado.Replace("'", "''")}'");
                            foreach (DataRow r in rows)
                            {
                                if (r["cantidad"] == DBNull.Value) continue;
                                if (filaConStock == null || Convert.ToInt32(r["cantidad"]) > Convert.ToInt32(filaConStock["cantidad"]))
                                    filaConStock = r;
                            }
                            if (filaConStock != null)
                            {
                                cantidadDisponible = Convert.ToInt32(filaConStock["cantidad"]);
                                if (filaConStock.Table.Columns.Contains("origen") && filaConStock["origen"] != DBNull.Value)
                                    origenVacio = filaConStock["origen"].ToString();
                            }
                        }
                    }

                    // Si por algún motivo no vino el origen, consultar directamente ambas tablas
                    if (string.IsNullOrWhiteSpace(origenVacio))
                    {
                        string qOrigen = @"
                            SELECT 'PICOLARGO' AS origen, cantidad FROM public.inventario_cajones_vacios_picolargo WHERE logo = @logo
                            UNION ALL
                            SELECT 'AJENO' AS origen, cantidad FROM public.inventario_cajones_vacios_ajenos WHERE logo = @logo
                            ORDER BY cantidad DESC LIMIT 1";
                        NpgsqlParameter[] origenParams = new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logoSeleccionado }
                        };
                        DataTable dtOrigen = dbHelper.ExecuteSelectQuery(qOrigen, origenParams);
                        if (dtOrigen != null && dtOrigen.Rows.Count > 0)
                        {
                            origenVacio = dtOrigen.Rows[0]["origen"].ToString();
                            if (cantidadDisponible <= 0 && dtOrigen.Rows[0]["cantidad"] != DBNull.Value)
                                cantidadDisponible = Convert.ToInt32(dtOrigen.Rows[0]["cantidad"]);
                        }
                    }

                    // Verificar que hay suficientes cajones
                    if (cantidadSalida > cantidadDisponible)
                    {
                        MetroMessageBox.Show(this,
                            $"❌ No hay suficientes cajones vacíos disponibles.\n\n" +
                            $"📦 Disponibles: {cantidadDisponible}\n" +
                            $"📋 Solicitados: {cantidadSalida}\n\n" +
                            $"Logo: {logoSeleccionado}",
                            "Inventario Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // ✅ OBTENER PRODUCTOR DEL COMBO cbProductorSalida
                    if (cbProductorSalida.SelectedIndex < 0)
                    {
                        MetroMessageBox.Show(this, "Seleccione un productor para la salida de cajones vacíos.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    int idProductor = Convert.ToInt32(cbProductorSalida.SelectedValue);
                    string productorNombre = cbProductorSalida.Text;

                    // ================================================================
                    // ACTUALIZAR inventario_cajones_vacios (PICOLARGO o AJENOS) (RESTAR)
                    // ================================================================
                    int nuevaCantidad = cantidadDisponible - cantidadSalida;

                    bool esOrigenPicolargo = string.Equals(origenVacio, "PICOLARGO", StringComparison.OrdinalIgnoreCase)
                        || (!string.Equals(origenVacio, "AJENO", StringComparison.OrdinalIgnoreCase) && EsPrestamo(logoSeleccionado));
                    string tablaVaciosSalida = esOrigenPicolargo
                        ? "inventario_cajones_vacios_picolargo"
                        : "inventario_cajones_vacios_ajenos";

                    // Determinar si es PRÉSTAMO o ADEUDO según la tabla de origen
                    bool esPrestamo = esOrigenPicolargo;
                    string tipoCajon = esPrestamo ? "PRESTAMO" : "ADEUDO";
                    string queryUpdate = $@"UPDATE {tablaVaciosSalida} 
                          SET cantidad = @cantidad, 
                              fecha_actualizacion = NOW(), 
                              actualizado_por = @usuario,
                              observaciones = COALESCE(observaciones, '') || 
                                              CASE WHEN observaciones IS NOT NULL THEN '\n' ELSE '' END ||
                                              'Salida: ' || @cantidad_salida || ' cajones. Folio: ' || @folio || ' Productor: ' || @productor
                          WHERE logo = @logo";

                    NpgsqlParameter[] updateParams = new NpgsqlParameter[]
                    {
        new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = nuevaCantidad },
        new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
        new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logoSeleccionado },
        new NpgsqlParameter("@cantidad_salida", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadSalida },
        new NpgsqlParameter("@folio", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = folioSalida },
        new NpgsqlParameter("@productor", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = productorNombre }
                    };

                    dbHelper.ExecuteNonQuery(queryUpdate, updateParams);

                    // ================================================================
                    // REGISTRAR SALIDA EN inventario_cajones (PARA TRAZABILIDAD)
                    // ================================================================
                    string queryInventario = @"
        INSERT INTO inventario_cajones (
            fecha, folio, id_productor, logo, tipo_almacenamiento,
            id_chofer, nombre_chofer, destino, procedencia,
            observaciones, registrado_por, tipo_movimiento,
            salida, tipo_carga, es_prestamo
        ) VALUES (
            @fecha, @folio, @id_productor, @logo, @tipo_almacenamiento,
            @id_chofer, @nombre_chofer, @destino, @procedencia,
            @observaciones, @registrado_por, 'SALIDA',
            @salida, @tipo_carga, @es_prestamo
        )";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
        new NpgsqlParameter("@fecha", NpgsqlTypes.NpgsqlDbType.Date) { Value = fecha },
        new NpgsqlParameter("@folio", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = folioSalida },
        new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProductor },
        new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logoSeleccionado },
        new NpgsqlParameter("@tipo_almacenamiento", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = "CONVENCIONAL" },
        new NpgsqlParameter("@id_chofer", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idChoferSalida > 0 ? (object)idChoferSalida : DBNull.Value },
        new NpgsqlParameter("@nombre_chofer", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(nombreChoferSalida) ? (object)DBNull.Value : nombreChoferSalida },
        new NpgsqlParameter("@destino", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = "SALIDA VACIOS" },
        new NpgsqlParameter("@procedencia", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = esOrigenPicolargo ? "INVENTARIO PICOLARGO" : "INVENTARIO AJENOS" },
        new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(observacionesSalida) ? (object)DBNull.Value : observacionesSalida },
        new NpgsqlParameter("@registrado_por", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
        new NpgsqlParameter("@salida", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadSalida },
        new NpgsqlParameter("@tipo_carga", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = "VACIOS" },
        new NpgsqlParameter("@es_prestamo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = esPrestamo }
                    };

                    dbHelper.ExecuteNonQuery(queryInventario, parameters);

                    // ✅ RECALCULAR SALDOS desde cero
                    dbHelper.RecalcularInventarioSaldos();

                    // Recargar combos
                    CargarMultiColumnCombos();

                    CargarInventario();
                    CargarEntradasDisponibles();
                    LimpiarCamposSalida();
                    LimpiarSeleccionEntrada();

                    // ✅ Refrescar el Form1 padre (todos los grids)
                    RefrescarGridsForm1();
                }

                // ================================================================
                // CASO 2: SALIDA DE CAJONES LLENOS (Desde gridEntradasDisponibles)
                // ================================================================
                else if (tipoSalida == "LLENOS")
                {
                    if (entradaOrigenSeleccionada == null)
                    {
                        MetroMessageBox.Show(this,
                            "❌ Debe seleccionar una entrada de origen.\n\n" +
                            "Seleccione una entrada del grid de 'Entradas Disponibles' y presione 'Seleccionar Entrada'.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Obtener datos de la entrada seleccionada
                    DataRowView drv = entradaOrigenSeleccionada;
                    // Obtener datos de la entrada seleccionada (desde las variables globales)
                    int idEntrada = idEntradaOrigenSeleccionada;
                    int idProductor = Convert.ToInt32(entradaOrigenSeleccionada["id_productor"]);
                    string logo = logo_global;
                    string tipoAlmacenamiento = entradaOrigenSeleccionada["tipo_almacenamiento"].ToString();
                    int saldoDisponible = saldoDisponible_global;
                    string destinoSalida = destinoSalida_global;
                    string procedenciaSalida = procedenciaSalida_global;

                    // ✅ NUEVO: usar las variables globales para variedad y ubicación
                    int idVariedadSalida = idVariedadOrigen_global;
                    string ubicacionSalida = ubicacionOrigen_global;

                    // Verificar disponibilidad
                    if (cantidadSalida > saldoDisponible)
                    {
                        MetroMessageBox.Show(this,
                            $"❌ No hay suficientes cajones LLENOS disponibles.\n\n" +
                            $"📦 Disponibles: {saldoDisponible}\n" +
                            $"📋 Solicitados: {cantidadSalida}",
                            "Inventario Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    bool esPrestamo = EsPrestamo(logo);

                    // ================================================================
                    // ✅ PASO 1: ACTUALIZAR LA ENTRADA ORIGEN (INCREMENTAR salida)
                    // ================================================================
                    string queryUpdateEntrada = @"
        UPDATE inventario_cajones 
        SET salida = salida + @cantidad
        WHERE id_inventario = @id_entrada";

                    NpgsqlParameter[] updateParams = new NpgsqlParameter[]
                    {
        new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadSalida },
        new NpgsqlParameter("@id_entrada", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEntrada }
                    };

                    int filasActualizadas = dbHelper.ExecuteNonQuery(queryUpdateEntrada, updateParams);

                    if (filasActualizadas == 0)
                    {
                        MetroMessageBox.Show(this, "❌ No se pudo actualizar la entrada origen.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // ================================================================
                    // PASO 2: REGISTRAR SALIDA EN inventario_cajones
                    // ================================================================
                    string queryInventario = @"
    INSERT INTO inventario_cajones (
        fecha, folio, id_productor, logo, tipo_almacenamiento,
        id_variedad, ubicacion,
        id_chofer, nombre_chofer, destino, procedencia,
        observaciones, registrado_por, tipo_movimiento,
        salida, tipo_carga, es_prestamo,
        id_entrada_origen
    ) VALUES (
        @fecha, @folio, @id_productor, @logo, @tipo_almacenamiento,
        @id_variedad, @ubicacion,
        @id_chofer, @nombre_chofer, @destino, @procedencia,
        @observaciones, @registrado_por, 'SALIDA',
        @salida, @tipo_carga, @es_prestamo,
        @id_entrada_origen
    )";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
    new NpgsqlParameter("@fecha", NpgsqlTypes.NpgsqlDbType.Date) { Value = fecha },
    new NpgsqlParameter("@folio", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = folioSalida },
    new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProductor },
    new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo },
    new NpgsqlParameter("@tipo_almacenamiento", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = tipoAlmacenamiento },
    new NpgsqlParameter("@id_variedad", NpgsqlTypes.NpgsqlDbType.Integer)
        { Value = idVariedadSalida > 0 ? (object)idVariedadSalida : DBNull.Value },   // ✅ NUEVO
    new NpgsqlParameter("@ubicacion", NpgsqlTypes.NpgsqlDbType.Varchar)
        { Value = string.IsNullOrEmpty(ubicacionSalida) ? (object)DBNull.Value : ubicacionSalida }, // ✅ NUEVO
    new NpgsqlParameter("@id_chofer", NpgsqlTypes.NpgsqlDbType.Integer)
        { Value = idChoferSalida > 0 ? (object)idChoferSalida : DBNull.Value },
    new NpgsqlParameter("@nombre_chofer", NpgsqlTypes.NpgsqlDbType.Varchar)
        { Value = string.IsNullOrEmpty(nombreChoferSalida) ? (object)DBNull.Value : nombreChoferSalida },
    new NpgsqlParameter("@destino", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = destinoSalida },
    new NpgsqlParameter("@procedencia", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = procedenciaSalida },
    new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text)
        { Value = string.IsNullOrEmpty(observacionesSalida) ? (object)DBNull.Value : observacionesSalida },
    new NpgsqlParameter("@registrado_por", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
    new NpgsqlParameter("@salida", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadSalida },
    new NpgsqlParameter("@tipo_carga", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = "LLENOS" },
    new NpgsqlParameter("@es_prestamo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = esPrestamo },
    new NpgsqlParameter("@id_entrada_origen", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEntrada }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(queryInventario, parameters);

                    if (filasAfectadas > 0)
                    {
                        // ✅ RECALCULAR SALDOS desde cero
                        dbHelper.RecalcularInventarioSaldos();

                        CargarInventario();
                        CargarEntradasDisponibles();
                        LimpiarCamposSalida();
                        LimpiarSeleccionEntrada();

                        // ✅ Refrescar el Form1 padre (todos los grids)
                        RefrescarGridsForm1();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo registrar la salida.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MetroMessageBox.Show(this,
                    "❌ El folio de salida ya existe.\n\n" +
                    "El sistema generará un nuevo folio automáticamente.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al registrar salida: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // SELECCIONAR ENTRADA ORIGEN (MODIFICADO)
        // ================================================================

        private void btnSeleccionarEntrada_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridEntradasDisponibles.SelectedRows.Count == 0)
                {
                    MetroMessageBox.Show(this,
                        "Seleccione una entrada del grid de entradas disponibles.",
                        "Selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DataGridViewRow row = gridEntradasDisponibles.SelectedRows[0];
                entradaOrigenSeleccionada = (DataRowView)row.DataBoundItem;

                idEntradaOrigenSeleccionada = Convert.ToInt32(entradaOrigenSeleccionada["id_entrada"]);
                string folio = entradaOrigenSeleccionada["folio"].ToString();
                string productor = entradaOrigenSeleccionada["productor"].ToString();
                string logo = entradaOrigenSeleccionada["logo"].ToString();
                string tipo = entradaOrigenSeleccionada["tipo_almacenamiento"].ToString();
                int saldoDisponible = Convert.ToInt32(entradaOrigenSeleccionada["saldo_disponible"]);
                string tipoCajon = entradaOrigenSeleccionada["tipo_cajon"].ToString();
                string destinoSalida = entradaOrigenSeleccionada["destino"]?.ToString() ?? "";
                string procedenciaSalida = entradaOrigenSeleccionada["procedencia"]?.ToString() ?? "";

                // ✅ NUEVO: leer id_variedad, variedad y ubicacion de la entrada origen
                int idVariedadOrigen = entradaOrigenSeleccionada["id_variedad"] != DBNull.Value
                    ? Convert.ToInt32(entradaOrigenSeleccionada["id_variedad"])
                    : 0;
                string variedadOrigen = entradaOrigenSeleccionada["variedad"]?.ToString() ?? "";
                string ubicacionOrigen = entradaOrigenSeleccionada["ubicacion"]?.ToString() ?? "";

                // Asignar variables globales
                folio_global = folio;
                productor_global = productor;
                logo_global = logo;
                saldoDisponible_global = saldoDisponible;
                tipoCajon_global = tipoCajon;
                destinoSalida_global = destinoSalida;
                procedenciaSalida_global = procedenciaSalida;

                // ✅ NUEVO: asignar las nuevas variables globales
                idVariedadOrigen_global = idVariedadOrigen;
                variedadOrigen_global = variedadOrigen;
                ubicacionOrigen_global = ubicacionOrigen;

                // Mostrar información de la entrada seleccionada
                // ✅ Ahora incluimos Variedad y Ubicación
                lblEntradaSeleccionada.Text =
                    $"Entrada: {folio} | {productor} | {logo} | {tipo}\n" +
                    $"Variedad: {(string.IsNullOrEmpty(variedadOrigen) ? "N/A" : variedadOrigen)} | " +
                    $"Ubicación: {(string.IsNullOrEmpty(ubicacionOrigen) ? "N/A" : ubicacionOrigen)}\n" +
                    $"Disponible: {saldoDisponible} | {tipoCajon}\n" +
                    $"Destino: {destinoSalida} | Procedencia: {procedenciaSalida}";

                lblEntradaSeleccionada.ForeColor = Color.Green;
                lblEntradaSeleccionada.Visible = true;

                // Actualizar el máximo de la cantidad según lo disponible
                nudCantidadSalida.Maximum = saldoDisponible;
                nudCantidadSalida.Value = 0;

                // Pre-cargar datos de la salida
                cbChoferSalida.SelectedIndex = -1;
                //cbChoferSalida.Items.Clear();
                txtObservacionesSalida.Clear();

                // Habilitar controles de salida
                btnRegistrarSalida.Enabled = true;
                nudCantidadSalida.Enabled = true;
                cbChoferSalida.Enabled = true;
                txtObservacionesSalida.Enabled = true;
                txtFolioSalida.Enabled = true;

                // Enfocar el campo de cantidad
                nudCantidadSalida.Focus();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al seleccionar entrada: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // VALIDACIONES DE CAMPOS
        // ================================================================

        private bool ValidarCamposEntrada()
        {
            if (string.IsNullOrWhiteSpace(txtFolioEntrada.Text))
            {
                MetroMessageBox.Show(this, "El folio es obligatorio.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFolioEntrada.Focus();
                return false;
            }

            if (cmbProductorEntrada.SelectedIndex < 0)
            {
                MetroMessageBox.Show(this, "Seleccione un productor.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProductorEntrada.Focus();
                return false;
            }

            if (cmbTipoEntrada.SelectedIndex < 0)
            {
                MetroMessageBox.Show(this, "Seleccione el tipo de entrada (LLENOS o VACIOS).",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTipoEntrada.Focus();
                return false;
            }

            string tipoEntrada = cmbTipoEntrada.SelectedItem?.ToString() ?? "";

            // ✅ Solo validar Almacenamiento y Variedad para LLENOS
            if (tipoEntrada == "LLENOS")
            {
                if (cmbAlmacenamientoEntrada.SelectedIndex < 0)
                {
                    MetroMessageBox.Show(this, "Seleccione el tipo de almacenamiento.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbAlmacenamientoEntrada.Focus();
                    return false;
                }

                if (cmbVariedadEntrada.SelectedIndex < 0)
                {
                    MetroMessageBox.Show(this, "Seleccione una variedad.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbVariedadEntrada.Focus();
                    return false;
                }
                if (cmbUbicacion.SelectedIndex < 0 || string.IsNullOrWhiteSpace(cmbUbicacion.Text))
                {
                    MetroMessageBox.Show(this, "Seleccione una ubicación.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbUbicacion.Focus();
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(CbLogoEntrada.Text))
            {
                MetroMessageBox.Show(this, "El logo es obligatorio.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CbLogoEntrada.Focus();
                return false;
            }

            if (cmbChoferEntrada.SelectedIndex < 0 && string.IsNullOrWhiteSpace(cmbChoferEntrada.Text))
            {
                MetroMessageBox.Show(this, "Seleccione o ingrese un chofer.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbChoferEntrada.Focus();
                return false;
            }

            if (nudCantidadEntrada.Value <= 0)
            {
                MetroMessageBox.Show(this, "La cantidad debe ser mayor a 0.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudCantidadEntrada.Focus();
                return false;
            }

            return true;
        }

        private bool ValidarCamposSalida()
        {
            string tipoSalida = cmbTipoSalida.SelectedItem?.ToString() ?? "";

            // ✅ 1. Tipo de salida obligatorio
            if (string.IsNullOrEmpty(tipoSalida))
            {
                MetroMessageBox.Show(this, "Seleccione el tipo de salida (LLENOS o VACIOS).",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTipoSalida.Focus();
                return false;
            }

            // ✅ 2. Folio obligatorio
            if (string.IsNullOrWhiteSpace(txtFolioSalida.Text))
            {
                MetroMessageBox.Show(this, "El folio de salida es obligatorio.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFolioSalida.Focus();
                return false;
            }

            // ✅ 3. Cantidad > 0
            if (nudCantidadSalida.Value <= 0)
            {
                MetroMessageBox.Show(this, "La cantidad de salida debe ser mayor a 0.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudCantidadSalida.Focus();
                return false;
            }

            // ✅ 4. Chofer obligatorio (selección o texto libre)
            if (cbChoferSalida.SelectedIndex < 0 && string.IsNullOrWhiteSpace(cbChoferSalida.Text))
            {
                MetroMessageBox.Show(this, "Seleccione o ingrese un chofer para la salida.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbChoferSalida.Focus();
                return false;
            }

            // ✅ 5. Validaciones específicas para VACIOS
            if (tipoSalida == "VACIOS")
            {
                if (cbProductorSalida.SelectedIndex < 0)
                {
                    MetroMessageBox.Show(this, "Seleccione un productor para la salida de cajones vacíos.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbProductorSalida.Focus();
                    return false;
                }

                if (MultiColumnCbLogoSegundo.SelectedIndex < 0 ||
                    string.IsNullOrWhiteSpace(MultiColumnCbLogoSegundo.Text))
                {
                    MetroMessageBox.Show(this, "Seleccione un logo del catálogo de cajones vacíos.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    MultiColumnCbLogoSegundo.Focus();
                    return false;
                }

                // ✅ NUEVO: validar que haya stock disponible para ese logo
                int cantidadDisponible = ObtenerCantidadDisponibleLogoVacio(MultiColumnCbLogoSegundo.Text);
                if (cantidadDisponible <= 0)
                {
                    MetroMessageBox.Show(this,
                        $"❌ El logo '{MultiColumnCbLogoSegundo.Text}' no tiene cajones vacíos disponibles.",
                        "Sin stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    MultiColumnCbLogoSegundo.Focus();
                    return false;
                }

                if ((int)nudCantidadSalida.Value > cantidadDisponible)
                {
                    MetroMessageBox.Show(this,
                        $"❌ No hay suficientes cajones vacíos disponibles.\n\n" +
                        $"📦 Disponibles: {cantidadDisponible}\n" +
                        $"📋 Solicitados: {(int)nudCantidadSalida.Value}\n\n" +
                        $"Logo: {MultiColumnCbLogoSegundo.Text}",
                        "Inventario Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudCantidadSalida.Focus();
                    return false;
                }
            }

            // ✅ 6. Validaciones específicas para LLENOS
            if (tipoSalida == "LLENOS")
            {
                if (entradaOrigenSeleccionada == null)
                {
                    MetroMessageBox.Show(this,
                        "❌ Debe seleccionar una entrada de origen.\n\n" +
                        "Seleccione una entrada del grid de 'Entradas Disponibles' y presione 'Seleccionar Entrada'.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // ✅ NUEVO: validar que la cantidad no supere el saldo disponible
                if ((int)nudCantidadSalida.Value > saldoDisponible_global)
                {
                    MetroMessageBox.Show(this,
                        $"❌ No hay suficientes cajones LLENOS disponibles.\n\n" +
                        $"📦 Disponibles: {saldoDisponible_global}\n" +
                        $"📋 Solicitados: {(int)nudCantidadSalida.Value}",
                        "Inventario Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudCantidadSalida.Focus();
                    return false;
                }
            }

            // ✅ txtObservacionesSalida NO se valida (es opcional)

            return true;
        }
        /// <summary>
        /// Devuelve la cantidad disponible de cajones vacíos para un logo dado,
        /// buscando primero en SelectedItem y luego en el DataSource.
        /// </summary>
        private int ObtenerCantidadDisponibleLogoVacio(string logo)
        {
            if (string.IsNullOrWhiteSpace(logo)) return 0;

            // 1) Intentar con SelectedItem (DataRowView)
            DataRowView drv = MultiColumnCbLogoSegundo.SelectedItem as DataRowView;
            if (drv != null && drv.Row.Table.Columns.Contains("cantidad") && drv["cantidad"] != DBNull.Value)
            {
                return Convert.ToInt32(drv["cantidad"]);
            }

            // 2) Fallback: buscar en el DataSource por el texto del logo (preferir el que tenga stock)
            DataTable dt = MultiColumnCbLogoSegundo.DataSource as DataTable;
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow[] rows = dt.Select($"logo = '{logo.Replace("'", "''")}'");
                int mejorCantidad = 0;
                foreach (DataRow r in rows)
                {
                    if (r["cantidad"] == DBNull.Value) continue;
                    int c = Convert.ToInt32(r["cantidad"]);
                    if (c > mejorCantidad) mejorCantidad = c;
                }
                if (rows.Length > 0) return mejorCantidad;
            }

            return 0;
        }

        // ================================================================
        // LIMPIAR CAMPOS
        // ================================================================

        private void LimpiarCamposEntrada()
        {
            dtpFechaEntrada.Value = DateTime.Now;
            cmbProductorEntrada.SelectedIndex = -1;
            cmbTipoEntrada.SelectedIndex = -1;
            cmbAlmacenamientoEntrada.SelectedIndex = -1;
            CbLogoEntrada.SelectedIndex = -1;
            CbLogoEntrada.Text = "";
            cmbVariedadEntrada.SelectedIndex = -1;
            cmbChoferEntrada.SelectedIndex = -1;
            cmbChoferEntrada.Text = "";
            cmbUbicacion.SelectedIndex = -1;   // ✅ NUEVO
            cmbUbicacion.Text = "";            // ✅ NUEVO
            txtObservacionesEntrada.Clear();
            nudCantidadEntrada.Value = 0;
            txtFolioEntrada.Text = string.Empty;
        }

        private void LimpiarCamposSalida()
        {
            txtFolioSalida.Text = string.Empty;
            cbChoferSalida.SelectedIndex = -1;
            cbChoferSalida.Text = "";
            txtObservacionesSalida.Clear();
            nudCantidadSalida.Value = 0;
            nudCantidadSalida.Maximum = 99999;
            cmbTipoSalida.SelectedIndex = -1;
            MultiColumnCbLogoSegundo.SelectedIndex = -1;
            MultiColumnCbLogoSegundo.Text = "";
            MultiColumnCbLogoSegundo.Enabled = false;
            lblInfoSalida.Visible = false;

            // ✅ LIMPIAR PRODUCTOR DE SALIDA
            cbProductorSalida.SelectedIndex = -1;
            cbProductorSalida.Text = "";
            cbProductorSalida.Visible = false;
            lbl_productor_salida.Visible = false;
            cbProductorSalida.Enabled = false;

            // Deshabilitar controles de salida
            btnRegistrarSalida.Enabled = false;
            nudCantidadSalida.Enabled = false;
            cbChoferSalida.Enabled = false;
            txtObservacionesSalida.Enabled = false;
            txtFolioSalida.Enabled = false;
        }

        private void LimpiarSeleccionEntrada()
        {
            idEntradaOrigenSeleccionada = 0;
            entradaOrigenSeleccionada = null;
            lblEntradaSeleccionada.Visible = false;
            lblEntradaSeleccionada.Text = "";
            gridEntradasDisponibles.ClearSelection();

            // ✅ NUEVO: resetear variables globales
            idVariedadOrigen_global = 0;
            variedadOrigen_global = string.Empty;
            ubicacionOrigen_global = string.Empty;
            folio_global = string.Empty;
            productor_global = string.Empty;
            logo_global = string.Empty;
            saldoDisponible_global = 0;
            tipoCajon_global = string.Empty;
            destinoSalida_global = string.Empty;
            procedenciaSalida_global = string.Empty;
        }

        // ================================================================
        // EVENTOS DE BOTONES
        // ================================================================

        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            RegistrarEntrada();
            CargarCombos();
            // ✅ Refrescar TODOS los grids de Form1
            RefrescarGridsForm1();
        }

        private void btnRegistrarSalida_Click(object sender, EventArgs e)
        {
            RegistrarSalida();
            // ✅ Refrescar TODOS los grids de Form1
            RefrescarGridsForm1();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // ✅ 1. Limpiar el filtro de búsqueda (esto dispara txtBuscar_TextChanged
            //       y recarga el grid sin filtro)
            if (!string.IsNullOrEmpty(txtBuscar.Text))
            {
                txtBuscar.Text = string.Empty;
            }

            // ✅ 2. Recargar el inventario explícitamente por si acaso
            //       (por si txtBuscar ya estaba vacío y no se disparó el evento)
            CargarInventario();

            // ✅ 3. Limpiar los campos de entrada y salida
            LimpiarCamposEntrada();
            LimpiarCamposSalida();
            LimpiarSeleccionEntrada();

            // ✅ 4. Limpiar selecciones de los grids
            gridMovimientos.ClearSelection();
            gridEntradasDisponibles.ClearSelection();

            // ✅ 5. Deshabilitar botones de edición/eliminación
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            ExportarExcel();
        }

        // ================================================================
        // EXPORTAR A EXCEL
        // ================================================================

        private void ExportarExcel()
        {
            if (gridMovimientos.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay datos para exportar.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = "Exportar Inventario de Cajones";
                saveFileDialog.FileName = $"Inventario_Refrigeracion_Rentada_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("Inventario_Refrigeracion_Rentada");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("INVENTARIO");

                        // ===== TÍTULO =====
                        worksheet.Cells["A1"].Value = "📦 INVENTARIO DE CAJONES DE REFRIGERACIÓN RENTADA";
                        worksheet.Cells["A1:P1"].Merge = true;  // ✅ 16 columnas ahora (A..P)
                        worksheet.Cells["A1"].Style.Font.Size = 16;
                        worksheet.Cells["A1"].Style.Font.Bold = true;
                        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                        // ===== SUBTÍTULO =====
                        string notaFiltro = "";
                        if (!string.IsNullOrWhiteSpace(txtBuscar.Text))
                            notaFiltro = $" | Filtro aplicado: '{txtBuscar.Text}'";

                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}{notaFiltro}";
                        worksheet.Cells["A2:P2"].Merge = true;  // ✅ A..P
                        worksheet.Cells["A2"].Style.Font.Size = 10;
                        worksheet.Cells["A2"].Style.Font.Italic = true;

                        // ===== ENCABEZADOS =====
                        string[] headers = {
    "Fecha", "Folio", "Productor", "Variedad", "Logo", "Tipo",
    "Ubicación",  // ✅ NUEVA
    "Tipo Carga", "Movimiento", "Cantidad", "Tipo Cajón",
    "Destino", "Procedencia", "Chofer", "Observaciones", "Registro"
};

                        string[] properties = {
    "fecha", "folio", "productor", "variedad", "logo", "tipo_almacenamiento",
    "ubicacion", // ✅ NUEVA
    "tipo_carga", "movimiento_descripcion", "cantidad", "tipo_cajon",
    "destino", "procedencia", "chofer", "observaciones", "fecha_registro"
};

                        int rowHeader = 3;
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
                            cell.Style.WrapText = true;
                        }
                        worksheet.Row(rowHeader).Height = 30;

                        // ===== DATOS =====
                        int rowData = rowHeader + 1;

                        DataTable dt;
                        if (gridMovimientos.DataSource is DataView dv)
                            dt = dv.ToTable();
                        else
                            dt = (DataTable)gridMovimientos.DataSource;

                        if (dt != null)
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                for (int i = 0; i < properties.Length; i++)
                                {
                                    var cell = worksheet.Cells[rowData, i + 1];
                                    object value = row[properties[i]];

                                    if (value != null && value != DBNull.Value)
                                    {
                                        // ✅ Fecha (índice 0)
                                        if (i == 0 && value is DateTime)
                                        {
                                            cell.Value = Convert.ToDateTime(value);
                                            cell.Style.Numberformat.Format = "dd/MM/yyyy";
                                            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                        }
                                        // ✅ Registro (índice 15)
                                        else if (i == 15 && value is DateTime)
                                        {
                                            cell.Value = Convert.ToDateTime(value);
                                            cell.Style.Numberformat.Format = "dd/MM/yyyy HH:mm";
                                            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                        }
                                        // ✅ Cantidad (índice 9) - ¡CAMBIA DE 8 A 9!
                                        else if (i == 9 && (value is int || value is decimal || value is long))
                                        {
                                            cell.Value = value;
                                            cell.Style.Numberformat.Format = "#,##0";
                                            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                        }
                                        // ✅ Otras columnas
                                        else
                                        {
                                            cell.Value = value.ToString();
                                        }
                                    }
                                    cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                }
                                rowData++;
                            }
                        }

                        worksheet.Cells.AutoFitColumns();
                        worksheet.View.FreezePanes(rowHeader + 1, 1);

                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroMessageBox.Show(this, "✅ Datos exportados correctamente a Excel.",
                        "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // FILTRAR MOVIMIENTOS
        // ================================================================

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filtro))
            {
                CargarInventario();
                return;
            }

            if (dtInventario != null)
            {
                DataView dv = dtInventario.DefaultView;
                dv.RowFilter = $"folio LIKE '%{filtro}%' OR productor LIKE '%{filtro}%' " +
                               $"OR logo LIKE '%{filtro}%' OR chofer LIKE '%{filtro}%' " +
                               $"OR destino LIKE '%{filtro}%' OR procedencia LIKE '%{filtro}%'";
                gridMovimientos.DataSource = dv;
                lblTotalRegistros.Text = $"Total: {dv.Count} registros (filtrado)";
            }
        }

        // ================================================================
        // SELECCIONAR MOVIMIENTO PARA EDICIÓN/ELIMINACIÓN
        // ================================================================

        private void gridMovimientos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                gridMovimientos.Rows[e.RowIndex].Selected = true;
                btnEliminar.Enabled = true;
                btnEditar.Enabled = true;   // ✅ NUEVO
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (gridMovimientos.SelectedRows.Count == 0)
            {
                MetroMessageBox.Show(this, "Seleccione un movimiento para eliminar.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MetroMessageBox.Show(this,
                "¿Está seguro de eliminar este movimiento?\n\n" +
                "Esta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                DataGridViewRow row = gridMovimientos.SelectedRows[0];
                DataRowView drv = (DataRowView)row.DataBoundItem;

                int idMovimiento = Convert.ToInt32(drv["id_inventario"]);
                string tipoMovimiento = drv["tipo_movimiento"]?.ToString() ?? "";
                int idProductor = Convert.ToInt32(drv["id_productor"]);
                string logo = drv["logo"]?.ToString() ?? "";
                string tipoAlmacenamiento = drv["tipo_almacenamiento"]?.ToString() ?? "";

                // ✅ Verificar si la columna existe antes de acceder
                int? idEntradaOrigen = null;
                if (drv.Row.Table.Columns.Contains("id_entrada_origen") && drv["id_entrada_origen"] != DBNull.Value)
                {
                    idEntradaOrigen = Convert.ToInt32(drv["id_entrada_origen"]);
                }

                int cantidad = Convert.ToInt32(drv["cantidad"]);
                string tipoCarga = drv["tipo_carga"]?.ToString() ?? "";

                // ================================================================
                // CASO 1: ELIMINAR UNA SALIDA
                // ================================================================
                if (tipoMovimiento == "SALIDA" && idEntradaOrigen.HasValue)
                {
                    // ✅ PASO 1: Restar la cantidad de la entrada origen
                    string queryUpdateEntrada = @"
                UPDATE inventario_cajones 
                SET salida = salida - @cantidad
                WHERE id_inventario = @id_entrada";

                    NpgsqlParameter[] updateParams = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad },
                new NpgsqlParameter("@id_entrada", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEntradaOrigen.Value }
                    };

                    int filasActualizadas = dbHelper.ExecuteNonQuery(queryUpdateEntrada, updateParams);

                    if (filasActualizadas == 0)
                    {
                        MetroMessageBox.Show(this, "❌ No se pudo actualizar la entrada origen.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // ✅ PASO 2: Eliminar la salida
                    string queryDelete = "DELETE FROM inventario_cajones WHERE id_inventario = @id";
                    NpgsqlParameter[] deleteParams = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idMovimiento }
                    };

                    int filasEliminadas = dbHelper.ExecuteNonQuery(queryDelete, deleteParams);

                    if (filasEliminadas > 0)
                    {
                        // ✅ PASO 3: RECALCULAR SALDOS (CORREGIDO)
                        RecalcularSaldosProductor(idProductor, logo, tipoAlmacenamiento);

                        MetroMessageBox.Show(this,
                            $"✅ Salida eliminada correctamente.\n\n" +
                            $"📋 Se ha restado {cantidad} cajones del inventario de la entrada origen.\n" +
                            $"📌 Los saldos han sido recalculados.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarInventario();
                        CargarEntradasDisponibles();
                        CargarMultiColumnCombos();
                        dbHelper.RecalcularInventarioSaldos();
                        // ✅ Refrescar el Form1 padre (todos los grids)
                        RefrescarGridsForm1();

                    }
                }
                // ================================================================
                // CASO 2: ELIMINAR UNA ENTRADA
                // ================================================================
                else if (tipoMovimiento == "ENTRADA")
                {
                    // Verificar si la entrada tiene salidas asociadas
                    string queryCheck = @"
                SELECT COUNT(*) 
                FROM inventario_cajones 
                WHERE id_entrada_origen = @id";

                    NpgsqlParameter[] checkParams = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idMovimiento }
                    };

                    int count = dbHelper.ExecuteScalarInt(queryCheck, checkParams);

                    if (count > 0)
                    {
                        MetroMessageBox.Show(this,
                            $"❌ No se puede eliminar esta entrada porque tiene {count} salidas asociadas.\n\n" +
                            "Primero debe eliminar las salidas relacionadas.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // ✅ PASO 1: Si la entrada es de VACIOS, actualizar su tabla de saldos (picolargo/ajenos según logo)
                    if (tipoCarga == "VACIOS" && !string.IsNullOrEmpty(logo))
                    {
                        string tablaVaciosEliminar = TablaVaciosSegunLogo(logo);
                        string queryCheckLogo = $@"SELECT cantidad FROM {tablaVaciosEliminar} WHERE logo = @logo";
                        NpgsqlParameter[] checkLogoParams = new NpgsqlParameter[]
                        {
                    new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo }
                        };

                        DataTable dtLogo = dbHelper.ExecuteSelectQuery(queryCheckLogo, checkLogoParams);

                        if (dtLogo != null && dtLogo.Rows.Count > 0)
                        {
                            int cantidadActual = Convert.ToInt32(dtLogo.Rows[0]["cantidad"]);
                            int nuevaCantidad = cantidadActual - cantidad;
                            if (nuevaCantidad < 0) nuevaCantidad = 0;

                            string queryUpdateLogo = $@"UPDATE {tablaVaciosEliminar} 
                                      SET cantidad = @cantidad, 
                                          fecha_actualizacion = NOW(), 
                                          actualizado_por = @usuario
                                      WHERE logo = @logo";

                            NpgsqlParameter[] updateLogoParams = new NpgsqlParameter[]
                            {
                        new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = nuevaCantidad },
                        new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                        new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo }
                            };

                            dbHelper.ExecuteNonQuery(queryUpdateLogo, updateLogoParams);
                        }
                    }

                    // ✅ PASO 2: Eliminar la entrada
                    string queryDelete = "DELETE FROM inventario_cajones WHERE id_inventario = @id";
                    NpgsqlParameter[] deleteParams = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idMovimiento }
                    };

                    int filasEliminadas = dbHelper.ExecuteNonQuery(queryDelete, deleteParams);

                    if (filasEliminadas > 0)
                    {
                        // ✅ PASO 3: RECALCULAR SALDOS (CORREGIDO)
                        RecalcularSaldosProductor(idProductor, logo, tipoAlmacenamiento);

                        MetroMessageBox.Show(this,
                            $"✅ Entrada eliminada correctamente.\n\n" +
                            (tipoCarga == "VACIOS" ? "📌 Se ha actualizado el inventario de cajones vacíos.\n" : "") +
                            "📌 Los saldos han sido recalculados.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarInventario();
                        CargarEntradasDisponibles();
                        CargarMultiColumnCombos();
                        dbHelper.RecalcularInventarioSaldos();
                        // ✅ Refrescar el Form1 padre (todos los grids)
                        RefrescarGridsForm1();
                    }
                }
                else
                {
                    // Caso genérico
                    string query = "DELETE FROM inventario_cajones WHERE id_inventario = @id";
                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idMovimiento }
                    };

                    int filas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filas > 0)
                    {
                        // ✅ RECALCULAR SALDOS
                        RecalcularSaldosProductor(idProductor, logo, tipoAlmacenamiento);

                        MetroMessageBox.Show(this, "✅ Movimiento eliminado correctamente.\n\n📌 Los saldos han sido recalculados.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarInventario();
                        CargarEntradasDisponibles();
                        CargarMultiColumnCombos();
                        dbHelper.RecalcularInventarioSaldos();
                        // ✅ Refrescar el Form1 padre (todos los grids)
                        RefrescarGridsForm1();
                    }
                }

            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Recalcula los saldos para un productor específico
        /// </summary>
        private void RecalcularSaldosProductor(int idProductor, string logo, string tipoAlmacenamiento)
        {
            try
            {
                // ✅ Eliminar el saldo actual del productor para ese logo Y TIPO DE ALMACENAMIENTO
                string queryDelete = @"
            DELETE FROM inventario_saldos 
            WHERE id_productor = @idProductor 
              AND logo = @logo 
              AND COALESCE(tipo_almacenamiento, '') = COALESCE(@tipoAlmacenamiento, '')";

                NpgsqlParameter[] deleteParams = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@idProductor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProductor },
            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo },
            new NpgsqlParameter("@tipoAlmacenamiento", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(tipoAlmacenamiento) ? (object)DBNull.Value : tipoAlmacenamiento }
                };

                dbHelper.ExecuteNonQuery(queryDelete, deleteParams);

                // ✅ Recalcular el saldo desde inventario_cajones, FILTRANDO POR TIPO DE ALMACENAMIENTO
                string queryInsert = @"
            INSERT INTO inventario_saldos (id_productor, logo, tipo_almacenamiento, 
                                           cajones_llenos, cajones_vacios, 
                                           cajones_prestados, cajones_adeudo, 
                                           ultimo_movimiento)
            SELECT 
                @idProductor,
                @logo,
                COALESCE(@tipoAlmacenamiento, 'CONVENCIONAL') AS tipo_almacenamiento,
                SUM(CASE 
                    WHEN ic.tipo_movimiento = 'ENTRADA' AND ic.tipo_carga = 'LLENOS' THEN ic.entrada
                    WHEN ic.tipo_movimiento = 'SALIDA' AND ic.tipo_carga = 'LLENOS' THEN -ic.salida
                    ELSE 0
                END) AS cajones_llenos,
                SUM(CASE 
                    WHEN ic.tipo_movimiento = 'ENTRADA' AND ic.tipo_carga = 'VACIOS' THEN ic.entrada
                    WHEN ic.tipo_movimiento = 'SALIDA' AND ic.tipo_carga = 'VACIOS' THEN -ic.salida
                    ELSE 0
                END) AS cajones_vacios,
                SUM(CASE 
                    WHEN upper(COALESCE(ic.logo, '')) LIKE '%PICOLARGO%' THEN
                        CASE 
                            WHEN ic.tipo_movimiento = 'ENTRADA' THEN ic.entrada
                            WHEN ic.tipo_movimiento = 'SALIDA' THEN -ic.salida
                            ELSE 0
                        END
                    ELSE 0
                END) AS cajones_prestados,
                SUM(CASE 
                    WHEN upper(COALESCE(ic.logo, '')) NOT LIKE '%PICOLARGO%' THEN
                        CASE 
                            WHEN ic.tipo_movimiento = 'ENTRADA' THEN ic.entrada
                            WHEN ic.tipo_movimiento = 'SALIDA' THEN -ic.salida
                            ELSE 0
                        END
                    ELSE 0
                END) AS cajones_adeudo,
                MAX(ic.fecha_registro) AS ultimo_movimiento
            FROM inventario_cajones ic
            WHERE ic.id_productor = @idProductor
              AND ic.logo = @logo
              AND COALESCE(ic.tipo_almacenamiento, '') = COALESCE(@tipoAlmacenamiento, '') -- ✅ FILTRO AÑADIDO
            GROUP BY ic.id_productor, ic.logo";

                NpgsqlParameter[] insertParams = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@idProductor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProductor },
            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo },
            new NpgsqlParameter("@tipoAlmacenamiento", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(tipoAlmacenamiento) ? (object)DBNull.Value : tipoAlmacenamiento }
                };

                dbHelper.ExecuteNonQuery(queryInsert, insertParams);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al recalcular saldos: {ex.Message}");
            }
        }

        private void cmbTipoEntrada_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tipoEntrada = cmbTipoEntrada.SelectedItem?.ToString() ?? "";
            if (tipoEntrada == "VACIOS")
            {
                cmbAlmacenamientoEntrada.SelectedIndex = -1;
                cmbVariedadEntrada.SelectedIndex = -1;
                cmbAlmacenamientoEntrada.Visible = false;
                cmbVariedadEntrada.Visible = false;
                cmbUbicacion.Visible = false;      // ✅ NUEVO
                cmbUbicacion.SelectedIndex = -1;   // ✅ NUEVO
            }
            if (tipoEntrada == "LLENOS")
            {
                cmbAlmacenamientoEntrada.Visible = true;
                cmbVariedadEntrada.Visible = true;
                cmbUbicacion.Visible = true;       // ✅ NUEVO
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExportarExcel_resumen_Click(object sender, EventArgs e)
        {
            ExportarExcelResumen();
        }
        private void ExportarExcelResumen()
        {
            try
            {
                // ============================================================
                // 1) CONSULTA SQL — MISMA VISTA Y LÓGICA QUE ExportarCamarasEstibado()
                //    Agrupa por: Productor + Ubicación
                //    Suma saldo_disponible de v_entradas_disponibles
                //    Toma MIN/MAX(fecha) para INICIO y FIN
                // ============================================================
                string query = @"
            SELECT
                ve.productor,
                COALESCE(NULLIF(TRIM(ve.ubicacion), ''), 'SIN UBICACIÓN') AS ubicacion,
                SUM(ve.saldo_disponible)::integer AS cajones_totales,
                MIN(ve.fecha) AS fecha_inicio,
                MAX(ve.fecha) AS fecha_fin
            FROM v_entradas_disponibles ve
            WHERE ve.saldo_disponible > 0
            GROUP BY
                ve.productor,
                COALESCE(NULLIF(TRIM(ve.ubicacion), ''), 'SIN UBICACIÓN')
            HAVING SUM(ve.saldo_disponible) > 0
            ORDER BY
                ve.productor ASC,
                cajones_totales DESC";

                DataTable dtResumen = dbHelper.ExecuteSelectQuery(query);

                if (dtResumen == null || dtResumen.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this,
                        "No hay datos de cajones LLENOS con saldo disponible para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // ===== 2. DIÁLOGO PARA GUARDAR =====
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = "Exportar Resumen de Cajones por Productor y Ubicación";
                saveFileDialog.FileName = $"Resumen_Cajones_Productor_Ubicacion_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                ExcelPackage.License.SetNonCommercialPersonal("Inventario_Resumen_Productor");

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("RESUMEN");

                    // ===== 3. TÍTULO =====
                    worksheet.Cells["A1:E1"].Merge = true;
                    worksheet.Cells["A1"].Value = "📊 RESUMEN DE CAJONES POR PRODUCTOR Y UBICACIÓN";
                    worksheet.Cells["A1"].Style.Font.Size = 16;
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 102, 178));
                    worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                    worksheet.Row(1).Height = 30;

                    // ===== 4. SUBTÍTULO =====
                    worksheet.Cells["A2:E2"].Merge = true;
                    worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Usuario: {nombreUsuarioActual}";
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.Font.Italic = true;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // ===== 5. ENCABEZADOS =====
                    int rowHeader = 4;
                    string[] headers = {
                "PRODUCTOR",
                "UBICACIÓN",
                "CANT. DE CAJONES",
                "INICIO",
                "FIN"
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
                    worksheet.Row(rowHeader).Height = 30;

                    // ===== 6. DATOS =====
                    int rowData = rowHeader + 1;
                    int totalCajones = 0;
                    string productorActual = null;
                    Color[] coloresBloque = new Color[]
                    {
                Color.FromArgb(230, 245, 255),  // azul muy claro
                Color.FromArgb(240, 255, 240),  // verde muy claro
                Color.FromArgb(255, 250, 230),  // amarillo muy claro
                Color.FromArgb(250, 240, 255)   // lila muy claro
                    };
                    int colorIndex = 0;
                    Color colorActual = coloresBloque[colorIndex];

                    foreach (DataRow row in dtResumen.Rows)
                    {
                        string productor = row["productor"]?.ToString() ?? "";
                        string ubicacion = row["ubicacion"]?.ToString() ?? "SIN UBICACIÓN";
                        int cajones = row["cajones_totales"] != DBNull.Value
                            ? Convert.ToInt32(row["cajones_totales"]) : 0;
                        DateTime? fechaInicio = row["fecha_inicio"] != DBNull.Value
                            ? Convert.ToDateTime(row["fecha_inicio"]) : (DateTime?)null;
                        DateTime? fechaFin = row["fecha_fin"] != DBNull.Value
                            ? Convert.ToDateTime(row["fecha_fin"]) : (DateTime?)null;

                        // Alternar color al cambiar de productor
                        if (productorActual != null && productor != productorActual)
                        {
                            colorIndex = (colorIndex + 1) % coloresBloque.Length;
                            colorActual = coloresBloque[colorIndex];
                        }
                        productorActual = productor;

                        totalCajones += cajones;

                        // Productor
                        var cellProd = worksheet.Cells[rowData, 1];
                        cellProd.Value = productor;
                        cellProd.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        cellProd.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        cellProd.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cellProd.Style.Fill.BackgroundColor.SetColor(colorActual);
                        cellProd.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        // Ubicación
                        var cellUbic = worksheet.Cells[rowData, 2];
                        cellUbic.Value = ubicacion;
                        cellUbic.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        cellUbic.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        cellUbic.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cellUbic.Style.Fill.BackgroundColor.SetColor(colorActual);
                        cellUbic.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        // Cajones
                        var cellCant = worksheet.Cells[rowData, 3];
                        cellCant.Value = cajones;
                        cellCant.Style.Numberformat.Format = "#,##0";
                        cellCant.Style.Font.Bold = true;
                        cellCant.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        cellCant.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        cellCant.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cellCant.Style.Fill.BackgroundColor.SetColor(colorActual);
                        cellCant.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        // INICIO
                        var cellIni = worksheet.Cells[rowData, 4];
                        if (fechaInicio.HasValue)
                        {
                            cellIni.Value = fechaInicio.Value;
                            cellIni.Style.Numberformat.Format = "dd/MM/yyyy";
                        }
                        cellIni.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        cellIni.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        cellIni.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cellIni.Style.Fill.BackgroundColor.SetColor(colorActual);
                        cellIni.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        // FIN
                        var cellFin = worksheet.Cells[rowData, 5];
                        if (fechaFin.HasValue)
                        {
                            cellFin.Value = fechaFin.Value;
                            cellFin.Style.Numberformat.Format = "dd/MM/yyyy";
                        }
                        cellFin.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        cellFin.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        cellFin.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cellFin.Style.Fill.BackgroundColor.SetColor(colorActual);
                        cellFin.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        rowData++;
                    }

                    // ===== 7. FILA DE TOTALES =====
                    rowData++; // Fila en blanco

                    worksheet.Cells[rowData, 1].Value = "TOTAL GENERAL";
                    worksheet.Cells[rowData, 2].Value = $"Productores: {dtResumen.Rows.Count}";
                    worksheet.Cells[rowData, 3].Value = totalCajones;
                    worksheet.Cells[rowData, 3].Style.Numberformat.Format = "#,##0";

                    for (int col = 1; col <= 5; col++)
                    {
                        worksheet.Cells[rowData, col].Style.Font.Bold = true;
                        worksheet.Cells[rowData, col].Style.Font.Color.SetColor(Color.DarkBlue);
                        worksheet.Cells[rowData, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[rowData, col].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 200));
                        worksheet.Cells[rowData, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    }
                    worksheet.Cells[rowData, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // ===== 8. ANCHOS Y FORMATO =====
                    worksheet.Column(1).Width = 35; // Productor
                    worksheet.Column(2).Width = 22; // Ubicación
                    worksheet.Column(3).Width = 18; // Cajones
                    worksheet.Column(4).Width = 14; // Inicio
                    worksheet.Column(5).Width = 14; // Fin

                    worksheet.View.FreezePanes(rowHeader + 1, 1);

                    // Firma al pie
                    int rowFirma = rowData + 2;
                    worksheet.Cells[$"A{rowFirma}"].Value =
                        $"Generado por: {nombreUsuarioActual} | {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                    worksheet.Cells[$"A{rowFirma}:E{rowFirma}"].Merge = true;
                    worksheet.Cells[$"A{rowFirma}"].Style.Font.Italic = true;
                    worksheet.Cells[$"A{rowFirma}"].Style.Font.Size = 9;

                    // ===== 9. GUARDAR =====
                    package.SaveAs(new FileInfo(saveFileDialog.FileName));
                }

                MetroMessageBox.Show(this,
                    "✅ Resumen exportado correctamente a Excel.",
                    "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar resumen: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // En el diseñador: this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (gridMovimientos.SelectedRows.Count == 0 ||
                !(gridMovimientos.SelectedRows[0].DataBoundItem is DataRowView drv))
            {
                MetroMessageBox.Show(this, "Seleccione un movimiento para editar.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idMovimiento = Convert.ToInt32(drv["id_inventario"]);

                // El formulario secundario confirma con DialogResult.OK únicamente
                // cuando la transacción de PostgreSQL terminó correctamente.
                using (var frmEdit = new EditarMovimientoCajonesForm(
                    idUsuarioActual, connectionString, idMovimiento))
                {
                    if (frmEdit.ShowDialog(this) != DialogResult.OK)
                        return; // Cancelar o error: no refrescar como si se hubiera guardado.
                }

                // El modal ya se cerró. Mostrar inmediatamente los datos nuevos.
                CargarInventario();
                CargarEntradasDisponibles();
                CargarMultiColumnCombos();
                CargarCombos(); // recargar destinos, procedencias y ubicaciones.

                // Si el usuario tenía un filtro, aplicarlo otra vez.
                if (!string.IsNullOrWhiteSpace(txtBuscar.Text))
                {
                    txtBuscar_TextChanged(txtBuscar, EventArgs.Empty);
                }

                // Mantener la selección si la fila sigue visible con el filtro actual.
                bool seleccionado = SeleccionarMovimientoEditado(idMovimiento);
                if (!seleccionado && !string.IsNullOrWhiteSpace(txtBuscar.Text))
                {
                    // La edición cambió un dato filtrado. Mostrar el registro editado.
                    txtBuscar.Clear(); // Ya llama al evento para recargar todo.
                    SeleccionarMovimientoEditado(idMovimiento);
                }

                // Sincronizar los otros grids abiertos en el formulario principal.
                RefrescarGridsForm1();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this,
                    "Error al actualizar la vista tras la edición: " + ex.Message,
                    "Edición de movimiento", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Busca la fila por la clave del movimiento (no por su posición, que puede cambiar).
        /// </summary>
        private bool SeleccionarMovimientoEditado(int idMovimiento)
        {
            gridMovimientos.ClearSelection();
            foreach (DataGridViewRow fila in gridMovimientos.Rows)
            {
                var datos = fila.DataBoundItem as DataRowView;
                if (datos == null || Convert.ToInt32(datos["id_inventario"]) != idMovimiento)
                    continue;

                var columnaVisible = gridMovimientos.Columns
                    .Cast<DataGridViewColumn>()
                    .FirstOrDefault(c => c.Visible);

                if (columnaVisible != null)
                    gridMovimientos.CurrentCell = fila.Cells[columnaVisible.Index];
                fila.Selected = true;
                if (fila.Index >= 0) gridMovimientos.FirstDisplayedScrollingRowIndex = fila.Index;
                btnEditar.Enabled = true;
                btnEliminar.Enabled = true;
                return true;
            }
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            return false;
        }

        private void btn_excel_camaras_estibado_Click(object sender, EventArgs e)
        {
            ExportarCamarasEstibado();
        }
        /// <summary>
        /// Busca recursivamente en la cadena de Owners hasta encontrar un Form1.
        /// MetroFramework envuelve el Owner en MetroFlatDropShadow, por eso no
        /// basta con 'this.Owner is Form1'.
        /// </summary>
        private Form1 ObtenerForm1Owner()
        {
            Form owner = this.Owner;
            int seguridad = 0; // evitar loop infinito

            while (owner != null && seguridad < 10)
            {
                if (owner is Form1 f1)
                    return f1;

                owner = owner.Owner;
                seguridad++;
            }

            // Fallback: buscar en Application.OpenForms
            foreach (Form f in Application.OpenForms)
            {
                if (f is Form1 f1b)
                    return f1b;
            }

            return null;
        }

        /// <summary>
        /// Refresca TODOS los grids de cajones en Form1 (los 3 del tap_cajones).
        /// </summary>
        private void RefrescarGridsForm1()
        {
            try
            {
                Form1 form1 = ObtenerForm1Owner();
                if (form1 == null)
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ No se encontró Form1 en la cadena de Owners.");
                    return;
                }

                // Los 3 grids del tap_cajones de Form1
                form1.CargarResumenCajones();         // Grid_resumen_cajones
                form1.CargarResumenMovimientosCajones(); // Grid_vacios_llenos
                form1.CargarResumenStorageType();     // grid_storage_type
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"⚠️ Error al refrescar Form1: {ex.Message}");
            }
        }
        private void ExportarCamarasEstibado()
        {
            try
            {
                // ============================================================
                // 1) CONSULTA SQL DE REPORTE Productores_Camaras_Estibado DE REFRIGERACION RENTADA
                //    Agrupa por: Ubicación (cámara) + Productor + Variedad + Tipo Refrigeración
                //    Suma el saldo disponible de las entradas tipo_carga = LLENOS
                //    Toma MIN(fecha) y MAX(fecha) para INICIO y FIN
                // ============================================================
                string query = @"
            SELECT
                COALESCE(NULLIF(TRIM(ve.ubicacion), ''), 'SIN UBICACIÓN') AS ubicacion,
                ve.productor,
                SUM(ve.saldo_disponible)::integer AS cajones,
                COALESCE(NULLIF(TRIM(ve.variedad), ''), 'N/A') AS variedad,
                COALESCE(NULLIF(TRIM(ve.tipo_almacenamiento), ''), 'CONVENCIONAL') AS tipo_refrigeracion,
                MIN(ve.fecha) AS fecha_inicio,
                MAX(ve.fecha) AS fecha_fin
            FROM v_entradas_disponibles ve
            WHERE ve.saldo_disponible > 0
            GROUP BY
                COALESCE(NULLIF(TRIM(ve.ubicacion), ''), 'SIN UBICACIÓN'),
                ve.productor,
                COALESCE(NULLIF(TRIM(ve.variedad), ''), 'N/A'),
                COALESCE(NULLIF(TRIM(ve.tipo_almacenamiento), ''), 'CONVENCIONAL')
            HAVING SUM(ve.saldo_disponible) > 0
            ORDER BY
                ubicacion ASC,
                ve.productor ASC,
                variedad ASC";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this,
                        "No hay datos de cajones LLENOS con saldo disponible para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // ============================================================
                // 2) DIÁLOGO PARA GUARDAR
                // ============================================================
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Libro de Excel|*.xlsx",
                    Title = "Exportar Orden de Productores por Cámaras y Estibado",
                    FileName = $"Orden_Productores_Camaras_Estibado_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                ExcelPackage.License.SetNonCommercialPersonal("Orden_Camaras_Estibado");

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("PRODUCTORES");

                    // ============================================================
                    // 3) TÍTULO PRINCIPAL
                    // ============================================================
                    worksheet.Cells["A1:G1"].Merge = true;
                    worksheet.Cells["A1"].Value = "📦 ORDEN DE PRODUCTORES POR CÁMARAS Y ESTIBADO";
                    worksheet.Cells["A1"].Style.Font.Size = 16;
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                    worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Row(1).Height = 35;

                    // ============================================================
                    // 4) SUBTÍTULO
                    // ============================================================
                    worksheet.Cells["A2:G2"].Merge = true;
                    worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Usuario: {nombreUsuarioActual}";
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.Font.Italic = true;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Row(2).Height = 20;

                    // ============================================================
                    // 5) ENCABEZADOS (fila 4)
                    // ============================================================
                    int rowHeader = 4;
                    string[] headers = {
                "Ubicación",
                "PRODUCTORES",
                "CANT. DE CAJONES",
                "VARIEDAD",
                "TIPO DE REFRIGERACION",
                "INICIO",
                "FIN"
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
                    worksheet.Row(rowHeader).Height = 30;

                    // ============================================================
                    // 6) DATOS
                    // ============================================================
                    int rowData = rowHeader + 1;
                    int totalCajones = 0;
                    string ubicacionActual = null;
                    int filaInicioBloque = rowData;

                    // Paleta de colores para alternar bloques de cámara
                    Color[] coloresBloque = new Color[]
                    {
                Color.FromArgb(230, 245, 255),  // azul muy claro
                Color.FromArgb(240, 255, 240),  // verde muy claro
                Color.FromArgb(255, 250, 230),  // amarillo muy claro
                Color.FromArgb(250, 240, 255)   // lila muy claro
                    };
                    int colorIndex = 0;
                    Color colorActual = coloresBloque[colorIndex];

                    foreach (DataRow row in dt.Rows)
                    {
                        string ubicacion = row["ubicacion"]?.ToString() ?? "SIN UBICACIÓN";
                        string productor = row["productor"]?.ToString() ?? "";
                        int cajones = row["cajones"] != DBNull.Value ? Convert.ToInt32(row["cajones"]) : 0;
                        string variedad = row["variedad"]?.ToString() ?? "N/A";
                        string tipoRefri = row["tipo_refrigeracion"]?.ToString() ?? "CONVENCIONAL";
                        DateTime? fechaInicio = row["fecha_inicio"] != DBNull.Value
                            ? Convert.ToDateTime(row["fecha_inicio"]) : (DateTime?)null;
                        DateTime? fechaFin = row["fecha_fin"] != DBNull.Value
                            ? Convert.ToDateTime(row["fecha_fin"]) : (DateTime?)null;

                        // Detectar cambio de cámara para alternar color
                        if (ubicacionActual != null && ubicacion != ubicacionActual)
                        {
                            colorIndex = (colorIndex + 1) % coloresBloque.Length;
                            colorActual = coloresBloque[colorIndex];
                        }
                        ubicacionActual = ubicacion;

                        totalCajones += cajones;

                        // --- Columna 1: Ubicación ---
                        var cellUbic = worksheet.Cells[rowData, 1];
                        cellUbic.Value = ubicacion;
                        cellUbic.Style.Font.Bold = true;
                        cellUbic.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        cellUbic.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        cellUbic.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cellUbic.Style.Fill.BackgroundColor.SetColor(colorActual);
                        cellUbic.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        // --- Columna 2: Productor ---
                        var cellProd = worksheet.Cells[rowData, 2];
                        cellProd.Value = productor;
                        cellProd.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        cellProd.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        cellProd.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cellProd.Style.Fill.BackgroundColor.SetColor(colorActual);
                        cellProd.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        // --- Columna 3: Cantidad de cajones ---
                        var cellCant = worksheet.Cells[rowData, 3];
                        cellCant.Value = cajones;
                        cellCant.Style.Numberformat.Format = "#,##0";
                        cellCant.Style.Font.Bold = true;
                        cellCant.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        cellCant.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        cellCant.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cellCant.Style.Fill.BackgroundColor.SetColor(colorActual);
                        cellCant.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        // --- Columna 4: Variedad ---
                        var cellVar = worksheet.Cells[rowData, 4];
                        cellVar.Value = variedad;
                        cellVar.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        cellVar.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        cellVar.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cellVar.Style.Fill.BackgroundColor.SetColor(colorActual);
                        cellVar.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        // --- Columna 5: Tipo de refrigeración ---
                        var cellTipo = worksheet.Cells[rowData, 5];
                        cellTipo.Value = tipoRefri;
                        cellTipo.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        cellTipo.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        cellTipo.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cellTipo.Style.Fill.BackgroundColor.SetColor(colorActual);
                        cellTipo.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        // --- Columna 6: INICIO ---
                        var cellIni = worksheet.Cells[rowData, 6];
                        if (fechaInicio.HasValue)
                        {
                            cellIni.Value = fechaInicio.Value;
                            cellIni.Style.Numberformat.Format = "dd/MM/yyyy";
                        }
                        cellIni.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        cellIni.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        cellIni.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cellIni.Style.Fill.BackgroundColor.SetColor(colorActual);
                        cellIni.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        // --- Columna 7: FIN ---
                        var cellFin = worksheet.Cells[rowData, 7];
                        if (fechaFin.HasValue)
                        {
                            cellFin.Value = fechaFin.Value;
                            cellFin.Style.Numberformat.Format = "dd/MM/yyyy";
                        }
                        cellFin.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        cellFin.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        cellFin.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cellFin.Style.Fill.BackgroundColor.SetColor(colorActual);
                        cellFin.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        rowData++;
                    }

                    // ============================================================
                    // 7) FILA DE TOTALES
                    // ============================================================
                    rowData++; // Fila en blanco

                    worksheet.Cells[rowData, 1].Value = "TOTAL GENERAL";
                    worksheet.Cells[rowData, 1].Style.Font.Bold = true;
                    worksheet.Cells[rowData, 1].Style.Font.Size = 12;

                    worksheet.Cells[rowData, 2].Value = $"Registros: {dt.Rows.Count}";
                    worksheet.Cells[rowData, 2].Style.Font.Bold = true;

                    worksheet.Cells[rowData, 3].Value = totalCajones;
                    worksheet.Cells[rowData, 3].Style.Font.Bold = true;
                    worksheet.Cells[rowData, 3].Style.Font.Size = 12;
                    worksheet.Cells[rowData, 3].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[rowData, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[rowData, 3].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[rowData, 3].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 200));

                    worksheet.Cells[rowData, 4].Value = "";
                    worksheet.Cells[rowData, 5].Value = "";
                    worksheet.Cells[rowData, 6].Value = "";
                    worksheet.Cells[rowData, 7].Value = "";

                    for (int col = 1; col <= 7; col++)
                    {
                        worksheet.Cells[rowData, col].Style.Font.Bold = true;
                        worksheet.Cells[rowData, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        worksheet.Cells[rowData, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        if (col != 3)
                        {
                            worksheet.Cells[rowData, col].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 200));
                        }
                        worksheet.Cells[rowData, col].Style.Font.Color.SetColor(Color.DarkBlue);
                    }

                    // ============================================================
                    // 8) AJUSTES DE ANCHO Y FORMATO FINAL
                    // ============================================================
                    worksheet.Column(1).Width = 16; // Ubicación
                    worksheet.Column(2).Width = 32; // Productor
                    worksheet.Column(3).Width = 18; // Cajones
                    worksheet.Column(4).Width = 16; // Variedad
                    worksheet.Column(5).Width = 22; // Tipo refrigeración
                    worksheet.Column(6).Width = 14; // Inicio
                    worksheet.Column(7).Width = 14; // Fin

                    // Congelar encabezado
                    worksheet.View.FreezePanes(rowHeader + 1, 1);

                    // Firma al pie
                    int rowFirma = rowData + 2;
                    worksheet.Cells[$"A{rowFirma}"].Value =
                        $"Generado por: {nombreUsuarioActual} | {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                    worksheet.Cells[$"A{rowFirma}:G{rowFirma}"].Merge = true;
                    worksheet.Cells[$"A{rowFirma}"].Style.Font.Italic = true;
                    worksheet.Cells[$"A{rowFirma}"].Style.Font.Size = 9;

                    // ============================================================
                    // 9) GUARDAR
                    // ============================================================
                    package.SaveAs(new FileInfo(saveFileDialog.FileName));
                }

                MetroMessageBox.Show(this,
                    "✅ Reporte 'Orden de Productores por Cámaras y Estibado' exportado correctamente.",
                    "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this,
                    $"Error al exportar orden por cámaras: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscar_entrada_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (gridEntradasDisponibles.DataSource == null) return;

                string filtro = txtBuscar_entrada.Text.Trim().Replace("'", "''");

                // Obtenemos la tabla que está actualmente en el grid
                DataTable dtActual = gridEntradasDisponibles.DataSource as DataTable;

                if (dtActual == null) return;

                DataView dv = dtActual.DefaultView;

                if (string.IsNullOrEmpty(filtro))
                {
                    dv.RowFilter = string.Empty; // Quitar filtro
                }
                else
                {
                    List<string> condiciones = new List<string>();

                    // Recorremos todas las columnas de la tabla
                    foreach (DataColumn col in dtActual.Columns)
                    {
                        // Filtramos solo las columnas que son de texto (para evitar errores con fechas o números)
                        if (col.DataType == typeof(string))
                        {
                            condiciones.Add($"{col.ColumnName} LIKE '%{filtro}%'");
                        }
                    }

                    if (condiciones.Count > 0)
                    {
                        dv.RowFilter = string.Join(" OR ", condiciones);
                    }
                    else
                    {
                        dv.RowFilter = string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al filtrar grid de entradas: {ex.Message}");
            }
        }
    }

}