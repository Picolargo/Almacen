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
        private DataTable dtEntradas;
        private ToolTip toolTip = new ToolTip();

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

            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.Resizable = false;

            ConfigurarEstilos();
            CargarCatalogos();
            CargarEntradas();
            LimpiarCampos();
            ConfigurarToolTips();
            ConfigurarEventosCalculo();

            // Ocultar campos que no son visibles inicialmente
            cmbTipoAlmacenamiento.Visible = false;
            lblTipoAlmacenamiento.Visible = false;
        }

        // ================================================================
        // CONFIGURACIÓN
        // ================================================================
        private void ConfigurarEstilos()
        {
            this.Style = MetroFramework.MetroColorStyle.Green;
            this.Theme = MetroFramework.MetroThemeStyle.Light;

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
            txtPesoPromedio.ReadOnly = true;
            txtDiferenciaKg.ReadOnly = true;
            txtEtiqueta.ReadOnly = true;

            dtpFechaEntrada.Value = DateTime.Now;
            cmbSemaforo.SelectedIndex = 0;
            cmbTamanio.SelectedIndex = -1;
            cmbSugerencia.SelectedIndex = -1;
            cmbTipoAlmacenamiento.SelectedIndex = -1;
        }

        private void ConfigurarToolTips()
        {
            toolTip.SetToolTip(txtBuscar, "Buscar por lote, productor, trailer o logo");
            toolTip.SetToolTip(btnFiltrar, "Aplicar filtros de búsqueda");
            toolTip.SetToolTip(btnLimpiarFiltros, "Limpiar todos los filtros");
            toolTip.SetToolTip(btnNuevo, "Crear un nuevo registro de entrada");
            toolTip.SetToolTip(btnGuardar, "Guardar los cambios");
            toolTip.SetToolTip(btnCancelar, "Cancelar la edición");
            toolTip.SetToolTip(btnEliminar, "Eliminar la entrada (con motivo)");
            toolTip.SetToolTip(btnExportarExcel, "Exportar lista a Excel");
            toolTip.SetToolTip(btnRefrescar, "Refrescar la lista");
            toolTip.SetToolTip(btnCalcular, "Calcular valores automáticamente");
            toolTip.SetToolTip(cmbSugerencia, "Sugerencia de uso para producción");
            toolTip.SetToolTip(cmbUbicacion, "Seleccionar ubicación");
        }

        private void ConfigurarEventosCalculo()
        {
            // Los eventos ya están suscritos en el Designer
        }

        // ================================================================
        // EVENTOS DE CÁLCULO AUTOMÁTICO
        // ================================================================

        /// <summary>
        /// Evento: Cambio en el valor de entrada de cajones
        /// </summary>
        private void nudEntradaCajones_ValueChanged(object sender, EventArgs e)
        {
            CalcularValores();
        }

        /// <summary>
        /// Evento: Cambio en el texto de peso bruto
        /// </summary>
        private void txtPesoBruto_TextChanged(object sender, EventArgs e)
        {
            CalcularValores();
        }

        /// <summary>
        /// Evento: Cambio en el texto de peso pico largo
        /// </summary>
        private void txtPesoPicoLargo_TextChanged(object sender, EventArgs e)
        {
            CalcularValores();
        }

        /// <summary>
        /// Evento: Cambio en el valor de apuro
        /// </summary>
        private void nudApuro_ValueChanged(object sender, EventArgs e)
        {
            CalcularEtiqueta();
        }

        // ================================================================
        // CÁLCULOS AUTOMÁTICOS
        // ================================================================
        private void CalcularValores()
        {
            try
            {
                int entradaCajones = (int)nudEntradaCajones.Value;
                decimal pesoBruto = 0;
                decimal pesoPicoLargo = 0;

                if (!string.IsNullOrEmpty(txtPesoBruto.Text))
                    decimal.TryParse(txtPesoBruto.Text, out pesoBruto);

                if (!string.IsNullOrEmpty(txtPesoPicoLargo.Text))
                    decimal.TryParse(txtPesoPicoLargo.Text, out pesoPicoLargo);

                // Tara fija = 70 * entrada_cajones
                decimal pesoTara = entradaCajones * 70;
                txtPesoTara.Text = pesoTara.ToString("0.00");

                decimal pesoNeto = pesoBruto - pesoTara;
                txtPesoNeto.Text = pesoNeto > 0 ? pesoNeto.ToString("0.00") : "0.00";

                decimal pesoPromedio = entradaCajones > 0 ? pesoNeto / entradaCajones : 0;
                txtPesoPromedio.Text = pesoPromedio > 0 ? pesoPromedio.ToString("0.00") : "0.00";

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
                // Productores
                string queryProductores = @"
                    SELECT id_productor, nombre, procedencia 
                    FROM cat_productores 
                    WHERE activo = true 
                    ORDER BY nombre";

                DataTable dtProductores = dbHelper.ExecuteSelectQuery(queryProductores);
                cmbProductor.DataSource = dtProductores;
                cmbProductor.DisplayMember = "nombre";
                cmbProductor.ValueMember = "id_productor";
                cmbProductor.SelectedIndex = -1;

                // Variedades
                string queryVariedades = @"
                    SELECT id_variedad, nombre 
                    FROM cat_variedades 
                    WHERE activo = true 
                    ORDER BY nombre";

                DataTable dtVariedades = dbHelper.ExecuteSelectQuery(queryVariedades);
                cmbVariedad.DataSource = dtVariedades;
                cmbVariedad.DisplayMember = "nombre";
                cmbVariedad.ValueMember = "id_variedad";
                cmbVariedad.SelectedIndex = -1;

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

                // ================================================================
                // PROCEDENCIAS - con AutoComplete
                // ================================================================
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

                // ================================================================
                // CHOFERES - con AutoComplete
                // ================================================================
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

                // ================================================================
                // LOGOS - desde materia_prima_entrada (distintos)
                // ================================================================
                string queryLogos = @"
                    SELECT DISTINCT logo 
                    FROM materia_prima_entrada 
                    WHERE logo IS NOT NULL AND logo != ''
                    ORDER BY logo";

                DataTable dtLogos = dbHelper.ExecuteSelectQuery(queryLogos);
                cmbLogo.DataSource = dtLogos;
                cmbLogo.DisplayMember = "logo";
                cmbLogo.ValueMember = "logo";
                cmbLogo.SelectedIndex = -1;

                // Tamaños
                cmbTamanio.SelectedIndex = -1;

                // Sugerencias
                cmbSugerencia.SelectedIndex = -1;

                // Semáforo
                cmbSemaforo.SelectedIndex = 0;

                // Tipo Almacenamiento
                cmbTipoAlmacenamiento.SelectedIndex = -1;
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

        /// <summary>
        /// Guarda un chofer si no existe y devuelve el ID
        /// </summary>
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

                // Insertar nuevo chofer (solo nombre, teléfono en blanco)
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
            catch (Exception ex)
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

        /// <summary>
        /// Guarda una procedencia si no existe y devuelve el ID
        /// </summary>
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
            catch (Exception ex)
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

        /// <summary>
        /// Recarga solo el combobox de choferes
        /// </summary>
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

        /// <summary>
        /// Recarga solo el combobox de procedencias
        /// </summary>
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

        /// <summary>
        /// Recarga solo el combobox de logos
        /// </summary>
        private void CargarLogos()
        {
            try
            {
                string query = @"
                    SELECT DISTINCT logo 
                    FROM materia_prima_entrada 
                    WHERE logo IS NOT NULL AND logo != ''
                    ORDER BY logo";

                DataTable dt = dbHelper.ExecuteSelectQuery(query);
                cmbLogo.DataSource = dt;
                cmbLogo.DisplayMember = "logo";
                cmbLogo.ValueMember = "logo";
                cmbLogo.SelectedIndex = -1;
            }
            catch { }
        }

        // ================================================================
        // CARGA DE DATOS
        // ================================================================
        private void CargarEntradas()
        {
            try
            {
                string query = @"
            SELECT 
                m.id_entrada,
                m.fecha_entrada,
                m.lote,
                m.id_productor,
                p.nombre AS productor,
                m.id_variedad,
                v.nombre AS variedad,
                m.id_procedencia,                 -- ✅ AGREGADO
                m.procedencia,
                m.id_chofer,                      -- ✅ AGREGADO
                m.nombre_chofer AS chofer,
                m.logo,
                m.trailer,
                m.entrada_cajones,
                m.peso_bruto,
                m.peso_tara,
                m.peso_neto,
                m.peso_promedio,
                m.peso_pico_largo,
                m.diferencia_kg,
                m.tamanio,
                m.apuro,
                m.etiqueta,
                m.semaforo,
                m.sugerencia_produccion,
                m.ubicacion,
                m.costo,
                m.observaciones,                  -- ✅ AGREGADO
                COALESCE(SUM(rmpd.cantidad_cajones), 0) AS entregas,
                (m.entrada_cajones - COALESCE(SUM(rmpd.cantidad_cajones), 0)) AS restante,
                TO_CHAR(m.fecha_registro, 'DD/MM/YYYY HH24:MI') AS fecha_registro
            FROM materia_prima_entrada m
            LEFT JOIN cat_productores p ON m.id_productor = p.id_productor
            LEFT JOIN cat_variedades v ON m.id_variedad = v.id_variedad
            LEFT JOIN requisiciones_materia_prima_detalle rmpd ON m.id_entrada = rmpd.id_entrada_materia_prima
            WHERE 1=1";

                string filtroBuscar = txtBuscar.Text.Trim();
                if (!string.IsNullOrEmpty(filtroBuscar))
                {
                    query += $" AND (m.lote ILIKE '%{filtroBuscar}%' " +
                             $"OR p.nombre ILIKE '%{filtroBuscar}%' " +
                             $"OR m.trailer ILIKE '%{filtroBuscar}%' " +
                             $"OR m.logo ILIKE '%{filtroBuscar}%')";
                }

                query += " GROUP BY m.id_entrada, m.fecha_entrada, m.lote, m.id_productor, p.nombre, " +
                         "m.id_variedad, v.nombre, m.id_procedencia, m.procedencia, m.id_chofer, " +
                         "m.nombre_chofer, m.logo, m.trailer, m.entrada_cajones, " +
                         "m.peso_bruto, m.peso_tara, m.peso_neto, m.peso_promedio, " +
                         "m.peso_pico_largo, m.diferencia_kg, m.tamanio, m.apuro, m.etiqueta, " +
                         "m.semaforo, m.sugerencia_produccion, m.ubicacion, " +
                         "m.costo, m.observaciones, m.fecha_registro " +
                         "ORDER BY m.fecha_entrada DESC, m.id_entrada DESC";

                dtEntradas = dbHelper.ExecuteSelectQuery(query);

                if (dtEntradas != null)
                {
                    gridEntradas.DataSource = dtEntradas;
                    ConfigurarColumnasGrid();
                    lblTotalRegistros.Text = $"Total: {dtEntradas.Rows.Count} registros";
                }
                else
                {
                    gridEntradas.DataSource = null;
                    lblTotalRegistros.Text = "Total: 0 registros";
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
        ("id_entrada", "ID", "id_entrada", 0, false),
        ("id_productor", "ID Productor", "id_productor", 0, false),
        ("id_variedad", "ID Variedad", "id_variedad", 0, false),
        ("id_procedencia", "ID Procedencia", "id_procedencia", 0, false),
        ("id_chofer", "ID Chofer", "id_chofer", 0, false),
        
        // Columnas visibles
        ("fecha_entrada", "Fecha", "fecha_entrada", 8, true),
        ("lote", "Lote", "lote", 10, true),
        ("productor", "Productor", "productor", 12, true),
        ("variedad", "Variedad", "variedad", 8, true),
        ("logo", "Logo", "logo", 10, true),
        ("trailer", "Tráiler", "trailer", 8, true),
        ("entrada_cajones", "Cajones", "entrada_cajones", 5, true),
        ("entregas", "Entregas", "entregas", 5, true),
        ("restante", "Restante", "restante", 5, true),
        ("peso_neto", "Kilos", "peso_neto", 7, true),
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
        }

        // ================================================================
        // CRUD
        // ================================================================
        private void GuardarEntrada()
        {
            try
            {
                if (!ValidarCampos())
                    return;

                DateTime fechaEntrada = dtpFechaEntrada.Value.Date;
                string lote = txtLote.Text.Trim();
                int idProductor = Convert.ToInt32(cmbProductor.SelectedValue);
                int idVariedad = Convert.ToInt32(cmbVariedad.SelectedValue);
                string trailer = txtTrailer.Text.Trim();
                int entradaCajones = (int)nudEntradaCajones.Value;
                decimal pesoBruto = decimal.Parse(txtPesoBruto.Text);
                decimal pesoPicoLargo = string.IsNullOrEmpty(txtPesoPicoLargo.Text) ? 0 : decimal.Parse(txtPesoPicoLargo.Text);
                string tamanio = cmbTamanio.SelectedItem?.ToString();
                int apuro = (int)nudApuro.Value;
                string semaforo = cmbSemaforo.SelectedItem?.ToString();

                // ================================================================
                // OBTENER CHOFER (si escribió uno nuevo, guardarlo)
                // ================================================================
                string nombreChofer = cmbChofer.Text.Trim();

                if (!string.IsNullOrEmpty(nombreChofer))
                {
                    bool existe = false;
                    foreach (DataRowView item in cmbChofer.Items)
                    {
                        if (item["nombre"].ToString().Equals(nombreChofer, StringComparison.OrdinalIgnoreCase))
                        {
                            existe = true;
                            break;
                        }
                    }

                    if (!existe)
                    {
                        GuardarChoferSiNoExiste(nombreChofer);
                    }
                }

                // ================================================================
                // OBTENER PROCEDENCIA (si escribió una nueva, guardarla)
                // ================================================================
                string procedencia = cmbProcedencia.Text.Trim();

                if (!string.IsNullOrEmpty(procedencia))
                {
                    bool existe = false;
                    foreach (DataRowView item in cmbProcedencia.Items)
                    {
                        if (item["nombre"].ToString().Equals(procedencia, StringComparison.OrdinalIgnoreCase))
                        {
                            existe = true;
                            break;
                        }
                    }

                    if (!existe)
                    {
                        GuardarProcedenciaSiNoExiste(procedencia);
                    }
                }

                // ================================================================
                // OBTENER LOGO (si escribió uno nuevo, se guardará en la tabla)
                // ================================================================
                string logo = cmbLogo.Text.Trim();
                bool logoNuevo = !string.IsNullOrEmpty(logo) && !LogoExiste(logo);

                string observaciones = txtObservaciones.Text.Trim();
                string tipoAlmacenamiento = cmbTipoAlmacenamiento.Visible ? cmbTipoAlmacenamiento.SelectedItem?.ToString() : null;
                string sugerencia = cmbSugerencia.SelectedItem?.ToString();
                string ubicacion = cmbUbicacion.SelectedItem != null ? cmbUbicacion.Text : null;
                decimal costo = 0;
                if (!string.IsNullOrEmpty(txtCosto.Text))
                    decimal.TryParse(txtCosto.Text, out costo);

                if (isEditMode && idEntradaEdit > 0)
                {
                    // UPDATE
                    string query = @"
                        UPDATE materia_prima_entrada SET
                            fecha_entrada = @fecha_entrada,
                            lote = @lote,
                            id_productor = @id_productor,
                            id_variedad = @id_variedad,
                            trailer = @trailer,
                            entrada_cajones = @entrada_cajones,
                            peso_bruto = @peso_bruto,
                            peso_pico_largo = @peso_pico_largo,
                            tamanio = @tamanio,
                            apuro = @apuro,
                            semaforo = @semaforo,
                            nombre_chofer = @nombre_chofer,
                            observaciones = @observaciones,
                            sugerencia_produccion = @sugerencia_produccion,
                            procedencia = @procedencia,
                            ubicacion = @ubicacion,
                            logo = @logo,
                            costo = @costo,
                            editado_por = @editado_por,
                            fecha_edicion = NOW()
                        WHERE id_entrada = @id_entrada";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@fecha_entrada", NpgsqlTypes.NpgsqlDbType.Date) { Value = fechaEntrada },
                        new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = lote },
                        new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProductor },
                        new NpgsqlParameter("@id_variedad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idVariedad },
                        new NpgsqlParameter("@trailer", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(trailer) ? (object)DBNull.Value : trailer },
                        new NpgsqlParameter("@entrada_cajones", NpgsqlTypes.NpgsqlDbType.Integer) { Value = entradaCajones },
                        new NpgsqlParameter("@peso_bruto", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = pesoBruto },
                        new NpgsqlParameter("@peso_pico_largo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = pesoPicoLargo > 0 ? (object)pesoPicoLargo : DBNull.Value },
                        new NpgsqlParameter("@tamanio", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(tamanio) ? (object)DBNull.Value : tamanio },
                        new NpgsqlParameter("@apuro", NpgsqlTypes.NpgsqlDbType.Integer) { Value = apuro > 0 ? (object)apuro : DBNull.Value },
                        new NpgsqlParameter("@semaforo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = semaforo ?? "EN ESPERA DE ANALISIS" },
                        new NpgsqlParameter("@nombre_chofer", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(nombreChofer) ? (object)DBNull.Value : nombreChofer },
                        new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones },
                        new NpgsqlParameter("@sugerencia_produccion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(sugerencia) ? (object)DBNull.Value : sugerencia },
                        new NpgsqlParameter("@procedencia", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(procedencia) ? (object)DBNull.Value : procedencia },
                        new NpgsqlParameter("@ubicacion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(ubicacion) ? (object)DBNull.Value : ubicacion },
                        new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(logo) ? (object)DBNull.Value : logo },
                        new NpgsqlParameter("@costo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = costo > 0 ? (object)costo : DBNull.Value },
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
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo actualizar la entrada.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // INSERT
                    string query = @"
                        INSERT INTO materia_prima_entrada (
                            fecha_entrada, lote, id_productor, id_variedad, trailer,
                            entrada_cajones, peso_bruto, peso_pico_largo, tamanio,
                            apuro, semaforo, nombre_chofer, observaciones,
                            registrado_por, sugerencia_produccion, procedencia,
                            ubicacion, logo, costo
                        ) VALUES (
                            @fecha_entrada, @lote, @id_productor, @id_variedad, @trailer,
                            @entrada_cajones, @peso_bruto, @peso_pico_largo, @tamanio,
                            @apuro, @semaforo, @nombre_chofer, @observaciones,
                            @registrado_por, @sugerencia_produccion, @procedencia,
                            @ubicacion, @logo, @costo
                        )";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@fecha_entrada", NpgsqlTypes.NpgsqlDbType.Date) { Value = fechaEntrada },
                        new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = lote },
                        new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProductor },
                        new NpgsqlParameter("@id_variedad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idVariedad },
                        new NpgsqlParameter("@trailer", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(trailer) ? (object)DBNull.Value : trailer },
                        new NpgsqlParameter("@entrada_cajones", NpgsqlTypes.NpgsqlDbType.Integer) { Value = entradaCajones },
                        new NpgsqlParameter("@peso_bruto", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = pesoBruto },
                        new NpgsqlParameter("@peso_pico_largo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = pesoPicoLargo > 0 ? (object)pesoPicoLargo : DBNull.Value },
                        new NpgsqlParameter("@tamanio", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(tamanio) ? (object)DBNull.Value : tamanio },
                        new NpgsqlParameter("@apuro", NpgsqlTypes.NpgsqlDbType.Integer) { Value = apuro > 0 ? (object)apuro : DBNull.Value },
                        new NpgsqlParameter("@semaforo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = semaforo ?? "EN ESPERA DE ANALISIS" },
                        new NpgsqlParameter("@nombre_chofer", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(nombreChofer) ? (object)DBNull.Value : nombreChofer },
                        new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones },
                        new NpgsqlParameter("@registrado_por", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                        new NpgsqlParameter("@sugerencia_produccion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(sugerencia) ? (object)DBNull.Value : sugerencia },
                        new NpgsqlParameter("@procedencia", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(procedencia) ? (object)DBNull.Value : procedencia },
                        new NpgsqlParameter("@ubicacion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(ubicacion) ? (object)DBNull.Value : ubicacion },
                        new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(logo) ? (object)DBNull.Value : logo },
                        new NpgsqlParameter("@costo", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = costo > 0 ? (object)costo : DBNull.Value }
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
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo registrar la entrada.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar la entrada: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Verifica si un logo ya existe en la tabla materia_prima_entrada
        /// </summary>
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
                form.Style = MetroFramework.MetroColorStyle.Green;
                form.MaximizeBox = false;
                form.Resizable = false;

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
                cmbProductor.SelectedValue = Convert.ToInt32(drv["id_productor"]);
                cmbVariedad.SelectedValue = Convert.ToInt32(drv["id_variedad"]);
                txtTrailer.Text = drv["trailer"]?.ToString() ?? "";
                nudEntradaCajones.Value = Convert.ToInt32(drv["entrada_cajones"]);
                txtPesoBruto.Text = drv["peso_bruto"].ToString();
                txtPesoPicoLargo.Text = drv["peso_pico_largo"]?.ToString() ?? "";
                cmbTamanio.SelectedItem = drv["tamanio"]?.ToString();
                nudApuro.Value = drv["apuro"] != DBNull.Value ? Convert.ToInt32(drv["apuro"]) : 0;
                cmbSemaforo.SelectedItem = drv["semaforo"]?.ToString() ?? "EN ESPERA DE ANALISIS";

                // Cargar chofer
                string chofer = drv["chofer"]?.ToString();
                if (!string.IsNullOrEmpty(chofer))
                {
                    cmbChofer.SelectedIndex = -1;
                    foreach (DataRowView item in cmbChofer.Items)
                    {
                        if (item["nombre"].ToString() == chofer)
                        {
                            cmbChofer.SelectedItem = item;
                            break;
                        }
                    }
                    if (cmbChofer.SelectedIndex == -1)
                        cmbChofer.Text = chofer;
                }

                txtObservaciones.Text = drv["observaciones"]?.ToString() ?? "";
                cmbSugerencia.SelectedItem = drv["sugerencia_produccion"]?.ToString();

                // Cargar procedencia
                string procedencia = drv["procedencia"]?.ToString();
                if (!string.IsNullOrEmpty(procedencia))
                {
                    cmbProcedencia.SelectedIndex = -1;
                    foreach (DataRowView item in cmbProcedencia.Items)
                    {
                        if (item["nombre"].ToString() == procedencia)
                        {
                            cmbProcedencia.SelectedItem = item;
                            break;
                        }
                    }
                    if (cmbProcedencia.SelectedIndex == -1)
                        cmbProcedencia.Text = procedencia;
                }

                // Cargar logo
                string logo = drv["logo"]?.ToString();
                if (!string.IsNullOrEmpty(logo))
                {
                    cmbLogo.SelectedIndex = -1;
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

                txtCosto.Text = drv["costo"]?.ToString() ?? "";

                string ubicacion = drv["ubicacion"]?.ToString();
                if (!string.IsNullOrEmpty(ubicacion))
                {
                    cmbUbicacion.SelectedIndex = -1;
                    foreach (DataRowView item in cmbUbicacion.Items)
                    {
                        if (item["nombre"].ToString() == ubicacion)
                        {
                            cmbUbicacion.SelectedItem = item;
                            break;
                        }
                    }
                }

                isEditMode = true;
                btnGuardar.Text = "💾 Actualizar";
                btnNuevo.Text = "📋 Nuevo";

                CalcularValores();
                HabilitarCampos(true);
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
            cmbProductor.SelectedIndex = -1;
            cmbVariedad.SelectedIndex = -1;
            txtTrailer.Clear();
            nudEntradaCajones.Value = 0;
            txtPesoBruto.Clear();
            txtPesoPicoLargo.Clear();
            txtPesoTara.Clear();
            txtPesoNeto.Clear();
            txtPesoPromedio.Clear();
            txtDiferenciaKg.Clear();
            cmbTamanio.SelectedIndex = -1;
            nudApuro.Value = 0;
            txtEtiqueta.Clear();
            cmbSemaforo.SelectedIndex = 0;
            cmbChofer.SelectedIndex = -1;
            cmbChofer.Text = "";
            txtObservaciones.Clear();
            cmbSugerencia.SelectedIndex = -1;
            cmbProcedencia.SelectedIndex = -1;
            cmbProcedencia.Text = "";
            txtCosto.Clear();
            cmbLogo.SelectedIndex = -1;
            cmbLogo.Text = "";
            cmbTipoAlmacenamiento.SelectedIndex = -1;
            cmbTipoAlmacenamiento.Visible = false;
            lblTipoAlmacenamiento.Visible = false;
            cmbUbicacion.SelectedIndex = -1;

            idEntradaEdit = 0;
            isEditMode = false;
            btnGuardar.Text = "💾 Guardar";
            btnNuevo.Text = "📋 Nuevo";

            HabilitarCampos(true);

            if (gridEntradas.SelectedRows.Count > 0)
                gridEntradas.SelectedRows[0].Selected = false;
        }

        private void HabilitarCampos(bool enabled)
        {
            dtpFechaEntrada.Enabled = enabled;
            txtLote.Enabled = enabled;
            cmbProductor.Enabled = enabled;
            cmbVariedad.Enabled = enabled;
            txtTrailer.Enabled = enabled;
            nudEntradaCajones.Enabled = enabled;
            txtPesoBruto.Enabled = enabled;
            txtPesoPicoLargo.Enabled = enabled;
            cmbTamanio.Enabled = enabled;
            nudApuro.Enabled = enabled;
            cmbSemaforo.Enabled = enabled;
            cmbChofer.Enabled = enabled;
            txtObservaciones.Enabled = enabled;
            cmbSugerencia.Enabled = enabled;
            cmbProcedencia.Enabled = enabled;
            txtCosto.Enabled = enabled;
            cmbLogo.Enabled = enabled;
            cmbUbicacion.Enabled = enabled;
            btnGuardar.Enabled = enabled;
            btnCancelar.Enabled = enabled;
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

            if (cmbProductor.SelectedIndex < 0)
            {
                MetroMessageBox.Show(this, "Seleccione un productor.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProductor.Focus();
                return false;
            }

            if (cmbVariedad.SelectedIndex < 0)
            {
                MetroMessageBox.Show(this, "Seleccione una variedad.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbVariedad.Focus();
                return false;
            }

            if (cmbUbicacion.SelectedIndex < 0)
            {
                MetroMessageBox.Show(this, "Seleccione una ubicación.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbUbicacion.Focus();
                return false;
            }

            if (nudEntradaCajones.Value <= 0)
            {
                MetroMessageBox.Show(this, "La cantidad de cajones debe ser mayor a 0.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudEntradaCajones.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPesoBruto.Text) || !decimal.TryParse(txtPesoBruto.Text, out _))
            {
                MetroMessageBox.Show(this, "Ingrese un peso bruto válido.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPesoBruto.Focus();
                return false;
            }

            return true;
        }

        // ================================================================
        // EXPORTACIÓN A EXCEL
        // ================================================================
        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (gridEntradas.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay datos para exportar.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = "Exportar Entradas de Materia Prima";
                saveFileDialog.FileName = $"MateriaPrima_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("MateriaPrimaEntrada");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("MateriaPrima");

                        worksheet.Cells["A1"].Value = "📦 ENTRADAS DE MATERIA PRIMA";
                        worksheet.Cells["A1:Q1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 18;
                        worksheet.Cells["A1"].Style.Font.Bold = true;
                        worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                        worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 83, 141));
                        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Row(1).Height = 35;

                        string filtros = "Todos los registros";
                        if (!string.IsNullOrWhiteSpace(txtBuscar.Text))
                            filtros = $"Búsqueda: {txtBuscar.Text}";

                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Filtros aplicados: {filtros}";
                        worksheet.Cells["A2:Q2"].Merge = true;
                        worksheet.Cells["A2"].Style.Font.Size = 10;
                        worksheet.Cells["A2"].Style.Font.Italic = true;
                        worksheet.Row(2).Height = 20;

                        int rowHeader = 4;
                        string[] headers = {
                            "Fecha", "Lote", "Productor", "Variedad", "Logo",
                            "Tráiler", "Cajones", "Entregas", "Restante",
                            "Peso Bruto", "Tara", "Peso Neto", "Promedio",
                            "Tamaño", "Apuro", "Etiqueta", "Semáforo",
                            "Sugerencia", "Ubicación"
                        };
                        string[] columns = {
                            "fecha_entrada", "lote", "productor", "variedad", "logo",
                            "trailer", "entrada_cajones", "entregas", "restante",
                            "peso_bruto", "peso_tara", "peso_neto", "peso_promedio",
                            "tamanio", "apuro", "etiqueta", "semaforo",
                            "sugerencia_produccion", "ubicacion"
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
                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }
                        worksheet.Row(rowHeader).Height = 25;

                        int rowData = rowHeader + 1;
                        int totalRegistros = 0;
                        int totalCajones = 0;
                        int totalEntregas = 0;
                        decimal totalKilos = 0;

                        foreach (DataGridViewRow row in gridEntradas.Rows)
                        {
                            if (row.IsNewRow) continue;

                            for (int i = 0; i < columns.Length; i++)
                            {
                                var cell = worksheet.Cells[rowData, i + 1];
                                object value = row.Cells[columns[i]].Value;
                                cell.Value = value?.ToString() ?? "";
                                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                cell.Style.HorizontalAlignment = i >= 7 ? ExcelHorizontalAlignment.Center : ExcelHorizontalAlignment.Left;
                            }

                            totalRegistros++;
                            totalCajones += Convert.ToInt32(row.Cells["entrada_cajones"].Value);
                            totalEntregas += Convert.ToInt32(row.Cells["entregas"].Value);
                            totalKilos += Convert.ToDecimal(row.Cells["peso_neto"].Value);
                            rowData++;
                        }

                        int rowFooter = rowData + 2;
                        worksheet.Cells[$"A{rowFooter}"].Value = "📊 RESUMEN";
                        worksheet.Cells[$"A{rowFooter}:Q{rowFooter}"].Merge = true;
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Size = 12;

                        rowFooter++;
                        worksheet.Cells[$"A{rowFooter}"].Value = $"Total registros: {totalRegistros}";
                        worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"C{rowFooter}"].Value = $"Total cajones: {totalCajones}";
                        worksheet.Cells[$"C{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"E{rowFooter}"].Value = $"Total entregas: {totalEntregas}";
                        worksheet.Cells[$"E{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"G{rowFooter}"].Value = $"Total kilos: {totalKilos:N2}";
                        worksheet.Cells[$"G{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells[$"I{rowFooter}"].Value = $"Generado por: {nombreUsuarioActual}";
                        worksheet.Cells[$"I{rowFooter}"].Style.Font.Bold = true;

                        worksheet.Cells.AutoFitColumns();
                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroMessageBox.Show(this, "✅ Entradas exportadas correctamente a Excel.",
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
        // EVENTOS
        // ================================================================
        private void gridEntradas_SelectionChanged(object sender, EventArgs e) => CargarEntradaEnCampos();

        private void gridEntradas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                gridEntradas.Rows[e.RowIndex].Selected = true;
                CargarEntradaEnCampos();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (gridEntradas.SelectedRows.Count > 0)
                CargarEntradaEnCampos();
            else
                MetroMessageBox.Show(this, "Seleccione una entrada para editar.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtLote.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e) => GuardarEntrada();

        private void btnCancelar_Click(object sender, EventArgs e) => LimpiarCampos();

        private void btnEliminar_Click(object sender, EventArgs e) => EliminarEntrada();

        private void btnFiltrar_Click(object sender, EventArgs e) => CargarEntradas();

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            CargarEntradas();
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                CargarEntradas();
                e.Handled = true;
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarCatalogos();
            CargarEntradas();
            LimpiarCampos();
        }

        private void btnCalcular_Click(object sender, EventArgs e) => CalcularValores();

        private void btnCerrar_Click(object sender, EventArgs e) => this.Close();

        private void MateriaPrimaEntradaForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) this.Close();
            if (e.Control && e.KeyCode == Keys.S) GuardarEntrada();
        }

        private void MateriaPrimaEntradaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isEditMode)
            {
                DialogResult result = MetroMessageBox.Show(this,
                    "Hay cambios sin guardar.\n\n¿Desea cerrar sin guardar?",
                    "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                    e.Cancel = true;
            }
        }

        private void cmbProductor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProductor.SelectedItem != null)
            {
                DataRowView drv = (DataRowView)cmbProductor.SelectedItem;
                string procedencia = drv["procedencia"]?.ToString();
                if (!string.IsNullOrEmpty(procedencia))
                {
                    cmbProcedencia.SelectedValue = Convert.ToInt32(drv["id_procedencia"]);
                }
            }
        }

        private void MateriaPrimaEntradaForm_Load(object sender, EventArgs e)
        {
            dtpFechaEntrada.Value = DateTime.Today;
        }
    }
}