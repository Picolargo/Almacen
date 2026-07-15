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
            this.button1 = new System.Windows.Forms.Button();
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
            this.tab_principal.SelectedIndex = 0;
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
            this.metroTabPage2.Controls.Add(this.button1);
            this.metroTabPage2.HorizontalScrollbarBarColor = true;
            this.metroTabPage2.HorizontalScrollbarHighlightOnWheel = false;
            this.metroTabPage2.HorizontalScrollbarSize = 10;
            this.metroTabPage2.Location = new System.Drawing.Point(4, 38);
            this.metroTabPage2.Name = "metroTabPage2";
            this.metroTabPage2.Size = new System.Drawing.Size(1232, 866);
            this.metroTabPage2.TabIndex = 1;
            this.metroTabPage2.Text = "Producción";
            this.metroTabPage2.VerticalScrollbarBarColor = true;
            this.metroTabPage2.VerticalScrollbarHighlightOnWheel = false;
            this.metroTabPage2.VerticalScrollbarSize = 10;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(197, 146);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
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
            this.toolStripMenuItem7});
            this.materiaPrimaToolStripMenuItem.Image = global::Almacen.Properties.Resources.wheel_barrow_15915334;
            this.materiaPrimaToolStripMenuItem.Name = "materiaPrimaToolStripMenuItem";
            this.materiaPrimaToolStripMenuItem.Size = new System.Drawing.Size(109, 20);
            this.materiaPrimaToolStripMenuItem.Text = "Materia Prima";
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Image = global::Almacen.Properties.Resources.farmer_3673377;
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItem3.Text = "Productores";
            this.toolStripMenuItem3.Click += new System.EventHandler(this.toolStripMenuItem3_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Image = global::Almacen.Properties.Resources.apple_273405;
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItem4.Text = "Variedades";
            this.toolStripMenuItem4.Click += new System.EventHandler(this.toolStripMenuItem4_Click);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Image = global::Almacen.Properties.Resources.frontal_truck_45882;
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItem5.Text = "Motivos de salida";
            this.toolStripMenuItem5.Click += new System.EventHandler(this.toolStripMenuItem5_Click);
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Image = global::Almacen.Properties.Resources.map_4550214;
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItem6.Text = "Procedencia";
            this.toolStripMenuItem6.Click += new System.EventHandler(this.toolStripMenuItem6_Click);
            // 
            // toolStripMenuItem7
            // 
            this.toolStripMenuItem7.Image = global::Almacen.Properties.Resources.steering_wheel_8268708;
            this.toolStripMenuItem7.Name = "toolStripMenuItem7";
            this.toolStripMenuItem7.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItem7.Text = "Choferes";
            this.toolStripMenuItem7.Click += new System.EventHandler(this.toolStripMenuItem7_Click);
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
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.ShadowType = MetroFramework.Forms.MetroFormShadowType.DropShadow;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Load += new System.EventHandler(this.Form1_Load);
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
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7;
    }
}

