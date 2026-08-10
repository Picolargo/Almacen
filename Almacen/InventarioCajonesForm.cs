using MetroFramework;
using MetroFramework.Forms;
using Npgsql;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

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
        private bool isEditMode = false;

        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public InventarioCajonesForm(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();

            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.Resizable = false;

            ConfigurarEstilos();
            CargarCatalogos();
            CargarInventario();
            CargarEntradasDisponibles();
            LimpiarCamposEntrada();
            LimpiarCamposSalida();
            ConfigurarToolTips();

            // ✅ ASIGNAR folios iniciales (los métodos ahora retornan string)
            //txtFolioEntrada.Text = GenerarFolioEntrada();
            //txtFolioSalida.Text = GenerarFolioSalida();
        }

        // ================================================================
        // CONFIGURACIÓN
        // ================================================================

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
            cmbTipoEntrada.SelectedIndex = -1;
            cmbAlmacenamientoEntrada.SelectedIndex = -1;
            cmbVariedadEntrada.SelectedIndex = -1;
            cmbChoferEntrada.SelectedIndex = -1;
            cmbProductorEntrada.SelectedIndex = -1;
            cmbChoferSalida.SelectedIndex = -1;

            // Deshabilitar botones de salida inicialmente
            btnRegistrarSalida.Enabled = false;
            nudCantidadSalida.Enabled = false;
            cmbChoferSalida.Enabled = false;
            txtDestinoSalida.Enabled = false;
            txtProcedenciaSalida.Enabled = false;
            txtObservacionesSalida.Enabled = false;
            txtFolioSalida.Enabled = false;
        }

        private void ConfigurarToolTips()
        {
            toolTip.SetToolTip(btnRegistrarEntrada, "Registrar una nueva entrada de cajones");
            toolTip.SetToolTip(btnRegistrarSalida, "Registrar una salida de cajones");
            toolTip.SetToolTip(btnSeleccionarEntrada, "Seleccionar la entrada de origen para la salida");
            toolTip.SetToolTip(btnLimpiar, "Limpiar los campos del formulario");
            toolTip.SetToolTip(btnExportarExcel, "Exportar a Excel");
            toolTip.SetToolTip(btnEditar, "Editar el movimiento seleccionado");
            toolTip.SetToolTip(btnEliminar, "Eliminar el movimiento seleccionado");
        }

        // ================================================================
        // GENERAR FOLIOS (RETORNAN STRING)
        // ================================================================

        //private string GenerarFolioEntrada()
        //{
        //    try
        //    {
        //        string query = "SELECT COALESCE(MAX(CAST(SUBSTRING(folio FROM 4) AS INTEGER)), 0) + 1 " +
        //                       "FROM inventario_cajones WHERE folio LIKE 'ENT-%'";
        //        int nextId = dbHelper.ExecuteScalarInt(query);
        //        return $"ENT-{nextId:D4}";
        //    }
        //    catch
        //    {
        //        return $"ENT-0001";
        //    }
        //}

        //private string GenerarFolioSalida()
        //{
        //    try
        //    {
        //        string query = "SELECT COALESCE(MAX(CAST(SUBSTRING(folio FROM 4) AS INTEGER)), 0) + 1 " +
        //                       "FROM inventario_cajones WHERE folio LIKE 'SAL-%'";
        //        int nextId = dbHelper.ExecuteScalarInt(query);
        //        return $"SAL-{nextId:D4}";
        //    }
        //    catch
        //    {
        //        return $"SAL-0001";
        //    }
        //}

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
                cmbChoferSalida.DataSource = dtChoferes.Copy();
                cmbChoferSalida.DisplayMember = "nombre";
                cmbChoferSalida.ValueMember = "id_chofer";
                cmbChoferSalida.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar catálogos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // CARGAR ENTRADAS DISPONIBLES PARA SALIDAS
        // ================================================================

        private void CargarEntradasDisponibles()
        {
            try
            {
                // ✅ Asegurar que la consulta incluya id_productor
                string query = @"
            SELECT 
                id_entrada,
                fecha,
                folio,
                id_productor,           -- ✅ COLUMNA OBLIGATORIA
                productor,
                logo,
                tipo_almacenamiento,
                entrada_llenos,
                entrada_vacios,
                saldo_llenos,
                saldo_vacios,
                total_disponible,
                tipo_cajon,
                tipo_entrada_original
            FROM v_entradas_disponibles
            ORDER BY fecha DESC";

                dtEntradasDisponibles = dbHelper.ExecuteSelectQuery(query);

                // ✅ DEBUG - Mostrar las columnas disponibles
                if (dtEntradasDisponibles != null)
                {
                    string columnas = "";
                    foreach (DataColumn col in dtEntradasDisponibles.Columns)
                    {
                        columnas += col.ColumnName + ", ";
                    }
                    // Esto te ayudará a depurar
                    System.Diagnostics.Debug.WriteLine("Columnas disponibles: " + columnas);
                }

                if (dtEntradasDisponibles != null && dtEntradasDisponibles.Rows.Count > 0)
                {
                    gridEntradasDisponibles.DataSource = dtEntradasDisponibles;
                    ConfigurarColumnasGridEntradas();
                    gridEntradasDisponibles.Visible = true;
                    lblEntradasDisponibles.Visible = true;
                    btnSeleccionarEntrada.Visible = true;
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
                ("fecha", "Fecha", "fecha", 8, true),
                ("folio", "Folio", "folio", 8, true),
                ("productor", "Productor", "productor", 12, true),
                ("logo", "Logo", "logo", 10, true),
                ("tipo_almacenamiento", "Tipo", "tipo_almacenamiento", 8, true),
                ("entrada_llenos", "Ent. Llenos", "entrada_llenos", 6, true),
                ("entrada_vacios", "Ent. Vacíos", "entrada_vacios", 6, true),
                ("saldo_llenos", "Saldo Llenos", "saldo_llenos", 6, true),
                ("saldo_vacios", "Saldo Vacíos", "saldo_vacios", 6, true),
                ("total_disponible", "Total", "total_disponible", 6, true),
                ("tipo_cajon", "Tipo", "tipo_cajon", 8, true),
                ("tipo_entrada_original", "Original", "tipo_entrada_original", 6, true)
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

                    if (col.name.Contains("llenos") || col.name.Contains("vacios") ||
                        col.name.Contains("disponible") || col.name.Contains("total"))
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    gridEntradasDisponibles.Columns.Add(column);
                }
            }
        }

        // ================================================================
        // CARGA DE MOVIMIENTOS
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
                        logo,
                        tipo_almacenamiento,
                        tipo_movimiento,
                        entrada_llenos,
                        salida_llenos,
                        entrada_vacios,
                        salida_vacios,
                        tipo_cajon,
                        movimiento_descripcion,
                        cantidad,
                        destino,
                        procedencia,
                        chofer,
                        observaciones,
                        fecha_registro,
                        folio_origen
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
                    OcultarColumnaSiExiste("origen_llenos");
                    OcultarColumnaSiExiste("origen_vacios");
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
                ("fecha", "Fecha", "fecha", 8, true),
                ("folio", "Folio", "folio", 8, true),
                ("productor", "Productor", "productor", 12, true),
                ("logo", "Logo", "logo", 10, true),
                ("tipo_almacenamiento", "Tipo", "tipo_almacenamiento", 8, true),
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

                    if (col.name.Contains("llenos") || col.name.Contains("vacios") ||
                        col.name.Contains("cantidad"))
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

        // ================================================================
        // REGISTRAR ENTRADA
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
                string almacenamiento = cmbAlmacenamientoEntrada.SelectedItem?.ToString() ?? "";
                string logo = txtLogoEntrada.Text.Trim();
                int idVariedad = cmbVariedadEntrada.SelectedIndex >= 0 ? Convert.ToInt32(cmbVariedadEntrada.SelectedValue) : 0;
                int idChofer = cmbChoferEntrada.SelectedIndex >= 0 ? Convert.ToInt32(cmbChoferEntrada.SelectedValue) : 0;
                string chofer = cmbChoferEntrada.Text.Trim();
                string destino = txtDestinoEntrada.Text.Trim();
                string procedencia = txtProcedenciaEntrada.Text.Trim();
                string observaciones = txtObservacionesEntrada.Text.Trim();
                int cantidad = (int)nudCantidadEntrada.Value;

                // Determinar tipo de entrada
                int entradaLlenos = 0, entradaVacios = 0;
                if (tipoEntrada == "LLENOS")
                    entradaLlenos = cantidad;
                else
                    entradaVacios = cantidad;

                bool esPrestamo = EsPrestamo(logo);

                string query = @"
                    INSERT INTO inventario_cajones (
                        fecha, folio, id_productor, logo, tipo_almacenamiento,
                        id_variedad, id_chofer, nombre_chofer, destino, procedencia,
                        observaciones, registrado_por, tipo_movimiento,
                        entrada_llenos, entrada_vacios, es_prestamo
                    ) VALUES (
                        @fecha, @folio, @id_productor, @logo, @tipo_almacenamiento,
                        @id_variedad, @id_chofer, @nombre_chofer, @destino, @procedencia,
                        @observaciones, @registrado_por, 'ENTRADA',
                        @entrada_llenos, @entrada_vacios, @es_prestamo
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
                    new NpgsqlParameter("@entrada_llenos", NpgsqlTypes.NpgsqlDbType.Integer) { Value = entradaLlenos },
                    new NpgsqlParameter("@entrada_vacios", NpgsqlTypes.NpgsqlDbType.Integer) { Value = entradaVacios },
                    new NpgsqlParameter("@es_prestamo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = esPrestamo }
                };

                int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                if (filasAfectadas > 0)
                {
                    MetroMessageBox.Show(this,
                        $"✅ Entrada registrada correctamente.\n\n" +
                        $"📋 Folio: {folio}\n" +
                        $"📦 Tipo: {tipoEntrada}\n" +
                        $"📊 Cantidad: {cantidad}",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarInventario();
                    CargarEntradasDisponibles();
                    LimpiarCamposEntrada();
                    //txtFolioEntrada.Text = GenerarFolioEntrada(); // ✅ ASIGNAR nuevo folio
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
                //txtFolioEntrada.Text = GenerarFolioEntrada(); // ✅ Generar nuevo folio
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al registrar entrada: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // REGISTRAR SALIDA (CON TODOS LOS CAMPOS)
        // ================================================================

        private void RegistrarSalida()
        {
            try
            {
                if (!ValidarCamposSalida())
                    return;

                // Obtener datos de la entrada seleccionada
                DataRowView drv = entradaOrigenSeleccionada;
                int idEntrada = Convert.ToInt32(drv["id_entrada"]);

                // ✅ USAR id_productor (ahora existe en la consulta)
                int idProductor = Convert.ToInt32(drv["id_productor"]);

                string logo = drv["logo"].ToString();
                string tipoAlmacenamiento = drv["tipo_almacenamiento"].ToString();
                string tipoEntradaOriginal = drv["tipo_entrada_original"].ToString();
                int cantidadSalida = (int)nudCantidadSalida.Value;

                // Verificar disponibilidad
                int saldoLlenos = Convert.ToInt32(drv["saldo_llenos"]);
                int saldoVacios = Convert.ToInt32(drv["saldo_vacios"]);

                // ================================================================
                // LÓGICA DE SALIDA AUTOMÁTICA
                // ================================================================
                int salidaLlenos = 0, salidaVacios = 0;
                string tipoSalida = "";

                if (tipoEntradaOriginal == "LLENOS")
                {
                    if (cantidadSalida > saldoLlenos)
                    {
                        MetroMessageBox.Show(this,
                            $"❌ No hay suficientes cajones LLENOS disponibles.\n\n" +
                            $"📦 Disponibles: {saldoLlenos}\n" +
                            $"📋 Solicitados: {cantidadSalida}\n\n" +
                            $"💡 Esta entrada es de tipo LLENOS, por lo que la salida será de VACIOS.",
                            "Inventario Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    salidaVacios = cantidadSalida;
                    tipoSalida = "VACIOS";
                }
                else if (tipoEntradaOriginal == "VACIOS")
                {
                    if (cantidadSalida > saldoVacios)
                    {
                        MetroMessageBox.Show(this,
                            $"❌ No hay suficientes cajones VACIOS disponibles.\n\n" +
                            $"📦 Disponibles: {saldoVacios}\n" +
                            $"📋 Solicitados: {cantidadSalida}\n\n" +
                            $"💡 Esta entrada es de tipo VACIOS, por lo que la salida será de LLENOS.",
                            "Inventario Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    salidaLlenos = cantidadSalida;
                    tipoSalida = "LLENOS";
                }
                else
                {
                    MetroMessageBox.Show(this, "Tipo de entrada no reconocido.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ================================================================
                // OBTENER DATOS DE LA SALIDA
                // ================================================================
                string folioSalida = txtFolioSalida.Text.Trim();
                int idChoferSalida = cmbChoferSalida.SelectedIndex >= 0 ? Convert.ToInt32(cmbChoferSalida.SelectedValue) : 0;
                string nombreChoferSalida = cmbChoferSalida.Text.Trim();
                string destinoSalida = txtDestinoSalida.Text.Trim();
                string procedenciaSalida = txtProcedenciaSalida.Text.Trim();
                string observacionesSalida = txtObservacionesSalida.Text.Trim();

                bool esPrestamo = EsPrestamo(logo);

                // ================================================================
                // REGISTRAR SALIDA
                // ================================================================
                string query = @"
            INSERT INTO inventario_cajones (
                fecha, folio, id_productor, logo, tipo_almacenamiento,
                id_chofer, nombre_chofer, destino, procedencia,
                observaciones, registrado_por, tipo_movimiento,
                salida_llenos, salida_vacios, es_prestamo,
                id_entrada_origen
            ) VALUES (
                @fecha, @folio, @id_productor, @logo, @tipo_almacenamiento,
                @id_chofer, @nombre_chofer, @destino, @procedencia,
                @observaciones, @registrado_por, 'SALIDA',
                @salida_llenos, @salida_vacios, @es_prestamo,
                @id_entrada_origen
            )";

                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
            new NpgsqlParameter("@fecha", NpgsqlTypes.NpgsqlDbType.Date) { Value = DateTime.Now.Date },
            new NpgsqlParameter("@folio", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = folioSalida },
            new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProductor },
            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo },
            new NpgsqlParameter("@tipo_almacenamiento", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = tipoAlmacenamiento },
            new NpgsqlParameter("@id_chofer", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idChoferSalida > 0 ? (object)idChoferSalida : DBNull.Value },
            new NpgsqlParameter("@nombre_chofer", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(nombreChoferSalida) ? (object)DBNull.Value : nombreChoferSalida },
            new NpgsqlParameter("@destino", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(destinoSalida) ? (object)DBNull.Value : destinoSalida },
            new NpgsqlParameter("@procedencia", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(procedenciaSalida) ? (object)DBNull.Value : procedenciaSalida },
            new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(observacionesSalida) ? (object)DBNull.Value : observacionesSalida },
            new NpgsqlParameter("@registrado_por", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
            new NpgsqlParameter("@salida_llenos", NpgsqlTypes.NpgsqlDbType.Integer) { Value = salidaLlenos },
            new NpgsqlParameter("@salida_vacios", NpgsqlTypes.NpgsqlDbType.Integer) { Value = salidaVacios },
            new NpgsqlParameter("@es_prestamo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = esPrestamo },
            new NpgsqlParameter("@id_entrada_origen", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEntrada }
                };

                int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                if (filasAfectadas > 0)
                {
                    MetroMessageBox.Show(this,
                        $"✅ Salida registrada correctamente.\n\n" +
                        $"📋 Folio: {folioSalida}\n" +
                        $"📦 Tipo de salida: {tipoSalida}\n" +
                        $"📊 Cantidad: {cantidadSalida}\n" +
                        $"🚗 Chofer: {nombreChoferSalida}\n" +
                        $"📍 Destino: {destinoSalida}\n" +
                        $"📌 Procedencia: {procedenciaSalida}",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarInventario();
                    CargarEntradasDisponibles();
                    LimpiarCamposSalida();
                    LimpiarSeleccionEntrada();
                    //txtFolioSalida.Text = GenerarFolioSalida();
                }
                else
                {
                    MetroMessageBox.Show(this, "No se pudo registrar la salida.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MetroMessageBox.Show(this,
                    "❌ El folio de salida ya existe.\n\n" +
                    "El sistema generará un nuevo folio automáticamente.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //txtFolioSalida.Text = GenerarFolioSalida();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al registrar salida: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // SELECCIONAR ENTRADA ORIGEN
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
                int saldoLlenos = Convert.ToInt32(entradaOrigenSeleccionada["saldo_llenos"]);
                int saldoVacios = Convert.ToInt32(entradaOrigenSeleccionada["saldo_vacios"]);
                int totalDisponible = Convert.ToInt32(entradaOrigenSeleccionada["total_disponible"]);
                string tipoCajon = entradaOrigenSeleccionada["tipo_cajon"].ToString();
                string tipoEntradaOriginal = entradaOrigenSeleccionada["tipo_entrada_original"].ToString();

                // Determinar qué tipo de salida será automática
                string tipoSalidaAuto = tipoEntradaOriginal == "LLENOS" ? "VACIOS" : "LLENOS";

                // Mostrar información de la entrada seleccionada
                lblEntradaSeleccionada.Text =
                    $"✅ Entrada: {folio} | {productor} | {logo} | {tipo} | " +
                    $"Llenos: {saldoLlenos} | Vacíos: {saldoVacios} | Total: {totalDisponible} | {tipoCajon}";
                lblEntradaSeleccionada.ForeColor = Color.Green;
                lblEntradaSeleccionada.Visible = true;

                // Actualizar el máximo de la cantidad según lo disponible
                nudCantidadSalida.Maximum = totalDisponible;
                nudCantidadSalida.Value = 0;

                // ✅ Pre-cargar datos de la salida (ASIGNAR el valor retornado)
                //txtFolioSalida.Text = GenerarFolioSalida();
                cmbChoferSalida.SelectedIndex = -1;
                cmbChoferSalida.Text = "";
                txtDestinoSalida.Clear();
                txtProcedenciaSalida.Clear();
                txtObservacionesSalida.Clear();

                // Habilitar controles de salida
                btnRegistrarSalida.Enabled = true;
                nudCantidadSalida.Enabled = true;
                cmbChoferSalida.Enabled = true;
                txtDestinoSalida.Enabled = true;
                txtProcedenciaSalida.Enabled = true;
                txtObservacionesSalida.Enabled = true;
                txtFolioSalida.Enabled = true;

                // Enfocar el campo de cantidad
                nudCantidadSalida.Focus();

                MetroMessageBox.Show(this,
                    $"✅ Entrada seleccionada correctamente.\n\n" +
                    $"📋 Folio: {folio}\n" +
                    $"👤 Productor: {productor}\n" +
                    $"🏷️ Logo: {logo}\n" +
                    $"📊 Llenos disponibles: {saldoLlenos}\n" +
                    $"📊 Vacíos disponibles: {saldoVacios}\n" +
                    $"📊 Total disponible: {totalDisponible}\n" +
                    $"📌 Tipo: {tipoCajon}\n\n" +
                    $"⚠️ La salida será automáticamente de tipo: {tipoSalidaAuto}\n\n" +
                    "Ingrese los datos de la salida y confirme.",
                    "Selección Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

            if (cmbAlmacenamientoEntrada.SelectedIndex < 0)
            {
                MetroMessageBox.Show(this, "Seleccione el tipo de almacenamiento.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbAlmacenamientoEntrada.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLogoEntrada.Text))
            {
                MetroMessageBox.Show(this, "El logo es obligatorio.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLogoEntrada.Focus();
                return false;
            }

            if (cmbVariedadEntrada.SelectedIndex < 0)
            {
                MetroMessageBox.Show(this, "Seleccione una variedad.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbVariedadEntrada.Focus();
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
            if (idEntradaOrigenSeleccionada <= 0)
            {
                MetroMessageBox.Show(this,
                    "❌ Debe seleccionar una entrada de origen.\n\n" +
                    "Seleccione una entrada del grid de 'Entradas Disponibles' y presione 'Seleccionar Entrada'.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (nudCantidadSalida.Value <= 0)
            {
                MetroMessageBox.Show(this, "La cantidad de salida debe ser mayor a 0.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudCantidadSalida.Focus();
                return false;
            }

            if (cmbChoferSalida.SelectedIndex < 0 && string.IsNullOrWhiteSpace(cmbChoferSalida.Text))
            {
                MetroMessageBox.Show(this, "Seleccione o ingrese un chofer para la salida.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbChoferSalida.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDestinoSalida.Text))
            {
                MetroMessageBox.Show(this, "El destino de la salida es obligatorio.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDestinoSalida.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProcedenciaSalida.Text))
            {
                MetroMessageBox.Show(this, "La procedencia de la salida es obligatoria.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProcedenciaSalida.Focus();
                return false;
            }

            return true;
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
            txtLogoEntrada.Clear();
            cmbVariedadEntrada.SelectedIndex = -1;
            cmbChoferEntrada.SelectedIndex = -1;
            cmbChoferEntrada.Text = "";
            txtDestinoEntrada.Clear();
            txtProcedenciaEntrada.Clear();
            txtObservacionesEntrada.Clear();
            nudCantidadEntrada.Value = 0;
            txtFolioEntrada.Text = string.Empty;
            //txtFolioEntrada.Text = GenerarFolioEntrada(); // ✅ ASIGNAR nuevo folio
        }

        private void LimpiarCamposSalida()
        {
            //txtFolioSalida.Text = GenerarFolioSalida(); // ✅ ASIGNAR nuevo folio
            txtFolioSalida.Text = string.Empty;
            cmbChoferSalida.SelectedIndex = -1;
            cmbChoferSalida.Text = "";
            txtDestinoSalida.Clear();
            txtProcedenciaSalida.Clear();
            txtObservacionesSalida.Clear();
            nudCantidadSalida.Value = 0;
            nudCantidadSalida.Maximum = 99999;

            // Deshabilitar controles de salida
            btnRegistrarSalida.Enabled = false;
            nudCantidadSalida.Enabled = false;
            cmbChoferSalida.Enabled = false;
            txtDestinoSalida.Enabled = false;
            txtProcedenciaSalida.Enabled = false;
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
            nudCantidadSalida.Maximum = 99999;
        }

        // ================================================================
        // EVENTOS DE BOTONES
        // ================================================================

        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            RegistrarEntrada();
        }

        private void btnRegistrarSalida_Click(object sender, EventArgs e)
        {
            RegistrarSalida();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCamposEntrada();
            LimpiarCamposSalida();
            LimpiarSeleccionEntrada();
            gridMovimientos.ClearSelection();
            gridEntradasDisponibles.ClearSelection();
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            ExportarExcel();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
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
                saveFileDialog.FileName = $"InventarioCajones_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("InventarioCajones");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Movimientos");

                        // Título
                        worksheet.Cells["A1"].Value = "📦 INVENTARIO DE CAJONES - MOVIMIENTOS";
                        worksheet.Cells["A1:O1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 16;
                        worksheet.Cells["A1"].Style.Font.Bold = true;

                        // Encabezados
                        string[] headers = {
                            "Fecha", "Folio", "Productor", "Logo", "Tipo",
                            "Movimiento", "Cantidad", "Tipo Cajón", "Destino",
                            "Procedencia", "Chofer", "Observaciones", "Registro", "Folio Origen"
                        };

                        string[] properties = {
                            "fecha", "folio", "productor", "logo", "tipo_almacenamiento",
                            "movimiento_descripcion", "cantidad", "tipo_cajon", "destino",
                            "procedencia", "chofer", "observaciones", "fecha_registro", "folio_origen"
                        };

                        int rowHeader = 3;
                        for (int i = 0; i < headers.Length; i++)
                        {
                            var cell = worksheet.Cells[rowHeader, i + 1];
                            cell.Value = headers[i];
                            cell.Style.Font.Bold = true;
                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            cell.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        // Datos
                        int rowData = rowHeader + 1;
                        DataTable dt = (DataTable)gridMovimientos.DataSource;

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
                                        if (value is DateTime)
                                            cell.Value = Convert.ToDateTime(value);
                                        else if (value is int || value is decimal)
                                            cell.Value = value;
                                        else
                                            cell.Value = value.ToString();
                                    }
                                    cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                }
                                rowData++;
                            }
                        }

                        worksheet.Cells.AutoFitColumns();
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
                btnEditar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (gridMovimientos.SelectedRows.Count == 0)
            {
                MetroMessageBox.Show(this, "Seleccione un movimiento para editar.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MetroMessageBox.Show(this,
                "Funcionalidad de edición en desarrollo.\n\n" +
                "Para modificar un movimiento, debe eliminarlo y registrarlo nuevamente.",
                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                // Verificar si es una entrada que tiene salidas asociadas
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

                string query = "DELETE FROM inventario_cajones WHERE id_inventario = @id";
                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idMovimiento }
                };

                int filas = dbHelper.ExecuteNonQuery(query, parameters);

                if (filas > 0)
                {
                    MetroMessageBox.Show(this, "✅ Movimiento eliminado correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarInventario();
                    CargarEntradasDisponibles();
                }
                else
                {
                    MetroMessageBox.Show(this, "No se pudo eliminar el movimiento.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}