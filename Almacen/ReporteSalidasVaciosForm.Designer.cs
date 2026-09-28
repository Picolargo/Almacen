namespace Almacen
{
    partial class ReporteSalidasVaciosForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelFiltros = new MetroFramework.Controls.MetroPanel();
            this.lblTituloFiltros = new MetroFramework.Controls.MetroLabel();
            this.lblProductor = new MetroFramework.Controls.MetroLabel();
            this.cmbProductorFiltro = new MetroFramework.Controls.MetroComboBox();
            this.lblLogo = new MetroFramework.Controls.MetroLabel();
            this.cmbLogoFiltro = new MetroFramework.Controls.MetroComboBox();
            this.lblDesde = new MetroFramework.Controls.MetroLabel();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new MetroFramework.Controls.MetroLabel();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btnFiltrar = new MetroFramework.Controls.MetroButton();
            this.btnLimpiar = new MetroFramework.Controls.MetroButton();
            this.btnExportar = new MetroFramework.Controls.MetroButton();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.gridMovimientos = new MetroFramework.Controls.MetroGrid();
            this.panelTotales = new System.Windows.Forms.Panel();
            this.lblTotal = new MetroFramework.Controls.MetroLabel();
            this.lblTotalCajones = new MetroFramework.Controls.MetroLabel();
            this.panelFiltros.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMovimientos)).BeginInit();
            this.panelTotales.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelFiltros
            // 
            this.panelFiltros.Controls.Add(this.btnCerrar);
            this.panelFiltros.Controls.Add(this.btnExportar);
            this.panelFiltros.Controls.Add(this.btnLimpiar);
            this.panelFiltros.Controls.Add(this.btnFiltrar);
            this.panelFiltros.Controls.Add(this.dtpHasta);
            this.panelFiltros.Controls.Add(this.lblHasta);
            this.panelFiltros.Controls.Add(this.dtpDesde);
            this.panelFiltros.Controls.Add(this.lblDesde);
            this.panelFiltros.Controls.Add(this.cmbLogoFiltro);
            this.panelFiltros.Controls.Add(this.lblLogo);
            this.panelFiltros.Controls.Add(this.cmbProductorFiltro);
            this.panelFiltros.Controls.Add(this.lblProductor);
            this.panelFiltros.Controls.Add(this.lblTituloFiltros);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.HorizontalScrollbarBarColor = true;
            this.panelFiltros.HorizontalScrollbarHighlightOnWheel = false;
            this.panelFiltros.HorizontalScrollbarSize = 10;
            this.panelFiltros.Location = new System.Drawing.Point(20, 60);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Size = new System.Drawing.Size(1160, 110);
            this.panelFiltros.TabIndex = 0;
            this.panelFiltros.VerticalScrollbarBarColor = true;
            this.panelFiltros.VerticalScrollbarHighlightOnWheel = false;
            this.panelFiltros.VerticalScrollbarSize = 10;
            // 
            // lblTituloFiltros
            // 
            this.lblTituloFiltros.AutoSize = true;
            this.lblTituloFiltros.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTituloFiltros.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTituloFiltros.Location = new System.Drawing.Point(10, 10);
            this.lblTituloFiltros.Name = "lblTituloFiltros";
            this.lblTituloFiltros.Size = new System.Drawing.Size(91, 25);
            this.lblTituloFiltros.TabIndex = 0;
            this.lblTituloFiltros.Text = "🔍 Filtros";
            // 
            // lblProductor
            // 
            this.lblProductor.AutoSize = true;
            this.lblProductor.Location = new System.Drawing.Point(10, 50);
            this.lblProductor.Name = "lblProductor";
            this.lblProductor.Size = new System.Drawing.Size(69, 19);
            this.lblProductor.TabIndex = 1;
            this.lblProductor.Text = "Productor:";
            // 
            // cmbProductorFiltro
            // 
            this.cmbProductorFiltro.FormattingEnabled = true;
            this.cmbProductorFiltro.ItemHeight = 23;
            this.cmbProductorFiltro.Location = new System.Drawing.Point(10, 72);
            this.cmbProductorFiltro.Name = "cmbProductorFiltro";
            this.cmbProductorFiltro.Size = new System.Drawing.Size(260, 29);
            this.cmbProductorFiltro.TabIndex = 2;
            this.cmbProductorFiltro.UseSelectable = true;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(290, 50);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(42, 19);
            this.lblLogo.TabIndex = 3;
            this.lblLogo.Text = "Logo:";
            // 
            // cmbLogoFiltro
            // 
            this.cmbLogoFiltro.FormattingEnabled = true;
            this.cmbLogoFiltro.ItemHeight = 23;
            this.cmbLogoFiltro.Location = new System.Drawing.Point(290, 72);
            this.cmbLogoFiltro.Name = "cmbLogoFiltro";
            this.cmbLogoFiltro.Size = new System.Drawing.Size(200, 29);
            this.cmbLogoFiltro.TabIndex = 4;
            this.cmbLogoFiltro.UseSelectable = true;
            // 
            // lblDesde
            // 
            this.lblDesde.AutoSize = true;
            this.lblDesde.Location = new System.Drawing.Point(510, 50);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(46, 19);
            this.lblDesde.TabIndex = 5;
            this.lblDesde.Text = "Desde:";
            // 
            // dtpDesde
            // 
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(510, 75);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(130, 20);
            this.dtpDesde.TabIndex = 6;
            // 
            // lblHasta
            // 
            this.lblHasta.AutoSize = true;
            this.lblHasta.Location = new System.Drawing.Point(650, 50);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(44, 19);
            this.lblHasta.TabIndex = 7;
            this.lblHasta.Text = "Hasta:";
            // 
            // dtpHasta
            // 
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(650, 75);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(130, 20);
            this.dtpHasta.TabIndex = 8;
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.Location = new System.Drawing.Point(800, 70);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(110, 30);
            this.btnFiltrar.TabIndex = 9;
            this.btnFiltrar.Text = "🔍 Filtrar";
            this.btnFiltrar.UseSelectable = true;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(920, 70);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(110, 30);
            this.btnLimpiar.TabIndex = 10;
            this.btnLimpiar.Text = "🧹 Limpiar";
            this.btnLimpiar.UseSelectable = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.Location = new System.Drawing.Point(1040, 70);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(110, 30);
            this.btnExportar.TabIndex = 11;
            this.btnExportar.Text = "📊 Exportar";
            this.btnExportar.UseSelectable = true;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Image = global::Almacen.Properties.Resources.letter_x_16083454;
            this.btnCerrar.Location = new System.Drawing.Point(1110, 10);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(40, 40);
            this.btnCerrar.TabIndex = 12;
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.gridMovimientos);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(20, 170);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(10);
            this.panelGrid.Size = new System.Drawing.Size(1160, 470);
            this.panelGrid.TabIndex = 1;
            // 
            // gridMovimientos
            // 
            this.gridMovimientos.AllowUserToAddRows = false;
            this.gridMovimientos.AllowUserToDeleteRows = false;
            this.gridMovimientos.AllowUserToResizeRows = false;
            this.gridMovimientos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridMovimientos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridMovimientos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridMovimientos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMovimientos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridMovimientos.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridMovimientos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMovimientos.EnableHeadersVisualStyles = false;
            this.gridMovimientos.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridMovimientos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridMovimientos.Location = new System.Drawing.Point(10, 10);
            this.gridMovimientos.Name = "gridMovimientos";
            this.gridMovimientos.ReadOnly = true;
            this.gridMovimientos.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMovimientos.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridMovimientos.RowHeadersVisible = false;
            this.gridMovimientos.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridMovimientos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridMovimientos.Size = new System.Drawing.Size(1140, 450);
            this.gridMovimientos.TabIndex = 0;
            // 
            // panelTotales
            // 
            this.panelTotales.Controls.Add(this.lblTotalCajones);
            this.panelTotales.Controls.Add(this.lblTotal);
            this.panelTotales.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelTotales.Location = new System.Drawing.Point(20, 640);
            this.panelTotales.Name = "panelTotales";
            this.panelTotales.Size = new System.Drawing.Size(1160, 40);
            this.panelTotales.TabIndex = 2;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTotal.Location = new System.Drawing.Point(10, 10);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(160, 19);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Total registros: 0";
            // 
            // lblTotalCajones
            // 
            this.lblTotalCajones.AutoSize = true;
            this.lblTotalCajones.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTotalCajones.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotalCajones.Location = new System.Drawing.Point(300, 10);
            this.lblTotalCajones.Name = "lblTotalCajones";
            this.lblTotalCajones.Size = new System.Drawing.Size(160, 19);
            this.lblTotalCajones.TabIndex = 1;
            this.lblTotalCajones.Text = "Total cajones: 0";
            // 
            // ReporteSalidasVaciosForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelTotales);
            this.Controls.Add(this.panelFiltros);
            this.Name = "ReporteSalidasVaciosForm";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "📊 Reporte de Salidas de Cajones Vacíos";
            this.Load += new System.EventHandler(this.ReporteSalidasVaciosForm_Load);
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMovimientos)).EndInit();
            this.panelTotales.ResumeLayout(false);
            this.panelTotales.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        // Declaración de controles
        private MetroFramework.Controls.MetroPanel panelFiltros;
        private MetroFramework.Controls.MetroLabel lblTituloFiltros;
        private MetroFramework.Controls.MetroLabel lblProductor;
        private MetroFramework.Controls.MetroComboBox cmbProductorFiltro;
        private MetroFramework.Controls.MetroLabel lblLogo;
        private MetroFramework.Controls.MetroComboBox cmbLogoFiltro;
        private MetroFramework.Controls.MetroLabel lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private MetroFramework.Controls.MetroLabel lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private MetroFramework.Controls.MetroButton btnFiltrar;
        private MetroFramework.Controls.MetroButton btnLimpiar;
        private MetroFramework.Controls.MetroButton btnExportar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Panel panelGrid;
        private MetroFramework.Controls.MetroGrid gridMovimientos;
        private System.Windows.Forms.Panel panelTotales;
        private MetroFramework.Controls.MetroLabel lblTotal;
        private MetroFramework.Controls.MetroLabel lblTotalCajones;
    }
}