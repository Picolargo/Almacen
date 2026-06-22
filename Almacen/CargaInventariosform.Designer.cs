namespace Almacen
{
    partial class CargaInventariosform
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl = new MetroFramework.Controls.MetroTabControl();
            this.tabInventario = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_edit_inventario = new MetroFramework.Controls.MetroButton();
            this.PNL_dgInventario = new System.Windows.Forms.Panel();
            this.materialCard2 = new MaterialSkin.Controls.MaterialCard();
            this.grid_Inventario = new MetroFramework.Controls.MetroGrid();
            this.btn_delete_inventario = new MetroFramework.Controls.MetroButton();
            this.tabIndividual = new MetroFramework.Controls.MetroTabPage();
            this.pnlIndividual = new System.Windows.Forms.Panel();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.cmbTurno = new MetroFramework.Controls.MetroComboBox();
            this.lblCostoReferencia = new MetroFramework.Controls.MetroLabel();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.cmbTipoContenedor = new MetroFramework.Controls.MetroComboBox();
            this.btnLimpiar = new MetroFramework.Controls.MetroButton();
            this.btnAgregar = new MetroFramework.Controls.MetroButton();
            this.txtDescripcion = new MetroFramework.Controls.MetroTextBox();
            this.lblDescripcion = new MetroFramework.Controls.MetroLabel();
            this.cmbTipoCarga = new MetroFramework.Controls.MetroComboBox();
            this.lblTipoCarga = new MetroFramework.Controls.MetroLabel();
            this.cmbUbicacion = new MetroFramework.Controls.MetroComboBox();
            this.lblUbicacion = new MetroFramework.Controls.MetroLabel();
            this.cmbEstado = new MetroFramework.Controls.MetroComboBox();
            this.lblEstado = new MetroFramework.Controls.MetroLabel();
            this.dtpFechaProduccion = new MetroFramework.Controls.MetroDateTime();
            this.lblFechaProd = new MetroFramework.Controls.MetroLabel();
            this.txtHumedad = new MetroFramework.Controls.MetroTextBox();
            this.lblHumedad = new MetroFramework.Controls.MetroLabel();
            this.txtCosto = new MetroFramework.Controls.MetroTextBox();
            this.lblCosto = new MetroFramework.Controls.MetroLabel();
            this.txtKilos = new MetroFramework.Controls.MetroTextBox();
            this.lblKilos = new MetroFramework.Controls.MetroLabel();
            this.txtLote = new MetroFramework.Controls.MetroTextBox();
            this.lblLote = new MetroFramework.Controls.MetroLabel();
            this.txtOP = new MetroFramework.Controls.MetroTextBox();
            this.lblOP = new MetroFramework.Controls.MetroLabel();
            this.txtNoCajon = new MetroFramework.Controls.MetroTextBox();
            this.lblNoCajon = new MetroFramework.Controls.MetroLabel();
            this.tabMasiva = new MetroFramework.Controls.MetroTabPage();
            this.lblTotalRegistros = new MetroFramework.Controls.MetroLabel();
            this.btnEliminarFila = new MetroFramework.Controls.MetroButton();
            this.btnAgregarFila = new MetroFramework.Controls.MetroButton();
            this.dgvCajones = new MetroFramework.Controls.MetroGrid();
            this.no_cajon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.op = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contenedor_combo = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.lote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kilos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.costo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.humedad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fecha_produccion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.id_estado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ubicacion_combo = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.tipo_carga = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.estado_combo = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.turno_combo = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.tabTrazabilidad = new System.Windows.Forms.TabPage();
            this.pnlTrazabilidad = new System.Windows.Forms.Panel();
            this.pnlFiltrosTrazabilidad = new System.Windows.Forms.Panel();
            this.btnBorrarFiltro = new MetroFramework.Controls.MetroButton();
            this.btnExportarTrazabilidad = new MetroFramework.Controls.MetroButton();
            this.lblFechaFin = new MetroFramework.Controls.MetroLabel();
            this.lblFechaInicio = new MetroFramework.Controls.MetroLabel();
            this.lblBuscar = new MetroFramework.Controls.MetroLabel();
            this.btnFiltrarTrazabilidad = new MetroFramework.Controls.MetroButton();
            this.dtpFechaFin = new MetroFramework.Controls.MetroDateTime();
            this.dtpFechaInicio = new MetroFramework.Controls.MetroDateTime();
            this.txtBuscarTrazabilidad = new MetroFramework.Controls.MetroTextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.materialCard1 = new MaterialSkin.Controls.MaterialCard();
            this.gridTrazabilidadGeneral = new MetroFramework.Controls.MetroGrid();
            this.pnlInferior = new MetroFramework.Controls.MetroPanel();
            this.metroButton1 = new MetroFramework.Controls.MetroButton();
            this.tabControl.SuspendLayout();
            this.tabInventario.SuspendLayout();
            this.panel1.SuspendLayout();
            this.PNL_dgInventario.SuspendLayout();
            this.materialCard2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_Inventario)).BeginInit();
            this.tabIndividual.SuspendLayout();
            this.pnlIndividual.SuspendLayout();
            this.tabMasiva.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCajones)).BeginInit();
            this.tabTrazabilidad.SuspendLayout();
            this.pnlTrazabilidad.SuspendLayout();
            this.pnlFiltrosTrazabilidad.SuspendLayout();
            this.panel2.SuspendLayout();
            this.materialCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTrazabilidadGeneral)).BeginInit();
            this.pnlInferior.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabInventario);
            this.tabControl.Controls.Add(this.tabIndividual);
            this.tabControl.Controls.Add(this.tabMasiva);
            this.tabControl.Controls.Add(this.tabTrazabilidad);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl.Location = new System.Drawing.Point(10, 60);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1156, 488);
            this.tabControl.TabIndex = 0;
            this.tabControl.UseSelectable = true;
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
            // 
            // tabInventario
            // 
            this.tabInventario.BackColor = System.Drawing.Color.White;
            this.tabInventario.Controls.Add(this.panel1);
            this.tabInventario.Location = new System.Drawing.Point(4, 38);
            this.tabInventario.Name = "tabInventario";
            this.tabInventario.Size = new System.Drawing.Size(1148, 446);
            this.tabInventario.TabIndex = 2;
            this.tabInventario.Text = "📄 Inventario";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_edit_inventario);
            this.panel1.Controls.Add(this.PNL_dgInventario);
            this.panel1.Controls.Add(this.btn_delete_inventario);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1148, 446);
            this.panel1.TabIndex = 26;
            // 
            // btn_edit_inventario
            // 
            this.btn_edit_inventario.Location = new System.Drawing.Point(20, 409);
            this.btn_edit_inventario.Name = "btn_edit_inventario";
            this.btn_edit_inventario.Size = new System.Drawing.Size(120, 35);
            this.btn_edit_inventario.Style = MetroFramework.MetroColorStyle.Green;
            this.btn_edit_inventario.TabIndex = 25;
            this.btn_edit_inventario.Text = "✅ EDITAR";
            this.btn_edit_inventario.UseSelectable = true;
            this.btn_edit_inventario.UseStyleColors = true;
            this.btn_edit_inventario.Click += new System.EventHandler(this.btn_edit_inventario_Click);
            // 
            // PNL_dgInventario
            // 
            this.PNL_dgInventario.Controls.Add(this.materialCard2);
            this.PNL_dgInventario.Dock = System.Windows.Forms.DockStyle.Top;
            this.PNL_dgInventario.Location = new System.Drawing.Point(0, 0);
            this.PNL_dgInventario.Name = "PNL_dgInventario";
            this.PNL_dgInventario.Padding = new System.Windows.Forms.Padding(2);
            this.PNL_dgInventario.Size = new System.Drawing.Size(1148, 395);
            this.PNL_dgInventario.TabIndex = 12;
            // 
            // materialCard2
            // 
            this.materialCard2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard2.Controls.Add(this.grid_Inventario);
            this.materialCard2.Depth = 0;
            this.materialCard2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialCard2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard2.Location = new System.Drawing.Point(2, 2);
            this.materialCard2.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard2.Name = "materialCard2";
            this.materialCard2.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard2.Size = new System.Drawing.Size(1144, 391);
            this.materialCard2.TabIndex = 10;
            // 
            // grid_Inventario
            // 
            this.grid_Inventario.AllowUserToAddRows = false;
            this.grid_Inventario.AllowUserToDeleteRows = false;
            this.grid_Inventario.AllowUserToResizeRows = false;
            this.grid_Inventario.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid_Inventario.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grid_Inventario.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid_Inventario.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.grid_Inventario.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid_Inventario.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grid_Inventario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid_Inventario.Cursor = System.Windows.Forms.Cursors.Default;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid_Inventario.DefaultCellStyle = dataGridViewCellStyle2;
            this.grid_Inventario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid_Inventario.EnableHeadersVisualStyles = false;
            this.grid_Inventario.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.grid_Inventario.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grid_Inventario.Location = new System.Drawing.Point(14, 14);
            this.grid_Inventario.Name = "grid_Inventario";
            this.grid_Inventario.ReadOnly = true;
            this.grid_Inventario.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid_Inventario.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.grid_Inventario.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grid_Inventario.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid_Inventario.Size = new System.Drawing.Size(1116, 363);
            this.grid_Inventario.TabIndex = 8;
            this.grid_Inventario.SelectionChanged += new System.EventHandler(this.grid_Inventario_SelectionChanged);
            // 
            // btn_delete_inventario
            // 
            this.btn_delete_inventario.Location = new System.Drawing.Point(146, 409);
            this.btn_delete_inventario.Name = "btn_delete_inventario";
            this.btn_delete_inventario.Size = new System.Drawing.Size(120, 35);
            this.btn_delete_inventario.TabIndex = 24;
            this.btn_delete_inventario.Text = "🗑️ ELIMINAR";
            this.btn_delete_inventario.UseSelectable = true;
            this.btn_delete_inventario.Click += new System.EventHandler(this.btn_delete_inventario_Click);
            // 
            // tabIndividual
            // 
            this.tabIndividual.Controls.Add(this.pnlIndividual);
            this.tabIndividual.HorizontalScrollbarBarColor = true;
            this.tabIndividual.HorizontalScrollbarHighlightOnWheel = false;
            this.tabIndividual.HorizontalScrollbarSize = 10;
            this.tabIndividual.Location = new System.Drawing.Point(4, 38);
            this.tabIndividual.Name = "tabIndividual";
            this.tabIndividual.Size = new System.Drawing.Size(1148, 446);
            this.tabIndividual.TabIndex = 0;
            this.tabIndividual.Text = "📝 CARGA INDIVIDUAL";
            this.tabIndividual.VerticalScrollbarBarColor = true;
            this.tabIndividual.VerticalScrollbarHighlightOnWheel = false;
            this.tabIndividual.VerticalScrollbarSize = 10;
            // 
            // pnlIndividual
            // 
            this.pnlIndividual.BackColor = System.Drawing.Color.White;
            this.pnlIndividual.Controls.Add(this.metroLabel2);
            this.pnlIndividual.Controls.Add(this.cmbTurno);
            this.pnlIndividual.Controls.Add(this.lblCostoReferencia);
            this.pnlIndividual.Controls.Add(this.metroLabel1);
            this.pnlIndividual.Controls.Add(this.cmbTipoContenedor);
            this.pnlIndividual.Controls.Add(this.btnLimpiar);
            this.pnlIndividual.Controls.Add(this.btnAgregar);
            this.pnlIndividual.Controls.Add(this.txtDescripcion);
            this.pnlIndividual.Controls.Add(this.lblDescripcion);
            this.pnlIndividual.Controls.Add(this.cmbTipoCarga);
            this.pnlIndividual.Controls.Add(this.lblTipoCarga);
            this.pnlIndividual.Controls.Add(this.cmbUbicacion);
            this.pnlIndividual.Controls.Add(this.lblUbicacion);
            this.pnlIndividual.Controls.Add(this.cmbEstado);
            this.pnlIndividual.Controls.Add(this.lblEstado);
            this.pnlIndividual.Controls.Add(this.dtpFechaProduccion);
            this.pnlIndividual.Controls.Add(this.lblFechaProd);
            this.pnlIndividual.Controls.Add(this.txtHumedad);
            this.pnlIndividual.Controls.Add(this.lblHumedad);
            this.pnlIndividual.Controls.Add(this.txtCosto);
            this.pnlIndividual.Controls.Add(this.lblCosto);
            this.pnlIndividual.Controls.Add(this.txtKilos);
            this.pnlIndividual.Controls.Add(this.lblKilos);
            this.pnlIndividual.Controls.Add(this.txtLote);
            this.pnlIndividual.Controls.Add(this.lblLote);
            this.pnlIndividual.Controls.Add(this.txtOP);
            this.pnlIndividual.Controls.Add(this.lblOP);
            this.pnlIndividual.Controls.Add(this.txtNoCajon);
            this.pnlIndividual.Controls.Add(this.lblNoCajon);
            this.pnlIndividual.Location = new System.Drawing.Point(20, 20);
            this.pnlIndividual.Name = "pnlIndividual";
            this.pnlIndividual.Size = new System.Drawing.Size(1060, 450);
            this.pnlIndividual.TabIndex = 2;
            // 
            // metroLabel2
            // 
            this.metroLabel2.AutoSize = true;
            this.metroLabel2.Location = new System.Drawing.Point(405, 247);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(41, 19);
            this.metroLabel2.TabIndex = 28;
            this.metroLabel2.Text = "Turno";
            // 
            // cmbTurno
            // 
            this.cmbTurno.FormattingEnabled = true;
            this.cmbTurno.ItemHeight = 23;
            this.cmbTurno.Items.AddRange(new object[] {
            "1",
            "2",
            "3"});
            this.cmbTurno.Location = new System.Drawing.Point(565, 247);
            this.cmbTurno.Name = "cmbTurno";
            this.cmbTurno.Size = new System.Drawing.Size(200, 29);
            this.cmbTurno.TabIndex = 27;
            this.cmbTurno.UseSelectable = true;
            // 
            // lblCostoReferencia
            // 
            this.lblCostoReferencia.AutoSize = true;
            this.lblCostoReferencia.Location = new System.Drawing.Point(166, 257);
            this.lblCostoReferencia.Name = "lblCostoReferencia";
            this.lblCostoReferencia.Size = new System.Drawing.Size(25, 19);
            this.lblCostoReferencia.TabIndex = 26;
            this.lblCostoReferencia.Text = "    ";
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.Location = new System.Drawing.Point(405, 196);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(83, 19);
            this.metroLabel1.TabIndex = 25;
            this.metroLabel1.Text = "Contenedor:";
            // 
            // cmbTipoContenedor
            // 
            this.cmbTipoContenedor.FormattingEnabled = true;
            this.cmbTipoContenedor.ItemHeight = 23;
            this.cmbTipoContenedor.Items.AddRange(new object[] {
            "Cajon",
            "Caja",
            "Bolsa"});
            this.cmbTipoContenedor.Location = new System.Drawing.Point(565, 196);
            this.cmbTipoContenedor.Name = "cmbTipoContenedor";
            this.cmbTipoContenedor.Size = new System.Drawing.Size(200, 29);
            this.cmbTipoContenedor.TabIndex = 24;
            this.cmbTipoContenedor.UseSelectable = true;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(366, 375);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(120, 35);
            this.btnLimpiar.TabIndex = 23;
            this.btnLimpiar.Text = "🗑️ LIMPIAR";
            this.btnLimpiar.UseSelectable = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(166, 375);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(180, 35);
            this.btnAgregar.TabIndex = 22;
            this.btnAgregar.Text = "➕ AGREGAR A LISTA";
            this.btnAgregar.UseSelectable = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // txtDescripcion
            // 
            // 
            // 
            // 
            this.txtDescripcion.CustomButton.Image = null;
            this.txtDescripcion.CustomButton.Location = new System.Drawing.Point(542, 2);
            this.txtDescripcion.CustomButton.Name = "";
            this.txtDescripcion.CustomButton.Size = new System.Drawing.Size(55, 55);
            this.txtDescripcion.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtDescripcion.CustomButton.TabIndex = 1;
            this.txtDescripcion.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtDescripcion.CustomButton.UseSelectable = true;
            this.txtDescripcion.CustomButton.Visible = false;
            this.txtDescripcion.Lines = new string[0];
            this.txtDescripcion.Location = new System.Drawing.Point(166, 295);
            this.txtDescripcion.MaxLength = 32767;
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.PasswordChar = '\0';
            this.txtDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtDescripcion.SelectedText = "";
            this.txtDescripcion.SelectionLength = 0;
            this.txtDescripcion.SelectionStart = 0;
            this.txtDescripcion.ShortcutsEnabled = true;
            this.txtDescripcion.Size = new System.Drawing.Size(600, 60);
            this.txtDescripcion.TabIndex = 21;
            this.txtDescripcion.UseSelectable = true;
            this.txtDescripcion.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtDescripcion.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Location = new System.Drawing.Point(36, 295);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(126, 19);
            this.lblDescripcion.TabIndex = 20;
            this.lblDescripcion.Text = "Descripción / Notas:";
            // 
            // cmbTipoCarga
            // 
            this.cmbTipoCarga.FormattingEnabled = true;
            this.cmbTipoCarga.ItemHeight = 23;
            this.cmbTipoCarga.Items.AddRange(new object[] {
            "inicial",
            "adicional",
            "ajuste"});
            this.cmbTipoCarga.Location = new System.Drawing.Point(166, 220);
            this.cmbTipoCarga.Name = "cmbTipoCarga";
            this.cmbTipoCarga.Size = new System.Drawing.Size(200, 29);
            this.cmbTipoCarga.TabIndex = 19;
            this.cmbTipoCarga.UseSelectable = true;
            // 
            // lblTipoCarga
            // 
            this.lblTipoCarga.AutoSize = true;
            this.lblTipoCarga.Location = new System.Drawing.Point(20, 220);
            this.lblTipoCarga.Name = "lblTipoCarga";
            this.lblTipoCarga.Size = new System.Drawing.Size(97, 19);
            this.lblTipoCarga.TabIndex = 18;
            this.lblTipoCarga.Text = "Tipo de Carga:";
            // 
            // cmbUbicacion
            // 
            this.cmbUbicacion.FormattingEnabled = true;
            this.cmbUbicacion.ItemHeight = 23;
            this.cmbUbicacion.Location = new System.Drawing.Point(565, 147);
            this.cmbUbicacion.Name = "cmbUbicacion";
            this.cmbUbicacion.Size = new System.Drawing.Size(200, 29);
            this.cmbUbicacion.TabIndex = 17;
            this.cmbUbicacion.UseSelectable = true;
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.AutoSize = true;
            this.lblUbicacion.Location = new System.Drawing.Point(405, 150);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(69, 19);
            this.lblUbicacion.TabIndex = 16;
            this.lblUbicacion.Text = "Ubicación:";
            // 
            // cmbEstado
            // 
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.ItemHeight = 23;
            this.cmbEstado.Location = new System.Drawing.Point(166, 180);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(200, 29);
            this.cmbEstado.TabIndex = 15;
            this.cmbEstado.UseSelectable = true;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(20, 180);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(51, 19);
            this.lblEstado.TabIndex = 14;
            this.lblEstado.Text = "Estado:";
            // 
            // dtpFechaProduccion
            // 
            this.dtpFechaProduccion.Location = new System.Drawing.Point(166, 140);
            this.dtpFechaProduccion.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtpFechaProduccion.Name = "dtpFechaProduccion";
            this.dtpFechaProduccion.Size = new System.Drawing.Size(200, 29);
            this.dtpFechaProduccion.TabIndex = 13;
            // 
            // lblFechaProd
            // 
            this.lblFechaProd.AutoSize = true;
            this.lblFechaProd.Location = new System.Drawing.Point(20, 140);
            this.lblFechaProd.Name = "lblFechaProd";
            this.lblFechaProd.Size = new System.Drawing.Size(116, 19);
            this.lblFechaProd.TabIndex = 12;
            this.lblFechaProd.Text = "Fecha Producción:";
            // 
            // txtHumedad
            // 
            // 
            // 
            // 
            this.txtHumedad.CustomButton.Image = null;
            this.txtHumedad.CustomButton.Location = new System.Drawing.Point(176, 1);
            this.txtHumedad.CustomButton.Name = "";
            this.txtHumedad.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtHumedad.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtHumedad.CustomButton.TabIndex = 1;
            this.txtHumedad.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtHumedad.CustomButton.UseSelectable = true;
            this.txtHumedad.CustomButton.Visible = false;
            this.txtHumedad.Lines = new string[0];
            this.txtHumedad.Location = new System.Drawing.Point(565, 100);
            this.txtHumedad.MaxLength = 32767;
            this.txtHumedad.Name = "txtHumedad";
            this.txtHumedad.PasswordChar = '\0';
            this.txtHumedad.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtHumedad.SelectedText = "";
            this.txtHumedad.SelectionLength = 0;
            this.txtHumedad.SelectionStart = 0;
            this.txtHumedad.ShortcutsEnabled = true;
            this.txtHumedad.Size = new System.Drawing.Size(200, 25);
            this.txtHumedad.TabIndex = 11;
            this.txtHumedad.UseSelectable = true;
            this.txtHumedad.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtHumedad.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtHumedad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtHumedad_KeyPress);
            // 
            // lblHumedad
            // 
            this.lblHumedad.AutoSize = true;
            this.lblHumedad.Location = new System.Drawing.Point(405, 100);
            this.lblHumedad.Name = "lblHumedad";
            this.lblHumedad.Size = new System.Drawing.Size(93, 19);
            this.lblHumedad.TabIndex = 10;
            this.lblHumedad.Text = "Humedad (%):";
            // 
            // txtCosto
            // 
            // 
            // 
            // 
            this.txtCosto.CustomButton.Image = null;
            this.txtCosto.CustomButton.Location = new System.Drawing.Point(126, 1);
            this.txtCosto.CustomButton.Name = "";
            this.txtCosto.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtCosto.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtCosto.CustomButton.TabIndex = 1;
            this.txtCosto.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtCosto.CustomButton.UseSelectable = true;
            this.txtCosto.CustomButton.Visible = false;
            this.txtCosto.Lines = new string[0];
            this.txtCosto.Location = new System.Drawing.Point(166, 100);
            this.txtCosto.MaxLength = 32767;
            this.txtCosto.Name = "txtCosto";
            this.txtCosto.PasswordChar = '\0';
            this.txtCosto.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtCosto.SelectedText = "";
            this.txtCosto.SelectionLength = 0;
            this.txtCosto.SelectionStart = 0;
            this.txtCosto.ShortcutsEnabled = true;
            this.txtCosto.Size = new System.Drawing.Size(150, 25);
            this.txtCosto.TabIndex = 9;
            this.txtCosto.UseSelectable = true;
            this.txtCosto.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtCosto.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblCosto
            // 
            this.lblCosto.AutoSize = true;
            this.lblCosto.Location = new System.Drawing.Point(20, 100);
            this.lblCosto.Name = "lblCosto";
            this.lblCosto.Size = new System.Drawing.Size(65, 19);
            this.lblCosto.TabIndex = 8;
            this.lblCosto.Text = "Costo ($):";
            // 
            // txtKilos
            // 
            // 
            // 
            // 
            this.txtKilos.CustomButton.Image = null;
            this.txtKilos.CustomButton.Location = new System.Drawing.Point(176, 1);
            this.txtKilos.CustomButton.Name = "";
            this.txtKilos.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtKilos.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtKilos.CustomButton.TabIndex = 1;
            this.txtKilos.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtKilos.CustomButton.UseSelectable = true;
            this.txtKilos.CustomButton.Visible = false;
            this.txtKilos.Lines = new string[0];
            this.txtKilos.Location = new System.Drawing.Point(565, 60);
            this.txtKilos.MaxLength = 32767;
            this.txtKilos.Name = "txtKilos";
            this.txtKilos.PasswordChar = '\0';
            this.txtKilos.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtKilos.SelectedText = "";
            this.txtKilos.SelectionLength = 0;
            this.txtKilos.SelectionStart = 0;
            this.txtKilos.ShortcutsEnabled = true;
            this.txtKilos.Size = new System.Drawing.Size(200, 25);
            this.txtKilos.TabIndex = 7;
            this.txtKilos.UseSelectable = true;
            this.txtKilos.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtKilos.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtKilos.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtKilos_KeyPress);
            // 
            // lblKilos
            // 
            this.lblKilos.AutoSize = true;
            this.lblKilos.Location = new System.Drawing.Point(405, 60);
            this.lblKilos.Name = "lblKilos";
            this.lblKilos.Size = new System.Drawing.Size(64, 19);
            this.lblKilos.TabIndex = 6;
            this.lblKilos.Text = "Kilos (kg):";
            // 
            // txtLote
            // 
            // 
            // 
            // 
            this.txtLote.CustomButton.Image = null;
            this.txtLote.CustomButton.Location = new System.Drawing.Point(126, 1);
            this.txtLote.CustomButton.Name = "";
            this.txtLote.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtLote.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtLote.CustomButton.TabIndex = 1;
            this.txtLote.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtLote.CustomButton.UseSelectable = true;
            this.txtLote.CustomButton.Visible = false;
            this.txtLote.Lines = new string[0];
            this.txtLote.Location = new System.Drawing.Point(166, 60);
            this.txtLote.MaxLength = 32767;
            this.txtLote.Name = "txtLote";
            this.txtLote.PasswordChar = '\0';
            this.txtLote.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtLote.SelectedText = "";
            this.txtLote.SelectionLength = 0;
            this.txtLote.SelectionStart = 0;
            this.txtLote.ShortcutsEnabled = true;
            this.txtLote.Size = new System.Drawing.Size(150, 25);
            this.txtLote.TabIndex = 5;
            this.txtLote.UseSelectable = true;
            this.txtLote.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtLote.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblLote
            // 
            this.lblLote.AutoSize = true;
            this.lblLote.Location = new System.Drawing.Point(20, 60);
            this.lblLote.Name = "lblLote";
            this.lblLote.Size = new System.Drawing.Size(37, 19);
            this.lblLote.TabIndex = 4;
            this.lblLote.Text = "Lote:";
            // 
            // txtOP
            // 
            // 
            // 
            // 
            this.txtOP.CustomButton.Image = null;
            this.txtOP.CustomButton.Location = new System.Drawing.Point(176, 1);
            this.txtOP.CustomButton.Name = "";
            this.txtOP.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtOP.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtOP.CustomButton.TabIndex = 1;
            this.txtOP.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtOP.CustomButton.UseSelectable = true;
            this.txtOP.CustomButton.Visible = false;
            this.txtOP.Lines = new string[0];
            this.txtOP.Location = new System.Drawing.Point(565, 20);
            this.txtOP.MaxLength = 32767;
            this.txtOP.Name = "txtOP";
            this.txtOP.PasswordChar = '\0';
            this.txtOP.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtOP.SelectedText = "";
            this.txtOP.SelectionLength = 0;
            this.txtOP.SelectionStart = 0;
            this.txtOP.ShortcutsEnabled = true;
            this.txtOP.Size = new System.Drawing.Size(200, 25);
            this.txtOP.TabIndex = 3;
            this.txtOP.UseSelectable = true;
            this.txtOP.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtOP.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtOP.TextChanged += new System.EventHandler(this.txtOP_TextChanged);
            this.txtOP.Leave += new System.EventHandler(this.txtOP_Leave);
            // 
            // lblOP
            // 
            this.lblOP.AutoSize = true;
            this.lblOP.Location = new System.Drawing.Point(405, 20);
            this.lblOP.Name = "lblOP";
            this.lblOP.Size = new System.Drawing.Size(151, 19);
            this.lblOP.TabIndex = 2;
            this.lblOP.Text = "OP (Orden Producción):";
            // 
            // txtNoCajon
            // 
            // 
            // 
            // 
            this.txtNoCajon.CustomButton.Image = null;
            this.txtNoCajon.CustomButton.Location = new System.Drawing.Point(126, 1);
            this.txtNoCajon.CustomButton.Name = "";
            this.txtNoCajon.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtNoCajon.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtNoCajon.CustomButton.TabIndex = 1;
            this.txtNoCajon.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtNoCajon.CustomButton.UseSelectable = true;
            this.txtNoCajon.CustomButton.Visible = false;
            this.txtNoCajon.Lines = new string[0];
            this.txtNoCajon.Location = new System.Drawing.Point(166, 20);
            this.txtNoCajon.MaxLength = 32767;
            this.txtNoCajon.Name = "txtNoCajon";
            this.txtNoCajon.PasswordChar = '\0';
            this.txtNoCajon.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtNoCajon.SelectedText = "";
            this.txtNoCajon.SelectionLength = 0;
            this.txtNoCajon.SelectionStart = 0;
            this.txtNoCajon.ShortcutsEnabled = true;
            this.txtNoCajon.Size = new System.Drawing.Size(150, 25);
            this.txtNoCajon.TabIndex = 1;
            this.txtNoCajon.UseSelectable = true;
            this.txtNoCajon.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtNoCajon.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtNoCajon.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNoCajon_KeyPress);
            // 
            // lblNoCajon
            // 
            this.lblNoCajon.AutoSize = true;
            this.lblNoCajon.Location = new System.Drawing.Point(20, 20);
            this.lblNoCajon.Name = "lblNoCajon";
            this.lblNoCajon.Size = new System.Drawing.Size(140, 19);
            this.lblNoCajon.TabIndex = 0;
            this.lblNoCajon.Text = "Número de Empaque:";
            // 
            // tabMasiva
            // 
            this.tabMasiva.Controls.Add(this.lblTotalRegistros);
            this.tabMasiva.Controls.Add(this.btnEliminarFila);
            this.tabMasiva.Controls.Add(this.btnAgregarFila);
            this.tabMasiva.Controls.Add(this.dgvCajones);
            this.tabMasiva.HorizontalScrollbarBarColor = true;
            this.tabMasiva.HorizontalScrollbarHighlightOnWheel = false;
            this.tabMasiva.HorizontalScrollbarSize = 10;
            this.tabMasiva.Location = new System.Drawing.Point(4, 38);
            this.tabMasiva.Name = "tabMasiva";
            this.tabMasiva.Size = new System.Drawing.Size(1148, 446);
            this.tabMasiva.TabIndex = 1;
            this.tabMasiva.Text = "📋 CARGA MASIVA";
            this.tabMasiva.VerticalScrollbarBarColor = true;
            this.tabMasiva.VerticalScrollbarHighlightOnWheel = false;
            this.tabMasiva.VerticalScrollbarSize = 10;
            // 
            // lblTotalRegistros
            // 
            this.lblTotalRegistros.AutoSize = true;
            this.lblTotalRegistros.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTotalRegistros.Location = new System.Drawing.Point(300, 395);
            this.lblTotalRegistros.Name = "lblTotalRegistros";
            this.lblTotalRegistros.Size = new System.Drawing.Size(121, 19);
            this.lblTotalRegistros.TabIndex = 25;
            this.lblTotalRegistros.Text = "Total registros: 0";
            // 
            // btnEliminarFila
            // 
            this.btnEliminarFila.Location = new System.Drawing.Point(150, 390);
            this.btnEliminarFila.Name = "btnEliminarFila";
            this.btnEliminarFila.Size = new System.Drawing.Size(120, 35);
            this.btnEliminarFila.Style = MetroFramework.MetroColorStyle.Red;
            this.btnEliminarFila.TabIndex = 24;
            this.btnEliminarFila.Text = "🗑️ ELIMINAR FILA";
            this.btnEliminarFila.UseSelectable = true;
            this.btnEliminarFila.UseStyleColors = true;
            this.btnEliminarFila.Click += new System.EventHandler(this.btnEliminarFila_Click);
            // 
            // btnAgregarFila
            // 
            this.btnAgregarFila.Location = new System.Drawing.Point(20, 390);
            this.btnAgregarFila.Name = "btnAgregarFila";
            this.btnAgregarFila.Size = new System.Drawing.Size(120, 35);
            this.btnAgregarFila.Style = MetroFramework.MetroColorStyle.Blue;
            this.btnAgregarFila.TabIndex = 23;
            this.btnAgregarFila.Text = "➕ AGREGAR FILA";
            this.btnAgregarFila.UseSelectable = true;
            this.btnAgregarFila.UseStyleColors = true;
            this.btnAgregarFila.Click += new System.EventHandler(this.btnAgregarFila_Click);
            // 
            // dgvCajones
            // 
            this.dgvCajones.AllowUserToAddRows = false;
            this.dgvCajones.AllowUserToResizeRows = false;
            this.dgvCajones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCajones.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvCajones.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCajones.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvCajones.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCajones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvCajones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCajones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.no_cajon,
            this.op,
            this.contenedor_combo,
            this.lote,
            this.kilos,
            this.costo,
            this.humedad,
            this.fecha_produccion,
            this.descripcion,
            this.id_estado,
            this.ubicacion_combo,
            this.tipo_carga,
            this.estado_combo,
            this.turno_combo});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCajones.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvCajones.EnableHeadersVisualStyles = false;
            this.dgvCajones.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.dgvCajones.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvCajones.Location = new System.Drawing.Point(20, 20);
            this.dgvCajones.Name = "dgvCajones";
            this.dgvCajones.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCajones.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvCajones.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvCajones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCajones.Size = new System.Drawing.Size(1040, 350);
            this.dgvCajones.TabIndex = 2;
            // 
            // no_cajon
            // 
            dataGridViewCellStyle5.NullValue = null;
            this.no_cajon.DefaultCellStyle = dataGridViewCellStyle5;
            this.no_cajon.HeaderText = "No. Cajón";
            this.no_cajon.Name = "no_cajon";
            // 
            // op
            // 
            this.op.HeaderText = "OP";
            this.op.Name = "op";
            // 
            // contenedor_combo
            // 
            this.contenedor_combo.HeaderText = "Contenedor";
            this.contenedor_combo.Items.AddRange(new object[] {
            "Cajon",
            "Caja",
            "Bolsa"});
            this.contenedor_combo.Name = "contenedor_combo";
            // 
            // lote
            // 
            this.lote.HeaderText = "Lote";
            this.lote.Name = "lote";
            // 
            // kilos
            // 
            this.kilos.HeaderText = "Kilos";
            this.kilos.Name = "kilos";
            // 
            // costo
            // 
            this.costo.HeaderText = "Costo";
            this.costo.Name = "costo";
            // 
            // humedad
            // 
            this.humedad.HeaderText = "Humedad";
            this.humedad.Name = "humedad";
            // 
            // fecha_produccion
            // 
            this.fecha_produccion.HeaderText = "Fecha Producción";
            this.fecha_produccion.Name = "fecha_produccion";
            // 
            // descripcion
            // 
            this.descripcion.HeaderText = "Descripción";
            this.descripcion.Name = "descripcion";
            // 
            // id_estado
            // 
            this.id_estado.HeaderText = "id_estado";
            this.id_estado.Name = "id_estado";
            this.id_estado.Visible = false;
            // 
            // ubicacion_combo
            // 
            this.ubicacion_combo.HeaderText = "Ubicación";
            this.ubicacion_combo.Name = "ubicacion_combo";
            this.ubicacion_combo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ubicacion_combo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // tipo_carga
            // 
            this.tipo_carga.HeaderText = "Tipo Carga";
            this.tipo_carga.Items.AddRange(new object[] {
            "inicial",
            "adicional",
            "ajuste"});
            this.tipo_carga.Name = "tipo_carga";
            this.tipo_carga.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.tipo_carga.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // estado_combo
            // 
            this.estado_combo.HeaderText = "Estado";
            this.estado_combo.Name = "estado_combo";
            // 
            // turno_combo
            // 
            this.turno_combo.HeaderText = "Turno";
            this.turno_combo.Items.AddRange(new object[] {
            "1",
            "2",
            "3"});
            this.turno_combo.Name = "turno_combo";
            // 
            // tabTrazabilidad
            // 
            this.tabTrazabilidad.BackColor = System.Drawing.Color.White;
            this.tabTrazabilidad.Controls.Add(this.pnlTrazabilidad);
            this.tabTrazabilidad.Location = new System.Drawing.Point(4, 38);
            this.tabTrazabilidad.Name = "tabTrazabilidad";
            this.tabTrazabilidad.Size = new System.Drawing.Size(1148, 446);
            this.tabTrazabilidad.TabIndex = 3;
            this.tabTrazabilidad.Text = "📜 TRAZABILIDAD COMPLETA";
            // 
            // pnlTrazabilidad
            // 
            this.pnlTrazabilidad.Controls.Add(this.pnlFiltrosTrazabilidad);
            this.pnlTrazabilidad.Controls.Add(this.panel2);
            this.pnlTrazabilidad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrazabilidad.Location = new System.Drawing.Point(0, 0);
            this.pnlTrazabilidad.Name = "pnlTrazabilidad";
            this.pnlTrazabilidad.Size = new System.Drawing.Size(1148, 446);
            this.pnlTrazabilidad.TabIndex = 26;
            // 
            // pnlFiltrosTrazabilidad
            // 
            this.pnlFiltrosTrazabilidad.Controls.Add(this.btnBorrarFiltro);
            this.pnlFiltrosTrazabilidad.Controls.Add(this.btnExportarTrazabilidad);
            this.pnlFiltrosTrazabilidad.Controls.Add(this.lblFechaFin);
            this.pnlFiltrosTrazabilidad.Controls.Add(this.lblFechaInicio);
            this.pnlFiltrosTrazabilidad.Controls.Add(this.lblBuscar);
            this.pnlFiltrosTrazabilidad.Controls.Add(this.btnFiltrarTrazabilidad);
            this.pnlFiltrosTrazabilidad.Controls.Add(this.dtpFechaFin);
            this.pnlFiltrosTrazabilidad.Controls.Add(this.dtpFechaInicio);
            this.pnlFiltrosTrazabilidad.Controls.Add(this.txtBuscarTrazabilidad);
            this.pnlFiltrosTrazabilidad.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFiltrosTrazabilidad.Location = new System.Drawing.Point(0, 315);
            this.pnlFiltrosTrazabilidad.Name = "pnlFiltrosTrazabilidad";
            this.pnlFiltrosTrazabilidad.Size = new System.Drawing.Size(1148, 131);
            this.pnlFiltrosTrazabilidad.TabIndex = 14;
            // 
            // btnBorrarFiltro
            // 
            this.btnBorrarFiltro.Location = new System.Drawing.Point(502, 60);
            this.btnBorrarFiltro.Name = "btnBorrarFiltro";
            this.btnBorrarFiltro.Size = new System.Drawing.Size(100, 29);
            this.btnBorrarFiltro.Style = MetroFramework.MetroColorStyle.Orange;
            this.btnBorrarFiltro.TabIndex = 30;
            this.btnBorrarFiltro.Text = "🧹 Limpiar Filtros";
            this.btnBorrarFiltro.UseSelectable = true;
            this.btnBorrarFiltro.UseStyleColors = true;
            this.btnBorrarFiltro.Click += new System.EventHandler(this.btnBorrarFiltro_Click);
            // 
            // btnExportarTrazabilidad
            // 
            this.btnExportarTrazabilidad.Location = new System.Drawing.Point(608, 60);
            this.btnExportarTrazabilidad.Name = "btnExportarTrazabilidad";
            this.btnExportarTrazabilidad.Size = new System.Drawing.Size(100, 29);
            this.btnExportarTrazabilidad.Style = MetroFramework.MetroColorStyle.Green;
            this.btnExportarTrazabilidad.TabIndex = 29;
            this.btnExportarTrazabilidad.Text = "📊 EXPORTAR";
            this.btnExportarTrazabilidad.UseSelectable = true;
            this.btnExportarTrazabilidad.UseStyleColors = true;
            this.btnExportarTrazabilidad.Click += new System.EventHandler(this.btnExportarTrazabilidad_Click);
            // 
            // lblFechaFin
            // 
            this.lblFechaFin.AutoSize = true;
            this.lblFechaFin.Location = new System.Drawing.Point(329, 15);
            this.lblFechaFin.Name = "lblFechaFin";
            this.lblFechaFin.Size = new System.Drawing.Size(67, 19);
            this.lblFechaFin.TabIndex = 28;
            this.lblFechaFin.Text = "Fecha Fin:";
            // 
            // lblFechaInicio
            // 
            this.lblFechaInicio.AutoSize = true;
            this.lblFechaInicio.Location = new System.Drawing.Point(20, 15);
            this.lblFechaInicio.Name = "lblFechaInicio";
            this.lblFechaInicio.Size = new System.Drawing.Size(80, 19);
            this.lblFechaInicio.TabIndex = 27;
            this.lblFechaInicio.Text = "Fecha Inicio:";
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(49, 64);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(51, 19);
            this.lblBuscar.TabIndex = 26;
            this.lblBuscar.Text = "Buscar:";
            // 
            // btnFiltrarTrazabilidad
            // 
            this.btnFiltrarTrazabilidad.Location = new System.Drawing.Point(396, 60);
            this.btnFiltrarTrazabilidad.Name = "btnFiltrarTrazabilidad";
            this.btnFiltrarTrazabilidad.Size = new System.Drawing.Size(100, 29);
            this.btnFiltrarTrazabilidad.Style = MetroFramework.MetroColorStyle.Blue;
            this.btnFiltrarTrazabilidad.TabIndex = 25;
            this.btnFiltrarTrazabilidad.Text = "🔍 FILTRAR";
            this.btnFiltrarTrazabilidad.UseSelectable = true;
            this.btnFiltrarTrazabilidad.UseStyleColors = true;
            this.btnFiltrarTrazabilidad.Click += new System.EventHandler(this.btnFiltrarTrazabilidad_Click);
            // 
            // dtpFechaFin
            // 
            this.dtpFechaFin.Location = new System.Drawing.Point(402, 10);
            this.dtpFechaFin.MinimumSize = new System.Drawing.Size(4, 29);
            this.dtpFechaFin.Name = "dtpFechaFin";
            this.dtpFechaFin.Size = new System.Drawing.Size(200, 29);
            this.dtpFechaFin.TabIndex = 14;
            // 
            // dtpFechaInicio
            // 
            this.dtpFechaInicio.Location = new System.Drawing.Point(110, 10);
            this.dtpFechaInicio.MinimumSize = new System.Drawing.Size(4, 29);
            this.dtpFechaInicio.Name = "dtpFechaInicio";
            this.dtpFechaInicio.Size = new System.Drawing.Size(200, 29);
            this.dtpFechaInicio.TabIndex = 13;
            // 
            // txtBuscarTrazabilidad
            // 
            // 
            // 
            // 
            this.txtBuscarTrazabilidad.CustomButton.Image = null;
            this.txtBuscarTrazabilidad.CustomButton.Location = new System.Drawing.Point(118, 1);
            this.txtBuscarTrazabilidad.CustomButton.Name = "";
            this.txtBuscarTrazabilidad.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtBuscarTrazabilidad.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtBuscarTrazabilidad.CustomButton.TabIndex = 1;
            this.txtBuscarTrazabilidad.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtBuscarTrazabilidad.CustomButton.UseSelectable = true;
            this.txtBuscarTrazabilidad.CustomButton.Visible = false;
            this.txtBuscarTrazabilidad.Lines = new string[0];
            this.txtBuscarTrazabilidad.Location = new System.Drawing.Point(110, 64);
            this.txtBuscarTrazabilidad.MaxLength = 32767;
            this.txtBuscarTrazabilidad.Name = "txtBuscarTrazabilidad";
            this.txtBuscarTrazabilidad.PasswordChar = '\0';
            this.txtBuscarTrazabilidad.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBuscarTrazabilidad.SelectedText = "";
            this.txtBuscarTrazabilidad.SelectionLength = 0;
            this.txtBuscarTrazabilidad.SelectionStart = 0;
            this.txtBuscarTrazabilidad.ShortcutsEnabled = true;
            this.txtBuscarTrazabilidad.Size = new System.Drawing.Size(142, 25);
            this.txtBuscarTrazabilidad.TabIndex = 12;
            this.txtBuscarTrazabilidad.UseSelectable = true;
            this.txtBuscarTrazabilidad.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtBuscarTrazabilidad.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.materialCard1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(2);
            this.panel2.Size = new System.Drawing.Size(1148, 300);
            this.panel2.TabIndex = 13;
            // 
            // materialCard1
            // 
            this.materialCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard1.Controls.Add(this.gridTrazabilidadGeneral);
            this.materialCard1.Depth = 0;
            this.materialCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialCard1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard1.Location = new System.Drawing.Point(2, 2);
            this.materialCard1.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard1.Name = "materialCard1";
            this.materialCard1.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard1.Size = new System.Drawing.Size(1144, 296);
            this.materialCard1.TabIndex = 10;
            // 
            // gridTrazabilidadGeneral
            // 
            this.gridTrazabilidadGeneral.AllowUserToAddRows = false;
            this.gridTrazabilidadGeneral.AllowUserToDeleteRows = false;
            this.gridTrazabilidadGeneral.AllowUserToResizeRows = false;
            this.gridTrazabilidadGeneral.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridTrazabilidadGeneral.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridTrazabilidadGeneral.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridTrazabilidadGeneral.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridTrazabilidadGeneral.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridTrazabilidadGeneral.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.gridTrazabilidadGeneral.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridTrazabilidadGeneral.Cursor = System.Windows.Forms.Cursors.Default;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridTrazabilidadGeneral.DefaultCellStyle = dataGridViewCellStyle9;
            this.gridTrazabilidadGeneral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridTrazabilidadGeneral.EnableHeadersVisualStyles = false;
            this.gridTrazabilidadGeneral.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridTrazabilidadGeneral.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridTrazabilidadGeneral.Location = new System.Drawing.Point(14, 14);
            this.gridTrazabilidadGeneral.Name = "gridTrazabilidadGeneral";
            this.gridTrazabilidadGeneral.ReadOnly = true;
            this.gridTrazabilidadGeneral.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridTrazabilidadGeneral.RowHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.gridTrazabilidadGeneral.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridTrazabilidadGeneral.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridTrazabilidadGeneral.Size = new System.Drawing.Size(1116, 268);
            this.gridTrazabilidadGeneral.TabIndex = 8;
            // 
            // pnlInferior
            // 
            this.pnlInferior.Controls.Add(this.metroButton1);
            this.pnlInferior.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInferior.HorizontalScrollbarBarColor = true;
            this.pnlInferior.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlInferior.HorizontalScrollbarSize = 10;
            this.pnlInferior.Location = new System.Drawing.Point(10, 548);
            this.pnlInferior.Name = "pnlInferior";
            this.pnlInferior.Size = new System.Drawing.Size(1156, 154);
            this.pnlInferior.Style = MetroFramework.MetroColorStyle.White;
            this.pnlInferior.TabIndex = 1;
            this.pnlInferior.UseStyleColors = true;
            this.pnlInferior.VerticalScrollbarBarColor = true;
            this.pnlInferior.VerticalScrollbarHighlightOnWheel = false;
            this.pnlInferior.VerticalScrollbarSize = 10;
            // 
            // metroButton1
            // 
            this.metroButton1.Location = new System.Drawing.Point(20, 15);
            this.metroButton1.Name = "metroButton1";
            this.metroButton1.Size = new System.Drawing.Size(250, 45);
            this.metroButton1.Style = MetroFramework.MetroColorStyle.Green;
            this.metroButton1.TabIndex = 24;
            this.metroButton1.Text = "✅ PROCESAR CARGA COMPLETA";
            this.metroButton1.UseSelectable = true;
            this.metroButton1.UseStyleColors = true;
            this.metroButton1.Click += new System.EventHandler(this.metroButton1_Click);
            // 
            // CargaInventariosform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1176, 735);
            this.Controls.Add(this.pnlInferior);
            this.Controls.Add(this.tabControl);
            this.Name = "CargaInventariosform";
            this.Padding = new System.Windows.Forms.Padding(10, 60, 10, 10);
            this.Text = "CARGA DE INVENTARIO";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.CargaInventariosform_Load);
            this.tabControl.ResumeLayout(false);
            this.tabInventario.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.PNL_dgInventario.ResumeLayout(false);
            this.materialCard2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid_Inventario)).EndInit();
            this.tabIndividual.ResumeLayout(false);
            this.pnlIndividual.ResumeLayout(false);
            this.pnlIndividual.PerformLayout();
            this.tabMasiva.ResumeLayout(false);
            this.tabMasiva.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCajones)).EndInit();
            this.tabTrazabilidad.ResumeLayout(false);
            this.pnlTrazabilidad.ResumeLayout(false);
            this.pnlFiltrosTrazabilidad.ResumeLayout(false);
            this.pnlFiltrosTrazabilidad.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.materialCard1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridTrazabilidadGeneral)).EndInit();
            this.pnlInferior.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroTabControl tabControl;
        private MetroFramework.Controls.MetroTabPage tabIndividual;
        private MetroFramework.Controls.MetroTabPage tabMasiva;
        private System.Windows.Forms.Panel pnlIndividual;
        private MetroFramework.Controls.MetroLabel lblNoCajon;
        private MetroFramework.Controls.MetroTextBox txtNoCajon;
        private MetroFramework.Controls.MetroLabel lblOP;
        private MetroFramework.Controls.MetroTextBox txtOP;
        private MetroFramework.Controls.MetroLabel lblLote;
        private MetroFramework.Controls.MetroTextBox txtLote;
        private MetroFramework.Controls.MetroLabel lblKilos;
        private MetroFramework.Controls.MetroTextBox txtKilos;
        private MetroFramework.Controls.MetroLabel lblCosto;
        private MetroFramework.Controls.MetroTextBox txtCosto;
        private MetroFramework.Controls.MetroLabel lblHumedad;
        private MetroFramework.Controls.MetroTextBox txtHumedad;
        private MetroFramework.Controls.MetroLabel lblFechaProd;
        private MetroFramework.Controls.MetroDateTime dtpFechaProduccion;
        private MetroFramework.Controls.MetroLabel lblEstado;
        private MetroFramework.Controls.MetroComboBox cmbEstado;
        private MetroFramework.Controls.MetroLabel lblUbicacion;
        private MetroFramework.Controls.MetroComboBox cmbUbicacion;
        private MetroFramework.Controls.MetroLabel lblTipoCarga;
        private MetroFramework.Controls.MetroComboBox cmbTipoCarga;
        private MetroFramework.Controls.MetroLabel lblDescripcion;
        private MetroFramework.Controls.MetroTextBox txtDescripcion;
        private MetroFramework.Controls.MetroButton btnLimpiar;
        private MetroFramework.Controls.MetroButton btnAgregar;
        private MetroFramework.Controls.MetroGrid dgvCajones;
        private MetroFramework.Controls.MetroButton btnAgregarFila;
        private MetroFramework.Controls.MetroButton btnEliminarFila;
        private MetroFramework.Controls.MetroLabel lblTotalRegistros;
        private MetroFramework.Controls.MetroPanel pnlInferior;
        private MetroFramework.Controls.MetroButton metroButton1;
        private MetroFramework.Controls.MetroComboBox cmbTipoContenedor;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Controls.MetroLabel lblCostoReferencia;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private MetroFramework.Controls.MetroComboBox cmbTurno;
        private System.Windows.Forms.DataGridViewTextBoxColumn no_cajon;
        private System.Windows.Forms.DataGridViewTextBoxColumn op;
        private System.Windows.Forms.DataGridViewComboBoxColumn contenedor_combo;
        private System.Windows.Forms.DataGridViewTextBoxColumn lote;
        private System.Windows.Forms.DataGridViewTextBoxColumn kilos;
        private System.Windows.Forms.DataGridViewTextBoxColumn costo;
        private System.Windows.Forms.DataGridViewTextBoxColumn humedad;
        private System.Windows.Forms.DataGridViewTextBoxColumn fecha_produccion;
        private System.Windows.Forms.DataGridViewTextBoxColumn descripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn id_estado;
        private System.Windows.Forms.DataGridViewComboBoxColumn ubicacion_combo;
        private System.Windows.Forms.DataGridViewComboBoxColumn tipo_carga;
        private System.Windows.Forms.DataGridViewComboBoxColumn estado_combo;
        private System.Windows.Forms.DataGridViewComboBoxColumn turno_combo;
        private System.Windows.Forms.TabPage tabInventario;
        private System.Windows.Forms.Panel PNL_dgInventario;
        private MaterialSkin.Controls.MaterialCard materialCard2;
        private MetroFramework.Controls.MetroGrid grid_Inventario;
        private MetroFramework.Controls.MetroButton btn_delete_inventario;
        private System.Windows.Forms.Panel panel1;
        private MetroFramework.Controls.MetroButton btn_edit_inventario;
        private System.Windows.Forms.TabPage tabTrazabilidad;
        private System.Windows.Forms.Panel pnlTrazabilidad;
        private System.Windows.Forms.Panel pnlFiltrosTrazabilidad;
        private System.Windows.Forms.Panel panel2;
        private MaterialSkin.Controls.MaterialCard materialCard1;
        private MetroFramework.Controls.MetroGrid gridTrazabilidadGeneral;
        private MetroFramework.Controls.MetroButton btnFiltrarTrazabilidad;
        private MetroFramework.Controls.MetroDateTime dtpFechaFin;
        private MetroFramework.Controls.MetroDateTime dtpFechaInicio;
        private MetroFramework.Controls.MetroTextBox txtBuscarTrazabilidad;
        private MetroFramework.Controls.MetroLabel lblFechaFin;
        private MetroFramework.Controls.MetroLabel lblFechaInicio;
        private MetroFramework.Controls.MetroLabel lblBuscar;
        private MetroFramework.Controls.MetroButton btnExportarTrazabilidad;
        private MetroFramework.Controls.MetroButton btnBorrarFiltro;
    }
}