namespace Almacen
{
    partial class SalidasMermaForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelPrincipal = new System.Windows.Forms.Panel();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.lblTotalRegistros = new MetroFramework.Controls.MetroLabel();
            this.btnLimpiarFiltros = new MetroFramework.Controls.MetroButton();
            this.btnFiltrar = new MetroFramework.Controls.MetroButton();
            this.dtpHasta = new MetroFramework.Controls.MetroDateTime();
            this.dtpDesde = new MetroFramework.Controls.MetroDateTime();
            this.lblHasta = new MetroFramework.Controls.MetroLabel();
            this.lblDesde = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroTrailer = new MetroFramework.Controls.MetroTextBox();
            this.lblTrailer = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroLote = new MetroFramework.Controls.MetroTextBox();
            this.lblLote = new MetroFramework.Controls.MetroLabel();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.gridSalidasMerma = new MetroFramework.Controls.MetroGrid();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.btnExportarExcel = new MetroFramework.Controls.MetroButton();
            this.btnCerrar = new MetroFramework.Controls.MetroButton();
            this.cbb_temporadas = new MetroFramework.Controls.MetroComboBox();
            this.panelPrincipal.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSalidasMerma)).BeginInit();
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
            this.panelFiltros.Controls.Add(this.lblTotalRegistros);
            this.panelFiltros.Controls.Add(this.btnLimpiarFiltros);
            this.panelFiltros.Controls.Add(this.btnFiltrar);
            this.panelFiltros.Controls.Add(this.dtpHasta);
            this.panelFiltros.Controls.Add(this.dtpDesde);
            this.panelFiltros.Controls.Add(this.lblHasta);
            this.panelFiltros.Controls.Add(this.lblDesde);
            this.panelFiltros.Controls.Add(this.txtFiltroTrailer);
            this.panelFiltros.Controls.Add(this.lblTrailer);
            this.panelFiltros.Controls.Add(this.txtFiltroLote);
            this.panelFiltros.Controls.Add(this.lblLote);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(10, 10);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Padding = new System.Windows.Forms.Padding(10);
            this.panelFiltros.Size = new System.Drawing.Size(1140, 75);
            this.panelFiltros.TabIndex = 0;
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
            this.btnLimpiarFiltros.Location = new System.Drawing.Point(990, 15);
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
            this.btnFiltrar.Location = new System.Drawing.Point(880, 15);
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
            this.dtpHasta.Location = new System.Drawing.Point(725, 15);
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
            this.dtpDesde.Location = new System.Drawing.Point(570, 15);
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
            this.lblHasta.Location = new System.Drawing.Point(700, 20);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(19, 19);
            this.lblHasta.TabIndex = 5;
            this.lblHasta.Text = "a:";
            this.lblHasta.UseCustomBackColor = true;
            // 
            // lblDesde
            // 
            this.lblDesde.AutoSize = true;
            this.lblDesde.Location = new System.Drawing.Point(510, 20);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(48, 19);
            this.lblDesde.TabIndex = 4;
            this.lblDesde.Text = "Desde:";
            this.lblDesde.UseCustomBackColor = true;
            // 
            // txtFiltroTrailer
            // 
            // 
            // 
            // 
            this.txtFiltroTrailer.CustomButton.Image = null;
            this.txtFiltroTrailer.CustomButton.Location = new System.Drawing.Point(82, 1);
            this.txtFiltroTrailer.CustomButton.Name = "";
            this.txtFiltroTrailer.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtFiltroTrailer.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroTrailer.CustomButton.TabIndex = 1;
            this.txtFiltroTrailer.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroTrailer.CustomButton.UseSelectable = true;
            this.txtFiltroTrailer.CustomButton.Visible = false;
            this.txtFiltroTrailer.Lines = new string[0];
            this.txtFiltroTrailer.Location = new System.Drawing.Point(360, 15);
            this.txtFiltroTrailer.MaxLength = 32767;
            this.txtFiltroTrailer.Name = "txtFiltroTrailer";
            this.txtFiltroTrailer.PasswordChar = '\0';
            this.txtFiltroTrailer.PromptText = "Buscar por tráiler...";
            this.txtFiltroTrailer.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroTrailer.SelectedText = "";
            this.txtFiltroTrailer.SelectionLength = 0;
            this.txtFiltroTrailer.SelectionStart = 0;
            this.txtFiltroTrailer.ShortcutsEnabled = true;
            this.txtFiltroTrailer.Size = new System.Drawing.Size(104, 23);
            this.txtFiltroTrailer.TabIndex = 3;
            this.txtFiltroTrailer.UseSelectable = true;
            this.txtFiltroTrailer.WaterMark = "Buscar por tráiler...";
            this.txtFiltroTrailer.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroTrailer.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblTrailer
            // 
            this.lblTrailer.AutoSize = true;
            this.lblTrailer.Location = new System.Drawing.Point(300, 20);
            this.lblTrailer.Name = "lblTrailer";
            this.lblTrailer.Size = new System.Drawing.Size(48, 19);
            this.lblTrailer.TabIndex = 2;
            this.lblTrailer.Text = "Tráiler:";
            this.lblTrailer.UseCustomBackColor = true;
            // 
            // txtFiltroLote
            // 
            // 
            // 
            // 
            this.txtFiltroLote.CustomButton.Image = null;
            this.txtFiltroLote.CustomButton.Location = new System.Drawing.Point(152, 1);
            this.txtFiltroLote.CustomButton.Name = "";
            this.txtFiltroLote.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtFiltroLote.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroLote.CustomButton.TabIndex = 1;
            this.txtFiltroLote.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroLote.CustomButton.UseSelectable = true;
            this.txtFiltroLote.CustomButton.Visible = false;
            this.txtFiltroLote.Lines = new string[0];
            this.txtFiltroLote.Location = new System.Drawing.Point(120, 15);
            this.txtFiltroLote.MaxLength = 32767;
            this.txtFiltroLote.Name = "txtFiltroLote";
            this.txtFiltroLote.PasswordChar = '\0';
            this.txtFiltroLote.PromptText = "Buscar por lote...";
            this.txtFiltroLote.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroLote.SelectedText = "";
            this.txtFiltroLote.SelectionLength = 0;
            this.txtFiltroLote.SelectionStart = 0;
            this.txtFiltroLote.ShortcutsEnabled = true;
            this.txtFiltroLote.Size = new System.Drawing.Size(174, 23);
            this.txtFiltroLote.TabIndex = 1;
            this.txtFiltroLote.UseSelectable = true;
            this.txtFiltroLote.WaterMark = "Buscar por lote...";
            this.txtFiltroLote.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroLote.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblLote
            // 
            this.lblLote.AutoSize = true;
            this.lblLote.Location = new System.Drawing.Point(17, 20);
            this.lblLote.Name = "lblLote";
            this.lblLote.Size = new System.Drawing.Size(101, 19);
            this.lblLote.TabIndex = 0;
            this.lblLote.Text = "Buscar por lote:";
            this.lblLote.UseCustomBackColor = true;
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.gridSalidasMerma);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(10, 10);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Size = new System.Drawing.Size(1140, 530);
            this.panelGrid.TabIndex = 1;
            // 
            // gridSalidasMerma
            // 
            this.gridSalidasMerma.AllowUserToAddRows = false;
            this.gridSalidasMerma.AllowUserToDeleteRows = false;
            this.gridSalidasMerma.AllowUserToResizeRows = false;
            this.gridSalidasMerma.BackgroundColor = System.Drawing.Color.White;
            this.gridSalidasMerma.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridSalidasMerma.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridSalidasMerma.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridSalidasMerma.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.gridSalidasMerma.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridSalidasMerma.DefaultCellStyle = dataGridViewCellStyle5;
            this.gridSalidasMerma.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gridSalidasMerma.EnableHeadersVisualStyles = false;
            this.gridSalidasMerma.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridSalidasMerma.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.gridSalidasMerma.Location = new System.Drawing.Point(0, 75);
            this.gridSalidasMerma.Name = "gridSalidasMerma";
            this.gridSalidasMerma.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridSalidasMerma.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.gridSalidasMerma.RowHeadersVisible = false;
            this.gridSalidasMerma.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridSalidasMerma.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridSalidasMerma.Size = new System.Drawing.Size(1140, 455);
            this.gridSalidasMerma.TabIndex = 0;
            // 
            // panelBotones
            // 
            this.panelBotones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelBotones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBotones.Controls.Add(this.cbb_temporadas);
            this.panelBotones.Controls.Add(this.btnExportarExcel);
            this.panelBotones.Controls.Add(this.btnCerrar);
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotones.Location = new System.Drawing.Point(10, 540);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.Padding = new System.Windows.Forms.Padding(10);
            this.panelBotones.Size = new System.Drawing.Size(1140, 55);
            this.panelBotones.TabIndex = 2;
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
            // cbb_temporadas
            // 
            this.cbb_temporadas.FormattingEnabled = true;
            this.cbb_temporadas.ItemHeight = 23;
            this.cbb_temporadas.Location = new System.Drawing.Point(13, 13);
            this.cbb_temporadas.Name = "cbb_temporadas";
            this.cbb_temporadas.PromptText = "Seleccione Temporada";
            this.cbb_temporadas.Size = new System.Drawing.Size(182, 29);
            this.cbb_temporadas.TabIndex = 35;
            this.cbb_temporadas.UseSelectable = true;
            this.cbb_temporadas.SelectedIndexChanged += new System.EventHandler(this.cbb_temporadas_SelectedIndexChanged);
            // 
            // SalidasMermaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 685);
            this.Controls.Add(this.panelPrincipal);
            this.Name = "SalidasMermaForm";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "🗑️ Historial de Salidas de Merma";
            this.Load += new System.EventHandler(this.SalidasMermaForm_Load);
            this.panelPrincipal.ResumeLayout(false);
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSalidasMerma)).EndInit();
            this.panelBotones.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelPrincipal;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Panel panelBotones;
        private MetroFramework.Controls.MetroGrid gridSalidasMerma;
        private MetroFramework.Controls.MetroLabel lblLote;
        private MetroFramework.Controls.MetroTextBox txtFiltroLote;
        private MetroFramework.Controls.MetroLabel lblTrailer;
        private MetroFramework.Controls.MetroTextBox txtFiltroTrailer;
        private MetroFramework.Controls.MetroButton btnLimpiarFiltros;
        private MetroFramework.Controls.MetroButton btnFiltrar;
        private MetroFramework.Controls.MetroDateTime dtpHasta;
        private MetroFramework.Controls.MetroDateTime dtpDesde;
        private MetroFramework.Controls.MetroLabel lblHasta;
        private MetroFramework.Controls.MetroLabel lblDesde;
        private MetroFramework.Controls.MetroButton btnExportarExcel;
        private MetroFramework.Controls.MetroButton btnCerrar;
        private MetroFramework.Controls.MetroLabel lblTotalRegistros;
        private MetroFramework.Controls.MetroComboBox cbb_temporadas;
    }
}