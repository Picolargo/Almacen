using System;

namespace Almacen
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.tab_principal = new MetroFramework.Controls.MetroTabControl();
            this.metroTabPage1 = new MetroFramework.Controls.MetroTabPage();
            this.panel3 = new System.Windows.Forms.Panel();
            this.card_filtros = new MaterialSkin.Controls.MaterialCard();
            this.btnExportarExcelInventario = new System.Windows.Forms.Button();
            this.btnLimpiarFiltrosInventario = new System.Windows.Forms.Button();
            this.btnFiltrarInventario = new System.Windows.Forms.Button();
            this.dtpFechaHastaInventario = new MetroFramework.Controls.MetroDateTime();
            this.lblFechaHastaInventario = new MetroFramework.Controls.MetroLabel();
            this.dtpFechaDesdeInventario = new MetroFramework.Controls.MetroDateTime();
            this.lblFechaDesdeInventario = new MetroFramework.Controls.MetroLabel();
            this.lblFiltroOPInventario = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroOPInventario = new MetroFramework.Controls.MetroTextBox();
            this.cmbTipoFiltroInventario = new MetroFramework.Controls.MetroComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.materialCard2 = new MaterialSkin.Controls.MaterialCard();
            this.grid_Inventario = new MetroFramework.Controls.MetroGrid();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.materialCard1 = new MaterialSkin.Controls.MaterialCard();
            this.grid_req = new MetroFramework.Controls.MetroGrid();
            this.metroTabPage2 = new MetroFramework.Controls.MetroTabPage();
            this.materialTabSelector1 = new MaterialSkin.Controls.MaterialTabSelector();
            this.tap_cajones = new MaterialSkin.Controls.MaterialTabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel5 = new System.Windows.Forms.Panel();
            this.materialCard7 = new MaterialSkin.Controls.MaterialCard();
            this.Grid_resumen_cajones = new MetroFramework.Controls.MetroGrid();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel6 = new System.Windows.Forms.Panel();
            this.materialCard8 = new MaterialSkin.Controls.MaterialCard();
            this.Grid_vacios_llenos = new MetroFramework.Controls.MetroGrid();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.materialCard9 = new MaterialSkin.Controls.MaterialCard();
            this.grid_storage_type = new MetroFramework.Controls.MetroGrid();
            this.panel4 = new System.Windows.Forms.Panel();
            this.materialCard6 = new MaterialSkin.Controls.MaterialCard();
            this.btn_canojes_exp_excel = new MetroFramework.Controls.MetroButton();
            this.btn_Conv_Adm = new MetroFramework.Controls.MetroButton();
            this.panel_TOOL_MP = new System.Windows.Forms.Panel();
            this.materialCard5 = new MaterialSkin.Controls.MaterialCard();
            this.btnExportarExcel_MP = new MetroFramework.Controls.MetroButton();
            this.btn_Admin_MP = new MetroFramework.Controls.MetroButton();
            this.panel_Filtros_MP = new System.Windows.Forms.Panel();
            this.materialCard4 = new MaterialSkin.Controls.MaterialCard();
            this.materialDivider1 = new MaterialSkin.Controls.MaterialDivider();
            this.check_rango_fechas_mp = new MetroFramework.Controls.MetroCheckBox();
            this.lbl_date_final_mp = new MetroFramework.Controls.MetroLabel();
            this.dt_final_MP = new MetroFramework.Controls.MetroDateTime();
            this.lbl_date_inicio_mp = new MetroFramework.Controls.MetroLabel();
            this.dt_inicio_MP = new MetroFramework.Controls.MetroDateTime();
            this.lblTituloFiltros_MP = new MetroFramework.Controls.MetroLabel();
            this.lblBuscar_MP = new MetroFramework.Controls.MetroLabel();
            this.txtBuscar_MP = new MetroFramework.Controls.MetroTextBox();
            this.btnFiltrar_MP = new MetroFramework.Controls.MetroButton();
            this.btnLimpiarFiltros_MP = new MetroFramework.Controls.MetroButton();
            this.lblTotalRegistros = new MetroFramework.Controls.MetroLabel();
            this.panelGridMP = new System.Windows.Forms.Panel();
            this.materialCard3 = new MaterialSkin.Controls.MaterialCard();
            this.gridEntradas = new MetroFramework.Controls.MetroGrid();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.inventarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inventarioToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.categoriaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.materialToolStripMenuItem1 = new MaterialSkin.Controls.MaterialToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.materiaPrimaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem8 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem9 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolTip = new MetroFramework.Components.MetroToolTip();
            this.tab_principal.SuspendLayout();
            this.metroTabPage1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.card_filtros.SuspendLayout();
            this.panel2.SuspendLayout();
            this.materialCard2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_Inventario)).BeginInit();
            this.panel1.SuspendLayout();
            this.materialCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_req)).BeginInit();
            this.metroTabPage2.SuspendLayout();
            this.tap_cajones.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel5.SuspendLayout();
            this.materialCard7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Grid_resumen_cajones)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.panel6.SuspendLayout();
            this.materialCard8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Grid_vacios_llenos)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.materialCard9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_storage_type)).BeginInit();
            this.panel4.SuspendLayout();
            this.materialCard6.SuspendLayout();
            this.panel_TOOL_MP.SuspendLayout();
            this.materialCard5.SuspendLayout();
            this.panel_Filtros_MP.SuspendLayout();
            this.materialCard4.SuspendLayout();
            this.panelGridMP.SuspendLayout();
            this.materialCard3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEntradas)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.metroLabel1.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel1.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel1.Location = new System.Drawing.Point(14, 14);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(250, 25);
            this.metroLabel1.TabIndex = 7;
            this.metroLabel1.Text = "REQUISICIONES PENDIENTES ";
            // 
            // tab_principal
            // 
            this.tab_principal.Controls.Add(this.metroTabPage1);
            this.tab_principal.Controls.Add(this.metroTabPage2);
            this.tab_principal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_principal.FontWeight = MetroFramework.MetroTabControlWeight.Regular;
            this.tab_principal.Location = new System.Drawing.Point(20, 84);
            this.tab_principal.Name = "tab_principal";
            this.tab_principal.SelectedIndex = 1;
            this.tab_principal.Size = new System.Drawing.Size(1240, 908);
            this.tab_principal.Style = MetroFramework.MetroColorStyle.Black;
            this.tab_principal.TabIndex = 1;
            this.tab_principal.UseSelectable = true;
            this.tab_principal.UseStyleColors = true;
            // 
            // metroTabPage1
            // 
            this.metroTabPage1.AutoScroll = true;
            this.metroTabPage1.BackColor = System.Drawing.SystemColors.Control;
            this.metroTabPage1.Controls.Add(this.panel3);
            this.metroTabPage1.Controls.Add(this.panel2);
            this.metroTabPage1.Controls.Add(this.panel1);
            this.metroTabPage1.HorizontalScrollbar = true;
            this.metroTabPage1.HorizontalScrollbarBarColor = true;
            this.metroTabPage1.HorizontalScrollbarHighlightOnWheel = false;
            this.metroTabPage1.HorizontalScrollbarSize = 10;
            this.metroTabPage1.Location = new System.Drawing.Point(4, 38);
            this.metroTabPage1.Name = "metroTabPage1";
            this.metroTabPage1.Size = new System.Drawing.Size(1232, 866);
            this.metroTabPage1.TabIndex = 0;
            this.metroTabPage1.Text = "Almacen";
            this.metroTabPage1.VerticalScrollbar = true;
            this.metroTabPage1.VerticalScrollbarBarColor = true;
            this.metroTabPage1.VerticalScrollbarHighlightOnWheel = false;
            this.metroTabPage1.VerticalScrollbarSize = 10;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.card_filtros);
            this.panel3.Location = new System.Drawing.Point(17, 418);
            this.panel3.Name = "panel3";
            this.panel3.Padding = new System.Windows.Forms.Padding(2);
            this.panel3.Size = new System.Drawing.Size(1123, 120);
            this.panel3.TabIndex = 12;
            // 
            // card_filtros
            // 
            this.card_filtros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.card_filtros.Controls.Add(this.btnExportarExcelInventario);
            this.card_filtros.Controls.Add(this.btnLimpiarFiltrosInventario);
            this.card_filtros.Controls.Add(this.btnFiltrarInventario);
            this.card_filtros.Controls.Add(this.dtpFechaHastaInventario);
            this.card_filtros.Controls.Add(this.lblFechaHastaInventario);
            this.card_filtros.Controls.Add(this.dtpFechaDesdeInventario);
            this.card_filtros.Controls.Add(this.lblFechaDesdeInventario);
            this.card_filtros.Controls.Add(this.lblFiltroOPInventario);
            this.card_filtros.Controls.Add(this.txtFiltroOPInventario);
            this.card_filtros.Controls.Add(this.cmbTipoFiltroInventario);
            this.card_filtros.Depth = 0;
            this.card_filtros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card_filtros.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.card_filtros.Location = new System.Drawing.Point(2, 2);
            this.card_filtros.Margin = new System.Windows.Forms.Padding(14);
            this.card_filtros.MouseState = MaterialSkin.MouseState.HOVER;
            this.card_filtros.Name = "card_filtros";
            this.card_filtros.Padding = new System.Windows.Forms.Padding(14);
            this.card_filtros.Size = new System.Drawing.Size(1119, 116);
            this.card_filtros.TabIndex = 10;
            // 
            // btnExportarExcelInventario
            // 
            this.btnExportarExcelInventario.Image = global::Almacen.Properties.Resources.file_14969617;
            this.btnExportarExcelInventario.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportarExcelInventario.Location = new System.Drawing.Point(838, 63);
            this.btnExportarExcelInventario.Name = "btnExportarExcelInventario";
            this.btnExportarExcelInventario.Size = new System.Drawing.Size(142, 39);
            this.btnExportarExcelInventario.TabIndex = 9;
            this.btnExportarExcelInventario.Text = "EXPORTAR EXCEL";
            this.btnExportarExcelInventario.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportarExcelInventario.UseVisualStyleBackColor = true;
            this.btnExportarExcelInventario.Click += new System.EventHandler(this.btnExportarExcelInventario_Click);
            // 
            // btnLimpiarFiltrosInventario
            // 
            this.btnLimpiarFiltrosInventario.Image = global::Almacen.Properties.Resources.funnel_603183;
            this.btnLimpiarFiltrosInventario.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLimpiarFiltrosInventario.Location = new System.Drawing.Point(506, 63);
            this.btnLimpiarFiltrosInventario.Name = "btnLimpiarFiltrosInventario";
            this.btnLimpiarFiltrosInventario.Size = new System.Drawing.Size(100, 39);
            this.btnLimpiarFiltrosInventario.TabIndex = 8;
            this.btnLimpiarFiltrosInventario.Text = "LIMPIAR";
            this.btnLimpiarFiltrosInventario.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLimpiarFiltrosInventario.UseVisualStyleBackColor = true;
            this.btnLimpiarFiltrosInventario.Click += new System.EventHandler(this.btnLimpiarFiltrosInventario_Click);
            // 
            // btnFiltrarInventario
            // 
            this.btnFiltrarInventario.Image = global::Almacen.Properties.Resources.search_18292229;
            this.btnFiltrarInventario.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFiltrarInventario.Location = new System.Drawing.Point(400, 63);
            this.btnFiltrarInventario.Name = "btnFiltrarInventario";
            this.btnFiltrarInventario.Size = new System.Drawing.Size(100, 39);
            this.btnFiltrarInventario.TabIndex = 7;
            this.btnFiltrarInventario.Text = "FILTRAR";
            this.btnFiltrarInventario.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnFiltrarInventario.UseVisualStyleBackColor = true;
            this.btnFiltrarInventario.Click += new System.EventHandler(this.btnFiltrarInventario_Click);
            // 
            // dtpFechaHastaInventario
            // 
            this.dtpFechaHastaInventario.Enabled = false;
            this.dtpFechaHastaInventario.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaHastaInventario.Location = new System.Drawing.Point(838, 23);
            this.dtpFechaHastaInventario.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtpFechaHastaInventario.Name = "dtpFechaHastaInventario";
            this.dtpFechaHastaInventario.Size = new System.Drawing.Size(142, 29);
            this.dtpFechaHastaInventario.TabIndex = 6;
            // 
            // lblFechaHastaInventario
            // 
            this.lblFechaHastaInventario.AutoSize = true;
            this.lblFechaHastaInventario.Location = new System.Drawing.Point(778, 28);
            this.lblFechaHastaInventario.Name = "lblFechaHastaInventario";
            this.lblFechaHastaInventario.Size = new System.Drawing.Size(44, 19);
            this.lblFechaHastaInventario.TabIndex = 5;
            this.lblFechaHastaInventario.Text = "Hasta:";
            // 
            // dtpFechaDesdeInventario
            // 
            this.dtpFechaDesdeInventario.Enabled = false;
            this.dtpFechaDesdeInventario.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaDesdeInventario.Location = new System.Drawing.Point(630, 23);
            this.dtpFechaDesdeInventario.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtpFechaDesdeInventario.Name = "dtpFechaDesdeInventario";
            this.dtpFechaDesdeInventario.Size = new System.Drawing.Size(142, 29);
            this.dtpFechaDesdeInventario.TabIndex = 4;
            // 
            // lblFechaDesdeInventario
            // 
            this.lblFechaDesdeInventario.AutoSize = true;
            this.lblFechaDesdeInventario.Location = new System.Drawing.Point(570, 28);
            this.lblFechaDesdeInventario.Name = "lblFechaDesdeInventario";
            this.lblFechaDesdeInventario.Size = new System.Drawing.Size(48, 19);
            this.lblFechaDesdeInventario.TabIndex = 3;
            this.lblFechaDesdeInventario.Text = "Desde:";
            // 
            // lblFiltroOPInventario
            // 
            this.lblFiltroOPInventario.AutoSize = true;
            this.lblFiltroOPInventario.Location = new System.Drawing.Point(285, 28);
            this.lblFiltroOPInventario.Name = "lblFiltroOPInventario";
            this.lblFiltroOPInventario.Size = new System.Drawing.Size(98, 19);
            this.lblFiltroOPInventario.TabIndex = 2;
            this.lblFiltroOPInventario.Text = "Buscar por OP:";
            // 
            // txtFiltroOPInventario
            // 
            // 
            // 
            // 
            this.txtFiltroOPInventario.CustomButton.Image = null;
            this.txtFiltroOPInventario.CustomButton.Location = new System.Drawing.Point(130, 1);
            this.txtFiltroOPInventario.CustomButton.Name = "";
            this.txtFiltroOPInventario.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtFiltroOPInventario.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroOPInventario.CustomButton.TabIndex = 1;
            this.txtFiltroOPInventario.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroOPInventario.CustomButton.UseSelectable = true;
            this.txtFiltroOPInventario.CustomButton.Visible = false;
            this.txtFiltroOPInventario.Enabled = false;
            this.txtFiltroOPInventario.Lines = new string[0];
            this.txtFiltroOPInventario.Location = new System.Drawing.Point(400, 25);
            this.txtFiltroOPInventario.MaxLength = 32767;
            this.txtFiltroOPInventario.Name = "txtFiltroOPInventario";
            this.txtFiltroOPInventario.PasswordChar = '\0';
            this.txtFiltroOPInventario.PromptText = "Ej: OP11, OP15...";
            this.txtFiltroOPInventario.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroOPInventario.SelectedText = "";
            this.txtFiltroOPInventario.SelectionLength = 0;
            this.txtFiltroOPInventario.SelectionStart = 0;
            this.txtFiltroOPInventario.ShortcutsEnabled = true;
            this.txtFiltroOPInventario.Size = new System.Drawing.Size(152, 23);
            this.txtFiltroOPInventario.TabIndex = 1;
            this.txtFiltroOPInventario.UseSelectable = true;
            this.txtFiltroOPInventario.WaterMark = "Ej: OP11, OP15...";
            this.txtFiltroOPInventario.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroOPInventario.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // cmbTipoFiltroInventario
            // 
            this.cmbTipoFiltroInventario.FormattingEnabled = true;
            this.cmbTipoFiltroInventario.ItemHeight = 23;
            this.cmbTipoFiltroInventario.Items.AddRange(new object[] {
            "Todos los registros",
            "Por OP",
            "Por rango de fechas",
            "Por OP y rango de fechas"});
            this.cmbTipoFiltroInventario.Location = new System.Drawing.Point(20, 28);
            this.cmbTipoFiltroInventario.Name = "cmbTipoFiltroInventario";
            this.cmbTipoFiltroInventario.PromptText = "Filtrar por:";
            this.cmbTipoFiltroInventario.Size = new System.Drawing.Size(206, 29);
            this.cmbTipoFiltroInventario.TabIndex = 0;
            this.cmbTipoFiltroInventario.UseSelectable = true;
            this.cmbTipoFiltroInventario.SelectedIndexChanged += new System.EventHandler(this.cmbTipoFiltroInventario_SelectedIndexChanged);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.materialCard2);
            this.panel2.Location = new System.Drawing.Point(17, 553);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(2);
            this.panel2.Size = new System.Drawing.Size(1125, 289);
            this.panel2.TabIndex = 11;
            // 
            // materialCard2
            // 
            this.materialCard2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard2.Controls.Add(this.grid_Inventario);
            this.materialCard2.Controls.Add(this.metroLabel2);
            this.materialCard2.Depth = 0;
            this.materialCard2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialCard2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard2.Location = new System.Drawing.Point(2, 2);
            this.materialCard2.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard2.Name = "materialCard2";
            this.materialCard2.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard2.Size = new System.Drawing.Size(1121, 285);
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
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid_Inventario.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grid_Inventario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid_Inventario.Cursor = System.Windows.Forms.Cursors.Default;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid_Inventario.DefaultCellStyle = dataGridViewCellStyle2;
            this.grid_Inventario.Dock = System.Windows.Forms.DockStyle.Top;
            this.grid_Inventario.EnableHeadersVisualStyles = false;
            this.grid_Inventario.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.grid_Inventario.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grid_Inventario.Location = new System.Drawing.Point(14, 39);
            this.grid_Inventario.Name = "grid_Inventario";
            this.grid_Inventario.ReadOnly = true;
            this.grid_Inventario.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid_Inventario.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.grid_Inventario.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grid_Inventario.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid_Inventario.Size = new System.Drawing.Size(1093, 226);
            this.grid_Inventario.Style = MetroFramework.MetroColorStyle.Orange;
            this.grid_Inventario.TabIndex = 8;
            this.grid_Inventario.UseStyleColors = true;
            this.grid_Inventario.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_Inventario_CellContentDoubleClick);
            // 
            // metroLabel2
            // 
            this.metroLabel2.AutoSize = true;
            this.metroLabel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.metroLabel2.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel2.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel2.Location = new System.Drawing.Point(14, 14);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(113, 25);
            this.metroLabel2.TabIndex = 7;
            this.metroLabel2.Text = "INVENTARIO";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.materialCard1);
            this.panel1.Location = new System.Drawing.Point(17, 81);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(2);
            this.panel1.Size = new System.Drawing.Size(1125, 289);
            this.panel1.TabIndex = 10;
            // 
            // materialCard1
            // 
            this.materialCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard1.Controls.Add(this.grid_req);
            this.materialCard1.Controls.Add(this.metroLabel1);
            this.materialCard1.Depth = 0;
            this.materialCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialCard1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard1.Location = new System.Drawing.Point(2, 2);
            this.materialCard1.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard1.Name = "materialCard1";
            this.materialCard1.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard1.Size = new System.Drawing.Size(1121, 285);
            this.materialCard1.TabIndex = 10;
            // 
            // grid_req
            // 
            this.grid_req.AllowUserToResizeRows = false;
            this.grid_req.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grid_req.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid_req.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.grid_req.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid_req.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.grid_req.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid_req.DefaultCellStyle = dataGridViewCellStyle5;
            this.grid_req.Dock = System.Windows.Forms.DockStyle.Top;
            this.grid_req.EnableHeadersVisualStyles = false;
            this.grid_req.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.grid_req.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grid_req.Location = new System.Drawing.Point(14, 39);
            this.grid_req.Name = "grid_req";
            this.grid_req.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid_req.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.grid_req.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grid_req.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid_req.Size = new System.Drawing.Size(1093, 226);
            this.grid_req.Style = MetroFramework.MetroColorStyle.Orange;
            this.grid_req.TabIndex = 8;
            this.grid_req.UseStyleColors = true;
            // 
            // metroTabPage2
            // 
            this.metroTabPage2.AutoScroll = true;
            this.metroTabPage2.Controls.Add(this.materialTabSelector1);
            this.metroTabPage2.Controls.Add(this.tap_cajones);
            this.metroTabPage2.Controls.Add(this.panel4);
            this.metroTabPage2.Controls.Add(this.panel_TOOL_MP);
            this.metroTabPage2.Controls.Add(this.panel_Filtros_MP);
            this.metroTabPage2.Controls.Add(this.panelGridMP);
            this.metroTabPage2.HorizontalScrollbar = true;
            this.metroTabPage2.HorizontalScrollbarBarColor = true;
            this.metroTabPage2.HorizontalScrollbarHighlightOnWheel = false;
            this.metroTabPage2.HorizontalScrollbarSize = 10;
            this.metroTabPage2.Location = new System.Drawing.Point(4, 38);
            this.metroTabPage2.Name = "metroTabPage2";
            this.metroTabPage2.Size = new System.Drawing.Size(1232, 866);
            this.metroTabPage2.TabIndex = 1;
            this.metroTabPage2.Text = "Materia Prima";
            this.metroTabPage2.VerticalScrollbar = true;
            this.metroTabPage2.VerticalScrollbarBarColor = true;
            this.metroTabPage2.VerticalScrollbarHighlightOnWheel = false;
            this.metroTabPage2.VerticalScrollbarSize = 10;
            // 
            // materialTabSelector1
            // 
            this.materialTabSelector1.BaseTabControl = this.tap_cajones;
            this.materialTabSelector1.CharacterCasing = MaterialSkin.Controls.MaterialTabSelector.CustomCharacterCasing.Normal;
            this.materialTabSelector1.Depth = 0;
            this.materialTabSelector1.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialTabSelector1.Location = new System.Drawing.Point(33, 832);
            this.materialTabSelector1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialTabSelector1.Name = "materialTabSelector1";
            this.materialTabSelector1.Size = new System.Drawing.Size(912, 30);
            this.materialTabSelector1.TabIndex = 19;
            this.materialTabSelector1.Text = "materialTabSelector_cajones";
            // 
            // tap_cajones
            // 
            this.tap_cajones.Controls.Add(this.tabPage1);
            this.tap_cajones.Controls.Add(this.tabPage2);
            this.tap_cajones.Controls.Add(this.tabPage3);
            this.tap_cajones.Depth = 0;
            this.tap_cajones.Location = new System.Drawing.Point(33, 495);
            this.tap_cajones.MouseState = MaterialSkin.MouseState.HOVER;
            this.tap_cajones.Multiline = true;
            this.tap_cajones.Name = "tap_cajones";
            this.tap_cajones.SelectedIndex = 0;
            this.tap_cajones.Size = new System.Drawing.Size(910, 332);
            this.tap_cajones.TabIndex = 18;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.Controls.Add(this.panel5);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(902, 306);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Adeudos Productores";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.materialCard7);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel5.Location = new System.Drawing.Point(3, 3);
            this.panel5.Name = "panel5";
            this.panel5.Padding = new System.Windows.Forms.Padding(2);
            this.panel5.Size = new System.Drawing.Size(896, 300);
            this.panel5.TabIndex = 17;
            // 
            // materialCard7
            // 
            this.materialCard7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard7.Controls.Add(this.Grid_resumen_cajones);
            this.materialCard7.Depth = 0;
            this.materialCard7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialCard7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard7.Location = new System.Drawing.Point(2, 2);
            this.materialCard7.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard7.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard7.Name = "materialCard7";
            this.materialCard7.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard7.Size = new System.Drawing.Size(892, 296);
            this.materialCard7.TabIndex = 10;
            // 
            // Grid_resumen_cajones
            // 
            this.Grid_resumen_cajones.AllowUserToAddRows = false;
            this.Grid_resumen_cajones.AllowUserToDeleteRows = false;
            this.Grid_resumen_cajones.AllowUserToResizeRows = false;
            this.Grid_resumen_cajones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.Grid_resumen_cajones.BackgroundColor = System.Drawing.Color.White;
            this.Grid_resumen_cajones.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Grid_resumen_cajones.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.Grid_resumen_cajones.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Grid_resumen_cajones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.Grid_resumen_cajones.DefaultCellStyle = dataGridViewCellStyle8;
            this.Grid_resumen_cajones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Grid_resumen_cajones.EnableHeadersVisualStyles = false;
            this.Grid_resumen_cajones.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Grid_resumen_cajones.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.Grid_resumen_cajones.Location = new System.Drawing.Point(14, 14);
            this.Grid_resumen_cajones.Name = "Grid_resumen_cajones";
            this.Grid_resumen_cajones.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Grid_resumen_cajones.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.Grid_resumen_cajones.RowHeadersVisible = false;
            this.Grid_resumen_cajones.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.Grid_resumen_cajones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.Grid_resumen_cajones.Size = new System.Drawing.Size(864, 268);
            this.Grid_resumen_cajones.TabIndex = 1;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.White;
            this.tabPage2.Controls.Add(this.panel6);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(902, 306);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Cajones vacios y/ó Llenos";
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.materialCard8);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel6.Location = new System.Drawing.Point(3, 3);
            this.panel6.Name = "panel6";
            this.panel6.Padding = new System.Windows.Forms.Padding(2);
            this.panel6.Size = new System.Drawing.Size(896, 300);
            this.panel6.TabIndex = 18;
            // 
            // materialCard8
            // 
            this.materialCard8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard8.Controls.Add(this.Grid_vacios_llenos);
            this.materialCard8.Depth = 0;
            this.materialCard8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialCard8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard8.Location = new System.Drawing.Point(2, 2);
            this.materialCard8.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard8.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard8.Name = "materialCard8";
            this.materialCard8.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard8.Size = new System.Drawing.Size(892, 296);
            this.materialCard8.TabIndex = 10;
            // 
            // Grid_vacios_llenos
            // 
            this.Grid_vacios_llenos.AllowUserToAddRows = false;
            this.Grid_vacios_llenos.AllowUserToDeleteRows = false;
            this.Grid_vacios_llenos.AllowUserToResizeRows = false;
            this.Grid_vacios_llenos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.Grid_vacios_llenos.BackgroundColor = System.Drawing.Color.White;
            this.Grid_vacios_llenos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Grid_vacios_llenos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.Grid_vacios_llenos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Grid_vacios_llenos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.Grid_vacios_llenos.DefaultCellStyle = dataGridViewCellStyle11;
            this.Grid_vacios_llenos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Grid_vacios_llenos.EnableHeadersVisualStyles = false;
            this.Grid_vacios_llenos.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Grid_vacios_llenos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.Grid_vacios_llenos.Location = new System.Drawing.Point(14, 14);
            this.Grid_vacios_llenos.Name = "Grid_vacios_llenos";
            this.Grid_vacios_llenos.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Grid_vacios_llenos.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.Grid_vacios_llenos.RowHeadersVisible = false;
            this.Grid_vacios_llenos.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.Grid_vacios_llenos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.Grid_vacios_llenos.Size = new System.Drawing.Size(864, 268);
            this.Grid_vacios_llenos.TabIndex = 1;
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.White;
            this.tabPage3.Controls.Add(this.materialCard9);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(902, 306);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Tipo Almacenamiento";
            // 
            // materialCard9
            // 
            this.materialCard9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard9.Controls.Add(this.grid_storage_type);
            this.materialCard9.Depth = 0;
            this.materialCard9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialCard9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard9.Location = new System.Drawing.Point(3, 3);
            this.materialCard9.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard9.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard9.Name = "materialCard9";
            this.materialCard9.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard9.Size = new System.Drawing.Size(896, 300);
            this.materialCard9.TabIndex = 11;
            // 
            // grid_storage_type
            // 
            this.grid_storage_type.AllowUserToAddRows = false;
            this.grid_storage_type.AllowUserToDeleteRows = false;
            this.grid_storage_type.AllowUserToResizeRows = false;
            this.grid_storage_type.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid_storage_type.BackgroundColor = System.Drawing.Color.White;
            this.grid_storage_type.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid_storage_type.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.grid_storage_type.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid_storage_type.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid_storage_type.DefaultCellStyle = dataGridViewCellStyle14;
            this.grid_storage_type.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid_storage_type.EnableHeadersVisualStyles = false;
            this.grid_storage_type.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.grid_storage_type.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.grid_storage_type.Location = new System.Drawing.Point(14, 14);
            this.grid_storage_type.Name = "grid_storage_type";
            this.grid_storage_type.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid_storage_type.RowHeadersDefaultCellStyle = dataGridViewCellStyle15;
            this.grid_storage_type.RowHeadersVisible = false;
            this.grid_storage_type.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grid_storage_type.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid_storage_type.Size = new System.Drawing.Size(868, 272);
            this.grid_storage_type.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.materialCard6);
            this.panel4.Location = new System.Drawing.Point(958, 495);
            this.panel4.Name = "panel4";
            this.panel4.Padding = new System.Windows.Forms.Padding(2);
            this.panel4.Size = new System.Drawing.Size(198, 122);
            this.panel4.TabIndex = 16;
            // 
            // materialCard6
            // 
            this.materialCard6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard6.Controls.Add(this.btn_canojes_exp_excel);
            this.materialCard6.Controls.Add(this.btn_Conv_Adm);
            this.materialCard6.Depth = 0;
            this.materialCard6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialCard6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard6.Location = new System.Drawing.Point(2, 2);
            this.materialCard6.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard6.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard6.Name = "materialCard6";
            this.materialCard6.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard6.Size = new System.Drawing.Size(194, 118);
            this.materialCard6.TabIndex = 10;
            // 
            // btn_canojes_exp_excel
            // 
            this.btn_canojes_exp_excel.Location = new System.Drawing.Point(8, 12);
            this.btn_canojes_exp_excel.Name = "btn_canojes_exp_excel";
            this.btn_canojes_exp_excel.Size = new System.Drawing.Size(100, 30);
            this.btn_canojes_exp_excel.TabIndex = 12;
            this.btn_canojes_exp_excel.Text = "📊 Exportar Excel";
            this.btn_canojes_exp_excel.UseSelectable = true;
            this.btn_canojes_exp_excel.Click += new System.EventHandler(this.btn_canojes_exp_excel_Click);
            // 
            // btn_Conv_Adm
            // 
            this.btn_Conv_Adm.Location = new System.Drawing.Point(8, 48);
            this.btn_Conv_Adm.Name = "btn_Conv_Adm";
            this.btn_Conv_Adm.Size = new System.Drawing.Size(149, 53);
            this.btn_Conv_Adm.TabIndex = 13;
            this.btn_Conv_Adm.Text = "Inventario\r\nAtmosfera /Convencional";
            this.btn_Conv_Adm.UseSelectable = true;
            this.btn_Conv_Adm.Click += new System.EventHandler(this.btn_Conv_Adm_Click);
            // 
            // panel_TOOL_MP
            // 
            this.panel_TOOL_MP.Controls.Add(this.materialCard5);
            this.panel_TOOL_MP.Location = new System.Drawing.Point(958, 358);
            this.panel_TOOL_MP.Name = "panel_TOOL_MP";
            this.panel_TOOL_MP.Padding = new System.Windows.Forms.Padding(2);
            this.panel_TOOL_MP.Size = new System.Drawing.Size(196, 122);
            this.panel_TOOL_MP.TabIndex = 15;
            // 
            // materialCard5
            // 
            this.materialCard5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard5.Controls.Add(this.btnExportarExcel_MP);
            this.materialCard5.Controls.Add(this.btn_Admin_MP);
            this.materialCard5.Depth = 0;
            this.materialCard5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialCard5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard5.Location = new System.Drawing.Point(2, 2);
            this.materialCard5.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard5.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard5.Name = "materialCard5";
            this.materialCard5.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard5.Size = new System.Drawing.Size(192, 118);
            this.materialCard5.TabIndex = 10;
            // 
            // btnExportarExcel_MP
            // 
            this.btnExportarExcel_MP.Location = new System.Drawing.Point(6, 12);
            this.btnExportarExcel_MP.Name = "btnExportarExcel_MP";
            this.btnExportarExcel_MP.Size = new System.Drawing.Size(100, 30);
            this.btnExportarExcel_MP.TabIndex = 12;
            this.btnExportarExcel_MP.Text = "📊 Exportar Excel";
            this.btnExportarExcel_MP.UseSelectable = true;
            this.btnExportarExcel_MP.Click += new System.EventHandler(this.btnExportarExcel_MP_Click);
            // 
            // btn_Admin_MP
            // 
            this.btn_Admin_MP.Location = new System.Drawing.Point(6, 48);
            this.btn_Admin_MP.Name = "btn_Admin_MP";
            this.btn_Admin_MP.Size = new System.Drawing.Size(169, 30);
            this.btn_Admin_MP.TabIndex = 13;
            this.btn_Admin_MP.Text = "Administrar Materia Prima";
            this.btn_Admin_MP.UseSelectable = true;
            this.btn_Admin_MP.Click += new System.EventHandler(this.btn_Admin_MP_Click);
            // 
            // panel_Filtros_MP
            // 
            this.panel_Filtros_MP.Controls.Add(this.materialCard4);
            this.panel_Filtros_MP.Location = new System.Drawing.Point(31, 356);
            this.panel_Filtros_MP.Name = "panel_Filtros_MP";
            this.panel_Filtros_MP.Padding = new System.Windows.Forms.Padding(2);
            this.panel_Filtros_MP.Size = new System.Drawing.Size(912, 124);
            this.panel_Filtros_MP.TabIndex = 14;
            // 
            // materialCard4
            // 
            this.materialCard4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard4.Controls.Add(this.materialDivider1);
            this.materialCard4.Controls.Add(this.check_rango_fechas_mp);
            this.materialCard4.Controls.Add(this.lbl_date_final_mp);
            this.materialCard4.Controls.Add(this.dt_final_MP);
            this.materialCard4.Controls.Add(this.lbl_date_inicio_mp);
            this.materialCard4.Controls.Add(this.dt_inicio_MP);
            this.materialCard4.Controls.Add(this.lblTituloFiltros_MP);
            this.materialCard4.Controls.Add(this.lblBuscar_MP);
            this.materialCard4.Controls.Add(this.txtBuscar_MP);
            this.materialCard4.Controls.Add(this.btnFiltrar_MP);
            this.materialCard4.Controls.Add(this.btnLimpiarFiltros_MP);
            this.materialCard4.Controls.Add(this.lblTotalRegistros);
            this.materialCard4.Depth = 0;
            this.materialCard4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialCard4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard4.Location = new System.Drawing.Point(2, 2);
            this.materialCard4.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard4.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard4.Name = "materialCard4";
            this.materialCard4.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard4.Size = new System.Drawing.Size(908, 120);
            this.materialCard4.TabIndex = 10;
            // 
            // materialDivider1
            // 
            this.materialDivider1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialDivider1.Depth = 0;
            this.materialDivider1.Location = new System.Drawing.Point(560, 14);
            this.materialDivider1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialDivider1.Name = "materialDivider1";
            this.materialDivider1.Size = new System.Drawing.Size(3, 90);
            this.materialDivider1.TabIndex = 17;
            this.materialDivider1.Text = "materialDivider1";
            // 
            // check_rango_fechas_mp
            // 
            this.check_rango_fechas_mp.AutoSize = true;
            this.check_rango_fechas_mp.Location = new System.Drawing.Point(576, 15);
            this.check_rango_fechas_mp.Name = "check_rango_fechas_mp";
            this.check_rango_fechas_mp.Size = new System.Drawing.Size(113, 15);
            this.check_rango_fechas_mp.TabIndex = 15;
            this.check_rango_fechas_mp.Text = "Filtrar por Fechas";
            this.check_rango_fechas_mp.UseSelectable = true;
            this.check_rango_fechas_mp.CheckedChanged += new System.EventHandler(this.check_rango_fechas_mp_CheckedChanged);
            // 
            // lbl_date_final_mp
            // 
            this.lbl_date_final_mp.AutoSize = true;
            this.lbl_date_final_mp.Location = new System.Drawing.Point(576, 86);
            this.lbl_date_final_mp.Name = "lbl_date_final_mp";
            this.lbl_date_final_mp.Size = new System.Drawing.Size(79, 19);
            this.lbl_date_final_mp.TabIndex = 14;
            this.lbl_date_final_mp.Text = "Fecha Inicial";
            this.lbl_date_final_mp.UseCustomBackColor = true;
            // 
            // dt_final_MP
            // 
            this.dt_final_MP.Enabled = false;
            this.dt_final_MP.Location = new System.Drawing.Point(661, 76);
            this.dt_final_MP.MinimumSize = new System.Drawing.Size(0, 29);
            this.dt_final_MP.Name = "dt_final_MP";
            this.dt_final_MP.Size = new System.Drawing.Size(200, 29);
            this.dt_final_MP.TabIndex = 13;
            // 
            // lbl_date_inicio_mp
            // 
            this.lbl_date_inicio_mp.AutoSize = true;
            this.lbl_date_inicio_mp.Location = new System.Drawing.Point(576, 51);
            this.lbl_date_inicio_mp.Name = "lbl_date_inicio_mp";
            this.lbl_date_inicio_mp.Size = new System.Drawing.Size(79, 19);
            this.lbl_date_inicio_mp.TabIndex = 12;
            this.lbl_date_inicio_mp.Text = "Fecha Inicial";
            this.lbl_date_inicio_mp.UseCustomBackColor = true;
            // 
            // dt_inicio_MP
            // 
            this.dt_inicio_MP.Enabled = false;
            this.dt_inicio_MP.Location = new System.Drawing.Point(661, 41);
            this.dt_inicio_MP.MinimumSize = new System.Drawing.Size(0, 29);
            this.dt_inicio_MP.Name = "dt_inicio_MP";
            this.dt_inicio_MP.Size = new System.Drawing.Size(200, 29);
            this.dt_inicio_MP.TabIndex = 11;
            // 
            // lblTituloFiltros_MP
            // 
            this.lblTituloFiltros_MP.AutoSize = true;
            this.lblTituloFiltros_MP.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTituloFiltros_MP.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTituloFiltros_MP.Location = new System.Drawing.Point(12, 14);
            this.lblTituloFiltros_MP.Name = "lblTituloFiltros_MP";
            this.lblTituloFiltros_MP.Size = new System.Drawing.Size(95, 25);
            this.lblTituloFiltros_MP.TabIndex = 5;
            this.lblTituloFiltros_MP.Text = "🔍 Filtros";
            this.lblTituloFiltros_MP.UseCustomBackColor = true;
            // 
            // lblBuscar_MP
            // 
            this.lblBuscar_MP.AutoSize = true;
            this.lblBuscar_MP.Location = new System.Drawing.Point(12, 49);
            this.lblBuscar_MP.Name = "lblBuscar_MP";
            this.lblBuscar_MP.Size = new System.Drawing.Size(51, 19);
            this.lblBuscar_MP.TabIndex = 6;
            this.lblBuscar_MP.Text = "Buscar:";
            this.lblBuscar_MP.UseCustomBackColor = true;
            // 
            // txtBuscar_MP
            // 
            // 
            // 
            // 
            this.txtBuscar_MP.CustomButton.Image = null;
            this.txtBuscar_MP.CustomButton.Location = new System.Drawing.Point(228, 1);
            this.txtBuscar_MP.CustomButton.Name = "";
            this.txtBuscar_MP.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtBuscar_MP.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtBuscar_MP.CustomButton.TabIndex = 1;
            this.txtBuscar_MP.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtBuscar_MP.CustomButton.UseSelectable = true;
            this.txtBuscar_MP.CustomButton.Visible = false;
            this.txtBuscar_MP.Lines = new string[0];
            this.txtBuscar_MP.Location = new System.Drawing.Point(72, 45);
            this.txtBuscar_MP.MaxLength = 32767;
            this.txtBuscar_MP.Name = "txtBuscar_MP";
            this.txtBuscar_MP.PasswordChar = '\0';
            this.txtBuscar_MP.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBuscar_MP.SelectedText = "";
            this.txtBuscar_MP.SelectionLength = 0;
            this.txtBuscar_MP.SelectionStart = 0;
            this.txtBuscar_MP.ShortcutsEnabled = true;
            this.txtBuscar_MP.Size = new System.Drawing.Size(250, 23);
            this.txtBuscar_MP.TabIndex = 8;
            this.txtBuscar_MP.UseSelectable = true;
            this.txtBuscar_MP.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtBuscar_MP.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtBuscar_MP.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBuscar_MP_KeyPress);
            // 
            // btnFiltrar_MP
            // 
            this.btnFiltrar_MP.Location = new System.Drawing.Point(342, 45);
            this.btnFiltrar_MP.Name = "btnFiltrar_MP";
            this.btnFiltrar_MP.Size = new System.Drawing.Size(80, 25);
            this.btnFiltrar_MP.TabIndex = 9;
            this.btnFiltrar_MP.Text = "🔍 Filtrar";
            this.btnFiltrar_MP.UseSelectable = true;
            this.btnFiltrar_MP.Click += new System.EventHandler(this.btnFiltrar_MP_Click);
            // 
            // btnLimpiarFiltros_MP
            // 
            this.btnLimpiarFiltros_MP.Location = new System.Drawing.Point(428, 45);
            this.btnLimpiarFiltros_MP.Name = "btnLimpiarFiltros_MP";
            this.btnLimpiarFiltros_MP.Size = new System.Drawing.Size(80, 25);
            this.btnLimpiarFiltros_MP.TabIndex = 10;
            this.btnLimpiarFiltros_MP.Text = "🧹 Limpiar";
            this.btnLimpiarFiltros_MP.UseSelectable = true;
            this.btnLimpiarFiltros_MP.Click += new System.EventHandler(this.btnLimpiarFiltros_MP_Click);
            // 
            // lblTotalRegistros
            // 
            this.lblTotalRegistros.AutoSize = true;
            this.lblTotalRegistros.Location = new System.Drawing.Point(12, 80);
            this.lblTotalRegistros.Name = "lblTotalRegistros";
            this.lblTotalRegistros.Size = new System.Drawing.Size(104, 19);
            this.lblTotalRegistros.TabIndex = 7;
            this.lblTotalRegistros.Text = "Total: 0 registros";
            this.lblTotalRegistros.UseCustomBackColor = true;
            // 
            // panelGridMP
            // 
            this.panelGridMP.Controls.Add(this.materialCard3);
            this.panelGridMP.Location = new System.Drawing.Point(31, 18);
            this.panelGridMP.Name = "panelGridMP";
            this.panelGridMP.Padding = new System.Windows.Forms.Padding(2);
            this.panelGridMP.Size = new System.Drawing.Size(1125, 323);
            this.panelGridMP.TabIndex = 11;
            // 
            // materialCard3
            // 
            this.materialCard3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard3.Controls.Add(this.gridEntradas);
            this.materialCard3.Depth = 0;
            this.materialCard3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialCard3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard3.Location = new System.Drawing.Point(2, 2);
            this.materialCard3.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard3.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard3.Name = "materialCard3";
            this.materialCard3.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard3.Size = new System.Drawing.Size(1121, 319);
            this.materialCard3.TabIndex = 10;
            // 
            // gridEntradas
            // 
            this.gridEntradas.AllowUserToAddRows = false;
            this.gridEntradas.AllowUserToDeleteRows = false;
            this.gridEntradas.AllowUserToResizeRows = false;
            this.gridEntradas.BackgroundColor = System.Drawing.Color.White;
            this.gridEntradas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridEntradas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridEntradas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEntradas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridEntradas.DefaultCellStyle = dataGridViewCellStyle17;
            this.gridEntradas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridEntradas.EnableHeadersVisualStyles = false;
            this.gridEntradas.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridEntradas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.gridEntradas.Location = new System.Drawing.Point(14, 14);
            this.gridEntradas.Name = "gridEntradas";
            this.gridEntradas.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEntradas.RowHeadersDefaultCellStyle = dataGridViewCellStyle18;
            this.gridEntradas.RowHeadersVisible = false;
            this.gridEntradas.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridEntradas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridEntradas.Size = new System.Drawing.Size(1093, 291);
            this.gridEntradas.TabIndex = 1;
            this.gridEntradas.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.gridEntradas_CellFormatting);
            this.gridEntradas.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.gridEntradas_CellPainting);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.inventarioToolStripMenuItem,
            this.materiaPrimaToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(20, 60);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.menuStrip1.Size = new System.Drawing.Size(1240, 24);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // inventarioToolStripMenuItem
            // 
            this.inventarioToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.inventarioToolStripMenuItem1,
            this.categoriaToolStripMenuItem,
            this.materialToolStripMenuItem1,
            this.toolStripMenuItem1,
            this.toolStripMenuItem2});
            this.inventarioToolStripMenuItem.Image = global::Almacen.Properties.Resources.pen_to_square_solid;
            this.inventarioToolStripMenuItem.Name = "inventarioToolStripMenuItem";
            this.inventarioToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.inventarioToolStripMenuItem.Text = "Editar";
            // 
            // inventarioToolStripMenuItem1
            // 
            this.inventarioToolStripMenuItem1.Image = global::Almacen.Properties.Resources.list_check_solid;
            this.inventarioToolStripMenuItem1.Name = "inventarioToolStripMenuItem1";
            this.inventarioToolStripMenuItem1.Size = new System.Drawing.Size(138, 22);
            this.inventarioToolStripMenuItem1.Text = "Inventario";
            this.inventarioToolStripMenuItem1.Click += new System.EventHandler(this.inventarioToolStripMenuItem1_Click);
            // 
            // categoriaToolStripMenuItem
            // 
            this.categoriaToolStripMenuItem.Image = global::Almacen.Properties.Resources.menu_12637182;
            this.categoriaToolStripMenuItem.Name = "categoriaToolStripMenuItem";
            this.categoriaToolStripMenuItem.Size = new System.Drawing.Size(138, 22);
            this.categoriaToolStripMenuItem.Text = "Categorias";
            this.categoriaToolStripMenuItem.Click += new System.EventHandler(this.categoriaToolStripMenuItem_Click);
            // 
            // materialToolStripMenuItem1
            // 
            this.materialToolStripMenuItem1.AutoSize = false;
            this.materialToolStripMenuItem1.Image = global::Almacen.Properties.Resources.map_4550214;
            this.materialToolStripMenuItem1.Name = "materialToolStripMenuItem1";
            this.materialToolStripMenuItem1.Size = new System.Drawing.Size(128, 32);
            this.materialToolStripMenuItem1.Text = "Ubicaciones";
            this.materialToolStripMenuItem1.Click += new System.EventHandler(this.materialToolStripMenuItem1_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Image = global::Almacen.Properties.Resources.money_8366542;
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(138, 22);
            this.toolStripMenuItem1.Text = "Costos";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Image = global::Almacen.Properties.Resources.collaboration_800766;
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(138, 22);
            this.toolStripMenuItem2.Text = "Clientes";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // materiaPrimaToolStripMenuItem
            // 
            this.materiaPrimaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem3,
            this.toolStripMenuItem4,
            this.toolStripMenuItem5,
            this.toolStripMenuItem6,
            this.toolStripMenuItem7,
            this.toolStripMenuItem8,
            this.toolStripMenuItem9});
            this.materiaPrimaToolStripMenuItem.Image = global::Almacen.Properties.Resources.wheel_barrow_15915334;
            this.materiaPrimaToolStripMenuItem.Name = "materiaPrimaToolStripMenuItem";
            this.materiaPrimaToolStripMenuItem.Size = new System.Drawing.Size(188, 20);
            this.materiaPrimaToolStripMenuItem.Text = "Configuración Materia Prima";
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Image = global::Almacen.Properties.Resources.farmer_3673377;
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(189, 22);
            this.toolStripMenuItem3.Text = "Productores";
            this.toolStripMenuItem3.Click += new System.EventHandler(this.toolStripMenuItem3_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Image = global::Almacen.Properties.Resources.apple_273405;
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(189, 22);
            this.toolStripMenuItem4.Text = "Variedades";
            this.toolStripMenuItem4.Click += new System.EventHandler(this.toolStripMenuItem4_Click);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Image = global::Almacen.Properties.Resources.frontal_truck_45882;
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(189, 22);
            this.toolStripMenuItem5.Text = "Motivos de salida";
            this.toolStripMenuItem5.Click += new System.EventHandler(this.toolStripMenuItem5_Click);
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Image = global::Almacen.Properties.Resources.map_4550214;
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(189, 22);
            this.toolStripMenuItem6.Text = "Procedencia";
            this.toolStripMenuItem6.Click += new System.EventHandler(this.toolStripMenuItem6_Click);
            // 
            // toolStripMenuItem7
            // 
            this.toolStripMenuItem7.Image = global::Almacen.Properties.Resources.steering_wheel_8268708;
            this.toolStripMenuItem7.Name = "toolStripMenuItem7";
            this.toolStripMenuItem7.Size = new System.Drawing.Size(189, 22);
            this.toolStripMenuItem7.Text = "Choferes";
            this.toolStripMenuItem7.Click += new System.EventHandler(this.toolStripMenuItem7_Click);
            // 
            // toolStripMenuItem8
            // 
            this.toolStripMenuItem8.Image = global::Almacen.Properties.Resources.open_box_4240608;
            this.toolStripMenuItem8.Name = "toolStripMenuItem8";
            this.toolStripMenuItem8.Size = new System.Drawing.Size(189, 22);
            this.toolStripMenuItem8.Text = "Cajones Refrigeración";
            this.toolStripMenuItem8.Click += new System.EventHandler(this.toolStripMenuItem8_Click);
            // 
            // toolStripMenuItem9
            // 
            this.toolStripMenuItem9.Image = global::Almacen.Properties.Resources.map_4550214;
            this.toolStripMenuItem9.Name = "toolStripMenuItem9";
            this.toolStripMenuItem9.Size = new System.Drawing.Size(189, 22);
            this.toolStripMenuItem9.Text = "Áreas";
            this.toolStripMenuItem9.Click += new System.EventHandler(this.toolStripMenuItem9_Click);
            // 
            // toolTip
            // 
            this.toolTip.Style = MetroFramework.MetroColorStyle.Blue;
            this.toolTip.StyleManager = null;
            this.toolTip.Theme = MetroFramework.MetroThemeStyle.Light;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 1012);
            this.Controls.Add(this.tab_principal);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.ShadowType = MetroFramework.Forms.MetroFormShadowType.DropShadow;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Shown += new System.EventHandler(this.Form1_Shown);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.tab_principal.ResumeLayout(false);
            this.metroTabPage1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.card_filtros.ResumeLayout(false);
            this.card_filtros.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.materialCard2.ResumeLayout(false);
            this.materialCard2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_Inventario)).EndInit();
            this.panel1.ResumeLayout(false);
            this.materialCard1.ResumeLayout(false);
            this.materialCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_req)).EndInit();
            this.metroTabPage2.ResumeLayout(false);
            this.tap_cajones.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.materialCard7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Grid_resumen_cajones)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.materialCard8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Grid_vacios_llenos)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.materialCard9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid_storage_type)).EndInit();
            this.panel4.ResumeLayout(false);
            this.materialCard6.ResumeLayout(false);
            this.panel_TOOL_MP.ResumeLayout(false);
            this.materialCard5.ResumeLayout(false);
            this.panel_Filtros_MP.ResumeLayout(false);
            this.materialCard4.ResumeLayout(false);
            this.materialCard4.PerformLayout();
            this.panelGridMP.ResumeLayout(false);
            this.materialCard3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridEntradas)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Controls.MetroTabControl tab_principal;
        private MetroFramework.Controls.MetroTabPage metroTabPage1;
        private MetroFramework.Controls.MetroTabPage metroTabPage2;
        private MetroFramework.Controls.MetroGrid grid_req;
        private MaterialSkin.Controls.MaterialCard materialCard1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private MaterialSkin.Controls.MaterialCard materialCard2;
        private MetroFramework.Controls.MetroGrid grid_Inventario;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem inventarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inventarioToolStripMenuItem1;
        private MetroFramework.Components.MetroToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem categoriaToolStripMenuItem;
        private MaterialSkin.Controls.MaterialToolStripMenuItem materialToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.Panel panel3;
        private MaterialSkin.Controls.MaterialCard card_filtros;
        private MetroFramework.Controls.MetroComboBox cmbTipoFiltroInventario;
        private MetroFramework.Controls.MetroLabel lblFiltroOPInventario;
        private MetroFramework.Controls.MetroTextBox txtFiltroOPInventario;
        private MetroFramework.Controls.MetroLabel lblFechaHastaInventario;
        private MetroFramework.Controls.MetroDateTime dtpFechaDesdeInventario;
        private MetroFramework.Controls.MetroLabel lblFechaDesdeInventario;
        private System.Windows.Forms.Button btnLimpiarFiltrosInventario;
        private System.Windows.Forms.Button btnFiltrarInventario;
        private MetroFramework.Controls.MetroDateTime dtpFechaHastaInventario;
        private System.Windows.Forms.Button btnExportarExcelInventario;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem materiaPrimaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7;
        private System.Windows.Forms.Panel panelGridMP;
        private MaterialSkin.Controls.MaterialCard materialCard3;
        private MetroFramework.Controls.MetroGrid gridEntradas;
        private System.Windows.Forms.Panel panel_Filtros_MP;
        private MaterialSkin.Controls.MaterialCard materialCard4;
        private MetroFramework.Controls.MetroLabel lblTituloFiltros_MP;
        private MetroFramework.Controls.MetroLabel lblBuscar_MP;
        private MetroFramework.Controls.MetroTextBox txtBuscar_MP;
        private MetroFramework.Controls.MetroButton btnFiltrar_MP;
        private MetroFramework.Controls.MetroButton btnLimpiarFiltros_MP;
        private MetroFramework.Controls.MetroLabel lblTotalRegistros;
        private System.Windows.Forms.Panel panel4;
        private MaterialSkin.Controls.MaterialCard materialCard6;
        private MetroFramework.Controls.MetroButton btn_canojes_exp_excel;
        private MetroFramework.Controls.MetroButton btn_Conv_Adm;
        private System.Windows.Forms.Panel panel_TOOL_MP;
        private MaterialSkin.Controls.MaterialCard materialCard5;
        private MetroFramework.Controls.MetroButton btnExportarExcel_MP;
        private MetroFramework.Controls.MetroButton btn_Admin_MP;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8;
        private MetroFramework.Controls.MetroCheckBox check_rango_fechas_mp;
        private MetroFramework.Controls.MetroLabel lbl_date_final_mp;
        private MetroFramework.Controls.MetroDateTime dt_final_MP;
        private MetroFramework.Controls.MetroLabel lbl_date_inicio_mp;
        private MetroFramework.Controls.MetroDateTime dt_inicio_MP;
        private MaterialSkin.Controls.MaterialDivider materialDivider1;
        private System.Windows.Forms.Panel panel5;
        private MaterialSkin.Controls.MaterialCard materialCard7;
        private MetroFramework.Controls.MetroGrid Grid_resumen_cajones;
        private MaterialSkin.Controls.MaterialTabControl tap_cajones;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private MaterialSkin.Controls.MaterialTabSelector materialTabSelector1;
        private System.Windows.Forms.Panel panel6;
        private MaterialSkin.Controls.MaterialCard materialCard8;
        private MetroFramework.Controls.MetroGrid Grid_vacios_llenos;
        private System.Windows.Forms.TabPage tabPage3;
        private MaterialSkin.Controls.MaterialCard materialCard9;
        private MetroFramework.Controls.MetroGrid grid_storage_type;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem9;
    }
}

