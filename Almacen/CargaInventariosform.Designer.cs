using System.Windows.Forms;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CargaInventariosform));
            this.tabControl = new MetroFramework.Controls.MetroTabControl();
            this.tabInventario = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.card_filtros = new MaterialSkin.Controls.MaterialCard();
            this.cmbFiltroTipoContenedor = new MetroFramework.Controls.MetroComboBox();
            this.lblTipoContenedorFiltro = new MetroFramework.Controls.MetroLabel();
            this.lblFiltrosInfo_filtro = new MetroFramework.Controls.MetroLabel();
            this.btnLimpiarFiltrosInventario_filtro = new System.Windows.Forms.Button();
            this.btnFiltrarInventario_filtro = new System.Windows.Forms.Button();
            this.dtpFiltroFechaProdHasta_filtro = new MetroFramework.Controls.MetroDateTime();
            this.lblFechaProdSep = new MetroFramework.Controls.MetroLabel();
            this.dtpFiltroFechaProdDesde_filtro = new MetroFramework.Controls.MetroDateTime();
            this.lblFechaProdFiltro = new MetroFramework.Controls.MetroLabel();
            this.cmbFiltroUbicacion_filtro = new MetroFramework.Controls.MetroComboBox();
            this.lblUbicacionFiltro = new MetroFramework.Controls.MetroLabel();
            this.cmbFiltroEstado_filtro = new MetroFramework.Controls.MetroComboBox();
            this.lblEstadoFiltro = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroHumedadMax_filtro = new MetroFramework.Controls.MetroTextBox();
            this.lblHumedadSep = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroHumedadMin_filtro = new MetroFramework.Controls.MetroTextBox();
            this.lblHumedadFiltro = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroCostoMax_filtro = new MetroFramework.Controls.MetroTextBox();
            this.lblCostoSep = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroCostoMin_filtro = new MetroFramework.Controls.MetroTextBox();
            this.lblCostoFiltro = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroKilosMax_filtro = new MetroFramework.Controls.MetroTextBox();
            this.lblKilosSep = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroKilosMin_filtro = new MetroFramework.Controls.MetroTextBox();
            this.lblKilosFiltro = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroLote_filtro = new MetroFramework.Controls.MetroTextBox();
            this.lblLoteFiltro = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroOP_filtro = new MetroFramework.Controls.MetroTextBox();
            this.lblOPFiltro = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroCajon_filtro = new MetroFramework.Controls.MetroTextBox();
            this.lblCajon = new MetroFramework.Controls.MetroLabel();
            this.btn_expo_excel = new System.Windows.Forms.Button();
            this.btn_delete_inventario = new System.Windows.Forms.Button();
            this.btn_edit_inventario = new System.Windows.Forms.Button();
            this.PNL_dgInventario = new System.Windows.Forms.Panel();
            this.materialCard2 = new MaterialSkin.Controls.MaterialCard();
            this.grid_Inventario = new MetroFramework.Controls.MetroGrid();
            this.tabIndividual = new MetroFramework.Controls.MetroTabPage();
            this.pnlInferior = new MetroFramework.Controls.MetroPanel();
            this.btn_procesar = new MetroFramework.Controls.MetroButton();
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
            this.btnGuardarEdicion = new MetroFramework.Controls.MetroButton();
            this.tabMasiva = new MetroFramework.Controls.MetroTabPage();
            this.metroPanel1 = new MetroFramework.Controls.MetroPanel();
            this.btn_procesar2 = new MetroFramework.Controls.MetroButton();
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
            this.tabControl.SuspendLayout();
            this.tabInventario.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.card_filtros.SuspendLayout();
            this.PNL_dgInventario.SuspendLayout();
            this.materialCard2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_Inventario)).BeginInit();
            this.tabIndividual.SuspendLayout();
            this.pnlInferior.SuspendLayout();
            this.pnlIndividual.SuspendLayout();
            this.tabMasiva.SuspendLayout();
            this.metroPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCajones)).BeginInit();
            this.tabTrazabilidad.SuspendLayout();
            this.pnlTrazabilidad.SuspendLayout();
            this.pnlFiltrosTrazabilidad.SuspendLayout();
            this.panel2.SuspendLayout();
            this.materialCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTrazabilidadGeneral)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabInventario);
            this.tabControl.Controls.Add(this.tabIndividual);
            this.tabControl.Controls.Add(this.tabMasiva);
            this.tabControl.Controls.Add(this.tabTrazabilidad);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(10, 60);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 3;
            this.tabControl.Size = new System.Drawing.Size(1262, 721);
            this.tabControl.TabIndex = 0;
            this.tabControl.UseSelectable = true;
            // 
            // tabInventario
            // 
            this.tabInventario.BackColor = System.Drawing.Color.White;
            this.tabInventario.Controls.Add(this.panel1);
            this.tabInventario.Location = new System.Drawing.Point(4, 38);
            this.tabInventario.Name = "tabInventario";
            this.tabInventario.Size = new System.Drawing.Size(1254, 679);
            this.tabInventario.TabIndex = 2;
            this.tabInventario.Text = "📄 Inventario";
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.btn_expo_excel);
            this.panel1.Controls.Add(this.btn_delete_inventario);
            this.panel1.Controls.Add(this.btn_edit_inventario);
            this.panel1.Controls.Add(this.PNL_dgInventario);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1254, 679);
            this.panel1.TabIndex = 26;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.card_filtros);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 470);
            this.panel3.Name = "panel3";
            this.panel3.Padding = new System.Windows.Forms.Padding(2);
            this.panel3.Size = new System.Drawing.Size(1254, 209);
            this.panel3.TabIndex = 29;
            // 
            // card_filtros
            // 
            this.card_filtros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.card_filtros.Controls.Add(this.cmbFiltroTipoContenedor);
            this.card_filtros.Controls.Add(this.lblTipoContenedorFiltro);
            this.card_filtros.Controls.Add(this.lblFiltrosInfo_filtro);
            this.card_filtros.Controls.Add(this.btnLimpiarFiltrosInventario_filtro);
            this.card_filtros.Controls.Add(this.btnFiltrarInventario_filtro);
            this.card_filtros.Controls.Add(this.dtpFiltroFechaProdHasta_filtro);
            this.card_filtros.Controls.Add(this.lblFechaProdSep);
            this.card_filtros.Controls.Add(this.dtpFiltroFechaProdDesde_filtro);
            this.card_filtros.Controls.Add(this.lblFechaProdFiltro);
            this.card_filtros.Controls.Add(this.cmbFiltroUbicacion_filtro);
            this.card_filtros.Controls.Add(this.lblUbicacionFiltro);
            this.card_filtros.Controls.Add(this.cmbFiltroEstado_filtro);
            this.card_filtros.Controls.Add(this.lblEstadoFiltro);
            this.card_filtros.Controls.Add(this.txtFiltroHumedadMax_filtro);
            this.card_filtros.Controls.Add(this.lblHumedadSep);
            this.card_filtros.Controls.Add(this.txtFiltroHumedadMin_filtro);
            this.card_filtros.Controls.Add(this.lblHumedadFiltro);
            this.card_filtros.Controls.Add(this.txtFiltroCostoMax_filtro);
            this.card_filtros.Controls.Add(this.lblCostoSep);
            this.card_filtros.Controls.Add(this.txtFiltroCostoMin_filtro);
            this.card_filtros.Controls.Add(this.lblCostoFiltro);
            this.card_filtros.Controls.Add(this.txtFiltroKilosMax_filtro);
            this.card_filtros.Controls.Add(this.lblKilosSep);
            this.card_filtros.Controls.Add(this.txtFiltroKilosMin_filtro);
            this.card_filtros.Controls.Add(this.lblKilosFiltro);
            this.card_filtros.Controls.Add(this.txtFiltroLote_filtro);
            this.card_filtros.Controls.Add(this.lblLoteFiltro);
            this.card_filtros.Controls.Add(this.txtFiltroOP_filtro);
            this.card_filtros.Controls.Add(this.lblOPFiltro);
            this.card_filtros.Controls.Add(this.txtFiltroCajon_filtro);
            this.card_filtros.Controls.Add(this.lblCajon);
            this.card_filtros.Depth = 0;
            this.card_filtros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_filtros.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.card_filtros.Location = new System.Drawing.Point(2, 2);
            this.card_filtros.Margin = new System.Windows.Forms.Padding(14);
            this.card_filtros.MouseState = MaterialSkin.MouseState.HOVER;
            this.card_filtros.Name = "card_filtros";
            this.card_filtros.Padding = new System.Windows.Forms.Padding(14);
            this.card_filtros.Size = new System.Drawing.Size(1250, 205);
            this.card_filtros.TabIndex = 10;
            // 
            // cmbFiltroTipoContenedor
            // 
            this.cmbFiltroTipoContenedor.FormattingEnabled = true;
            this.cmbFiltroTipoContenedor.ItemHeight = 23;
            this.cmbFiltroTipoContenedor.Location = new System.Drawing.Point(704, 76);
            this.cmbFiltroTipoContenedor.Name = "cmbFiltroTipoContenedor";
            this.cmbFiltroTipoContenedor.Size = new System.Drawing.Size(150, 29);
            this.cmbFiltroTipoContenedor.TabIndex = 30;
            this.cmbFiltroTipoContenedor.UseSelectable = true;
            // 
            // lblTipoContenedorFiltro
            // 
            this.lblTipoContenedorFiltro.AutoSize = true;
            this.lblTipoContenedorFiltro.Location = new System.Drawing.Point(591, 79);
            this.lblTipoContenedorFiltro.Name = "lblTipoContenedorFiltro";
            this.lblTipoContenedorFiltro.Size = new System.Drawing.Size(113, 19);
            this.lblTipoContenedorFiltro.TabIndex = 29;
            this.lblTipoContenedorFiltro.Text = "Tipo Contenedor:";
            // 
            // lblFiltrosInfo_filtro
            // 
            this.lblFiltrosInfo_filtro.AutoSize = true;
            this.lblFiltrosInfo_filtro.Location = new System.Drawing.Point(10, 179);
            this.lblFiltrosInfo_filtro.Name = "lblFiltrosInfo_filtro";
            this.lblFiltrosInfo_filtro.Size = new System.Drawing.Size(0, 0);
            this.lblFiltrosInfo_filtro.TabIndex = 28;
            // 
            // btnLimpiarFiltrosInventario_filtro
            // 
            this.btnLimpiarFiltrosInventario_filtro.Image = global::Almacen.Properties.Resources.funnel_603183;
            this.btnLimpiarFiltrosInventario_filtro.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLimpiarFiltrosInventario_filtro.Location = new System.Drawing.Point(916, 54);
            this.btnLimpiarFiltrosInventario_filtro.Name = "btnLimpiarFiltrosInventario_filtro";
            this.btnLimpiarFiltrosInventario_filtro.Size = new System.Drawing.Size(88, 34);
            this.btnLimpiarFiltrosInventario_filtro.TabIndex = 27;
            this.btnLimpiarFiltrosInventario_filtro.Text = "LIMPIAR";
            this.btnLimpiarFiltrosInventario_filtro.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLimpiarFiltrosInventario_filtro.UseVisualStyleBackColor = true;
            this.btnLimpiarFiltrosInventario_filtro.Click += new System.EventHandler(this.btnLimpiarFiltrosInventario_filtro_Click);
            // 
            // btnFiltrarInventario_filtro
            // 
            this.btnFiltrarInventario_filtro.Image = global::Almacen.Properties.Resources.filter_17877208;
            this.btnFiltrarInventario_filtro.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFiltrarInventario_filtro.Location = new System.Drawing.Point(916, 10);
            this.btnFiltrarInventario_filtro.Name = "btnFiltrarInventario_filtro";
            this.btnFiltrarInventario_filtro.Size = new System.Drawing.Size(88, 27);
            this.btnFiltrarInventario_filtro.TabIndex = 26;
            this.btnFiltrarInventario_filtro.Text = "FILTRAR";
            this.btnFiltrarInventario_filtro.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnFiltrarInventario_filtro.UseVisualStyleBackColor = true;
            this.btnFiltrarInventario_filtro.Click += new System.EventHandler(this.btnFiltrarInventario_Click);
            // 
            // dtpFiltroFechaProdHasta_filtro
            // 
            this.dtpFiltroFechaProdHasta_filtro.Checked = false;
            this.dtpFiltroFechaProdHasta_filtro.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFiltroFechaProdHasta_filtro.Location = new System.Drawing.Point(286, 120);
            this.dtpFiltroFechaProdHasta_filtro.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtpFiltroFechaProdHasta_filtro.Name = "dtpFiltroFechaProdHasta_filtro";
            this.dtpFiltroFechaProdHasta_filtro.Size = new System.Drawing.Size(130, 29);
            this.dtpFiltroFechaProdHasta_filtro.TabIndex = 25;
            // 
            // lblFechaProdSep
            // 
            this.lblFechaProdSep.AutoSize = true;
            this.lblFechaProdSep.Location = new System.Drawing.Point(261, 126);
            this.lblFechaProdSep.Name = "lblFechaProdSep";
            this.lblFechaProdSep.Size = new System.Drawing.Size(15, 19);
            this.lblFechaProdSep.TabIndex = 24;
            this.lblFechaProdSep.Text = "-";
            // 
            // dtpFiltroFechaProdDesde_filtro
            // 
            this.dtpFiltroFechaProdDesde_filtro.Checked = false;
            this.dtpFiltroFechaProdDesde_filtro.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFiltroFechaProdDesde_filtro.Location = new System.Drawing.Point(126, 120);
            this.dtpFiltroFechaProdDesde_filtro.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtpFiltroFechaProdDesde_filtro.Name = "dtpFiltroFechaProdDesde_filtro";
            this.dtpFiltroFechaProdDesde_filtro.Size = new System.Drawing.Size(130, 29);
            this.dtpFiltroFechaProdDesde_filtro.TabIndex = 23;
            // 
            // lblFechaProdFiltro
            // 
            this.lblFechaProdFiltro.AutoSize = true;
            this.lblFechaProdFiltro.Location = new System.Drawing.Point(14, 128);
            this.lblFechaProdFiltro.Name = "lblFechaProdFiltro";
            this.lblFechaProdFiltro.Size = new System.Drawing.Size(116, 19);
            this.lblFechaProdFiltro.TabIndex = 22;
            this.lblFechaProdFiltro.Text = "Fecha Producción:";
            // 
            // cmbFiltroUbicacion_filtro
            // 
            this.cmbFiltroUbicacion_filtro.FormattingEnabled = true;
            this.cmbFiltroUbicacion_filtro.ItemHeight = 23;
            this.cmbFiltroUbicacion_filtro.Location = new System.Drawing.Point(404, 78);
            this.cmbFiltroUbicacion_filtro.Name = "cmbFiltroUbicacion_filtro";
            this.cmbFiltroUbicacion_filtro.Size = new System.Drawing.Size(150, 29);
            this.cmbFiltroUbicacion_filtro.TabIndex = 21;
            this.cmbFiltroUbicacion_filtro.UseSelectable = true;
            // 
            // lblUbicacionFiltro
            // 
            this.lblUbicacionFiltro.AutoSize = true;
            this.lblUbicacionFiltro.Location = new System.Drawing.Point(290, 79);
            this.lblUbicacionFiltro.Name = "lblUbicacionFiltro";
            this.lblUbicacionFiltro.Size = new System.Drawing.Size(69, 19);
            this.lblUbicacionFiltro.TabIndex = 20;
            this.lblUbicacionFiltro.Text = "Ubicación:";
            // 
            // cmbFiltroEstado_filtro
            // 
            this.cmbFiltroEstado_filtro.FormattingEnabled = true;
            this.cmbFiltroEstado_filtro.ItemHeight = 23;
            this.cmbFiltroEstado_filtro.Location = new System.Drawing.Point(65, 79);
            this.cmbFiltroEstado_filtro.Name = "cmbFiltroEstado_filtro";
            this.cmbFiltroEstado_filtro.Size = new System.Drawing.Size(150, 29);
            this.cmbFiltroEstado_filtro.TabIndex = 19;
            this.cmbFiltroEstado_filtro.UseSelectable = true;
            // 
            // lblEstadoFiltro
            // 
            this.lblEstadoFiltro.AutoSize = true;
            this.lblEstadoFiltro.Location = new System.Drawing.Point(10, 82);
            this.lblEstadoFiltro.Name = "lblEstadoFiltro";
            this.lblEstadoFiltro.Size = new System.Drawing.Size(51, 19);
            this.lblEstadoFiltro.TabIndex = 18;
            this.lblEstadoFiltro.Text = "Estado:";
            // 
            // txtFiltroHumedadMax_filtro
            // 
            // 
            // 
            // 
            this.txtFiltroHumedadMax_filtro.CustomButton.Image = null;
            this.txtFiltroHumedadMax_filtro.CustomButton.Location = new System.Drawing.Point(46, 1);
            this.txtFiltroHumedadMax_filtro.CustomButton.Name = "";
            this.txtFiltroHumedadMax_filtro.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtFiltroHumedadMax_filtro.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroHumedadMax_filtro.CustomButton.TabIndex = 1;
            this.txtFiltroHumedadMax_filtro.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroHumedadMax_filtro.CustomButton.UseSelectable = true;
            this.txtFiltroHumedadMax_filtro.CustomButton.Visible = false;
            this.txtFiltroHumedadMax_filtro.Lines = new string[0];
            this.txtFiltroHumedadMax_filtro.Location = new System.Drawing.Point(799, 43);
            this.txtFiltroHumedadMax_filtro.MaxLength = 32767;
            this.txtFiltroHumedadMax_filtro.Name = "txtFiltroHumedadMax_filtro";
            this.txtFiltroHumedadMax_filtro.PasswordChar = '\0';
            this.txtFiltroHumedadMax_filtro.PromptText = "Máx";
            this.txtFiltroHumedadMax_filtro.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroHumedadMax_filtro.SelectedText = "";
            this.txtFiltroHumedadMax_filtro.SelectionLength = 0;
            this.txtFiltroHumedadMax_filtro.SelectionStart = 0;
            this.txtFiltroHumedadMax_filtro.ShortcutsEnabled = true;
            this.txtFiltroHumedadMax_filtro.Size = new System.Drawing.Size(70, 25);
            this.txtFiltroHumedadMax_filtro.TabIndex = 17;
            this.txtFiltroHumedadMax_filtro.UseSelectable = true;
            this.txtFiltroHumedadMax_filtro.WaterMark = "Máx";
            this.txtFiltroHumedadMax_filtro.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroHumedadMax_filtro.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblHumedadSep
            // 
            this.lblHumedadSep.AutoSize = true;
            this.lblHumedadSep.Location = new System.Drawing.Point(778, 43);
            this.lblHumedadSep.Name = "lblHumedadSep";
            this.lblHumedadSep.Size = new System.Drawing.Size(15, 19);
            this.lblHumedadSep.TabIndex = 16;
            this.lblHumedadSep.Text = "-";
            // 
            // txtFiltroHumedadMin_filtro
            // 
            // 
            // 
            // 
            this.txtFiltroHumedadMin_filtro.CustomButton.Image = null;
            this.txtFiltroHumedadMin_filtro.CustomButton.Location = new System.Drawing.Point(46, 1);
            this.txtFiltroHumedadMin_filtro.CustomButton.Name = "";
            this.txtFiltroHumedadMin_filtro.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtFiltroHumedadMin_filtro.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroHumedadMin_filtro.CustomButton.TabIndex = 1;
            this.txtFiltroHumedadMin_filtro.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroHumedadMin_filtro.CustomButton.UseSelectable = true;
            this.txtFiltroHumedadMin_filtro.CustomButton.Visible = false;
            this.txtFiltroHumedadMin_filtro.Lines = new string[0];
            this.txtFiltroHumedadMin_filtro.Location = new System.Drawing.Point(704, 43);
            this.txtFiltroHumedadMin_filtro.MaxLength = 32767;
            this.txtFiltroHumedadMin_filtro.Name = "txtFiltroHumedadMin_filtro";
            this.txtFiltroHumedadMin_filtro.PasswordChar = '\0';
            this.txtFiltroHumedadMin_filtro.PromptText = "Mín";
            this.txtFiltroHumedadMin_filtro.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroHumedadMin_filtro.SelectedText = "";
            this.txtFiltroHumedadMin_filtro.SelectionLength = 0;
            this.txtFiltroHumedadMin_filtro.SelectionStart = 0;
            this.txtFiltroHumedadMin_filtro.ShortcutsEnabled = true;
            this.txtFiltroHumedadMin_filtro.Size = new System.Drawing.Size(70, 25);
            this.txtFiltroHumedadMin_filtro.TabIndex = 15;
            this.txtFiltroHumedadMin_filtro.UseSelectable = true;
            this.txtFiltroHumedadMin_filtro.WaterMark = "Mín";
            this.txtFiltroHumedadMin_filtro.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroHumedadMin_filtro.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblHumedadFiltro
            // 
            this.lblHumedadFiltro.AutoSize = true;
            this.lblHumedadFiltro.Location = new System.Drawing.Point(590, 45);
            this.lblHumedadFiltro.Name = "lblHumedadFiltro";
            this.lblHumedadFiltro.Size = new System.Drawing.Size(70, 19);
            this.lblHumedadFiltro.TabIndex = 14;
            this.lblHumedadFiltro.Text = "Humedad:";
            // 
            // txtFiltroCostoMax_filtro
            // 
            // 
            // 
            // 
            this.txtFiltroCostoMax_filtro.CustomButton.Image = null;
            this.txtFiltroCostoMax_filtro.CustomButton.Location = new System.Drawing.Point(46, 1);
            this.txtFiltroCostoMax_filtro.CustomButton.Name = "";
            this.txtFiltroCostoMax_filtro.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtFiltroCostoMax_filtro.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroCostoMax_filtro.CustomButton.TabIndex = 1;
            this.txtFiltroCostoMax_filtro.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroCostoMax_filtro.CustomButton.UseSelectable = true;
            this.txtFiltroCostoMax_filtro.CustomButton.Visible = false;
            this.txtFiltroCostoMax_filtro.Lines = new string[0];
            this.txtFiltroCostoMax_filtro.Location = new System.Drawing.Point(499, 43);
            this.txtFiltroCostoMax_filtro.MaxLength = 32767;
            this.txtFiltroCostoMax_filtro.Name = "txtFiltroCostoMax_filtro";
            this.txtFiltroCostoMax_filtro.PasswordChar = '\0';
            this.txtFiltroCostoMax_filtro.PromptText = "Máx";
            this.txtFiltroCostoMax_filtro.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroCostoMax_filtro.SelectedText = "";
            this.txtFiltroCostoMax_filtro.SelectionLength = 0;
            this.txtFiltroCostoMax_filtro.SelectionStart = 0;
            this.txtFiltroCostoMax_filtro.ShortcutsEnabled = true;
            this.txtFiltroCostoMax_filtro.Size = new System.Drawing.Size(70, 25);
            this.txtFiltroCostoMax_filtro.TabIndex = 13;
            this.txtFiltroCostoMax_filtro.UseSelectable = true;
            this.txtFiltroCostoMax_filtro.WaterMark = "Máx";
            this.txtFiltroCostoMax_filtro.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroCostoMax_filtro.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblCostoSep
            // 
            this.lblCostoSep.AutoSize = true;
            this.lblCostoSep.Location = new System.Drawing.Point(478, 43);
            this.lblCostoSep.Name = "lblCostoSep";
            this.lblCostoSep.Size = new System.Drawing.Size(15, 19);
            this.lblCostoSep.TabIndex = 12;
            this.lblCostoSep.Text = "-";
            // 
            // txtFiltroCostoMin_filtro
            // 
            // 
            // 
            // 
            this.txtFiltroCostoMin_filtro.CustomButton.Image = null;
            this.txtFiltroCostoMin_filtro.CustomButton.Location = new System.Drawing.Point(46, 1);
            this.txtFiltroCostoMin_filtro.CustomButton.Name = "";
            this.txtFiltroCostoMin_filtro.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtFiltroCostoMin_filtro.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroCostoMin_filtro.CustomButton.TabIndex = 1;
            this.txtFiltroCostoMin_filtro.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroCostoMin_filtro.CustomButton.UseSelectable = true;
            this.txtFiltroCostoMin_filtro.CustomButton.Visible = false;
            this.txtFiltroCostoMin_filtro.Lines = new string[0];
            this.txtFiltroCostoMin_filtro.Location = new System.Drawing.Point(404, 43);
            this.txtFiltroCostoMin_filtro.MaxLength = 32767;
            this.txtFiltroCostoMin_filtro.Name = "txtFiltroCostoMin_filtro";
            this.txtFiltroCostoMin_filtro.PasswordChar = '\0';
            this.txtFiltroCostoMin_filtro.PromptText = "Mín";
            this.txtFiltroCostoMin_filtro.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroCostoMin_filtro.SelectedText = "";
            this.txtFiltroCostoMin_filtro.SelectionLength = 0;
            this.txtFiltroCostoMin_filtro.SelectionStart = 0;
            this.txtFiltroCostoMin_filtro.ShortcutsEnabled = true;
            this.txtFiltroCostoMin_filtro.Size = new System.Drawing.Size(70, 25);
            this.txtFiltroCostoMin_filtro.TabIndex = 11;
            this.txtFiltroCostoMin_filtro.UseSelectable = true;
            this.txtFiltroCostoMin_filtro.WaterMark = "Mín";
            this.txtFiltroCostoMin_filtro.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroCostoMin_filtro.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblCostoFiltro
            // 
            this.lblCostoFiltro.AutoSize = true;
            this.lblCostoFiltro.Location = new System.Drawing.Point(290, 45);
            this.lblCostoFiltro.Name = "lblCostoFiltro";
            this.lblCostoFiltro.Size = new System.Drawing.Size(46, 19);
            this.lblCostoFiltro.TabIndex = 10;
            this.lblCostoFiltro.Text = "Costo:";
            // 
            // txtFiltroKilosMax_filtro
            // 
            // 
            // 
            // 
            this.txtFiltroKilosMax_filtro.CustomButton.Image = null;
            this.txtFiltroKilosMax_filtro.CustomButton.Location = new System.Drawing.Point(46, 1);
            this.txtFiltroKilosMax_filtro.CustomButton.Name = "";
            this.txtFiltroKilosMax_filtro.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtFiltroKilosMax_filtro.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroKilosMax_filtro.CustomButton.TabIndex = 1;
            this.txtFiltroKilosMax_filtro.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroKilosMax_filtro.CustomButton.UseSelectable = true;
            this.txtFiltroKilosMax_filtro.CustomButton.Visible = false;
            this.txtFiltroKilosMax_filtro.Lines = new string[0];
            this.txtFiltroKilosMax_filtro.Location = new System.Drawing.Point(161, 43);
            this.txtFiltroKilosMax_filtro.MaxLength = 32767;
            this.txtFiltroKilosMax_filtro.Name = "txtFiltroKilosMax_filtro";
            this.txtFiltroKilosMax_filtro.PasswordChar = '\0';
            this.txtFiltroKilosMax_filtro.PromptText = "Máx";
            this.txtFiltroKilosMax_filtro.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroKilosMax_filtro.SelectedText = "";
            this.txtFiltroKilosMax_filtro.SelectionLength = 0;
            this.txtFiltroKilosMax_filtro.SelectionStart = 0;
            this.txtFiltroKilosMax_filtro.ShortcutsEnabled = true;
            this.txtFiltroKilosMax_filtro.Size = new System.Drawing.Size(70, 25);
            this.txtFiltroKilosMax_filtro.TabIndex = 9;
            this.txtFiltroKilosMax_filtro.UseSelectable = true;
            this.txtFiltroKilosMax_filtro.WaterMark = "Máx";
            this.txtFiltroKilosMax_filtro.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroKilosMax_filtro.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblKilosSep
            // 
            this.lblKilosSep.AutoSize = true;
            this.lblKilosSep.Location = new System.Drawing.Point(140, 46);
            this.lblKilosSep.Name = "lblKilosSep";
            this.lblKilosSep.Size = new System.Drawing.Size(15, 19);
            this.lblKilosSep.TabIndex = 8;
            this.lblKilosSep.Text = "-";
            // 
            // txtFiltroKilosMin_filtro
            // 
            // 
            // 
            // 
            this.txtFiltroKilosMin_filtro.CustomButton.Image = null;
            this.txtFiltroKilosMin_filtro.CustomButton.Location = new System.Drawing.Point(46, 1);
            this.txtFiltroKilosMin_filtro.CustomButton.Name = "";
            this.txtFiltroKilosMin_filtro.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtFiltroKilosMin_filtro.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroKilosMin_filtro.CustomButton.TabIndex = 1;
            this.txtFiltroKilosMin_filtro.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroKilosMin_filtro.CustomButton.UseSelectable = true;
            this.txtFiltroKilosMin_filtro.CustomButton.Visible = false;
            this.txtFiltroKilosMin_filtro.Lines = new string[0];
            this.txtFiltroKilosMin_filtro.Location = new System.Drawing.Point(65, 43);
            this.txtFiltroKilosMin_filtro.MaxLength = 32767;
            this.txtFiltroKilosMin_filtro.Name = "txtFiltroKilosMin_filtro";
            this.txtFiltroKilosMin_filtro.PasswordChar = '\0';
            this.txtFiltroKilosMin_filtro.PromptText = "Mín";
            this.txtFiltroKilosMin_filtro.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroKilosMin_filtro.SelectedText = "";
            this.txtFiltroKilosMin_filtro.SelectionLength = 0;
            this.txtFiltroKilosMin_filtro.SelectionStart = 0;
            this.txtFiltroKilosMin_filtro.ShortcutsEnabled = true;
            this.txtFiltroKilosMin_filtro.Size = new System.Drawing.Size(70, 25);
            this.txtFiltroKilosMin_filtro.TabIndex = 7;
            this.txtFiltroKilosMin_filtro.UseSelectable = true;
            this.txtFiltroKilosMin_filtro.WaterMark = "Mín";
            this.txtFiltroKilosMin_filtro.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroKilosMin_filtro.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblKilosFiltro
            // 
            this.lblKilosFiltro.AutoSize = true;
            this.lblKilosFiltro.Location = new System.Drawing.Point(10, 45);
            this.lblKilosFiltro.Name = "lblKilosFiltro";
            this.lblKilosFiltro.Size = new System.Drawing.Size(38, 19);
            this.lblKilosFiltro.TabIndex = 6;
            this.lblKilosFiltro.Text = "Kilos:";
            // 
            // txtFiltroLote_filtro
            // 
            // 
            // 
            // 
            this.txtFiltroLote_filtro.CustomButton.Image = null;
            this.txtFiltroLote_filtro.CustomButton.Location = new System.Drawing.Point(96, 1);
            this.txtFiltroLote_filtro.CustomButton.Name = "";
            this.txtFiltroLote_filtro.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtFiltroLote_filtro.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroLote_filtro.CustomButton.TabIndex = 1;
            this.txtFiltroLote_filtro.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroLote_filtro.CustomButton.UseSelectable = true;
            this.txtFiltroLote_filtro.CustomButton.Visible = false;
            this.txtFiltroLote_filtro.Lines = new string[0];
            this.txtFiltroLote_filtro.Location = new System.Drawing.Point(704, 7);
            this.txtFiltroLote_filtro.MaxLength = 32767;
            this.txtFiltroLote_filtro.Name = "txtFiltroLote_filtro";
            this.txtFiltroLote_filtro.PasswordChar = '\0';
            this.txtFiltroLote_filtro.PromptText = "Nº Lote";
            this.txtFiltroLote_filtro.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroLote_filtro.SelectedText = "";
            this.txtFiltroLote_filtro.SelectionLength = 0;
            this.txtFiltroLote_filtro.SelectionStart = 0;
            this.txtFiltroLote_filtro.ShortcutsEnabled = true;
            this.txtFiltroLote_filtro.Size = new System.Drawing.Size(120, 25);
            this.txtFiltroLote_filtro.TabIndex = 5;
            this.txtFiltroLote_filtro.UseSelectable = true;
            this.txtFiltroLote_filtro.WaterMark = "Nº Lote";
            this.txtFiltroLote_filtro.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroLote_filtro.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblLoteFiltro
            // 
            this.lblLoteFiltro.AutoSize = true;
            this.lblLoteFiltro.Location = new System.Drawing.Point(591, 14);
            this.lblLoteFiltro.Name = "lblLoteFiltro";
            this.lblLoteFiltro.Size = new System.Drawing.Size(37, 19);
            this.lblLoteFiltro.TabIndex = 4;
            this.lblLoteFiltro.Text = "Lote:";
            // 
            // txtFiltroOP_filtro
            // 
            // 
            // 
            // 
            this.txtFiltroOP_filtro.CustomButton.Image = null;
            this.txtFiltroOP_filtro.CustomButton.Location = new System.Drawing.Point(96, 1);
            this.txtFiltroOP_filtro.CustomButton.Name = "";
            this.txtFiltroOP_filtro.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtFiltroOP_filtro.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroOP_filtro.CustomButton.TabIndex = 1;
            this.txtFiltroOP_filtro.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroOP_filtro.CustomButton.UseSelectable = true;
            this.txtFiltroOP_filtro.CustomButton.Visible = false;
            this.txtFiltroOP_filtro.Lines = new string[0];
            this.txtFiltroOP_filtro.Location = new System.Drawing.Point(404, 15);
            this.txtFiltroOP_filtro.MaxLength = 32767;
            this.txtFiltroOP_filtro.Name = "txtFiltroOP_filtro";
            this.txtFiltroOP_filtro.PasswordChar = '\0';
            this.txtFiltroOP_filtro.PromptText = "Ej: OP11, OP15";
            this.txtFiltroOP_filtro.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroOP_filtro.SelectedText = "";
            this.txtFiltroOP_filtro.SelectionLength = 0;
            this.txtFiltroOP_filtro.SelectionStart = 0;
            this.txtFiltroOP_filtro.ShortcutsEnabled = true;
            this.txtFiltroOP_filtro.Size = new System.Drawing.Size(120, 25);
            this.txtFiltroOP_filtro.TabIndex = 3;
            this.txtFiltroOP_filtro.UseSelectable = true;
            this.txtFiltroOP_filtro.WaterMark = "Ej: OP11, OP15";
            this.txtFiltroOP_filtro.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroOP_filtro.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblOPFiltro
            // 
            this.lblOPFiltro.AutoSize = true;
            this.lblOPFiltro.Location = new System.Drawing.Point(290, 17);
            this.lblOPFiltro.Name = "lblOPFiltro";
            this.lblOPFiltro.Size = new System.Drawing.Size(120, 19);
            this.lblOPFiltro.TabIndex = 2;
            this.lblOPFiltro.Text = "Orden Producción:";
            // 
            // txtFiltroCajon_filtro
            // 
            // 
            // 
            // 
            this.txtFiltroCajon_filtro.CustomButton.Image = null;
            this.txtFiltroCajon_filtro.CustomButton.Location = new System.Drawing.Point(76, 1);
            this.txtFiltroCajon_filtro.CustomButton.Name = "";
            this.txtFiltroCajon_filtro.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtFiltroCajon_filtro.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroCajon_filtro.CustomButton.TabIndex = 1;
            this.txtFiltroCajon_filtro.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroCajon_filtro.CustomButton.UseSelectable = true;
            this.txtFiltroCajon_filtro.CustomButton.Visible = false;
            this.txtFiltroCajon_filtro.Lines = new string[0];
            this.txtFiltroCajon_filtro.Location = new System.Drawing.Point(65, 7);
            this.txtFiltroCajon_filtro.MaxLength = 32767;
            this.txtFiltroCajon_filtro.Name = "txtFiltroCajon_filtro";
            this.txtFiltroCajon_filtro.PasswordChar = '\0';
            this.txtFiltroCajon_filtro.PromptText = "Nº Cajón";
            this.txtFiltroCajon_filtro.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroCajon_filtro.SelectedText = "";
            this.txtFiltroCajon_filtro.SelectionLength = 0;
            this.txtFiltroCajon_filtro.SelectionStart = 0;
            this.txtFiltroCajon_filtro.ShortcutsEnabled = true;
            this.txtFiltroCajon_filtro.Size = new System.Drawing.Size(100, 25);
            this.txtFiltroCajon_filtro.TabIndex = 1;
            this.txtFiltroCajon_filtro.UseSelectable = true;
            this.txtFiltroCajon_filtro.WaterMark = "Nº Cajón";
            this.txtFiltroCajon_filtro.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroCajon_filtro.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblCajon
            // 
            this.lblCajon.AutoSize = true;
            this.lblCajon.Location = new System.Drawing.Point(10, 10);
            this.lblCajon.Name = "lblCajon";
            this.lblCajon.Size = new System.Drawing.Size(46, 19);
            this.lblCajon.TabIndex = 0;
            this.lblCajon.Text = "Cajón:";
            // 
            // btn_expo_excel
            // 
            this.btn_expo_excel.Image = global::Almacen.Properties.Resources.file_14969617;
            this.btn_expo_excel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_expo_excel.Location = new System.Drawing.Point(16, 410);
            this.btn_expo_excel.Name = "btn_expo_excel";
            this.btn_expo_excel.Size = new System.Drawing.Size(137, 35);
            this.btn_expo_excel.TabIndex = 28;
            this.btn_expo_excel.Text = "EXPORTAR EXCEL";
            this.btn_expo_excel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_expo_excel.UseVisualStyleBackColor = true;
            this.btn_expo_excel.Click += new System.EventHandler(this.btn_expo_excel_Click);
            // 
            // btn_delete_inventario
            // 
            this.btn_delete_inventario.Image = global::Almacen.Properties.Resources.trash_18292359__1_;
            this.btn_delete_inventario.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_delete_inventario.Location = new System.Drawing.Point(272, 410);
            this.btn_delete_inventario.Name = "btn_delete_inventario";
            this.btn_delete_inventario.Size = new System.Drawing.Size(89, 35);
            this.btn_delete_inventario.TabIndex = 27;
            this.btn_delete_inventario.Text = "ELIMINAR";
            this.btn_delete_inventario.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_delete_inventario.UseVisualStyleBackColor = true;
            this.btn_delete_inventario.Click += new System.EventHandler(this.btn_delete_inventario_Click);
            // 
            // btn_edit_inventario
            // 
            this.btn_edit_inventario.Image = global::Almacen.Properties.Resources.pencil_18292298;
            this.btn_edit_inventario.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_edit_inventario.Location = new System.Drawing.Point(166, 410);
            this.btn_edit_inventario.Name = "btn_edit_inventario";
            this.btn_edit_inventario.Size = new System.Drawing.Size(89, 35);
            this.btn_edit_inventario.TabIndex = 26;
            this.btn_edit_inventario.Text = "EDITAR";
            this.btn_edit_inventario.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_edit_inventario.UseVisualStyleBackColor = true;
            this.btn_edit_inventario.Click += new System.EventHandler(this.btn_edit_inventario_Click);
            // 
            // PNL_dgInventario
            // 
            this.PNL_dgInventario.Controls.Add(this.materialCard2);
            this.PNL_dgInventario.Dock = System.Windows.Forms.DockStyle.Top;
            this.PNL_dgInventario.Location = new System.Drawing.Point(0, 0);
            this.PNL_dgInventario.Name = "PNL_dgInventario";
            this.PNL_dgInventario.Padding = new System.Windows.Forms.Padding(2);
            this.PNL_dgInventario.Size = new System.Drawing.Size(1254, 395);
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
            this.materialCard2.Size = new System.Drawing.Size(1250, 391);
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
            this.grid_Inventario.Size = new System.Drawing.Size(1222, 363);
            this.grid_Inventario.TabIndex = 8;
            this.grid_Inventario.SelectionChanged += new System.EventHandler(this.grid_Inventario_SelectionChanged);
            // 
            // tabIndividual
            // 
            this.tabIndividual.AutoScroll = true;
            this.tabIndividual.Controls.Add(this.pnlInferior);
            this.tabIndividual.Controls.Add(this.pnlIndividual);
            this.tabIndividual.HorizontalScrollbar = true;
            this.tabIndividual.HorizontalScrollbarBarColor = true;
            this.tabIndividual.HorizontalScrollbarHighlightOnWheel = false;
            this.tabIndividual.HorizontalScrollbarSize = 10;
            this.tabIndividual.Location = new System.Drawing.Point(4, 38);
            this.tabIndividual.Name = "tabIndividual";
            this.tabIndividual.Size = new System.Drawing.Size(1254, 679);
            this.tabIndividual.TabIndex = 0;
            this.tabIndividual.Text = "📝 CARGA INDIVIDUAL";
            this.tabIndividual.VerticalScrollbar = true;
            this.tabIndividual.VerticalScrollbarBarColor = true;
            this.tabIndividual.VerticalScrollbarHighlightOnWheel = false;
            this.tabIndividual.VerticalScrollbarSize = 10;
            // 
            // pnlInferior
            // 
            this.pnlInferior.Controls.Add(this.btn_procesar);
            this.pnlInferior.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlInferior.HorizontalScrollbarBarColor = true;
            this.pnlInferior.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlInferior.HorizontalScrollbarSize = 10;
            this.pnlInferior.Location = new System.Drawing.Point(0, 525);
            this.pnlInferior.Name = "pnlInferior";
            this.pnlInferior.Size = new System.Drawing.Size(1254, 154);
            this.pnlInferior.Style = MetroFramework.MetroColorStyle.White;
            this.pnlInferior.TabIndex = 3;
            this.pnlInferior.UseStyleColors = true;
            this.pnlInferior.VerticalScrollbarBarColor = true;
            this.pnlInferior.VerticalScrollbarHighlightOnWheel = false;
            this.pnlInferior.VerticalScrollbarSize = 10;
            // 
            // btn_procesar
            // 
            this.btn_procesar.Location = new System.Drawing.Point(20, 15);
            this.btn_procesar.Name = "btn_procesar";
            this.btn_procesar.Size = new System.Drawing.Size(250, 45);
            this.btn_procesar.Style = MetroFramework.MetroColorStyle.Green;
            this.btn_procesar.TabIndex = 24;
            this.btn_procesar.Text = "✅ PROCESAR CARGA COMPLETA";
            this.btn_procesar.UseSelectable = true;
            this.btn_procesar.UseStyleColors = true;
            this.btn_procesar.Click += new System.EventHandler(this.btn_procesar_Click);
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
            this.pnlIndividual.Controls.Add(this.btnGuardarEdicion);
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
            this.btnLimpiar.Location = new System.Drawing.Point(378, 375);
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
            // btnGuardarEdicion
            // 
            this.btnGuardarEdicion.Location = new System.Drawing.Point(352, 375);
            this.btnGuardarEdicion.Name = "btnGuardarEdicion";
            this.btnGuardarEdicion.Size = new System.Drawing.Size(180, 35);
            this.btnGuardarEdicion.Style = MetroFramework.MetroColorStyle.Green;
            this.btnGuardarEdicion.TabIndex = 23;
            this.btnGuardarEdicion.Text = "💾 GUARDAR EDICIÓN";
            this.btnGuardarEdicion.UseSelectable = true;
            this.btnGuardarEdicion.UseStyleColors = true;
            this.btnGuardarEdicion.Visible = false;
            this.btnGuardarEdicion.Click += new System.EventHandler(this.btnGuardarEdicion_Click);
            // 
            // tabMasiva
            // 
            this.tabMasiva.AutoScroll = true;
            this.tabMasiva.Controls.Add(this.metroPanel1);
            this.tabMasiva.Controls.Add(this.lblTotalRegistros);
            this.tabMasiva.Controls.Add(this.btnEliminarFila);
            this.tabMasiva.Controls.Add(this.btnAgregarFila);
            this.tabMasiva.Controls.Add(this.dgvCajones);
            this.tabMasiva.HorizontalScrollbar = true;
            this.tabMasiva.HorizontalScrollbarBarColor = true;
            this.tabMasiva.HorizontalScrollbarHighlightOnWheel = false;
            this.tabMasiva.HorizontalScrollbarSize = 10;
            this.tabMasiva.Location = new System.Drawing.Point(4, 38);
            this.tabMasiva.Name = "tabMasiva";
            this.tabMasiva.Size = new System.Drawing.Size(1254, 679);
            this.tabMasiva.TabIndex = 1;
            this.tabMasiva.Text = "📋 CARGA MASIVA";
            this.tabMasiva.VerticalScrollbar = true;
            this.tabMasiva.VerticalScrollbarBarColor = true;
            this.tabMasiva.VerticalScrollbarHighlightOnWheel = false;
            this.tabMasiva.VerticalScrollbarSize = 10;
            // 
            // metroPanel1
            // 
            this.metroPanel1.Controls.Add(this.btn_procesar2);
            this.metroPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.metroPanel1.HorizontalScrollbarBarColor = true;
            this.metroPanel1.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel1.HorizontalScrollbarSize = 10;
            this.metroPanel1.Location = new System.Drawing.Point(0, 525);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Size = new System.Drawing.Size(1254, 154);
            this.metroPanel1.Style = MetroFramework.MetroColorStyle.White;
            this.metroPanel1.TabIndex = 26;
            this.metroPanel1.UseStyleColors = true;
            this.metroPanel1.VerticalScrollbarBarColor = true;
            this.metroPanel1.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel1.VerticalScrollbarSize = 10;
            // 
            // btn_procesar2
            // 
            this.btn_procesar2.Location = new System.Drawing.Point(20, 15);
            this.btn_procesar2.Name = "btn_procesar2";
            this.btn_procesar2.Size = new System.Drawing.Size(250, 45);
            this.btn_procesar2.Style = MetroFramework.MetroColorStyle.Green;
            this.btn_procesar2.TabIndex = 24;
            this.btn_procesar2.Text = "✅ PROCESAR CARGA COMPLETA";
            this.btn_procesar2.UseSelectable = true;
            this.btn_procesar2.UseStyleColors = true;
            this.btn_procesar2.Click += new System.EventHandler(this.btn_procesar2_Click);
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
            this.dgvCajones.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvCajones_DataError);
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
            this.contenedor_combo.DataPropertyName = "id_tipo_contenedor";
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
            this.ubicacion_combo.DataPropertyName = "ubicacion_id";
            this.ubicacion_combo.HeaderText = "Ubicación";
            this.ubicacion_combo.Name = "ubicacion_combo";
            this.ubicacion_combo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ubicacion_combo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // tipo_carga
            // 
            this.tipo_carga.DataPropertyName = "tipo_carga";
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
            this.estado_combo.DataPropertyName = "id_estado";
            this.estado_combo.HeaderText = "Estado";
            this.estado_combo.Name = "estado_combo";
            // 
            // turno_combo
            // 
            this.turno_combo.DataPropertyName = "turno";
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
            this.tabTrazabilidad.Size = new System.Drawing.Size(1254, 679);
            this.tabTrazabilidad.TabIndex = 3;
            this.tabTrazabilidad.Text = "📜 TRAZABILIDAD COMPLETA";
            // 
            // pnlTrazabilidad
            // 
            this.pnlTrazabilidad.AutoScroll = true;
            this.pnlTrazabilidad.Controls.Add(this.pnlFiltrosTrazabilidad);
            this.pnlTrazabilidad.Controls.Add(this.panel2);
            this.pnlTrazabilidad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrazabilidad.Location = new System.Drawing.Point(0, 0);
            this.pnlTrazabilidad.Name = "pnlTrazabilidad";
            this.pnlTrazabilidad.Size = new System.Drawing.Size(1254, 679);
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
            this.pnlFiltrosTrazabilidad.Location = new System.Drawing.Point(0, 548);
            this.pnlFiltrosTrazabilidad.Name = "pnlFiltrosTrazabilidad";
            this.pnlFiltrosTrazabilidad.Size = new System.Drawing.Size(1254, 131);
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
            this.dtpFechaFin.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtpFechaFin.Name = "dtpFechaFin";
            this.dtpFechaFin.Size = new System.Drawing.Size(200, 29);
            this.dtpFechaFin.TabIndex = 14;
            // 
            // dtpFechaInicio
            // 
            this.dtpFechaInicio.Location = new System.Drawing.Point(110, 10);
            this.dtpFechaInicio.MinimumSize = new System.Drawing.Size(0, 29);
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
            this.panel2.Size = new System.Drawing.Size(1254, 300);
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
            this.materialCard1.Size = new System.Drawing.Size(1250, 296);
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
            this.gridTrazabilidadGeneral.Size = new System.Drawing.Size(1222, 268);
            this.gridTrazabilidadGeneral.TabIndex = 8;
            // 
            // CargaInventariosform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1282, 791);
            this.Controls.Add(this.tabControl);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CargaInventariosform";
            this.Padding = new System.Windows.Forms.Padding(10, 60, 10, 10);
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "CARGA DE INVENTARIO";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.CargaInventariosform_Load);
            this.tabControl.ResumeLayout(false);
            this.tabInventario.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.card_filtros.ResumeLayout(false);
            this.card_filtros.PerformLayout();
            this.PNL_dgInventario.ResumeLayout(false);
            this.materialCard2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid_Inventario)).EndInit();
            this.tabIndividual.ResumeLayout(false);
            this.pnlInferior.ResumeLayout(false);
            this.pnlIndividual.ResumeLayout(false);
            this.pnlIndividual.PerformLayout();
            this.tabMasiva.ResumeLayout(false);
            this.tabMasiva.PerformLayout();
            this.metroPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCajones)).EndInit();
            this.tabTrazabilidad.ResumeLayout(false);
            this.pnlTrazabilidad.ResumeLayout(false);
            this.pnlFiltrosTrazabilidad.ResumeLayout(false);
            this.pnlFiltrosTrazabilidad.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.materialCard1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridTrazabilidadGeneral)).EndInit();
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
        private System.Windows.Forms.Panel panel1;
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
        private MetroFramework.Controls.MetroButton btnGuardarEdicion;
        private System.Windows.Forms.Button btn_delete_inventario;
        private System.Windows.Forms.Button btn_edit_inventario;
        private System.Windows.Forms.Button btn_expo_excel;
        private MetroFramework.Controls.MetroPanel pnlInferior;
        private MetroFramework.Controls.MetroButton btn_procesar;
        private System.Windows.Forms.Panel panel3;
        private MaterialSkin.Controls.MaterialCard card_filtros;
        // ==================== CONTROLES DE FILTROS ====================
        private MetroFramework.Controls.MetroPanel pnlFiltrosInventario;
        private MetroFramework.Controls.MetroTextBox txtFiltroCajon;
        private MetroFramework.Controls.MetroTextBox txtFiltroOP;
        private MetroFramework.Controls.MetroTextBox txtFiltroLote;
        private MetroFramework.Controls.MetroTextBox txtFiltroKilosMin;
        private MetroFramework.Controls.MetroTextBox txtFiltroKilosMax;
        private MetroFramework.Controls.MetroTextBox txtFiltroCostoMin;
        private MetroFramework.Controls.MetroTextBox txtFiltroCostoMax;
        private MetroFramework.Controls.MetroTextBox txtFiltroHumedadMin;
        private MetroFramework.Controls.MetroTextBox txtFiltroHumedadMax;
        private MetroFramework.Controls.MetroComboBox cmbFiltroEstado;
        private MetroFramework.Controls.MetroComboBox cmbFiltroUbicacion;
        private MetroFramework.Controls.MetroDateTime dtpFiltroFechaProdDesde;
        private MetroFramework.Controls.MetroDateTime dtpFiltroFechaProdHasta;
        private MetroFramework.Controls.MetroButton btnFiltrarInventario;
        private MetroFramework.Controls.MetroButton btnLimpiarFiltrosInventario;
        private MetroFramework.Controls.MetroLabel lblFiltrosInfo;
        private System.Windows.Forms.ToolTip toolTipFiltros = new System.Windows.Forms.ToolTip();
        private MetroFramework.Controls.MetroLabel lblCajon;
        private MetroFramework.Controls.MetroLabel lblOPFiltro;
        private MetroFramework.Controls.MetroTextBox txtFiltroCajon_filtro;
        private MetroFramework.Controls.MetroTextBox txtFiltroLote_filtro;
        private MetroFramework.Controls.MetroLabel lblLoteFiltro;
        private MetroFramework.Controls.MetroTextBox txtFiltroOP_filtro;
        private MetroFramework.Controls.MetroLabel lblKilosSep;
        private MetroFramework.Controls.MetroTextBox txtFiltroKilosMin_filtro;
        private MetroFramework.Controls.MetroLabel lblKilosFiltro;
        private MetroFramework.Controls.MetroLabel lblHumedadFiltro;
        private MetroFramework.Controls.MetroTextBox txtFiltroCostoMax_filtro;
        private MetroFramework.Controls.MetroLabel lblCostoSep;
        private MetroFramework.Controls.MetroTextBox txtFiltroCostoMin_filtro;
        private MetroFramework.Controls.MetroLabel lblCostoFiltro;
        private MetroFramework.Controls.MetroTextBox txtFiltroKilosMax_filtro;
        private MetroFramework.Controls.MetroTextBox txtFiltroHumedadMax_filtro;
        private MetroFramework.Controls.MetroLabel lblHumedadSep;
        private MetroFramework.Controls.MetroTextBox txtFiltroHumedadMin_filtro;
        private MetroFramework.Controls.MetroComboBox cmbFiltroUbicacion_filtro;
        private MetroFramework.Controls.MetroLabel lblUbicacionFiltro;
        private MetroFramework.Controls.MetroComboBox cmbFiltroEstado_filtro;
        private MetroFramework.Controls.MetroLabel lblEstadoFiltro;
        private MetroFramework.Controls.MetroLabel lblFiltrosInfo_filtro;
        private Button btnLimpiarFiltrosInventario_filtro;
        private Button btnFiltrarInventario_filtro;
        private MetroFramework.Controls.MetroDateTime dtpFiltroFechaProdHasta_filtro;
        private MetroFramework.Controls.MetroLabel lblFechaProdSep;
        private MetroFramework.Controls.MetroDateTime dtpFiltroFechaProdDesde_filtro;
        private MetroFramework.Controls.MetroLabel lblFechaProdFiltro;
        private MetroFramework.Controls.MetroComboBox cmbFiltroTipoContenedor;
        private MetroFramework.Controls.MetroLabel lblTipoContenedorFiltro;
        private MetroFramework.Controls.MetroPanel metroPanel1;
        private MetroFramework.Controls.MetroButton btn_procesar2;
    }
}