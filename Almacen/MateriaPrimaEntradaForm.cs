using MetroFramework;
using MetroFramework.Controls;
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
        private Form1 formPrincipal;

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

            // Ocultar campos que no son visibles inicialmente
            cmbTipoAlmacenamiento.Visible = false;
            lblTipoAlmacenamiento.Visible = false;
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
            cmbSemaforo.SelectedIndex = 0;
            cmbTamanio.SelectedIndex = -1;
            cmbSugerencia.SelectedIndex = -1;
            cmbTipoAlmacenamiento.SelectedIndex = -1;
        }

        private void ConfigurarToolTips()
        {
            toolTip.SetToolTip(btnNuevo, "Crear un nuevo registro de entrada");
            toolTip.SetToolTip(btnGuardar, "Guardar los cambios");
            toolTip.SetToolTip(btnCancelar, "Cancelar la edición");
            toolTip.SetToolTip(btnEliminar, "Eliminar la entrada (con motivo)");
            toolTip.SetToolTip(cmbSugerencia, "Sugerencia de uso para producción");
            toolTip.SetToolTip(cmbUbicacion, "Seleccionar ubicación");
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

                // Logos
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
                m.id_procedencia,
                m.procedencia,
                m.id_chofer,
                m.nombre_chofer AS chofer,
                m.logo,
                m.trailer,
                m.entrada_cajones,
                m.peso_bruto,
                m.peso_tara,
                m.peso_neto,
                m.peso_promedio,
                m.peso_tara_unidad,
                m.peso_pico_largo,
                m.diferencia_kg,
                m.tamanio,
                m.apuro,
                m.etiqueta,
                m.semaforo,
                m.sugerencia_produccion,
                m.ubicacion,
                m.costo,
                m.observaciones,
                COALESCE(SUM(rmpd.cantidad_cajones), 0) AS entregas,
                (m.entrada_cajones - COALESCE(SUM(rmpd.cantidad_cajones), 0)) AS restante,
                TO_CHAR(m.fecha_registro, 'DD/MM/YYYY HH24:MI') AS fecha_registro,
                -- ✅ DÍAS COMO ENTERO (PARA COLORES Y CÁLCULOS)
                (CURRENT_DATE - m.fecha_entrada) AS dias_anaquel,
                -- ✅ DÍAS COMO TEXTO (PARA MOSTRAR)
                (CURRENT_DATE - m.fecha_entrada) || ' días' AS tiempo_anaquel
            FROM materia_prima_entrada m
            LEFT JOIN cat_productores p ON m.id_productor = p.id_productor
            LEFT JOIN cat_variedades v ON m.id_variedad = v.id_variedad
            LEFT JOIN requisiciones_materia_prima_detalle rmpd 
                ON m.id_entrada = rmpd.id_entrada_materia_prima
            WHERE 1=1
            GROUP BY m.id_entrada, m.fecha_entrada, m.lote, m.id_productor, p.nombre, 
                     m.id_variedad, v.nombre, m.id_procedencia, m.procedencia, 
                     m.id_chofer, m.nombre_chofer, m.logo, m.trailer, 
                     m.entrada_cajones, m.peso_promedio, m.peso_tara_unidad,
                     m.peso_bruto, m.peso_tara, m.peso_neto, m.peso_pico_largo, 
                     m.diferencia_kg, m.tamanio, m.apuro, m.etiqueta,
                     m.semaforo, m.sugerencia_produccion, m.ubicacion,
                     m.costo, m.observaciones, m.fecha_registro
            ORDER BY m.fecha_entrada DESC, m.id_entrada DESC";

                dtEntradas = dbHelper.ExecuteSelectQuery(query);

                if (dtEntradas != null)
                {
                    gridEntradas.DataSource = dtEntradas;
                    ConfigurarColumnasGrid();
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
        ("id_entrada", "ID", "id_entrada", 0, false),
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
            gridEntradas.ColumnHeadersHeight = 45; // Altura en píxeles
            gridEntradas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
        }

        // ================================================================
        // CRUD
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
                decimal pesoPicoLargo = string.IsNullOrEmpty(txtPesoPicoLargo.Text) ? 0 : decimal.Parse(txtPesoPicoLargo.Text);
                string tamanio = cmbTamanio.SelectedItem?.ToString();
                int apuro = (int)nudApuro.Value;
                string semaforo = cmbSemaforo.SelectedItem?.ToString();

                // ✅ VALORES QUE EL USUARIO INGRESA MANUALMENTE
                decimal pesoPromedio = string.IsNullOrEmpty(txtPromedioCajon.Text) ? 0 : decimal.Parse(txtPromedioCajon.Text);
                decimal pesoTaraUnidad = string.IsNullOrEmpty(TxtPesoTaraUnidad.Text) ? 70 : decimal.Parse(TxtPesoTaraUnidad.Text);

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
                string tipoAlmacenamiento = cmbTipoAlmacenamiento.Visible ? cmbTipoAlmacenamiento.SelectedItem?.ToString() : null;
                string sugerencia = cmbSugerencia.SelectedItem?.ToString();
                string ubicacion = cmbUbicacion.SelectedItem != null ? cmbUbicacion.Text : null;
                decimal costo = 0;
                if (!string.IsNullOrEmpty(txtCosto.Text))
                    decimal.TryParse(txtCosto.Text, out costo);

                if (isEditMode && idEntradaEdit > 0)
                {
                    // ✅ UPDATE - SOLO campos que el usuario ingresa manualmente
                    // ❌ NO incluir: peso_tara, peso_neto, peso_bruto, diferencia_kg, etiqueta (calculados por BD)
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
                cmbProductor.SelectedValue = Convert.ToInt32(drv["id_productor"]);
                cmbVariedad.SelectedValue = Convert.ToInt32(drv["id_variedad"]);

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

                cmbTamanio.SelectedItem = drv["tamanio"]?.ToString();
                nudApuro.Value = drv["apuro"] != DBNull.Value ? Convert.ToInt32(drv["apuro"]) : 0;
                cmbSemaforo.SelectedItem = drv["semaforo"]?.ToString() ?? "EN ESPERA DE ANALISIS";
                txtObservaciones.Text = drv["observaciones"]?.ToString() ?? "";
                cmbSugerencia.SelectedItem = drv["sugerencia_produccion"]?.ToString();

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
                    foreach (DataRowView item in cmbUbicacion.Items)
                    {
                        if (item["nombre"].ToString() == ubicacion)
                        {
                            cmbUbicacion.SelectedItem = item;
                            break;
                        }
                    }
                }

                // Cargar logo
                string logo = drv["logo"]?.ToString();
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
                habilitarDeshabilitarControles(true);
                btnEditar.Enabled = false;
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
            txtPromedioCajon.Clear();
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
            TxtPesoTaraUnidad.Text = "70";

            idEntradaEdit = 0;
            isEditMode = false;
            btnEditar.Enabled = true;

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

        private void gridEntradas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                gridEntradas.Rows[e.RowIndex].Selected = true;
                CargarEntradaEnCampos();
            }
        }

        private void ActualizarGridPrincipal()
        {
            if (formPrincipal != null && !formPrincipal.IsDisposed)
            {
                formPrincipal.CargarEntradas_MP();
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
        }

        private void gridEntradas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            habilitarDeshabilitarControles(false);
            btnEditar.Enabled = true;
            btnEliminar.Enabled = true;
            CargarEntradaEnCampos();
            btnCancelar.Enabled = true;
        }

        private void habilitarDeshabilitarControles(bool habilitar)
        {
            dtpFechaEntrada.Enabled = habilitar;
            txtLote.Enabled = habilitar;
            txtTrailer.Enabled = habilitar;
            cmbProductor.Enabled = habilitar;
            nudEntradaCajones.Enabled = habilitar;
            cmbLogo.Enabled = habilitar;
            cmbVariedad.Enabled = habilitar;
            txtPromedioCajon.Enabled = habilitar;
            txtCosto.Enabled = habilitar;
            TxtPesoTaraUnidad.Enabled = habilitar;
            cmbTipoAlmacenamiento.Enabled = habilitar;
            txtPesoPicoLargo.Enabled = habilitar;
            cmbChofer.Enabled = habilitar;
            cmbProcedencia.Enabled = habilitar;
            cmbTamanio.Enabled = habilitar;
            nudApuro.Enabled = habilitar;
            cmbSemaforo.Enabled = habilitar;
            cmbUbicacion.Enabled = habilitar;
            cmbSugerencia.Enabled = habilitar;
            txtObservaciones.Enabled = habilitar;
            btnGuardar.Enabled = habilitar;
            btnCancelar.Enabled = habilitar;
        }

        private void cmbUbicacion_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string ubicacionSeleccionada = cmbUbicacion.Text.ToString().ToUpper();
            if (ubicacionSeleccionada.Contains("CAMARA"))
            {
                cmbTipoAlmacenamiento.Visible = true;
                lblTipoAlmacenamiento.Visible = true;
            }
            else
            {
                cmbTipoAlmacenamiento.Visible = false;
                lblTipoAlmacenamiento.Visible = false;
            }
        }

        private void MateriaPrimaEntradaForm_Shown(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.BringToFront();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            isEditMode = false;
            habilitarDeshabilitarControles(true);
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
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
                CargarEntradaEnCampos();
                habilitarDeshabilitarControles(true);
                btnEditar.Enabled = false;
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
            btnEditar.Enabled = true;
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
    }
}