using MetroFramework;
using MetroFramework.Controls;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Almacen
{
    public partial class frmCargaInventario : MetroForm
    {
        // ==================== VARIABLES ====================
        private string connString = "Host=localhost;Database=Almacen;Port=5433;Username=postgres;Password=Picolargo789";
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private DataTable dtCajones;

        // ==================== CONTROLES ====================
        private MetroTabControl tabControl;

        // Tabla 1: Carga Individual
        private MetroTabPage tabIndividual;
        private MetroLabel lblNoCajon, lblOP, lblLote, lblKilos, lblCosto, lblHumedad;
        private MetroLabel lblFechaProd, lblDescripcion, lblEstado, lblUbicacion, lblTipoCarga;
        private MetroTextBox txtNoCajon, txtOP, txtLote, txtKilos, txtCosto, txtHumedad;
        private MetroDateTime dtpFechaProduccion;
        private MetroTextBox txtDescripcion;
        private MetroComboBox cmbEstado, cmbUbicacion, cmbTipoCarga;
        private MetroButton btnAgregar, btnLimpiar;

        // Tabla 2: Carga Masiva (DataGridView)
        private MetroTabPage tabMasiva;
        private MetroGrid dgvCajones;
        private MetroButton btnAgregarFila, btnEliminarFila;
        private MetroLabel lblTotalRegistros;

        // Panel inferior
        private MetroPanel pnlInferior;
        private MetroButton btnProcesarCarga;
        private MetroLabel lblInfo;

        // ==================== CONSTRUCTOR ====================
        public frmCargaInventario(int idUsuario, string nombreUsuario)
        {
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;

            InitializeComponent();
            ConfigurarEstilo();
            CargarCombos();
            InicializarDataTable();
        }

        // ==================== CONFIGURACIÓN ====================
        private void ConfigurarEstilo()
        {
            this.Text = "📦 CARGA DE INVENTARIO INICIAL - ALMACÉN";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Padding = new Padding(10);

            CrearControles();
        }

        private void CrearControles()
        {
            // ==================== TAB CONTROL ====================
            tabControl = new MetroTabControl();
            tabControl.Size = new Size(1100, 500);
            tabControl.Location = new Point(12, 12);
            this.Controls.Add(tabControl);

            // ==================== TAB 1: CARGA INDIVIDUAL ====================
            tabIndividual = new MetroTabPage();
            tabIndividual.Text = "📝 CARGA INDIVIDUAL";
            tabControl.Controls.Add(tabIndividual);

            // Panel para organización
            Panel pnlIndividual = new Panel();
            pnlIndividual.Size = new Size(1060, 450);
            pnlIndividual.Location = new Point(20, 20);
            pnlIndividual.BackColor = Color.White;
            tabIndividual.Controls.Add(pnlIndividual);

            // Fila 1: Número de Cajón y OP
            lblNoCajon = new MetroLabel();
            lblNoCajon.Text = "Número de Cajón:";
            lblNoCajon.Location = new Point(20, 20);
            lblNoCajon.Size = new Size(120, 25);
            pnlIndividual.Controls.Add(lblNoCajon);

            txtNoCajon = new MetroTextBox();
            txtNoCajon.Location = new Point(150, 20);
            txtNoCajon.Size = new Size(150, 25);
            pnlIndividual.Controls.Add(txtNoCajon);

            lblOP = new MetroLabel();
            lblOP.Text = "OP (Orden Producción):";
            lblOP.Location = new Point(350, 20);
            lblOP.Size = new Size(150, 25);
            pnlIndividual.Controls.Add(lblOP);

            txtOP = new MetroTextBox();
            txtOP.Location = new Point(510, 20);
            txtOP.Size = new Size(200, 25);
            pnlIndividual.Controls.Add(txtOP);

            // Fila 2: Lote y Kilos
            lblLote = new MetroLabel();
            lblLote.Text = "Lote:";
            lblLote.Location = new Point(20, 60);
            lblLote.Size = new Size(120, 25);
            pnlIndividual.Controls.Add(lblLote);

            txtLote = new MetroTextBox();
            txtLote.Location = new Point(150, 60);
            txtLote.Size = new Size(150, 25);
            pnlIndividual.Controls.Add(txtLote);

            lblKilos = new MetroLabel();
            lblKilos.Text = "Kilos (kg):";
            lblKilos.Location = new Point(350, 60);
            lblKilos.Size = new Size(120, 25);
            pnlIndividual.Controls.Add(lblKilos);

            txtKilos = new MetroTextBox();
            txtKilos.Location = new Point(480, 60);
            txtKilos.Size = new Size(150, 25);
            pnlIndividual.Controls.Add(txtKilos);

            // Fila 3: Costo y Humedad
            lblCosto = new MetroLabel();
            lblCosto.Text = "Costo ($):";
            lblCosto.Location = new Point(20, 100);
            lblCosto.Size = new Size(120, 25);
            pnlIndividual.Controls.Add(lblCosto);

            txtCosto = new MetroTextBox();
            txtCosto.Location = new Point(150, 100);
            txtCosto.Size = new Size(150, 25);
            pnlIndividual.Controls.Add(txtCosto);

            lblHumedad = new MetroLabel();
            lblHumedad.Text = "Humedad (%):";
            lblHumedad.Location = new Point(350, 100);
            lblHumedad.Size = new Size(120, 25);
            pnlIndividual.Controls.Add(lblHumedad);

            txtHumedad = new MetroTextBox();
            txtHumedad.Location = new Point(480, 100);
            txtHumedad.Size = new Size(150, 25);
            pnlIndividual.Controls.Add(txtHumedad);

            // Fila 4: Fecha Producción
            lblFechaProd = new MetroLabel();
            lblFechaProd.Text = "Fecha Producción:";
            lblFechaProd.Location = new Point(20, 140);
            lblFechaProd.Size = new Size(120, 25);
            pnlIndividual.Controls.Add(lblFechaProd);

            dtpFechaProduccion = new MetroDateTime();
            dtpFechaProduccion.Location = new Point(150, 140);
            dtpFechaProduccion.Size = new Size(250, 25);
            pnlIndividual.Controls.Add(dtpFechaProduccion);

            // Fila 5: Estado y Ubicación
            lblEstado = new MetroLabel();
            lblEstado.Text = "Estado:";
            lblEstado.Location = new Point(20, 180);
            lblEstado.Size = new Size(120, 25);
            pnlIndividual.Controls.Add(lblEstado);

            cmbEstado = new MetroComboBox();
            cmbEstado.Location = new Point(150, 180);
            cmbEstado.Size = new Size(200, 25);
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            pnlIndividual.Controls.Add(cmbEstado);

            lblUbicacion = new MetroLabel();
            lblUbicacion.Text = "Ubicación:";
            lblUbicacion.Location = new Point(400, 180);
            lblUbicacion.Size = new Size(120, 25);
            pnlIndividual.Controls.Add(lblUbicacion);

            cmbUbicacion = new MetroComboBox();
            cmbUbicacion.Location = new Point(530, 180);
            cmbUbicacion.Size = new Size(200, 25);
            cmbUbicacion.DropDownStyle = ComboBoxStyle.DropDownList;
            pnlIndividual.Controls.Add(cmbUbicacion);

            // Fila 6: Tipo de Carga
            lblTipoCarga = new MetroLabel();
            lblTipoCarga.Text = "Tipo de Carga:";
            lblTipoCarga.Location = new Point(20, 220);
            lblTipoCarga.Size = new Size(120, 25);
            pnlIndividual.Controls.Add(lblTipoCarga);

            cmbTipoCarga = new MetroComboBox();
            cmbTipoCarga.Location = new Point(150, 220);
            cmbTipoCarga.Size = new Size(200, 25);
            cmbTipoCarga.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoCarga.Items.AddRange(new object[] { "inicial", "adicional", "ajuste" });
            cmbTipoCarga.SelectedIndex = 0;
            pnlIndividual.Controls.Add(cmbTipoCarga);

            // Fila 7: Descripción
            lblDescripcion = new MetroLabel();
            lblDescripcion.Text = "Descripción / Notas:";
            lblDescripcion.Location = new Point(20, 260);
            lblDescripcion.Size = new Size(120, 25);
            pnlIndividual.Controls.Add(lblDescripcion);

            txtDescripcion = new MetroTextBox();
            txtDescripcion.Location = new Point(150, 260);
            txtDescripcion.Size = new Size(600, 60);
            txtDescripcion.Multiline = true;
            txtDescripcion.Height = 60;
            pnlIndividual.Controls.Add(txtDescripcion);

            // Botones
            btnAgregar = new MetroButton();
            btnAgregar.Text = "➕ AGREGAR A LISTA";
            btnAgregar.Size = new Size(180, 35);
            btnAgregar.Location = new Point(150, 340);
            btnAgregar.Style = MetroColorStyle.Green;
            btnAgregar.Click += BtnAgregar_Click;
            pnlIndividual.Controls.Add(btnAgregar);

            btnLimpiar = new MetroButton();
            btnLimpiar.Text = "🗑️ LIMPIAR";
            btnLimpiar.Size = new Size(120, 35);
            btnLimpiar.Location = new Point(350, 340);
            btnLimpiar.Style = MetroColorStyle.Red;
            btnLimpiar.Click += BtnLimpiar_Click;
            pnlIndividual.Controls.Add(btnLimpiar);

            // ==================== TAB 2: CARGA MASIVA ====================
            tabMasiva = new MetroTabPage();
            tabMasiva.Text = "📋 CARGA MASIVA";
            tabControl.Controls.Add(tabMasiva);

            // DataGridView para carga masiva
            dgvCajones = new MetroGrid();
            dgvCajones.Size = new Size(1040, 350);
            dgvCajones.Location = new Point(20, 20);
            dgvCajones.AllowUserToAddRows = true;
            dgvCajones.AllowUserToDeleteRows = true;
            dgvCajones.ReadOnly = false;
            dgvCajones.RowHeadersVisible = true;
            dgvCajones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCajones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabMasiva.Controls.Add(dgvCajones);

            // Botones de carga masiva
            btnAgregarFila = new MetroButton();
            btnAgregarFila.Text = "➕ AGREGAR FILA";
            btnAgregarFila.Size = new Size(120, 35);
            btnAgregarFila.Location = new Point(20, 390);
            btnAgregarFila.Style = MetroColorStyle.Blue;
            btnAgregarFila.Click += BtnAgregarFila_Click;
            tabMasiva.Controls.Add(btnAgregarFila);

            btnEliminarFila = new MetroButton();
            btnEliminarFila.Text = "🗑️ ELIMINAR FILA";
            btnEliminarFila.Size = new Size(120, 35);
            btnEliminarFila.Location = new Point(150, 390);
            btnEliminarFila.Style = MetroColorStyle.Red;
            btnEliminarFila.Click += BtnEliminarFila_Click;
            tabMasiva.Controls.Add(btnEliminarFila);

            lblTotalRegistros = new MetroLabel();
            lblTotalRegistros.Text = "Total registros: 0";
            lblTotalRegistros.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTotalRegistros.Location = new Point(300, 395);
            lblTotalRegistros.Size = new Size(200, 25);
            tabMasiva.Controls.Add(lblTotalRegistros);

            // ==================== PANEL INFERIOR ====================
            pnlInferior = new MetroPanel();
            pnlInferior.Size = new Size(1100, 80);
            pnlInferior.Location = new Point(12, 520);
            pnlInferior.Style = MetroColorStyle.White;
            this.Controls.Add(pnlInferior);

            btnProcesarCarga = new MetroButton();
            btnProcesarCarga.Text = "✅ PROCESAR CARGA COMPLETA";
            btnProcesarCarga.Size = new Size(250, 45);
            btnProcesarCarga.Location = new Point(20, 15);
            btnProcesarCarga.Style = MetroColorStyle.Green;
            btnProcesarCarga.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnProcesarCarga.Click += BtnProcesarCarga_Click;
            pnlInferior.Controls.Add(btnProcesarCarga);

            lblInfo = new MetroLabel();
            lblInfo.Text = "💡 Información: Los registros se guardan en la tabla 'carga_inventario' y luego se procesan con la función 'procesar_carga_inventario()'";
            lblInfo.Font = new Font("Segoe UI", 9);
            lblInfo.Location = new Point(290, 25);
            lblInfo.Size = new Size(780, 25);
            lblInfo.Style = MetroColorStyle.Blue;
            pnlInferior.Controls.Add(lblInfo);
        }

        // ==================== MÉTODOS AUXILIARES ====================
        private void CargarCombos()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    // Cargar estados
                    string sqlEstados = "SELECT id_estado, nombre FROM cat_estados WHERE activo = TRUE ORDER BY nombre";
                    using (var cmd = new NpgsqlCommand(sqlEstados, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        cmbEstado.Items.Clear();
                        while (reader.Read())
                        {
                            cmbEstado.Items.Add(new ComboItem { Id = reader.GetInt32(0), Nombre = reader.GetString(1) });
                        }
                        cmbEstado.DisplayMember = "Nombre";
                        cmbEstado.ValueMember = "Id";
                        if (cmbEstado.Items.Count > 0) cmbEstado.SelectedIndex = 0;
                    }

                    // Cargar ubicaciones
                    string sqlUbicaciones = "SELECT id_ubicacion, nombre FROM cat_ubicaciones WHERE activo = TRUE ORDER BY nombre";
                    using (var cmd = new NpgsqlCommand(sqlUbicaciones, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        cmbUbicacion.Items.Clear();
                        while (reader.Read())
                        {
                            cmbUbicacion.Items.Add(new ComboItem { Id = reader.GetInt32(0), Nombre = reader.GetString(1) });
                        }
                        cmbUbicacion.DisplayMember = "Nombre";
                        cmbUbicacion.ValueMember = "Id";
                        if (cmbUbicacion.Items.Count > 0) cmbUbicacion.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar combos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InicializarDataTable()
        {
            dtCajones = new DataTable();
            dtCajones.Columns.Add("no_cajon", typeof(int));
            dtCajones.Columns.Add("op", typeof(string));
            dtCajones.Columns.Add("lote", typeof(string));
            dtCajones.Columns.Add("kilos", typeof(decimal));
            dtCajones.Columns.Add("costo", typeof(decimal));
            dtCajones.Columns.Add("humedad", typeof(decimal));
            dtCajones.Columns.Add("fecha_produccion", typeof(DateTime));
            dtCajones.Columns.Add("descripcion", typeof(string));
            dtCajones.Columns.Add("id_estado", typeof(int));
            dtCajones.Columns.Add("estado_nombre", typeof(string));
            dtCajones.Columns.Add("ubicacion", typeof(string));
            dtCajones.Columns.Add("tipo_carga", typeof(string));

            dgvCajones.DataSource = dtCajones;

            // Configurar columnas
            dgvCajones.Columns["no_cajon"].HeaderText = "No. Cajón";
            dgvCajones.Columns["op"].HeaderText = "OP";
            dgvCajones.Columns["lote"].HeaderText = "Lote";
            dgvCajones.Columns["kilos"].HeaderText = "Kilos";
            dgvCajones.Columns["costo"].HeaderText = "Costo";
            dgvCajones.Columns["humedad"].HeaderText = "Humedad %";
            dgvCajones.Columns["fecha_produccion"].HeaderText = "Fecha Prod.";
            dgvCajones.Columns["descripcion"].HeaderText = "Descripción";
            dgvCajones.Columns["id_estado"].Visible = false;
            //dgvCajones.Columns["estado_nombre"].HeaderText = "Estado";
            dgvCajones.Columns["ubicacion"].HeaderText = "Ubicación";
            dgvCajones.Columns["tipo_carga"].HeaderText = "Tipo Carga";

            // Agregar combo box para estados en el grid
            DataGridViewComboBoxColumn cmbEstadoGrid = new DataGridViewComboBoxColumn();
            cmbEstadoGrid.Name = "estado_combo";
            cmbEstadoGrid.HeaderText = "Estado";
            cmbEstadoGrid.DataSource = cmbEstado.Items;
            cmbEstadoGrid.DisplayMember = "Nombre";
            cmbEstadoGrid.ValueMember = "Id";

            int estadoIndex = dgvCajones.Columns["estado_nombre"].Index;
            dgvCajones.Columns.RemoveAt(estadoIndex);
            dgvCajones.Columns.Insert(estadoIndex, cmbEstadoGrid);
        }

        // ==================== EVENTOS ====================
        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            // Validar campos
            if (string.IsNullOrWhiteSpace(txtNoCajon.Text) || string.IsNullOrWhiteSpace(txtOP.Text) ||
                string.IsNullOrWhiteSpace(txtLote.Text) || string.IsNullOrWhiteSpace(txtKilos.Text))
            {
                MetroMessageBox.Show(this, "Complete los campos obligatorios: Cajón, OP, Lote y Kilos", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Agregar a la tabla temporal
            DataRow row = dtCajones.NewRow();
            row["no_cajon"] = Convert.ToInt32(txtNoCajon.Text);
            row["op"] = txtOP.Text;
            row["lote"] = txtLote.Text;
            row["kilos"] = Convert.ToDecimal(txtKilos.Text);
            // Opción 1: Usar if/else (más clara y compatible)
            if (string.IsNullOrWhiteSpace(txtCosto.Text))
                row["costo"] = DBNull.Value;
            else
                row["costo"] = Convert.ToDecimal(txtCosto.Text);

            if (string.IsNullOrWhiteSpace(txtHumedad.Text))
                row["humedad"] = DBNull.Value;
            else
                row["humedad"] = Convert.ToDecimal(txtHumedad.Text);
            row["fecha_produccion"] = dtpFechaProduccion.Value;
            row["descripcion"] = txtDescripcion.Text;
            row["id_estado"] = ((ComboItem)cmbEstado.SelectedItem).Id;
            row["estado_nombre"] = ((ComboItem)cmbEstado.SelectedItem).Nombre;
            row["ubicacion"] = ((ComboItem)cmbUbicacion.SelectedItem).Nombre;
            row["tipo_carga"] = cmbTipoCarga.Text;
            dtCajones.Rows.Add(row);

            // Actualizar contador
            lblTotalRegistros.Text = $"Total registros: {dtCajones.Rows.Count}";

            // Limpiar formulario
            BtnLimpiar_Click(null, null);

            // Cambiar a la tab de carga masiva
            tabControl.SelectedTab = tabMasiva;

            MetroMessageBox.Show(this, "Cajón agregado a la lista", "Agregado",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            txtNoCajon.Text = "";
            txtOP.Text = "";
            txtLote.Text = "";
            txtKilos.Text = "";
            txtCosto.Text = "";
            txtHumedad.Text = "";
            dtpFechaProduccion.Value = DateTime.Now;
            txtDescripcion.Text = "";
            cmbTipoCarga.SelectedIndex = 0;
            txtNoCajon.Focus();
        }

        private void BtnAgregarFila_Click(object sender, EventArgs e)
        {
            dtCajones.Rows.Add();
            lblTotalRegistros.Text = $"Total registros: {dtCajones.Rows.Count}";
        }

        private void BtnEliminarFila_Click(object sender, EventArgs e)
        {
            if (dgvCajones.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvCajones.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        dtCajones.Rows.RemoveAt(row.Index);
                    }
                }
                lblTotalRegistros.Text = $"Total registros: {dtCajones.Rows.Count}";
            }
        }

        private void BtnProcesarCarga_Click(object sender, EventArgs e)
        {
            ProcesarCargaCompleta();
        }

        private void ProcesarCargaCompleta()
        {
            if (dtCajones.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay registros para procesar. Agregue al menos un cajón.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MetroMessageBox.Show(this,
                $"¿Está seguro de procesar {dtCajones.Rows.Count} cajones?\n\nEsta acción creará los registros en el inventario del sistema.",
                "Confirmar Carga", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    // Iniciar transacción
                    using (var transaction = conn.BeginTransaction())
                    {
                        int registrosProcesados = 0;
                        int idCargaActual = 0;

                        foreach (DataRow row in dtCajones.Rows)
                        {
                            // Insertar en carga_inventario
                            string sqlInsert = @"
                                INSERT INTO carga_inventario (
                                    no_cajon, op, lote, kilos, costo, humedad, 
                                    fecha_produccion, descripcion, id_estado, ubicacion, 
                                    tipo_carga, id_usuario, observaciones
                                ) VALUES (
                                    @no_cajon, @op, @lote, @kilos, @costo, @humedad,
                                    @fecha_produccion, @descripcion, @id_estado, @ubicacion,
                                    @tipo_carga, @id_usuario, @observaciones
                                ) RETURNING id_carga";

                            using (var cmd = new NpgsqlCommand(sqlInsert, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@no_cajon", row["no_cajon"]);
                                cmd.Parameters.AddWithValue("@op", row["op"]);
                                cmd.Parameters.AddWithValue("@lote", row["lote"]);
                                cmd.Parameters.AddWithValue("@kilos", row["kilos"]);
                                cmd.Parameters.AddWithValue("@costo", row["costo"] == DBNull.Value ? (object)DBNull.Value : row["costo"]);
                                cmd.Parameters.AddWithValue("@humedad", row["humedad"] == DBNull.Value ? (object)DBNull.Value : row["humedad"]);
                                cmd.Parameters.AddWithValue("@fecha_produccion", row["fecha_produccion"]);
                                cmd.Parameters.AddWithValue("@descripcion", row["descripcion"] == DBNull.Value ? "" : row["descripcion"]);
                                cmd.Parameters.AddWithValue("@id_estado", row["id_estado"]);
                                cmd.Parameters.AddWithValue("@ubicacion", row["ubicacion"]);
                                cmd.Parameters.AddWithValue("@tipo_carga", row["tipo_carga"]);
                                cmd.Parameters.AddWithValue("@id_usuario", idUsuarioActual);
                                cmd.Parameters.AddWithValue("@observaciones", $"Carga desde formulario por {nombreUsuarioActual}");

                                idCargaActual = (int)cmd.ExecuteScalar();
                            }

                            // Procesar la carga individual
                            string sqlProcesar = "SELECT procesar_carga_inventario(@p_id_carga)";
                            using (var cmd = new NpgsqlCommand(sqlProcesar, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@p_id_carga", idCargaActual);
                                cmd.ExecuteScalar();
                            }

                            registrosProcesados++;
                        }

                        transaction.Commit();

                        MetroMessageBox.Show(this,
                            $"✅ Carga completada exitosamente!\n\nSe procesaron {registrosProcesados} cajones.\n\nEl inventario ha sido actualizado.",
                            "Carga Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Limpiar la tabla
                        dtCajones.Clear();
                        lblTotalRegistros.Text = "Total registros: 0";

                        // Preguntar si quiere agregar más
                        DialogResult continuar = MetroMessageBox.Show(this,
                            "¿Desea realizar otra carga de inventario?",
                            "Continuar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (continuar != DialogResult.Yes)
                        {
                            this.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al procesar la carga: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== CLASE AUXILIAR ====================
        public class ComboItem
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public override string ToString() => Nombre;
        }
    }
}