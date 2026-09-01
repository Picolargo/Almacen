namespace Almacen
{
    partial class OrdenesSalidaReporteForm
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
            this.panelPrincipal = new System.Windows.Forms.Panel();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.cbbTipoSalida = new MetroFramework.Controls.MetroComboBox();
            this.lblTipoSalida = new MetroFramework.Controls.MetroLabel();
            this.lblTotalRegistros = new MetroFramework.Controls.MetroLabel();
            this.btnLimpiarFiltros = new MetroFramework.Controls.MetroButton();
            this.btnFiltrar = new MetroFramework.Controls.MetroButton();
            this.dtpHasta = new MetroFramework.Controls.MetroDateTime();
            this.dtpDesde = new MetroFramework.Controls.MetroDateTime();
            this.lblHasta = new MetroFramework.Controls.MetroLabel();
            this.lblDesde = new MetroFramework.Controls.MetroLabel();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.gridOrdenesSalida = new MetroFramework.Controls.MetroGrid();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.cbbTemporadas = new MetroFramework.Controls.MetroComboBox();
            this.btnExportarExcel = new MetroFramework.Controls.MetroButton();
            this.btnCerrar = new MetroFramework.Controls.MetroButton();
            this.panelPrincipal.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridOrdenesSalida)).BeginInit();
            this.panelBotones.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelPrincipal
            // 
            this.panelPrincipal.Controls.Add(this.panelFiltros);
            this.panelPrincipal.Controls.Add(this.panelGrid);
            this.panelPrincipal.Controls.Add(this.panelBotones);
            this.panelPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPrincipal.Location = new System.Drawing.Point(20, 60);
            this.panelPrincipal.Name = "panelPrincipal";
            this.panelPrincipal.Padding = new System.Windows.Forms.Padding(10);
            this.panelPrincipal.Size = new System.Drawing.Size(1160, 605);
            this.panelPrincipal.TabIndex = 0;
            // 
            // panelFiltros
            // 
            this.panelFiltros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelFiltros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFiltros.Controls.Add(this.cbbTipoSalida);
            this.panelFiltros.Controls.Add(this.lblTipoSalida);
            this.panelFiltros.Controls.Add(this.lblTotalRegistros);
            this.panelFiltros.Controls.Add(this.btnLimpiarFiltros);
            this.panelFiltros.Controls.Add(this.btnFiltrar);
            this.panelFiltros.Controls.Add(this.dtpHasta);
            this.panelFiltros.Controls.Add(this.dtpDesde);
            this.panelFiltros.Controls.Add(this.lblHasta);
            this.panelFiltros.Controls.Add(this.lblDesde);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(10, 10);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Padding = new System.Windows.Forms.Padding(10);
            this.panelFiltros.Size = new System.Drawing.Size(1140, 75);
            this.panelFiltros.TabIndex = 0;
            // 
            // cbbTipoSalida
            // 
            this.cbbTipoSalida.FormattingEnabled = true;
            this.cbbTipoSalida.ItemHeight = 23;
            this.cbbTipoSalida.Location = new System.Drawing.Point(310, 12);
            this.cbbTipoSalida.Name = "cbbTipoSalida";
            this.cbbTipoSalida.Size = new System.Drawing.Size(130, 29);
            this.cbbTipoSalida.TabIndex = 12;
            this.cbbTipoSalida.UseSelectable = true;
            // 
            // lblTipoSalida
            // 
            this.lblTipoSalida.AutoSize = true;
            this.lblTipoSalida.Location = new System.Drawing.Point(230, 17);
            this.lblTipoSalida.Name = "lblTipoSalida";
            this.lblTipoSalida.Size = new System.Drawing.Size(77, 19);
            this.lblTipoSalida.TabIndex = 11;
            this.lblTipoSalida.Text = "Tipo Salida:";
            this.lblTipoSalida.UseCustomBackColor = true;
            // 
            // lblTotalRegistros
            // 
            this.lblTotalRegistros.AutoSize = true;
            this.lblTotalRegistros.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTotalRegistros.Location = new System.Drawing.Point(17, 50);
            this.lblTotalRegistros.Name = "lblTotalRegistros";
            this.lblTotalRegistros.Size = new System.Drawing.Size(121, 19);
            this.lblTotalRegistros.TabIndex = 10;
            this.lblTotalRegistros.Text = "Total: 0 registros";
            this.lblTotalRegistros.UseCustomBackColor = true;
            // 
            // btnLimpiarFiltros
            // 
            this.btnLimpiarFiltros.Location = new System.Drawing.Point(990, 12);
            this.btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            this.btnLimpiarFiltros.Size = new System.Drawing.Size(100, 30);
            this.btnLimpiarFiltros.TabIndex = 9;
            this.btnLimpiarFiltros.Text = "Limpiar";
            this.btnLimpiarFiltros.UseSelectable = true;
            this.btnLimpiarFiltros.Click += new System.EventHandler(this.btnLimpiarFiltros_Click);
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            this.btnFiltrar.ForeColor = System.Drawing.Color.White;
            this.btnFiltrar.Location = new System.Drawing.Point(880, 12);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(100, 30);
            this.btnFiltrar.TabIndex = 8;
            this.btnFiltrar.Text = "🔍 Filtrar";
            this.btnFiltrar.UseSelectable = true;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // dtpHasta
            // 
            this.dtpHasta.Checked = false;
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(725, 12);
            this.dtpHasta.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            this.dtpHasta.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.ShowCheckBox = true;
            this.dtpHasta.Size = new System.Drawing.Size(120, 29);
            this.dtpHasta.TabIndex = 7;
            this.dtpHasta.Value = new System.DateTime(2024, 12, 31, 0, 0, 0, 0);
            // 
            // dtpDesde
            // 
            this.dtpDesde.Checked = false;
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(570, 12);
            this.dtpDesde.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            this.dtpDesde.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.ShowCheckBox = true;
            this.dtpDesde.Size = new System.Drawing.Size(120, 29);
            this.dtpDesde.TabIndex = 6;
            this.dtpDesde.Value = new System.DateTime(2024, 1, 1, 0, 0, 0, 0);
            // 
            // lblHasta
            // 
            this.lblHasta.AutoSize = true;
            this.lblHasta.Location = new System.Drawing.Point(700, 17);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(19, 19);
            this.lblHasta.TabIndex = 5;
            this.lblHasta.Text = "a:";
            this.lblHasta.UseCustomBackColor = true;
            // 
            // lblDesde
            // 
            this.lblDesde.AutoSize = true;
            this.lblDesde.Location = new System.Drawing.Point(510, 17);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(48, 19);
            this.lblDesde.TabIndex = 4;
            this.lblDesde.Text = "Desde:";
            this.lblDesde.UseCustomBackColor = true;
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.gridOrdenesSalida);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(10, 10);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Size = new System.Drawing.Size(1140, 530);
            this.panelGrid.TabIndex = 1;
            // 
            // gridOrdenesSalida
            // 
            this.gridOrdenesSalida.AllowUserToAddRows = false;
            this.gridOrdenesSalida.AllowUserToDeleteRows = false;
            this.gridOrdenesSalida.AllowUserToResizeRows = false;
            this.gridOrdenesSalida.BackgroundColor = System.Drawing.Color.White;
            this.gridOrdenesSalida.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridOrdenesSalida.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridOrdenesSalida.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridOrdenesSalida.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridOrdenesSalida.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridOrdenesSalida.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridOrdenesSalida.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gridOrdenesSalida.EnableHeadersVisualStyles = false;
            this.gridOrdenesSalida.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridOrdenesSalida.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.gridOrdenesSalida.Location = new System.Drawing.Point(0, 75);
            this.gridOrdenesSalida.Name = "gridOrdenesSalida";
            this.gridOrdenesSalida.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridOrdenesSalida.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridOrdenesSalida.RowHeadersVisible = false;
            this.gridOrdenesSalida.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridOrdenesSalida.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridOrdenesSalida.Size = new System.Drawing.Size(1140, 455);
            this.gridOrdenesSalida.TabIndex = 0;
            // 
            // panelBotones
            // 
            this.panelBotones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelBotones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBotones.Controls.Add(this.cbbTemporadas);
            this.panelBotones.Controls.Add(this.btnExportarExcel);
            this.panelBotones.Controls.Add(this.btnCerrar);
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotones.Location = new System.Drawing.Point(10, 540);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.Padding = new System.Windows.Forms.Padding(10);
            this.panelBotones.Size = new System.Drawing.Size(1140, 55);
            this.panelBotones.TabIndex = 2;
            // 
            // cbbTemporadas
            // 
            this.cbbTemporadas.FormattingEnabled = true;
            this.cbbTemporadas.ItemHeight = 23;
            this.cbbTemporadas.Location = new System.Drawing.Point(13, 13);
            this.cbbTemporadas.Name = "cbbTemporadas";
            this.cbbTemporadas.PromptText = "Seleccione Temporada";
            this.cbbTemporadas.Size = new System.Drawing.Size(182, 29);
            this.cbbTemporadas.TabIndex = 35;
            this.cbbTemporadas.UseSelectable = true;
            this.cbbTemporadas.SelectedIndexChanged += new System.EventHandler(this.cbbTemporadas_SelectedIndexChanged);
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportarExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            this.btnExportarExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportarExcel.Location = new System.Drawing.Point(930, 10);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(100, 30);
            this.btnExportarExcel.TabIndex = 1;
            this.btnExportarExcel.Text = "📊 Excel";
            this.btnExportarExcel.UseSelectable = true;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.Location = new System.Drawing.Point(1040, 10);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(80, 30);
            this.btnCerrar.TabIndex = 0;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseSelectable = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // OrdenesSalidaReporteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 685);
            this.Controls.Add(this.panelPrincipal);
            this.Name = "OrdenesSalidaReporteForm";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "📊 Reporte de Órdenes de Salida";
            this.Load += new System.EventHandler(this.OrdenesSalidaReporteForm_Load);
            this.panelPrincipal.ResumeLayout(false);
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridOrdenesSalida)).EndInit();
            this.panelBotones.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelPrincipal;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Panel panelBotones;
        private MetroFramework.Controls.MetroGrid gridOrdenesSalida;
        private MetroFramework.Controls.MetroButton btnLimpiarFiltros;
        private MetroFramework.Controls.MetroButton btnFiltrar;
        private MetroFramework.Controls.MetroDateTime dtpHasta;
        private MetroFramework.Controls.MetroDateTime dtpDesde;
        private MetroFramework.Controls.MetroLabel lblHasta;
        private MetroFramework.Controls.MetroLabel lblDesde;
        private MetroFramework.Controls.MetroButton btnExportarExcel;
        private MetroFramework.Controls.MetroButton btnCerrar;
        private MetroFramework.Controls.MetroLabel lblTotalRegistros;
        private MetroFramework.Controls.MetroComboBox cbbTemporadas;
        private MetroFramework.Controls.MetroComboBox cbbTipoSalida;
        private MetroFramework.Controls.MetroLabel lblTipoSalida;
    }
}