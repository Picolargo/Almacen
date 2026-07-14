namespace Almacen
{
    partial class MateriaPrimaEntradaForm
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
            this.lblTituloFiltros = new MetroFramework.Controls.MetroLabel();
            this.lblBuscar = new MetroFramework.Controls.MetroLabel();
            this.txtBuscar = new MetroFramework.Controls.MetroTextBox();
            this.btnFiltrar = new MetroFramework.Controls.MetroButton();
            this.btnLimpiarFiltros = new MetroFramework.Controls.MetroButton();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.gridEntradas = new MetroFramework.Controls.MetroGrid();
            this.lblTotalRegistros = new MetroFramework.Controls.MetroLabel();
            this.btnNuevo = new MetroFramework.Controls.MetroButton();
            this.btnEditar = new MetroFramework.Controls.MetroButton();
            this.btnEliminar = new MetroFramework.Controls.MetroButton();
            this.btnExportarExcel = new MetroFramework.Controls.MetroButton();
            this.btnRefrescar = new MetroFramework.Controls.MetroButton();
            this.panelCampos = new System.Windows.Forms.Panel();
            this.lblTituloDatos = new MetroFramework.Controls.MetroLabel();
            this.lblFecha = new MetroFramework.Controls.MetroLabel();
            this.dtpFechaEntrada = new MetroFramework.Controls.MetroDateTime();
            this.lblLote = new MetroFramework.Controls.MetroLabel();
            this.txtLote = new MetroFramework.Controls.MetroTextBox();
            this.lblProductor = new MetroFramework.Controls.MetroLabel();
            this.cmbProductor = new MetroFramework.Controls.MetroComboBox();
            this.lblVariedad = new MetroFramework.Controls.MetroLabel();
            this.cmbVariedad = new MetroFramework.Controls.MetroComboBox();
            this.lblTrailer = new MetroFramework.Controls.MetroLabel();
            this.txtTrailer = new MetroFramework.Controls.MetroTextBox();
            this.lblLogo = new MetroFramework.Controls.MetroLabel();
            this.txtLogo = new MetroFramework.Controls.MetroTextBox();
            this.lblEntradaCajones = new MetroFramework.Controls.MetroLabel();
            this.nudEntradaCajones = new System.Windows.Forms.NumericUpDown();
            this.lblPesoBruto = new MetroFramework.Controls.MetroLabel();
            this.txtPesoBruto = new MetroFramework.Controls.MetroTextBox();
            this.lblPesoPicoLargo = new MetroFramework.Controls.MetroLabel();
            this.txtPesoPicoLargo = new MetroFramework.Controls.MetroTextBox();
            this.lblPesoTara = new MetroFramework.Controls.MetroLabel();
            this.txtPesoTara = new MetroFramework.Controls.MetroTextBox();
            this.lblPesoNeto = new MetroFramework.Controls.MetroLabel();
            this.txtPesoNeto = new MetroFramework.Controls.MetroTextBox();
            this.lblPesoPromedio = new MetroFramework.Controls.MetroLabel();
            this.txtPesoPromedio = new MetroFramework.Controls.MetroTextBox();
            this.lblDiferenciaKg = new MetroFramework.Controls.MetroLabel();
            this.txtDiferenciaKg = new MetroFramework.Controls.MetroTextBox();
            this.lblTamanio = new MetroFramework.Controls.MetroLabel();
            this.cmbTamanio = new MetroFramework.Controls.MetroComboBox();
            this.lblApuro = new MetroFramework.Controls.MetroLabel();
            this.nudApuro = new System.Windows.Forms.NumericUpDown();
            this.lblEtiqueta = new MetroFramework.Controls.MetroLabel();
            this.txtEtiqueta = new MetroFramework.Controls.MetroTextBox();
            this.lblSemaforo = new MetroFramework.Controls.MetroLabel();
            this.cmbSemaforo = new MetroFramework.Controls.MetroComboBox();
            this.lblSugerencia = new MetroFramework.Controls.MetroLabel();
            this.cmbSugerencia = new MetroFramework.Controls.MetroComboBox();
            this.lblNombreChofer = new MetroFramework.Controls.MetroLabel();
            this.txtNombreChofer = new MetroFramework.Controls.MetroTextBox();
            this.lblProcedencia = new MetroFramework.Controls.MetroLabel();
            this.lblUbicacion = new MetroFramework.Controls.MetroLabel();
            this.cmbUbicacion = new MetroFramework.Controls.MetroComboBox();
            this.lblTipoAlmacenamiento = new MetroFramework.Controls.MetroLabel();
            this.cmbTipoAlmacenamiento = new MetroFramework.Controls.MetroComboBox();
            this.lblCosto = new MetroFramework.Controls.MetroLabel();
            this.txtCosto = new MetroFramework.Controls.MetroTextBox();
            this.lblDiasCamara = new MetroFramework.Controls.MetroLabel();
            this.txtDiasCamara = new MetroFramework.Controls.MetroTextBox();
            this.btnCalcular = new MetroFramework.Controls.MetroButton();
            this.lblObservaciones = new MetroFramework.Controls.MetroLabel();
            this.txtObservaciones = new MetroFramework.Controls.MetroTextBox();
            this.btnGuardar = new MetroFramework.Controls.MetroButton();
            this.btnCancelar = new MetroFramework.Controls.MetroButton();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.cmbProcedencia = new MetroFramework.Controls.MetroComboBox();
            this.panelPrincipal.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEntradas)).BeginInit();
            this.panelCampos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEntradaCajones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudApuro)).BeginInit();
            this.SuspendLayout();
            // 
            // panelPrincipal
            // 
            this.panelPrincipal.BackColor = System.Drawing.Color.White;
            this.panelPrincipal.Controls.Add(this.panelFiltros);
            this.panelPrincipal.Controls.Add(this.panelGrid);
            this.panelPrincipal.Controls.Add(this.panelCampos);
            this.panelPrincipal.Controls.Add(this.panelBotones);
            this.panelPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPrincipal.Location = new System.Drawing.Point(20, 60);
            this.panelPrincipal.Name = "panelPrincipal";
            this.panelPrincipal.Padding = new System.Windows.Forms.Padding(10);
            this.panelPrincipal.Size = new System.Drawing.Size(1020, 740);
            this.panelPrincipal.TabIndex = 0;
            // 
            // panelFiltros
            // 
            this.panelFiltros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelFiltros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFiltros.Controls.Add(this.lblTituloFiltros);
            this.panelFiltros.Controls.Add(this.lblBuscar);
            this.panelFiltros.Controls.Add(this.txtBuscar);
            this.panelFiltros.Controls.Add(this.btnFiltrar);
            this.panelFiltros.Controls.Add(this.btnLimpiarFiltros);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(10, 10);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Padding = new System.Windows.Forms.Padding(10);
            this.panelFiltros.Size = new System.Drawing.Size(1000, 70);
            this.panelFiltros.TabIndex = 0;
            // 
            // lblTituloFiltros
            // 
            this.lblTituloFiltros.AutoSize = true;
            this.lblTituloFiltros.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTituloFiltros.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTituloFiltros.Location = new System.Drawing.Point(10, 5);
            this.lblTituloFiltros.Name = "lblTituloFiltros";
            this.lblTituloFiltros.Size = new System.Drawing.Size(95, 25);
            this.lblTituloFiltros.TabIndex = 0;
            this.lblTituloFiltros.Text = "🔍 Filtros";
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(10, 40);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(51, 19);
            this.lblBuscar.TabIndex = 1;
            this.lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            // 
            // 
            // 
            this.txtBuscar.CustomButton.Image = null;
            this.txtBuscar.CustomButton.Location = new System.Drawing.Point(228, 1);
            this.txtBuscar.CustomButton.Name = "";
            this.txtBuscar.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtBuscar.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtBuscar.CustomButton.TabIndex = 1;
            this.txtBuscar.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtBuscar.CustomButton.UseSelectable = true;
            this.txtBuscar.CustomButton.Visible = false;
            this.txtBuscar.Lines = new string[0];
            this.txtBuscar.Location = new System.Drawing.Point(70, 36);
            this.txtBuscar.MaxLength = 32767;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.PasswordChar = '\0';
            this.txtBuscar.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBuscar.SelectedText = "";
            this.txtBuscar.SelectionLength = 0;
            this.txtBuscar.SelectionStart = 0;
            this.txtBuscar.ShortcutsEnabled = true;
            this.txtBuscar.Size = new System.Drawing.Size(250, 23);
            this.txtBuscar.TabIndex = 2;
            this.txtBuscar.UseSelectable = true;
            this.txtBuscar.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtBuscar.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtBuscar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBuscar_KeyPress);
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.Location = new System.Drawing.Point(340, 36);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(80, 25);
            this.btnFiltrar.TabIndex = 3;
            this.btnFiltrar.Text = "🔍 Filtrar";
            this.btnFiltrar.UseSelectable = true;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // btnLimpiarFiltros
            // 
            this.btnLimpiarFiltros.Location = new System.Drawing.Point(430, 36);
            this.btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            this.btnLimpiarFiltros.Size = new System.Drawing.Size(80, 25);
            this.btnLimpiarFiltros.TabIndex = 4;
            this.btnLimpiarFiltros.Text = "🧹 Limpiar";
            this.btnLimpiarFiltros.UseSelectable = true;
            this.btnLimpiarFiltros.Click += new System.EventHandler(this.btnLimpiarFiltros_Click);
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.gridEntradas);
            this.panelGrid.Controls.Add(this.lblTotalRegistros);
            this.panelGrid.Controls.Add(this.btnNuevo);
            this.panelGrid.Controls.Add(this.btnEditar);
            this.panelGrid.Controls.Add(this.btnEliminar);
            this.panelGrid.Controls.Add(this.btnExportarExcel);
            this.panelGrid.Controls.Add(this.btnRefrescar);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(10, 10);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.panelGrid.Size = new System.Drawing.Size(1000, 310);
            this.panelGrid.TabIndex = 1;
            // 
            // gridEntradas
            // 
            this.gridEntradas.AllowUserToAddRows = false;
            this.gridEntradas.AllowUserToDeleteRows = false;
            this.gridEntradas.AllowUserToResizeRows = false;
            this.gridEntradas.BackgroundColor = System.Drawing.Color.White;
            this.gridEntradas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridEntradas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEntradas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridEntradas.DefaultCellStyle = dataGridViewCellStyle5;
            this.gridEntradas.EnableHeadersVisualStyles = false;
            this.gridEntradas.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridEntradas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.gridEntradas.Location = new System.Drawing.Point(10, 76);
            this.gridEntradas.Name = "gridEntradas";
            this.gridEntradas.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEntradas.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.gridEntradas.RowHeadersVisible = false;
            this.gridEntradas.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridEntradas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridEntradas.Size = new System.Drawing.Size(987, 190);
            this.gridEntradas.TabIndex = 0;
            this.gridEntradas.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridEntradas_CellDoubleClick);
            this.gridEntradas.SelectionChanged += new System.EventHandler(this.gridEntradas_SelectionChanged);
            // 
            // lblTotalRegistros
            // 
            this.lblTotalRegistros.AutoSize = true;
            this.lblTotalRegistros.Location = new System.Drawing.Point(10, 5);
            this.lblTotalRegistros.Name = "lblTotalRegistros";
            this.lblTotalRegistros.Size = new System.Drawing.Size(104, 19);
            this.lblTotalRegistros.TabIndex = 1;
            this.lblTotalRegistros.Text = "Total: 0 registros";
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(6, 272);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(100, 30);
            this.btnNuevo.TabIndex = 2;
            this.btnNuevo.Text = "📋 Nuevo";
            this.btnNuevo.UseSelectable = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Location = new System.Drawing.Point(112, 272);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(100, 30);
            this.btnEditar.TabIndex = 3;
            this.btnEditar.Text = "✏️ Editar";
            this.btnEditar.UseSelectable = true;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(227, 272);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(100, 30);
            this.btnEliminar.TabIndex = 4;
            this.btnEliminar.Text = "🗑️ Eliminar";
            this.btnEliminar.UseSelectable = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.Location = new System.Drawing.Point(722, 272);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(120, 30);
            this.btnExportarExcel.TabIndex = 5;
            this.btnExportarExcel.Text = "📊 Exportar Excel";
            this.btnExportarExcel.UseSelectable = true;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(848, 272);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(60, 30);
            this.btnRefrescar.TabIndex = 6;
            this.btnRefrescar.Text = "🔄";
            this.btnRefrescar.UseSelectable = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // panelCampos
            // 
            this.panelCampos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelCampos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCampos.Controls.Add(this.cmbProcedencia);
            this.panelCampos.Controls.Add(this.lblTituloDatos);
            this.panelCampos.Controls.Add(this.lblFecha);
            this.panelCampos.Controls.Add(this.dtpFechaEntrada);
            this.panelCampos.Controls.Add(this.lblLote);
            this.panelCampos.Controls.Add(this.txtLote);
            this.panelCampos.Controls.Add(this.lblProductor);
            this.panelCampos.Controls.Add(this.cmbProductor);
            this.panelCampos.Controls.Add(this.lblVariedad);
            this.panelCampos.Controls.Add(this.cmbVariedad);
            this.panelCampos.Controls.Add(this.lblTrailer);
            this.panelCampos.Controls.Add(this.txtTrailer);
            this.panelCampos.Controls.Add(this.lblLogo);
            this.panelCampos.Controls.Add(this.txtLogo);
            this.panelCampos.Controls.Add(this.lblEntradaCajones);
            this.panelCampos.Controls.Add(this.nudEntradaCajones);
            this.panelCampos.Controls.Add(this.lblPesoBruto);
            this.panelCampos.Controls.Add(this.txtPesoBruto);
            this.panelCampos.Controls.Add(this.lblPesoPicoLargo);
            this.panelCampos.Controls.Add(this.txtPesoPicoLargo);
            this.panelCampos.Controls.Add(this.lblPesoTara);
            this.panelCampos.Controls.Add(this.txtPesoTara);
            this.panelCampos.Controls.Add(this.lblPesoNeto);
            this.panelCampos.Controls.Add(this.txtPesoNeto);
            this.panelCampos.Controls.Add(this.lblPesoPromedio);
            this.panelCampos.Controls.Add(this.txtPesoPromedio);
            this.panelCampos.Controls.Add(this.lblDiferenciaKg);
            this.panelCampos.Controls.Add(this.txtDiferenciaKg);
            this.panelCampos.Controls.Add(this.lblTamanio);
            this.panelCampos.Controls.Add(this.cmbTamanio);
            this.panelCampos.Controls.Add(this.lblApuro);
            this.panelCampos.Controls.Add(this.nudApuro);
            this.panelCampos.Controls.Add(this.lblEtiqueta);
            this.panelCampos.Controls.Add(this.txtEtiqueta);
            this.panelCampos.Controls.Add(this.lblSemaforo);
            this.panelCampos.Controls.Add(this.cmbSemaforo);
            this.panelCampos.Controls.Add(this.lblSugerencia);
            this.panelCampos.Controls.Add(this.cmbSugerencia);
            this.panelCampos.Controls.Add(this.lblNombreChofer);
            this.panelCampos.Controls.Add(this.txtNombreChofer);
            this.panelCampos.Controls.Add(this.lblProcedencia);
            this.panelCampos.Controls.Add(this.lblUbicacion);
            this.panelCampos.Controls.Add(this.cmbUbicacion);
            this.panelCampos.Controls.Add(this.lblTipoAlmacenamiento);
            this.panelCampos.Controls.Add(this.cmbTipoAlmacenamiento);
            this.panelCampos.Controls.Add(this.lblCosto);
            this.panelCampos.Controls.Add(this.txtCosto);
            this.panelCampos.Controls.Add(this.lblDiasCamara);
            this.panelCampos.Controls.Add(this.txtDiasCamara);
            this.panelCampos.Controls.Add(this.btnCalcular);
            this.panelCampos.Controls.Add(this.lblObservaciones);
            this.panelCampos.Controls.Add(this.txtObservaciones);
            this.panelCampos.Controls.Add(this.btnGuardar);
            this.panelCampos.Controls.Add(this.btnCancelar);
            this.panelCampos.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelCampos.Location = new System.Drawing.Point(10, 320);
            this.panelCampos.Name = "panelCampos";
            this.panelCampos.Padding = new System.Windows.Forms.Padding(10);
            this.panelCampos.Size = new System.Drawing.Size(1000, 400);
            this.panelCampos.TabIndex = 2;
            // 
            // lblTituloDatos
            // 
            this.lblTituloDatos.AutoSize = true;
            this.lblTituloDatos.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTituloDatos.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTituloDatos.Location = new System.Drawing.Point(10, 5);
            this.lblTituloDatos.Name = "lblTituloDatos";
            this.lblTituloDatos.Size = new System.Drawing.Size(209, 25);
            this.lblTituloDatos.TabIndex = 0;
            this.lblTituloDatos.Text = "📝 Datos de la Entrada";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(10, 40);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(52, 19);
            this.lblFecha.TabIndex = 1;
            this.lblFecha.Text = "Fecha:*";
            // 
            // dtpFechaEntrada
            // 
            this.dtpFechaEntrada.Location = new System.Drawing.Point(80, 36);
            this.dtpFechaEntrada.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtpFechaEntrada.Name = "dtpFechaEntrada";
            this.dtpFechaEntrada.Size = new System.Drawing.Size(150, 29);
            this.dtpFechaEntrada.TabIndex = 2;
            // 
            // lblLote
            // 
            this.lblLote.AutoSize = true;
            this.lblLote.Location = new System.Drawing.Point(250, 40);
            this.lblLote.Name = "lblLote";
            this.lblLote.Size = new System.Drawing.Size(43, 19);
            this.lblLote.TabIndex = 3;
            this.lblLote.Text = "Lote:*";
            // 
            // txtLote
            // 
            // 
            // 
            // 
            this.txtLote.CustomButton.Image = null;
            this.txtLote.CustomButton.Location = new System.Drawing.Point(128, 1);
            this.txtLote.CustomButton.Name = "";
            this.txtLote.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtLote.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtLote.CustomButton.TabIndex = 1;
            this.txtLote.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtLote.CustomButton.UseSelectable = true;
            this.txtLote.CustomButton.Visible = false;
            this.txtLote.Lines = new string[0];
            this.txtLote.Location = new System.Drawing.Point(300, 36);
            this.txtLote.MaxLength = 32767;
            this.txtLote.Name = "txtLote";
            this.txtLote.PasswordChar = '\0';
            this.txtLote.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtLote.SelectedText = "";
            this.txtLote.SelectionLength = 0;
            this.txtLote.SelectionStart = 0;
            this.txtLote.ShortcutsEnabled = true;
            this.txtLote.Size = new System.Drawing.Size(150, 23);
            this.txtLote.TabIndex = 4;
            this.txtLote.UseSelectable = true;
            this.txtLote.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtLote.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblProductor
            // 
            this.lblProductor.AutoSize = true;
            this.lblProductor.Location = new System.Drawing.Point(649, 40);
            this.lblProductor.Name = "lblProductor";
            this.lblProductor.Size = new System.Drawing.Size(78, 19);
            this.lblProductor.TabIndex = 5;
            this.lblProductor.Text = "Productor:*";
            // 
            // cmbProductor
            // 
            this.cmbProductor.FormattingEnabled = true;
            this.cmbProductor.ItemHeight = 23;
            this.cmbProductor.Location = new System.Drawing.Point(729, 36);
            this.cmbProductor.Name = "cmbProductor";
            this.cmbProductor.Size = new System.Drawing.Size(200, 29);
            this.cmbProductor.TabIndex = 6;
            this.cmbProductor.UseSelectable = true;
            // 
            // lblVariedad
            // 
            this.lblVariedad.AutoSize = true;
            this.lblVariedad.Location = new System.Drawing.Point(465, 80);
            this.lblVariedad.Name = "lblVariedad";
            this.lblVariedad.Size = new System.Drawing.Size(69, 19);
            this.lblVariedad.TabIndex = 7;
            this.lblVariedad.Text = "Variedad:*";
            // 
            // cmbVariedad
            // 
            this.cmbVariedad.FormattingEnabled = true;
            this.cmbVariedad.ItemHeight = 23;
            this.cmbVariedad.Location = new System.Drawing.Point(535, 76);
            this.cmbVariedad.Name = "cmbVariedad";
            this.cmbVariedad.Size = new System.Drawing.Size(150, 29);
            this.cmbVariedad.TabIndex = 8;
            this.cmbVariedad.UseSelectable = true;
            // 
            // lblTrailer
            // 
            this.lblTrailer.AutoSize = true;
            this.lblTrailer.Location = new System.Drawing.Point(465, 40);
            this.lblTrailer.Name = "lblTrailer";
            this.lblTrailer.Size = new System.Drawing.Size(48, 19);
            this.lblTrailer.TabIndex = 9;
            this.lblTrailer.Text = "Tráiler:";
            // 
            // txtTrailer
            // 
            // 
            // 
            // 
            this.txtTrailer.CustomButton.Image = null;
            this.txtTrailer.CustomButton.Location = new System.Drawing.Point(98, 1);
            this.txtTrailer.CustomButton.Name = "";
            this.txtTrailer.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtTrailer.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtTrailer.CustomButton.TabIndex = 1;
            this.txtTrailer.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtTrailer.CustomButton.UseSelectable = true;
            this.txtTrailer.CustomButton.Visible = false;
            this.txtTrailer.Lines = new string[0];
            this.txtTrailer.Location = new System.Drawing.Point(515, 36);
            this.txtTrailer.MaxLength = 32767;
            this.txtTrailer.Name = "txtTrailer";
            this.txtTrailer.PasswordChar = '\0';
            this.txtTrailer.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtTrailer.SelectedText = "";
            this.txtTrailer.SelectionLength = 0;
            this.txtTrailer.SelectionStart = 0;
            this.txtTrailer.ShortcutsEnabled = true;
            this.txtTrailer.Size = new System.Drawing.Size(120, 23);
            this.txtTrailer.TabIndex = 10;
            this.txtTrailer.UseSelectable = true;
            this.txtTrailer.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtTrailer.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(251, 77);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(42, 19);
            this.lblLogo.TabIndex = 11;
            this.lblLogo.Text = "Logo:";
            // 
            // txtLogo
            // 
            // 
            // 
            // 
            this.txtLogo.CustomButton.Image = null;
            this.txtLogo.CustomButton.Location = new System.Drawing.Point(128, 1);
            this.txtLogo.CustomButton.Name = "";
            this.txtLogo.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtLogo.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtLogo.CustomButton.TabIndex = 1;
            this.txtLogo.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtLogo.CustomButton.UseSelectable = true;
            this.txtLogo.CustomButton.Visible = false;
            this.txtLogo.Lines = new string[0];
            this.txtLogo.Location = new System.Drawing.Point(301, 73);
            this.txtLogo.MaxLength = 32767;
            this.txtLogo.Name = "txtLogo";
            this.txtLogo.PasswordChar = '\0';
            this.txtLogo.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtLogo.SelectedText = "";
            this.txtLogo.SelectionLength = 0;
            this.txtLogo.SelectionStart = 0;
            this.txtLogo.ShortcutsEnabled = true;
            this.txtLogo.Size = new System.Drawing.Size(150, 23);
            this.txtLogo.TabIndex = 12;
            this.txtLogo.UseSelectable = true;
            this.txtLogo.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtLogo.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblEntradaCajones
            // 
            this.lblEntradaCajones.AutoSize = true;
            this.lblEntradaCajones.Location = new System.Drawing.Point(13, 80);
            this.lblEntradaCajones.Name = "lblEntradaCajones";
            this.lblEntradaCajones.Size = new System.Drawing.Size(64, 19);
            this.lblEntradaCajones.TabIndex = 13;
            this.lblEntradaCajones.Text = "Cajones:*";
            // 
            // nudEntradaCajones
            // 
            this.nudEntradaCajones.BackColor = System.Drawing.Color.White;
            this.nudEntradaCajones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudEntradaCajones.Location = new System.Drawing.Point(83, 76);
            this.nudEntradaCajones.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.nudEntradaCajones.Name = "nudEntradaCajones";
            this.nudEntradaCajones.Size = new System.Drawing.Size(80, 20);
            this.nudEntradaCajones.TabIndex = 14;
            this.nudEntradaCajones.ThousandsSeparator = true;
            this.nudEntradaCajones.ValueChanged += new System.EventHandler(this.nudEntradaCajones_ValueChanged);
            // 
            // lblPesoBruto
            // 
            this.lblPesoBruto.AutoSize = true;
            this.lblPesoBruto.Location = new System.Drawing.Point(714, 86);
            this.lblPesoBruto.Name = "lblPesoBruto";
            this.lblPesoBruto.Size = new System.Drawing.Size(81, 19);
            this.lblPesoBruto.TabIndex = 15;
            this.lblPesoBruto.Text = "Peso Bruto:*";
            // 
            // txtPesoBruto
            // 
            // 
            // 
            // 
            this.txtPesoBruto.CustomButton.Image = null;
            this.txtPesoBruto.CustomButton.Location = new System.Drawing.Point(78, 1);
            this.txtPesoBruto.CustomButton.Name = "";
            this.txtPesoBruto.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtPesoBruto.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtPesoBruto.CustomButton.TabIndex = 1;
            this.txtPesoBruto.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtPesoBruto.CustomButton.UseSelectable = true;
            this.txtPesoBruto.CustomButton.Visible = false;
            this.txtPesoBruto.Lines = new string[0];
            this.txtPesoBruto.Location = new System.Drawing.Point(799, 82);
            this.txtPesoBruto.MaxLength = 32767;
            this.txtPesoBruto.Name = "txtPesoBruto";
            this.txtPesoBruto.PasswordChar = '\0';
            this.txtPesoBruto.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPesoBruto.SelectedText = "";
            this.txtPesoBruto.SelectionLength = 0;
            this.txtPesoBruto.SelectionStart = 0;
            this.txtPesoBruto.ShortcutsEnabled = true;
            this.txtPesoBruto.Size = new System.Drawing.Size(100, 23);
            this.txtPesoBruto.TabIndex = 16;
            this.txtPesoBruto.UseSelectable = true;
            this.txtPesoBruto.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtPesoBruto.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtPesoBruto.TextChanged += new System.EventHandler(this.txtPesoBruto_TextChanged);
            // 
            // lblPesoPicoLargo
            // 
            this.lblPesoPicoLargo.AutoSize = true;
            this.lblPesoPicoLargo.Location = new System.Drawing.Point(13, 156);
            this.lblPesoPicoLargo.Name = "lblPesoPicoLargo";
            this.lblPesoPicoLargo.Size = new System.Drawing.Size(75, 19);
            this.lblPesoPicoLargo.TabIndex = 17;
            this.lblPesoPicoLargo.Text = "Pico Largo:";
            // 
            // txtPesoPicoLargo
            // 
            // 
            // 
            // 
            this.txtPesoPicoLargo.CustomButton.Image = null;
            this.txtPesoPicoLargo.CustomButton.Location = new System.Drawing.Point(78, 1);
            this.txtPesoPicoLargo.CustomButton.Name = "";
            this.txtPesoPicoLargo.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtPesoPicoLargo.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtPesoPicoLargo.CustomButton.TabIndex = 1;
            this.txtPesoPicoLargo.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtPesoPicoLargo.CustomButton.UseSelectable = true;
            this.txtPesoPicoLargo.CustomButton.Visible = false;
            this.txtPesoPicoLargo.Lines = new string[0];
            this.txtPesoPicoLargo.Location = new System.Drawing.Point(93, 152);
            this.txtPesoPicoLargo.MaxLength = 32767;
            this.txtPesoPicoLargo.Name = "txtPesoPicoLargo";
            this.txtPesoPicoLargo.PasswordChar = '\0';
            this.txtPesoPicoLargo.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPesoPicoLargo.SelectedText = "";
            this.txtPesoPicoLargo.SelectionLength = 0;
            this.txtPesoPicoLargo.SelectionStart = 0;
            this.txtPesoPicoLargo.ShortcutsEnabled = true;
            this.txtPesoPicoLargo.Size = new System.Drawing.Size(100, 23);
            this.txtPesoPicoLargo.TabIndex = 18;
            this.txtPesoPicoLargo.UseSelectable = true;
            this.txtPesoPicoLargo.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtPesoPicoLargo.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtPesoPicoLargo.TextChanged += new System.EventHandler(this.txtPesoPicoLargo_TextChanged);
            // 
            // lblPesoTara
            // 
            this.lblPesoTara.AutoSize = true;
            this.lblPesoTara.Location = new System.Drawing.Point(25, 120);
            this.lblPesoTara.Name = "lblPesoTara";
            this.lblPesoTara.Size = new System.Drawing.Size(36, 19);
            this.lblPesoTara.TabIndex = 19;
            this.lblPesoTara.Text = "Tara:";
            // 
            // txtPesoTara
            // 
            // 
            // 
            // 
            this.txtPesoTara.CustomButton.Image = null;
            this.txtPesoTara.CustomButton.Location = new System.Drawing.Point(58, 1);
            this.txtPesoTara.CustomButton.Name = "";
            this.txtPesoTara.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtPesoTara.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtPesoTara.CustomButton.TabIndex = 1;
            this.txtPesoTara.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtPesoTara.CustomButton.UseSelectable = true;
            this.txtPesoTara.CustomButton.Visible = false;
            this.txtPesoTara.Lines = new string[0];
            this.txtPesoTara.Location = new System.Drawing.Point(95, 116);
            this.txtPesoTara.MaxLength = 32767;
            this.txtPesoTara.Name = "txtPesoTara";
            this.txtPesoTara.PasswordChar = '\0';
            this.txtPesoTara.ReadOnly = true;
            this.txtPesoTara.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPesoTara.SelectedText = "";
            this.txtPesoTara.SelectionLength = 0;
            this.txtPesoTara.SelectionStart = 0;
            this.txtPesoTara.ShortcutsEnabled = true;
            this.txtPesoTara.Size = new System.Drawing.Size(80, 23);
            this.txtPesoTara.TabIndex = 20;
            this.txtPesoTara.UseSelectable = true;
            this.txtPesoTara.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtPesoTara.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblPesoNeto
            // 
            this.lblPesoNeto.AutoSize = true;
            this.lblPesoNeto.Location = new System.Drawing.Point(189, 120);
            this.lblPesoNeto.Name = "lblPesoNeto";
            this.lblPesoNeto.Size = new System.Drawing.Size(41, 19);
            this.lblPesoNeto.TabIndex = 21;
            this.lblPesoNeto.Text = "Neto:";
            // 
            // txtPesoNeto
            // 
            // 
            // 
            // 
            this.txtPesoNeto.CustomButton.Image = null;
            this.txtPesoNeto.CustomButton.Location = new System.Drawing.Point(58, 1);
            this.txtPesoNeto.CustomButton.Name = "";
            this.txtPesoNeto.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtPesoNeto.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtPesoNeto.CustomButton.TabIndex = 1;
            this.txtPesoNeto.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtPesoNeto.CustomButton.UseSelectable = true;
            this.txtPesoNeto.CustomButton.Visible = false;
            this.txtPesoNeto.Lines = new string[0];
            this.txtPesoNeto.Location = new System.Drawing.Point(234, 116);
            this.txtPesoNeto.MaxLength = 32767;
            this.txtPesoNeto.Name = "txtPesoNeto";
            this.txtPesoNeto.PasswordChar = '\0';
            this.txtPesoNeto.ReadOnly = true;
            this.txtPesoNeto.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPesoNeto.SelectedText = "";
            this.txtPesoNeto.SelectionLength = 0;
            this.txtPesoNeto.SelectionStart = 0;
            this.txtPesoNeto.ShortcutsEnabled = true;
            this.txtPesoNeto.Size = new System.Drawing.Size(80, 23);
            this.txtPesoNeto.TabIndex = 22;
            this.txtPesoNeto.UseSelectable = true;
            this.txtPesoNeto.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtPesoNeto.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblPesoPromedio
            // 
            this.lblPesoPromedio.AutoSize = true;
            this.lblPesoPromedio.Location = new System.Drawing.Point(320, 120);
            this.lblPesoPromedio.Name = "lblPesoPromedio";
            this.lblPesoPromedio.Size = new System.Drawing.Size(71, 19);
            this.lblPesoPromedio.TabIndex = 23;
            this.lblPesoPromedio.Text = "Promedio:";
            // 
            // txtPesoPromedio
            // 
            // 
            // 
            // 
            this.txtPesoPromedio.CustomButton.Image = null;
            this.txtPesoPromedio.CustomButton.Location = new System.Drawing.Point(58, 1);
            this.txtPesoPromedio.CustomButton.Name = "";
            this.txtPesoPromedio.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtPesoPromedio.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtPesoPromedio.CustomButton.TabIndex = 1;
            this.txtPesoPromedio.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtPesoPromedio.CustomButton.UseSelectable = true;
            this.txtPesoPromedio.CustomButton.Visible = false;
            this.txtPesoPromedio.Lines = new string[0];
            this.txtPesoPromedio.Location = new System.Drawing.Point(395, 116);
            this.txtPesoPromedio.MaxLength = 32767;
            this.txtPesoPromedio.Name = "txtPesoPromedio";
            this.txtPesoPromedio.PasswordChar = '\0';
            this.txtPesoPromedio.ReadOnly = true;
            this.txtPesoPromedio.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPesoPromedio.SelectedText = "";
            this.txtPesoPromedio.SelectionLength = 0;
            this.txtPesoPromedio.SelectionStart = 0;
            this.txtPesoPromedio.ShortcutsEnabled = true;
            this.txtPesoPromedio.Size = new System.Drawing.Size(80, 23);
            this.txtPesoPromedio.TabIndex = 24;
            this.txtPesoPromedio.UseSelectable = true;
            this.txtPesoPromedio.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtPesoPromedio.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblDiferenciaKg
            // 
            this.lblDiferenciaKg.AutoSize = true;
            this.lblDiferenciaKg.Location = new System.Drawing.Point(250, 156);
            this.lblDiferenciaKg.Name = "lblDiferenciaKg";
            this.lblDiferenciaKg.Size = new System.Drawing.Size(30, 19);
            this.lblDiferenciaKg.TabIndex = 25;
            this.lblDiferenciaKg.Text = "Dif.:";
            // 
            // txtDiferenciaKg
            // 
            // 
            // 
            // 
            this.txtDiferenciaKg.CustomButton.Image = null;
            this.txtDiferenciaKg.CustomButton.Location = new System.Drawing.Point(58, 1);
            this.txtDiferenciaKg.CustomButton.Name = "";
            this.txtDiferenciaKg.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtDiferenciaKg.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtDiferenciaKg.CustomButton.TabIndex = 1;
            this.txtDiferenciaKg.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtDiferenciaKg.CustomButton.UseSelectable = true;
            this.txtDiferenciaKg.CustomButton.Visible = false;
            this.txtDiferenciaKg.Lines = new string[0];
            this.txtDiferenciaKg.Location = new System.Drawing.Point(285, 152);
            this.txtDiferenciaKg.MaxLength = 32767;
            this.txtDiferenciaKg.Name = "txtDiferenciaKg";
            this.txtDiferenciaKg.PasswordChar = '\0';
            this.txtDiferenciaKg.ReadOnly = true;
            this.txtDiferenciaKg.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtDiferenciaKg.SelectedText = "";
            this.txtDiferenciaKg.SelectionLength = 0;
            this.txtDiferenciaKg.SelectionStart = 0;
            this.txtDiferenciaKg.ShortcutsEnabled = true;
            this.txtDiferenciaKg.Size = new System.Drawing.Size(80, 23);
            this.txtDiferenciaKg.TabIndex = 26;
            this.txtDiferenciaKg.UseSelectable = true;
            this.txtDiferenciaKg.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtDiferenciaKg.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblTamanio
            // 
            this.lblTamanio.AutoSize = true;
            this.lblTamanio.Location = new System.Drawing.Point(10, 200);
            this.lblTamanio.Name = "lblTamanio";
            this.lblTamanio.Size = new System.Drawing.Size(58, 19);
            this.lblTamanio.TabIndex = 27;
            this.lblTamanio.Text = "Tamaño:";
            // 
            // cmbTamanio
            // 
            this.cmbTamanio.FormattingEnabled = true;
            this.cmbTamanio.ItemHeight = 23;
            this.cmbTamanio.Items.AddRange(new object[] {
            "CANICA",
            "MIXTA",
            "GRANDE"});
            this.cmbTamanio.Location = new System.Drawing.Point(80, 196);
            this.cmbTamanio.Name = "cmbTamanio";
            this.cmbTamanio.Size = new System.Drawing.Size(120, 29);
            this.cmbTamanio.TabIndex = 28;
            this.cmbTamanio.UseSelectable = true;
            // 
            // lblApuro
            // 
            this.lblApuro.AutoSize = true;
            this.lblApuro.Location = new System.Drawing.Point(220, 200);
            this.lblApuro.Name = "lblApuro";
            this.lblApuro.Size = new System.Drawing.Size(49, 19);
            this.lblApuro.TabIndex = 29;
            this.lblApuro.Text = "Apuro:";
            // 
            // nudApuro
            // 
            this.nudApuro.BackColor = System.Drawing.Color.White;
            this.nudApuro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudApuro.Location = new System.Drawing.Point(270, 196);
            this.nudApuro.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudApuro.Name = "nudApuro";
            this.nudApuro.Size = new System.Drawing.Size(50, 20);
            this.nudApuro.TabIndex = 30;
            this.nudApuro.ValueChanged += new System.EventHandler(this.nudApuro_ValueChanged);
            // 
            // lblEtiqueta
            // 
            this.lblEtiqueta.AutoSize = true;
            this.lblEtiqueta.Location = new System.Drawing.Point(340, 200);
            this.lblEtiqueta.Name = "lblEtiqueta";
            this.lblEtiqueta.Size = new System.Drawing.Size(59, 19);
            this.lblEtiqueta.TabIndex = 31;
            this.lblEtiqueta.Text = "Etiqueta:";
            // 
            // txtEtiqueta
            // 
            // 
            // 
            // 
            this.txtEtiqueta.CustomButton.Image = null;
            this.txtEtiqueta.CustomButton.Location = new System.Drawing.Point(78, 1);
            this.txtEtiqueta.CustomButton.Name = "";
            this.txtEtiqueta.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtEtiqueta.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtEtiqueta.CustomButton.TabIndex = 1;
            this.txtEtiqueta.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtEtiqueta.CustomButton.UseSelectable = true;
            this.txtEtiqueta.CustomButton.Visible = false;
            this.txtEtiqueta.Lines = new string[0];
            this.txtEtiqueta.Location = new System.Drawing.Point(410, 196);
            this.txtEtiqueta.MaxLength = 32767;
            this.txtEtiqueta.Name = "txtEtiqueta";
            this.txtEtiqueta.PasswordChar = '\0';
            this.txtEtiqueta.ReadOnly = true;
            this.txtEtiqueta.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtEtiqueta.SelectedText = "";
            this.txtEtiqueta.SelectionLength = 0;
            this.txtEtiqueta.SelectionStart = 0;
            this.txtEtiqueta.ShortcutsEnabled = true;
            this.txtEtiqueta.Size = new System.Drawing.Size(100, 23);
            this.txtEtiqueta.TabIndex = 32;
            this.txtEtiqueta.UseSelectable = true;
            this.txtEtiqueta.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtEtiqueta.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblSemaforo
            // 
            this.lblSemaforo.AutoSize = true;
            this.lblSemaforo.Location = new System.Drawing.Point(530, 200);
            this.lblSemaforo.Name = "lblSemaforo";
            this.lblSemaforo.Size = new System.Drawing.Size(70, 19);
            this.lblSemaforo.TabIndex = 33;
            this.lblSemaforo.Text = "Semáforo:";
            // 
            // cmbSemaforo
            // 
            this.cmbSemaforo.FormattingEnabled = true;
            this.cmbSemaforo.ItemHeight = 23;
            this.cmbSemaforo.Items.AddRange(new object[] {
            "EN ESPERA DE ANALISIS",
            "NARANJA",
            "AMARILLO",
            "ROJO"});
            this.cmbSemaforo.Location = new System.Drawing.Point(605, 196);
            this.cmbSemaforo.Name = "cmbSemaforo";
            this.cmbSemaforo.Size = new System.Drawing.Size(205, 29);
            this.cmbSemaforo.TabIndex = 34;
            this.cmbSemaforo.UseSelectable = true;
            // 
            // lblSugerencia
            // 
            this.lblSugerencia.AutoSize = true;
            this.lblSugerencia.Location = new System.Drawing.Point(10, 240);
            this.lblSugerencia.Name = "lblSugerencia";
            this.lblSugerencia.Size = new System.Drawing.Size(120, 19);
            this.lblSugerencia.TabIndex = 35;
            this.lblSugerencia.Text = "Sugerencia a Prod:";
            // 
            // cmbSugerencia
            // 
            this.cmbSugerencia.FormattingEnabled = true;
            this.cmbSugerencia.ItemHeight = 23;
            this.cmbSugerencia.Items.AddRange(new object[] {
            "Pelonado",
            "Descorazonado",
            "Polvo",
            "Hojuela",
            "No aplica"});
            this.cmbSugerencia.Location = new System.Drawing.Point(136, 231);
            this.cmbSugerencia.Name = "cmbSugerencia";
            this.cmbSugerencia.Size = new System.Drawing.Size(149, 29);
            this.cmbSugerencia.TabIndex = 36;
            this.cmbSugerencia.UseSelectable = true;
            // 
            // lblNombreChofer
            // 
            this.lblNombreChofer.AutoSize = true;
            this.lblNombreChofer.Location = new System.Drawing.Point(386, 156);
            this.lblNombreChofer.Name = "lblNombreChofer";
            this.lblNombreChofer.Size = new System.Drawing.Size(53, 19);
            this.lblNombreChofer.TabIndex = 37;
            this.lblNombreChofer.Text = "Chofer:";
            // 
            // txtNombreChofer
            // 
            // 
            // 
            // 
            this.txtNombreChofer.CustomButton.Image = null;
            this.txtNombreChofer.CustomButton.Location = new System.Drawing.Point(128, 1);
            this.txtNombreChofer.CustomButton.Name = "";
            this.txtNombreChofer.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtNombreChofer.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtNombreChofer.CustomButton.TabIndex = 1;
            this.txtNombreChofer.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtNombreChofer.CustomButton.UseSelectable = true;
            this.txtNombreChofer.CustomButton.Visible = false;
            this.txtNombreChofer.Lines = new string[0];
            this.txtNombreChofer.Location = new System.Drawing.Point(446, 152);
            this.txtNombreChofer.MaxLength = 32767;
            this.txtNombreChofer.Name = "txtNombreChofer";
            this.txtNombreChofer.PasswordChar = '\0';
            this.txtNombreChofer.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtNombreChofer.SelectedText = "";
            this.txtNombreChofer.SelectionLength = 0;
            this.txtNombreChofer.SelectionStart = 0;
            this.txtNombreChofer.ShortcutsEnabled = true;
            this.txtNombreChofer.Size = new System.Drawing.Size(150, 23);
            this.txtNombreChofer.TabIndex = 38;
            this.txtNombreChofer.UseSelectable = true;
            this.txtNombreChofer.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtNombreChofer.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblProcedencia
            // 
            this.lblProcedencia.AutoSize = true;
            this.lblProcedencia.Location = new System.Drawing.Point(643, 156);
            this.lblProcedencia.Name = "lblProcedencia";
            this.lblProcedencia.Size = new System.Drawing.Size(84, 19);
            this.lblProcedencia.TabIndex = 39;
            this.lblProcedencia.Text = "Procedencia:";
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.AutoSize = true;
            this.lblUbicacion.Location = new System.Drawing.Point(10, 280);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(75, 19);
            this.lblUbicacion.TabIndex = 41;
            this.lblUbicacion.Text = "Ubicación:*";
            // 
            // cmbUbicacion
            // 
            this.cmbUbicacion.FormattingEnabled = true;
            this.cmbUbicacion.ItemHeight = 23;
            this.cmbUbicacion.Location = new System.Drawing.Point(85, 276);
            this.cmbUbicacion.Name = "cmbUbicacion";
            this.cmbUbicacion.Size = new System.Drawing.Size(200, 29);
            this.cmbUbicacion.TabIndex = 42;
            this.cmbUbicacion.UseSelectable = true;
            this.cmbUbicacion.SelectedIndexChanged += new System.EventHandler(this.cmbUbicacion_SelectedIndexChanged);
            // 
            // lblTipoAlmacenamiento
            // 
            this.lblTipoAlmacenamiento.AutoSize = true;
            this.lblTipoAlmacenamiento.Location = new System.Drawing.Point(305, 280);
            this.lblTipoAlmacenamiento.Name = "lblTipoAlmacenamiento";
            this.lblTipoAlmacenamiento.Size = new System.Drawing.Size(111, 19);
            this.lblTipoAlmacenamiento.TabIndex = 43;
            this.lblTipoAlmacenamiento.Text = "Almacenamiento:";
            this.lblTipoAlmacenamiento.Visible = false;
            // 
            // cmbTipoAlmacenamiento
            // 
            this.cmbTipoAlmacenamiento.FormattingEnabled = true;
            this.cmbTipoAlmacenamiento.ItemHeight = 23;
            this.cmbTipoAlmacenamiento.Items.AddRange(new object[] {
            "ATMOSFERA",
            "CONVENCIONAL"});
            this.cmbTipoAlmacenamiento.Location = new System.Drawing.Point(420, 276);
            this.cmbTipoAlmacenamiento.Name = "cmbTipoAlmacenamiento";
            this.cmbTipoAlmacenamiento.Size = new System.Drawing.Size(199, 29);
            this.cmbTipoAlmacenamiento.TabIndex = 44;
            this.cmbTipoAlmacenamiento.UseSelectable = true;
            this.cmbTipoAlmacenamiento.Visible = false;
            // 
            // lblCosto
            // 
            this.lblCosto.AutoSize = true;
            this.lblCosto.Location = new System.Drawing.Point(723, 120);
            this.lblCosto.Name = "lblCosto";
            this.lblCosto.Size = new System.Drawing.Size(46, 19);
            this.lblCosto.TabIndex = 45;
            this.lblCosto.Text = "Costo:";
            // 
            // txtCosto
            // 
            // 
            // 
            // 
            this.txtCosto.CustomButton.Image = null;
            this.txtCosto.CustomButton.Location = new System.Drawing.Point(78, 1);
            this.txtCosto.CustomButton.Name = "";
            this.txtCosto.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtCosto.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtCosto.CustomButton.TabIndex = 1;
            this.txtCosto.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtCosto.CustomButton.UseSelectable = true;
            this.txtCosto.CustomButton.Visible = false;
            this.txtCosto.Lines = new string[0];
            this.txtCosto.Location = new System.Drawing.Point(778, 116);
            this.txtCosto.MaxLength = 32767;
            this.txtCosto.Name = "txtCosto";
            this.txtCosto.PasswordChar = '\0';
            this.txtCosto.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtCosto.SelectedText = "";
            this.txtCosto.SelectionLength = 0;
            this.txtCosto.SelectionStart = 0;
            this.txtCosto.ShortcutsEnabled = true;
            this.txtCosto.Size = new System.Drawing.Size(100, 23);
            this.txtCosto.TabIndex = 46;
            this.txtCosto.UseSelectable = true;
            this.txtCosto.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtCosto.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblDiasCamara
            // 
            this.lblDiasCamara.AutoSize = true;
            this.lblDiasCamara.Location = new System.Drawing.Point(514, 116);
            this.lblDiasCamara.Name = "lblDiasCamara";
            this.lblDiasCamara.Size = new System.Drawing.Size(105, 19);
            this.lblDiasCamara.TabIndex = 47;
            this.lblDiasCamara.Text = "Días en Cámara:";
            // 
            // txtDiasCamara
            // 
            // 
            // 
            // 
            this.txtDiasCamara.CustomButton.Image = null;
            this.txtDiasCamara.CustomButton.Location = new System.Drawing.Point(38, 1);
            this.txtDiasCamara.CustomButton.Name = "";
            this.txtDiasCamara.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtDiasCamara.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtDiasCamara.CustomButton.TabIndex = 1;
            this.txtDiasCamara.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtDiasCamara.CustomButton.UseSelectable = true;
            this.txtDiasCamara.CustomButton.Visible = false;
            this.txtDiasCamara.Lines = new string[0];
            this.txtDiasCamara.Location = new System.Drawing.Point(625, 112);
            this.txtDiasCamara.MaxLength = 32767;
            this.txtDiasCamara.Name = "txtDiasCamara";
            this.txtDiasCamara.PasswordChar = '\0';
            this.txtDiasCamara.ReadOnly = true;
            this.txtDiasCamara.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtDiasCamara.SelectedText = "";
            this.txtDiasCamara.SelectionLength = 0;
            this.txtDiasCamara.SelectionStart = 0;
            this.txtDiasCamara.ShortcutsEnabled = true;
            this.txtDiasCamara.Size = new System.Drawing.Size(60, 23);
            this.txtDiasCamara.TabIndex = 48;
            this.txtDiasCamara.UseSelectable = true;
            this.txtDiasCamara.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtDiasCamara.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(800, 316);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(100, 25);
            this.btnCalcular.TabIndex = 49;
            this.btnCalcular.Text = "🧮 Calcular";
            this.btnCalcular.UseSelectable = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(10, 360);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(98, 19);
            this.lblObservaciones.TabIndex = 50;
            this.lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            // 
            // 
            // 
            this.txtObservaciones.CustomButton.Image = null;
            this.txtObservaciones.CustomButton.Location = new System.Drawing.Point(278, 1);
            this.txtObservaciones.CustomButton.Name = "";
            this.txtObservaciones.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtObservaciones.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtObservaciones.CustomButton.TabIndex = 1;
            this.txtObservaciones.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtObservaciones.CustomButton.UseSelectable = true;
            this.txtObservaciones.CustomButton.Visible = false;
            this.txtObservaciones.Lines = new string[0];
            this.txtObservaciones.Location = new System.Drawing.Point(110, 356);
            this.txtObservaciones.MaxLength = 32767;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.PasswordChar = '\0';
            this.txtObservaciones.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtObservaciones.SelectedText = "";
            this.txtObservaciones.SelectionLength = 0;
            this.txtObservaciones.SelectionStart = 0;
            this.txtObservaciones.ShortcutsEnabled = true;
            this.txtObservaciones.Size = new System.Drawing.Size(300, 23);
            this.txtObservaciones.TabIndex = 51;
            this.txtObservaciones.UseSelectable = true;
            this.txtObservaciones.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtObservaciones.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(680, 356);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(100, 30);
            this.btnGuardar.TabIndex = 52;
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.UseSelectable = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(790, 356);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(100, 30);
            this.btnCancelar.TabIndex = 53;
            this.btnCancelar.Text = "❌ Cancelar";
            this.btnCancelar.UseSelectable = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // panelBotones
            // 
            this.panelBotones.BackColor = System.Drawing.Color.White;
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotones.Location = new System.Drawing.Point(10, 720);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.Size = new System.Drawing.Size(1000, 10);
            this.panelBotones.TabIndex = 3;
            // 
            // cmbProcedencia
            // 
            this.cmbProcedencia.FormattingEnabled = true;
            this.cmbProcedencia.ItemHeight = 23;
            this.cmbProcedencia.Location = new System.Drawing.Point(733, 152);
            this.cmbProcedencia.Name = "cmbProcedencia";
            this.cmbProcedencia.Size = new System.Drawing.Size(205, 29);
            this.cmbProcedencia.TabIndex = 54;
            this.cmbProcedencia.UseSelectable = true;
            // 
            // MateriaPrimaEntradaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 820);
            this.Controls.Add(this.panelPrincipal);
            this.Name = "MateriaPrimaEntradaForm";
            this.Text = "📦 Entrada de Materia Prima";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MateriaPrimaEntradaForm_FormClosing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MateriaPrimaEntradaForm_KeyDown);
            this.panelPrincipal.ResumeLayout(false);
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            this.panelGrid.ResumeLayout(false);
            this.panelGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEntradas)).EndInit();
            this.panelCampos.ResumeLayout(false);
            this.panelCampos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEntradaCajones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudApuro)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        // ================================================================
        // DECLARACIÓN DE VARIABLES
        // ================================================================

        // Paneles
        private System.Windows.Forms.Panel panelPrincipal;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Panel panelCampos;
        private System.Windows.Forms.Panel panelBotones;

        // Filtros
        private MetroFramework.Controls.MetroLabel lblTituloFiltros;
        private MetroFramework.Controls.MetroLabel lblBuscar;
        private MetroFramework.Controls.MetroTextBox txtBuscar;
        private MetroFramework.Controls.MetroButton btnFiltrar;
        private MetroFramework.Controls.MetroButton btnLimpiarFiltros;

        // Grid
        private MetroFramework.Controls.MetroGrid gridEntradas;
        private MetroFramework.Controls.MetroLabel lblTotalRegistros;
        private MetroFramework.Controls.MetroButton btnNuevo;
        private MetroFramework.Controls.MetroButton btnEditar;
        private MetroFramework.Controls.MetroButton btnEliminar;
        private MetroFramework.Controls.MetroButton btnExportarExcel;
        private MetroFramework.Controls.MetroButton btnRefrescar;

        // Título
        private MetroFramework.Controls.MetroLabel lblTituloDatos;

        // FILA 1 (Y=35)
        private MetroFramework.Controls.MetroLabel lblFecha;
        private MetroFramework.Controls.MetroDateTime dtpFechaEntrada;
        private MetroFramework.Controls.MetroLabel lblLote;
        private MetroFramework.Controls.MetroTextBox txtLote;
        private MetroFramework.Controls.MetroLabel lblProductor;
        private MetroFramework.Controls.MetroComboBox cmbProductor;

        // FILA 2 (Y=75)
        private MetroFramework.Controls.MetroLabel lblVariedad;
        private MetroFramework.Controls.MetroComboBox cmbVariedad;
        private MetroFramework.Controls.MetroLabel lblTrailer;
        private MetroFramework.Controls.MetroTextBox txtTrailer;
        private MetroFramework.Controls.MetroLabel lblLogo;
        private MetroFramework.Controls.MetroTextBox txtLogo;

        // FILA 3 (Y=115)
        private MetroFramework.Controls.MetroLabel lblEntradaCajones;
        private System.Windows.Forms.NumericUpDown nudEntradaCajones;
        private MetroFramework.Controls.MetroLabel lblPesoBruto;
        private MetroFramework.Controls.MetroTextBox txtPesoBruto;
        private MetroFramework.Controls.MetroLabel lblPesoPicoLargo;
        private MetroFramework.Controls.MetroTextBox txtPesoPicoLargo;

        // FILA 4 (Y=155) - Calculados
        private MetroFramework.Controls.MetroLabel lblPesoTara;
        private MetroFramework.Controls.MetroTextBox txtPesoTara;
        private MetroFramework.Controls.MetroLabel lblPesoNeto;
        private MetroFramework.Controls.MetroTextBox txtPesoNeto;
        private MetroFramework.Controls.MetroLabel lblPesoPromedio;
        private MetroFramework.Controls.MetroTextBox txtPesoPromedio;
        private MetroFramework.Controls.MetroLabel lblDiferenciaKg;
        private MetroFramework.Controls.MetroTextBox txtDiferenciaKg;

        // FILA 5 (Y=195)
        private MetroFramework.Controls.MetroLabel lblTamanio;
        private MetroFramework.Controls.MetroComboBox cmbTamanio;
        private MetroFramework.Controls.MetroLabel lblApuro;
        private System.Windows.Forms.NumericUpDown nudApuro;
        private MetroFramework.Controls.MetroLabel lblEtiqueta;
        private MetroFramework.Controls.MetroTextBox txtEtiqueta;
        private MetroFramework.Controls.MetroLabel lblSemaforo;
        private MetroFramework.Controls.MetroComboBox cmbSemaforo;

        // FILA 6 (Y=235)
        private MetroFramework.Controls.MetroLabel lblSugerencia;
        private MetroFramework.Controls.MetroComboBox cmbSugerencia;
        private MetroFramework.Controls.MetroLabel lblNombreChofer;
        private MetroFramework.Controls.MetroTextBox txtNombreChofer;
        private MetroFramework.Controls.MetroLabel lblProcedencia;

        // FILA 7 (Y=275)
        private MetroFramework.Controls.MetroLabel lblUbicacion;
        private MetroFramework.Controls.MetroComboBox cmbUbicacion;
        private MetroFramework.Controls.MetroLabel lblTipoAlmacenamiento;
        private MetroFramework.Controls.MetroComboBox cmbTipoAlmacenamiento;
        private MetroFramework.Controls.MetroLabel lblCosto;
        private MetroFramework.Controls.MetroTextBox txtCosto;

        // FILA 8 (Y=315)
        private MetroFramework.Controls.MetroLabel lblDiasCamara;
        private MetroFramework.Controls.MetroTextBox txtDiasCamara;
        private MetroFramework.Controls.MetroButton btnCalcular;

        // FILA 9 (Y=355)
        private MetroFramework.Controls.MetroLabel lblObservaciones;
        private MetroFramework.Controls.MetroTextBox txtObservaciones;
        private MetroFramework.Controls.MetroButton btnGuardar;
        private MetroFramework.Controls.MetroButton btnCancelar;
        private MetroFramework.Controls.MetroComboBox cmbProcedencia;
    }
}