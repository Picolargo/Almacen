namespace Almacen
{
    partial class ReportesNivelForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelPrincipal = new System.Windows.Forms.Panel();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.gridReporte = new MetroFramework.Controls.MetroGrid();
            this.panelResumenReporte = new System.Windows.Forms.Panel();
            this.lblTituloResumenRpt = new MetroFramework.Controls.MetroLabel();
            this.panelSemaforoRpt = new System.Windows.Forms.Panel();
            this.lblSemaforoPendienteRpt = new MetroFramework.Controls.MetroLabel();
            this.lblSemaforoRojoRpt = new MetroFramework.Controls.MetroLabel();
            this.lblSemaforoVerdeRpt = new MetroFramework.Controls.MetroLabel();
            this.lblSemaforoSinAnalisisRpt = new MetroFramework.Controls.MetroLabel();
            this.lblSemaforoAmarilloRpt = new MetroFramework.Controls.MetroLabel();
            this.lblValorPendienteRpt = new MetroFramework.Controls.MetroLabel();
            this.lblValorRojoRpt = new MetroFramework.Controls.MetroLabel();
            this.lblValorVerdeRpt = new MetroFramework.Controls.MetroLabel();
            this.lblValorSinAnalisisRpt = new MetroFramework.Controls.MetroLabel();
            this.lblValorAmarilloRpt = new MetroFramework.Controls.MetroLabel();
            this.panelTamaniosRpt = new System.Windows.Forms.Panel();
            this.lblTamanioGrandeRpt = new MetroFramework.Controls.MetroLabel();
            this.lblTamanioMixtaRpt = new MetroFramework.Controls.MetroLabel();
            this.lblTamanioChicaRpt = new MetroFramework.Controls.MetroLabel();
            this.lblTamanioCanicaRpt = new MetroFramework.Controls.MetroLabel();
            this.lblValorGrandeRpt = new MetroFramework.Controls.MetroLabel();
            this.lblValorMixtaRpt = new MetroFramework.Controls.MetroLabel();
            this.lblValorChicaRpt = new MetroFramework.Controls.MetroLabel();
            this.lblValorCanicaRpt = new MetroFramework.Controls.MetroLabel();
            this.lblMermaRpt = new MetroFramework.Controls.MetroLabel();
            this.lblValorMermaRpt = new MetroFramework.Controls.MetroLabel();
            this.lblTotalRpt = new MetroFramework.Controls.MetroLabel();
            this.lblValorTotalRpt = new MetroFramework.Controls.MetroLabel();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.btnExportarExcel = new System.Windows.Forms.Button();
            this.btnLimpiarFiltros = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.panelBusqueda = new System.Windows.Forms.Panel();
            this.txtBuscarGrid = new MetroFramework.Controls.MetroTextBox();
            this.cbColumnaFiltro = new System.Windows.Forms.ComboBox();
            this.lblBuscar = new MetroFramework.Controls.MetroLabel();
            this.panelAnio = new System.Windows.Forms.Panel();
            this.cbAnio = new MetroFramework.Controls.MetroComboBox();
            this.lblAnio = new MetroFramework.Controls.MetroLabel();
            this.panelFechas = new System.Windows.Forms.Panel();
            this.dtpFechaHasta = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new MetroFramework.Controls.MetroLabel();
            this.dtpFechaDesde = new System.Windows.Forms.DateTimePicker();
            this.lblDesde = new MetroFramework.Controls.MetroLabel();
            this.cbReporte = new System.Windows.Forms.ComboBox();
            this.lblReporte = new MetroFramework.Controls.MetroLabel();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.lblTotal = new MetroFramework.Controls.MetroLabel();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.lblDescripcion = new MetroFramework.Controls.MetroLabel();
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.panelPrincipal.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridReporte)).BeginInit();
            this.panelResumenReporte.SuspendLayout();
            this.panelSemaforoRpt.SuspendLayout();
            this.panelTamaniosRpt.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            this.panelBusqueda.SuspendLayout();
            this.panelAnio.SuspendLayout();
            this.panelFechas.SuspendLayout();
            this.panelBotones.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelPrincipal
            // 
            this.panelPrincipal.AutoScroll = true;
            this.panelPrincipal.BackColor = System.Drawing.Color.White;
            this.panelPrincipal.Controls.Add(this.panelGrid);
            this.panelPrincipal.Controls.Add(this.panelFiltros);
            this.panelPrincipal.Controls.Add(this.panelBotones);
            this.panelPrincipal.Controls.Add(this.lblDescripcion);
            this.panelPrincipal.Controls.Add(this.lblTitulo);
            this.panelPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPrincipal.Location = new System.Drawing.Point(20, 60);
            this.panelPrincipal.Name = "panelPrincipal";
            this.panelPrincipal.Padding = new System.Windows.Forms.Padding(10, 10, 10, 15);
            this.panelPrincipal.Size = new System.Drawing.Size(1300, 780);
            this.panelPrincipal.TabIndex = 0;
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.gridReporte);
            this.panelGrid.Controls.Add(this.panelResumenReporte);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(10, 120);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.panelGrid.Size = new System.Drawing.Size(1280, 595);
            this.panelGrid.TabIndex = 3;
            // 
            // gridReporte
            // 
            this.gridReporte.AllowUserToAddRows = false;
            this.gridReporte.AllowUserToDeleteRows = false;
            this.gridReporte.AllowUserToResizeRows = false;
            this.gridReporte.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridReporte.BackgroundColor = System.Drawing.Color.White;
            this.gridReporte.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridReporte.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridReporte.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridReporte.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridReporte.ColumnHeadersHeight = 40;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridReporte.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridReporte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridReporte.EnableHeadersVisualStyles = false;
            this.gridReporte.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridReporte.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.gridReporte.Location = new System.Drawing.Point(0, 135);
            this.gridReporte.Name = "gridReporte";
            this.gridReporte.ReadOnly = true;
            this.gridReporte.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridReporte.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridReporte.RowHeadersVisible = false;
            this.gridReporte.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridReporte.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridReporte.Size = new System.Drawing.Size(1280, 455);
            this.gridReporte.TabIndex = 0;
            // 
            // panelResumenReporte
            // 
            this.panelResumenReporte.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelResumenReporte.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelResumenReporte.Controls.Add(this.lblTituloResumenRpt);
            this.panelResumenReporte.Controls.Add(this.panelSemaforoRpt);
            this.panelResumenReporte.Controls.Add(this.panelTamaniosRpt);
            this.panelResumenReporte.Controls.Add(this.lblMermaRpt);
            this.panelResumenReporte.Controls.Add(this.lblValorMermaRpt);
            this.panelResumenReporte.Controls.Add(this.lblTotalRpt);
            this.panelResumenReporte.Controls.Add(this.lblValorTotalRpt);
            this.panelResumenReporte.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelResumenReporte.Location = new System.Drawing.Point(0, 5);
            this.panelResumenReporte.Name = "panelResumenReporte";
            this.panelResumenReporte.Size = new System.Drawing.Size(1280, 130);
            this.panelResumenReporte.TabIndex = 1;
            this.panelResumenReporte.Visible = false;
            // 
            // lblTituloResumenRpt
            // 
            this.lblTituloResumenRpt.AutoSize = true;
            this.lblTituloResumenRpt.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTituloResumenRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTituloResumenRpt.Location = new System.Drawing.Point(15, 8);
            this.lblTituloResumenRpt.Name = "lblTituloResumenRpt";
            this.lblTituloResumenRpt.Size = new System.Drawing.Size(385, 25);
            this.lblTituloResumenRpt.TabIndex = 0;
            this.lblTituloResumenRpt.Text = "📊 RESUMEN DE INVENTARIO INDUSTRIAL";
            this.lblTituloResumenRpt.UseCustomBackColor = true;
            // 
            // panelSemaforoRpt
            // 
            this.panelSemaforoRpt.Controls.Add(this.lblSemaforoPendienteRpt);
            this.panelSemaforoRpt.Controls.Add(this.lblSemaforoRojoRpt);
            this.panelSemaforoRpt.Controls.Add(this.lblSemaforoVerdeRpt);
            this.panelSemaforoRpt.Controls.Add(this.lblSemaforoSinAnalisisRpt);
            this.panelSemaforoRpt.Controls.Add(this.lblSemaforoAmarilloRpt);
            this.panelSemaforoRpt.Controls.Add(this.lblValorPendienteRpt);
            this.panelSemaforoRpt.Controls.Add(this.lblValorRojoRpt);
            this.panelSemaforoRpt.Controls.Add(this.lblValorVerdeRpt);
            this.panelSemaforoRpt.Controls.Add(this.lblValorSinAnalisisRpt);
            this.panelSemaforoRpt.Controls.Add(this.lblValorAmarilloRpt);
            this.panelSemaforoRpt.Location = new System.Drawing.Point(15, 40);
            this.panelSemaforoRpt.Name = "panelSemaforoRpt";
            this.panelSemaforoRpt.Size = new System.Drawing.Size(550, 80);
            this.panelSemaforoRpt.TabIndex = 1;
            // 
            // lblSemaforoPendienteRpt
            // 
            this.lblSemaforoPendienteRpt.AutoSize = true;
            this.lblSemaforoPendienteRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblSemaforoPendienteRpt.Location = new System.Drawing.Point(3, 5);
            this.lblSemaforoPendienteRpt.Name = "lblSemaforoPendienteRpt";
            this.lblSemaforoPendienteRpt.Size = new System.Drawing.Size(83, 19);
            this.lblSemaforoPendienteRpt.TabIndex = 0;
            this.lblSemaforoPendienteRpt.Text = "PENDIENTE";
            this.lblSemaforoPendienteRpt.UseCustomBackColor = true;
            // 
            // lblSemaforoRojoRpt
            // 
            this.lblSemaforoRojoRpt.AutoSize = true;
            this.lblSemaforoRojoRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblSemaforoRojoRpt.ForeColor = System.Drawing.Color.Red;
            this.lblSemaforoRojoRpt.Location = new System.Drawing.Point(3, 32);
            this.lblSemaforoRojoRpt.Name = "lblSemaforoRojoRpt";
            this.lblSemaforoRojoRpt.Size = new System.Drawing.Size(46, 19);
            this.lblSemaforoRojoRpt.TabIndex = 1;
            this.lblSemaforoRojoRpt.Text = "ROJO";
            this.lblSemaforoRojoRpt.UseCustomBackColor = true;
            // 
            // lblSemaforoVerdeRpt
            // 
            this.lblSemaforoVerdeRpt.AutoSize = true;
            this.lblSemaforoVerdeRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblSemaforoVerdeRpt.ForeColor = System.Drawing.Color.Green;
            this.lblSemaforoVerdeRpt.Location = new System.Drawing.Point(150, 5);
            this.lblSemaforoVerdeRpt.Name = "lblSemaforoVerdeRpt";
            this.lblSemaforoVerdeRpt.Size = new System.Drawing.Size(51, 19);
            this.lblSemaforoVerdeRpt.TabIndex = 2;
            this.lblSemaforoVerdeRpt.Text = "VERDE";
            this.lblSemaforoVerdeRpt.UseCustomBackColor = true;
            // 
            // lblSemaforoSinAnalisisRpt
            // 
            this.lblSemaforoSinAnalisisRpt.AutoSize = true;
            this.lblSemaforoSinAnalisisRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblSemaforoSinAnalisisRpt.ForeColor = System.Drawing.Color.Gray;
            this.lblSemaforoSinAnalisisRpt.Location = new System.Drawing.Point(290, 5);
            this.lblSemaforoSinAnalisisRpt.Name = "lblSemaforoSinAnalisisRpt";
            this.lblSemaforoSinAnalisisRpt.Size = new System.Drawing.Size(98, 19);
            this.lblSemaforoSinAnalisisRpt.TabIndex = 3;
            this.lblSemaforoSinAnalisisRpt.Text = "SIN ANÁLISIS";
            this.lblSemaforoSinAnalisisRpt.UseCustomBackColor = true;
            // 
            // lblSemaforoAmarilloRpt
            // 
            this.lblSemaforoAmarilloRpt.AutoSize = true;
            this.lblSemaforoAmarilloRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblSemaforoAmarilloRpt.ForeColor = System.Drawing.Color.Goldenrod;
            this.lblSemaforoAmarilloRpt.Location = new System.Drawing.Point(150, 32);
            this.lblSemaforoAmarilloRpt.Name = "lblSemaforoAmarilloRpt";
            this.lblSemaforoAmarilloRpt.Size = new System.Drawing.Size(80, 19);
            this.lblSemaforoAmarilloRpt.TabIndex = 4;
            this.lblSemaforoAmarilloRpt.Text = "AMARILLO";
            this.lblSemaforoAmarilloRpt.UseCustomBackColor = true;
            // 
            // lblValorPendienteRpt
            // 
            this.lblValorPendienteRpt.AutoSize = true;
            this.lblValorPendienteRpt.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorPendienteRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorPendienteRpt.Location = new System.Drawing.Point(92, 3);
            this.lblValorPendienteRpt.Name = "lblValorPendienteRpt";
            this.lblValorPendienteRpt.Size = new System.Drawing.Size(22, 25);
            this.lblValorPendienteRpt.TabIndex = 5;
            this.lblValorPendienteRpt.Text = "0";
            this.lblValorPendienteRpt.UseCustomBackColor = true;
            // 
            // lblValorRojoRpt
            // 
            this.lblValorRojoRpt.AutoSize = true;
            this.lblValorRojoRpt.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorRojoRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorRojoRpt.ForeColor = System.Drawing.Color.Red;
            this.lblValorRojoRpt.Location = new System.Drawing.Point(92, 30);
            this.lblValorRojoRpt.Name = "lblValorRojoRpt";
            this.lblValorRojoRpt.Size = new System.Drawing.Size(22, 25);
            this.lblValorRojoRpt.TabIndex = 6;
            this.lblValorRojoRpt.Text = "0";
            this.lblValorRojoRpt.UseCustomBackColor = true;
            // 
            // lblValorVerdeRpt
            // 
            this.lblValorVerdeRpt.AutoSize = true;
            this.lblValorVerdeRpt.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorVerdeRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorVerdeRpt.ForeColor = System.Drawing.Color.Green;
            this.lblValorVerdeRpt.Location = new System.Drawing.Point(236, 3);
            this.lblValorVerdeRpt.Name = "lblValorVerdeRpt";
            this.lblValorVerdeRpt.Size = new System.Drawing.Size(22, 25);
            this.lblValorVerdeRpt.TabIndex = 7;
            this.lblValorVerdeRpt.Text = "0";
            this.lblValorVerdeRpt.UseCustomBackColor = true;
            // 
            // lblValorSinAnalisisRpt
            // 
            this.lblValorSinAnalisisRpt.AutoSize = true;
            this.lblValorSinAnalisisRpt.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorSinAnalisisRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorSinAnalisisRpt.ForeColor = System.Drawing.Color.Gray;
            this.lblValorSinAnalisisRpt.Location = new System.Drawing.Point(400, 3);
            this.lblValorSinAnalisisRpt.Name = "lblValorSinAnalisisRpt";
            this.lblValorSinAnalisisRpt.Size = new System.Drawing.Size(22, 25);
            this.lblValorSinAnalisisRpt.TabIndex = 8;
            this.lblValorSinAnalisisRpt.Text = "0";
            this.lblValorSinAnalisisRpt.UseCustomBackColor = true;
            // 
            // lblValorAmarilloRpt
            // 
            this.lblValorAmarilloRpt.AutoSize = true;
            this.lblValorAmarilloRpt.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorAmarilloRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorAmarilloRpt.ForeColor = System.Drawing.Color.Goldenrod;
            this.lblValorAmarilloRpt.Location = new System.Drawing.Point(236, 30);
            this.lblValorAmarilloRpt.Name = "lblValorAmarilloRpt";
            this.lblValorAmarilloRpt.Size = new System.Drawing.Size(22, 25);
            this.lblValorAmarilloRpt.TabIndex = 9;
            this.lblValorAmarilloRpt.Text = "0";
            this.lblValorAmarilloRpt.UseCustomBackColor = true;
            // 
            // panelTamaniosRpt
            // 
            this.panelTamaniosRpt.Controls.Add(this.lblTamanioGrandeRpt);
            this.panelTamaniosRpt.Controls.Add(this.lblTamanioMixtaRpt);
            this.panelTamaniosRpt.Controls.Add(this.lblTamanioChicaRpt);
            this.panelTamaniosRpt.Controls.Add(this.lblTamanioCanicaRpt);
            this.panelTamaniosRpt.Controls.Add(this.lblValorGrandeRpt);
            this.panelTamaniosRpt.Controls.Add(this.lblValorMixtaRpt);
            this.panelTamaniosRpt.Controls.Add(this.lblValorChicaRpt);
            this.panelTamaniosRpt.Controls.Add(this.lblValorCanicaRpt);
            this.panelTamaniosRpt.Location = new System.Drawing.Point(570, 40);
            this.panelTamaniosRpt.Name = "panelTamaniosRpt";
            this.panelTamaniosRpt.Size = new System.Drawing.Size(260, 80);
            this.panelTamaniosRpt.TabIndex = 2;
            // 
            // lblTamanioGrandeRpt
            // 
            this.lblTamanioGrandeRpt.AutoSize = true;
            this.lblTamanioGrandeRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTamanioGrandeRpt.Location = new System.Drawing.Point(3, 5);
            this.lblTamanioGrandeRpt.Name = "lblTamanioGrandeRpt";
            this.lblTamanioGrandeRpt.Size = new System.Drawing.Size(66, 19);
            this.lblTamanioGrandeRpt.TabIndex = 0;
            this.lblTamanioGrandeRpt.Text = "GRANDE";
            this.lblTamanioGrandeRpt.UseCustomBackColor = true;
            // 
            // lblTamanioMixtaRpt
            // 
            this.lblTamanioMixtaRpt.AutoSize = true;
            this.lblTamanioMixtaRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTamanioMixtaRpt.Location = new System.Drawing.Point(3, 32);
            this.lblTamanioMixtaRpt.Name = "lblTamanioMixtaRpt";
            this.lblTamanioMixtaRpt.Size = new System.Drawing.Size(52, 19);
            this.lblTamanioMixtaRpt.TabIndex = 1;
            this.lblTamanioMixtaRpt.Text = "MIXTA";
            this.lblTamanioMixtaRpt.UseCustomBackColor = true;
            // 
            // lblTamanioChicaRpt
            // 
            this.lblTamanioChicaRpt.AutoSize = true;
            this.lblTamanioChicaRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTamanioChicaRpt.Location = new System.Drawing.Point(130, 5);
            this.lblTamanioChicaRpt.Name = "lblTamanioChicaRpt";
            this.lblTamanioChicaRpt.Size = new System.Drawing.Size(52, 19);
            this.lblTamanioChicaRpt.TabIndex = 2;
            this.lblTamanioChicaRpt.Text = "CHICA";
            this.lblTamanioChicaRpt.UseCustomBackColor = true;
            // 
            // lblTamanioCanicaRpt
            // 
            this.lblTamanioCanicaRpt.AutoSize = true;
            this.lblTamanioCanicaRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTamanioCanicaRpt.Location = new System.Drawing.Point(130, 32);
            this.lblTamanioCanicaRpt.Name = "lblTamanioCanicaRpt";
            this.lblTamanioCanicaRpt.Size = new System.Drawing.Size(62, 19);
            this.lblTamanioCanicaRpt.TabIndex = 3;
            this.lblTamanioCanicaRpt.Text = "CANICA";
            this.lblTamanioCanicaRpt.UseCustomBackColor = true;
            // 
            // lblValorGrandeRpt
            // 
            this.lblValorGrandeRpt.AutoSize = true;
            this.lblValorGrandeRpt.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorGrandeRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorGrandeRpt.Location = new System.Drawing.Point(75, 3);
            this.lblValorGrandeRpt.Name = "lblValorGrandeRpt";
            this.lblValorGrandeRpt.Size = new System.Drawing.Size(22, 25);
            this.lblValorGrandeRpt.TabIndex = 4;
            this.lblValorGrandeRpt.Text = "0";
            this.lblValorGrandeRpt.UseCustomBackColor = true;
            // 
            // lblValorMixtaRpt
            // 
            this.lblValorMixtaRpt.AutoSize = true;
            this.lblValorMixtaRpt.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorMixtaRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorMixtaRpt.Location = new System.Drawing.Point(75, 30);
            this.lblValorMixtaRpt.Name = "lblValorMixtaRpt";
            this.lblValorMixtaRpt.Size = new System.Drawing.Size(22, 25);
            this.lblValorMixtaRpt.TabIndex = 5;
            this.lblValorMixtaRpt.Text = "0";
            this.lblValorMixtaRpt.UseCustomBackColor = true;
            // 
            // lblValorChicaRpt
            // 
            this.lblValorChicaRpt.AutoSize = true;
            this.lblValorChicaRpt.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorChicaRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorChicaRpt.Location = new System.Drawing.Point(198, 3);
            this.lblValorChicaRpt.Name = "lblValorChicaRpt";
            this.lblValorChicaRpt.Size = new System.Drawing.Size(22, 25);
            this.lblValorChicaRpt.TabIndex = 6;
            this.lblValorChicaRpt.Text = "0";
            this.lblValorChicaRpt.UseCustomBackColor = true;
            // 
            // lblValorCanicaRpt
            // 
            this.lblValorCanicaRpt.AutoSize = true;
            this.lblValorCanicaRpt.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorCanicaRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorCanicaRpt.Location = new System.Drawing.Point(198, 30);
            this.lblValorCanicaRpt.Name = "lblValorCanicaRpt";
            this.lblValorCanicaRpt.Size = new System.Drawing.Size(22, 25);
            this.lblValorCanicaRpt.TabIndex = 7;
            this.lblValorCanicaRpt.Text = "0";
            this.lblValorCanicaRpt.UseCustomBackColor = true;
            // 
            // lblMermaRpt
            // 
            this.lblMermaRpt.AutoSize = true;
            this.lblMermaRpt.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblMermaRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblMermaRpt.ForeColor = System.Drawing.Color.DarkRed;
            this.lblMermaRpt.Location = new System.Drawing.Point(845, 45);
            this.lblMermaRpt.Name = "lblMermaRpt";
            this.lblMermaRpt.Size = new System.Drawing.Size(81, 25);
            this.lblMermaRpt.TabIndex = 3;
            this.lblMermaRpt.Text = "MERMA";
            this.lblMermaRpt.UseCustomBackColor = true;
            // 
            // lblValorMermaRpt
            // 
            this.lblValorMermaRpt.AutoSize = true;
            this.lblValorMermaRpt.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorMermaRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorMermaRpt.ForeColor = System.Drawing.Color.DarkRed;
            this.lblValorMermaRpt.Location = new System.Drawing.Point(845, 75);
            this.lblValorMermaRpt.Name = "lblValorMermaRpt";
            this.lblValorMermaRpt.Size = new System.Drawing.Size(22, 25);
            this.lblValorMermaRpt.TabIndex = 4;
            this.lblValorMermaRpt.Text = "0";
            this.lblValorMermaRpt.UseCustomBackColor = true;
            // 
            // lblTotalRpt
            // 
            this.lblTotalRpt.AutoSize = true;
            this.lblTotalRpt.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTotalRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTotalRpt.Location = new System.Drawing.Point(985, 45);
            this.lblTotalRpt.Name = "lblTotalRpt";
            this.lblTotalRpt.Size = new System.Drawing.Size(67, 25);
            this.lblTotalRpt.TabIndex = 5;
            this.lblTotalRpt.Text = "TOTAL";
            this.lblTotalRpt.UseCustomBackColor = true;
            // 
            // lblValorTotalRpt
            // 
            this.lblValorTotalRpt.AutoSize = true;
            this.lblValorTotalRpt.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorTotalRpt.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorTotalRpt.Location = new System.Drawing.Point(985, 75);
            this.lblValorTotalRpt.Name = "lblValorTotalRpt";
            this.lblValorTotalRpt.Size = new System.Drawing.Size(22, 25);
            this.lblValorTotalRpt.TabIndex = 6;
            this.lblValorTotalRpt.Text = "0";
            this.lblValorTotalRpt.UseCustomBackColor = true;
            // 
            // panelFiltros
            // 
            this.panelFiltros.Controls.Add(this.btnExportarExcel);
            this.panelFiltros.Controls.Add(this.btnLimpiarFiltros);
            this.panelFiltros.Controls.Add(this.btnBuscar);
            this.panelFiltros.Controls.Add(this.panelBusqueda);
            this.panelFiltros.Controls.Add(this.panelAnio);
            this.panelFiltros.Controls.Add(this.panelFechas);
            this.panelFiltros.Controls.Add(this.cbReporte);
            this.panelFiltros.Controls.Add(this.lblReporte);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(10, 10);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Size = new System.Drawing.Size(1280, 110);
            this.panelFiltros.TabIndex = 2;
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.Image = global::Almacen.Properties.Resources.file_14969617;
            this.btnExportarExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportarExcel.Location = new System.Drawing.Point(1095, 54);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(175, 36);
            this.btnExportarExcel.TabIndex = 7;
            this.btnExportarExcel.Text = "EXPORTAR EXCEL";
            this.btnExportarExcel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportarExcel.UseVisualStyleBackColor = true;
            this.btnExportarExcel.Click += new System.EventHandler(this.BtnExportarExcel_Click);
            // 
            // btnLimpiarFiltros
            // 
            this.btnLimpiarFiltros.Image = global::Almacen.Properties.Resources.funnel_603183;
            this.btnLimpiarFiltros.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLimpiarFiltros.Location = new System.Drawing.Point(1095, 8);
            this.btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            this.btnLimpiarFiltros.Size = new System.Drawing.Size(100, 36);
            this.btnLimpiarFiltros.TabIndex = 6;
            this.btnLimpiarFiltros.Text = "LIMPIAR";
            this.btnLimpiarFiltros.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLimpiarFiltros.UseVisualStyleBackColor = true;
            this.btnLimpiarFiltros.Click += new System.EventHandler(this.BtnLimpiarFiltros_Click);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Image = global::Almacen.Properties.Resources.eye_15487838;
            this.btnBuscar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBuscar.Location = new System.Drawing.Point(985, 8);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(100, 36);
            this.btnBuscar.TabIndex = 5;
            this.btnBuscar.Text = "BUSCAR";
            this.btnBuscar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.BtnBuscar_Click);
            // 
            // panelBusqueda
            // 
            this.panelBusqueda.Controls.Add(this.txtBuscarGrid);
            this.panelBusqueda.Controls.Add(this.cbColumnaFiltro);
            this.panelBusqueda.Controls.Add(this.lblBuscar);
            this.panelBusqueda.Location = new System.Drawing.Point(10, 55);
            this.panelBusqueda.Name = "panelBusqueda";
            this.panelBusqueda.Size = new System.Drawing.Size(750, 35);
            this.panelBusqueda.TabIndex = 4;
            // 
            // txtBuscarGrid
            // 
            // 
            // 
            // 
            this.txtBuscarGrid.CustomButton.Image = null;
            this.txtBuscarGrid.CustomButton.Location = new System.Drawing.Point(438, 1);
            this.txtBuscarGrid.CustomButton.Name = "";
            this.txtBuscarGrid.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtBuscarGrid.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtBuscarGrid.CustomButton.TabIndex = 1;
            this.txtBuscarGrid.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtBuscarGrid.CustomButton.UseSelectable = true;
            this.txtBuscarGrid.CustomButton.Visible = false;
            this.txtBuscarGrid.Lines = new string[0];
            this.txtBuscarGrid.Location = new System.Drawing.Point(280, 7);
            this.txtBuscarGrid.MaxLength = 32767;
            this.txtBuscarGrid.Name = "txtBuscarGrid";
            this.txtBuscarGrid.PasswordChar = '\0';
            this.txtBuscarGrid.PromptText = "🔍 Buscar...";
            this.txtBuscarGrid.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBuscarGrid.SelectedText = "";
            this.txtBuscarGrid.SelectionLength = 0;
            this.txtBuscarGrid.SelectionStart = 0;
            this.txtBuscarGrid.ShortcutsEnabled = true;
            this.txtBuscarGrid.Size = new System.Drawing.Size(460, 23);
            this.txtBuscarGrid.TabIndex = 2;
            this.txtBuscarGrid.UseSelectable = true;
            this.txtBuscarGrid.WaterMark = "🔍 Buscar...";
            this.txtBuscarGrid.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtBuscarGrid.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtBuscarGrid.TextChanged += new System.EventHandler(this.TxtBuscarGrid_TextChanged);
            // 
            // cbColumnaFiltro
            // 
            this.cbColumnaFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbColumnaFiltro.FormattingEnabled = true;
            this.cbColumnaFiltro.Location = new System.Drawing.Point(65, 7);
            this.cbColumnaFiltro.Name = "cbColumnaFiltro";
            this.cbColumnaFiltro.Size = new System.Drawing.Size(200, 21);
            this.cbColumnaFiltro.TabIndex = 1;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblBuscar.Location = new System.Drawing.Point(0, 8);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(58, 19);
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Text = "Buscar:";
            this.lblBuscar.UseCustomBackColor = true;
            // 
            // panelAnio
            // 
            this.panelAnio.Controls.Add(this.cbAnio);
            this.panelAnio.Controls.Add(this.lblAnio);
            this.panelAnio.Location = new System.Drawing.Point(800, 8);
            this.panelAnio.Name = "panelAnio";
            this.panelAnio.Size = new System.Drawing.Size(160, 32);
            this.panelAnio.TabIndex = 3;
            // 
            // cbAnio
            // 
            this.cbAnio.FormattingEnabled = true;
            this.cbAnio.ItemHeight = 23;
            this.cbAnio.Location = new System.Drawing.Point(45, 2);
            this.cbAnio.Name = "cbAnio";
            this.cbAnio.Size = new System.Drawing.Size(110, 29);
            this.cbAnio.TabIndex = 1;
            this.cbAnio.UseSelectable = true;
            // 
            // lblAnio
            // 
            this.lblAnio.AutoSize = true;
            this.lblAnio.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAnio.Location = new System.Drawing.Point(0, 6);
            this.lblAnio.Name = "lblAnio";
            this.lblAnio.Size = new System.Drawing.Size(40, 19);
            this.lblAnio.TabIndex = 0;
            this.lblAnio.Text = "Año:";
            this.lblAnio.UseCustomBackColor = true;
            // 
            // panelFechas
            // 
            this.panelFechas.Controls.Add(this.dtpFechaHasta);
            this.panelFechas.Controls.Add(this.lblHasta);
            this.panelFechas.Controls.Add(this.dtpFechaDesde);
            this.panelFechas.Controls.Add(this.lblDesde);
            this.panelFechas.Location = new System.Drawing.Point(480, 8);
            this.panelFechas.Name = "panelFechas";
            this.panelFechas.Size = new System.Drawing.Size(310, 32);
            this.panelFechas.TabIndex = 2;
            // 
            // dtpFechaHasta
            // 
            this.dtpFechaHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaHasta.Location = new System.Drawing.Point(205, 5);
            this.dtpFechaHasta.Name = "dtpFechaHasta";
            this.dtpFechaHasta.Size = new System.Drawing.Size(80, 20);
            this.dtpFechaHasta.TabIndex = 3;
            // 
            // lblHasta
            // 
            this.lblHasta.AutoSize = true;
            this.lblHasta.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblHasta.Location = new System.Drawing.Point(150, 6);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(51, 19);
            this.lblHasta.TabIndex = 2;
            this.lblHasta.Text = "Hasta:";
            this.lblHasta.UseCustomBackColor = true;
            // 
            // dtpFechaDesde
            // 
            this.dtpFechaDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaDesde.Location = new System.Drawing.Point(60, 5);
            this.dtpFechaDesde.Name = "dtpFechaDesde";
            this.dtpFechaDesde.Size = new System.Drawing.Size(80, 20);
            this.dtpFechaDesde.TabIndex = 1;
            // 
            // lblDesde
            // 
            this.lblDesde.AutoSize = true;
            this.lblDesde.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblDesde.Location = new System.Drawing.Point(0, 6);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(54, 19);
            this.lblDesde.TabIndex = 0;
            this.lblDesde.Text = "Desde:";
            this.lblDesde.UseCustomBackColor = true;
            // 
            // cbReporte
            // 
            this.cbReporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbReporte.FormattingEnabled = true;
            this.cbReporte.Location = new System.Drawing.Point(85, 14);
            this.cbReporte.Name = "cbReporte";
            this.cbReporte.Size = new System.Drawing.Size(380, 21);
            this.cbReporte.TabIndex = 1;
            this.cbReporte.SelectedIndexChanged += new System.EventHandler(this.CbReporte_SelectedIndexChanged);
            // 
            // lblReporte
            // 
            this.lblReporte.AutoSize = true;
            this.lblReporte.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblReporte.Location = new System.Drawing.Point(10, 15);
            this.lblReporte.Name = "lblReporte";
            this.lblReporte.Size = new System.Drawing.Size(67, 19);
            this.lblReporte.TabIndex = 0;
            this.lblReporte.Text = "Reporte:";
            this.lblReporte.UseCustomBackColor = true;
            // 
            // panelBotones
            // 
            this.panelBotones.Controls.Add(this.lblTotal);
            this.panelBotones.Controls.Add(this.btnCerrar);
            this.panelBotones.Controls.Add(this.btnRefrescar);
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotones.Location = new System.Drawing.Point(10, 715);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.Size = new System.Drawing.Size(1280, 50);
            this.panelBotones.TabIndex = 4;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTotal.Location = new System.Drawing.Point(10, 15);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(121, 19);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Total: 0 registros";
            this.lblTotal.UseCustomBackColor = true;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.Image = global::Almacen.Properties.Resources.letter_x_16083454;
            this.btnCerrar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCerrar.Location = new System.Drawing.Point(1150, 5);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(120, 40);
            this.btnCerrar.TabIndex = 2;
            this.btnCerrar.Text = "CERRAR";
            this.btnCerrar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.BtnCerrar_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefrescar.Image = global::Almacen.Properties.Resources.arrow_9497027;
            this.btnRefrescar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRefrescar.Location = new System.Drawing.Point(1020, 5);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(120, 40);
            this.btnRefrescar.TabIndex = 1;
            this.btnRefrescar.Text = "REFRESCAR";
            this.btnRefrescar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.BtnRefrescar_Click);
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.FontSize = MetroFramework.MetroLabelSize.Small;
            this.lblDescripcion.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lblDescripcion.ForeColor = System.Drawing.Color.Gray;
            this.lblDescripcion.Location = new System.Drawing.Point(15, 40);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(201, 15);
            this.lblDescripcion.TabIndex = 1;
            this.lblDescripcion.Text = "Seleccione un reporte para visualizar.";
            this.lblDescripcion.UseCustomBackColor = true;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(15, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(222, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "📊 Reportes del Sistema";
            this.lblTitulo.UseCustomBackColor = true;
            // 
            // ReportesNivelForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1340, 860);
            this.Controls.Add(this.panelPrincipal);
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.Name = "ReportesNivelForm";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "📊 Reportes del Sistema";
            this.Load += new System.EventHandler(this.ReportesNivelForm_Load);
            this.panelPrincipal.ResumeLayout(false);
            this.panelPrincipal.PerformLayout();
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridReporte)).EndInit();
            this.panelResumenReporte.ResumeLayout(false);
            this.panelResumenReporte.PerformLayout();
            this.panelSemaforoRpt.ResumeLayout(false);
            this.panelSemaforoRpt.PerformLayout();
            this.panelTamaniosRpt.ResumeLayout(false);
            this.panelTamaniosRpt.PerformLayout();
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            this.panelBusqueda.ResumeLayout(false);
            this.panelBusqueda.PerformLayout();
            this.panelAnio.ResumeLayout(false);
            this.panelAnio.PerformLayout();
            this.panelFechas.ResumeLayout(false);
            this.panelFechas.PerformLayout();
            this.panelBotones.ResumeLayout(false);
            this.panelBotones.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelPrincipal;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.Panel panelBotones;
        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblDescripcion;
        private MetroFramework.Controls.MetroLabel lblReporte;
        private System.Windows.Forms.ComboBox cbReporte;
        private System.Windows.Forms.Panel panelFechas;
        private MetroFramework.Controls.MetroLabel lblDesde;
        private System.Windows.Forms.DateTimePicker dtpFechaDesde;
        private MetroFramework.Controls.MetroLabel lblHasta;
        private System.Windows.Forms.DateTimePicker dtpFechaHasta;
        private System.Windows.Forms.Panel panelAnio;
        private MetroFramework.Controls.MetroLabel lblAnio;
        private MetroFramework.Controls.MetroComboBox cbAnio;
        private System.Windows.Forms.Panel panelBusqueda;
        private MetroFramework.Controls.MetroLabel lblBuscar;
        private System.Windows.Forms.ComboBox cbColumnaFiltro;
        private MetroFramework.Controls.MetroTextBox txtBuscarGrid;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiarFiltros;
        private System.Windows.Forms.Button btnExportarExcel;
        private MetroFramework.Controls.MetroGrid gridReporte;
        private System.Windows.Forms.Panel panelResumenReporte;
        private MetroFramework.Controls.MetroLabel lblTituloResumenRpt;
        private System.Windows.Forms.Panel panelSemaforoRpt;
        private MetroFramework.Controls.MetroLabel lblSemaforoPendienteRpt;
        private MetroFramework.Controls.MetroLabel lblSemaforoRojoRpt;
        private MetroFramework.Controls.MetroLabel lblSemaforoVerdeRpt;
        private MetroFramework.Controls.MetroLabel lblSemaforoSinAnalisisRpt;
        private MetroFramework.Controls.MetroLabel lblSemaforoAmarilloRpt;
        private MetroFramework.Controls.MetroLabel lblValorPendienteRpt;
        private MetroFramework.Controls.MetroLabel lblValorRojoRpt;
        private MetroFramework.Controls.MetroLabel lblValorVerdeRpt;
        private MetroFramework.Controls.MetroLabel lblValorSinAnalisisRpt;
        private MetroFramework.Controls.MetroLabel lblValorAmarilloRpt;
        private System.Windows.Forms.Panel panelTamaniosRpt;
        private MetroFramework.Controls.MetroLabel lblTamanioGrandeRpt;
        private MetroFramework.Controls.MetroLabel lblTamanioMixtaRpt;
        private MetroFramework.Controls.MetroLabel lblTamanioChicaRpt;
        private MetroFramework.Controls.MetroLabel lblTamanioCanicaRpt;
        private MetroFramework.Controls.MetroLabel lblValorGrandeRpt;
        private MetroFramework.Controls.MetroLabel lblValorMixtaRpt;
        private MetroFramework.Controls.MetroLabel lblValorChicaRpt;
        private MetroFramework.Controls.MetroLabel lblValorCanicaRpt;
        private MetroFramework.Controls.MetroLabel lblMermaRpt;
        private MetroFramework.Controls.MetroLabel lblValorMermaRpt;
        private MetroFramework.Controls.MetroLabel lblTotalRpt;
        private MetroFramework.Controls.MetroLabel lblValorTotalRpt;
        private MetroFramework.Controls.MetroLabel lblTotal;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnCerrar;
    }
}