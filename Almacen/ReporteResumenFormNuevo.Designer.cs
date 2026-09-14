namespace Almacen
{
    partial class ReporteResumenFormNuevo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelPrincipal = new System.Windows.Forms.Panel();
            this.panelResumen = new System.Windows.Forms.Panel();
            this.lblTituloResumen = new MetroFramework.Controls.MetroLabel();
            this.panelSemaforo = new System.Windows.Forms.Panel();
            this.lblSemaforoPendiente = new MetroFramework.Controls.MetroLabel();
            this.lblSemaforoRojo = new MetroFramework.Controls.MetroLabel();
            this.lblSemaforoVerde = new MetroFramework.Controls.MetroLabel();
            this.lblSemaforoSinAnalisis = new MetroFramework.Controls.MetroLabel();
            this.lblSemaforoAmarillo = new MetroFramework.Controls.MetroLabel();
            this.lblValorPendiente = new MetroFramework.Controls.MetroLabel();
            this.lblValorRojo = new MetroFramework.Controls.MetroLabel();
            this.lblValorVerde = new MetroFramework.Controls.MetroLabel();
            this.lblValorSinAnalisis = new MetroFramework.Controls.MetroLabel();
            this.lblValorAmarillo = new MetroFramework.Controls.MetroLabel();
            this.panelTamanios = new System.Windows.Forms.Panel();
            this.lblTamanioGrande = new MetroFramework.Controls.MetroLabel();
            this.lblTamanioMixta = new MetroFramework.Controls.MetroLabel();
            this.lblTamanioChica = new MetroFramework.Controls.MetroLabel();
            this.lblTamanioCanica = new MetroFramework.Controls.MetroLabel();
            this.lblValorGrande = new MetroFramework.Controls.MetroLabel();
            this.lblValorMixta = new MetroFramework.Controls.MetroLabel();
            this.lblValorChica = new MetroFramework.Controls.MetroLabel();
            this.lblValorCanica = new MetroFramework.Controls.MetroLabel();
            this.lblMerma = new MetroFramework.Controls.MetroLabel();
            this.lblValorMerma = new MetroFramework.Controls.MetroLabel();
            this.lblTotal = new MetroFramework.Controls.MetroLabel();
            this.lblValorTotal = new MetroFramework.Controls.MetroLabel();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.gridDetalle = new MetroFramework.Controls.MetroGrid();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.cbb_temporadas = new MetroFramework.Controls.MetroComboBox();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnExportarExcel_E_S = new System.Windows.Forms.Button();
            this.btnExportarExcel_RESUMEN = new System.Windows.Forms.Button();
            this.panelPrincipal.SuspendLayout();
            this.panelResumen.SuspendLayout();
            this.panelSemaforo.SuspendLayout();
            this.panelTamanios.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).BeginInit();
            this.panelBotones.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelPrincipal
            // 
            this.panelPrincipal.Controls.Add(this.panelResumen);
            this.panelPrincipal.Controls.Add(this.panelGrid);
            this.panelPrincipal.Controls.Add(this.panelBotones);
            this.panelPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPrincipal.Location = new System.Drawing.Point(20, 60);
            this.panelPrincipal.Name = "panelPrincipal";
            this.panelPrincipal.Padding = new System.Windows.Forms.Padding(10);
            this.panelPrincipal.Size = new System.Drawing.Size(1160, 685);
            this.panelPrincipal.TabIndex = 0;
            // 
            // panelResumen
            // 
            this.panelResumen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelResumen.Controls.Add(this.lblTituloResumen);
            this.panelResumen.Controls.Add(this.panelSemaforo);
            this.panelResumen.Controls.Add(this.panelTamanios);
            this.panelResumen.Controls.Add(this.lblMerma);
            this.panelResumen.Controls.Add(this.lblValorMerma);
            this.panelResumen.Controls.Add(this.lblTotal);
            this.panelResumen.Controls.Add(this.lblValorTotal);
            this.panelResumen.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelResumen.Location = new System.Drawing.Point(10, 10);
            this.panelResumen.Name = "panelResumen";
            this.panelResumen.Size = new System.Drawing.Size(1140, 150);
            this.panelResumen.TabIndex = 0;
            // 
            // lblTituloResumen
            // 
            this.lblTituloResumen.AutoSize = true;
            this.lblTituloResumen.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTituloResumen.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTituloResumen.Location = new System.Drawing.Point(15, 10);
            this.lblTituloResumen.Name = "lblTituloResumen";
            this.lblTituloResumen.Size = new System.Drawing.Size(380, 25);
            this.lblTituloResumen.TabIndex = 0;
            this.lblTituloResumen.Text = "📊 INVENTARIO DE CAJONES INDUSTRIAL";
            this.lblTituloResumen.UseCustomBackColor = true;
            // 
            // panelSemaforo
            // 
            this.panelSemaforo.Controls.Add(this.lblSemaforoPendiente);
            this.panelSemaforo.Controls.Add(this.lblSemaforoRojo);
            this.panelSemaforo.Controls.Add(this.lblSemaforoVerde);
            this.panelSemaforo.Controls.Add(this.lblSemaforoSinAnalisis);
            this.panelSemaforo.Controls.Add(this.lblSemaforoAmarillo);
            this.panelSemaforo.Controls.Add(this.lblValorPendiente);
            this.panelSemaforo.Controls.Add(this.lblValorRojo);
            this.panelSemaforo.Controls.Add(this.lblValorVerde);
            this.panelSemaforo.Controls.Add(this.lblValorSinAnalisis);
            this.panelSemaforo.Controls.Add(this.lblValorAmarillo);
            this.panelSemaforo.Location = new System.Drawing.Point(15, 45);
            this.panelSemaforo.Name = "panelSemaforo";
            this.panelSemaforo.Size = new System.Drawing.Size(550, 90);
            this.panelSemaforo.TabIndex = 1;
            // 
            // lblSemaforoPendiente
            // 
            this.lblSemaforoPendiente.AutoSize = true;
            this.lblSemaforoPendiente.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblSemaforoPendiente.Location = new System.Drawing.Point(3, 10);
            this.lblSemaforoPendiente.Name = "lblSemaforoPendiente";
            this.lblSemaforoPendiente.Size = new System.Drawing.Size(83, 19);
            this.lblSemaforoPendiente.TabIndex = 0;
            this.lblSemaforoPendiente.Text = "PENDIENTE";
            this.lblSemaforoPendiente.UseCustomBackColor = true;
            // 
            // lblSemaforoRojo
            // 
            this.lblSemaforoRojo.AutoSize = true;
            this.lblSemaforoRojo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblSemaforoRojo.ForeColor = System.Drawing.Color.Red;
            this.lblSemaforoRojo.Location = new System.Drawing.Point(3, 40);
            this.lblSemaforoRojo.Name = "lblSemaforoRojo";
            this.lblSemaforoRojo.Size = new System.Drawing.Size(46, 19);
            this.lblSemaforoRojo.TabIndex = 1;
            this.lblSemaforoRojo.Text = "ROJO";
            this.lblSemaforoRojo.UseCustomBackColor = true;
            // 
            // lblSemaforoVerde
            // 
            this.lblSemaforoVerde.AutoSize = true;
            this.lblSemaforoVerde.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblSemaforoVerde.ForeColor = System.Drawing.Color.Green;
            this.lblSemaforoVerde.Location = new System.Drawing.Point(150, 10);
            this.lblSemaforoVerde.Name = "lblSemaforoVerde";
            this.lblSemaforoVerde.Size = new System.Drawing.Size(51, 19);
            this.lblSemaforoVerde.TabIndex = 2;
            this.lblSemaforoVerde.Text = "VERDE";
            this.lblSemaforoVerde.UseCustomBackColor = true;
            // 
            // lblSemaforoSinAnalisis
            // 
            this.lblSemaforoSinAnalisis.AutoSize = true;
            this.lblSemaforoSinAnalisis.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblSemaforoSinAnalisis.ForeColor = System.Drawing.Color.Gray;
            this.lblSemaforoSinAnalisis.Location = new System.Drawing.Point(290, 10);
            this.lblSemaforoSinAnalisis.Name = "lblSemaforoSinAnalisis";
            this.lblSemaforoSinAnalisis.Size = new System.Drawing.Size(98, 19);
            this.lblSemaforoSinAnalisis.TabIndex = 3;
            this.lblSemaforoSinAnalisis.Text = "SIN ANÁLISIS";
            this.lblSemaforoSinAnalisis.UseCustomBackColor = true;
            // 
            // lblSemaforoAmarillo
            // 
            this.lblSemaforoAmarillo.AutoSize = true;
            this.lblSemaforoAmarillo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblSemaforoAmarillo.ForeColor = System.Drawing.Color.Goldenrod;
            this.lblSemaforoAmarillo.Location = new System.Drawing.Point(150, 40);
            this.lblSemaforoAmarillo.Name = "lblSemaforoAmarillo";
            this.lblSemaforoAmarillo.Size = new System.Drawing.Size(80, 19);
            this.lblSemaforoAmarillo.TabIndex = 4;
            this.lblSemaforoAmarillo.Text = "AMARILLO";
            this.lblSemaforoAmarillo.UseCustomBackColor = true;
            // 
            // lblValorPendiente
            // 
            this.lblValorPendiente.AutoSize = true;
            this.lblValorPendiente.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorPendiente.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorPendiente.Location = new System.Drawing.Point(92, 8);
            this.lblValorPendiente.Name = "lblValorPendiente";
            this.lblValorPendiente.Size = new System.Drawing.Size(22, 25);
            this.lblValorPendiente.TabIndex = 5;
            this.lblValorPendiente.Text = "0";
            this.lblValorPendiente.UseCustomBackColor = true;
            // 
            // lblValorRojo
            // 
            this.lblValorRojo.AutoSize = true;
            this.lblValorRojo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorRojo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorRojo.ForeColor = System.Drawing.Color.Red;
            this.lblValorRojo.Location = new System.Drawing.Point(92, 38);
            this.lblValorRojo.Name = "lblValorRojo";
            this.lblValorRojo.Size = new System.Drawing.Size(22, 25);
            this.lblValorRojo.TabIndex = 6;
            this.lblValorRojo.Text = "0";
            this.lblValorRojo.UseCustomBackColor = true;
            // 
            // lblValorVerde
            // 
            this.lblValorVerde.AutoSize = true;
            this.lblValorVerde.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorVerde.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorVerde.ForeColor = System.Drawing.Color.Green;
            this.lblValorVerde.Location = new System.Drawing.Point(236, 8);
            this.lblValorVerde.Name = "lblValorVerde";
            this.lblValorVerde.Size = new System.Drawing.Size(22, 25);
            this.lblValorVerde.TabIndex = 7;
            this.lblValorVerde.Text = "0";
            this.lblValorVerde.UseCustomBackColor = true;
            // 
            // lblValorSinAnalisis
            // 
            this.lblValorSinAnalisis.AutoSize = true;
            this.lblValorSinAnalisis.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorSinAnalisis.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorSinAnalisis.ForeColor = System.Drawing.Color.Gray;
            this.lblValorSinAnalisis.Location = new System.Drawing.Point(400, 8);
            this.lblValorSinAnalisis.Name = "lblValorSinAnalisis";
            this.lblValorSinAnalisis.Size = new System.Drawing.Size(22, 25);
            this.lblValorSinAnalisis.TabIndex = 8;
            this.lblValorSinAnalisis.Text = "0";
            this.lblValorSinAnalisis.UseCustomBackColor = true;
            // 
            // lblValorAmarillo
            // 
            this.lblValorAmarillo.AutoSize = true;
            this.lblValorAmarillo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorAmarillo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorAmarillo.ForeColor = System.Drawing.Color.Goldenrod;
            this.lblValorAmarillo.Location = new System.Drawing.Point(236, 38);
            this.lblValorAmarillo.Name = "lblValorAmarillo";
            this.lblValorAmarillo.Size = new System.Drawing.Size(22, 25);
            this.lblValorAmarillo.TabIndex = 9;
            this.lblValorAmarillo.Text = "0";
            this.lblValorAmarillo.UseCustomBackColor = true;
            // 
            // panelTamanios
            // 
            this.panelTamanios.Controls.Add(this.lblTamanioGrande);
            this.panelTamanios.Controls.Add(this.lblTamanioMixta);
            this.panelTamanios.Controls.Add(this.lblTamanioChica);
            this.panelTamanios.Controls.Add(this.lblTamanioCanica);
            this.panelTamanios.Controls.Add(this.lblValorGrande);
            this.panelTamanios.Controls.Add(this.lblValorMixta);
            this.panelTamanios.Controls.Add(this.lblValorChica);
            this.panelTamanios.Controls.Add(this.lblValorCanica);
            this.panelTamanios.Location = new System.Drawing.Point(570, 45);
            this.panelTamanios.Name = "panelTamanios";
            this.panelTamanios.Size = new System.Drawing.Size(260, 90);
            this.panelTamanios.TabIndex = 2;
            // 
            // lblTamanioGrande
            // 
            this.lblTamanioGrande.AutoSize = true;
            this.lblTamanioGrande.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTamanioGrande.Location = new System.Drawing.Point(3, 10);
            this.lblTamanioGrande.Name = "lblTamanioGrande";
            this.lblTamanioGrande.Size = new System.Drawing.Size(66, 19);
            this.lblTamanioGrande.TabIndex = 0;
            this.lblTamanioGrande.Text = "GRANDE";
            this.lblTamanioGrande.UseCustomBackColor = true;
            // 
            // lblTamanioMixta
            // 
            this.lblTamanioMixta.AutoSize = true;
            this.lblTamanioMixta.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTamanioMixta.Location = new System.Drawing.Point(3, 40);
            this.lblTamanioMixta.Name = "lblTamanioMixta";
            this.lblTamanioMixta.Size = new System.Drawing.Size(52, 19);
            this.lblTamanioMixta.TabIndex = 1;
            this.lblTamanioMixta.Text = "MIXTA";
            this.lblTamanioMixta.UseCustomBackColor = true;
            // 
            // lblTamanioChica
            // 
            this.lblTamanioChica.AutoSize = true;
            this.lblTamanioChica.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTamanioChica.Location = new System.Drawing.Point(130, 10);
            this.lblTamanioChica.Name = "lblTamanioChica";
            this.lblTamanioChica.Size = new System.Drawing.Size(52, 19);
            this.lblTamanioChica.TabIndex = 2;
            this.lblTamanioChica.Text = "CHICA";
            this.lblTamanioChica.UseCustomBackColor = true;
            // 
            // lblTamanioCanica
            // 
            this.lblTamanioCanica.AutoSize = true;
            this.lblTamanioCanica.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTamanioCanica.Location = new System.Drawing.Point(130, 40);
            this.lblTamanioCanica.Name = "lblTamanioCanica";
            this.lblTamanioCanica.Size = new System.Drawing.Size(62, 19);
            this.lblTamanioCanica.TabIndex = 3;
            this.lblTamanioCanica.Text = "CANICA";
            this.lblTamanioCanica.UseCustomBackColor = true;
            // 
            // lblValorGrande
            // 
            this.lblValorGrande.AutoSize = true;
            this.lblValorGrande.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorGrande.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorGrande.Location = new System.Drawing.Point(75, 8);
            this.lblValorGrande.Name = "lblValorGrande";
            this.lblValorGrande.Size = new System.Drawing.Size(22, 25);
            this.lblValorGrande.TabIndex = 4;
            this.lblValorGrande.Text = "0";
            this.lblValorGrande.UseCustomBackColor = true;
            // 
            // lblValorMixta
            // 
            this.lblValorMixta.AutoSize = true;
            this.lblValorMixta.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorMixta.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorMixta.Location = new System.Drawing.Point(75, 38);
            this.lblValorMixta.Name = "lblValorMixta";
            this.lblValorMixta.Size = new System.Drawing.Size(22, 25);
            this.lblValorMixta.TabIndex = 5;
            this.lblValorMixta.Text = "0";
            this.lblValorMixta.UseCustomBackColor = true;
            // 
            // lblValorChica
            // 
            this.lblValorChica.AutoSize = true;
            this.lblValorChica.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorChica.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorChica.Location = new System.Drawing.Point(198, 8);
            this.lblValorChica.Name = "lblValorChica";
            this.lblValorChica.Size = new System.Drawing.Size(22, 25);
            this.lblValorChica.TabIndex = 6;
            this.lblValorChica.Text = "0";
            this.lblValorChica.UseCustomBackColor = true;
            // 
            // lblValorCanica
            // 
            this.lblValorCanica.AutoSize = true;
            this.lblValorCanica.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorCanica.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorCanica.Location = new System.Drawing.Point(198, 38);
            this.lblValorCanica.Name = "lblValorCanica";
            this.lblValorCanica.Size = new System.Drawing.Size(22, 25);
            this.lblValorCanica.TabIndex = 7;
            this.lblValorCanica.Text = "0";
            this.lblValorCanica.UseCustomBackColor = true;
            // 
            // lblMerma
            // 
            this.lblMerma.AutoSize = true;
            this.lblMerma.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblMerma.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblMerma.ForeColor = System.Drawing.Color.DarkRed;
            this.lblMerma.Location = new System.Drawing.Point(845, 50);
            this.lblMerma.Name = "lblMerma";
            this.lblMerma.Size = new System.Drawing.Size(81, 25);
            this.lblMerma.TabIndex = 3;
            this.lblMerma.Text = "MERMA";
            this.lblMerma.UseCustomBackColor = true;
            // 
            // lblValorMerma
            // 
            this.lblValorMerma.AutoSize = true;
            this.lblValorMerma.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorMerma.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorMerma.ForeColor = System.Drawing.Color.DarkRed;
            this.lblValorMerma.Location = new System.Drawing.Point(845, 80);
            this.lblValorMerma.Name = "lblValorMerma";
            this.lblValorMerma.Size = new System.Drawing.Size(22, 25);
            this.lblValorMerma.TabIndex = 4;
            this.lblValorMerma.Text = "0";
            this.lblValorMerma.UseCustomBackColor = true;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTotal.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTotal.Location = new System.Drawing.Point(985, 50);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(67, 25);
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "TOTAL";
            this.lblTotal.UseCustomBackColor = true;
            // 
            // lblValorTotal
            // 
            this.lblValorTotal.AutoSize = true;
            this.lblValorTotal.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblValorTotal.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblValorTotal.Location = new System.Drawing.Point(985, 80);
            this.lblValorTotal.Name = "lblValorTotal";
            this.lblValorTotal.Size = new System.Drawing.Size(22, 25);
            this.lblValorTotal.TabIndex = 6;
            this.lblValorTotal.Text = "0";
            this.lblValorTotal.UseCustomBackColor = true;
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.gridDetalle);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(10, 10);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.panelGrid.Size = new System.Drawing.Size(1140, 610);
            this.panelGrid.TabIndex = 1;
            // 
            // gridDetalle
            // 
            this.gridDetalle.AllowUserToAddRows = false;
            this.gridDetalle.AllowUserToDeleteRows = false;
            this.gridDetalle.AllowUserToResizeRows = false;
            this.gridDetalle.BackgroundColor = System.Drawing.Color.White;
            this.gridDetalle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridDetalle.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridDetalle.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridDetalle.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridDetalle.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridDetalle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gridDetalle.EnableHeadersVisualStyles = false;
            this.gridDetalle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridDetalle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.gridDetalle.Location = new System.Drawing.Point(0, 156);
            this.gridDetalle.Name = "gridDetalle";
            this.gridDetalle.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridDetalle.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridDetalle.RowHeadersVisible = false;
            this.gridDetalle.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDetalle.Size = new System.Drawing.Size(1140, 449);
            this.gridDetalle.TabIndex = 0;
            // 
            // panelBotones
            // 
            this.panelBotones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelBotones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBotones.Controls.Add(this.btnExportarExcel_RESUMEN);
            this.panelBotones.Controls.Add(this.cbb_temporadas);
            this.panelBotones.Controls.Add(this.btnCerrar);
            this.panelBotones.Controls.Add(this.btnExportarExcel_E_S);
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotones.Location = new System.Drawing.Point(10, 620);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.Padding = new System.Windows.Forms.Padding(10);
            this.panelBotones.Size = new System.Drawing.Size(1140, 55);
            this.panelBotones.TabIndex = 2;
            // 
            // cbb_temporadas
            // 
            this.cbb_temporadas.FormattingEnabled = true;
            this.cbb_temporadas.ItemHeight = 23;
            this.cbb_temporadas.Location = new System.Drawing.Point(18, 11);
            this.cbb_temporadas.Name = "cbb_temporadas";
            this.cbb_temporadas.PromptText = "Seleccione Temporada";
            this.cbb_temporadas.Size = new System.Drawing.Size(182, 29);
            this.cbb_temporadas.TabIndex = 34;
            this.cbb_temporadas.UseSelectable = true;
            this.cbb_temporadas.SelectionChangeCommitted += new System.EventHandler(this.cbb_temporadas_SelectionChangeCommitted);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Image = global::Almacen.Properties.Resources.letter_x_16083454;
            this.btnCerrar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCerrar.Location = new System.Drawing.Point(1023, 10);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(102, 36);
            this.btnCerrar.TabIndex = 33;
            this.btnCerrar.Text = "CERRAR";
            this.btnCerrar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnExportarExcel_E_S
            // 
            this.btnExportarExcel_E_S.Image = global::Almacen.Properties.Resources.file_14969617;
            this.btnExportarExcel_E_S.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportarExcel_E_S.Location = new System.Drawing.Point(703, 10);
            this.btnExportarExcel_E_S.Name = "btnExportarExcel_E_S";
            this.btnExportarExcel_E_S.Size = new System.Drawing.Size(154, 36);
            this.btnExportarExcel_E_S.TabIndex = 32;
            this.btnExportarExcel_E_S.Text = "EXPORTAR EXCEL ENTRADAS/SALIDAS";
            this.btnExportarExcel_E_S.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportarExcel_E_S.UseVisualStyleBackColor = true;
            this.btnExportarExcel_E_S.Click += new System.EventHandler(this.btnExportarExcel_E_S_Click);
            // 
            // btnExportarExcel_RESUMEN
            // 
            this.btnExportarExcel_RESUMEN.Image = global::Almacen.Properties.Resources.file_14969617;
            this.btnExportarExcel_RESUMEN.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportarExcel_RESUMEN.Location = new System.Drawing.Point(863, 10);
            this.btnExportarExcel_RESUMEN.Name = "btnExportarExcel_RESUMEN";
            this.btnExportarExcel_RESUMEN.Size = new System.Drawing.Size(154, 36);
            this.btnExportarExcel_RESUMEN.TabIndex = 35;
            this.btnExportarExcel_RESUMEN.Text = "EXPORTAR EXCEL RESUMEN";
            this.btnExportarExcel_RESUMEN.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportarExcel_RESUMEN.UseVisualStyleBackColor = true;
            // 
            // ReporteResumenFormNuevo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 765);
            this.Controls.Add(this.panelPrincipal);
            this.Name = "ReporteResumenFormNuevo";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "📊 Reporte Resumen de Inventario Cajones Industrial";
            this.Load += new System.EventHandler(this.ReporteResumenFormNuevo_Load);
            this.panelPrincipal.ResumeLayout(false);
            this.panelResumen.ResumeLayout(false);
            this.panelResumen.PerformLayout();
            this.panelSemaforo.ResumeLayout(false);
            this.panelSemaforo.PerformLayout();
            this.panelTamanios.ResumeLayout(false);
            this.panelTamanios.PerformLayout();
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).EndInit();
            this.panelBotones.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        // ================================================================
        // 📌 DECLARACIÓN DE CONTROLES
        // ================================================================

        private System.Windows.Forms.Panel panelPrincipal;
        private System.Windows.Forms.Panel panelResumen;
        private MetroFramework.Controls.MetroLabel lblTituloResumen;
        private System.Windows.Forms.Panel panelSemaforo;
        private MetroFramework.Controls.MetroLabel lblSemaforoPendiente;
        private MetroFramework.Controls.MetroLabel lblSemaforoRojo;
        // ❌ ELIMINADO: private MetroFramework.Controls.MetroLabel lblSemaforoNaranja;
        // ✅ AGREGADO: private MetroFramework.Controls.MetroLabel lblSemaforoVerde;
        private MetroFramework.Controls.MetroLabel lblSemaforoVerde;
        // ✅ AGREGADO: private MetroFramework.Controls.MetroLabel lblSemaforoSinAnalisis;
        private MetroFramework.Controls.MetroLabel lblSemaforoSinAnalisis;
        private MetroFramework.Controls.MetroLabel lblSemaforoAmarillo;
        private MetroFramework.Controls.MetroLabel lblValorPendiente;
        private MetroFramework.Controls.MetroLabel lblValorRojo;
        // ❌ ELIMINADO: private MetroFramework.Controls.MetroLabel lblValorNaranja;
        // ✅ AGREGADO: private MetroFramework.Controls.MetroLabel lblValorVerde;
        private MetroFramework.Controls.MetroLabel lblValorVerde;
        // ✅ AGREGADO: private MetroFramework.Controls.MetroLabel lblValorSinAnalisis;
        private MetroFramework.Controls.MetroLabel lblValorSinAnalisis;
        private MetroFramework.Controls.MetroLabel lblValorAmarillo;
        private System.Windows.Forms.Panel panelTamanios;
        private MetroFramework.Controls.MetroLabel lblTamanioGrande;
        private MetroFramework.Controls.MetroLabel lblTamanioMixta;
        private MetroFramework.Controls.MetroLabel lblTamanioChica;
        private MetroFramework.Controls.MetroLabel lblTamanioCanica;
        private MetroFramework.Controls.MetroLabel lblValorGrande;
        private MetroFramework.Controls.MetroLabel lblValorMixta;
        private MetroFramework.Controls.MetroLabel lblValorChica;
        private MetroFramework.Controls.MetroLabel lblValorCanica;
        private MetroFramework.Controls.MetroLabel lblMerma;
        private MetroFramework.Controls.MetroLabel lblValorMerma;
        private MetroFramework.Controls.MetroLabel lblTotal;
        private MetroFramework.Controls.MetroLabel lblValorTotal;
        private System.Windows.Forms.Panel panelGrid;
        private MetroFramework.Controls.MetroGrid gridDetalle;
        private System.Windows.Forms.Panel panelBotones;
        private System.Windows.Forms.Button btnExportarExcel_E_S;
        private System.Windows.Forms.Button btnCerrar;
        private MetroFramework.Controls.MetroComboBox cbb_temporadas;
        private System.Windows.Forms.Button btnExportarExcel_RESUMEN;
    }
}