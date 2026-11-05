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
    public partial class MateriaPrimaEntradaForm : MetroForm
    {
        // ================================================================
        // VARIABLES PRIVADAS
        // ================================================================
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private bool isEditMode = false;
        private int idEntradaEdit = 0;
        private int idSalidaEdit = 0;
        private DataTable dtEntradas;
        private ToolTip toolTip = new ToolTip();
        //private Form1 formPrincipal;

        // ================================================================
        // VARIABLES PARA MERMA
        // ================================================================
        private int idEntradaMermaSeleccionada = 0;
        private string loteMermaSeleccionado = "";
        private decimal pesoPicolargoMerma = 0;

        // ================================================================
        // VARIABLES PARA ÓRDENES DE SALIDA
        // ================================================================
        private DataTable dtDetalleOrden;
        private DataTable dtEntradasDisponiblesOS;
        private int idOrdenSalidaEdit = 0;
        private bool isEditModeOS = false;

        // ================================================================
        // VARIABLES PARA GESTIÓN DE TEMPORADAS
        // ================================================================
        private int idTemporadaActual = 0;
        private string nombreTemporadaActual = "";

        //
        // ================================================================

        private DataTable dtSalidasMermaOriginal;
        private DataTable dtOrdenesSalidaRegistradasOriginal;

        // ================================================================
        // VARIABLES PARA SALIDAS DE VACÍOS INDUSTRIAL
        // ================================================================
        private DataTable dtSalidaVaciosOriginal;
        private DataRowView filaVaciosSeleccionada;
        private int idProductorVaciosSeleccionado = 0;
        private string productorVaciosSeleccionado = string.Empty;
        private string logoVaciosSeleccionado = string.Empty;
        private int cantidadDisponibleVaciosSeleccionada = 0;
        // ================================================================
        // RESPALDO DE SALDOS ORIGINALES (para descuento en vivo)
        // ================================================================
        private DataTable dtEntradasDisponiblesOS_Original;   // Respaldo de gridOrdenesSalida
        private DataTable dtSalidaVaciosOriginal_Original;    // Respaldo de grid_salida_vacios


        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public MateriaPrimaEntradaForm(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();

            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            ConfigurarEstilos();
            CargarCatalogos();
            CargarEntradas();
            LimpiarCampos();
            ConfigurarToolTips();
            CargarSalidasMerma();
            tab_grids.SelectedIndex = 0;
            CargarTemporadaActual();

            // ✅ Configurar la sección de Órdenes de Salida
            ConfigurarOrdenesSalida();
            CargarOrdenesSalidaRegistradas();
            CargarCatalogoLogosPicolargo();


            // ✅ Seleccionar pestaña de Entradas por defecto
            metroTabControl1.SelectedIndex = 0;
        }

        // ================================================================
        // CONFIGURACIÓN
        // ================================================================
        private void ConfigurarEstilos()
        {
            gridEntradas.AutoGenerateColumns = false;
            gridEntradas.AllowUserToAddRows = false;
            gridEntradas.AllowUserToDeleteRows = false;
            gridEntradas.ReadOnly = true;
            gridEntradas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridEntradas.MultiSelect = false;
            gridEntradas.RowHeadersVisible = false;
            gridEntradas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            txtPesoTara.ReadOnly = true;
            txtPesoNeto.ReadOnly = true;
            txtDiferenciaKg.ReadOnly = true;
            txtEtiqueta.ReadOnly = true;

            dtpFechaEntrada.Value = DateTime.Now;
            cbTamanio.SelectedIndex = -1;
            cbSugerencia.SelectedIndex = -1;

            // ✅ Configurar grid de órdenes de salida
            gridOrdenesSalida.AutoGenerateColumns = false;
            gridOrdenesSalida.AllowUserToAddRows = false;
            gridOrdenesSalida.AllowUserToDeleteRows = false;
            gridOrdenesSalida.ReadOnly = true;
            gridOrdenesSalida.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridOrdenesSalida.RowHeadersVisible = false;
            gridOrdenesSalida.MultiSelect = false;
            gridOrdenesSalida.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            gridDetalleOrden.AutoGenerateColumns = false;
            gridDetalleOrden.AllowUserToAddRows = false;
            gridDetalleOrden.AllowUserToDeleteRows = false;
            gridDetalleOrden.ReadOnly = true;
            gridDetalleOrden.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDetalleOrden.RowHeadersVisible = false;
            gridDetalleOrden.MultiSelect = false;
            gridDetalleOrden.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ConfigurarToolTips()
        {
            toolTip.SetToolTip(btnNuevo, "Crear un nuevo registro de entrada");
            toolTip.SetToolTip(btnGuardar, "Guardar los cambios");
            toolTip.SetToolTip(btnCancelar, "Cancelar la edición");
            toolTip.SetToolTip(btnEliminar, "Eliminar la entrada (con motivo)");
            toolTip.SetToolTip(cbSugerencia, "Sugerencia de uso para producción");
            toolTip.SetToolTip(cbUbicacion, "Seleccionar ubicación");

            // ✅ Tooltips para órdenes de salida
            toolTip.SetToolTip(btnAgregarLoteOS, "Agregar lote seleccionado a la orden");
            toolTip.SetToolTip(btnEliminarLoteOS, "Eliminar lote del detalle");
            toolTip.SetToolTip(btnGuardarOS, "Guardar orden de salida");
            toolTip.SetToolTip(btnNuevoOS, "Nueva orden de salida");
            toolTip.SetToolTip(btnCancelarOS, "Cancelar");
            toolTip.SetToolTip(btnRefrescarOS, "Refrescar listado de lotes");
            toolTip.SetToolTip(btnRegistrarRetornoVentas, "Registrar retorno de ventas");
            toolTip.SetToolTip(btnCerrarOS, "Cerrar");
        }

        // ================================================================
        // CONFIGURACIÓN DE ÓRDENES DE SALIDA
        // ================================================================
        private void ConfigurarOrdenesSalida()
        {
            try
            {
                // ✅ Cargar áreas destino
                CargarAreasDestino();

                // ✅ Configurar columnas del grid de detalle
                ConfigurarColumnasDetalleOrden();

                // ✅ Configurar columnas del grid de entradas disponibles
                ConfigurarColumnasGridOrdenesSalida();

                // ✅ Cargar entradas disponibles
                CargarEntradasDisponiblesOS();

                // ✅ Generar folio inicial
                //txtFolioOS.Text = GenerarFolioOS();

                // ✅ Configurar fecha
                dtpFechaSalidaOS.Value = DateTime.Now;

                // ✅ INICIALIZAR EL DATATABLE CON TODAS LAS COLUMNAS
                dtDetalleOrden = new DataTable();
                dtDetalleOrden.Columns.Add("id_entrada", typeof(int));
                dtDetalleOrden.Columns.Add("lote", typeof(string));
                dtDetalleOrden.Columns.Add("logo", typeof(string));
                dtDetalleOrden.Columns.Add("peso_promedio", typeof(decimal));
                dtDetalleOrden.Columns.Add("cantidad_cajones", typeof(int));
                dtDetalleOrden.Columns.Add("semaforo", typeof(string));
                dtDetalleOrden.Columns.Add("costo", typeof(decimal));
                dtDetalleOrden.Columns.Add("fecha_entrada", typeof(DateTime));
                dtDetalleOrden.Columns.Add("tamanio", typeof(string));  // ✅ NUEVA COLUMNA
                gridDetalleOrden.DataSource = dtDetalleOrden;

                // ✅ Ocultar el grid de órdenes de salida si no hay datos
                ActualizarVisibilidadBotonesOS();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al configurar órdenes de salida: {ex.Message}");
            }
        }
        private void ActualizarVisibilidadBotonesOS()
        {
            bool hayDetalle = dtDetalleOrden != null && dtDetalleOrden.Rows.Count > 0;
            btnEliminarLoteOS.Visible = hayDetalle;
        }

        private void CargarAreasDestino()
        {
            try
            {
                string query = @"
                    SELECT id_area, nombre 
                    FROM cat_areas 
                    WHERE activo = true 
                    ORDER BY nombre";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);
                cmbAreaDestino.DataSource = dt;
                cmbAreaDestino.DisplayMember = "nombre";
                cmbAreaDestino.ValueMember = "id_area";
                cmbAreaDestino.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar áreas: {ex.Message}");
            }
        }

        // ================================================================
        // EVENTOS DE CÁLCULO AUTOMÁTICO
        // ================================================================

        private void nudEntradaCajones_ValueChanged(object sender, EventArgs e)
        {
            CalcularValores();
        }

        private void txtPesoPicoLargo_TextChanged(object sender, EventArgs e)
        {
            CalcularValores();
        }

        private void nudApuro_ValueChanged(object sender, EventArgs e)
        {
            CalcularEtiqueta();
        }

        private void txtPromedioCajon_TextChanged(object sender, EventArgs e)
        {
            CalcularValores();
        }

        private void TxtPesoTaraUnidad_TextChanged(object sender, EventArgs e)
        {
            CalcularValores();
        }

        // ================================================================
        // CÁLCULOS AUTOMÁTICOS
        // ================================================================
        private void CalcularValores()
        {
            try
            {
                int entradaCajones = (int)nudEntradaCajones.Value;

                decimal pesoPicoLargo = 0;
                decimal pesoPromedio = 0;
                decimal pesoTaraUnidadVar = 0;

                if (!string.IsNullOrEmpty(txtPromedioCajon.Text))
                    decimal.TryParse(txtPromedioCajon.Text, out pesoPromedio);

                if (!string.IsNullOrEmpty(txtPesoPicoLargo.Text))
                    decimal.TryParse(txtPesoPicoLargo.Text, out pesoPicoLargo);

                if (!string.IsNullOrEmpty(TxtPesoTaraUnidad.Text))
                    decimal.TryParse(TxtPesoTaraUnidad.Text, out pesoTaraUnidadVar);

                // ✅ peso_neto = peso_promedio * entrada_cajones (igual que la BD)
                decimal pesoNeto = pesoPromedio * entradaCajones;
                txtPesoNeto.Text = pesoNeto > 0 ? pesoNeto.ToString("0.00") : "0.00";

                // ✅ peso_tara = entrada_cajones * taraunidad (igual que la BD)
                decimal pesoTara = entradaCajones * pesoTaraUnidadVar;
                txtPesoTara.Text = pesoTara.ToString("0.00");

                // ✅ peso_bruto = pesoTara + pesoNeto (igual que la BD)
                decimal pesoBruto = pesoTara + pesoNeto;
                txtPesoBruto.Text = pesoBruto > 0 ? pesoBruto.ToString("0.00") : "0.00";

                // ✅ diferencia_kg = peso_neto - peso_pico_largo (igual que el TRIGGER)
                decimal diferenciaKg = pesoNeto - pesoPicoLargo;
                txtDiferenciaKg.Text = diferenciaKg != 0 ? diferenciaKg.ToString("0.00") : "0.00";

                CalcularEtiqueta();
            }
            catch (Exception)
            {
                // Silenciar errores de cálculo
            }
        }

        private void CalcularEtiqueta()
        {
            int apuro = (int)nudApuro.Value;

            if (apuro >= 8)
                txtEtiqueta.Text = "Rojo";
            else if (apuro >= 4 && apuro <= 7)
                txtEtiqueta.Text = "Amarillo";
            else if (apuro >= 1 && apuro <= 3)
                txtEtiqueta.Text = "Verde";
            else
                txtEtiqueta.Text = "Sin clasificar";

            switch (txtEtiqueta.Text)
            {
                case "Rojo":
                    txtEtiqueta.BackColor = Color.LightCoral;
                    txtEtiqueta.ForeColor = Color.White;
                    break;
                case "Amarillo":
                    txtEtiqueta.BackColor = Color.LightGoldenrodYellow;
                    txtEtiqueta.ForeColor = Color.Black;
                    break;
                case "Verde":
                    txtEtiqueta.BackColor = Color.LightGreen;
                    txtEtiqueta.ForeColor = Color.Black;
                    break;
                default:
                    txtEtiqueta.BackColor = Color.WhiteSmoke;
                    txtEtiqueta.ForeColor = Color.Black;
                    break;
            }
        }

        // ================================================================
        // CARGA DE CATÁLOGOS
        // ================================================================
        private void CargarCatalogos()
        {
            try
            {

                string query = @"SELECT id_cajon_vacio, logo, cantidad
                                FROM public.inventario_cajones_vacios_picolargo
                                WHERE logo ILIKE '%picolargo%'
                                ORDER BY id_cajon_vacio ASC;";
                string[] columnas = { "id_cajon_vacio", "logo", "cantidad" };
                string[] headers = { "ID", "Logo", "Cantidad" };
                bool[] visibilidad = { false, true, true };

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

                // Productores
                string queryProductores = @"
                    SELECT id_productor, nombre, procedencia 
                    FROM cat_productores 
                    WHERE activo = true 
                    ORDER BY nombre";

                DataTable dtProductores = dbHelper.ExecuteSelectQuery(queryProductores);
                cbProductor.DataSource = dtProductores;
                cbProductor.DisplayMember = "nombre";
                cbProductor.ValueMember = "id_productor";
                cbProductor.SelectedIndex = -1;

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
                cbVariedad.DataSource = dtVariedades;
                cbVariedad.DisplayMember = "nombre";
                cbVariedad.ValueMember = "id_variedad";
                cbVariedad.SelectedIndex = -1;

                // Ubicaciones
                string queryUbicaciones = @"
                    SELECT u.id_ubicacion, u.nombre, u.tipo, tu.nombre AS tipo_nombre
                    FROM cat_ubicaciones u
                    JOIN cat_tipos_ubicacion tu ON u.tipo = tu.id_tipo_ubicacion
                    WHERE u.activo = true
                    ORDER BY u.nombre";

                DataTable dtUbicaciones = dbHelper.ExecuteSelectQuery(queryUbicaciones);
                cbUbicacion.DataSource = dtUbicaciones;
                cbUbicacion.DisplayMember = "nombre";
                cbUbicacion.ValueMember = "id_ubicacion";
                cbUbicacion.SelectedIndex = -1;

                // Procedencias
                string queryProcedencias = @"
                    SELECT DISTINCT id_procedencia, nombre 
                    FROM cat_procedencias 
                    WHERE activo = true 
                    ORDER BY nombre";

                DataTable dtProcedencias = dbHelper.ExecuteSelectQuery(queryProcedencias);
                cmbProcedencia.DataSource = dtProcedencias;
                cmbProcedencia.DisplayMember = "nombre";
                cmbProcedencia.ValueMember = "id_procedencia";
                cmbProcedencia.SelectedIndex = -1;

                // Choferes
                string queryChoferes = @"
                    SELECT id_chofer, nombre 
                    FROM cat_choferes 
                    WHERE activo = true 
                    ORDER BY nombre";

                DataTable dtChoferes = dbHelper.ExecuteSelectQuery(queryChoferes);
                cmbChofer.DataSource = dtChoferes;
                cmbChofer.DisplayMember = "nombre";
                cmbChofer.ValueMember = "id_chofer";
                cmbChofer.SelectedIndex = -1;

                // ✅ Asignar al segundo ComboBox (mismo DataTable)
                cmbChoferSalida.DataSource = dtChoferes.Copy(); // O usar el mismo: dtChoferes
                cmbChoferSalida.DisplayMember = "nombre";
                cmbChoferSalida.ValueMember = "id_chofer";
                cmbChoferSalida.SelectedIndex = -1;

                // Logos
                string queryLogos = @"
                    SELECT id_cajon_vacio, logo FROM public.inventario_cajones_vacios_picolargo ORDER BY id_cajon_vacio ASC";

                DataTable dtLogos = dbHelper.ExecuteSelectQuery(queryLogos);
                cmbLogo.DataSource = dtLogos;
                cmbLogo.DisplayMember = "logo";
                cmbLogo.ValueMember = "id_cajon_vacio";
                cmbLogo.SelectedIndex = -1;



                // Tamaños
                cbTamanio.SelectedIndex = -1;

                // Sugerencias
                cbSugerencia.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar catálogos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // MÉTODOS AUXILIARES PARA GUARDAR CATÁLOGOS DESDE COMBOS
        // ================================================================

        private int GuardarChoferSiNoExiste(string nombreChofer)
        {
            if (string.IsNullOrWhiteSpace(nombreChofer))
                return -1;

            try
            {
                // Verificar si ya existe
                string queryCheck = "SELECT id_chofer FROM cat_choferes WHERE nombre ILIKE @nombre";
                NpgsqlParameter[] checkParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreChofer }
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(queryCheck, checkParams);

                if (dt != null && dt.Rows.Count > 0)
                {
                    return Convert.ToInt32(dt.Rows[0]["id_chofer"]);
                }

                // Insertar nuevo chofer
                string queryInsert = @"
                    INSERT INTO cat_choferes (nombre, telefono, activo)
                    VALUES (@nombre, NULL, true)
                    RETURNING id_chofer";

                NpgsqlParameter[] insertParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreChofer }
                };

                int nuevoId = dbHelper.ExecuteScalarInt(queryInsert, insertParams);

                if (nuevoId > 0)
                {
                    CargarChoferes();
                    return nuevoId;
                }

                return -1;
            }
            catch (Exception)
            {
                try
                {
                    string queryGet = "SELECT id_chofer FROM cat_choferes WHERE nombre ILIKE @nombre";
                    NpgsqlParameter[] getParams = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreChofer }
                    };
                    DataTable dt = dbHelper.ExecuteSelectQuery(queryGet, getParams);
                    if (dt != null && dt.Rows.Count > 0)
                        return Convert.ToInt32(dt.Rows[0]["id_chofer"]);
                }
                catch { }
                return -1;
            }
        }

        private int GuardarProcedenciaSiNoExiste(string nombreProcedencia)
        {
            if (string.IsNullOrWhiteSpace(nombreProcedencia))
                return -1;

            try
            {
                string queryCheck = "SELECT id_procedencia FROM cat_procedencias WHERE nombre ILIKE @nombre";
                NpgsqlParameter[] checkParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreProcedencia }
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(queryCheck, checkParams);

                if (dt != null && dt.Rows.Count > 0)
                {
                    return Convert.ToInt32(dt.Rows[0]["id_procedencia"]);
                }

                string queryInsert = @"
                    INSERT INTO cat_procedencias (nombre, activo, created_by)
                    VALUES (@nombre, true, @created_by)
                    RETURNING id_procedencia";

                NpgsqlParameter[] insertParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreProcedencia },
                    new NpgsqlParameter("@created_by", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual }
                };

                int nuevoId = dbHelper.ExecuteScalarInt(queryInsert, insertParams);

                if (nuevoId > 0)
                {
                    CargarProcedencias();
                    return nuevoId;
                }

                return -1;
            }
            catch (Exception)
            {
                try
                {
                    string queryGet = "SELECT id_procedencia FROM cat_procedencias WHERE nombre ILIKE @nombre";
                    NpgsqlParameter[] getParams = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreProcedencia }
                    };
                    DataTable dt = dbHelper.ExecuteSelectQuery(queryGet, getParams);
                    if (dt != null && dt.Rows.Count > 0)
                        return Convert.ToInt32(dt.Rows[0]["id_procedencia"]);
                }
                catch { }
                return -1;
            }
        }

        private void CargarChoferes()
        {
            try
            {
                string query = @"
                    SELECT id_chofer, nombre 
                    FROM cat_choferes 
                    WHERE activo = true 
                    ORDER BY nombre";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);
                cmbChofer.DataSource = dt;
                cmbChofer.DisplayMember = "nombre";
                cmbChofer.ValueMember = "id_chofer";
                cmbChofer.SelectedIndex = -1;
            }
            catch { }
        }

        private void CargarProcedencias()
        {
            try
            {
                string query = @"
                    SELECT id_procedencia, nombre 
                    FROM cat_procedencias 
                    WHERE activo = true 
                    ORDER BY nombre";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);
                cmbProcedencia.DataSource = dt;
                cmbProcedencia.DisplayMember = "nombre";
                cmbProcedencia.ValueMember = "id_procedencia";
                cmbProcedencia.SelectedIndex = -1;
            }
            catch { }
        }

        private void CargarLogos()
        {
            try
            {
                string query = @"
                    SELECT id_cajon_vacio, logo FROM public.inventario_cajones_vacios_picolargo ORDER BY id_cajon_vacio ASC";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);
                cmbLogo.DataSource = dt;
                cmbLogo.DisplayMember = "logo";
                cmbLogo.ValueMember = "id_cajon_vacio";
                cmbLogo.SelectedIndex = -1;

            }
            catch { }
        }

        // ================================================================
        // CARGA DE DATOS - ENTRADAS
        // ================================================================
        private void CargarEntradas()
        {
            try
            {
                // ✅ USAR LA NUEVA VISTA UNIFICADA
                string query = @"
            SELECT 
                id_entrada,
                fecha_entrada,
                lote,
                id_productor,
                productor,
                id_variedad,
                variedad,
                id_procedencia,
                procedencia,
                id_chofer,
                chofer,
                logo,
                trailer,
                entrada_cajones,
                peso_bruto,
                peso_tara,
                peso_neto,
                peso_promedio,
                peso_tara_unidad,
                peso_pico_largo,
                diferencia_kg,
                tamanio,
                apuro,
                etiqueta,
                semaforo,
                sugerencia_produccion,
                ubicacion,
                costo,
                observaciones,
                fecha_registro_texto AS fecha_registro,
                dias_anaquel,
                tiempo_anaquel,
                entregas,
                merma_acumulada,
                ordenes_salida,
                restante
            FROM v_resumen_entradas_completo
            ORDER BY fecha_entrada DESC, id_entrada DESC";

                dtEntradas = dbHelper.ExecuteSelectQuery(query);

                if (dtEntradas != null)
                {
                    gridEntradas.DataSource = dtEntradas;
                    ConfigurarColumnasGrid();
                    // ✅ Agregar columna para ordenes_salida si no existe
                    if (gridEntradas.Columns["ordenes_salida"] == null)
                    {
                        gridEntradas.Columns.Add(new DataGridViewTextBoxColumn
                        {
                            Name = "ordenes_salida",
                            HeaderText = "Órdenes",
                            DataPropertyName = "ordenes_salida",
                            FillWeight = 5
                        });
                    }
                    gridEntradas.Columns[0].Visible = false;
                }
                else
                {
                    gridEntradas.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar entradas: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasGrid()
        {
            gridEntradas.Columns.Clear();

            var columns = new (string name, string header, string property, int fillWeight, bool visible)[]
            {
                // Columnas ocultas (ID)
                ("id_entrada", "ID", "id_entrada", 10, true),
                ("id_productor", "ID Productor", "id_productor", 0, false),
                ("id_variedad", "ID Variedad", "id_variedad", 0, false),
                ("id_procedencia", "ID Procedencia", "id_procedencia", 0, false),
                ("id_chofer", "ID Chofer", "id_chofer", 0, false),
                // ✅ OCULTAR dias_anaquel (solo para cálculos)
                ("dias_anaquel", "Días", "dias_anaquel", 0, false),

                // Columnas visibles
                ("fecha_entrada", "Fecha", "fecha_entrada", 8, true),
                ("tiempo_anaquel", "Tiempo Anaquel", "tiempo_anaquel", 8, true),
                ("lote", "Lote", "lote", 4, true),
                ("productor", "Productor", "productor", 10, true),
                ("variedad", "Variedad", "variedad", 8, true),
                ("logo", "Logo", "logo", 8, true),
                ("trailer", "Tráiler", "trailer", 6, true),
                ("entrada_cajones", "Cajones", "entrada_cajones", 5, true),
                ("entregas", "Entregas", "entregas", 5, true),
                ("restante", "Restante", "restante", 5, true),
                ("peso_neto", "Kilos", "peso_neto", 7, true),
                ("peso_pico_largo", "Kilos(Pico Largo)", "peso_pico_largo", 7, true),
                ("tamanio", "Tamaño", "tamanio", 6, true),
                ("etiqueta", "Etiqueta", "etiqueta", 6, true),
                ("sugerencia_produccion", "Sugerencia", "sugerencia_produccion", 8, true),
                ("ubicacion", "Ubicación", "ubicacion", 8, true),
                ("semaforo", "Semáforo", "semaforo", 8, true)
            };

            foreach (var col in columns)
            {
                if (!col.visible)
                {
                    gridEntradas.Columns.Add(new DataGridViewTextBoxColumn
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
                    gridEntradas.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
                        FillWeight = col.fillWeight
                    });
                }
            }
            // ✅ ESTABLECER ALTURA DEL HEADER
            gridEntradas.ColumnHeadersHeight = 45;
            gridEntradas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
        }

        // ================================================================
        // CARGA DE DATOS - ÓRDENES DE SALIDA
        // ================================================================
        private void CargarEntradasDisponiblesOS()
        {
            try
            {
                string query = @"
            SELECT 
                m.id_entrada,
                m.fecha_entrada,
                m.lote,
                m.logo,
                m.peso_promedio,
                m.tamanio,
                m.sugerencia_produccion,
                m.ubicacion,
                p.nombre AS productor,
                v.nombre AS variedad,
                m.entrada_cajones AS total_cajones,
                COALESCE(v_resumen_entradas_completo.restante, 0) AS saldo_disponible,
                m.semaforo,
                m.costo,
                m.fecha_entrada AS fecha_entrada_origen
            FROM materia_prima_entrada m
            LEFT JOIN cat_productores p ON m.id_productor = p.id_productor
            LEFT JOIN cat_variedades v ON m.id_variedad = v.id_variedad
            LEFT JOIN (
                SELECT id_entrada, restante 
                FROM v_resumen_entradas_completo
            ) v_resumen_entradas_completo ON m.id_entrada = v_resumen_entradas_completo.id_entrada
            WHERE m.eliminado_por IS NULL
              AND m.entrada_cajones > 0
              AND COALESCE(v_resumen_entradas_completo.restante, 0) > 0
            ORDER BY m.fecha_entrada DESC, m.lote";

                dtEntradasDisponiblesOS = dbHelper.ExecuteSelectQuery(query);

                // ✅ VERIFICAR QUE LAS COLUMNAS EXISTAN
                if (dtEntradasDisponiblesOS != null)
                {
                    // ✅ SI NO EXISTE LA COLUMNA SEMAFORO, AGREGARLA MANUALMENTE
                    if (!dtEntradasDisponiblesOS.Columns.Contains("semaforo"))
                    {
                        dtEntradasDisponiblesOS.Columns.Add("semaforo", typeof(string));
                        foreach (DataRow row in dtEntradasDisponiblesOS.Rows)
                        {
                            row["semaforo"] = "N/A";
                        }
                    }

                    if (!dtEntradasDisponiblesOS.Columns.Contains("costo"))
                    {
                        dtEntradasDisponiblesOS.Columns.Add("costo", typeof(decimal));
                        foreach (DataRow row in dtEntradasDisponiblesOS.Rows)
                        {
                            row["costo"] = 0;
                        }
                    }

                    if (!dtEntradasDisponiblesOS.Columns.Contains("fecha_entrada_origen"))
                    {
                        dtEntradasDisponiblesOS.Columns.Add("fecha_entrada_origen", typeof(DateTime));
                        foreach (DataRow row in dtEntradasDisponiblesOS.Rows)
                        {
                            row["fecha_entrada_origen"] = DateTime.Now;
                        }
                    }

                    gridOrdenesSalida.DataSource = dtEntradasDisponiblesOS;
                    ConfigurarColumnasGridOrdenesSalida();
                    dtEntradasDisponiblesOS_Original = dtEntradasDisponiblesOS.Copy();
                }
                else
                {
                    gridOrdenesSalida.DataSource = null;
                }
                gridOrdenesSalida.Columns[0].Visible = false;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar entradas disponibles: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasGridOrdenesSalida()
        {
            gridOrdenesSalida.Columns.Clear();

            var columns = new (string name, string header, int width, string property, bool numeric)[]
            {
        ("id_entrada", "ID", 0, "id_entrada", false),
        ("lote", "Lote", 80, "lote", false),
        ("logo", "Logo", 100, "logo", false),
        ("productor", "Productor", 150, "productor", false),
        ("variedad", "Variedad", 120, "variedad", false),
        ("fecha_entrada", "Fecha Entrada", 100, "fecha_entrada", false),
        ("total_cajones", "Total", 80, "total_cajones", true),
        ("saldo_disponible", "Disponible", 80, "saldo_disponible", true),
        ("peso_promedio", "Peso Prom.", 100, "peso_promedio", true),
        ("tamanio", "Tamaño", 80, "tamanio", false)
            };

            foreach (var col in columns)
            {
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.Name = col.name;
                column.HeaderText = col.header;
                column.DataPropertyName = col.property;
                column.Width = col.width;
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (col.numeric)
                {
                    column.DefaultCellStyle.Format = "N0";
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                gridOrdenesSalida.Columns.Add(column);
            }

            gridOrdenesSalida.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ConfigurarColumnasDetalleOrden()
        {
            gridDetalleOrden.Columns.Clear();

            var columns = new (string name, string header, int width, string property, bool numeric)[]
            {
        ("id_entrada", "ID", 0, "id_entrada", false),
        ("lote", "Lote", 80, "lote", false),
        ("logo", "Logo", 100, "logo", false),
        ("peso_promedio", "Peso Prom.", 100, "peso_promedio", true),
        ("cantidad_cajones", "Cajones", 80, "cantidad_cajones", true),
        ("semaforo", "Semáforo", 90, "semaforo", false),
        ("costo", "Costo", 90, "costo", true),
        ("fecha_entrada", "F. Entrada", 100, "fecha_entrada", false),
        ("tamanio", "Tamaño", 80, "tamanio", false)  // ✅ NUEVA COLUMNA
            };

            foreach (var col in columns)
            {
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.Name = col.name;
                column.HeaderText = col.header;
                column.DataPropertyName = col.property;
                column.Width = col.width;
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (col.numeric)
                {
                    column.DefaultCellStyle.Format = "N2";
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                gridDetalleOrden.Columns.Add(column);
            }
            gridDetalleOrden.Columns[0].Visible = false;
            gridDetalleOrden.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ================================================================
        // CRUD - ENTRADAS
        // ================================================================

        private bool LogoExiste(string logo)
        {
            if (string.IsNullOrEmpty(logo))
                return false;

            try
            {
                string query = "SELECT COUNT(*) FROM materia_prima_entrada WHERE logo = @logo";
                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo }
                };
                int count = dbHelper.ExecuteScalarInt(query, parameters);
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        private string MostrarInputBox(string titulo, string mensaje)
        {
            using (var form = new MetroFramework.Forms.MetroForm())
            {
                form.Text = titulo;
                form.Size = new Size(400, 160);

                var label = new MetroFramework.Controls.MetroLabel();
                label.Text = mensaje;
                label.Location = new Point(20, 30);
                label.Size = new Size(350, 20);
                form.Controls.Add(label);

                var txtInput = new MetroFramework.Controls.MetroTextBox();
                txtInput.Location = new Point(20, 55);
                txtInput.Size = new Size(340, 23);
                txtInput.WaterMark = "Escriba el motivo aquí...";
                form.Controls.Add(txtInput);

                var btnOk = new MetroFramework.Controls.MetroButton();
                btnOk.Text = "Aceptar";
                btnOk.Location = new Point(160, 90);
                btnOk.Size = new Size(90, 30);
                btnOk.DialogResult = DialogResult.OK;
                form.Controls.Add(btnOk);

                var btnCancel = new MetroFramework.Controls.MetroButton();
                btnCancel.Text = "Cancelar";
                btnCancel.Location = new Point(260, 90);
                btnCancel.Size = new Size(90, 30);
                btnCancel.DialogResult = DialogResult.Cancel;
                form.Controls.Add(btnCancel);

                form.AcceptButton = btnOk;
                form.CancelButton = btnCancel;

                var result = form.ShowDialog();

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(txtInput.Text))
                {
                    return txtInput.Text.Trim();
                }
                return null;
            }
        }

        // ================================================================
        // GESTIÓN DE TEMPORADAS
        // ================================================================

        private void CargarTemporadaActual()
        {
            try
            {
                string query = "SELECT id_temporada, nombre, fecha_inicio, fecha_fin FROM public.get_temporada_activa()";
                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    idTemporadaActual = Convert.ToInt32(dt.Rows[0]["id_temporada"]);
                    nombreTemporadaActual = dt.Rows[0]["nombre"].ToString();
                }
                else
                {
                    idTemporadaActual = 0;
                    nombreTemporadaActual = "";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar temporada: {ex.Message}");
            }
        }

        // ================================================================
        // GESTIÓN DE TEMPORADAS (SIMPLIFICADA: UNA POR AÑO)
        // ================================================================

        private void VerificarTemporadaAlGuardar(string trailer, DateTime fechaEntrada)
        {
            try
            {
                // ✅ NUEVA LÓGICA: Una temporada por año.
                // El nombre de la temporada es simplemente el año (ej. "2024", "2025").
                int anio = fechaEntrada.Year;
                string nombreTemporada = anio.ToString();

                // 1) Verificar si ya existe una temporada para este año
                string queryExiste = "SELECT COUNT(*) FROM cat_temporadas WHERE anio = @anio";
                NpgsqlParameter[] paramsExiste = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@anio", NpgsqlTypes.NpgsqlDbType.Integer) { Value = anio }
                };

                int count = dbHelper.ExecuteScalarInt(queryExiste, paramsExiste);

                // 2) Si no existe, crearla automáticamente
                if (count == 0)
                {
                    // Cerrar cualquier temporada activa anterior (por si acaso)
                    string queryCerrar = @"
                UPDATE cat_temporadas 
                SET activo = false, 
                    fecha_fin = COALESCE(fecha_fin, @fecha_fin)
                WHERE activo = true AND anio <> @anio";

                    NpgsqlParameter[] paramsCerrar = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@fecha_fin", NpgsqlTypes.NpgsqlDbType.Date)
                    { Value = new DateTime(anio, 1, 1).AddDays(-1) }, // Un día antes del inicio del año
                new NpgsqlParameter("@anio", NpgsqlTypes.NpgsqlDbType.Integer) { Value = anio }
                    };
                    dbHelper.ExecuteNonQuery(queryCerrar, paramsCerrar);

                    // Insertar la nueva temporada
                    string queryInsert = @"
                INSERT INTO cat_temporadas (
                    nombre, 
                    fecha_inicio, 
                    fecha_fin,
                    activo, 
                    anio,
                    trailer_inicio,
                    creado_por
                ) VALUES (
                    @nombre, 
                    @fecha_inicio, 
                    NULL,
                    true, 
                    @anio,
                    @trailer,
                    @creado_por
                )";

                    NpgsqlParameter[] paramsInsert = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@nombre", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreTemporada },
                new NpgsqlParameter("@fecha_inicio", NpgsqlTypes.NpgsqlDbType.Date)
                    { Value = new DateTime(anio, 1, 1) }, // Inicio del año
                new NpgsqlParameter("@anio", NpgsqlTypes.NpgsqlDbType.Integer) { Value = anio },
                new NpgsqlParameter("@trailer", NpgsqlTypes.NpgsqlDbType.Varchar)
                    { Value = string.IsNullOrEmpty(trailer) ? (object)DBNull.Value : trailer },
                new NpgsqlParameter("@creado_por", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual }
                    };

                    int filas = dbHelper.ExecuteNonQuery(queryInsert, paramsInsert);

                    if (filas > 0)
                    {
                        MetroMessageBox.Show(this,
                            $"✅ Se creó automáticamente la temporada '{nombreTemporada}' para el año {anio}.",
                            "Nueva Temporada", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarTemporadaActual();
                    }
                }
                else
                {
                    // Si ya existe, asegurarse de que esté activa
                    string queryActivar = @"
                UPDATE cat_temporadas 
                SET activo = true 
                WHERE anio = @anio AND activo = false";

                    NpgsqlParameter[] paramsActivar = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@anio", NpgsqlTypes.NpgsqlDbType.Integer) { Value = anio }
                    };
                    dbHelper.ExecuteNonQuery(queryActivar, paramsActivar);
                }
            }
            catch (Exception ex)
            {
                // No interrumpir el flujo principal, solo registrar
                Console.WriteLine($"Error al verificar temporada: {ex.Message}");
            }
        }
        /// <summary>
        /// Cuando se hace una salida a PRODUCCIÓN con logos Picolargo,
        /// esos cajones se suman al inventario de cajones vacíos Picolargo.
        /// </summary>
        private void SumarCajonesVaciosPicolargoPorSalidaProduccion(
            string logo, int cantidadCajones, string folio, int idUsuario)
        {
            try
            {
                if (string.IsNullOrEmpty(logo) || !logo.ToUpper().Contains("PICOLARGO"))
                    return;

                if (cantidadCajones <= 0)
                    return;

                // 1) Verificar si ya existe el registro
                string qSelect = @"
            SELECT id_cajon_vacio 
            FROM inventario_cajones_vacios_picolargo
            WHERE logo = @logo AND activo = true 
            LIMIT 1";

                NpgsqlParameter[] selectParams = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo }
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(qSelect, selectParams);
                int idCajonVacio = 0;

                if (dt != null && dt.Rows.Count > 0)
                {
                    idCajonVacio = Convert.ToInt32(dt.Rows[0]["id_cajon_vacio"]);
                }

                List<(string, NpgsqlParameter[])> commands = new List<(string, NpgsqlParameter[])>();

                if (idCajonVacio > 0)
                {
                    // UPDATE sin concatenar en observaciones
                    string qUpdate = @"
                UPDATE inventario_cajones_vacios_picolargo
                SET cantidad = cantidad + @cantidad,
                    fecha_actualizacion = NOW(),
                    actualizado_por = @usuario
                WHERE id_cajon_vacio = @id";

                    NpgsqlParameter[] updateParams = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadCajones },
                new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuario },
                new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idCajonVacio }
                    };

                    commands.Add((qUpdate, updateParams));
                }
                else
                {
                    // INSERT
                    string qInsert = @"
                INSERT INTO inventario_cajones_vacios_picolargo
                    (logo, cantidad, created_at, created_by, activo, actualizado_por)
                VALUES (@logo, @cantidad, NOW(), @usuario, true, @usuario)";

                    NpgsqlParameter[] insertParams = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo },
                new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadCajones },
                new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuario }
                    };

                    commands.Add((qInsert, insertParams));
                }

                if (!dbHelper.ExecuteInTransaction(commands, out string errorTx))
                {
                    System.Diagnostics.Debug.WriteLine($"Error al sumar cajones Picolargo: {errorTx}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al sumar cajones Picolargo: {ex.Message}");
            }
        }

        // ================================================================
        // GUARDAR ENTRADA
        // ================================================================

        private void GuardarEntrada()
        {
            try
            {
                if (!ValidarCampos())
                    return;

                DateTime fechaEntrada = dtpFechaEntrada.Value.Date;
                string lote = txtLote.Text.Trim();
                int idProductor = Convert.ToInt32(cbProductor.SelectedValue);
                int idVariedad = Convert.ToInt32(cbVariedad.SelectedValue);
                string trailer = txtTrailer.Text.Trim();
                int entradaCajones = (int)nudEntradaCajones.Value;
                decimal pesoPicoLargo = string.IsNullOrEmpty(txtPesoPicoLargo.Text) ? 0 : decimal.Parse(txtPesoPicoLargo.Text);
                string tamanio = cbTamanio.Text.Trim().ToUpperInvariant();
                int apuro = (int)nudApuro.Value;
                string semaforo = "EN ESPERA DE ANALISIS";

                // ✅ VALORES QUE EL USUARIO INGRESA MANUALMENTE
                decimal pesoPromedio = string.IsNullOrEmpty(txtPromedioCajon.Text) ? 0 : decimal.Parse(txtPromedioCajon.Text);
                decimal pesoTaraUnidad = string.IsNullOrEmpty(TxtPesoTaraUnidad.Text) ? 70 : decimal.Parse(TxtPesoTaraUnidad.Text);

                // ================================================================
                // ✅ VERIFICAR TEMPORADA ANTES DE GUARDAR
                // ================================================================
                VerificarTemporadaAlGuardar(trailer, fechaEntrada);

                // ================================================================
                // OBTENER CHOFER (si escribió uno nuevo, guardarlo)
                // ================================================================
                int? idChofer = null;
                string nombreChofer = cmbChofer.Text.Trim();

                if (!string.IsNullOrEmpty(nombreChofer))
                {
                    bool existe = false;
                    foreach (DataRowView item in cmbChofer.Items)
                    {
                        if (item["nombre"].ToString().Equals(nombreChofer, StringComparison.OrdinalIgnoreCase))
                        {
                            idChofer = Convert.ToInt32(item["id_chofer"]);
                            existe = true;
                            break;
                        }
                    }

                    if (!existe)
                    {
                        idChofer = GuardarChoferSiNoExiste(nombreChofer);
                    }
                }

                // ================================================================
                // OBTENER PROCEDENCIA (si escribió una nueva, guardarla)
                // ================================================================
                int? idProcedencia = null;
                string procedenciaTexto = cmbProcedencia.Text.Trim();

                if (!string.IsNullOrEmpty(procedenciaTexto))
                {
                    bool existe = false;
                    foreach (DataRowView item in cmbProcedencia.Items)
                    {
                        if (item["nombre"].ToString().Equals(procedenciaTexto, StringComparison.OrdinalIgnoreCase))
                        {
                            idProcedencia = Convert.ToInt32(item["id_procedencia"]);
                            existe = true;
                            break;
                        }
                    }

                    if (!existe)
                    {
                        idProcedencia = GuardarProcedenciaSiNoExiste(procedenciaTexto);
                    }
                }

                // ================================================================
                // OBTENER LOGO
                // ================================================================
                string logo = cmbLogo.Text.Trim();
                bool logoNuevo = !string.IsNullOrEmpty(logo) && !LogoExiste(logo);

                string observaciones = txtObservaciones.Text.Trim();
                string sugerencia = cbSugerencia.SelectedItem?.ToString();
                string ubicacion = cbUbicacion.SelectedItem != null ? cbUbicacion.Text : null;
                decimal costo = 0;
                if (!string.IsNullOrEmpty(txtCosto.Text))
                    decimal.TryParse(txtCosto.Text, out costo);

                // ================================================================
                // ✅ NUEVO: DETECTAR RETORNO DE CAJONES PICOLARGO
                // Si el logo es Picolargo y el productor tenía cajones prestados,
                // se descuenta del inventario de vacíos Picolargo.
                // ================================================================
                if (!string.IsNullOrEmpty(logo) && logo.ToUpper().Contains("PICOLARGO"))
                {
                    int descontados = DescontarCajonesVaciosPicolargoPorRetorno(
                        idProductor, logo, entradaCajones, lote, idUsuarioActual);

                    if (descontados > 0)
                    {
                        MetroMessageBox.Show(this,
                            $"ℹ️ Se detectó retorno de cajones Picolargo por parte del productor.\n\n" +
                            $"Se descontaron {descontados} cajones del inventario de vacíos Picolargo.\n" +
                            $"Motivo: el productor trajo cajones llenos que la empresa le había prestado.",
                            "Retorno detectado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                if (isEditMode && idEntradaEdit > 0)
                {
                    // ✅ UPDATE - SOLO campos que el usuario ingresa manualmente
                    string query = @"
                        UPDATE materia_prima_entrada SET
                            fecha_entrada = @fecha_entrada,
                            lote = @lote,
                            id_productor = @id_productor,
                            id_variedad = @id_variedad,
                            id_procedencia = @id_procedencia,
                            id_chofer = @id_chofer,
                            nombre_chofer = @nombre_chofer,
                            trailer = @trailer,
                            entrada_cajones = @entrada_cajones,
                            peso_pico_largo = @peso_pico_largo,
                            tamanio = @tamanio,
                            apuro = @apuro,
                            semaforo = @semaforo,
                            observaciones = @observaciones,
                            sugerencia_produccion = @sugerencia_produccion,
                            procedencia = @procedencia,
                            ubicacion = @ubicacion,
                            logo = @logo,
                            costo = @costo,
                            peso_promedio = @peso_promedio,
                            peso_tara_unidad = @peso_tara_unidad,
                            editado_por = @editado_por,
                            fecha_edicion = NOW()
                        WHERE id_entrada = @id_entrada";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@fecha_entrada", NpgsqlTypes.NpgsqlDbType.Date) { Value = fechaEntrada },
                        new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = lote },
                        new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProductor },
                        new NpgsqlParameter("@id_variedad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idVariedad },
                        new NpgsqlParameter("@id_procedencia", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProcedencia ?? (object)DBNull.Value },
                        new NpgsqlParameter("@id_chofer", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idChofer ?? (object)DBNull.Value },
                        new NpgsqlParameter("@nombre_chofer", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(nombreChofer) ? (object)DBNull.Value : nombreChofer },
                        new NpgsqlParameter("@trailer", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(trailer) ? (object)DBNull.Value : trailer },
                        new NpgsqlParameter("@entrada_cajones", NpgsqlTypes.NpgsqlDbType.Integer) { Value = entradaCajones },
                        new NpgsqlParameter("@peso_pico_largo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = pesoPicoLargo > 0 ? (object)pesoPicoLargo : DBNull.Value },
                        new NpgsqlParameter("@tamanio", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(tamanio) ? (object)DBNull.Value : tamanio },
                        new NpgsqlParameter("@apuro", NpgsqlTypes.NpgsqlDbType.Integer) { Value = apuro > 0 ? (object)apuro : DBNull.Value },
                        new NpgsqlParameter("@semaforo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = semaforo ?? "EN ESPERA DE ANALISIS" },
                        new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones },
                        new NpgsqlParameter("@sugerencia_produccion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(sugerencia) ? (object)DBNull.Value : sugerencia },
                        new NpgsqlParameter("@procedencia", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(procedenciaTexto) ? (object)DBNull.Value : procedenciaTexto },
                        new NpgsqlParameter("@ubicacion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(ubicacion) ? (object)DBNull.Value : ubicacion },
                        new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(logo) ? (object)DBNull.Value : logo },
                        new NpgsqlParameter("@costo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = costo > 0 ? (object)costo : DBNull.Value },
                        new NpgsqlParameter("@peso_promedio", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = pesoPromedio > 0 ? (object)pesoPromedio : DBNull.Value },
                        new NpgsqlParameter("@peso_tara_unidad", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = pesoTaraUnidad > 0 ? (object)pesoTaraUnidad : DBNull.Value },
                        new NpgsqlParameter("@editado_por", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                        new NpgsqlParameter("@id_entrada", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEntradaEdit }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        if (logoNuevo)
                            CargarLogos();

                        MetroMessageBox.Show(this, "✅ Entrada actualizada correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarEntradas();
                        LimpiarCampos();
                        ActualizarGridPrincipal();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo actualizar la entrada.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // ✅ INSERT - SOLO campos que el usuario ingresa manualmente
                    string query = @"
                        INSERT INTO materia_prima_entrada (
                            fecha_entrada, 
                            lote, 
                            id_productor, 
                            id_variedad, 
                            id_procedencia,
                            id_chofer,
                            nombre_chofer,
                            trailer, 
                            entrada_cajones, 
                            peso_pico_largo, 
                            tamanio, 
                            apuro, 
                            semaforo, 
                            observaciones,
                            registrado_por, 
                            sugerencia_produccion, 
                            procedencia,
                            ubicacion, 
                            logo, 
                            costo, 
                            peso_promedio, 
                            peso_tara_unidad
                        ) VALUES (
                            @fecha_entrada, 
                            @lote, 
                            @id_productor, 
                            @id_variedad, 
                            @id_procedencia,
                            @id_chofer,
                            @nombre_chofer,
                            @trailer, 
                            @entrada_cajones, 
                            @peso_pico_largo, 
                            @tamanio, 
                            @apuro, 
                            @semaforo, 
                            @observaciones,
                            @registrado_por, 
                            @sugerencia_produccion, 
                            @procedencia,
                            @ubicacion, 
                            @logo, 
                            @costo, 
                            @peso_promedio, 
                            @peso_tara_unidad
                        )";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@fecha_entrada", NpgsqlTypes.NpgsqlDbType.Date) { Value = fechaEntrada },
                        new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = lote },
                        new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProductor },
                        new NpgsqlParameter("@id_variedad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idVariedad },
                        new NpgsqlParameter("@id_procedencia", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProcedencia ?? (object)DBNull.Value },
                        new NpgsqlParameter("@id_chofer", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idChofer ?? (object)DBNull.Value },
                        new NpgsqlParameter("@nombre_chofer", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(nombreChofer) ? (object)DBNull.Value : nombreChofer },
                        new NpgsqlParameter("@trailer", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(trailer) ? (object)DBNull.Value : trailer },
                        new NpgsqlParameter("@entrada_cajones", NpgsqlTypes.NpgsqlDbType.Integer) { Value = entradaCajones },
                        new NpgsqlParameter("@peso_pico_largo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = pesoPicoLargo > 0 ? (object)pesoPicoLargo : DBNull.Value },
                        new NpgsqlParameter("@tamanio", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(tamanio) ? (object)DBNull.Value : tamanio },
                        new NpgsqlParameter("@apuro", NpgsqlTypes.NpgsqlDbType.Integer) { Value = apuro > 0 ? (object)apuro : DBNull.Value },
                        new NpgsqlParameter("@semaforo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = semaforo ?? "EN ESPERA DE ANALISIS" },
                        new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones },
                        new NpgsqlParameter("@registrado_por", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                        new NpgsqlParameter("@sugerencia_produccion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(sugerencia) ? (object)DBNull.Value : sugerencia },
                        new NpgsqlParameter("@procedencia", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(procedenciaTexto) ? (object)DBNull.Value : procedenciaTexto },
                        new NpgsqlParameter("@ubicacion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(ubicacion) ? (object)DBNull.Value : ubicacion },
                        new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(logo) ? (object)DBNull.Value : logo },
                        new NpgsqlParameter("@costo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = costo > 0 ? (object)costo : DBNull.Value },
                        new NpgsqlParameter("@peso_promedio", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = pesoPromedio > 0 ? (object)pesoPromedio : DBNull.Value },
                        new NpgsqlParameter("@peso_tara_unidad", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = pesoTaraUnidad > 0 ? (object)pesoTaraUnidad : DBNull.Value }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        if (logoNuevo)
                            CargarLogos();

                        MetroMessageBox.Show(this, "✅ Entrada registrada correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarEntradas();
                        LimpiarCampos();
                        ActualizarGridPrincipal();
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo registrar la entrada.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                gridEntradas.ClearSelection();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar la entrada: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EliminarEntrada()
        {
            try
            {
                if (idEntradaEdit <= 0)
                {
                    MetroMessageBox.Show(this, "Seleccione una entrada para eliminar.",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string motivo = MostrarInputBox("Motivo de Eliminación", "Ingrese el motivo de eliminación:");

                if (string.IsNullOrEmpty(motivo))
                {
                    MetroMessageBox.Show(this, "Debe ingresar un motivo para eliminar.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string queryCheck = @"
                    SELECT COUNT(*) 
                    FROM requisiciones_materia_prima_detalle 
                    WHERE id_entrada_materia_prima = @id_entrada";

                NpgsqlParameter[] checkParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_entrada", NpgsqlTypes.NpgsqlDbType.Integer)
                        { Value = idEntradaEdit }
                };

                int totalAsociados = dbHelper.ExecuteScalarInt(queryCheck, checkParams);

                if (totalAsociados > 0)
                {
                    MetroMessageBox.Show(this,
                        $"No se puede eliminar la entrada porque tiene {totalAsociados} requisiciones asociadas.\n\n" +
                        "Primero debe eliminar las requisiciones asociadas.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirm = MetroMessageBox.Show(this,
                    "¿Está seguro de que desea eliminar esta entrada?\n\n" +
                    "Esta acción quedará registrada en el historial de auditoría.",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                string queryDelete = @"
                    DELETE FROM materia_prima_entrada 
                    WHERE id_entrada = @id_entrada";

                NpgsqlParameter[] deleteParams = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_entrada", NpgsqlTypes.NpgsqlDbType.Integer)
                        { Value = idEntradaEdit }
                };

                int filasAfectadas = dbHelper.ExecuteNonQuery(queryDelete, deleteParams);

                if (filasAfectadas > 0)
                {
                    MetroMessageBox.Show(this, "✅ Entrada eliminada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarEntradas();
                    LimpiarCampos();
                    ActualizarGridPrincipal();
                }
                else
                {
                    MetroMessageBox.Show(this, "No se pudo eliminar la entrada.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar la entrada: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarEntradaEnCampos()
        {
            try
            {
                if (gridEntradas.SelectedRows.Count == 0)
                    return;

                DataGridViewRow row = gridEntradas.SelectedRows[0];
                if (row.DataBoundItem == null)
                    return;

                DataRowView drv = (DataRowView)row.DataBoundItem;

                idEntradaEdit = Convert.ToInt32(drv["id_entrada"]);
                dtpFechaEntrada.Value = Convert.ToDateTime(drv["fecha_entrada"]);
                txtLote.Text = drv["lote"].ToString();
                cbProductor.SelectedValue = Convert.ToInt32(drv["id_productor"]);
                cbVariedad.SelectedValue = Convert.ToInt32(drv["id_variedad"]);

                // Cargar Procedencia por ID
                if (drv["id_procedencia"] != DBNull.Value)
                {
                    int idProc = Convert.ToInt32(drv["id_procedencia"]);
                    foreach (DataRowView item in cmbProcedencia.Items)
                    {
                        if (Convert.ToInt32(item["id_procedencia"]) == idProc)
                        {
                            cmbProcedencia.SelectedItem = item;
                            break;
                        }
                    }
                }
                else
                {
                    cmbProcedencia.Text = drv["procedencia"]?.ToString() ?? "";
                }

                // Cargar Chofer por ID
                if (drv["id_chofer"] != DBNull.Value)
                {
                    int idChof = Convert.ToInt32(drv["id_chofer"]);
                    foreach (DataRowView item in cmbChofer.Items)
                    {
                        if (Convert.ToInt32(item["id_chofer"]) == idChof)
                        {
                            cmbChofer.SelectedItem = item;
                            break;
                        }
                    }
                }
                else
                {
                    cmbChofer.Text = drv["chofer"]?.ToString() ?? "";
                }

                txtTrailer.Text = drv["trailer"]?.ToString() ?? "";
                nudEntradaCajones.Value = Convert.ToInt32(drv["entrada_cajones"]);
                txtPesoBruto.Text = drv["peso_bruto"].ToString();

                txtPesoPicoLargo.Text = drv["peso_pico_largo"] != DBNull.Value
                    ? Convert.ToDecimal(drv["peso_pico_largo"]).ToString("0.##")
                    : "0";

                // Cargar peso_promedio (input usuario)
                txtPromedioCajon.Text = drv["peso_promedio"] != DBNull.Value
                    ? Convert.ToDecimal(drv["peso_promedio"]).ToString("0.##")
                    : "0";

                // Cargar peso_tara_unidad (input usuario)
                TxtPesoTaraUnidad.Text = drv["peso_tara_unidad"] != DBNull.Value
                    ? Convert.ToDecimal(drv["peso_tara_unidad"]).ToString("0.##")
                    : "70";

                cbTamanio.SelectedItem = drv["tamanio"]?.ToString();
                nudApuro.Value = drv["apuro"] != DBNull.Value ? Convert.ToInt32(drv["apuro"]) : 0;
                txtObservaciones.Text = drv["observaciones"]?.ToString() ?? "";
                cbSugerencia.SelectedItem = drv["sugerencia_produccion"]?.ToString();

                // Cargar procedencia (texto de respaldo)
                string procedenciaTexto = drv["procedencia"]?.ToString();
                if (!string.IsNullOrEmpty(procedenciaTexto) && cmbProcedencia.SelectedIndex == -1)
                {
                    cmbProcedencia.Text = procedenciaTexto;
                }

                // Cargar ubicación
                string ubicacion = drv["ubicacion"]?.ToString();
                if (!string.IsNullOrEmpty(ubicacion))
                {
                    foreach (DataRowView item in cbUbicacion.Items)
                    {
                        if (item["nombre"].ToString() == ubicacion)
                        {
                            cbUbicacion.SelectedItem = item;
                            break;
                        }
                    }
                }

                // Cargar logo
                string logo = drv["logo"]?.ToString();
                cmbLogo.Text = logo;
                if (!string.IsNullOrEmpty(logo))
                {
                    foreach (DataRowView item in cmbLogo.Items)
                    {
                        if (item["logo"].ToString() == logo)
                        {
                            cmbLogo.SelectedItem = item;
                            break;
                        }
                    }
                    if (cmbLogo.SelectedIndex == -1)
                        cmbLogo.Text = logo;
                }

                txtCosto.Text = drv["costo"] != DBNull.Value
                    ? Convert.ToDecimal(drv["costo"]).ToString("0.00")
                    : "";

                CalcularValores();
                isEditMode = true;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar la entrada: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            dtpFechaEntrada.Value = DateTime.Now;
            txtLote.Clear();
            cbProductor.SelectedIndex = -1;
            cbVariedad.SelectedIndex = -1;
            txtTrailer.Clear();
            nudEntradaCajones.Value = 0;
            txtPesoBruto.Clear();
            txtPesoPicoLargo.Clear();
            txtPesoTara.Clear();
            txtPesoNeto.Clear();
            txtPromedioCajon.Clear();
            txtDiferenciaKg.Clear();
            cbTamanio.SelectedIndex = -1;
            nudApuro.Value = 0;
            txtEtiqueta.Clear();
            cmbChofer.SelectedIndex = -1;
            cmbChofer.Text = "";
            txtObservaciones.Clear();
            cbSugerencia.SelectedIndex = -1;
            cmbProcedencia.SelectedIndex = -1;
            cmbProcedencia.Text = "";
            txtCosto.Clear();
            cmbLogo.SelectedIndex = -1;
            cmbLogo.Text = "";
            cbUbicacion.SelectedIndex = -1;
            TxtPesoTaraUnidad.Text = "70";

            idEntradaEdit = 0;
            isEditMode = false;

            if (gridEntradas.SelectedRows.Count > 0)
                gridEntradas.SelectedRows[0].Selected = false;
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtLote.Text))
            {
                MetroMessageBox.Show(this, "El lote es obligatorio.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLote.Focus();
                return false;
            }

            if (cbProductor.SelectedIndex < 0)
            {
                MetroMessageBox.Show(this, "Seleccione un productor.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbProductor.Focus();
                return false;
            }

            if (cbVariedad.SelectedIndex < 0)
            {
                MetroMessageBox.Show(this, "Seleccione una variedad.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbVariedad.Focus();
                return false;
            }

            // El tamaño es obligatorio. No depender de SelectedItem porque
            // un ComboBox editable puede mostrar texto sin seleccionar un ítem.
            string tamanioValidar = cbTamanio.Text.Trim().ToUpperInvariant();
            if (Array.IndexOf(new[] { "GRANDE", "MIXTA", "CHICA", "CANICA" }, tamanioValidar) < 0)
            {
                MetroMessageBox.Show(this, "Seleccione un tamaño válido: GRANDE, MIXTA, CHICA o CANICA.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbTamanio.Focus();
                return false;
            }

            if (cbUbicacion.SelectedIndex < 0)
            {
                MetroMessageBox.Show(this, "Seleccione una ubicación.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbUbicacion.Focus();
                return false;
            }

            if (nudEntradaCajones.Value <= 0)
            {
                MetroMessageBox.Show(this, "La cantidad de cajones debe ser mayor a 0.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudEntradaCajones.Focus();
                return false;
            }
            if (nudApuro.Value <= 0)
            {
                MetroMessageBox.Show(this, "El apuro debe ser mayor a 0.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudApuro.Focus();
                return false;
            }
            // Validar peso_promedio (se puede dejar opcional)
            if (!string.IsNullOrEmpty(txtPromedioCajon.Text))
            {
                if (!decimal.TryParse(txtPromedioCajon.Text, out _))
                {
                    MetroMessageBox.Show(this, "Ingrese un peso promedio válido.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPromedioCajon.Focus();
                    return false;
                }
            }

            return true;
        }

        // ================================================================
        // EVENTOS
        // ================================================================

        private void ActualizarGridPrincipal()
        {
            // ✅ Recorrer la cadena de Owners hasta encontrar Form1
            // (MetroFramework envuelve el Owner en formularios de sombra)
            Form owner = this.Owner;
            while (owner != null)
            {
                if (owner is Form1 form1 && !form1.IsDisposed)
                {
                    form1.CargarEntradas_MP();
                    return;
                }
                owner = owner.Owner;
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e) => this.Close();

        private void MateriaPrimaEntradaForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) this.Close();
            if (e.Control && e.KeyCode == Keys.S) GuardarEntrada();
        }

        private void MateriaPrimaEntradaForm_Load(object sender, EventArgs e)
        {
            dtpFechaEntrada.Value = DateTime.Today;
            gridEntradas.ClearSelection();
            radioSalidaProduccion.Checked = true;
            // ✅ Configurar que la pestaña de Entradas esté seleccionada
            metroTabControl1.SelectedIndex = 0;
            AjustarAlturaPaneles(); // ✅ NUEVO
            CargarColumnasComboFiltro();
            grid_ordenes_salida.ClearSelection();
        }
        private void AjustarAlturaPaneles()
        {
            int altoPantalla = Screen.FromControl(this).WorkingArea.Height;

            // Para pantallas pequeñas, dar más espacio al grid
            int alturaPanelCampos;
            if (altoPantalla <= 768)
                alturaPanelCampos = 320;   // Reducir de 465 a 320
            else if (altoPantalla <= 900)
                alturaPanelCampos = 380;
            else
                alturaPanelCampos = 465;   // Valor original

            panelCampos.Height = alturaPanelCampos;
        }


        // ================================================================
        // EVENTO: tab_grids_SelectedIndexChanged (Pestañas superiores)
        // ================================================================
        private void tab_grids_SelectedIndexChanged(object sender, EventArgs e)
        {
            // ✅ Limpiar el filtro al cambiar de pestaña
            if (txtBuscarGrid != null && !string.IsNullOrEmpty(txtBuscarGrid.Text))
            {
                txtBuscarGrid.TextChanged -= txtBuscarGrid_TextChanged;
                txtBuscarGrid.Text = string.Empty;
                txtBuscarGrid.TextChanged += txtBuscarGrid_TextChanged;
            }

            // ✅ POBLAR EL COMBO DE COLUMNAS SEGÚN LA PESTAÑA
            CargarColumnasComboFiltro();

            // ✅ Pestaña Salida Merma (índice 1)
            if (tab_grids.SelectedIndex == 1)
            {
                CargarSalidasMerma();
            }

            // ✅ Pestaña Órdenes de Salida - Lotes disponibles (índice 2)
            if (tab_grids.SelectedIndex == 2)
            {
                CargarEntradasDisponiblesOS();
            }

            // ✅ NUEVA Pestaña Órdenes Registradas (índice 3)
            if (tab_grids.SelectedIndex == 3)
            {
                CargarOrdenesSalidaRegistradas();
            }
            if (tab_grids.SelectedIndex == 4)  // Salida Vacios
            {
                CargarSalidaVacios();
            }
        }
        private void CargarSalidaVacios()
        {
            try
            {
                string query = @"
    SELECT 
        id_saldo,
        id_productor,
        productor,
        logo,
        cajones_disponibles,
        total_entregas,
        ultima_entrega
    FROM v_saldos_vacios_industrial
    ORDER BY productor ASC, logo ASC";

                DataTable dtOriginal = dbHelper.ExecuteSelectQuery(query);

                if (dtOriginal != null && dtOriginal.Rows.Count > 0)
                {
                    // ✅ AGRUPAR EN MEMORIA PARA EVITAR DUPLICADOS POR MAYÚSCULAS/MINÚSCULAS
                    dtSalidaVaciosOriginal = new DataTable();
                    dtSalidaVaciosOriginal.Columns.Add("id_saldo", typeof(int));
                    dtSalidaVaciosOriginal.Columns.Add("id_productor", typeof(int));
                    dtSalidaVaciosOriginal.Columns.Add("productor", typeof(string));
                    dtSalidaVaciosOriginal.Columns.Add("logo", typeof(string));
                    dtSalidaVaciosOriginal.Columns.Add("cajones_disponibles", typeof(int));
                    dtSalidaVaciosOriginal.Columns.Add("total_entregas", typeof(int));
                    dtSalidaVaciosOriginal.Columns.Add("ultima_entrega", typeof(DateTime));

                    // Diccionario para agrupar: Clave = "idProductor|LOGO_EN_MAYUSCULAS"
                    var agrupados = new Dictionary<string, DataRow>();

                    foreach (DataRow row in dtOriginal.Rows)
                    {
                        int idProd = Convert.ToInt32(row["id_productor"]);
                        string logoStr = row["logo"]?.ToString()?.Trim() ?? "";
                        string clave = $"{idProd}|{logoStr.ToUpper()}";

                        if (agrupados.ContainsKey(clave))
                        {
                            // Si ya existe, sumamos los cajones disponibles
                            DataRow existente = agrupados[clave];
                            int disponiblesActual = Convert.ToInt32(existente["cajones_disponibles"]);
                            int nuevosDisponibles = Convert.ToInt32(row["cajones_disponibles"]);
                            existente["cajones_disponibles"] = disponiblesActual + nuevosDisponibles;

                            // Sumamos entregas y tomamos la fecha más reciente
                            existente["total_entregas"] = Convert.ToInt32(existente["total_entregas"]) + Convert.ToInt32(row["total_entregas"]);

                            if (row["ultima_entrega"] != DBNull.Value)
                            {
                                DateTime fechaExistente = existente["ultima_entrega"] != DBNull.Value ? Convert.ToDateTime(existente["ultima_entrega"]) : DateTime.MinValue;
                                DateTime fechaNueva = Convert.ToDateTime(row["ultima_entrega"]);
                                if (fechaNueva > fechaExistente) existente["ultima_entrega"] = fechaNueva;
                            }
                        }
                        else
                        {
                            // Si es la primera vez que vemos esta combinación, la agregamos
                            DataRow nuevoRow = dtSalidaVaciosOriginal.NewRow();
                            nuevoRow["id_saldo"] = row["id_saldo"];
                            nuevoRow["id_productor"] = idProd;
                            nuevoRow["productor"] = row["productor"];
                            nuevoRow["logo"] = logoStr; // Guardamos el primer logo que apareció
                            nuevoRow["cajones_disponibles"] = row["cajones_disponibles"];
                            nuevoRow["total_entregas"] = row["total_entregas"];
                            nuevoRow["ultima_entrega"] = row["ultima_entrega"];
                            dtSalidaVaciosOriginal.Rows.Add(nuevoRow);
                            agrupados.Add(clave, nuevoRow);
                        }
                    }

                    grid_salida_vacios.DataSource = dtSalidaVaciosOriginal;
                    ConfigurarColumnasGridSalidaVacios();
                    grid_salida_vacios.Columns[0].Visible = false;

                    // Guardamos la copia original para el recálculo en vivo
                    dtSalidaVaciosOriginal_Original = dtSalidaVaciosOriginal.Copy();
                }
                else
                {
                    grid_salida_vacios.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar salida de vacíos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ================================================================
        // RECALCULAR SALDOS EN VIVO (descuenta lo que está en el detalle)
        // ================================================================
        private void RecalcularSaldosEnVivo()
        {
            try
            {
                // ============================================================
                // 1) RECALCULAR gridOrdenesSalida (PRODUCCION / VENTAS)
                // ============================================================
                if (dtEntradasDisponiblesOS_Original != null && dtEntradasDisponiblesOS != null)
                {
                    foreach (DataRow row in dtEntradasDisponiblesOS.Rows)
                    {
                        int idEntrada = Convert.ToInt32(row["id_entrada"]);
                        DataRow[] origRows = dtEntradasDisponiblesOS_Original.Select($"id_entrada = {idEntrada}");
                        if (origRows.Length > 0) row["saldo_disponible"] = origRows[0]["saldo_disponible"];
                    }

                    if (dtDetalleOrden != null)
                    {
                        foreach (DataRow dr in dtDetalleOrden.Rows)
                        {
                            bool esVacio = dr.Table.Columns.Contains("es_vacio_industrial") && dr["es_vacio_industrial"] != DBNull.Value && Convert.ToBoolean(dr["es_vacio_industrial"]);
                            if (esVacio) continue;

                            int idEntrada = Convert.ToInt32(dr["id_entrada"]);
                            int cantidad = Convert.ToInt32(dr["cantidad_cajones"]);
                            DataRow[] targetRows = dtEntradasDisponiblesOS.Select($"id_entrada = {idEntrada}");
                            if (targetRows.Length > 0)
                            {
                                int saldoActual = targetRows[0]["saldo_disponible"] != DBNull.Value ? Convert.ToInt32(targetRows[0]["saldo_disponible"]) : 0;
                                targetRows[0]["saldo_disponible"] = Math.Max(0, saldoActual - cantidad);
                            }
                        }
                    }
                    gridOrdenesSalida.Refresh();
                }

                // ============================================================
                // 2) RECALCULAR grid_salida_vacios (VACÍOS AJENOS)
                // ============================================================
                if (dtSalidaVaciosOriginal_Original != null && dtSalidaVaciosOriginal != null)
                {
                    // Restaurar saldos originales
                    foreach (DataRow row in dtSalidaVaciosOriginal.Rows)
                    {
                        int idProductor = Convert.ToInt32(row["id_productor"]);
                        string logo = row["logo"]?.ToString() ?? "";

                        // Como ya agrupamos, el Select buscará la única fila coincidente
                        DataRow[] origRows = dtSalidaVaciosOriginal_Original.Select($"id_productor = {idProductor} AND logo = '{logo.Replace("'", "''")}'");
                        if (origRows.Length > 0) row["cajones_disponibles"] = origRows[0]["cajones_disponibles"];
                    }

                    // Descontar saldos
                    if (dtDetalleOrden != null)
                    {
                        foreach (DataRow dr in dtDetalleOrden.Rows)
                        {
                            bool esVacio = dr.Table.Columns.Contains("es_vacio_industrial") && dr["es_vacio_industrial"] != DBNull.Value && Convert.ToBoolean(dr["es_vacio_industrial"]);
                            if (!esVacio) continue;

                            int idProductor = Convert.ToInt32(dr["id_productor"]);
                            string logoDetalle = dr["logo"]?.ToString() ?? "";
                            int cantidad = Convert.ToInt32(dr["cantidad_cajones"]);

                            // Buscamos la fila exacta (ahora es segura la comparación porque no hay duplicados)
                            DataRow[] targetRows = dtSalidaVaciosOriginal.Select($"id_productor = {idProductor} AND logo = '{logoDetalle.Replace("'", "''")}'");

                            if (targetRows.Length > 0)
                            {
                                int saldoActual = targetRows[0]["cajones_disponibles"] != DBNull.Value ? Convert.ToInt32(targetRows[0]["cajones_disponibles"]) : 0;
                                targetRows[0]["cajones_disponibles"] = Math.Max(0, saldoActual - cantidad);
                            }
                        }
                    }
                    grid_salida_vacios.Refresh();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al recalcular saldos en vivo: {ex.Message}");
            }
        }

        private void ConfigurarColumnasGridSalidaVacios()
        {
            grid_salida_vacios.Columns.Clear();

            var columns = new (string name, string header, string property, int fillWeight, bool visible)[]
            {
        ("id_saldo",              "ID Saldo",       "id_saldo",              0,  false),
        ("id_productor",          "ID Productor",   "id_productor",          0,  false),
        ("productor",             "Productor",      "productor",             25, true),
        ("logo",                  "Logo",           "logo",                  15, true),
        ("cajones_disponibles",   "Disponibles a Entregar","cajones_disponibles",   15, true),
        ("total_entregas",        "Total Entregas","total_entregas",        15, true),
        ("ultima_entrega",        "Última Entrega","ultima_entrega",        15, true)
            };

            foreach (var col in columns)
            {
                if (!col.visible)
                {
                    grid_salida_vacios.Columns.Add(new DataGridViewTextBoxColumn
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

                    if (col.name.Contains("cajones") || col.name.Contains("total"))
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        column.DefaultCellStyle.Format = "N0";
                    }

                    grid_salida_vacios.Columns.Add(column);
                }
            }

            grid_salida_vacios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid_salida_vacios.ColumnHeadersHeight = 40;
        }

        // ================================================================
        // EVENTO: metroTabControl1_SelectedIndexChanged (Pestañas inferiores - Entradas/Salidas)
        // ================================================================
        private void metroTabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            gridEntradas.ClearSelection();

            if (metroTabControl1.SelectedIndex == 0)
            {
                // ✅ Pestaña de Entradas
                CargarEntradas();
                cancelar_out_scrap();
                // Habilitar controles de entrada
                card_entrada.Enabled = true;
            }
            else if (metroTabControl1.SelectedIndex == 1)
            {
                // ✅ Pestaña de Salidas
                CargarSalidasMerma();
                CargarEntradasDisponiblesOS();
                //txtFolioOS.Text = GenerarFolioOS();
                // Deshabilitar controles de entrada
                card_entrada.Enabled = false;
            }
        }

        // ================================================================
        // EVENTOS DE GRID - ENTRADAS
        // ================================================================
        private void gridEntradas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (metroTabControl1.SelectedIndex == 0)
            {
                habilitarDeshabilitarControles(false);
                CargarEntradaEnCampos();
                btnCancelar.Enabled = true;
                btnEditar.Enabled = true;
                btnEliminar.Enabled = true;
            }
            else if (metroTabControl1.SelectedIndex == 1)
            {
                carga_salidas();
            }
        }

        // ================================================================
        // EVENTO: carga_salidas (Merma)
        // ================================================================
        private void carga_salidas()
        {
            if (gridEntradas.SelectedRows.Count == 0)
                return;

            DataGridViewRow row = gridEntradas.SelectedRows[0];
            if (row.DataBoundItem == null)
                return;

            DataRowView drv = (DataRowView)row.DataBoundItem;

            // Cargar datos en campos de merma
            CargarEntradaEnCamposMerma(drv);
        }

        private void habilitarDeshabilitarControles(bool habilitar)
        {
            dtpFechaEntrada.Enabled = habilitar;
            txtLote.Enabled = habilitar;
            txtTrailer.Enabled = habilitar;
            cbProductor.Enabled = habilitar;
            nudEntradaCajones.Enabled = habilitar;
            cmbLogo.Enabled = habilitar;
            cbVariedad.Enabled = habilitar;
            txtPromedioCajon.Enabled = habilitar;
            txtCosto.Enabled = habilitar;
            TxtPesoTaraUnidad.Enabled = habilitar;
            txtPesoPicoLargo.Enabled = habilitar;
            cmbChofer.Enabled = habilitar;
            cmbProcedencia.Enabled = habilitar;
            cbTamanio.Enabled = habilitar;
            nudApuro.Enabled = habilitar;
            cbUbicacion.Enabled = habilitar;
            cbSugerencia.Enabled = habilitar;
            txtObservaciones.Enabled = habilitar;
            btnGuardar.Enabled = habilitar;
            btnCancelar.Enabled = habilitar;
        }

        private void MateriaPrimaEntradaForm_Shown(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BringToFront();
            // ✅ Dar tiempo a que el layout se estabilice antes de ajustar el splitter
            this.BeginInvoke(new Action(() =>
            {
                AjustarSplitInicial();
            }));
        }
        private void AjustarSplitInicial()
        {
            if (splitContainerPrincipal == null || splitContainerPrincipal.Height <= 0)
                return;

            // ✅ 1) Si el usuario ya guardó una preferencia, respetarla
            if (Properties.Settings.Default.SplitterDistancia > 0)
            {
                int distancia = Properties.Settings.Default.SplitterDistancia;
                int maximo = splitContainerPrincipal.Height - splitContainerPrincipal.Panel2MinSize - splitContainerPrincipal.SplitterWidth;

                // Validar que la distancia guardada siga siendo válida para esta pantalla
                if (distancia >= splitContainerPrincipal.Panel1MinSize && distancia <= maximo)
                {
                    splitContainerPrincipal.SplitterDistance = distancia;
                    return;
                }
            }

            // ✅ 2) Si no hay preferencia válida, calcular según resolución
            int altoPantalla = Screen.FromControl(this).WorkingArea.Height;
            int altoTotal = splitContainerPrincipal.Height;

            double porcentaje;
            if (altoPantalla <= 768)
                porcentaje = 0.45;   // Pantallas pequeñas: más espacio al grid
            else if (altoPantalla <= 900)
                porcentaje = 0.42;
            else
                porcentaje = 0.40;   // Pantallas grandes

            splitContainerPrincipal.SplitterDistance = (int)(altoTotal * porcentaje);
        }
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            isEditMode = false;
            habilitarDeshabilitarControles(true);
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            tab_grids.SelectedIndex = 0; // Cambiar a la pestaña de Entradas
            txtLote.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarEntrada();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (gridEntradas.SelectedRows.Count > 0)
            {
                isEditMode = true;
                habilitarDeshabilitarControles(true);
                btnEditar.Enabled = false;
                btnEliminar.Enabled = false;
            }
            else
            {
                MetroMessageBox.Show(this, "Seleccione una entrada para editar.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarEntrada();
            LimpiarCampos();
            habilitarDeshabilitarControles(false);
            btnEliminar.Enabled = false;
            btnEditar.Enabled = true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            habilitarDeshabilitarControles(false);
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        // ================================================================
        // VALIDACIONES DE TECLADO
        // ================================================================

        private void TxtPesoTaraUnidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && (sender as MetroTextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtPromedioCajon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && (sender as MetroTextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtCosto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && (sender as MetroTextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtPesoPicoLargo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && (sender as MetroTextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        // ================================================================
        // CELL FORMATTING - ENTRADAS (Tiempo Anaquel)
        // ================================================================
        private void gridEntradas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // ✅ SOLO APLICAR A LA COLUMNA "tiempo_anaquel"
            if (e.ColumnIndex >= 0 && e.RowIndex >= 0 &&
                gridEntradas.Columns[e.ColumnIndex].Name == "tiempo_anaquel")
            {
                if (e.Value != null && e.Value != DBNull.Value)
                {
                    string tiempoStr = e.Value.ToString();

                    // Extraer el número del string "X días"
                    string numeroStr = System.Text.RegularExpressions.Regex.Match(tiempoStr, @"\d+").Value;

                    if (!string.IsNullOrEmpty(numeroStr) && int.TryParse(numeroStr, out int dias))
                    {
                        // ✅ COLORES SOLO PARA ESTA CELDA
                        if (dias <= 20)
                        {
                            e.CellStyle.BackColor = Color.FromArgb(200, 255, 200);
                            e.CellStyle.ForeColor = Color.DarkGreen;
                            e.CellStyle.Font = new Font(gridEntradas.Font, FontStyle.Bold);
                        }
                        else if (dias <= 30)
                        {
                            e.CellStyle.BackColor = Color.FromArgb(255, 255, 200);
                            e.CellStyle.ForeColor = Color.FromArgb(184, 134, 11);
                            e.CellStyle.Font = new Font(gridEntradas.Font, FontStyle.Bold);
                        }
                        else
                        {
                            e.CellStyle.BackColor = Color.FromArgb(255, 200, 200);
                            e.CellStyle.ForeColor = Color.DarkRed;
                            e.CellStyle.Font = new Font(gridEntradas.Font, FontStyle.Bold);
                        }

                        // ✅ ALINEACIÓN CENTRADA
                        e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }
            }
        }

        private void gridEntradas_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.RowIndex < 0) return;

            // Solo para la columna "tiempo_anaquel"
            if (gridEntradas.Columns[e.ColumnIndex].Name == "tiempo_anaquel")
            {
                if (e.Value != null && e.Value != DBNull.Value)
                {
                    string tiempoStr = e.Value.ToString();
                    string numeroStr = System.Text.RegularExpressions.Regex.Match(tiempoStr, @"\d+").Value;
                }
            }
        }

        // ================================================================
        // MERMA - EVENTOS
        // ================================================================
        private void btn_new_out_scrap_Click(object sender, EventArgs e)
        {
            if (idEntradaMermaSeleccionada <= 0)
            {
                MetroMessageBox.Show(this, "Seleccione una entrada de materia prima primero.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ Validar que haya cajones disponibles
            if (numericUpDown_merma.Maximum <= 0)
            {
                MetroMessageBox.Show(this, "No hay cajones disponibles para dar de baja.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            numericUpDown_merma.Enabled = true;
            txt_disposicion.Enabled = true;
            btn_save_out_scrap.Enabled = true;
            tab_grids.SelectedIndex = 1; // Cambiar a la pestaña de Salidas de merma
            numericUpDown_merma.Focus();
        }

        private void btn_save_out_scrap_Click(object sender, EventArgs e)
        {
            RegistrarSalidaMerma();
        }

        private void btn_cancel_out_scrap_Click(object sender, EventArgs e)
        {
            cancelar_out_scrap();
        }

        private void cancelar_out_scrap()
        {
            lbl_lote_merma.Text = "Lote:";
            lbl_peso_PL.Text = "Peso Picolargo:";
            numericUpDown_merma.Value = 0;
            txt_disposicion.Text = string.Empty;

            //deshabilitar controles de merma
            numericUpDown_merma.Enabled = false;
            txt_disposicion.Enabled = false;
            btn_save_out_scrap.Enabled = false;
            gridEntradas.ClearSelection();
        }

        // ================================================================
        // CARGA DE SALIDAS DE MERMA (para el grid de consulta)
        // ================================================================
        private void CargarSalidasMerma(DateTime? fechaDesde = null, DateTime? fechaHasta = null,
                                        string trailer = null, string lote = null)
        {
            try
            {
                string query = @"
            SELECT 
                id_salida_merma,
                TO_CHAR(fecha_salida, 'DD/MM/YYYY') AS fecha_salida,
                lote,
                trailer,
                productor,
                variedad,
                cantidad_cajones,
                peso_picolargo,
                disposicion,
                total_cajones_entrada,
                total_merma_acumulada,
                cajones_restantes,
                TO_CHAR(fecha_registro, 'DD/MM/YYYY HH24:MI') AS fecha_registro
            FROM v_salidas_merma
            WHERE 1=1";

                if (fechaDesde.HasValue)
                    query += $" AND fecha_salida >= '{fechaDesde.Value:yyyy-MM-dd}'";

                if (fechaHasta.HasValue)
                    query += $" AND fecha_salida <= '{fechaHasta.Value:yyyy-MM-dd}'";

                if (!string.IsNullOrEmpty(trailer))
                    query += $" AND trailer ILIKE '%{trailer.Replace("'", "''")}%'";

                if (!string.IsNullOrEmpty(lote))
                    query += $" AND lote ILIKE '%{lote.Replace("'", "''")}%'";

                query += " ORDER BY fecha_salida DESC, id_salida_merma DESC";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);
                dtSalidasMermaOriginal = dt;   // ✅ GUARDAR COPIA ORIGINAL DEL DATATABLE

                // ✅ Configurar columnas primero
                ConfigurarColumnasGridSalidasMerma();

                if (dt != null && dt.Rows.Count > 0)
                {
                    gridSalidasMerma.DataSource = dt;
                    gridSalidasMerma.Refresh();
                }
                else
                {
                    gridSalidasMerma.DataSource = null;

                    DataTable emptyDt = new DataTable();
                    emptyDt.Columns.Add("fecha_salida", typeof(string));
                    emptyDt.Columns.Add("lote", typeof(string));
                    emptyDt.Columns.Add("trailer", typeof(string));
                    emptyDt.Columns.Add("productor", typeof(string));
                    emptyDt.Columns.Add("variedad", typeof(string));
                    emptyDt.Columns.Add("cantidad_cajones", typeof(string));
                    emptyDt.Columns.Add("peso_picolargo", typeof(string));
                    emptyDt.Columns.Add("disposicion", typeof(string));
                    emptyDt.Columns.Add("total_cajones_entrada", typeof(string));
                    emptyDt.Columns.Add("total_merma_acumulada", typeof(string));
                    emptyDt.Columns.Add("cajones_restantes", typeof(string));
                    emptyDt.Columns.Add("fecha_registro", typeof(string));

                    DataRow row = emptyDt.NewRow();
                    row["fecha_salida"] = "No hay registros de merma";
                    emptyDt.Rows.Add(row);

                    gridSalidasMerma.DataSource = emptyDt;
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar salidas de merma: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // CONFIGURAR COLUMNAS DEL GRID DE SALIDAS MERMA
        // ================================================================
        private void ConfigurarColumnasGridSalidasMerma()
        {
            try
            {
                gridSalidasMerma.AutoGenerateColumns = false;
                gridSalidasMerma.Columns.Clear();

                DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
                colId.Name = "id_salida_merma";
                colId.HeaderText = "ID";
                colId.DataPropertyName = "id_salida_merma";
                colId.Visible = false;
                gridSalidasMerma.Columns.Add(colId);

                var columns = new (string name, string header, int width, string property, bool numeric)[]
                {
                    ("fecha_salida", "Fecha Salida", 100, "fecha_salida", false),
                    ("lote", "Lote", 100, "lote", false),
                    ("trailer", "Tráiler", 80, "trailer", false),
                    ("productor", "Productor", 150, "productor", false),
                    ("variedad", "Variedad", 100, "variedad", false),
                    ("cantidad_cajones", "Cajones Merma", 100, "cantidad_cajones", true),
                    ("peso_picolargo", "Peso P.L.", 100, "peso_picolargo", true),
                    ("disposicion", "Disposición", 150, "disposicion", false),
                    ("total_cajones_entrada", "Total Entrada", 100, "total_cajones_entrada", true),
                    ("total_merma_acumulada", "Merma Acum.", 100, "total_merma_acumulada", true),
                    ("cajones_restantes", "Restantes", 100, "cajones_restantes", true),
                    ("fecha_registro", "Fecha Registro", 150, "fecha_registro", false)
                };

                foreach (var col in columns)
                {
                    DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                    column.Name = col.name;
                    column.HeaderText = col.header;
                    column.DataPropertyName = col.property;
                    column.Width = col.width;
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    if (col.numeric)
                    {
                        column.DefaultCellStyle.Format = "N0";
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    gridSalidasMerma.Columns.Add(column);
                }

                gridSalidasMerma.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                gridSalidasMerma.ColumnHeadersHeight = 40;
                gridSalidasMerma.RowHeadersVisible = false;
                gridSalidasMerma.AllowUserToAddRows = false;
                gridSalidasMerma.AllowUserToDeleteRows = false;
                gridSalidasMerma.ReadOnly = true;
                gridSalidasMerma.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configurando columnas: {ex.Message}");
            }
        }

        // ================================================================
        // REGISTRAR SALIDA DE MERMA
        // ================================================================
        private void RegistrarSalidaMerma()
        {
            try
            {
                if (idEntradaMermaSeleccionada <= 0)
                {
                    MetroMessageBox.Show(this, "Seleccione una entrada de materia prima primero.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int cantidadMerma = (int)numericUpDown_merma.Value;
                if (cantidadMerma <= 0)
                {
                    MetroMessageBox.Show(this, "Ingrese una cantidad válida de cajones para merma.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numericUpDown_merma.Focus();
                    return;
                }

                string disposicion = txt_disposicion.Text.Trim();
                if (string.IsNullOrEmpty(disposicion))
                {
                    MetroMessageBox.Show(this, "Ingrese la disposición de la merma.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt_disposicion.Focus();
                    return;
                }

                // ✅ OBTENER DATOS DE LA ENTRADA PARA TRAZABILIDAD
                string queryDatosEntrada = @"
            SELECT semaforo, costo, fecha_entrada
            FROM materia_prima_entrada
            WHERE id_entrada = @id_entrada";

                NpgsqlParameter[] datosParams = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@id_entrada", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEntradaMermaSeleccionada }
                };

                DataTable dtDatos = dbHelper.ExecuteSelectQuery(queryDatosEntrada, datosParams);
                string semaforoEntrada = "N/A";
                decimal costoEntrada = 0;
                DateTime fechaEntrada = DateTime.Now;

                if (dtDatos != null && dtDatos.Rows.Count > 0)
                {
                    semaforoEntrada = dtDatos.Rows[0]["semaforo"] != DBNull.Value ? dtDatos.Rows[0]["semaforo"].ToString() : "N/A";
                    costoEntrada = dtDatos.Rows[0]["costo"] != DBNull.Value ? Convert.ToDecimal(dtDatos.Rows[0]["costo"]) : 0;
                    fechaEntrada = Convert.ToDateTime(dtDatos.Rows[0]["fecha_entrada"]);
                }

                // ✅ Calcular tiempo en planta
                int tiempoPlanta = (DateTime.Now.Date - fechaEntrada.Date).Days;

                // ✅ Validar saldo disponible usando la función de BD
                string queryValidate = "SELECT public.validar_saldo_merma(@p_id_entrada, @p_cantidad_salida)";
                NpgsqlParameter[] validateParams = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@p_id_entrada", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEntradaMermaSeleccionada },
            new NpgsqlParameter("@p_cantidad_salida", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadMerma }
                };

                bool saldoValido = Convert.ToBoolean(dbHelper.ExecuteScalar(queryValidate, validateParams));

                if (!saldoValido)
                {
                    string querySaldo = @"
                SELECT 
                    entrada_cajones - COALESCE(
                        (SELECT SUM(cantidad_cajones) 
                         FROM salidas_merma 
                         WHERE id_entrada_materia_prima = @p_id_entrada 
                           AND activo = true), 0
                    ) AS disponibles
                FROM materia_prima_entrada 
                WHERE id_entrada = @p_id_entrada";

                    NpgsqlParameter[] saldoParams = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@p_id_entrada", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEntradaMermaSeleccionada }
                    };

                    int disponibles = Convert.ToInt32(dbHelper.ExecuteScalar(querySaldo, saldoParams));

                    MetroMessageBox.Show(this,
                        $"No hay suficientes cajones disponibles.\n\n" +
                        $"Cajones disponibles: {disponibles:N0}\n" +
                        $"Cajones solicitados para merma: {cantidadMerma:N0}",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ✅ Registrar la salida de merma CON DATOS ADICIONALES
                string queryInsert = @"
            INSERT INTO salidas_merma (
                id_entrada_materia_prima,
                fecha_salida,
                lote,
                trailer,
                peso_picolargo,
                cantidad_cajones,
                disposicion,
                registrado_por,
                semaforo_entrada,
                costo_entrada,
                fecha_entrada_origen,
                tiempo_planta_dias
            ) VALUES (
                @id_entrada,
                @fecha_salida,
                @lote,
                @trailer,
                @peso_picolargo,
                @cantidad,
                @disposicion,
                @registrado_por,
                @semaforo_entrada,
                @costo_entrada,
                @fecha_entrada_origen,
                @tiempo_planta_dias
            )";

                NpgsqlParameter[] insertParams = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@id_entrada", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEntradaMermaSeleccionada },
            new NpgsqlParameter("@fecha_salida", NpgsqlTypes.NpgsqlDbType.Date) { Value = DateTime.Now.Date },
            new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = loteMermaSeleccionado },
            new NpgsqlParameter("@trailer", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(txtTrailer.Text) ? (object)DBNull.Value : txtTrailer.Text.Trim() },
            new NpgsqlParameter("@peso_picolargo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = pesoPicolargoMerma > 0 ? (object)pesoPicolargoMerma : DBNull.Value },
            new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadMerma },
            new NpgsqlParameter("@disposicion", NpgsqlTypes.NpgsqlDbType.Text) { Value = disposicion },
            new NpgsqlParameter("@registrado_por", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
            new NpgsqlParameter("@semaforo_entrada", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = semaforoEntrada },
            new NpgsqlParameter("@costo_entrada", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = costoEntrada > 0 ? (object)costoEntrada : DBNull.Value },
            new NpgsqlParameter("@fecha_entrada_origen", NpgsqlTypes.NpgsqlDbType.Date) { Value = fechaEntrada },
            new NpgsqlParameter("@tiempo_planta_dias", NpgsqlTypes.NpgsqlDbType.Integer) { Value = tiempoPlanta }
                };

                int filasAfectadas = dbHelper.ExecuteNonQuery(queryInsert, insertParams);

                if (filasAfectadas > 0)
                {
                    MetroMessageBox.Show(this, $"✅ Salida de merma registrada correctamente.\n\n" +
                        $"Lote: {loteMermaSeleccionado}\n" +
                        $"Cajones: {cantidadMerma:N0}\n" +
                        $"Disposición: {disposicion}\n" +
                        $"Semáforo origen: {semaforoEntrada}\n" +
                        $"Días en planta: {tiempoPlanta} días",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarEntradas();
                    LimpiarCamposMerma();
                    CargarSalidasMerma();
                    ActualizarGridPrincipal();
                }
                else
                {
                    MetroMessageBox.Show(this, "No se pudo registrar la salida de merma.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al registrar merma: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // CARGAR DATOS DE LA ENTRADA EN CAMPOS DE MERMA
        // ================================================================
        private void CargarEntradaEnCamposMerma(DataRowView drv)
        {
            try
            {
                idEntradaMermaSeleccionada = Convert.ToInt32(drv["id_entrada"]);
                loteMermaSeleccionado = drv["lote"].ToString();
                txtTrailer.Text = drv["trailer"]?.ToString() ?? "";
                pesoPicolargoMerma = drv["peso_pico_largo"] != DBNull.Value ? Convert.ToDecimal(drv["peso_pico_largo"]) : 0;

                // ✅ Capturar datos adicionales para trazabilidad
                string semaforo = drv["semaforo"] != DBNull.Value ? drv["semaforo"].ToString() : "N/A";
                decimal costo = drv["costo"] != DBNull.Value ? Convert.ToDecimal(drv["costo"]) : 0;
                DateTime fechaEntrada = Convert.ToDateTime(drv["fecha_entrada"]);

                // ✅ Almacenar en variables para usar al guardar
                string semaforoEntradaMerma = semaforo;
                decimal costoEntradaMerma = costo;
                DateTime fechaEntradaMerma = fechaEntrada;

                // Actualizar labels con más información
                lbl_lote_merma.Text = $"Lote: {loteMermaSeleccionado}";
                lbl_peso_PL.Text = $"Peso Picolargo: {pesoPicolargoMerma:0.00}";

                // ✅ Mostrar semáforo y costo en tooltip o labels adicionales
                toolTip.SetToolTip(lbl_lote_merma, $"Semáforo: {semaforo} | Costo: ${costo:F2}");

                // Obtener cajones restantes
                string queryRestantes = @"
            SELECT 
                entrada_cajones - COALESCE(
                    (SELECT SUM(cantidad_cajones) 
                     FROM salidas_merma 
                     WHERE id_entrada_materia_prima = @p_id_entrada 
                       AND activo = true), 0
                ) AS restantes
            FROM materia_prima_entrada 
            WHERE id_entrada = @p_id_entrada";

                NpgsqlParameter[] paramsRest = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@p_id_entrada", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEntradaMermaSeleccionada }
                };

                int restantes = Convert.ToInt32(dbHelper.ExecuteScalar(queryRestantes, paramsRest));

                numericUpDown_merma.Maximum = restantes > 0 ? restantes : 0;
                numericUpDown_merma.Value = 0;

                toolTip.SetToolTip(numericUpDown_merma, $"Cajones disponibles: {restantes:N0} | Semáforo: {semaforo}");
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar datos de merma: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // LIMPIAR CAMPOS DE MERMA
        // ================================================================
        private void LimpiarCamposMerma()
        {
            idEntradaMermaSeleccionada = 0;
            loteMermaSeleccionado = "";
            pesoPicolargoMerma = 0;

            lbl_lote_merma.Text = "Lote:";
            lbl_peso_PL.Text = "Peso Picolargo:";
            numericUpDown_merma.Value = 0;
            numericUpDown_merma.Maximum = 0;
            txt_disposicion.Text = "";
            txtTrailer.Text = "";

            numericUpDown_merma.Enabled = false;
            txt_disposicion.Enabled = false;
            btn_save_out_scrap.Enabled = false;
        }

        // ================================================================
        // EXPORTAR SALIDAS MERMA A EXCEL
        // ================================================================
        private void ExportarSalidasMermaAExcel()
        {
            try
            {
                if (gridSalidasMerma.Rows.Count == 0 || gridSalidasMerma.DataSource == null)
                {
                    MetroMessageBox.Show(this, "No hay datos de merma para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Archivos de Excel|*.xlsx";
                    saveFileDialog.Title = "Exportar Salidas de Merma";
                    saveFileDialog.FileName = $"Salidas_Merma_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        using (var package = new OfficeOpenXml.ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Salidas_Merma");

                            // Título
                            worksheet.Cells["A1"].Value = "REPORTE DE SALIDAS DE MERMA";
                            worksheet.Cells["A1:L1"].Merge = true;
                            worksheet.Cells["A1"].Style.Font.Bold = true;
                            worksheet.Cells["A1"].Style.Font.Size = 14;
                            worksheet.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                            // Fecha
                            worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";
                            worksheet.Cells["A2:L2"].Merge = true;
                            worksheet.Cells["A2"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                            // Encabezados
                            string[] headers = { "Fecha Salida", "Lote", "Tráiler", "Productor", "Variedad",
                                                "Cajones Merma", "Peso P.L.", "Disposición", "Total Entrada",
                                                "Merma Acum.", "Restantes", "Fecha Registro" };

                            for (int i = 0; i < headers.Length; i++)
                            {
                                worksheet.Cells[4, i + 1].Value = headers[i];
                                worksheet.Cells[4, i + 1].Style.Font.Bold = true;
                                worksheet.Cells[4, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                worksheet.Cells[4, i + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 174, 219));
                                worksheet.Cells[4, i + 1].Style.Font.Color.SetColor(Color.White);
                                worksheet.Cells[4, i + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            }

                            // Datos
                            int row = 5;
                            DataTable dt = (DataTable)gridSalidasMerma.DataSource;
                            foreach (DataRow dr in dt.Rows)
                            {
                                worksheet.Cells[row, 1].Value = dr["fecha_salida"].ToString();
                                worksheet.Cells[row, 2].Value = dr["lote"].ToString();
                                worksheet.Cells[row, 3].Value = dr["trailer"].ToString();
                                worksheet.Cells[row, 4].Value = dr["productor"].ToString();
                                worksheet.Cells[row, 5].Value = dr["variedad"].ToString();
                                worksheet.Cells[row, 6].Value = dr["cantidad_cajones"] != DBNull.Value ? Convert.ToInt32(dr["cantidad_cajones"]) : 0;
                                worksheet.Cells[row, 7].Value = dr["peso_picolargo"] != DBNull.Value ? Convert.ToDecimal(dr["peso_picolargo"]) : 0;
                                worksheet.Cells[row, 8].Value = dr["disposicion"].ToString();
                                worksheet.Cells[row, 9].Value = dr["total_cajones_entrada"] != DBNull.Value ? Convert.ToInt32(dr["total_cajones_entrada"]) : 0;
                                worksheet.Cells[row, 10].Value = dr["total_merma_acumulada"] != DBNull.Value ? Convert.ToInt32(dr["total_merma_acumulada"]) : 0;
                                worksheet.Cells[row, 11].Value = dr["cajones_restantes"] != DBNull.Value ? Convert.ToInt32(dr["cajones_restantes"]) : 0;
                                worksheet.Cells[row, 12].Value = dr["fecha_registro"].ToString();

                                // Formato números
                                for (int col = 6; col <= 11; col++)
                                {
                                    worksheet.Cells[row, col].Style.Numberformat.Format = "#,##0";
                                    worksheet.Cells[row, col].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                }

                                row++;
                            }

                            worksheet.Cells.AutoFitColumns();
                            package.SaveAs(new FileInfo(saveFileDialog.FileName));
                        }

                        MetroMessageBox.Show(this, "Reporte exportado exitosamente.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridSalidasMerma_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (metroTabControl1.SelectedIndex == 0)
            {
                habilitarDeshabilitarControles(false);
                CargarEntradaEnCampos();
                btnCancelar.Enabled = true;
                btnEditar.Enabled = true;
                btnEliminar.Enabled = true;
            }
            else if (metroTabControl1.SelectedIndex == 1)
            {
                carga_salidas();
            }
        }

        private void btn_ver_out_scrap_Click(object sender, EventArgs e)
        {
            try
            {
                SalidasMermaForm form = new SalidasMermaForm(
                    idUsuarioActual,
                    nombreUsuarioActual,
                    connectionString
                );

                form.ShowDialog();
                CargarEntradas();
                ActualizarGridPrincipal();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al abrir el historial de mermas: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_resumen_MP_Click(object sender, EventArgs e)
        {
            try
            {
                ReporteResumenFormNuevo form = new ReporteResumenFormNuevo(
                    idUsuarioActual,
                    nombreUsuarioActual,
                    connectionString
                );

                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al abrir el reporte resumen: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // 🆕 SECCIÓN: ÓRDENES DE SALIDA - EVENTOS
        // ================================================================

        // ================================================================
        // RADIO BUTTONS - TIPO DE SALIDA
        // ================================================================
        private void radioSalidaProduccion_CheckedChanged(object sender, EventArgs e)
        {
            if (!radioSalidaProduccion.Checked) return;   // ✅ Solo actuar al marcar

            if (!ConfirmarCambioDeModo())
            {
                // El usuario canceló → revertir la selección
                // (volver al radio que estaba antes)
                // Esto se maneja solo si el usuario no puede cancelar;
                // si quieres revertir, necesitas guardar el estado anterior.
                return;
            }
            ResetearControlesOrdenSalida();
            // Mostrar campos de producción
            lblEntregadoA.Visible = true;
            txtEntregadoA.Visible = true;
            lblAreaDestino.Visible = true;
            cmbAreaDestino.Visible = true;
            // Ocultar campos de ventas
            lblVendidoA.Visible = false;
            txtVendidoA.Visible = false;
            lblPesoBrutoOS.Visible = false;
            txtPesoBrutoOS.Visible = false;
            lblPesoTaraUnidadOS.Visible = false;
            nudPesoTaraUnidadOS.Visible = false;
            lbl_logo.Visible = false;
            MultiColumnCbLogoSegundo.Visible = false;
            cbProductorSalida.Visible = false;
            gridDetalleOrden.Visible = true;
            lblEntregadoA.Text = "Entregado a:*";
            ActualizarTotalesOS();

            // ✅ Restaurar cualquier label que se haya modificado
            lblPesoTaraUnidadOS.Text = "Peso tara unidad (kg):";
            nudPesoTaraUnidadOS.DecimalPlaces = 2;
            nudPesoTaraUnidadOS.Minimum = 1;
            nudPesoTaraUnidadOS.Maximum = 9999;
            if (nudPesoTaraUnidadOS.Value == 0)
                nudPesoTaraUnidadOS.Value = 70;
        }

        private void radioSalidaVentas_CheckedChanged(object sender, EventArgs e)
        {
            if (!radioSalidaVentas.Checked) return;

            if (!ConfirmarCambioDeModo())
                return;
            ResetearControlesOrdenSalida();
            lbl_logo.Visible = false;
            MultiColumnCbLogoSegundo.Visible = false;
            lblEntregadoA.Visible = false;
            cbProductorSalida.Visible = false;
            txtEntregadoA.Visible = false;
            lblAreaDestino.Visible = false;
            cmbAreaDestino.Visible = false;
            // Mostrar campos de ventas
            lblVendidoA.Visible = true;
            txtVendidoA.Visible = true;
            lblPesoBrutoOS.Visible = true;
            txtPesoBrutoOS.Visible = true;
            lblPesoTaraUnidadOS.Visible = true;
            nudPesoTaraUnidadOS.Visible = true;
            nudPesoTaraUnidadOS.Value = 70;
            gridDetalleOrden.Visible = true;
            lblPesoTaraUnidadOS.Text = "Peso tara unidad (kg):";
            ActualizarTotalesOS();
        }

        private void AgregarLoteVacios()
        {
            // Validar que haya fila seleccionada
            if (grid_salida_vacios.SelectedRows.Count == 0)
            {
                MetroMessageBox.Show(this,
                    "Seleccione un productor y logo del grid de Salida Vacíos.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = grid_salida_vacios.SelectedRows[0];
            DataRowView drv = (DataRowView)row.DataBoundItem;

            int idProductor = Convert.ToInt32(drv["id_productor"]);
            string productor = drv["productor"].ToString();
            string logo = drv["logo"].ToString();
            int disponible = Convert.ToInt32(drv["cajones_disponibles"]);

            // ✅ VALIDACIÓN CLAVE: no permitir logos Picolargo
            if (logo.ToUpper().Contains("PICOLARGO"))
            {
                MetroMessageBox.Show(this,
                    $"⚠️ No se pueden entregar cajones con logo '{logo}'.\n\n" +
                    "Solo se pueden entregar cajones vacíos que pertenezcan a productores " +
                    "(los cajones Picolargo no se devuelven, se quedan en la empresa).",
                    "Logo no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (disponible <= 0)
            {
                MetroMessageBox.Show(this,
                    $"⚠️ Ya no hay cajones vacíos disponibles para entregar.\n\n" +
                    $"Productor: {productor}\nLogo: {logo}\nDisponible: {disponible}",
                    "Sin inventario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar si ya existe en el detalle (mismo productor + logo)
            if (dtDetalleOrden != null && dtDetalleOrden.Rows.Count > 0)
            {
                foreach (DataRow dr in dtDetalleOrden.Rows)
                {
                    if (dr.Table.Columns.Contains("id_productor") &&
                        dr["id_productor"] != DBNull.Value &&
                        Convert.ToInt32(dr["id_productor"]) == idProductor &&
                        dr["logo"]?.ToString() == logo)
                    {
                        MetroMessageBox.Show(this,
                            $"El productor '{productor}' con logo '{logo}' ya está agregado.\n" +
                            "Edite la cantidad directamente en el grid.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            // Pedir cantidad
            int cantidad = MostrarInputBoxCantidadVacios(disponible, productor, logo);
            if (cantidad <= 0) return;

            // Asegurar columnas del DataTable
            if (dtDetalleOrden == null)
            {
                dtDetalleOrden = new DataTable();
                dtDetalleOrden.Columns.Add("id_entrada", typeof(int));
                dtDetalleOrden.Columns.Add("lote", typeof(string));
                dtDetalleOrden.Columns.Add("logo", typeof(string));
                dtDetalleOrden.Columns.Add("peso_promedio", typeof(decimal));
                dtDetalleOrden.Columns.Add("cantidad_cajones", typeof(int));
                dtDetalleOrden.Columns.Add("semaforo", typeof(string));
                dtDetalleOrden.Columns.Add("costo", typeof(decimal));
                dtDetalleOrden.Columns.Add("fecha_entrada", typeof(DateTime));
                dtDetalleOrden.Columns.Add("tamanio", typeof(string));
            }

            // ✅ Columnas nuevas para el modo vacíos
            if (!dtDetalleOrden.Columns.Contains("id_productor"))
                dtDetalleOrden.Columns.Add("id_productor", typeof(int));
            if (!dtDetalleOrden.Columns.Contains("productor"))
                dtDetalleOrden.Columns.Add("productor", typeof(string));
            if (!dtDetalleOrden.Columns.Contains("es_vacio_industrial"))
                dtDetalleOrden.Columns.Add("es_vacio_industrial", typeof(bool));

            DataRow newRow = dtDetalleOrden.NewRow();
            newRow["id_entrada"] = 0;
            newRow["lote"] = "VACIOS";
            newRow["logo"] = logo;
            newRow["peso_promedio"] = 0;
            newRow["cantidad_cajones"] = cantidad;
            newRow["semaforo"] = "N/A";
            newRow["costo"] = 0;
            newRow["fecha_entrada"] = DateTime.Now;
            newRow["tamanio"] = "N/A";
            newRow["id_productor"] = idProductor;
            newRow["productor"] = productor;
            newRow["es_vacio_industrial"] = true;
            dtDetalleOrden.Rows.Add(newRow);

            gridDetalleOrden.DataSource = dtDetalleOrden;
            if (gridDetalleOrden.Columns.Contains("id_entrada"))
                gridDetalleOrden.Columns["id_entrada"].Visible = false;

            // Autollenar Entregado a
            txtEntregadoA.Text = productor;

            ActualizarTotalesOS();
            ActualizarVisibilidadBotonesOS();
            RecalcularSaldosEnVivo();
        }

        private int MostrarInputBoxCantidadVacios(int maximo, string productor, string logo)
        {
            if (maximo <= 0)
            {
                MetroMessageBox.Show(this,
                    $"⚠️ Ya no hay cajones vacíos disponibles para {productor} / {logo}.",
                    "Sin saldo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 0;
            }
            using (var form = new MetroFramework.Forms.MetroForm())
            {
                form.Text = "Cantidad de Cajones Vacíos a Entregar";
                form.Size = new Size(460, 260);
                form.StartPosition = FormStartPosition.CenterParent;
                form.MaximizeBox = false;
                form.MinimizeBox = false;
                form.BorderStyle = MetroFramework.Forms.MetroFormBorderStyle.FixedSingle;
                form.Style = MetroFramework.MetroColorStyle.Orange;
                form.Padding = new Padding(20);

                var panel = new Panel();
                panel.Dock = DockStyle.Fill;
                panel.Padding = new Padding(10);
                form.Controls.Add(panel);

                var lblProductor = new MetroFramework.Controls.MetroLabel();
                lblProductor.Text = $"👤 Productor: {productor}";
                lblProductor.Location = new Point(0, 0);
                lblProductor.Size = new Size(400, 25);
                lblProductor.FontSize = MetroFramework.MetroLabelSize.Medium;
                lblProductor.FontWeight = MetroFramework.MetroLabelWeight.Bold;
                panel.Controls.Add(lblProductor);

                var lblLogo = new MetroFramework.Controls.MetroLabel();
                lblLogo.Text = $"🏷️ Logo: {logo}";
                lblLogo.Location = new Point(0, 30);
                lblLogo.Size = new Size(400, 22);
                lblLogo.FontSize = MetroFramework.MetroLabelSize.Small;
                panel.Controls.Add(lblLogo);

                var lblDisponible = new MetroFramework.Controls.MetroLabel();
                lblDisponible.Text = $"📦 Disponibles: {maximo:N0} cajones";
                lblDisponible.Location = new Point(0, 55);
                lblDisponible.Size = new Size(400, 22);
                lblDisponible.FontSize = MetroFramework.MetroLabelSize.Small;
                lblDisponible.ForeColor = Color.DarkGreen;
                panel.Controls.Add(lblDisponible);

                var lblCantidad = new MetroFramework.Controls.MetroLabel();
                lblCantidad.Text = $"Cantidad a entregar (Máximo: {maximo:N0}):";
                lblCantidad.Location = new Point(0, 90);
                lblCantidad.Size = new Size(400, 25);
                lblCantidad.FontSize = MetroFramework.MetroLabelSize.Medium;
                panel.Controls.Add(lblCantidad);

                var nudCantidad = new System.Windows.Forms.NumericUpDown();
                nudCantidad.Location = new Point(0, 120);
                nudCantidad.Size = new Size(120, 22);
                nudCantidad.Minimum = 1;
                nudCantidad.Maximum = maximo;
                nudCantidad.Value = 1;
                nudCantidad.ThousandsSeparator = true;
                nudCantidad.BackColor = Color.White;
                nudCantidad.Font = new Font("Segoe UI", 10F);
                panel.Controls.Add(nudCantidad);

                var panelBotones = new Panel();
                panelBotones.Location = new Point(0, 160);
                panelBotones.Size = new Size(400, 50);
                panelBotones.Dock = DockStyle.Bottom;
                panel.Controls.Add(panelBotones);

                var btnOk = new MetroFramework.Controls.MetroButton();
                btnOk.Text = "Aceptar";
                btnOk.Location = new Point(180, 5);
                btnOk.Size = new Size(90, 35);
                btnOk.DialogResult = DialogResult.OK;
                btnOk.Style = MetroFramework.MetroColorStyle.Orange;
                panelBotones.Controls.Add(btnOk);

                var btnCancel = new MetroFramework.Controls.MetroButton();
                btnCancel.Text = "Cancelar";
                btnCancel.Location = new Point(280, 5);
                btnCancel.Size = new Size(90, 35);
                btnCancel.DialogResult = DialogResult.Cancel;
                btnCancel.Style = MetroFramework.MetroColorStyle.Orange;
                panelBotones.Controls.Add(btnCancel);

                form.AcceptButton = btnOk;
                form.CancelButton = btnCancel;

                return form.ShowDialog() == DialogResult.OK ? (int)nudCantidad.Value : 0;
            }
        }

        // ================================================================
        // AGREGAR LOTE A LA ORDEN
        // ================================================================
        private void btnAgregarLoteOS_Click(object sender, EventArgs e)
        {
            try
            {
                // ✅ Si estamos en modo SALIDA VACÍOS, hacemos otra lógica
                if (radioSalidaVaciosAjenos.Checked)
                {
                    AgregarLoteVacios();
                    gridDetalleOrden.Columns[1].Visible = false;
                    gridDetalleOrden.Columns[3].Visible = false;
                    gridDetalleOrden.Columns[5].Visible = false;
                    gridDetalleOrden.Columns[6].Visible = false;
                    gridDetalleOrden.Columns[7].Visible = false;
                    gridDetalleOrden.Columns[8].Visible = false;
                    return;
                }
                else
                {
                    gridDetalleOrden.Columns[1].Visible = true;
                    gridDetalleOrden.Columns[3].Visible = true;
                    gridDetalleOrden.Columns[5].Visible = true;
                    gridDetalleOrden.Columns[6].Visible = true;
                    gridDetalleOrden.Columns[7].Visible = true;
                    gridDetalleOrden.Columns[8].Visible = true;
                }

                if (gridOrdenesSalida.SelectedRows.Count == 0)
                {
                    MetroMessageBox.Show(this, "Seleccione un lote de la lista de disponibles.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataGridViewRow row = gridOrdenesSalida.SelectedRows[0];

                // ✅ OBTENER EL ID DE LA FILA SELECCIONADA
                if (row.Cells["id_entrada"] == null || row.Cells["id_entrada"].Value == null)
                {
                    MetroMessageBox.Show(this, "Error al obtener el ID del lote seleccionado.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int idEntrada = Convert.ToInt32(row.Cells["id_entrada"].Value);

                // ✅ VALIDAR QUE EL DATATABLE EXISTA Y TENGA DATOS
                if (dtEntradasDisponiblesOS == null || dtEntradasDisponiblesOS.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this, "No hay datos de entradas disponibles.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ✅ BUSCAR LA FILA EN EL DATATABLE POR ID
                DataRow[] foundRows = dtEntradasDisponiblesOS.Select($"id_entrada = {idEntrada}");
                if (foundRows.Length == 0)
                {
                    MetroMessageBox.Show(this, $"No se encontraron datos para el lote ID: {idEntrada}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataRow drData = foundRows[0];

                // ✅ OBTENER TODOS LOS DATOS DESDE EL DATATABLE
                string lote = drData["lote"]?.ToString() ?? "N/A";
                string logo = drData["logo"] != DBNull.Value ? drData["logo"].ToString() : "";
                decimal pesoPromedio = drData["peso_promedio"] != DBNull.Value ? Convert.ToDecimal(drData["peso_promedio"]) : 0;
                int saldoDisponible = drData["saldo_disponible"] != DBNull.Value ? Convert.ToInt32(drData["saldo_disponible"]) : 0;

                // ✅ OBTENER TAMAÑO
                string tamanio = "N/A";
                if (drData.Table.Columns.Contains("tamanio") && drData["tamanio"] != DBNull.Value)
                {
                    tamanio = drData["tamanio"].ToString();
                }

                string semaforo = "N/A";
                if (drData.Table.Columns.Contains("semaforo") && drData["semaforo"] != DBNull.Value)
                {
                    semaforo = drData["semaforo"].ToString();
                }

                decimal costo = 0;
                if (drData.Table.Columns.Contains("costo") && drData["costo"] != DBNull.Value)
                {
                    costo = Convert.ToDecimal(drData["costo"]);
                }

                DateTime fechaEntrada = DateTime.Now;
                if (drData.Table.Columns.Contains("fecha_entrada_origen") && drData["fecha_entrada_origen"] != DBNull.Value)
                {
                    fechaEntrada = Convert.ToDateTime(drData["fecha_entrada_origen"]);
                }
                else if (drData.Table.Columns.Contains("fecha_entrada") && drData["fecha_entrada"] != DBNull.Value)
                {
                    fechaEntrada = Convert.ToDateTime(drData["fecha_entrada"]);
                }

                // Verificar si ya está en el detalle
                if (dtDetalleOrden != null && dtDetalleOrden.Rows.Count > 0)
                {
                    foreach (DataRow dr in dtDetalleOrden.Rows)
                    {
                        if (Convert.ToInt32(dr["id_entrada"]) == idEntrada)
                        {
                            MetroMessageBox.Show(this,
                                $"El lote {lote} ya está agregado. Edite la cantidad directamente en el grid.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                int cantidad = MostrarInputBoxCantidadOS(saldoDisponible, lote, semaforo, costo, fechaEntrada);
                if (cantidad <= 0) return;

                // ✅ VERIFICAR QUE dtDetalleOrden TENGA LAS COLUMNAS NECESARIAS
                if (dtDetalleOrden == null)
                {
                    dtDetalleOrden = new DataTable();
                    dtDetalleOrden.Columns.Add("id_entrada", typeof(int));
                    dtDetalleOrden.Columns.Add("lote", typeof(string));
                    dtDetalleOrden.Columns.Add("logo", typeof(string));
                    dtDetalleOrden.Columns.Add("peso_promedio", typeof(decimal));
                    dtDetalleOrden.Columns.Add("cantidad_cajones", typeof(int));
                    dtDetalleOrden.Columns.Add("semaforo", typeof(string));
                    dtDetalleOrden.Columns.Add("costo", typeof(decimal));
                    dtDetalleOrden.Columns.Add("fecha_entrada", typeof(DateTime));
                    dtDetalleOrden.Columns.Add("tamanio", typeof(string));  // ✅ NUEVA COLUMNA
                }

                // ✅ VERIFICAR QUE LAS COLUMNAS EXISTAN ANTES DE ASIGNAR
                if (!dtDetalleOrden.Columns.Contains("semaforo"))
                {
                    dtDetalleOrden.Columns.Add("semaforo", typeof(string));
                }
                if (!dtDetalleOrden.Columns.Contains("costo"))
                {
                    dtDetalleOrden.Columns.Add("costo", typeof(decimal));
                }
                if (!dtDetalleOrden.Columns.Contains("fecha_entrada"))
                {
                    dtDetalleOrden.Columns.Add("fecha_entrada", typeof(DateTime));
                }
                if (!dtDetalleOrden.Columns.Contains("tamanio"))  // ✅ NUEVA COLUMNA
                {
                    dtDetalleOrden.Columns.Add("tamanio", typeof(string));
                }

                DataRow newRow = dtDetalleOrden.NewRow();
                newRow["id_entrada"] = idEntrada;
                newRow["lote"] = lote;
                newRow["logo"] = logo;
                newRow["peso_promedio"] = pesoPromedio;
                newRow["cantidad_cajones"] = cantidad;
                newRow["semaforo"] = semaforo;
                newRow["costo"] = costo;
                newRow["fecha_entrada"] = fechaEntrada;
                newRow["tamanio"] = tamanio;  // ✅ NUEVA LÍNEA
                dtDetalleOrden.Rows.Add(newRow);

                gridDetalleOrden.DataSource = dtDetalleOrden;
                gridDetalleOrden.Columns[0].Visible = false;
                ActualizarTotalesOS();
                ActualizarVisibilidadBotonesOS();

                //CargarEntradasDisponiblesOS();
                RecalcularSaldosEnVivo();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al agregar lote: {ex.Message}\n\n{ex.StackTrace}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // DIÁLOGO PARA INGRESAR CANTIDAD DE CAJONES
        // ================================================================
        private int MostrarInputBoxCantidadOS(int maximo, string lote, string semaforo, decimal costo, DateTime fechaEntrada)
        {
            if (maximo <= 0)
            {
                MetroMessageBox.Show(this,
                    $"⚠️ El lote {lote} ya no tiene cajones disponibles para asignar.",
                    "Sin saldo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 0;
            }
            using (var form = new MetroFramework.Forms.MetroForm())
            {
                form.Text = "Cantidad de Cajones";
                form.Size = new Size(420, 380);
                form.StartPosition = FormStartPosition.CenterParent;
                form.MaximizeBox = false;
                form.MinimizeBox = false;
                form.BorderStyle = MetroFramework.Forms.MetroFormBorderStyle.FixedSingle;
                form.Style = MetroFramework.MetroColorStyle.Orange;
                form.Padding = new Padding(20);

                var panel = new Panel();
                panel.Dock = DockStyle.Fill;
                panel.Padding = new Padding(10);
                form.Controls.Add(panel);

                // Información del lote
                var lblInfo = new MetroFramework.Controls.MetroLabel();
                lblInfo.Text = $"📦 Lote: {lote}";
                lblInfo.Location = new Point(0, 0);
                lblInfo.Size = new Size(360, 25);
                lblInfo.FontSize = MetroFramework.MetroLabelSize.Medium;
                lblInfo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
                panel.Controls.Add(lblInfo);

                // Semáforo
                var lblSemaforo = new MetroFramework.Controls.MetroLabel();
                lblSemaforo.Text = $"Semáforo: {semaforo}";
                lblSemaforo.Location = new Point(0, 30);
                lblSemaforo.Size = new Size(360, 22);
                lblSemaforo.FontSize = MetroFramework.MetroLabelSize.Small;

                switch (semaforo)
                {
                    case "ROJO":
                        lblSemaforo.ForeColor = Color.Red;
                        break;
                    case "NARANJA":
                        lblSemaforo.ForeColor = Color.Orange;
                        break;
                    case "AMARILLO":
                        lblSemaforo.ForeColor = Color.Goldenrod;
                        break;
                    case "VERDE":
                        lblSemaforo.ForeColor = Color.Green;
                        break;
                    default:
                        lblSemaforo.ForeColor = Color.Blue;
                        break;
                }
                panel.Controls.Add(lblSemaforo);

                // Costo
                var lblCosto = new MetroFramework.Controls.MetroLabel();
                lblCosto.Text = $"Costo: ${costo:F2}";
                lblCosto.Location = new Point(0, 55);
                lblCosto.Size = new Size(360, 22);
                lblCosto.FontSize = MetroFramework.MetroLabelSize.Small;
                lblCosto.ForeColor = Color.DarkGreen;
                panel.Controls.Add(lblCosto);

                // Fecha entrada
                var lblFecha = new MetroFramework.Controls.MetroLabel();
                lblFecha.Text = $"Fecha Entrada: {fechaEntrada:dd/MM/yyyy}";
                lblFecha.Location = new Point(0, 80);
                lblFecha.Size = new Size(360, 22);
                lblFecha.FontSize = MetroFramework.MetroLabelSize.Small;
                panel.Controls.Add(lblFecha);

                // Separador
                var separator = new Label();
                separator.Text = "────────────────────────────────────";
                separator.Location = new Point(0, 105);
                separator.Size = new Size(360, 20);
                separator.TextAlign = ContentAlignment.MiddleCenter;
                separator.ForeColor = Color.Gray;
                panel.Controls.Add(separator);

                // Cantidad
                var label = new MetroFramework.Controls.MetroLabel();
                label.Text = $"Cantidad de cajones (Máximo: {maximo:N0}):";
                label.Location = new Point(0, 130);
                label.Size = new Size(360, 25);
                label.FontSize = MetroFramework.MetroLabelSize.Medium;
                panel.Controls.Add(label);

                var nudCantidad = new System.Windows.Forms.NumericUpDown();
                nudCantidad.Location = new Point(0, 158);
                nudCantidad.Size = new Size(120, 22);
                nudCantidad.Minimum = 1;
                nudCantidad.Maximum = maximo;
                nudCantidad.Value = 1;
                nudCantidad.ThousandsSeparator = true;
                nudCantidad.BackColor = System.Drawing.Color.White;
                nudCantidad.Font = new Font("Segoe UI", 10F);
                panel.Controls.Add(nudCantidad);

                var lblInfo2 = new MetroFramework.Controls.MetroLabel();
                lblInfo2.Text = $"Disponibles: {maximo:N0} cajones";
                lblInfo2.Location = new Point(135, 158);
                lblInfo2.Size = new Size(160, 22);
                lblInfo2.FontSize = MetroFramework.MetroLabelSize.Small;
                lblInfo2.ForeColor = System.Drawing.Color.Gray;
                panel.Controls.Add(lblInfo2);

                var panelBotones = new Panel();
                panelBotones.Location = new Point(0, 195);
                panelBotones.Size = new Size(360, 50);
                panelBotones.Dock = DockStyle.Bottom;
                panel.Controls.Add(panelBotones);

                var btnOk = new MetroFramework.Controls.MetroButton();
                btnOk.Text = "Aceptar";
                btnOk.Location = new Point(140, 5);
                btnOk.Size = new Size(90, 35);
                btnOk.DialogResult = DialogResult.OK;
                btnOk.Style = MetroFramework.MetroColorStyle.Orange;
                panelBotones.Controls.Add(btnOk);

                var btnCancel = new MetroFramework.Controls.MetroButton();
                btnCancel.Text = "Cancelar";
                btnCancel.Location = new Point(240, 5);
                btnCancel.Size = new Size(90, 35);
                btnCancel.DialogResult = DialogResult.Cancel;
                btnCancel.Style = MetroFramework.MetroColorStyle.Orange;
                panelBotones.Controls.Add(btnCancel);

                form.AcceptButton = btnOk;
                form.CancelButton = btnCancel;

                var result = form.ShowDialog();

                if (result == DialogResult.OK)
                {
                    return (int)nudCantidad.Value;
                }
                return 0;
            }
        }

        // ================================================================
        // ELIMINAR LOTE DEL DETALLE
        // ================================================================
        private void btnEliminarLoteOS_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridDetalleOrden.SelectedRows.Count == 0)
                {
                    MetroMessageBox.Show(this, "Seleccione un lote del detalle para eliminar.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dtDetalleOrden == null || dtDetalleOrden.Rows.Count == 0)
                {
                    return;
                }

                DialogResult confirm = MetroMessageBox.Show(this,
                    "¿Está seguro de que desea eliminar este lote del detalle?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                int rowIndex = gridDetalleOrden.SelectedRows[0].Index;
                if (rowIndex < dtDetalleOrden.Rows.Count)
                {
                    dtDetalleOrden.Rows.RemoveAt(rowIndex);
                    gridDetalleOrden.DataSource = dtDetalleOrden;
                    ActualizarTotalesOS();
                    ActualizarVisibilidadBotonesOS();
                    //CargarEntradasDisponiblesOS();
                }
                RecalcularSaldosEnVivo();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar lote: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // ACTUALIZAR TOTALES DE LA ORDEN
        // ================================================================

        private void ActualizarTotalesOS()
        {
            try
            {
                int totalCajones = 0;
                decimal pesoTotalAcumulado = 0;

                if (dtDetalleOrden != null)
                {
                    foreach (DataRow dr in dtDetalleOrden.Rows)
                    {
                        int cantidad = Convert.ToInt32(dr["cantidad_cajones"]);
                        totalCajones += cantidad;

                        // ✅ Calcular peso del lote (cantidad × peso_promedio) y acumular
                        if (dr["peso_promedio"] != DBNull.Value)
                        {
                            decimal pesoPromedio = Convert.ToDecimal(dr["peso_promedio"]);
                            pesoTotalAcumulado += pesoPromedio * cantidad;
                        }
                    }
                }

                lblTotalCajonesOS.Text = $"Total: {totalCajones:N0} cajones";

                if (radioSalidaProduccion.Checked)
                {
                    // ✅ PARA PRODUCCIÓN: Mostrar el peso total calculado (suma de cantidad × peso_promedio)
                    lblTotalPesoOS.Text = $"Peso Total: {pesoTotalAcumulado:N2} kg";
                    lblTotalPesoOS.Visible = true;

                    // Ocultar labels de ventas
                    lblPesoNetoOS.Visible = false;
                    lblPesoTaraTotalOS.Visible = false;
                }
                else if (radioSalidaVentas.Checked && totalCajones > 0)
                {
                    // ✅ PARA VENTAS: Peso Neto = Peso Bruto - Tara Total
                    decimal pesoTaraUnidad = nudPesoTaraUnidadOS.Value;
                    decimal pesoTaraTotal = pesoTaraUnidad * totalCajones;

                    lblPesoTaraTotalOS.Text = $"Tara Total: {pesoTaraTotal:N2} kg";
                    lblPesoTaraTotalOS.Visible = true;

                    // Mostrar también el peso total estimado (cantidad × peso_promedio)
                    lblTotalPesoOS.Text = $"Peso Estimado: {pesoTotalAcumulado:N2} kg";
                    lblTotalPesoOS.Visible = true;

                    if (!string.IsNullOrEmpty(txtPesoBrutoOS.Text) && decimal.TryParse(txtPesoBrutoOS.Text, out decimal pesoBruto))
                    {
                        decimal pesoNeto = pesoBruto - pesoTaraTotal;
                        lblPesoNetoOS.Text = $"Peso Neto: {pesoNeto:N2} kg";
                        lblPesoNetoOS.Visible = true;
                    }
                    else
                    {
                        lblPesoNetoOS.Text = "Peso Neto: 0.00 kg";
                        lblPesoNetoOS.Visible = true;
                    }
                }
                else
                {
                    // Si no hay cajones, ocultar labels
                    lblPesoNetoOS.Visible = false;
                    lblPesoTaraTotalOS.Visible = false;
                    lblTotalPesoOS.Visible = false;
                }
            }
            catch { }
        }

        private void txtPesoBrutoOS_TextChanged(object sender, EventArgs e)
        {
            ActualizarTotalesOS();
        }

        private void nudPesoTaraUnidadOS_ValueChanged(object sender, EventArgs e)
        {
            ActualizarTotalesOS();
        }

        private void txtFolioOS_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // ================================================================
        // GUARDAR ORDEN DE SALIDA
        // ================================================================
        private void btnGuardarOS_Click(object sender, EventArgs e)
        {
            GuardarOrdenSalida();

        }
        // ================================================================
        // GUARDAR SALIDA DE CAJONES VACÍOS PICOLARGO (PRÉSTAMO A PRODUCTOR)
        // ================================================================
        private void GuardarSalidaVaciosPicolargo()
        {
            try
            {
                // ================================================================
                // VALIDACIONES (sin cambios, las dejo resumidas)
                // ================================================================
                if (string.IsNullOrWhiteSpace(txtFolioOS.Text))
                {
                    MetroMessageBox.Show(this, "El folio es obligatorio.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtFolioOS.Text.Trim(), out _))
                {
                    MetroMessageBox.Show(this, "El folio debe ser un número válido.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cbProductorSalida.SelectedIndex < 0)
                {
                    MetroMessageBox.Show(this, "Seleccione el productor.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string logoSeleccionado = MultiColumnCbLogoSegundo.Text?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(logoSeleccionado) ||
                    !logoSeleccionado.ToUpper().Contains("PICOLARGO"))
                {
                    MetroMessageBox.Show(this, "Seleccione un logo válido de Picolargo.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int cantidadRetirar = (int)nudPesoTaraUnidadOS.Value;
                if (cantidadRetirar <= 0)
                {
                    MetroMessageBox.Show(this, "Ingrese la cantidad de cajones a retirar.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ================================================================
                // OBTENER CANTIDAD DISPONIBLE
                // ================================================================
                int idCajonVacio = 0;
                int cantidadDisponible = 0;

                DataRowView drvLogo = MultiColumnCbLogoSegundo.SelectedItem as DataRowView;
                if (drvLogo != null && drvLogo.Row.Table.Columns.Contains("cantidad"))
                {
                    idCajonVacio = drvLogo["id_cajon_vacio"] != DBNull.Value
                        ? Convert.ToInt32(drvLogo["id_cajon_vacio"]) : 0;
                    cantidadDisponible = drvLogo["cantidad"] != DBNull.Value
                        ? Convert.ToInt32(drvLogo["cantidad"]) : 0;
                }
                else
                {
                    DataTable dt = MultiColumnCbLogoSegundo.DataSource as DataTable;
                    if (dt != null)
                    {
                        DataRow[] rows = dt.Select($"logo = '{logoSeleccionado.Replace("'", "''")}'");
                        if (rows.Length > 0)
                        {
                            idCajonVacio = Convert.ToInt32(rows[0]["id_cajon_vacio"]);
                            cantidadDisponible = Convert.ToInt32(rows[0]["cantidad"]);
                        }
                    }
                }

                if (idCajonVacio <= 0)
                {
                    MetroMessageBox.Show(this, "No se encontró el logo en el inventario.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (cantidadRetirar > cantidadDisponible)
                {
                    MetroMessageBox.Show(this,
                        $"❌ No hay suficientes cajones.\n\n" +
                        $"Disponibles: {cantidadDisponible}\nSolicitados: {cantidadRetirar}",
                        "Inventario Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ================================================================
                // DATOS
                // ================================================================
                int idProductor = Convert.ToInt32(cbProductorSalida.SelectedValue);
                string nombreProductor = cbProductorSalida.Text;
                int idChofer = cmbChoferSalida.SelectedIndex >= 0
                    ? Convert.ToInt32(cmbChoferSalida.SelectedValue) : 0;
                string nombreChofer = cmbChoferSalida.Text.Trim();
                DateTime fechaSalida = dtpFechaSalidaOS.Value;
                string observaciones = txtObservacionesOS.Text.Trim();
                string folio = txtFolioOS.Text.Trim();

                var confirm = MetroMessageBox.Show(this,
                    $"¿Registrar salida de cajones vacíos Picolargo?\n\n" +
                    $"Folio: {folio}\nProductor: {nombreProductor}\n" +
                    $"Logo: {logoSeleccionado}\nCantidad: {cantidadRetirar:N0}",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                // ================================================================
                // TRANSACCIÓN CON DatabaseHelper
                // ================================================================
                // Comando 1: Descontar del inventario
                string qUpdateVacios = @"
            UPDATE inventario_cajones_vacios_picolargo
            SET cantidad = cantidad - @cantidad,
                fecha_actualizacion = NOW(),
                actualizado_por = @usuario
            WHERE id_cajon_vacio = @id_cajon_vacio";

                NpgsqlParameter[] updateParams = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadRetirar },
            new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
            new NpgsqlParameter("@id_cajon_vacio", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idCajonVacio }
                };

                // Comando 2: Registrar el préstamo
                string qInsertPrestamo = @"
            INSERT INTO prestamos_cajones_picolargo (
                folio, fecha_prestamo, id_productor, productor_nombre,
                logo, cantidad_cajones, id_chofer, nombre_chofer,
                observaciones, id_usuario_registro, nombre_usuario, created_by
            ) VALUES (
                @folio, @fecha, @id_productor, @productor,
                @logo, @cantidad, @id_chofer, @nombre_chofer,
                @observaciones, @usuario, @nombre_usuario, @usuario
            )";

                NpgsqlParameter[] insertParams = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@folio", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = folio },
            new NpgsqlParameter("@fecha", NpgsqlTypes.NpgsqlDbType.Timestamp) { Value = fechaSalida },
            new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProductor },
            new NpgsqlParameter("@productor", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreProductor },
            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logoSeleccionado },
            new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadRetirar },
            new NpgsqlParameter("@id_chofer", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idChofer > 0 ? (object)idChofer : DBNull.Value },
            new NpgsqlParameter("@nombre_chofer", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(nombreChofer) ? (object)DBNull.Value : nombreChofer },
            new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones },
            new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
            new NpgsqlParameter("@nombre_usuario", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(nombreUsuarioActual) ? (object)DBNull.Value : nombreUsuarioActual }
                };

                var commands = new List<(string, NpgsqlParameter[])>
        {
            (qUpdateVacios, updateParams),
            (qInsertPrestamo, insertParams)
        };

                if (!dbHelper.ExecuteInTransaction(commands, out string errorTx))
                {
                    MetroMessageBox.Show(this, $"Error al registrar salida: {errorTx}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MetroMessageBox.Show(this,
                    $"✅ Salida de cajones vacíos Picolargo registrada.\n\n" +
                    $"Folio: {folio}\nProductor: {nombreProductor}\n" +
                    $"Logo: {logoSeleccionado}\nCantidad: {cantidadRetirar:N0}",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarCatalogoLogosPicolargo();
                LimpiarCamposOS();
                RecalcularSaldosEnVivo();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al registrar salida: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void GuardarSalidaVaciosIndustrial()
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(txtFolioOS.Text))
                {
                    MetroMessageBox.Show(this, "El folio es obligatorio.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEntregadoA.Text))
                {
                    MetroMessageBox.Show(this, "El campo 'Productor' debe estar lleno (seleccione un renglón del grid).",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dtDetalleOrden == null || dtDetalleOrden.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this, "Debe agregar al menos un productor/logo al detalle.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Confirmación
                var confirm = MetroMessageBox.Show(this,
                    $"¿Registrar esta entrega de cajones vacíos?\n\n" +
                    $"Folio: {txtFolioOS.Text}\n" +
                    $"Registros: {dtDetalleOrden.Rows.Count}\n" +
                    $"Total cajones: {dtDetalleOrden.Compute("SUM(cantidad_cajones)", ""):N0}",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                int idUsuario = idUsuarioActual;
                string nombreUsuario = nombreUsuarioActual;
                string folio = txtFolioOS.Text.Trim();
                DateTime fechaSalida = dtpFechaSalidaOS.Value;
                string observaciones = txtObservacionesOS.Text.Trim();
                string entregadoA = txtEntregadoA.Text.Trim();

                // Validar stock ANTES de insertar cualquier cosa
                foreach (DataRow dr in dtDetalleOrden.Rows)
                {
                    if (!dr.Table.Columns.Contains("es_vacio_industrial") ||
                        dr["es_vacio_industrial"] == DBNull.Value ||
                        !Convert.ToBoolean(dr["es_vacio_industrial"]))
                        continue;

                    int idProd = Convert.ToInt32(dr["id_productor"]);
                    string logo = dr["logo"].ToString();
                    int cant = Convert.ToInt32(dr["cantidad_cajones"]);

                    // ✅ Usar la MISMA vista que alimenta el grid
                    string qCheck = @"SELECT COALESCE(cajones_disponibles, 0) 
              FROM v_saldos_vacios_industrial 
              WHERE id_productor = @id AND logo = @logo";
                    NpgsqlParameter[] pCheck = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProd },
                new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo }
                    };
                    DataTable dtStock = dbHelper.ExecuteSelectQuery(qCheck, pCheck);
                    int disponible = (dtStock != null && dtStock.Rows.Count > 0)
                        ? Convert.ToInt32(dtStock.Rows[0][0]) : 0;

                    if (cant > disponible)
                    {
                        MetroMessageBox.Show(this,
                            $"❌ Stock insuficiente:\n\n" +
                            $"Productor: {dr["productor"]}\nLogo: {logo}\n" +
                            $"Disponibles: {disponible}\nSolicitados: {cant}",
                            "Error de stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                int totalCajones = 0;
                using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    using (NpgsqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            foreach (DataRow dr in dtDetalleOrden.Rows)
                            {
                                if (!dr.Table.Columns.Contains("es_vacio_industrial") ||
                                    dr["es_vacio_industrial"] == DBNull.Value ||
                                    !Convert.ToBoolean(dr["es_vacio_industrial"]))
                                    continue;

                                int idProd = Convert.ToInt32(dr["id_productor"]);
                                string productor = dr["productor"].ToString();
                                string logo = dr["logo"].ToString();
                                int cant = Convert.ToInt32(dr["cantidad_cajones"]);
                                totalCajones += cant;

                                // ✅ ÚNICA OPERACIÓN: Insertar el movimiento.
                                // La vista v_saldos_vacios_industrial recalcula el saldo
                                // automáticamente a partir de ordenes_salida (PRODUCCION) y
                                // salidas_vacios_industrial. NO se debe tocar la tabla física
                                // saldos_vacios_industrial directamente (causa el error 23514).
                                string qInsert = @"
                    INSERT INTO salidas_vacios_industrial (
                        folio, fecha_salida, id_productor, productor_nombre,
                        logo, cantidad_cajones, total_cajones_entregados,
                        entregado_a, observaciones,
                        id_usuario_registro, nombre_usuario, created_by
                    ) VALUES (
                        @folio, @fecha, @idProd, @prod,
                        @logo, @cant, @total,
                        @entregado_a, @obs,
                        @usr, @nomUsr, @created_by
                    )";

                                using (var cmd = new NpgsqlCommand(qInsert, conn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@folio", folio);
                                    cmd.Parameters.AddWithValue("@fecha", fechaSalida);
                                    cmd.Parameters.AddWithValue("@idProd", idProd);
                                    cmd.Parameters.AddWithValue("@prod", productor);
                                    cmd.Parameters.AddWithValue("@logo", logo);
                                    cmd.Parameters.AddWithValue("@cant", cant);
                                    cmd.Parameters.AddWithValue("@total", totalCajones);
                                    cmd.Parameters.AddWithValue("@entregado_a", entregadoA);
                                    cmd.Parameters.AddWithValue("@obs", string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones);
                                    cmd.Parameters.AddWithValue("@usr", idUsuario);
                                    cmd.Parameters.AddWithValue("@nomUsr", (object)nombreUsuario ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@created_by", idUsuario);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            tx.Commit();

                            MetroMessageBox.Show(this,
                                $"✅ Salida de cajones vacíos registrada.\n\n" +
                                $"Folio: {folio}\n" +
                                $"Productor: {entregadoA}\n" +
                                $"Total cajones: {totalCajones:N0}",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LimpiarCamposOS();
                            CargarSalidaVacios();
                            CargarOrdenesSalidaRegistradas();
                        }
                        catch (Exception exTx)
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar salida de vacíos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CargarCatalogoLogosPicolargo()
        {
            try
            {
                string query = @"SELECT id_cajon_vacio, logo, cantidad
                         FROM public.inventario_cajones_vacios_picolargo
                         WHERE logo ILIKE '%picolargo%'
                           AND activo = true
                         ORDER BY id_cajon_vacio ASC";

                string[] columnas = { "id_cajon_vacio", "logo", "cantidad" };
                string[] headers = { "ID", "Logo", "Cantidad" };
                bool[] visibilidad = { false, true, true };

                dbHelper.LoadDataIntoMultiColumnComboBox(
                    query,
                    MultiColumnCbLogoSegundo,
                    columnas,
                    headers,
                    visibilidad
                );

                MultiColumnCbLogoSegundo.SelectedIndex = -1;
                MultiColumnCbLogoSegundo.Text = "";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al cargar logos Picolargo: {ex.Message}");
            }
        }
        private void GuardarOrdenSalida()
        {
            try
            {
                if (!ValidarCamposOS())
                    return;

                // ✅ NUEVO: Modo SALIDA VACÍOS PICOLARGO (préstamo a productor)
                if (radioSalidaVaciosPicolargo.Checked)
                {
                    GuardarSalidaVaciosPicolargo();
                    return;
                }

                // ✅ Modo SALIDA VACÍOS INDUSTRIAL
                if (radioSalidaVaciosAjenos.Checked)
                {
                    GuardarSalidaVaciosIndustrial();
                    return;
                }

                // Validar que haya detalle
                if (dtDetalleOrden == null || dtDetalleOrden.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this, "Debe agregar al menos un lote a la orden.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool esVentas = radioSalidaVentas.Checked;
                string tipoSalida = esVentas ? "VENTAS" : "PRODUCCION";
                string folio = txtFolioOS.Text.Trim();
                DateTime fechaSalida = dtpFechaSalidaOS.Value;
                string observaciones = txtObservacionesOS.Text.Trim();

                // ✅ Calcular total de cajones y peso total acumulado
                int totalCajones = 0;
                decimal pesoTotalAcumulado = 0;

                foreach (DataRow dr in dtDetalleOrden.Rows)
                {
                    int cantidad = Convert.ToInt32(dr["cantidad_cajones"]);
                    totalCajones += cantidad;

                    if (dr["peso_promedio"] != DBNull.Value)
                    {
                        decimal pesoPromedio = Convert.ToDecimal(dr["peso_promedio"]);
                        pesoTotalAcumulado += pesoPromedio * cantidad;
                    }
                }

                // ✅ Calcular pesos para ventas
                decimal pesoBruto = 0;
                decimal pesoTaraUnidad = 70;
                decimal pesoTaraTotal = 0;
                decimal pesoNeto = 0;

                if (esVentas)
                {
                    pesoTaraUnidad = nudPesoTaraUnidadOS.Value;
                    pesoTaraTotal = pesoTaraUnidad * totalCajones;

                    if (!string.IsNullOrEmpty(txtPesoBrutoOS.Text))
                    {
                        decimal.TryParse(txtPesoBrutoOS.Text, out pesoBruto);
                        pesoNeto = pesoBruto - pesoTaraTotal;
                    }
                }
                else
                {
                    // ✅ PARA PRODUCCIÓN: El peso neto es el peso total acumulado
                    pesoNeto = pesoTotalAcumulado;
                }

                string query = @"
            INSERT INTO ordenes_salida (
                tipo_salida,
                folio,
                fecha_salida,
                id_usuario_registro,
                nombre_usuario,
                entregado_a,
                area_destino,
                vendido_a,
                peso_bruto,
                peso_tara_unidad,
                peso_tara_total,
                peso_neto,
                observaciones,
                created_by
            ) VALUES (
                @tipo_salida,
                @folio,
                @fecha_salida,
                @id_usuario,
                @nombre_usuario,
                @entregado_a,
                @area_destino,
                @vendido_a,
                @peso_bruto,
                @peso_tara_unidad,
                @peso_tara_total,
                @peso_neto,
                @observaciones,
                @created_by
            ) RETURNING id_orden_salida";

                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@tipo_salida", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = tipoSalida },
            new NpgsqlParameter("@folio", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = folio },
            new NpgsqlParameter("@fecha_salida", NpgsqlTypes.NpgsqlDbType.Timestamp) { Value = fechaSalida },
            new NpgsqlParameter("@id_usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
            new NpgsqlParameter("@nombre_usuario", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreUsuarioActual },
            new NpgsqlParameter("@entregado_a", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = esVentas ? (object)DBNull.Value : txtEntregadoA.Text.Trim() },
            new NpgsqlParameter("@area_destino", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = esVentas ? (object)DBNull.Value : cmbAreaDestino.Text.Trim() },
            new NpgsqlParameter("@vendido_a", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = esVentas ? (object)txtVendidoA.Text.Trim() : DBNull.Value },
            new NpgsqlParameter("@peso_bruto", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = esVentas && pesoBruto > 0 ? (object)pesoBruto : DBNull.Value },
            new NpgsqlParameter("@peso_tara_unidad", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = esVentas ? (object)pesoTaraUnidad : DBNull.Value },
            new NpgsqlParameter("@peso_tara_total", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = esVentas && pesoTaraTotal > 0 ? (object)pesoTaraTotal : DBNull.Value },
            new NpgsqlParameter("@peso_neto", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = pesoNeto > 0 ? (object)pesoNeto : DBNull.Value },
            new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones },
            new NpgsqlParameter("@created_by", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual }
                };

                int idOrden = dbHelper.ExecuteScalarInt(query, parameters);

                if (idOrden > 0)
                {
                    // Guardar detalle
                    bool success = GuardarDetalleOrdenOS(idOrden);

                    if (success)
                    {
                        // ================================================================
                        // ✅ PRODUCCIÓN: Se asume que los cajones se vacían el mismo día
                        // ================================================================
                        if (!esVentas) // esVentas == false → PRODUCCION
                        {
                            foreach (DataRow dr in dtDetalleOrden.Rows)
                            {
                                string logoDetalle = dr["logo"]?.ToString() ?? "";
                                int cantDetalle = Convert.ToInt32(dr["cantidad_cajones"]);

                                // Solo sumar si el logo es Picolargo
                                if (logoDetalle.ToUpper().Contains("PICOLARGO"))
                                {
                                    SumarCajonesVaciosPicolargoPorSalidaProduccion(
                                        logoDetalle, cantDetalle, folio, idUsuarioActual);
                                }
                            }
                        }
                        MetroMessageBox.Show(this,
                            $"✅ Orden de salida registrada correctamente.\n\n" +
                            $"Folio: {folio}\n" +
                            $"Tipo: {tipoSalida}\n" +
                            $"Cajones: {totalCajones:N0}\n" +
                            $"Peso Neto: {pesoNeto:N2} kg",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LimpiarCamposOS();
                        //txtFolioOS.Text = GenerarFolioOS();
                        CargarEntradasDisponiblesOS();
                        CargarEntradas();
                        CargarSalidaVacios();
                        // 🆕 Refrescar el grid de órdenes registradas
                        CargarOrdenesSalidaRegistradas();
                        controles_Enebled(false);
                    }
                    else
                    {
                        string deleteQuery = "DELETE FROM ordenes_salida WHERE id_orden_salida = @id";
                        NpgsqlParameter[] deleteParams = new NpgsqlParameter[]
                        {
                    new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idOrden }
                        };
                        dbHelper.ExecuteNonQuery(deleteQuery, deleteParams);

                        MetroMessageBox.Show(this, "Error al guardar el detalle de la orden.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MetroMessageBox.Show(this, "No se pudo registrar la orden de salida.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Registra el retorno de cajones vacíos Picolargo que salieron por VENTAS.
        /// Suma la cantidad a inventario_cajones_vacios_picolargo y registra el retorno
        /// en la tabla retornos_ventas_picolargo.
        /// </summary>
        private void RegistrarRetornoVentasPicolargo(
            string folioRetorno,
            string folioVentaOrigen,
            string logo,
            int cantidadCajones,
            string entregadoPor,
            string observaciones)
        {
            try
            {
                if (string.IsNullOrEmpty(logo) || !logo.ToUpper().Contains("PICOLARGO"))
                {
                    MetroMessageBox.Show(this,
                        "⚠️ Solo se pueden registrar retornos de cajones Picolargo aquí.",
                        "Logo no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cantidadCajones <= 0)
                {
                    MetroMessageBox.Show(this, "La cantidad debe ser mayor a 0.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 1) Verificar si existe el registro del logo en inventario_cajones_vacios_picolargo
                string qSelect = @"
            SELECT id_cajon_vacio 
            FROM inventario_cajones_vacios_picolargo
            WHERE logo = @logo AND activo = true 
            LIMIT 1";

                NpgsqlParameter[] selectParams = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo }
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(qSelect, selectParams);
                int idCajonVacio = 0;

                if (dt != null && dt.Rows.Count > 0)
                {
                    idCajonVacio = Convert.ToInt32(dt.Rows[0]["id_cajon_vacio"]);
                }

                List<(string, NpgsqlParameter[])> commands = new List<(string, NpgsqlParameter[])>();

                // 2a) Si existe el cajón, actualizar
                if (idCajonVacio > 0)
                {
                    string qUpdate = @"
                UPDATE inventario_cajones_vacios_picolargo
                SET cantidad = cantidad + @cantidad,
                    fecha_actualizacion = NOW(),
                    actualizado_por = @usuario
                WHERE id_cajon_vacio = @id";

                    NpgsqlParameter[] updateParams = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadCajones },
                new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idCajonVacio }
                    };

                    commands.Add((qUpdate, updateParams));
                }
                // 2b) Si no existe, insertar
                else
                {
                    string qInsertCajon = @"
                INSERT INTO inventario_cajones_vacios_picolargo
                    (logo, cantidad, created_at, created_by, activo, actualizado_por)
                VALUES (@logo, @cantidad, NOW(), @usuario, true, @usuario)";

                    NpgsqlParameter[] insertCajonParams = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo },
                new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadCajones },
                new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual }
                    };

                    commands.Add((qInsertCajon, insertCajonParams));
                }

                // 3) Insertar en retornos_ventas_picolargo (historial)
                string qInsertRetorno = @"
            INSERT INTO retornos_ventas_picolargo (
                folio, folio_venta_origen, fecha_retorno,
                logo, cantidad_cajones, entregado_por,
                observaciones, id_usuario_registro, nombre_usuario, created_by
            ) VALUES (
                @folio, @folioVenta, NOW(),
                @logo, @cantidad, @entregadoPor,
                @observaciones, @usuario, @nombreUsuario, @usuario
            )";

                NpgsqlParameter[] insertRetornoParams = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@folio", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = folioRetorno },
            new NpgsqlParameter("@folioVenta", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(folioVentaOrigen) ? (object)DBNull.Value : folioVentaOrigen },
            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo },
            new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadCajones },
            new NpgsqlParameter("@entregadoPor", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(entregadoPor) ? (object)DBNull.Value : entregadoPor },
            new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones },
            new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
            new NpgsqlParameter("@nombreUsuario", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(nombreUsuarioActual) ? (object)DBNull.Value : nombreUsuarioActual }
                };

                commands.Add((qInsertRetorno, insertRetornoParams));

                // 4) Ejecutar todo en transacción
                if (!dbHelper.ExecuteInTransaction(commands, out string errorTx))
                {
                    MetroMessageBox.Show(this, $"Error al registrar retorno: {errorTx}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MetroMessageBox.Show(this,
                    $"✅ Retorno de cajones vacíos Picolargo registrado.\n\n" +
                    $"Folio retorno: {folioRetorno}\n" +
                    $"Folio venta origen: {folioVentaOrigen}\n" +
                    $"Logo: {logo}\n" +
                    $"Cantidad: {cantidadCajones:N0}",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refrescar combo de logos
                CargarCatalogoLogosPicolargo();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al registrar retorno: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool GuardarDetalleOrdenOS(int idOrden)
        {
            try
            {
                foreach (DataRow dr in dtDetalleOrden.Rows)
                {
                    int idEntrada = Convert.ToInt32(dr["id_entrada"]);
                    int cantidad = Convert.ToInt32(dr["cantidad_cajones"]);
                    string lote = dr["lote"].ToString();
                    string logo = dr["logo"] != DBNull.Value ? dr["logo"].ToString() : "";
                    decimal pesoPromedio = dr["peso_promedio"] != DBNull.Value ? Convert.ToDecimal(dr["peso_promedio"]) : 0;
                    string semaforo = dr["semaforo"] != DBNull.Value ? dr["semaforo"].ToString() : "";
                    decimal costo = dr["costo"] != DBNull.Value ? Convert.ToDecimal(dr["costo"]) : 0;
                    DateTime fechaEntrada = dr["fecha_entrada"] != DBNull.Value ? Convert.ToDateTime(dr["fecha_entrada"]) : DateTime.Now;

                    // ✅ OBTENER TAMAÑO
                    string tamanio = "N/A";
                    if (dr.Table.Columns.Contains("tamanio") && dr["tamanio"] != DBNull.Value)
                    {
                        tamanio = dr["tamanio"].ToString();
                    }

                    // Validar saldo disponible
                    string queryValidate = "SELECT public.validar_saldo_para_orden_salida(@p_id_entrada, @p_cantidad)";
                    NpgsqlParameter[] validateParams = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@p_id_entrada", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEntrada },
                new NpgsqlParameter("@p_cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad }
                    };

                    bool saldoValido = Convert.ToBoolean(dbHelper.ExecuteScalar(queryValidate, validateParams));

                    if (!saldoValido)
                    {
                        MetroMessageBox.Show(this,
                            $"No hay suficiente saldo para el lote {lote}.\n" +
                            $"Cantidad solicitada: {cantidad}",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    // Calcular tiempo en planta
                    int tiempoPlanta = (DateTime.Now.Date - fechaEntrada.Date).Days;

                    string queryInsert = @"
                INSERT INTO ordenes_salida_detalle (
                    id_orden_salida,
                    id_entrada_materia_prima,
                    lote,
                    logo,
                    peso_promedio,
                    cantidad_cajones,
                    semaforo_entrada,
                    costo_entrada,
                    fecha_entrada_origen,
                    tiempo_planta_dias,
                    tamanio_entrada           -- ✅ NUEVO CAMPO
                ) VALUES (
                    @id_orden,
                    @id_entrada,
                    @lote,
                    @logo,
                    @peso_promedio,
                    @cantidad,
                    @semaforo_entrada,
                    @costo_entrada,
                    @fecha_entrada_origen,
                    @tiempo_planta_dias,
                    @tamanio_entrada          -- ✅ NUEVO PARÁMETRO
                )";

                    NpgsqlParameter[] insertParams = new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@id_orden", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idOrden },
                new NpgsqlParameter("@id_entrada", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEntrada },
                new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = lote },
                new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(logo) ? (object)DBNull.Value : logo },
                new NpgsqlParameter("@peso_promedio", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = pesoPromedio > 0 ? (object)pesoPromedio : DBNull.Value },
                new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad },
                new NpgsqlParameter("@semaforo_entrada", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(semaforo) ? (object)DBNull.Value : semaforo },
                new NpgsqlParameter("@costo_entrada", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = costo > 0 ? (object)costo : DBNull.Value },
                new NpgsqlParameter("@fecha_entrada_origen", NpgsqlTypes.NpgsqlDbType.Date) { Value = fechaEntrada },
                new NpgsqlParameter("@tiempo_planta_dias", NpgsqlTypes.NpgsqlDbType.Integer) { Value = tiempoPlanta },
                new NpgsqlParameter("@tamanio_entrada", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(tamanio) ? (object)DBNull.Value : tamanio }  // ✅ NUEVO
                    };

                    dbHelper.ExecuteNonQuery(queryInsert, insertParams);
                }

                return true;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar detalle: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ================================================================
        // VALIDAR CAMPOS DE LA ORDEN
        // ================================================================
        private bool ValidarCamposOS()
        {
            if (string.IsNullOrWhiteSpace(txtFolioOS.Text))
            {
                MetroMessageBox.Show(this, "El folio es obligatorio.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFolioOS.Focus();
                return false;
            }

            if (!int.TryParse(txtFolioOS.Text, out _))
            {
                MetroMessageBox.Show(this, "El folio debe ser un número válido.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFolioOS.Focus();
                return false;
            }

            if (radioSalidaProduccion.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtEntregadoA.Text))
                {
                    MetroMessageBox.Show(this, "Ingrese a quién se entrega la producción.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEntregadoA.Focus();
                    return false;
                }

                if (cmbAreaDestino.SelectedIndex < 0)
                {
                    MetroMessageBox.Show(this, "Seleccione el área de destino.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbAreaDestino.Focus();
                    return false;
                }
            }

            if (radioSalidaVentas.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtVendidoA.Text))
                {
                    MetroMessageBox.Show(this, "Ingrese a quién se vende la mercancía.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtVendidoA.Focus();
                    return false;
                }

                if (!string.IsNullOrEmpty(txtPesoBrutoOS.Text) && !decimal.TryParse(txtPesoBrutoOS.Text, out _))
                {
                    MetroMessageBox.Show(this, "Ingrese un peso bruto válido.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPesoBrutoOS.Focus();
                    return false;
                }
            }

            return true;
        }

        // ================================================================
        // LIMPIAR CAMPOS DE LA ORDEN
        // ================================================================
        private void LimpiarCamposOS()
        {
            //txtFolioOS.Text = GenerarFolioOS();
            dtpFechaSalidaOS.Value = DateTime.Now;
            txtEntregadoA.Clear();
            cmbAreaDestino.SelectedIndex = -1;
            cbProductorSalida.SelectedIndex = -1;
            cbProductorSalida.Enabled = false;
            MultiColumnCbLogoSegundo.SelectedIndex = -1;
            MultiColumnCbLogoSegundo.Enabled = false;
            txtVendidoA.Clear();
            txtPesoBrutoOS.Clear();
            nudPesoTaraUnidadOS.Value = 70;
            txtObservacionesOS.Clear();
            cmbChoferSalida.SelectedIndex = -1;
            txtFolioOS.Text = string.Empty;
            txtObservaciones.Text = string.Empty;

            // ✅ RECREAR EL DATATABLE CON TODAS LAS COLUMNAS
            dtDetalleOrden = new DataTable();
            dtDetalleOrden.Columns.Add("id_entrada", typeof(int));
            dtDetalleOrden.Columns.Add("lote", typeof(string));
            dtDetalleOrden.Columns.Add("logo", typeof(string));
            dtDetalleOrden.Columns.Add("peso_promedio", typeof(decimal));
            dtDetalleOrden.Columns.Add("cantidad_cajones", typeof(int));
            dtDetalleOrden.Columns.Add("semaforo", typeof(string));
            dtDetalleOrden.Columns.Add("costo", typeof(decimal));
            dtDetalleOrden.Columns.Add("fecha_entrada", typeof(DateTime));
            dtDetalleOrden.Columns.Add("tamanio", typeof(string));  // ✅ NUEVA COLUMNA
            gridDetalleOrden.DataSource = dtDetalleOrden;

            lblTotalCajonesOS.Text = "Total: 0 cajones";
            lblPesoTaraTotalOS.Visible = false;
            lblPesoNetoOS.Visible = false;

            idOrdenSalidaEdit = 0;
            isEditModeOS = false;

            txtEntregadoA.Text = string.Empty;
            txtEntregadoA.ReadOnly = false;
            lblEntregadoA.Text = "Entregado a:*";

            CargarEntradasDisponiblesOS();
            CargarSalidaVacios();              // ✅ NUEVO: recargar vacíos también
            ActualizarVisibilidadBotonesOS();
            RecalcularSaldosEnVivo();          // ✅ NUEVO: por si acaso
        }

        // ================================================================
        // BOTONES DE ÓRDENES DE SALIDA
        // ================================================================
        private void btnNuevoOS_Click(object sender, EventArgs e)
        {
            LimpiarCamposOS();
            // ✅ POBLAR EL COMBO DE COLUMNAS SEGÚN LA PESTAÑA
            CargarColumnasComboFiltro();
            if (radioSalidaProduccion.Checked)
            {
                // Mostrar campos de producción
                lblEntregadoA.Visible = true;
                txtEntregadoA.Visible = true;
                lblAreaDestino.Visible = true;
                cmbAreaDestino.Visible = true;
                // Ocultar campos de ventas
                lblVendidoA.Visible = false;
                txtVendidoA.Visible = false;
                lblPesoBrutoOS.Visible = false;
                txtPesoBrutoOS.Visible = false;
                lblPesoTaraUnidadOS.Visible = false;
                nudPesoTaraUnidadOS.Visible = false;
                gridDetalleOrden.Visible = true;
                ActualizarTotalesOS();
                tab_grids.SelectedIndex = 2; // Cambiar a la pestaña de Órdenes de Salida

                txtEntregadoA.ReadOnly = false;
                lblEntregadoA.Text = "Entregado a:*";
            }
            else if (radioSalidaVentas.Checked)
            {
                // Ocultar campos de producción
                lblEntregadoA.Visible = false;
                txtEntregadoA.Visible = false;
                lblAreaDestino.Visible = false;
                cmbAreaDestino.Visible = false;
                // Mostrar campos de ventas
                lblVendidoA.Visible = true;
                txtVendidoA.Visible = true;
                lblPesoBrutoOS.Visible = true;
                txtPesoBrutoOS.Visible = true;
                lblPesoTaraUnidadOS.Visible = true;
                nudPesoTaraUnidadOS.Visible = true;
                gridDetalleOrden.Visible = true;
                ActualizarTotalesOS();
                tab_grids.SelectedIndex = 2; // Cambiar a la pestaña de Órdenes de Salida

                txtEntregadoA.ReadOnly = false;
            }
            else if (radioSalidaVaciosAjenos.Checked)
            {
                // Ocultar campos de producción y ventas
                lblEntregadoA.Visible = true;
                txtEntregadoA.Visible = true;
                txtEntregadoA.ReadOnly = true; // Se autollena con el productor
                lblAreaDestino.Visible = false;
                cmbAreaDestino.Visible = false;
                lblVendidoA.Visible = false;
                txtVendidoA.Visible = false;
                lblPesoBrutoOS.Visible = false;
                txtPesoBrutoOS.Visible = false;
                lblPesoTaraUnidadOS.Visible = false;
                nudPesoTaraUnidadOS.Visible = false;
                gridDetalleOrden.Visible = true;
                btnAgregarLoteOS.Visible = true;
                // Cambiar título del campo Entregado a:
                lblEntregadoA.Text = "Productor:";

                // Ir a la pestaña Salida Vacíos
                tab_grids.SelectedIndex = 4;
                CargarSalidaVacios();

                // Refrescar visibilidad de botones
                ActualizarTotalesOS();
            }
            else if (radioSalidaVaciosPicolargo.Checked)
            {
                lbl_logo.Visible = true;
                MultiColumnCbLogoSegundo.Visible = true;
                lblPesoTaraUnidadOS.Text = "Cajones a retirar";
                lblEntregadoA.Text = "Productor:";
                btnAgregarLoteOS.Visible = false;
                gridDetalleOrden.Visible = false;
                txtEntregadoA.Visible = false;
                cmbAreaDestino.Visible = false;
                lblAreaDestino.Visible = false;
                cbProductorSalida.Visible = true;
                nudPesoTaraUnidadOS.DecimalPlaces = 0;
                nudPesoTaraUnidadOS.Minimum = 0;
                nudPesoTaraUnidadOS.Value = 0;
            }

            controles_Enebled(true);
        }

        private void btnCancelarOS_Click(object sender, EventArgs e)
        {
            LimpiarCamposOS();
            controles_Enebled(false);
            // 🆕 Si el usuario está en la pestaña de órdenes registradas, refrescarla
            if (tab_grids.SelectedIndex == 3)
            {
                CargarOrdenesSalidaRegistradas();
            }
        }

        private void btnRefrescarOS_Click(object sender, EventArgs e)
        {
            CargarEntradasDisponiblesOS();
            CargarEntradas();
        }

        private void btnCerrarOS_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void controles_Enebled(bool estado)
        {
            txtEntregadoA.Enabled = estado;
            cmbAreaDestino.Enabled = estado;
            txtObservacionesOS.Enabled = estado;
            txtFolioOS.Enabled = estado;
            dtpFechaSalidaOS.Enabled = estado;
            txtVendidoA.Enabled = estado;
            txtPesoBrutoOS.Enabled = estado;
            btnGuardarOS.Enabled = estado;
            btnAgregarLoteOS.Enabled = estado;
            nudPesoTaraUnidadOS.Enabled = estado;
            MultiColumnCbLogoSegundo.Enabled = estado;
            cbProductorSalida.Enabled = estado;
            cmbChoferSalida.Enabled = estado;
        }

        private void btn_reportes_salidas_Click(object sender, EventArgs e)
        {
            try
            {
                OrdenesSalidaReporteForm form = new OrdenesSalidaReporteForm(
                    idUsuarioActual,
                    nombreUsuarioActual,
                    connectionString
                );

                form.ShowDialog();
                CargarEntradas();
                ActualizarGridPrincipal();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al abrir el reporte de órdenes de salida: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ================================================================
        // 🆕 CARGA DE ÓRDENES DE SALIDA REGISTRADAS
        // ================================================================
        private void CargarOrdenesSalidaRegistradas()
        {
            try
            {
                string query = @"
            SELECT 
                os.id_orden_salida,
                os.folio,
                os.tipo_salida,
                os.fecha_salida,
                STRING_AGG(DISTINCT p.nombre, ', ' ORDER BY p.nombre) AS productor,
                SUM(osd.cantidad_cajones) AS cantidad_cajones,
                AVG(osd.peso_promedio) AS peso_promedio,
                os.observaciones,
                os.entregado_a,
                os.area_destino,
                os.vendido_a
            FROM ordenes_salida os
            INNER JOIN ordenes_salida_detalle osd 
                ON os.id_orden_salida = osd.id_orden_salida
            INNER JOIN materia_prima_entrada m 
                ON osd.id_entrada_materia_prima = m.id_entrada
            LEFT JOIN cat_productores p 
                ON m.id_productor = p.id_productor
            WHERE os.activo = true
              AND os.eliminado_por IS NULL
            GROUP BY 
                os.id_orden_salida, os.folio, os.tipo_salida, 
                os.fecha_salida, os.observaciones, 
                os.entregado_a, os.area_destino, os.vendido_a
            ORDER BY os.fecha_salida DESC, os.id_orden_salida DESC";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    dtOrdenesSalidaRegistradasOriginal = dt;   // ✅ GUARDAR COPIA
                    grid_ordenes_salida.DataSource = dt;
                    ConfigurarColumnasGridOrdenesRegistradas();
                    grid_ordenes_salida.ClearSelection();
                }
                else
                {
                    grid_ordenes_salida.DataSource = null;
                    grid_ordenes_salida.Rows.Clear();
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this,
                    $"Error al cargar órdenes registradas: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // 🆕 CONFIGURAR COLUMNAS DEL GRID DE ÓRDENES REGISTRADAS
        // ================================================================
        private void ConfigurarColumnasGridOrdenesRegistradas()
        {
            grid_ordenes_salida.Columns.Clear();

            var columns = new (string name, string header, string property, int width, bool numeric)[]
            {
        ("id_orden_salida",  "ID",            "id_orden_salida",  0,   false),
        ("folio",            "Folio",         "folio",            80,  false),
        ("tipo_salida",      "Tipo",          "tipo_salida",      110, false),
        ("fecha_salida",     "Fecha Salida",  "fecha_salida",     130, false),
        ("productor",        "Productor",     "productor",        220, false),
        ("cantidad_cajones", "Cajones",       "cantidad_cajones", 90,  true),
        ("peso_promedio",    "Peso Prom.",    "peso_promedio",    100, true),
        ("observaciones",    "Observaciones", "observaciones",    250, false)
            };

            foreach (var col in columns)
            {
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.Name = col.name;
                column.HeaderText = col.header;
                column.DataPropertyName = col.property;
                column.Width = col.width;
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (col.numeric)
                {
                    column.DefaultCellStyle.Format = "N2";
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                grid_ordenes_salida.Columns.Add(column);
            }

            // Ocultar ID
            if (grid_ordenes_salida.Columns["id_orden_salida"] != null)
                grid_ordenes_salida.Columns["id_orden_salida"].Visible = false;

            // Formato de fecha
            if (grid_ordenes_salida.Columns["fecha_salida"] != null)
            {
                grid_ordenes_salida.Columns["fecha_salida"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                grid_ordenes_salida.Columns["fecha_salida"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            // Folio en negrita y centrado
            if (grid_ordenes_salida.Columns["folio"] != null)
            {
                grid_ordenes_salida.Columns["folio"].DefaultCellStyle.Font =
                    new Font(grid_ordenes_salida.Font, FontStyle.Bold);
                grid_ordenes_salida.Columns["folio"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            // Tipo centrado
            if (grid_ordenes_salida.Columns["tipo_salida"] != null)
            {
                grid_ordenes_salida.Columns["tipo_salida"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            grid_ordenes_salida.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid_ordenes_salida.ColumnHeadersHeight = 40;
            grid_ordenes_salida.RowHeadersVisible = false;
            grid_ordenes_salida.AllowUserToAddRows = false;
            grid_ordenes_salida.AllowUserToDeleteRows = false;
            grid_ordenes_salida.ReadOnly = true;
            grid_ordenes_salida.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid_ordenes_salida.MultiSelect = false;
        }


        // ================================================================
        // BÚSQUEDA / FILTRADO GLOBAL POR PESTAÑA ACTIVA
        // ================================================================
        private void txtBuscarGrid_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string filtro = txtBuscarGrid.Text.Trim();
                string headerSeleccionado = cb_columna.SelectedItem?.ToString() ?? "Todas las columnas";

                switch (tab_grids.SelectedIndex)
                {
                    case 0:
                        FiltrarGrid(dtEntradas, gridEntradas, filtro, headerSeleccionado);
                        break;

                    case 1:
                        FiltrarGrid(dtSalidasMermaOriginal, gridSalidasMerma, filtro, headerSeleccionado);
                        break;

                    case 2:
                        FiltrarGrid(dtEntradasDisponiblesOS, gridOrdenesSalida, filtro, headerSeleccionado);
                        break;

                    case 3:
                        FiltrarGrid(dtOrdenesSalidaRegistradasOriginal, grid_ordenes_salida, filtro, headerSeleccionado);
                        break;

                    case 4:
                        FiltrarGrid(dtSalidaVaciosOriginal, grid_salida_vacios, filtro, headerSeleccionado);
                        break;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al filtrar: {ex.Message}");
            }
        }

        /// <summary>
        /// Filtra un grid usando su DataTable, respetando la columna seleccionada.
        /// </summary>
        private void FiltrarGrid(DataTable dt, DataGridView grid, string filtro, string headerSeleccionado)
        {
            if (dt == null || grid == null) return;

            // Sin filtro: restaurar el DataTable completo
            if (string.IsNullOrEmpty(filtro))
            {
                grid.DataSource = dt;
                grid.Refresh();
                return;
            }

            string f = filtro.Replace("'", "''");
            DataView dv = dt.DefaultView;

            if (headerSeleccionado == "Todas las columnas" || string.IsNullOrEmpty(headerSeleccionado))
            {
                // ✅ Buscar en TODAS las columnas de texto del DataTable
                List<string> condiciones = new List<string>();
                foreach (DataColumn col in dt.Columns)
                {
                    // Solo columnas de texto/fecha/numéricas convertibles
                    if (col.DataType == typeof(string) ||
                        col.DataType == typeof(int) ||
                        col.DataType == typeof(decimal) ||
                        col.DataType == typeof(double) ||
                        col.DataType == typeof(DateTime))
                    {
                        // Convertir a texto para comparar con LIKE
                        string nombre = col.ColumnName;

                        if (col.DataType == typeof(string))
                            condiciones.Add($"{nombre} LIKE '%{f}%'");
                        else
                            condiciones.Add($"CONVERT({nombre}, 'System.String') LIKE '%{f}%'");
                    }
                }

                if (condiciones.Count == 0)
                {
                    grid.DataSource = dt;
                    grid.Refresh();
                    return;
                }

                dv.RowFilter = string.Join(" OR ", condiciones);
            }
            else
            {
                // ✅ Buscar SOLO en la columna seleccionada
                string dataProperty = ObtenerDataPropertyDesdeHeader(grid, headerSeleccionado);

                if (string.IsNullOrEmpty(dataProperty) || !dt.Columns.Contains(dataProperty))
                {
                    grid.DataSource = dt;
                    grid.Refresh();
                    return;
                }

                DataColumn col = dt.Columns[dataProperty];

                if (col.DataType == typeof(string))
                    dv.RowFilter = $"{dataProperty} LIKE '%{f}%'";
                else
                    dv.RowFilter = $"CONVERT({dataProperty}, 'System.String') LIKE '%{f}%'";
            }

            grid.DataSource = dv;
            grid.Refresh();
        }
        private void FiltrarGridEntradas(string filtro)
        {
            if (dtEntradas == null) return;

            if (string.IsNullOrEmpty(filtro))
            {
                gridEntradas.DataSource = dtEntradas;
            }
            else
            {
                DataView dv = dtEntradas.DefaultView;
                string f = filtro.Replace("'", "''");
                dv.RowFilter = $@"
            lote LIKE '%{f}%' OR
            productor LIKE '%{f}%' OR
            variedad LIKE '%{f}%' OR
            logo LIKE '%{f}%' OR
            trailer LIKE '%{f}%' OR
            chofer LIKE '%{f}%' OR
            procedencia LIKE '%{f}%' OR
            ubicacion LIKE '%{f}%' OR
            semaforo LIKE '%{f}%' OR
            sugerencia_produccion LIKE '%{f}%' OR
            tamanio LIKE '%{f}%' OR
            etiqueta LIKE '%{f}%'";
                gridEntradas.DataSource = dv;
            }

            gridEntradas.Refresh();
        }
        private void FiltrarGridSalidasMerma(string filtro)
        {
            if (dtSalidasMermaOriginal == null) return;

            if (string.IsNullOrEmpty(filtro))
            {
                gridSalidasMerma.DataSource = dtSalidasMermaOriginal;
            }
            else
            {
                DataView dv = dtSalidasMermaOriginal.DefaultView;
                string f = filtro.Replace("'", "''");
                dv.RowFilter = $@"
            lote LIKE '%{f}%' OR
            trailer LIKE '%{f}%' OR
            productor LIKE '%{f}%' OR
            variedad LIKE '%{f}%' OR
            disposicion LIKE '%{f}%' OR
            fecha_salida LIKE '%{f}%' OR
            fecha_registro LIKE '%{f}%'";
                gridSalidasMerma.DataSource = dv;
            }

            gridSalidasMerma.Refresh();
        }
        private void FiltrarGridOrdenesSalida(string filtro)
        {
            if (dtEntradasDisponiblesOS == null) return;

            if (string.IsNullOrEmpty(filtro))
            {
                gridOrdenesSalida.DataSource = dtEntradasDisponiblesOS;
            }
            else
            {
                DataView dv = dtEntradasDisponiblesOS.DefaultView;
                string f = filtro.Replace("'", "''");
                dv.RowFilter = $@"
            lote LIKE '%{f}%' OR
            logo LIKE '%{f}%' OR
            productor LIKE '%{f}%' OR
            variedad LIKE '%{f}%' OR
            tamanio LIKE '%{f}%' OR
            semaforo LIKE '%{f}%' OR
            ubicacion LIKE '%{f}%'";
                gridOrdenesSalida.DataSource = dv;
            }

            gridOrdenesSalida.Refresh();
        }
        private void FiltrarGridOrdenesRegistradas(string filtro)
        {
            if (dtOrdenesSalidaRegistradasOriginal == null) return;

            if (string.IsNullOrEmpty(filtro))
            {
                grid_ordenes_salida.DataSource = dtOrdenesSalidaRegistradasOriginal;
            }
            else
            {
                DataView dv = dtOrdenesSalidaRegistradasOriginal.DefaultView;
                string f = filtro.Replace("'", "''");
                dv.RowFilter = $@"
            folio LIKE '%{f}%' OR
            tipo_salida LIKE '%{f}%' OR
            productor LIKE '%{f}%' OR
            observaciones LIKE '%{f}%' OR
            entregado_a LIKE '%{f}%' OR
            area_destino LIKE '%{f}%' OR
            vendido_a LIKE '%{f}%'";
                grid_ordenes_salida.DataSource = dv;
            }

            grid_ordenes_salida.Refresh();
        }

        private void grid_salida_vacios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = grid_salida_vacios.Rows[e.RowIndex];
            DataRowView drv = (DataRowView)row.DataBoundItem;

            idProductorVaciosSeleccionado = Convert.ToInt32(drv["id_productor"]);
            productorVaciosSeleccionado = drv["productor"].ToString();
            logoVaciosSeleccionado = drv["logo"].ToString();
            cantidadDisponibleVaciosSeleccionada = Convert.ToInt32(drv["cajones_disponibles"]);

            // Prellenar txtEntregadoA con el productor seleccionado
            txtEntregadoA.Text = productorVaciosSeleccionado;
        }

        private void radioSalidaVacios_CheckedChanged(object sender, EventArgs e)
        {
            if (!radioSalidaVaciosAjenos.Checked) return;

            if (!ConfirmarCambioDeModo())
                return;
            ResetearControlesOrdenSalida();
            // Ocultar campos de producción y ventas
            lblEntregadoA.Visible = true;
            txtEntregadoA.Visible = true;
            lblAreaDestino.Visible = false;
            cmbAreaDestino.Visible = false;
            lblVendidoA.Visible = false;
            txtVendidoA.Visible = false;
            lblPesoBrutoOS.Visible = false;
            txtPesoBrutoOS.Visible = false;
            lblPesoTaraUnidadOS.Visible = false;
            nudPesoTaraUnidadOS.Visible = false;
            MultiColumnCbLogoSegundo.Visible = false;
            lbl_logo.Visible = false;
            gridDetalleOrden.Visible = true;
            // Cambiar título del campo Entregado a:
            lblEntregadoA.Text = "Productor:";
            cbProductorSalida.Visible = false;
            btnAgregarLoteOS.Visible = true;

            // Ir a la pestaña Salida Vacíos
            tab_grids.SelectedIndex = 4;
            CargarSalidaVacios();

            // Refrescar visibilidad de botones
            ActualizarTotalesOS();
        }

        private void btn_ver_reporte_vacios_Click(object sender, EventArgs e)
        {
            using (var frm = new ReporteSalidasVaciosForm(
        idUsuarioActual, nombreUsuarioActual, connectionString))
            {
                frm.ShowDialog(this);
                CargarSalidaVacios();
            }
        }
        // ================================================================
        // RESET VISUAL DE CONTROLES DE ORDEN DE SALIDA
        // ================================================================
        private void ResetearControlesOrdenSalida()
        {
            // Labels / controles generales
            lblEntregadoA.Text = "Entregado a:*";
            txtEntregadoA.ReadOnly = false;

            lblPesoTaraUnidadOS.Text = "Peso tara unidad (kg):";
            nudPesoTaraUnidadOS.DecimalPlaces = 2;
            nudPesoTaraUnidadOS.Minimum = 1;
            nudPesoTaraUnidadOS.Maximum = 9999;
            if (nudPesoTaraUnidadOS.Value < 1)
                nudPesoTaraUnidadOS.Value = 70;

            // Visibilidad base
            gridDetalleOrden.Visible = true;
            btnAgregarLoteOS.Visible = true;
            btnEliminarLoteOS.Visible = true;

            lbl_logo.Visible = false;
            MultiColumnCbLogoSegundo.Visible = false;

            cbProductorSalida.Visible = false;

            lbl_chofer.Visible = false;
            cmbChoferSalida.Visible = false;

            lblTotalCajonesOS.Visible = true;
            lblTotalPesoOS.Visible = true;
            lblPesoTaraTotalOS.Visible = false;
            lblPesoNetoOS.Visible = false;
        }

        private void radioSalidaVaciosPicolargo_CheckedChanged(object sender, EventArgs e)
        {
            if (!radioSalidaVaciosPicolargo.Checked) return;

            if (!ConfirmarCambioDeModo())
                return;
            ResetearControlesOrdenSalida();
            // Mostrar controles específicos
            lbl_logo.Visible = true;
            MultiColumnCbLogoSegundo.Visible = true;
            cbProductorSalida.Visible = true;

            // Reutilizar el NumericUpDown para cantidad
            lblPesoTaraUnidadOS.Text = "Cajones a retirar:";
            lblPesoTaraUnidadOS.Visible = true;
            nudPesoTaraUnidadOS.Visible = true;
            nudPesoTaraUnidadOS.DecimalPlaces = 0;
            nudPesoTaraUnidadOS.Minimum = 0;
            nudPesoTaraUnidadOS.Value = 0;

            // Mostrar chofer
            lbl_chofer.Visible = true;
            cmbChoferSalida.Visible = true;
            cmbChoferSalida.Enabled = true;

            // Ocultar controles que no aplican
            lblEntregadoA.Text = "Productor:";
            lblEntregadoA.Visible = true;
            txtEntregadoA.Visible = false;
            lblAreaDestino.Visible = false;
            cmbAreaDestino.Visible = false;
            lblVendidoA.Visible = false;
            txtVendidoA.Visible = false;
            lblPesoBrutoOS.Visible = false;
            txtPesoBrutoOS.Visible = false;
            btnAgregarLoteOS.Visible = false;
            gridDetalleOrden.Visible = false;
            lblTotalCajonesOS.Visible = false;
            lblTotalPesoOS.Visible = false;
            lblPesoTaraTotalOS.Visible = false;
            lblPesoNetoOS.Visible = false;

            // Habilitar controles comunes
            txtFolioOS.Enabled = true;
            dtpFechaSalidaOS.Enabled = true;
            txtObservacionesOS.Enabled = true;
            btnGuardarOS.Enabled = true;
            cmbChoferSalida.Enabled = true;

            // Recargar el combo de logos Picolargo
            CargarCatalogoLogosPicolargo();
        }

        /// <summary>
        /// Cuando un productor trae cajones LLENOS con logo Picolargo,
        /// se descuenta del inventario de vacíos Picolargo (porque son cajones
        /// que la empresa le había prestado).
        /// Retorna la cantidad que efectivamente se pudo descontar.
        /// </summary>
        private int DescontarCajonesVaciosPicolargoPorRetorno(
            int idProductor,
            string logo,
            int cantidadCajones,
            string folio,
            int idUsuario)
        {
            try
            {
                if (string.IsNullOrEmpty(logo) || !logo.ToUpper().Contains("PICOLARGO"))
                    return 0;

                if (cantidadCajones <= 0)
                    return 0;

                // 1) Consultar el registro actual del logo (lectura, no necesita transacción)
                string qSelect = @"
            SELECT id_cajon_vacio, cantidad
            FROM inventario_cajones_vacios_picolargo
            WHERE logo = @logo
              AND activo = true
            LIMIT 1";

                NpgsqlParameter[] selectParams = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo }
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(qSelect, selectParams);

                if (dt == null || dt.Rows.Count == 0)
                    return 0;

                int idCajonVacio = Convert.ToInt32(dt.Rows[0]["id_cajon_vacio"]);
                int cantidadActual = Convert.ToInt32(dt.Rows[0]["cantidad"]);

                if (idCajonVacio <= 0)
                    return 0;

                // 2) Calcular cuánto descontar (sin permitir negativos)
                int cantidadADescontar = Math.Min(cantidadCajones, cantidadActual);
                int nuevaCantidad = cantidadActual - cantidadADescontar;

                // 3) Actualizar SIN concatenar en observaciones (evita el error 22001)
                string qUpdate = @"
            UPDATE inventario_cajones_vacios_picolargo
            SET cantidad = @nueva,
                fecha_actualizacion = NOW(),
                actualizado_por = @usuario
            WHERE id_cajon_vacio = @id";

                NpgsqlParameter[] updateParams = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@nueva", NpgsqlTypes.NpgsqlDbType.Integer) { Value = nuevaCantidad },
            new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuario },
            new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idCajonVacio }
                };

                var commands = new List<(string, NpgsqlParameter[])>
        {
            (qUpdate, updateParams)
        };

                // 4) Registrar el retorno en una tabla de historial (opcional pero recomendado)
                // Si ya creaste prestamos_cajones_picolargo, aquí podrías registrar el retorno.
                // Por ahora solo actualizamos el inventario.

                if (!dbHelper.ExecuteInTransaction(commands, out string errorTx))
                {
                    System.Diagnostics.Debug.WriteLine($"Error al descontar cajones Picolargo: {errorTx}");
                    return 0;
                }

                return cantidadADescontar;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al descontar cajones Picolargo: {ex.Message}");
                return 0;
            }
        }

        private void btnRegistrarRetornoVentas_Click(object sender, EventArgs e)
        {
            using (var frm = new RegistrarRetornoVentasForm(
        idUsuarioActual, nombreUsuarioActual, connectionString))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    CargarCatalogoLogosPicolargo();
                }
            }
        }

        private void btn_edit_salida_venta_produccion_Click(object sender, EventArgs e)
        {
            if (grid_ordenes_salida.SelectedRows.Count == 0)
            {
                MetroMessageBox.Show(this, "Seleccione una orden de salida en el grid.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tab_grids.SelectedIndex = 3; // Cambiar a la pestaña de Órdenes de Salida
                return;
            }

            var drv = (DataRowView)grid_ordenes_salida.SelectedRows[0].DataBoundItem;
            int idOrden = Convert.ToInt32(drv["id_orden_salida"]);

            using (var frm = new EditarOrdenSalidaForm(
                idUsuarioActual, nombreUsuarioActual, connectionString, idOrden))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    CargarOrdenesSalidaRegistradas();
                    CargarEntradasDisponiblesOS();
                    CargarEntradas();
                    ActualizarGridPrincipal();
                }
            }
        }

        private void btn_delete_produccion_venta_Click(object sender, EventArgs e)
        {
            if (grid_ordenes_salida.SelectedRows.Count == 0)
            {
                MetroMessageBox.Show(this, "Seleccione una orden de salida en el grid.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var drv = (DataRowView)grid_ordenes_salida.SelectedRows[0].DataBoundItem;
            int idOrden = Convert.ToInt32(drv["id_orden_salida"]);
            string tipo = drv["tipo_salida"].ToString();
            string folio = drv["folio"].ToString();

            if (MetroMessageBox.Show(this,
                $"¿Eliminar la orden de salida?\n\nFolio: {folio}\nTipo: {tipo}\n\n" +
                "El inventario y los saldos se recalcularán.",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                List<(string, NpgsqlParameter[])> cmds = new List<(string, NpgsqlParameter[])>();

                // 1) Si es PRODUCCION, reversar el efecto Picolargo del detalle
                if (tipo == "PRODUCCION")
                {
                    string qDet = @"
                SELECT osd.logo, osd.cantidad_cajones
                FROM ordenes_salida_detalle osd
                WHERE osd.id_orden_salida = @id";

                    DataTable dtDet = dbHelper.ExecuteSelectQuery(qDet, new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idOrden }
                    });

                    if (dtDet != null)
                    {
                        foreach (DataRow r in dtDet.Rows)
                        {
                            string logo = r["logo"]?.ToString() ?? "";
                            int cant = Convert.ToInt32(r["cantidad_cajones"]);
                            if (!string.IsNullOrEmpty(logo) && logo.ToUpper().Contains("PICOLARGO") && cant > 0)
                            {
                                string qUpd = @"
                            UPDATE inventario_cajones_vacios_picolargo
                            SET cantidad = GREATEST(cantidad - @cant, 0),
                                fecha_actualizacion = NOW(),
                                actualizado_por = @usr
                            WHERE UPPER(logo) = UPPER(@logo) AND activo = true";

                                cmds.Add((qUpd, new NpgsqlParameter[]
                                {
                            new NpgsqlParameter("@cant", NpgsqlTypes.NpgsqlDbType.Integer){ Value = cant },
                            new NpgsqlParameter("@usr",  NpgsqlTypes.NpgsqlDbType.Integer){ Value = idUsuarioActual },
                            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar){ Value = logo }
                                }));
                            }
                        }
                    }
                }

                // 2) Borrar detalle y cabecera (hard delete)
                cmds.Add(("DELETE FROM ordenes_salida_detalle WHERE id_orden_salida = @id",
                    new NpgsqlParameter[] { new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idOrden } }));

                cmds.Add(("DELETE FROM ordenes_salida WHERE id_orden_salida = @id",
                    new NpgsqlParameter[] { new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idOrden } }));

                if (!dbHelper.ExecuteInTransaction(cmds, out string errorTx))
                {
                    MetroMessageBox.Show(this, $"Error al eliminar: {errorTx}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MetroMessageBox.Show(this, "✅ Orden eliminada correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarOrdenesSalidaRegistradas();
                CargarEntradasDisponiblesOS();
                CargarEntradas();
                ActualizarGridPrincipal();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MateriaPrimaEntradaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                Properties.Settings.Default.SplitterDistancia = splitContainerPrincipal.SplitterDistance;
                Properties.Settings.Default.Save();
            }
            catch { }
        }
        // ================================================================
        // POBLAR EL COMBO DE COLUMNAS SEGÚN LA PESTAÑA ACTIVA
        // ================================================================
        private void CargarColumnasComboFiltro()
        {
            try
            {
                cb_columna.Items.Clear();
                cb_columna.Items.Add("Todas las columnas"); // ✅ Opción por defecto

                DataGridView grid = ObtenerGridActivo();
                if (grid == null)
                {
                    cb_columna.SelectedIndex = 0;
                    return;
                }

                // ✅ Recorrer solo columnas visibles y con DataPropertyName válido
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    if (!col.Visible) continue;
                    if (string.IsNullOrEmpty(col.DataPropertyName)) continue;

                    // Usar el HeaderText para que sea amigable al usuario
                    string header = string.IsNullOrEmpty(col.HeaderText)
                        ? col.DataPropertyName
                        : col.HeaderText;

                    // Guardar el header y el DataPropertyName en el Tag del item
                    // usando un pequeño wrapper o simplemente el header (buscamos luego)
                    if (!cb_columna.Items.Contains(header))
                        cb_columna.Items.Add(header);
                }

                cb_columna.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al cargar columnas: {ex.Message}");
            }
        }

        /// <summary>
        /// Devuelve el grid de la pestaña activa de tab_grids.
        /// </summary>
        private DataGridView ObtenerGridActivo()
        {
            switch (tab_grids.SelectedIndex)
            {
                case 0: return gridEntradas;          // Entradas
                case 1: return gridSalidasMerma;      // Salida Merma
                case 2: return gridOrdenesSalida;     // Consulta de Órdenes
                case 3: return grid_ordenes_salida;   // Órdenes de salida registradas
                case 4: return grid_salida_vacios;    // Salida Vacíos Ajenos
                default: return null;
            }
        }

        /// <summary>
        /// Devuelve el DataPropertyName del grid activo a partir del HeaderText seleccionado.
        /// </summary>
        private string ObtenerDataPropertyDesdeHeader(DataGridView grid, string headerSeleccionado)
        {
            if (grid == null || string.IsNullOrEmpty(headerSeleccionado))
                return null;

            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (!col.Visible) continue;
                string header = string.IsNullOrEmpty(col.HeaderText)
                    ? col.DataPropertyName
                    : col.HeaderText;

                if (header == headerSeleccionado)
                    return col.DataPropertyName;
            }
            return null;
        }

        private void cb_columna_SelectedIndexChanged(object sender, EventArgs e)
        {
            // ✅ Reaplicar el filtro actual con la nueva columna
            if (txtBuscarGrid != null && !string.IsNullOrEmpty(txtBuscarGrid.Text))
            {
                txtBuscarGrid_TextChanged(txtBuscarGrid, EventArgs.Empty);
            }
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            try
            {
                // ✅ 1) Limpiar el texto de búsqueda sin disparar el filtrado a medias
                txtBuscarGrid.TextChanged -= txtBuscarGrid_TextChanged;
                txtBuscarGrid.Text = string.Empty;
                txtBuscarGrid.TextChanged += txtBuscarGrid_TextChanged;

                // ✅ 2) Regresar el combo a "Todas las columnas"
                if (cb_columna.Items.Count > 0)
                    cb_columna.SelectedIndex = 0;

                // ✅ 3) Restaurar el grid activo al DataTable completo (sin filtro)
                RestaurarGridActivoSinFiltro();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al limpiar filtros: {ex.Message}");
            }
        }
        /// <summary>
        /// Restaura el grid de la pestaña activa a su DataTable original (sin RowFilter).
        /// </summary>
        private void RestaurarGridActivoSinFiltro()
        {
            switch (tab_grids.SelectedIndex)
            {
                case 0:
                    RestaurarGrid(dtEntradas, gridEntradas);
                    break;

                case 1:
                    RestaurarGrid(dtSalidasMermaOriginal, gridSalidasMerma);
                    break;

                case 2:
                    RestaurarGrid(dtEntradasDisponiblesOS, gridOrdenesSalida);
                    break;

                case 3:
                    RestaurarGrid(dtOrdenesSalidaRegistradasOriginal, grid_ordenes_salida);
                    break;

                case 4:
                    RestaurarGrid(dtSalidaVaciosOriginal, grid_salida_vacios);
                    break;
            }
        }
        /// <summary>
        /// Limpia el RowFilter del DataView y reasigna el DataTable al grid.
        /// </summary>
        private void RestaurarGrid(DataTable dt, DataGridView grid)
        {
            if (dt == null || grid == null) return;

            // ✅ 1) Limpiar el filtro del DataView (esto es la clave)
            dt.DefaultView.RowFilter = string.Empty;

            // ✅ 2) Reasignar el DataTable al grid
            grid.DataSource = dt;

            // ✅ 3) Forzar refresco
            grid.Refresh();
        }

        // ================================================================
        // VER SALIDAS DE VACÍOS (AJENOS Y PICOLARGO) - Editar / Eliminar
        // ================================================================

        private void btn_ver_salidas_vacios_Click(object sender, EventArgs e)
        {
            try
            {
                using (var frm = new SalidasVaciosRegistradasForm(
                    idUsuarioActual,
                    nombreUsuarioActual,
                    connectionString))
                {
                    frm.ShowDialog(this);

                    // ✅ Refrescar los datos locales del formulario de MP
                    CargarCatalogoLogosPicolargo();
                    CargarSalidaVacios();
                    CargarOrdenesSalidaRegistradas();

                    // ✅ Refrescar el grid de Adeudos Industrial en Form1
                    Form owner = this.Owner;
                    while (owner != null)
                    {
                        if (owner is Form1 form1 && !form1.IsDisposed)
                        {
                            form1.RecargarAdeudosIndustrial();
                            break;
                        }
                        owner = owner.Owner;
                    }
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this,
                    $"Error al abrir el reporte de salidas de vacíos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ================================================================
        // EXPORTAR GRID A EXCEL (genérico)
        // ================================================================
        private void ExportarGridAExcel(DataGridView grid, string nombreArchivo, string titulo)
        {
            try
            {
                // ✅ 1. VALIDAR QUE HAYA DATOS
                if (grid == null || grid.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this, "No hay datos para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // ✅ 2. DIÁLOGO PARA GUARDAR
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Libro de Excel|*.xlsx",
                    Title = $"Exportar {titulo}",
                    FileName = $"{nombreArchivo}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                ExcelPackage.License.SetNonCommercialPersonal("AlmacenExport");

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Reporte");

                    // ===== TÍTULO =====
                    worksheet.Cells["A1"].Value = $"📊 {titulo}";
                    worksheet.Cells["A1:F1"].Merge = true;
                    worksheet.Cells["A1"].Style.Font.Size = 16;
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                    worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Row(1).Height = 35;

                    // ===== SUBTÍTULO =====
                    worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Usuario: {nombreUsuarioActual}";
                    worksheet.Cells["A2:F2"].Merge = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.Font.Italic = true;
                    worksheet.Row(2).Height = 20;

                    // ===== OBTENER COLUMNAS VISIBLES =====
                    var columnasVisibles = new List<DataGridViewColumn>();
                    foreach (DataGridViewColumn col in grid.Columns)
                    {
                        if (col.Visible)
                            columnasVisibles.Add(col);
                    }

                    if (columnasVisibles.Count == 0)
                    {
                        MetroMessageBox.Show(this, "No hay columnas visibles para exportar.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // ===== ENCABEZADOS =====
                    int rowHeader = 4;
                    for (int i = 0; i < columnasVisibles.Count; i++)
                    {
                        var cell = worksheet.Cells[rowHeader, i + 1];
                        cell.Value = columnasVisibles[i].HeaderText;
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

                    // ===== DATOS =====
                    DataTable dt = null;
                    if (grid.DataSource is DataTable dataTable)
                        dt = dataTable;
                    else if (grid.DataSource is DataView dataView)
                        dt = dataView.ToTable();
                    else if (grid.DataSource is BindingSource bs && bs.DataSource is DataTable bsTable)
                        dt = bsTable;

                    if (dt == null || dt.Rows.Count == 0)
                    {
                        MetroMessageBox.Show(this, "No se pudieron obtener los datos del grid.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    int rowData = rowHeader + 1;

                    foreach (DataRow dataRow in dt.Rows)
                    {
                        for (int i = 0; i < columnasVisibles.Count; i++)
                        {
                            var cell = worksheet.Cells[rowData, i + 1];

                            string propertyName = columnasVisibles[i].DataPropertyName;
                            if (string.IsNullOrEmpty(propertyName))
                                propertyName = columnasVisibles[i].Name;

                            object valor = null;

                            if (dt.Columns.Contains(propertyName))
                                valor = dataRow[propertyName];
                            else if (dt.Columns.Contains(columnasVisibles[i].Name))
                                valor = dataRow[columnasVisibles[i].Name];

                            // ===== FORMATEAR Y ESCRIBIR =====
                            if (valor == null || valor == DBNull.Value)
                            {
                                cell.Value = "";
                            }
                            else if (valor is int intVal)
                            {
                                cell.Value = intVal;
                                cell.Style.Numberformat.Format = "#,##0";
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }
                            else if (valor is long longVal)
                            {
                                cell.Value = longVal;
                                cell.Style.Numberformat.Format = "#,##0";
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }
                            else if (valor is decimal decVal)
                            {
                                cell.Value = decVal;
                                cell.Style.Numberformat.Format = "#,##0.00";
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }
                            else if (valor is double dblVal)
                            {
                                cell.Value = dblVal;
                                cell.Style.Numberformat.Format = "#,##0.00";
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }
                            else if (valor is DateTime fecha)
                            {
                                cell.Value = fecha;
                                cell.Style.Numberformat.Format = "dd/MM/yyyy";
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }
                            else
                            {
                                cell.Value = valor.ToString();

                                if (i == 0)
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                                else
                                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            }

                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        // ✅ RESALTAR FILA DE TOTALES
                        string primerValor = dataRow[0]?.ToString() ?? "";
                        if (primerValor.Contains("TOTAL GENERAL") || primerValor.Contains("Total:"))
                        {
                            for (int i = 0; i < columnasVisibles.Count; i++)
                            {
                                var cell = worksheet.Cells[rowData, i + 1];
                                cell.Style.Font.Bold = true;
                                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 200));
                                cell.Style.Font.Color.SetColor(Color.DarkBlue);
                            }
                        }

                        rowData++;
                    }

                    // ===== AJUSTAR COLUMNAS Y CONGELAR ENCABEZADO =====
                    worksheet.Cells.AutoFitColumns();
                    worksheet.View.FreezePanes(rowHeader + 1, 1);

                    // ===== FIRMA =====
                    int rowFirma = rowData + 2;
                    worksheet.Cells[$"A{rowFirma}"].Value = $"Generado por: {nombreUsuarioActual} | {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                    worksheet.Cells[$"A{rowFirma}:F{rowFirma}"].Merge = true;
                    worksheet.Cells[$"A{rowFirma}"].Style.Font.Italic = true;
                    worksheet.Cells[$"A{rowFirma}"].Style.Font.Size = 9;

                    package.SaveAs(new FileInfo(saveFileDialog.FileName));
                }

                MetroMessageBox.Show(this, $"✅ {titulo} exportado correctamente a Excel.",
                    "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // EXPORTAR A EXCEL EL GRID DE LA PESTAÑA ACTIVA
        // ================================================================
        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (tab_grids.SelectedIndex < 0)
                {
                    MetroMessageBox.Show(this, "Seleccione una pestaña válida para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                switch (tab_grids.SelectedIndex)
                {
                    // ===== PESTAÑA 0: ENTRADAS =====
                    case 0:
                        if (gridEntradas.Rows.Count == 0)
                        {
                            MetroMessageBox.Show(this, "No hay datos en 'Entradas' para exportar.",
                                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        ExportarGridAExcel(gridEntradas, "Entradas_MP", "Entradas de Materia Prima");
                        break;

                    // ===== PESTAÑA 1: SALIDA MERMA =====
                    case 1:
                        if (gridSalidasMerma.Rows.Count == 0)
                        {
                            MetroMessageBox.Show(this, "No hay datos en 'Salida Merma' para exportar.",
                                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        ExportarGridAExcel(gridSalidasMerma, "Salidas_Merma", "Salidas de Merma");
                        break;

                    // ===== PESTAÑA 2: CONSULTA DE ÓRDENES (lotes disponibles) =====
                    case 2:
                        if (gridOrdenesSalida.Rows.Count == 0)
                        {
                            MetroMessageBox.Show(this, "No hay datos en 'Consulta de Órdenes' para exportar.",
                                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        ExportarGridAExcel(gridOrdenesSalida, "Lotes_Disponibles", "Lotes Disponibles para Salida");
                        break;

                    // ===== PESTAÑA 3: ÓRDENES DE SALIDA REGISTRADAS =====
                    case 3:
                        if (grid_ordenes_salida.Rows.Count == 0)
                        {
                            MetroMessageBox.Show(this, "No hay datos en 'Órdenes de Salida' para exportar.",
                                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        ExportarGridAExcel(grid_ordenes_salida, "Ordenes_Salida_Registradas", "Órdenes de Salida Registradas");
                        break;

                    // ===== PESTAÑA 4: SALIDA VACÍOS AJENOS =====
                    case 4:
                        if (grid_salida_vacios.Rows.Count == 0)
                        {
                            MetroMessageBox.Show(this, "No hay datos en 'Salida Vacíos Ajenos' para exportar.",
                                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        ExportarGridAExcel(grid_salida_vacios, "Salida_Vacios_Ajenos", "Saldo de Vacíos Ajenos");
                        break;

                    default:
                        MetroMessageBox.Show(this, "Seleccione una pestaña válida para exportar.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ================================================================
        // CONFIRMAR CAMBIO DE MODO (PRODUCCION / VENTAS / VACIOS)
        // ================================================================
        /// <summary>
        /// Si hay detalle en la orden, pregunta al usuario si desea limpiarlo
        /// antes de cambiar de modo. Devuelve true si el usuario acepta.
        /// </summary>
        private bool ConfirmarCambioDeModo()
        {
            if (dtDetalleOrden == null || dtDetalleOrden.Rows.Count == 0)
                return true; // No hay nada que limpiar

            var result = MetroMessageBox.Show(this,
                "⚠️ Ya tiene lotes agregados al detalle.\n\n" +
                "Si cambia de tipo de salida, el detalle se limpiará y los saldos " +
                "en vivo se restaurarán.\n\n" +
                "¿Desea continuar?",
                "Cambiar tipo de salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return false;

            // Limpiar detalle
            dtDetalleOrden.Rows.Clear();
            gridDetalleOrden.DataSource = dtDetalleOrden;
            ActualizarTotalesOS();
            ActualizarVisibilidadBotonesOS();

            // Restaurar saldos en vivo
            RecalcularSaldosEnVivo();

            return true;
        }

        private void btnRegistrarEntradaVacios_Click(object sender, EventArgs e)
        {
            using (var frm = new EntradaVaciosPicolargoForm(
                idUsuarioActual, nombreUsuarioActual, connectionString))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    // Refrescar catálogos y grids que dependan de cajones Picolargo
                    CargarCatalogoLogosPicolargo();
                    CargarSalidaVacios();
                    CargarOrdenesSalidaRegistradas();

                    // Refrescar el Form1 (adeudos industriales)
                    Form owner = this.Owner;
                    while (owner != null)
                    {
                        if (owner is Form1 form1 && !form1.IsDisposed)
                        {
                            form1.RecargarAdeudosIndustrial();
                            break;
                        }
                        owner = owner.Owner;
                    }
                }
            }
        }

        private void btn_reporte_adeudo_picolargo_Click(object sender, EventArgs e)
        {
            try
            {
                using (var frm = new ReporteAdeudoPicolargoForm(
                    idUsuarioActual,
                    nombreUsuarioActual,
                    connectionString))
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this,
                    $"Error al abrir el reporte de adeudo Picolargo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}