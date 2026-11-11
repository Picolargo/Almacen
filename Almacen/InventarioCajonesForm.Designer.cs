using System.Windows.Forms;

namespace Almacen
{
    partial class InventarioCajonesForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition2 = new Telerik.WinControls.UI.TableViewDefinition();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelSuperior = new System.Windows.Forms.Panel();
            this.btn_excel_camaras_estibado = new MetroFramework.Controls.MetroButton();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnExportarExcel_resumen = new MetroFramework.Controls.MetroButton();
            this.btn_close = new System.Windows.Forms.Button();
            this.lblTotalRegistros = new MetroFramework.Controls.MetroLabel();
            this.txtBuscar = new MetroFramework.Controls.MetroTextBox();
            this.btnExportarExcel = new MetroFramework.Controls.MetroButton();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.gridMovimientos = new MetroFramework.Controls.MetroGrid();
            this.panelInferior = new System.Windows.Forms.Panel();
            this.panelSalida = new System.Windows.Forms.Panel();
            this.lbl_fecha_salida = new MetroFramework.Controls.MetroLabel();
            this.dtp_fecha_salida = new System.Windows.Forms.DateTimePicker();
            this.lbl_chofer_salida = new MetroFramework.Controls.MetroLabel();
            this.cbChoferSalida = new System.Windows.Forms.ComboBox();
            this.lbl_productor_salida = new MetroFramework.Controls.MetroLabel();
            this.cbProductorSalida = new System.Windows.Forms.ComboBox();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.lblInfoSalida = new MetroFramework.Controls.MetroLabel();
            this.MultiColumnCbLogoSegundo = new Telerik.WinControls.UI.RadMultiColumnComboBox();
            this.cmbTipoSalida = new MetroFramework.Controls.MetroComboBox();
            this.lblTituloSalida = new MetroFramework.Controls.MetroLabel();
            this.lblEntradasDisponibles = new MetroFramework.Controls.MetroLabel();
            this.gridEntradasDisponibles = new MetroFramework.Controls.MetroGrid();
            this.btnSeleccionarEntrada = new System.Windows.Forms.Button();
            this.lblEntradaSeleccionada = new MetroFramework.Controls.MetroLabel();
            this.txtFolioSalida = new MetroFramework.Controls.MetroTextBox();
            this.lblCantidadSalida = new MetroFramework.Controls.MetroLabel();
            this.nudCantidadSalida = new System.Windows.Forms.NumericUpDown();
            this.txtObservacionesSalida = new MetroFramework.Controls.MetroTextBox();
            this.btnRegistrarSalida = new System.Windows.Forms.Button();
            this.panelEntrada = new System.Windows.Forms.Panel();
            this.lbl_ubicacion = new MetroFramework.Controls.MetroLabel();
            this.cmbUbicacion = new System.Windows.Forms.ComboBox();
            this.CbLogoEntrada = new System.Windows.Forms.ComboBox();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.CbbProcedenciaEntrada = new System.Windows.Forms.ComboBox();
            this.CbbDestinoEntrada = new System.Windows.Forms.ComboBox();
            this.lblTituloEntrada = new MetroFramework.Controls.MetroLabel();
            this.lblFechaEntrada = new MetroFramework.Controls.MetroLabel();
            this.dtpFechaEntrada = new System.Windows.Forms.DateTimePicker();
            this.txtFolioEntrada = new MetroFramework.Controls.MetroTextBox();
            this.cmbProductorEntrada = new MetroFramework.Controls.MetroComboBox();
            this.cmbTipoEntrada = new MetroFramework.Controls.MetroComboBox();
            this.cmbAlmacenamientoEntrada = new MetroFramework.Controls.MetroComboBox();
            this.lblLogoEntrada = new MetroFramework.Controls.MetroLabel();
            this.cmbVariedadEntrada = new MetroFramework.Controls.MetroComboBox();
            this.cmbChoferEntrada = new MetroFramework.Controls.MetroComboBox();
            this.lblCantidadEntrada = new MetroFramework.Controls.MetroLabel();
            this.nudCantidadEntrada = new System.Windows.Forms.NumericUpDown();
            this.txtObservacionesEntrada = new MetroFramework.Controls.MetroTextBox();
            this.btnRegistrarEntrada = new System.Windows.Forms.Button();
            this.txtBuscar_entrada = new MetroFramework.Controls.MetroTextBox();
            this.panelSuperior.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMovimientos)).BeginInit();
            this.panelInferior.SuspendLayout();
            this.panelSalida.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MultiColumnCbLogoSegundo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MultiColumnCbLogoSegundo.EditorControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MultiColumnCbLogoSegundo.EditorControl.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridEntradasDisponibles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadSalida)).BeginInit();
            this.panelEntrada.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadEntrada)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSuperior
            // 
            this.panelSuperior.Controls.Add(this.btn_excel_camaras_estibado);
            this.panelSuperior.Controls.Add(this.btnEditar);
            this.panelSuperior.Controls.Add(this.btnExportarExcel_resumen);
            this.panelSuperior.Controls.Add(this.btn_close);
            this.panelSuperior.Controls.Add(this.lblTotalRegistros);
            this.panelSuperior.Controls.Add(this.txtBuscar);
            this.panelSuperior.Controls.Add(this.btnExportarExcel);
            this.panelSuperior.Controls.Add(this.btnLimpiar);
            this.panelSuperior.Controls.Add(this.btnEliminar);
            this.panelSuperior.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSuperior.Location = new System.Drawing.Point(20, 60);
            this.panelSuperior.Name = "panelSuperior";
            this.panelSuperior.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.panelSuperior.Size = new System.Drawing.Size(1360, 50);
            this.panelSuperior.TabIndex = 2;
            // 
            // btn_excel_camaras_estibado
            // 
            this.btn_excel_camaras_estibado.Location = new System.Drawing.Point(776, 8);
            this.btn_excel_camaras_estibado.Name = "btn_excel_camaras_estibado";
            this.btn_excel_camaras_estibado.Size = new System.Drawing.Size(138, 30);
            this.btn_excel_camaras_estibado.TabIndex = 10;
            this.btn_excel_camaras_estibado.Text = "📊 Ord. Prod. x Cámara";
            this.btn_excel_camaras_estibado.UseSelectable = true;
            this.btn_excel_camaras_estibado.Click += new System.EventHandler(this.btn_excel_camaras_estibado_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Enabled = false;
            this.btnEditar.Location = new System.Drawing.Point(1060, 11);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(100, 30);
            this.btnEditar.TabIndex = 9;
            this.btnEditar.Text = "Editar";
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnExportarExcel_resumen
            // 
            this.btnExportarExcel_resumen.Location = new System.Drawing.Point(660, 8);
            this.btnExportarExcel_resumen.Name = "btnExportarExcel_resumen";
            this.btnExportarExcel_resumen.Size = new System.Drawing.Size(110, 30);
            this.btnExportarExcel_resumen.TabIndex = 8;
            this.btnExportarExcel_resumen.Text = "📊 Excel Resumen";
            this.btnExportarExcel_resumen.UseSelectable = true;
            this.btnExportarExcel_resumen.Click += new System.EventHandler(this.btnExportarExcel_resumen_Click);
            // 
            // btn_close
            // 
            this.btn_close.Image = global::Almacen.Properties.Resources.letter_x_16083454;
            this.btn_close.Location = new System.Drawing.Point(1289, 5);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(41, 37);
            this.btn_close.TabIndex = 7;
            this.btn_close.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // lblTotalRegistros
            // 
            this.lblTotalRegistros.AutoSize = true;
            this.lblTotalRegistros.Location = new System.Drawing.Point(10, 15);
            this.lblTotalRegistros.Name = "lblTotalRegistros";
            this.lblTotalRegistros.Size = new System.Drawing.Size(104, 19);
            this.lblTotalRegistros.TabIndex = 0;
            this.lblTotalRegistros.Text = "Total: 0 registros";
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
            this.txtBuscar.Location = new System.Drawing.Point(244, 11);
            this.txtBuscar.MaxLength = 32767;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.PasswordChar = '\0';
            this.txtBuscar.PromptText = "Buscar...";
            this.txtBuscar.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBuscar.SelectedText = "";
            this.txtBuscar.SelectionLength = 0;
            this.txtBuscar.SelectionStart = 0;
            this.txtBuscar.ShortcutsEnabled = true;
            this.txtBuscar.Size = new System.Drawing.Size(250, 23);
            this.txtBuscar.TabIndex = 1;
            this.txtBuscar.UseSelectable = true;
            this.txtBuscar.WaterMark = "Buscar...";
            this.txtBuscar.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtBuscar.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.Location = new System.Drawing.Point(518, 8);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(136, 30);
            this.btnExportarExcel.TabIndex = 2;
            this.btnExportarExcel.Text = "📊 Excel Movimientos";
            this.btnExportarExcel.UseSelectable = true;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(944, 11);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(110, 30);
            this.btnLimpiar.TabIndex = 3;
            this.btnLimpiar.Text = "🧹 Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Enabled = false;
            this.btnEliminar.Location = new System.Drawing.Point(1166, 11);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(100, 30);
            this.btnEliminar.TabIndex = 6;
            this.btnEliminar.Text = "🗑️ Eliminar";
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.gridMovimientos);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelGrid.Location = new System.Drawing.Point(20, 110);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(10);
            this.panelGrid.Size = new System.Drawing.Size(1360, 230);
            this.panelGrid.TabIndex = 1;
            // 
            // gridMovimientos
            // 
            this.gridMovimientos.AllowUserToResizeRows = false;
            this.gridMovimientos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridMovimientos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridMovimientos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridMovimientos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMovimientos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridMovimientos.DefaultCellStyle = dataGridViewCellStyle8;
            this.gridMovimientos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMovimientos.EnableHeadersVisualStyles = false;
            this.gridMovimientos.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridMovimientos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridMovimientos.Location = new System.Drawing.Point(10, 10);
            this.gridMovimientos.Name = "gridMovimientos";
            this.gridMovimientos.ReadOnly = true;
            this.gridMovimientos.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMovimientos.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.gridMovimientos.RowHeadersVisible = false;
            this.gridMovimientos.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridMovimientos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridMovimientos.Size = new System.Drawing.Size(1340, 210);
            this.gridMovimientos.TabIndex = 0;
            this.gridMovimientos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridMovimientos_CellClick);
            // 
            // panelInferior
            // 
            this.panelInferior.AutoScroll = true;
            this.panelInferior.Controls.Add(this.panelSalida);
            this.panelInferior.Controls.Add(this.panelEntrada);
            this.panelInferior.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelInferior.Location = new System.Drawing.Point(20, 340);
            this.panelInferior.Name = "panelInferior";
            this.panelInferior.Padding = new System.Windows.Forms.Padding(10);
            this.panelInferior.Size = new System.Drawing.Size(1360, 490);
            this.panelInferior.TabIndex = 0;
            // 
            // panelSalida
            // 
            this.panelSalida.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(240)))));
            this.panelSalida.Controls.Add(this.txtBuscar_entrada);
            this.panelSalida.Controls.Add(this.lbl_fecha_salida);
            this.panelSalida.Controls.Add(this.dtp_fecha_salida);
            this.panelSalida.Controls.Add(this.lbl_chofer_salida);
            this.panelSalida.Controls.Add(this.cbChoferSalida);
            this.panelSalida.Controls.Add(this.lbl_productor_salida);
            this.panelSalida.Controls.Add(this.cbProductorSalida);
            this.panelSalida.Controls.Add(this.metroLabel1);
            this.panelSalida.Controls.Add(this.lblInfoSalida);
            this.panelSalida.Controls.Add(this.MultiColumnCbLogoSegundo);
            this.panelSalida.Controls.Add(this.cmbTipoSalida);
            this.panelSalida.Controls.Add(this.lblTituloSalida);
            this.panelSalida.Controls.Add(this.lblEntradasDisponibles);
            this.panelSalida.Controls.Add(this.gridEntradasDisponibles);
            this.panelSalida.Controls.Add(this.btnSeleccionarEntrada);
            this.panelSalida.Controls.Add(this.lblEntradaSeleccionada);
            this.panelSalida.Controls.Add(this.txtFolioSalida);
            this.panelSalida.Controls.Add(this.lblCantidadSalida);
            this.panelSalida.Controls.Add(this.nudCantidadSalida);
            this.panelSalida.Controls.Add(this.txtObservacionesSalida);
            this.panelSalida.Controls.Add(this.btnRegistrarSalida);
            this.panelSalida.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSalida.Location = new System.Drawing.Point(610, 10);
            this.panelSalida.Name = "panelSalida";
            this.panelSalida.Padding = new System.Windows.Forms.Padding(10);
            this.panelSalida.Size = new System.Drawing.Size(740, 470);
            this.panelSalida.TabIndex = 0;
            // 
            // lbl_fecha_salida
            // 
            this.lbl_fecha_salida.AutoSize = true;
            this.lbl_fecha_salida.Location = new System.Drawing.Point(296, 355);
            this.lbl_fecha_salida.Name = "lbl_fecha_salida";
            this.lbl_fecha_salida.Size = new System.Drawing.Size(46, 19);
            this.lbl_fecha_salida.TabIndex = 34;
            this.lbl_fecha_salida.Text = "Fecha:";
            this.lbl_fecha_salida.UseCustomBackColor = true;
            this.lbl_fecha_salida.UseCustomForeColor = true;
            this.lbl_fecha_salida.UseStyleColors = true;
            // 
            // dtp_fecha_salida
            // 
            this.dtp_fecha_salida.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_fecha_salida.Location = new System.Drawing.Point(296, 377);
            this.dtp_fecha_salida.Name = "dtp_fecha_salida";
            this.dtp_fecha_salida.Size = new System.Drawing.Size(120, 20);
            this.dtp_fecha_salida.TabIndex = 33;
            // 
            // lbl_chofer_salida
            // 
            this.lbl_chofer_salida.AutoSize = true;
            this.lbl_chofer_salida.Location = new System.Drawing.Point(350, 307);
            this.lbl_chofer_salida.Name = "lbl_chofer_salida";
            this.lbl_chofer_salida.Size = new System.Drawing.Size(53, 19);
            this.lbl_chofer_salida.TabIndex = 32;
            this.lbl_chofer_salida.Text = "Chofer:";
            this.lbl_chofer_salida.UseCustomBackColor = true;
            this.lbl_chofer_salida.UseCustomForeColor = true;
            this.lbl_chofer_salida.UseStyleColors = true;
            // 
            // cbChoferSalida
            // 
            this.cbChoferSalida.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbChoferSalida.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbChoferSalida.FormattingEnabled = true;
            this.cbChoferSalida.Items.AddRange(new object[] {
            "Cuauhtemoc",
            "Chihuahua",
            "Guerrero"});
            this.cbChoferSalida.Location = new System.Drawing.Point(350, 329);
            this.cbChoferSalida.Name = "cbChoferSalida";
            this.cbChoferSalida.Size = new System.Drawing.Size(200, 21);
            this.cbChoferSalida.TabIndex = 31;
            // 
            // lbl_productor_salida
            // 
            this.lbl_productor_salida.AutoSize = true;
            this.lbl_productor_salida.Location = new System.Drawing.Point(437, 355);
            this.lbl_productor_salida.Name = "lbl_productor_salida";
            this.lbl_productor_salida.Size = new System.Drawing.Size(72, 19);
            this.lbl_productor_salida.TabIndex = 30;
            this.lbl_productor_salida.Text = "Productor:";
            this.lbl_productor_salida.UseCustomBackColor = true;
            this.lbl_productor_salida.UseCustomForeColor = true;
            this.lbl_productor_salida.UseStyleColors = true;
            // 
            // cbProductorSalida
            // 
            this.cbProductorSalida.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbProductorSalida.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbProductorSalida.FormattingEnabled = true;
            this.cbProductorSalida.Location = new System.Drawing.Point(437, 377);
            this.cbProductorSalida.Name = "cbProductorSalida";
            this.cbProductorSalida.Size = new System.Drawing.Size(250, 21);
            this.cbProductorSalida.TabIndex = 29;
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.Location = new System.Drawing.Point(13, 307);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(42, 19);
            this.metroLabel1.TabIndex = 22;
            this.metroLabel1.Text = "Logo:";
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            this.metroLabel1.UseStyleColors = true;
            // 
            // lblInfoSalida
            // 
            this.lblInfoSalida.AutoSize = true;
            this.lblInfoSalida.FontSize = MetroFramework.MetroLabelSize.Small;
            this.lblInfoSalida.Location = new System.Drawing.Point(13, 89);
            this.lblInfoSalida.Name = "lblInfoSalida";
            this.lblInfoSalida.Size = new System.Drawing.Size(10, 15);
            this.lblInfoSalida.TabIndex = 21;
            this.lblInfoSalida.Text = " ";
            this.lblInfoSalida.UseCustomBackColor = true;
            this.lblInfoSalida.UseCustomForeColor = true;
            this.lblInfoSalida.UseStyleColors = true;
            this.lblInfoSalida.Visible = false;
            // 
            // MultiColumnCbLogoSegundo
            // 
            this.MultiColumnCbLogoSegundo.AutoSizeDropDownHeight = true;
            this.MultiColumnCbLogoSegundo.AutoSizeDropDownToBestFit = true;
            // 
            // MultiColumnCbLogoSegundo.NestedRadGridView
            // 
            this.MultiColumnCbLogoSegundo.EditorControl.BackColor = System.Drawing.SystemColors.Window;
            this.MultiColumnCbLogoSegundo.EditorControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MultiColumnCbLogoSegundo.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText;
            this.MultiColumnCbLogoSegundo.EditorControl.Location = new System.Drawing.Point(0, 0);
            // 
            // 
            // 
            this.MultiColumnCbLogoSegundo.EditorControl.MasterTemplate.AllowAddNewRow = false;
            this.MultiColumnCbLogoSegundo.EditorControl.MasterTemplate.AllowCellContextMenu = false;
            this.MultiColumnCbLogoSegundo.EditorControl.MasterTemplate.AllowColumnChooser = false;
            this.MultiColumnCbLogoSegundo.EditorControl.MasterTemplate.EnableGrouping = false;
            this.MultiColumnCbLogoSegundo.EditorControl.MasterTemplate.ShowFilteringRow = false;
            this.MultiColumnCbLogoSegundo.EditorControl.MasterTemplate.ViewDefinition = tableViewDefinition2;
            this.MultiColumnCbLogoSegundo.EditorControl.Name = "NestedRadGridView";
            this.MultiColumnCbLogoSegundo.EditorControl.ReadOnly = true;
            this.MultiColumnCbLogoSegundo.EditorControl.ShowGroupPanel = false;
            this.MultiColumnCbLogoSegundo.EditorControl.Size = new System.Drawing.Size(240, 150);
            this.MultiColumnCbLogoSegundo.EditorControl.TabIndex = 0;
            this.MultiColumnCbLogoSegundo.Enabled = false;
            this.MultiColumnCbLogoSegundo.Location = new System.Drawing.Point(13, 329);
            this.MultiColumnCbLogoSegundo.Name = "MultiColumnCbLogoSegundo";
            this.MultiColumnCbLogoSegundo.Size = new System.Drawing.Size(151, 20);
            this.MultiColumnCbLogoSegundo.TabIndex = 20;
            this.MultiColumnCbLogoSegundo.TabStop = false;
            this.MultiColumnCbLogoSegundo.SelectedIndexChanged += new System.EventHandler(this.MultiColumnCbLogoSegundo_SelectedIndexChanged);
            // 
            // cmbTipoSalida
            // 
            this.cmbTipoSalida.ItemHeight = 23;
            this.cmbTipoSalida.Items.AddRange(new object[] {
            "LLENOS",
            "VACIOS"});
            this.cmbTipoSalida.Location = new System.Drawing.Point(10, 45);
            this.cmbTipoSalida.Name = "cmbTipoSalida";
            this.cmbTipoSalida.PromptText = "Tipo Salida";
            this.cmbTipoSalida.Size = new System.Drawing.Size(150, 29);
            this.cmbTipoSalida.TabIndex = 19;
            this.cmbTipoSalida.UseSelectable = true;
            this.cmbTipoSalida.SelectedIndexChanged += new System.EventHandler(this.cmbTipoSalida_SelectedIndexChanged);
            // 
            // lblTituloSalida
            // 
            this.lblTituloSalida.AutoSize = true;
            this.lblTituloSalida.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTituloSalida.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTituloSalida.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblTituloSalida.Location = new System.Drawing.Point(10, 10);
            this.lblTituloSalida.Name = "lblTituloSalida";
            this.lblTituloSalida.Size = new System.Drawing.Size(211, 25);
            this.lblTituloSalida.TabIndex = 0;
            this.lblTituloSalida.Text = "📤 REGISTRAR SALIDA";
            this.lblTituloSalida.UseCustomBackColor = true;
            this.lblTituloSalida.UseCustomForeColor = true;
            this.lblTituloSalida.UseStyleColors = true;
            // 
            // lblEntradasDisponibles
            // 
            this.lblEntradasDisponibles.AutoSize = true;
            this.lblEntradasDisponibles.FontSize = MetroFramework.MetroLabelSize.Small;
            this.lblEntradasDisponibles.Location = new System.Drawing.Point(180, 45);
            this.lblEntradasDisponibles.Name = "lblEntradasDisponibles";
            this.lblEntradasDisponibles.Size = new System.Drawing.Size(174, 15);
            this.lblEntradasDisponibles.TabIndex = 1;
            this.lblEntradasDisponibles.Text = "📦 Entradas con saldo disponible:";
            this.lblEntradasDisponibles.UseCustomBackColor = true;
            this.lblEntradasDisponibles.UseCustomForeColor = true;
            this.lblEntradasDisponibles.UseStyleColors = true;
            this.lblEntradasDisponibles.Visible = false;
            // 
            // gridEntradasDisponibles
            // 
            this.gridEntradasDisponibles.AllowUserToResizeRows = false;
            this.gridEntradasDisponibles.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridEntradasDisponibles.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridEntradasDisponibles.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridEntradasDisponibles.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEntradasDisponibles.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridEntradasDisponibles.DefaultCellStyle = dataGridViewCellStyle11;
            this.gridEntradasDisponibles.EnableHeadersVisualStyles = false;
            this.gridEntradasDisponibles.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridEntradasDisponibles.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridEntradasDisponibles.Location = new System.Drawing.Point(180, 65);
            this.gridEntradasDisponibles.Name = "gridEntradasDisponibles";
            this.gridEntradasDisponibles.ReadOnly = true;
            this.gridEntradasDisponibles.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEntradasDisponibles.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.gridEntradasDisponibles.RowHeadersVisible = false;
            this.gridEntradasDisponibles.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridEntradasDisponibles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridEntradasDisponibles.Size = new System.Drawing.Size(540, 173);
            this.gridEntradasDisponibles.TabIndex = 2;
            this.gridEntradasDisponibles.Visible = false;
            // 
            // btnSeleccionarEntrada
            // 
            this.btnSeleccionarEntrada.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnSeleccionarEntrada.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeleccionarEntrada.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeleccionarEntrada.ForeColor = System.Drawing.Color.White;
            this.btnSeleccionarEntrada.Location = new System.Drawing.Point(621, 29);
            this.btnSeleccionarEntrada.Name = "btnSeleccionarEntrada";
            this.btnSeleccionarEntrada.Size = new System.Drawing.Size(99, 30);
            this.btnSeleccionarEntrada.TabIndex = 3;
            this.btnSeleccionarEntrada.Text = "Seleccionar";
            this.btnSeleccionarEntrada.UseVisualStyleBackColor = false;
            this.btnSeleccionarEntrada.Visible = false;
            this.btnSeleccionarEntrada.Click += new System.EventHandler(this.btnSeleccionarEntrada_Click);
            // 
            // lblEntradaSeleccionada
            // 
            this.lblEntradaSeleccionada.AutoSize = true;
            this.lblEntradaSeleccionada.FontSize = MetroFramework.MetroLabelSize.Small;
            this.lblEntradaSeleccionada.ForeColor = System.Drawing.Color.Green;
            this.lblEntradaSeleccionada.Location = new System.Drawing.Point(183, 241);
            this.lblEntradaSeleccionada.Name = "lblEntradaSeleccionada";
            this.lblEntradaSeleccionada.Size = new System.Drawing.Size(10, 15);
            this.lblEntradaSeleccionada.TabIndex = 4;
            this.lblEntradaSeleccionada.Text = " ";
            this.lblEntradaSeleccionada.UseCustomBackColor = true;
            this.lblEntradaSeleccionada.UseCustomForeColor = true;
            this.lblEntradaSeleccionada.UseStyleColors = true;
            this.lblEntradaSeleccionada.Visible = false;
            // 
            // txtFolioSalida
            // 
            // 
            // 
            // 
            this.txtFolioSalida.CustomButton.Image = null;
            this.txtFolioSalida.CustomButton.Location = new System.Drawing.Point(128, 1);
            this.txtFolioSalida.CustomButton.Name = "";
            this.txtFolioSalida.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtFolioSalida.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFolioSalida.CustomButton.TabIndex = 1;
            this.txtFolioSalida.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFolioSalida.CustomButton.UseSelectable = true;
            this.txtFolioSalida.CustomButton.Visible = false;
            this.txtFolioSalida.Enabled = false;
            this.txtFolioSalida.Lines = new string[0];
            this.txtFolioSalida.Location = new System.Drawing.Point(180, 329);
            this.txtFolioSalida.MaxLength = 32767;
            this.txtFolioSalida.Name = "txtFolioSalida";
            this.txtFolioSalida.PasswordChar = '\0';
            this.txtFolioSalida.PromptText = "Folio";
            this.txtFolioSalida.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFolioSalida.SelectedText = "";
            this.txtFolioSalida.SelectionLength = 0;
            this.txtFolioSalida.SelectionStart = 0;
            this.txtFolioSalida.ShortcutsEnabled = true;
            this.txtFolioSalida.Size = new System.Drawing.Size(150, 23);
            this.txtFolioSalida.TabIndex = 6;
            this.txtFolioSalida.UseSelectable = true;
            this.txtFolioSalida.WaterMark = "Folio";
            this.txtFolioSalida.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFolioSalida.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblCantidadSalida
            // 
            this.lblCantidadSalida.AutoSize = true;
            this.lblCantidadSalida.Location = new System.Drawing.Point(570, 307);
            this.lblCantidadSalida.Name = "lblCantidadSalida";
            this.lblCantidadSalida.Size = new System.Drawing.Size(117, 19);
            this.lblCantidadSalida.TabIndex = 9;
            this.lblCantidadSalida.Text = "Cantidad a retirar:";
            this.lblCantidadSalida.UseCustomBackColor = true;
            this.lblCantidadSalida.UseCustomForeColor = true;
            this.lblCantidadSalida.UseStyleColors = true;
            // 
            // nudCantidadSalida
            // 
            this.nudCantidadSalida.Enabled = false;
            this.nudCantidadSalida.Location = new System.Drawing.Point(570, 329);
            this.nudCantidadSalida.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.nudCantidadSalida.Name = "nudCantidadSalida";
            this.nudCantidadSalida.Size = new System.Drawing.Size(120, 20);
            this.nudCantidadSalida.TabIndex = 10;
            // 
            // txtObservacionesSalida
            // 
            // 
            // 
            // 
            this.txtObservacionesSalida.CustomButton.Image = null;
            this.txtObservacionesSalida.CustomButton.Location = new System.Drawing.Point(245, 1);
            this.txtObservacionesSalida.CustomButton.Name = "";
            this.txtObservacionesSalida.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtObservacionesSalida.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtObservacionesSalida.CustomButton.TabIndex = 1;
            this.txtObservacionesSalida.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtObservacionesSalida.CustomButton.UseSelectable = true;
            this.txtObservacionesSalida.CustomButton.Visible = false;
            this.txtObservacionesSalida.Enabled = false;
            this.txtObservacionesSalida.Lines = new string[0];
            this.txtObservacionesSalida.Location = new System.Drawing.Point(13, 377);
            this.txtObservacionesSalida.MaxLength = 32767;
            this.txtObservacionesSalida.Name = "txtObservacionesSalida";
            this.txtObservacionesSalida.PasswordChar = '\0';
            this.txtObservacionesSalida.PromptText = "Observaciones";
            this.txtObservacionesSalida.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtObservacionesSalida.SelectedText = "";
            this.txtObservacionesSalida.SelectionLength = 0;
            this.txtObservacionesSalida.SelectionStart = 0;
            this.txtObservacionesSalida.ShortcutsEnabled = true;
            this.txtObservacionesSalida.Size = new System.Drawing.Size(267, 23);
            this.txtObservacionesSalida.TabIndex = 12;
            this.txtObservacionesSalida.UseSelectable = true;
            this.txtObservacionesSalida.WaterMark = "Observaciones";
            this.txtObservacionesSalida.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtObservacionesSalida.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btnRegistrarSalida
            // 
            this.btnRegistrarSalida.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnRegistrarSalida.Enabled = false;
            this.btnRegistrarSalida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrarSalida.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegistrarSalida.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarSalida.Location = new System.Drawing.Point(13, 412);
            this.btnRegistrarSalida.Name = "btnRegistrarSalida";
            this.btnRegistrarSalida.Size = new System.Drawing.Size(717, 45);
            this.btnRegistrarSalida.TabIndex = 13;
            this.btnRegistrarSalida.Text = "📤 REGISTRAR SALIDA";
            this.btnRegistrarSalida.UseVisualStyleBackColor = false;
            this.btnRegistrarSalida.Click += new System.EventHandler(this.btnRegistrarSalida_Click);
            // 
            // panelEntrada
            // 
            this.panelEntrada.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelEntrada.Controls.Add(this.lbl_ubicacion);
            this.panelEntrada.Controls.Add(this.cmbUbicacion);
            this.panelEntrada.Controls.Add(this.CbLogoEntrada);
            this.panelEntrada.Controls.Add(this.metroLabel3);
            this.panelEntrada.Controls.Add(this.metroLabel2);
            this.panelEntrada.Controls.Add(this.CbbProcedenciaEntrada);
            this.panelEntrada.Controls.Add(this.CbbDestinoEntrada);
            this.panelEntrada.Controls.Add(this.lblTituloEntrada);
            this.panelEntrada.Controls.Add(this.lblFechaEntrada);
            this.panelEntrada.Controls.Add(this.dtpFechaEntrada);
            this.panelEntrada.Controls.Add(this.txtFolioEntrada);
            this.panelEntrada.Controls.Add(this.cmbProductorEntrada);
            this.panelEntrada.Controls.Add(this.cmbTipoEntrada);
            this.panelEntrada.Controls.Add(this.cmbAlmacenamientoEntrada);
            this.panelEntrada.Controls.Add(this.lblLogoEntrada);
            this.panelEntrada.Controls.Add(this.cmbVariedadEntrada);
            this.panelEntrada.Controls.Add(this.cmbChoferEntrada);
            this.panelEntrada.Controls.Add(this.lblCantidadEntrada);
            this.panelEntrada.Controls.Add(this.nudCantidadEntrada);
            this.panelEntrada.Controls.Add(this.txtObservacionesEntrada);
            this.panelEntrada.Controls.Add(this.btnRegistrarEntrada);
            this.panelEntrada.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelEntrada.Location = new System.Drawing.Point(10, 10);
            this.panelEntrada.Name = "panelEntrada";
            this.panelEntrada.Padding = new System.Windows.Forms.Padding(10);
            this.panelEntrada.Size = new System.Drawing.Size(600, 470);
            this.panelEntrada.TabIndex = 1;
            // 
            // lbl_ubicacion
            // 
            this.lbl_ubicacion.AutoSize = true;
            this.lbl_ubicacion.Location = new System.Drawing.Point(310, 65);
            this.lbl_ubicacion.Name = "lbl_ubicacion";
            this.lbl_ubicacion.Size = new System.Drawing.Size(69, 19);
            this.lbl_ubicacion.TabIndex = 33;
            this.lbl_ubicacion.Text = "Ubicacion:";
            this.lbl_ubicacion.UseCustomBackColor = true;
            this.lbl_ubicacion.UseCustomForeColor = true;
            this.lbl_ubicacion.UseStyleColors = true;
            // 
            // cmbUbicacion
            // 
            this.cmbUbicacion.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUbicacion.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUbicacion.FormattingEnabled = true;
            this.cmbUbicacion.Items.AddRange(new object[] {
            "Cuauhtemoc",
            "Chihuahua",
            "Guerrero"});
            this.cmbUbicacion.Location = new System.Drawing.Point(310, 88);
            this.cmbUbicacion.Name = "cmbUbicacion";
            this.cmbUbicacion.Size = new System.Drawing.Size(164, 21);
            this.cmbUbicacion.TabIndex = 32;
            // 
            // CbLogoEntrada
            // 
            this.CbLogoEntrada.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CbLogoEntrada.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CbLogoEntrada.FormattingEnabled = true;
            this.CbLogoEntrada.Items.AddRange(new object[] {
            "Cuauhtemoc",
            "Chihuahua",
            "Guerrero"});
            this.CbLogoEntrada.Location = new System.Drawing.Point(10, 225);
            this.CbLogoEntrada.Name = "CbLogoEntrada";
            this.CbLogoEntrada.Size = new System.Drawing.Size(186, 21);
            this.CbLogoEntrada.TabIndex = 31;
            // 
            // metroLabel3
            // 
            this.metroLabel3.AutoSize = true;
            this.metroLabel3.Location = new System.Drawing.Point(310, 264);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(84, 19);
            this.metroLabel3.TabIndex = 30;
            this.metroLabel3.Text = "Procedencia:";
            this.metroLabel3.UseCustomBackColor = true;
            this.metroLabel3.UseCustomForeColor = true;
            this.metroLabel3.UseStyleColors = true;
            // 
            // metroLabel2
            // 
            this.metroLabel2.AutoSize = true;
            this.metroLabel2.Location = new System.Drawing.Point(10, 264);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(55, 19);
            this.metroLabel2.TabIndex = 29;
            this.metroLabel2.Text = "Destino:";
            this.metroLabel2.UseCustomBackColor = true;
            this.metroLabel2.UseCustomForeColor = true;
            this.metroLabel2.UseStyleColors = true;
            // 
            // CbbProcedenciaEntrada
            // 
            this.CbbProcedenciaEntrada.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CbbProcedenciaEntrada.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CbbProcedenciaEntrada.FormattingEnabled = true;
            this.CbbProcedenciaEntrada.Items.AddRange(new object[] {
            "Cuauhtemoc",
            "Chihuahua",
            "Guerrero"});
            this.CbbProcedenciaEntrada.Location = new System.Drawing.Point(310, 286);
            this.CbbProcedenciaEntrada.Name = "CbbProcedenciaEntrada";
            this.CbbProcedenciaEntrada.Size = new System.Drawing.Size(250, 21);
            this.CbbProcedenciaEntrada.TabIndex = 28;
            // 
            // CbbDestinoEntrada
            // 
            this.CbbDestinoEntrada.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CbbDestinoEntrada.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CbbDestinoEntrada.FormattingEnabled = true;
            this.CbbDestinoEntrada.Items.AddRange(new object[] {
            "Cuauhtemoc",
            "Chihuahua",
            "Guerrero"});
            this.CbbDestinoEntrada.Location = new System.Drawing.Point(10, 286);
            this.CbbDestinoEntrada.Name = "CbbDestinoEntrada";
            this.CbbDestinoEntrada.Size = new System.Drawing.Size(250, 21);
            this.CbbDestinoEntrada.TabIndex = 27;
            // 
            // lblTituloEntrada
            // 
            this.lblTituloEntrada.AutoSize = true;
            this.lblTituloEntrada.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTituloEntrada.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTituloEntrada.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(83)))), ((int)(((byte)(141)))));
            this.lblTituloEntrada.Location = new System.Drawing.Point(10, 10);
            this.lblTituloEntrada.Name = "lblTituloEntrada";
            this.lblTituloEntrada.Size = new System.Drawing.Size(233, 25);
            this.lblTituloEntrada.TabIndex = 0;
            this.lblTituloEntrada.Text = "📥 REGISTRAR ENTRADA";
            this.lblTituloEntrada.UseCustomBackColor = true;
            this.lblTituloEntrada.UseCustomForeColor = true;
            this.lblTituloEntrada.UseStyleColors = true;
            // 
            // lblFechaEntrada
            // 
            this.lblFechaEntrada.AutoSize = true;
            this.lblFechaEntrada.Location = new System.Drawing.Point(10, 67);
            this.lblFechaEntrada.Name = "lblFechaEntrada";
            this.lblFechaEntrada.Size = new System.Drawing.Size(46, 19);
            this.lblFechaEntrada.TabIndex = 1;
            this.lblFechaEntrada.Text = "Fecha:";
            this.lblFechaEntrada.UseCustomBackColor = true;
            this.lblFechaEntrada.UseCustomForeColor = true;
            this.lblFechaEntrada.UseStyleColors = true;
            // 
            // dtpFechaEntrada
            // 
            this.dtpFechaEntrada.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaEntrada.Location = new System.Drawing.Point(10, 89);
            this.dtpFechaEntrada.Name = "dtpFechaEntrada";
            this.dtpFechaEntrada.Size = new System.Drawing.Size(120, 20);
            this.dtpFechaEntrada.TabIndex = 2;
            // 
            // txtFolioEntrada
            // 
            // 
            // 
            // 
            this.txtFolioEntrada.CustomButton.Image = null;
            this.txtFolioEntrada.CustomButton.Location = new System.Drawing.Point(128, 1);
            this.txtFolioEntrada.CustomButton.Name = "";
            this.txtFolioEntrada.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtFolioEntrada.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFolioEntrada.CustomButton.TabIndex = 1;
            this.txtFolioEntrada.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFolioEntrada.CustomButton.UseSelectable = true;
            this.txtFolioEntrada.CustomButton.Visible = false;
            this.txtFolioEntrada.Lines = new string[0];
            this.txtFolioEntrada.Location = new System.Drawing.Point(150, 89);
            this.txtFolioEntrada.MaxLength = 32767;
            this.txtFolioEntrada.Name = "txtFolioEntrada";
            this.txtFolioEntrada.PasswordChar = '\0';
            this.txtFolioEntrada.PromptText = "Folio";
            this.txtFolioEntrada.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFolioEntrada.SelectedText = "";
            this.txtFolioEntrada.SelectionLength = 0;
            this.txtFolioEntrada.SelectionStart = 0;
            this.txtFolioEntrada.ShortcutsEnabled = true;
            this.txtFolioEntrada.Size = new System.Drawing.Size(150, 23);
            this.txtFolioEntrada.TabIndex = 4;
            this.txtFolioEntrada.UseSelectable = true;
            this.txtFolioEntrada.WaterMark = "Folio";
            this.txtFolioEntrada.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFolioEntrada.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // cmbProductorEntrada
            // 
            this.cmbProductorEntrada.ItemHeight = 23;
            this.cmbProductorEntrada.Location = new System.Drawing.Point(10, 154);
            this.cmbProductorEntrada.Name = "cmbProductorEntrada";
            this.cmbProductorEntrada.PromptText = "Productor";
            this.cmbProductorEntrada.Size = new System.Drawing.Size(290, 29);
            this.cmbProductorEntrada.TabIndex = 6;
            this.cmbProductorEntrada.UseSelectable = true;
            // 
            // cmbTipoEntrada
            // 
            this.cmbTipoEntrada.ItemHeight = 23;
            this.cmbTipoEntrada.Items.AddRange(new object[] {
            "LLENOS",
            "VACIOS"});
            this.cmbTipoEntrada.Location = new System.Drawing.Point(310, 154);
            this.cmbTipoEntrada.Name = "cmbTipoEntrada";
            this.cmbTipoEntrada.PromptText = "Tipo";
            this.cmbTipoEntrada.Size = new System.Drawing.Size(120, 29);
            this.cmbTipoEntrada.TabIndex = 8;
            this.cmbTipoEntrada.UseSelectable = true;
            this.cmbTipoEntrada.SelectedIndexChanged += new System.EventHandler(this.cmbTipoEntrada_SelectedIndexChanged);
            // 
            // cmbAlmacenamientoEntrada
            // 
            this.cmbAlmacenamientoEntrada.ItemHeight = 23;
            this.cmbAlmacenamientoEntrada.Items.AddRange(new object[] {
            "ATMOSFERA",
            "CONVENCIONAL"});
            this.cmbAlmacenamientoEntrada.Location = new System.Drawing.Point(440, 154);
            this.cmbAlmacenamientoEntrada.Name = "cmbAlmacenamientoEntrada";
            this.cmbAlmacenamientoEntrada.PromptText = "Almacenamiento";
            this.cmbAlmacenamientoEntrada.Size = new System.Drawing.Size(140, 29);
            this.cmbAlmacenamientoEntrada.TabIndex = 10;
            this.cmbAlmacenamientoEntrada.UseSelectable = true;
            // 
            // lblLogoEntrada
            // 
            this.lblLogoEntrada.AutoSize = true;
            this.lblLogoEntrada.Location = new System.Drawing.Point(10, 203);
            this.lblLogoEntrada.Name = "lblLogoEntrada";
            this.lblLogoEntrada.Size = new System.Drawing.Size(42, 19);
            this.lblLogoEntrada.TabIndex = 11;
            this.lblLogoEntrada.Text = "Logo:";
            this.lblLogoEntrada.UseCustomBackColor = true;
            this.lblLogoEntrada.UseCustomForeColor = true;
            this.lblLogoEntrada.UseStyleColors = true;
            // 
            // cmbVariedadEntrada
            // 
            this.cmbVariedadEntrada.ItemHeight = 23;
            this.cmbVariedadEntrada.Location = new System.Drawing.Point(219, 225);
            this.cmbVariedadEntrada.Name = "cmbVariedadEntrada";
            this.cmbVariedadEntrada.PromptText = "Variedad";
            this.cmbVariedadEntrada.Size = new System.Drawing.Size(180, 29);
            this.cmbVariedadEntrada.TabIndex = 14;
            this.cmbVariedadEntrada.UseSelectable = true;
            // 
            // cmbChoferEntrada
            // 
            this.cmbChoferEntrada.ItemHeight = 23;
            this.cmbChoferEntrada.Location = new System.Drawing.Point(409, 225);
            this.cmbChoferEntrada.Name = "cmbChoferEntrada";
            this.cmbChoferEntrada.PromptText = "Chofer";
            this.cmbChoferEntrada.Size = new System.Drawing.Size(170, 29);
            this.cmbChoferEntrada.TabIndex = 16;
            this.cmbChoferEntrada.UseSelectable = true;
            // 
            // lblCantidadEntrada
            // 
            this.lblCantidadEntrada.AutoSize = true;
            this.lblCantidadEntrada.Location = new System.Drawing.Point(10, 317);
            this.lblCantidadEntrada.Name = "lblCantidadEntrada";
            this.lblCantidadEntrada.Size = new System.Drawing.Size(65, 19);
            this.lblCantidadEntrada.TabIndex = 21;
            this.lblCantidadEntrada.Text = "Cantidad:";
            this.lblCantidadEntrada.UseCustomBackColor = true;
            this.lblCantidadEntrada.UseCustomForeColor = true;
            this.lblCantidadEntrada.UseStyleColors = true;
            // 
            // nudCantidadEntrada
            // 
            this.nudCantidadEntrada.Location = new System.Drawing.Point(10, 339);
            this.nudCantidadEntrada.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.nudCantidadEntrada.Name = "nudCantidadEntrada";
            this.nudCantidadEntrada.Size = new System.Drawing.Size(120, 20);
            this.nudCantidadEntrada.TabIndex = 22;
            // 
            // txtObservacionesEntrada
            // 
            // 
            // 
            // 
            this.txtObservacionesEntrada.CustomButton.Image = null;
            this.txtObservacionesEntrada.CustomButton.Location = new System.Drawing.Point(408, 1);
            this.txtObservacionesEntrada.CustomButton.Name = "";
            this.txtObservacionesEntrada.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtObservacionesEntrada.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtObservacionesEntrada.CustomButton.TabIndex = 1;
            this.txtObservacionesEntrada.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtObservacionesEntrada.CustomButton.UseSelectable = true;
            this.txtObservacionesEntrada.CustomButton.Visible = false;
            this.txtObservacionesEntrada.Lines = new string[0];
            this.txtObservacionesEntrada.Location = new System.Drawing.Point(147, 339);
            this.txtObservacionesEntrada.MaxLength = 32767;
            this.txtObservacionesEntrada.Name = "txtObservacionesEntrada";
            this.txtObservacionesEntrada.PasswordChar = '\0';
            this.txtObservacionesEntrada.PromptText = "Observaciones";
            this.txtObservacionesEntrada.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtObservacionesEntrada.SelectedText = "";
            this.txtObservacionesEntrada.SelectionLength = 0;
            this.txtObservacionesEntrada.SelectionStart = 0;
            this.txtObservacionesEntrada.ShortcutsEnabled = true;
            this.txtObservacionesEntrada.Size = new System.Drawing.Size(430, 23);
            this.txtObservacionesEntrada.TabIndex = 24;
            this.txtObservacionesEntrada.UseSelectable = true;
            this.txtObservacionesEntrada.WaterMark = "Observaciones";
            this.txtObservacionesEntrada.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtObservacionesEntrada.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btnRegistrarEntrada
            // 
            this.btnRegistrarEntrada.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnRegistrarEntrada.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrarEntrada.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegistrarEntrada.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarEntrada.Location = new System.Drawing.Point(13, 412);
            this.btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            this.btnRegistrarEntrada.Size = new System.Drawing.Size(570, 45);
            this.btnRegistrarEntrada.TabIndex = 25;
            this.btnRegistrarEntrada.Text = "✅ REGISTRAR ENTRADA";
            this.btnRegistrarEntrada.UseVisualStyleBackColor = false;
            this.btnRegistrarEntrada.Click += new System.EventHandler(this.btnRegistrarEntrada_Click);
            // 
            // txtBuscar_entrada
            // 
            // 
            // 
            // 
            this.txtBuscar_entrada.CustomButton.Image = null;
            this.txtBuscar_entrada.CustomButton.Location = new System.Drawing.Point(149, 1);
            this.txtBuscar_entrada.CustomButton.Name = "";
            this.txtBuscar_entrada.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtBuscar_entrada.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtBuscar_entrada.CustomButton.TabIndex = 1;
            this.txtBuscar_entrada.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtBuscar_entrada.CustomButton.UseSelectable = true;
            this.txtBuscar_entrada.CustomButton.Visible = false;
            this.txtBuscar_entrada.Lines = new string[0];
            this.txtBuscar_entrada.Location = new System.Drawing.Point(444, 29);
            this.txtBuscar_entrada.MaxLength = 32767;
            this.txtBuscar_entrada.Name = "txtBuscar_entrada";
            this.txtBuscar_entrada.PasswordChar = '\0';
            this.txtBuscar_entrada.PromptText = "Buscar...";
            this.txtBuscar_entrada.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBuscar_entrada.SelectedText = "";
            this.txtBuscar_entrada.SelectionLength = 0;
            this.txtBuscar_entrada.SelectionStart = 0;
            this.txtBuscar_entrada.ShortcutsEnabled = true;
            this.txtBuscar_entrada.Size = new System.Drawing.Size(171, 23);
            this.txtBuscar_entrada.TabIndex = 35;
            this.txtBuscar_entrada.UseSelectable = true;
            this.txtBuscar_entrada.WaterMark = "Buscar...";
            this.txtBuscar_entrada.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtBuscar_entrada.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtBuscar_entrada.TextChanged += new System.EventHandler(this.txtBuscar_entrada_TextChanged);
            // 
            // InventarioCajonesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1400, 850);
            this.Controls.Add(this.panelInferior);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelSuperior);
            this.Name = "InventarioCajonesForm";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "📦 Inventario de Cajones - Refrigeración Rentada";
            this.panelSuperior.ResumeLayout(false);
            this.panelSuperior.PerformLayout();
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMovimientos)).EndInit();
            this.panelInferior.ResumeLayout(false);
            this.panelSalida.ResumeLayout(false);
            this.panelSalida.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MultiColumnCbLogoSegundo.EditorControl.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MultiColumnCbLogoSegundo.EditorControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MultiColumnCbLogoSegundo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridEntradasDisponibles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadSalida)).EndInit();
            this.panelEntrada.ResumeLayout(false);
            this.panelEntrada.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadEntrada)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        // Declaración de controles
        private System.Windows.Forms.Panel panelSuperior;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Panel panelInferior;
        private System.Windows.Forms.Panel panelEntrada;
        private System.Windows.Forms.Panel panelSalida;

        private MetroFramework.Controls.MetroLabel lblTotalRegistros;
        private MetroFramework.Controls.MetroTextBox txtBuscar;
        private MetroFramework.Controls.MetroButton btnExportarExcel;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnEliminar;

        private MetroFramework.Controls.MetroGrid gridMovimientos;
        private MetroFramework.Controls.MetroGrid gridEntradasDisponibles;

        // Controles ENTRADA
        private MetroFramework.Controls.MetroLabel lblTituloEntrada;
        private MetroFramework.Controls.MetroLabel lblFechaEntrada;
        private System.Windows.Forms.DateTimePicker dtpFechaEntrada;
        private MetroFramework.Controls.MetroTextBox txtFolioEntrada;
        private MetroFramework.Controls.MetroComboBox cmbProductorEntrada;
        private MetroFramework.Controls.MetroComboBox cmbTipoEntrada;
        private MetroFramework.Controls.MetroComboBox cmbAlmacenamientoEntrada;
        private MetroFramework.Controls.MetroLabel lblLogoEntrada;
        private MetroFramework.Controls.MetroComboBox cmbVariedadEntrada;
        private MetroFramework.Controls.MetroComboBox cmbChoferEntrada;
        private MetroFramework.Controls.MetroTextBox txtObservacionesEntrada;
        private MetroFramework.Controls.MetroLabel lblCantidadEntrada;
        private System.Windows.Forms.NumericUpDown nudCantidadEntrada;
        private System.Windows.Forms.Button btnRegistrarEntrada;

        // Controles SALIDA
        private MetroFramework.Controls.MetroLabel lblTituloSalida;
        private MetroFramework.Controls.MetroTextBox txtFolioSalida;
        private MetroFramework.Controls.MetroLabel lblEntradasDisponibles;
        private MetroFramework.Controls.MetroLabel lblEntradaSeleccionada;
        private System.Windows.Forms.Button btnSeleccionarEntrada;
        private MetroFramework.Controls.MetroLabel lblCantidadSalida;
        private System.Windows.Forms.NumericUpDown nudCantidadSalida;
        private MetroFramework.Controls.MetroTextBox txtObservacionesSalida;
        private System.Windows.Forms.Button btnRegistrarSalida;
        private MetroFramework.Controls.MetroComboBox cmbTipoSalida;
        private Telerik.WinControls.UI.RadMultiColumnComboBox MultiColumnCbLogoSegundo;
        private MetroFramework.Controls.MetroLabel lblInfoSalida;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private ComboBox CbbDestinoEntrada;
        private ComboBox CbbProcedenciaEntrada;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private Button btn_close;
        private ComboBox CbLogoEntrada;
        private MetroFramework.Controls.MetroButton btnExportarExcel_resumen;
        private ComboBox cmbUbicacion;
        private MetroFramework.Controls.MetroLabel lbl_ubicacion;
        private Button btnEditar;
        private ComboBox cbProductorSalida;
        private ComboBox cbChoferSalida;
        private MetroFramework.Controls.MetroLabel lbl_productor_salida;
        private MetroFramework.Controls.MetroLabel lbl_chofer_salida;
        private DateTimePicker dtp_fecha_salida;
        private MetroFramework.Controls.MetroLabel lbl_fecha_salida;
        private MetroFramework.Controls.MetroButton btn_excel_camaras_estibado;
        private MetroFramework.Controls.MetroTextBox txtBuscar_entrada;
    }
}