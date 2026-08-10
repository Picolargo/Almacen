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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelSuperior = new System.Windows.Forms.Panel();
            this.lblTotalRegistros = new MetroFramework.Controls.MetroLabel();
            this.txtBuscar = new MetroFramework.Controls.MetroTextBox();
            this.btnExportarExcel = new MetroFramework.Controls.MetroButton();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.gridMovimientos = new MetroFramework.Controls.MetroGrid();
            this.panelInferior = new System.Windows.Forms.Panel();
            this.panelSalida = new System.Windows.Forms.Panel();
            this.lblTituloSalida = new MetroFramework.Controls.MetroLabel();
            this.lblEntradasDisponibles = new MetroFramework.Controls.MetroLabel();
            this.gridEntradasDisponibles = new MetroFramework.Controls.MetroGrid();
            this.btnSeleccionarEntrada = new System.Windows.Forms.Button();
            this.lblEntradaSeleccionada = new MetroFramework.Controls.MetroLabel();
            this.lblFolioSalida = new MetroFramework.Controls.MetroLabel();
            this.txtFolioSalida = new MetroFramework.Controls.MetroTextBox();
            this.lblChoferSalida = new MetroFramework.Controls.MetroLabel();
            this.cmbChoferSalida = new MetroFramework.Controls.MetroComboBox();
            this.lblDestinoSalida = new MetroFramework.Controls.MetroLabel();
            this.txtDestinoSalida = new MetroFramework.Controls.MetroTextBox();
            this.lblProcedenciaSalida = new MetroFramework.Controls.MetroLabel();
            this.txtProcedenciaSalida = new MetroFramework.Controls.MetroTextBox();
            this.lblCantidadSalida = new MetroFramework.Controls.MetroLabel();
            this.nudCantidadSalida = new System.Windows.Forms.NumericUpDown();
            this.lblObservacionesSalida = new MetroFramework.Controls.MetroLabel();
            this.txtObservacionesSalida = new MetroFramework.Controls.MetroTextBox();
            this.btnRegistrarSalida = new System.Windows.Forms.Button();
            this.panelEntrada = new System.Windows.Forms.Panel();
            this.lblTituloEntrada = new MetroFramework.Controls.MetroLabel();
            this.lblFechaEntrada = new MetroFramework.Controls.MetroLabel();
            this.dtpFechaEntrada = new System.Windows.Forms.DateTimePicker();
            this.lblFolioEntrada = new MetroFramework.Controls.MetroLabel();
            this.txtFolioEntrada = new MetroFramework.Controls.MetroTextBox();
            this.lblProductorEntrada = new MetroFramework.Controls.MetroLabel();
            this.cmbProductorEntrada = new MetroFramework.Controls.MetroComboBox();
            this.lblTipoEntrada = new MetroFramework.Controls.MetroLabel();
            this.cmbTipoEntrada = new MetroFramework.Controls.MetroComboBox();
            this.lblAlmacenamientoEntrada = new MetroFramework.Controls.MetroLabel();
            this.cmbAlmacenamientoEntrada = new MetroFramework.Controls.MetroComboBox();
            this.lblLogoEntrada = new MetroFramework.Controls.MetroLabel();
            this.txtLogoEntrada = new MetroFramework.Controls.MetroTextBox();
            this.lblVariedadEntrada = new MetroFramework.Controls.MetroLabel();
            this.cmbVariedadEntrada = new MetroFramework.Controls.MetroComboBox();
            this.lblChoferEntrada = new MetroFramework.Controls.MetroLabel();
            this.cmbChoferEntrada = new MetroFramework.Controls.MetroComboBox();
            this.lblDestinoEntrada = new MetroFramework.Controls.MetroLabel();
            this.txtDestinoEntrada = new MetroFramework.Controls.MetroTextBox();
            this.lblProcedenciaEntrada = new MetroFramework.Controls.MetroLabel();
            this.txtProcedenciaEntrada = new MetroFramework.Controls.MetroTextBox();
            this.lblCantidadEntrada = new MetroFramework.Controls.MetroLabel();
            this.nudCantidadEntrada = new System.Windows.Forms.NumericUpDown();
            this.lblObservacionesEntrada = new MetroFramework.Controls.MetroLabel();
            this.txtObservacionesEntrada = new MetroFramework.Controls.MetroTextBox();
            this.btnRegistrarEntrada = new System.Windows.Forms.Button();
            this.panelSuperior.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMovimientos)).BeginInit();
            this.panelInferior.SuspendLayout();
            this.panelSalida.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEntradasDisponibles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadSalida)).BeginInit();
            this.panelEntrada.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadEntrada)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSuperior
            // 
            this.panelSuperior.Controls.Add(this.lblTotalRegistros);
            this.panelSuperior.Controls.Add(this.txtBuscar);
            this.panelSuperior.Controls.Add(this.btnExportarExcel);
            this.panelSuperior.Controls.Add(this.btnLimpiar);
            this.panelSuperior.Controls.Add(this.btnCerrar);
            this.panelSuperior.Controls.Add(this.btnEditar);
            this.panelSuperior.Controls.Add(this.btnEliminar);
            this.panelSuperior.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSuperior.Location = new System.Drawing.Point(20, 60);
            this.panelSuperior.Name = "panelSuperior";
            this.panelSuperior.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.panelSuperior.Size = new System.Drawing.Size(1360, 50);
            this.panelSuperior.TabIndex = 2;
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
            this.txtBuscar.Location = new System.Drawing.Point(521, 12);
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
            this.btnExportarExcel.Location = new System.Drawing.Point(791, 8);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(110, 30);
            this.btnExportarExcel.TabIndex = 2;
            this.btnExportarExcel.Text = "📊 Excel";
            this.btnExportarExcel.UseSelectable = true;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(911, 8);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(110, 30);
            this.btnLimpiar.TabIndex = 3;
            this.btnLimpiar.Text = "🧹 Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(1031, 8);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(110, 30);
            this.btnCerrar.TabIndex = 4;
            this.btnCerrar.Text = "❌ Cerrar";
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Enabled = false;
            this.btnEditar.Location = new System.Drawing.Point(1147, 8);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(100, 30);
            this.btnEditar.TabIndex = 5;
            this.btnEditar.Text = "✏️ Editar";
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Enabled = false;
            this.btnEliminar.Location = new System.Drawing.Point(1250, 8);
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
            this.panelSalida.Controls.Add(this.lblTituloSalida);
            this.panelSalida.Controls.Add(this.lblEntradasDisponibles);
            this.panelSalida.Controls.Add(this.gridEntradasDisponibles);
            this.panelSalida.Controls.Add(this.btnSeleccionarEntrada);
            this.panelSalida.Controls.Add(this.lblEntradaSeleccionada);
            this.panelSalida.Controls.Add(this.lblFolioSalida);
            this.panelSalida.Controls.Add(this.txtFolioSalida);
            this.panelSalida.Controls.Add(this.lblChoferSalida);
            this.panelSalida.Controls.Add(this.cmbChoferSalida);
            this.panelSalida.Controls.Add(this.lblDestinoSalida);
            this.panelSalida.Controls.Add(this.txtDestinoSalida);
            this.panelSalida.Controls.Add(this.lblProcedenciaSalida);
            this.panelSalida.Controls.Add(this.txtProcedenciaSalida);
            this.panelSalida.Controls.Add(this.lblCantidadSalida);
            this.panelSalida.Controls.Add(this.nudCantidadSalida);
            this.panelSalida.Controls.Add(this.lblObservacionesSalida);
            this.panelSalida.Controls.Add(this.txtObservacionesSalida);
            this.panelSalida.Controls.Add(this.btnRegistrarSalida);
            this.panelSalida.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSalida.Location = new System.Drawing.Point(610, 10);
            this.panelSalida.Name = "panelSalida";
            this.panelSalida.Padding = new System.Windows.Forms.Padding(10);
            this.panelSalida.Size = new System.Drawing.Size(740, 470);
            this.panelSalida.TabIndex = 0;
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
            // 
            // lblEntradasDisponibles
            // 
            this.lblEntradasDisponibles.AutoSize = true;
            this.lblEntradasDisponibles.FontSize = MetroFramework.MetroLabelSize.Small;
            this.lblEntradasDisponibles.Location = new System.Drawing.Point(10, 45);
            this.lblEntradasDisponibles.Name = "lblEntradasDisponibles";
            this.lblEntradasDisponibles.Size = new System.Drawing.Size(174, 15);
            this.lblEntradasDisponibles.TabIndex = 1;
            this.lblEntradasDisponibles.Text = "📦 Entradas con saldo disponible:";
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
            this.gridEntradasDisponibles.Location = new System.Drawing.Point(10, 65);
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
            this.gridEntradasDisponibles.Size = new System.Drawing.Size(717, 120);
            this.gridEntradasDisponibles.TabIndex = 2;
            this.gridEntradasDisponibles.Visible = false;
            // 
            // btnSeleccionarEntrada
            // 
            this.btnSeleccionarEntrada.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnSeleccionarEntrada.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeleccionarEntrada.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeleccionarEntrada.ForeColor = System.Drawing.Color.White;
            this.btnSeleccionarEntrada.Location = new System.Drawing.Point(10, 192);
            this.btnSeleccionarEntrada.Name = "btnSeleccionarEntrada";
            this.btnSeleccionarEntrada.Size = new System.Drawing.Size(200, 30);
            this.btnSeleccionarEntrada.TabIndex = 3;
            this.btnSeleccionarEntrada.Text = "✅ Seleccionar Entrada";
            this.btnSeleccionarEntrada.UseVisualStyleBackColor = false;
            this.btnSeleccionarEntrada.Visible = false;
            this.btnSeleccionarEntrada.Click += new System.EventHandler(this.btnSeleccionarEntrada_Click);
            // 
            // lblEntradaSeleccionada
            // 
            this.lblEntradaSeleccionada.AutoSize = true;
            this.lblEntradaSeleccionada.FontSize = MetroFramework.MetroLabelSize.Small;
            this.lblEntradaSeleccionada.ForeColor = System.Drawing.Color.Green;
            this.lblEntradaSeleccionada.Location = new System.Drawing.Point(220, 198);
            this.lblEntradaSeleccionada.Name = "lblEntradaSeleccionada";
            this.lblEntradaSeleccionada.Size = new System.Drawing.Size(0, 0);
            this.lblEntradaSeleccionada.TabIndex = 4;
            this.lblEntradaSeleccionada.Visible = false;
            // 
            // lblFolioSalida
            // 
            this.lblFolioSalida.AutoSize = true;
            this.lblFolioSalida.Location = new System.Drawing.Point(10, 235);
            this.lblFolioSalida.Name = "lblFolioSalida";
            this.lblFolioSalida.Size = new System.Drawing.Size(80, 19);
            this.lblFolioSalida.TabIndex = 5;
            this.lblFolioSalida.Text = "Folio Salida:";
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
            this.txtFolioSalida.Location = new System.Drawing.Point(10, 257);
            this.txtFolioSalida.MaxLength = 32767;
            this.txtFolioSalida.Name = "txtFolioSalida";
            this.txtFolioSalida.PasswordChar = '\0';
            this.txtFolioSalida.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFolioSalida.SelectedText = "";
            this.txtFolioSalida.SelectionLength = 0;
            this.txtFolioSalida.SelectionStart = 0;
            this.txtFolioSalida.ShortcutsEnabled = true;
            this.txtFolioSalida.Size = new System.Drawing.Size(150, 23);
            this.txtFolioSalida.TabIndex = 6;
            this.txtFolioSalida.UseSelectable = true;
            this.txtFolioSalida.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFolioSalida.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblChoferSalida
            // 
            this.lblChoferSalida.AutoSize = true;
            this.lblChoferSalida.Location = new System.Drawing.Point(180, 235);
            this.lblChoferSalida.Name = "lblChoferSalida";
            this.lblChoferSalida.Size = new System.Drawing.Size(53, 19);
            this.lblChoferSalida.TabIndex = 7;
            this.lblChoferSalida.Text = "Chofer:";
            // 
            // cmbChoferSalida
            // 
            this.cmbChoferSalida.Enabled = false;
            this.cmbChoferSalida.ItemHeight = 23;
            this.cmbChoferSalida.Location = new System.Drawing.Point(180, 257);
            this.cmbChoferSalida.Name = "cmbChoferSalida";
            this.cmbChoferSalida.Size = new System.Drawing.Size(200, 29);
            this.cmbChoferSalida.TabIndex = 8;
            this.cmbChoferSalida.UseSelectable = true;
            // 
            // lblDestinoSalida
            // 
            this.lblDestinoSalida.AutoSize = true;
            this.lblDestinoSalida.Location = new System.Drawing.Point(400, 235);
            this.lblDestinoSalida.Name = "lblDestinoSalida";
            this.lblDestinoSalida.Size = new System.Drawing.Size(55, 19);
            this.lblDestinoSalida.TabIndex = 9;
            this.lblDestinoSalida.Text = "Destino:";
            // 
            // txtDestinoSalida
            // 
            // 
            // 
            // 
            this.txtDestinoSalida.CustomButton.Image = null;
            this.txtDestinoSalida.CustomButton.Location = new System.Drawing.Point(158, 1);
            this.txtDestinoSalida.CustomButton.Name = "";
            this.txtDestinoSalida.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtDestinoSalida.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtDestinoSalida.CustomButton.TabIndex = 1;
            this.txtDestinoSalida.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtDestinoSalida.CustomButton.UseSelectable = true;
            this.txtDestinoSalida.CustomButton.Visible = false;
            this.txtDestinoSalida.Enabled = false;
            this.txtDestinoSalida.Lines = new string[0];
            this.txtDestinoSalida.Location = new System.Drawing.Point(400, 257);
            this.txtDestinoSalida.MaxLength = 32767;
            this.txtDestinoSalida.Name = "txtDestinoSalida";
            this.txtDestinoSalida.PasswordChar = '\0';
            this.txtDestinoSalida.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtDestinoSalida.SelectedText = "";
            this.txtDestinoSalida.SelectionLength = 0;
            this.txtDestinoSalida.SelectionStart = 0;
            this.txtDestinoSalida.ShortcutsEnabled = true;
            this.txtDestinoSalida.Size = new System.Drawing.Size(180, 23);
            this.txtDestinoSalida.TabIndex = 10;
            this.txtDestinoSalida.UseSelectable = true;
            this.txtDestinoSalida.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtDestinoSalida.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblProcedenciaSalida
            // 
            this.lblProcedenciaSalida.AutoSize = true;
            this.lblProcedenciaSalida.Location = new System.Drawing.Point(13, 314);
            this.lblProcedenciaSalida.Name = "lblProcedenciaSalida";
            this.lblProcedenciaSalida.Size = new System.Drawing.Size(84, 19);
            this.lblProcedenciaSalida.TabIndex = 11;
            this.lblProcedenciaSalida.Text = "Procedencia:";
            // 
            // txtProcedenciaSalida
            // 
            // 
            // 
            // 
            this.txtProcedenciaSalida.CustomButton.Image = null;
            this.txtProcedenciaSalida.CustomButton.Location = new System.Drawing.Point(258, 1);
            this.txtProcedenciaSalida.CustomButton.Name = "";
            this.txtProcedenciaSalida.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtProcedenciaSalida.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtProcedenciaSalida.CustomButton.TabIndex = 1;
            this.txtProcedenciaSalida.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtProcedenciaSalida.CustomButton.UseSelectable = true;
            this.txtProcedenciaSalida.CustomButton.Visible = false;
            this.txtProcedenciaSalida.Enabled = false;
            this.txtProcedenciaSalida.Lines = new string[0];
            this.txtProcedenciaSalida.Location = new System.Drawing.Point(10, 336);
            this.txtProcedenciaSalida.MaxLength = 32767;
            this.txtProcedenciaSalida.Name = "txtProcedenciaSalida";
            this.txtProcedenciaSalida.PasswordChar = '\0';
            this.txtProcedenciaSalida.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtProcedenciaSalida.SelectedText = "";
            this.txtProcedenciaSalida.SelectionLength = 0;
            this.txtProcedenciaSalida.SelectionStart = 0;
            this.txtProcedenciaSalida.ShortcutsEnabled = true;
            this.txtProcedenciaSalida.Size = new System.Drawing.Size(280, 23);
            this.txtProcedenciaSalida.TabIndex = 12;
            this.txtProcedenciaSalida.UseSelectable = true;
            this.txtProcedenciaSalida.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtProcedenciaSalida.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblCantidadSalida
            // 
            this.lblCantidadSalida.AutoSize = true;
            this.lblCantidadSalida.Location = new System.Drawing.Point(303, 314);
            this.lblCantidadSalida.Name = "lblCantidadSalida";
            this.lblCantidadSalida.Size = new System.Drawing.Size(117, 19);
            this.lblCantidadSalida.TabIndex = 13;
            this.lblCantidadSalida.Text = "Cantidad a retirar:";
            // 
            // nudCantidadSalida
            // 
            this.nudCantidadSalida.Enabled = false;
            this.nudCantidadSalida.Location = new System.Drawing.Point(303, 336);
            this.nudCantidadSalida.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.nudCantidadSalida.Name = "nudCantidadSalida";
            this.nudCantidadSalida.Size = new System.Drawing.Size(120, 20);
            this.nudCantidadSalida.TabIndex = 14;
            // 
            // lblObservacionesSalida
            // 
            this.lblObservacionesSalida.AutoSize = true;
            this.lblObservacionesSalida.Location = new System.Drawing.Point(433, 314);
            this.lblObservacionesSalida.Name = "lblObservacionesSalida";
            this.lblObservacionesSalida.Size = new System.Drawing.Size(98, 19);
            this.lblObservacionesSalida.TabIndex = 15;
            this.lblObservacionesSalida.Text = "Observaciones:";
            // 
            // txtObservacionesSalida
            // 
            // 
            // 
            // 
            this.txtObservacionesSalida.CustomButton.Image = null;
            this.txtObservacionesSalida.CustomButton.Location = new System.Drawing.Point(216, 1);
            this.txtObservacionesSalida.CustomButton.Name = "";
            this.txtObservacionesSalida.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtObservacionesSalida.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtObservacionesSalida.CustomButton.TabIndex = 1;
            this.txtObservacionesSalida.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtObservacionesSalida.CustomButton.UseSelectable = true;
            this.txtObservacionesSalida.CustomButton.Visible = false;
            this.txtObservacionesSalida.Enabled = false;
            this.txtObservacionesSalida.Lines = new string[0];
            this.txtObservacionesSalida.Location = new System.Drawing.Point(433, 336);
            this.txtObservacionesSalida.MaxLength = 32767;
            this.txtObservacionesSalida.Name = "txtObservacionesSalida";
            this.txtObservacionesSalida.PasswordChar = '\0';
            this.txtObservacionesSalida.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtObservacionesSalida.SelectedText = "";
            this.txtObservacionesSalida.SelectionLength = 0;
            this.txtObservacionesSalida.SelectionStart = 0;
            this.txtObservacionesSalida.ShortcutsEnabled = true;
            this.txtObservacionesSalida.Size = new System.Drawing.Size(238, 23);
            this.txtObservacionesSalida.TabIndex = 16;
            this.txtObservacionesSalida.UseSelectable = true;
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
            this.btnRegistrarSalida.Location = new System.Drawing.Point(10, 403);
            this.btnRegistrarSalida.Name = "btnRegistrarSalida";
            this.btnRegistrarSalida.Size = new System.Drawing.Size(717, 45);
            this.btnRegistrarSalida.TabIndex = 17;
            this.btnRegistrarSalida.Text = "📤 REGISTRAR SALIDA";
            this.btnRegistrarSalida.UseVisualStyleBackColor = false;
            this.btnRegistrarSalida.Click += new System.EventHandler(this.btnRegistrarSalida_Click);
            // 
            // panelEntrada
            // 
            this.panelEntrada.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelEntrada.Controls.Add(this.lblTituloEntrada);
            this.panelEntrada.Controls.Add(this.lblFechaEntrada);
            this.panelEntrada.Controls.Add(this.dtpFechaEntrada);
            this.panelEntrada.Controls.Add(this.lblFolioEntrada);
            this.panelEntrada.Controls.Add(this.txtFolioEntrada);
            this.panelEntrada.Controls.Add(this.lblProductorEntrada);
            this.panelEntrada.Controls.Add(this.cmbProductorEntrada);
            this.panelEntrada.Controls.Add(this.lblTipoEntrada);
            this.panelEntrada.Controls.Add(this.cmbTipoEntrada);
            this.panelEntrada.Controls.Add(this.lblAlmacenamientoEntrada);
            this.panelEntrada.Controls.Add(this.cmbAlmacenamientoEntrada);
            this.panelEntrada.Controls.Add(this.lblLogoEntrada);
            this.panelEntrada.Controls.Add(this.txtLogoEntrada);
            this.panelEntrada.Controls.Add(this.lblVariedadEntrada);
            this.panelEntrada.Controls.Add(this.cmbVariedadEntrada);
            this.panelEntrada.Controls.Add(this.lblChoferEntrada);
            this.panelEntrada.Controls.Add(this.cmbChoferEntrada);
            this.panelEntrada.Controls.Add(this.lblDestinoEntrada);
            this.panelEntrada.Controls.Add(this.txtDestinoEntrada);
            this.panelEntrada.Controls.Add(this.lblProcedenciaEntrada);
            this.panelEntrada.Controls.Add(this.txtProcedenciaEntrada);
            this.panelEntrada.Controls.Add(this.lblCantidadEntrada);
            this.panelEntrada.Controls.Add(this.nudCantidadEntrada);
            this.panelEntrada.Controls.Add(this.lblObservacionesEntrada);
            this.panelEntrada.Controls.Add(this.txtObservacionesEntrada);
            this.panelEntrada.Controls.Add(this.btnRegistrarEntrada);
            this.panelEntrada.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelEntrada.Location = new System.Drawing.Point(10, 10);
            this.panelEntrada.Name = "panelEntrada";
            this.panelEntrada.Padding = new System.Windows.Forms.Padding(10);
            this.panelEntrada.Size = new System.Drawing.Size(600, 470);
            this.panelEntrada.TabIndex = 1;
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
            // 
            // lblFechaEntrada
            // 
            this.lblFechaEntrada.AutoSize = true;
            this.lblFechaEntrada.Location = new System.Drawing.Point(10, 46);
            this.lblFechaEntrada.Name = "lblFechaEntrada";
            this.lblFechaEntrada.Size = new System.Drawing.Size(46, 19);
            this.lblFechaEntrada.TabIndex = 1;
            this.lblFechaEntrada.Text = "Fecha:";
            // 
            // dtpFechaEntrada
            // 
            this.dtpFechaEntrada.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaEntrada.Location = new System.Drawing.Point(10, 68);
            this.dtpFechaEntrada.Name = "dtpFechaEntrada";
            this.dtpFechaEntrada.Size = new System.Drawing.Size(120, 20);
            this.dtpFechaEntrada.TabIndex = 2;
            // 
            // lblFolioEntrada
            // 
            this.lblFolioEntrada.AutoSize = true;
            this.lblFolioEntrada.Location = new System.Drawing.Point(150, 46);
            this.lblFolioEntrada.Name = "lblFolioEntrada";
            this.lblFolioEntrada.Size = new System.Drawing.Size(41, 19);
            this.lblFolioEntrada.TabIndex = 3;
            this.lblFolioEntrada.Text = "Folio:";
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
            this.txtFolioEntrada.Location = new System.Drawing.Point(150, 68);
            this.txtFolioEntrada.MaxLength = 32767;
            this.txtFolioEntrada.Name = "txtFolioEntrada";
            this.txtFolioEntrada.PasswordChar = '\0';
            this.txtFolioEntrada.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFolioEntrada.SelectedText = "";
            this.txtFolioEntrada.SelectionLength = 0;
            this.txtFolioEntrada.SelectionStart = 0;
            this.txtFolioEntrada.ShortcutsEnabled = true;
            this.txtFolioEntrada.Size = new System.Drawing.Size(150, 23);
            this.txtFolioEntrada.TabIndex = 4;
            this.txtFolioEntrada.UseSelectable = true;
            this.txtFolioEntrada.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFolioEntrada.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblProductorEntrada
            // 
            this.lblProductorEntrada.AutoSize = true;
            this.lblProductorEntrada.Location = new System.Drawing.Point(13, 116);
            this.lblProductorEntrada.Name = "lblProductorEntrada";
            this.lblProductorEntrada.Size = new System.Drawing.Size(72, 19);
            this.lblProductorEntrada.TabIndex = 5;
            this.lblProductorEntrada.Text = "Productor:";
            // 
            // cmbProductorEntrada
            // 
            this.cmbProductorEntrada.ItemHeight = 23;
            this.cmbProductorEntrada.Location = new System.Drawing.Point(13, 138);
            this.cmbProductorEntrada.Name = "cmbProductorEntrada";
            this.cmbProductorEntrada.Size = new System.Drawing.Size(290, 29);
            this.cmbProductorEntrada.TabIndex = 6;
            this.cmbProductorEntrada.UseSelectable = true;
            // 
            // lblTipoEntrada
            // 
            this.lblTipoEntrada.AutoSize = true;
            this.lblTipoEntrada.Location = new System.Drawing.Point(313, 116);
            this.lblTipoEntrada.Name = "lblTipoEntrada";
            this.lblTipoEntrada.Size = new System.Drawing.Size(38, 19);
            this.lblTipoEntrada.TabIndex = 7;
            this.lblTipoEntrada.Text = "Tipo:";
            // 
            // cmbTipoEntrada
            // 
            this.cmbTipoEntrada.ItemHeight = 23;
            this.cmbTipoEntrada.Items.AddRange(new object[] {
            "LLENOS",
            "VACIOS"});
            this.cmbTipoEntrada.Location = new System.Drawing.Point(313, 138);
            this.cmbTipoEntrada.Name = "cmbTipoEntrada";
            this.cmbTipoEntrada.Size = new System.Drawing.Size(120, 29);
            this.cmbTipoEntrada.TabIndex = 8;
            this.cmbTipoEntrada.UseSelectable = true;
            // 
            // lblAlmacenamientoEntrada
            // 
            this.lblAlmacenamientoEntrada.AutoSize = true;
            this.lblAlmacenamientoEntrada.Location = new System.Drawing.Point(443, 116);
            this.lblAlmacenamientoEntrada.Name = "lblAlmacenamientoEntrada";
            this.lblAlmacenamientoEntrada.Size = new System.Drawing.Size(111, 19);
            this.lblAlmacenamientoEntrada.TabIndex = 9;
            this.lblAlmacenamientoEntrada.Text = "Almacenamiento:";
            // 
            // cmbAlmacenamientoEntrada
            // 
            this.cmbAlmacenamientoEntrada.ItemHeight = 23;
            this.cmbAlmacenamientoEntrada.Items.AddRange(new object[] {
            "ATMOSFERA",
            "CONVENCIONAL"});
            this.cmbAlmacenamientoEntrada.Location = new System.Drawing.Point(443, 138);
            this.cmbAlmacenamientoEntrada.Name = "cmbAlmacenamientoEntrada";
            this.cmbAlmacenamientoEntrada.Size = new System.Drawing.Size(140, 29);
            this.cmbAlmacenamientoEntrada.TabIndex = 10;
            this.cmbAlmacenamientoEntrada.UseSelectable = true;
            // 
            // lblLogoEntrada
            // 
            this.lblLogoEntrada.AutoSize = true;
            this.lblLogoEntrada.Location = new System.Drawing.Point(13, 186);
            this.lblLogoEntrada.Name = "lblLogoEntrada";
            this.lblLogoEntrada.Size = new System.Drawing.Size(42, 19);
            this.lblLogoEntrada.TabIndex = 11;
            this.lblLogoEntrada.Text = "Logo:";
            // 
            // txtLogoEntrada
            // 
            // 
            // 
            // 
            this.txtLogoEntrada.CustomButton.Image = null;
            this.txtLogoEntrada.CustomButton.Location = new System.Drawing.Point(178, 1);
            this.txtLogoEntrada.CustomButton.Name = "";
            this.txtLogoEntrada.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtLogoEntrada.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtLogoEntrada.CustomButton.TabIndex = 1;
            this.txtLogoEntrada.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtLogoEntrada.CustomButton.UseSelectable = true;
            this.txtLogoEntrada.CustomButton.Visible = false;
            this.txtLogoEntrada.Lines = new string[0];
            this.txtLogoEntrada.Location = new System.Drawing.Point(13, 208);
            this.txtLogoEntrada.MaxLength = 32767;
            this.txtLogoEntrada.Name = "txtLogoEntrada";
            this.txtLogoEntrada.PasswordChar = '\0';
            this.txtLogoEntrada.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtLogoEntrada.SelectedText = "";
            this.txtLogoEntrada.SelectionLength = 0;
            this.txtLogoEntrada.SelectionStart = 0;
            this.txtLogoEntrada.ShortcutsEnabled = true;
            this.txtLogoEntrada.Size = new System.Drawing.Size(200, 23);
            this.txtLogoEntrada.TabIndex = 12;
            this.txtLogoEntrada.UseSelectable = true;
            this.txtLogoEntrada.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtLogoEntrada.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblVariedadEntrada
            // 
            this.lblVariedadEntrada.AutoSize = true;
            this.lblVariedadEntrada.Location = new System.Drawing.Point(223, 186);
            this.lblVariedadEntrada.Name = "lblVariedadEntrada";
            this.lblVariedadEntrada.Size = new System.Drawing.Size(63, 19);
            this.lblVariedadEntrada.TabIndex = 13;
            this.lblVariedadEntrada.Text = "Variedad:";
            // 
            // cmbVariedadEntrada
            // 
            this.cmbVariedadEntrada.ItemHeight = 23;
            this.cmbVariedadEntrada.Location = new System.Drawing.Point(223, 208);
            this.cmbVariedadEntrada.Name = "cmbVariedadEntrada";
            this.cmbVariedadEntrada.Size = new System.Drawing.Size(180, 29);
            this.cmbVariedadEntrada.TabIndex = 14;
            this.cmbVariedadEntrada.UseSelectable = true;
            // 
            // lblChoferEntrada
            // 
            this.lblChoferEntrada.AutoSize = true;
            this.lblChoferEntrada.Location = new System.Drawing.Point(413, 186);
            this.lblChoferEntrada.Name = "lblChoferEntrada";
            this.lblChoferEntrada.Size = new System.Drawing.Size(53, 19);
            this.lblChoferEntrada.TabIndex = 15;
            this.lblChoferEntrada.Text = "Chofer:";
            // 
            // cmbChoferEntrada
            // 
            this.cmbChoferEntrada.ItemHeight = 23;
            this.cmbChoferEntrada.Location = new System.Drawing.Point(413, 208);
            this.cmbChoferEntrada.Name = "cmbChoferEntrada";
            this.cmbChoferEntrada.Size = new System.Drawing.Size(170, 29);
            this.cmbChoferEntrada.TabIndex = 16;
            this.cmbChoferEntrada.UseSelectable = true;
            // 
            // lblDestinoEntrada
            // 
            this.lblDestinoEntrada.AutoSize = true;
            this.lblDestinoEntrada.Location = new System.Drawing.Point(13, 257);
            this.lblDestinoEntrada.Name = "lblDestinoEntrada";
            this.lblDestinoEntrada.Size = new System.Drawing.Size(55, 19);
            this.lblDestinoEntrada.TabIndex = 17;
            this.lblDestinoEntrada.Text = "Destino:";
            // 
            // txtDestinoEntrada
            // 
            // 
            // 
            // 
            this.txtDestinoEntrada.CustomButton.Image = null;
            this.txtDestinoEntrada.CustomButton.Location = new System.Drawing.Point(258, 1);
            this.txtDestinoEntrada.CustomButton.Name = "";
            this.txtDestinoEntrada.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtDestinoEntrada.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtDestinoEntrada.CustomButton.TabIndex = 1;
            this.txtDestinoEntrada.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtDestinoEntrada.CustomButton.UseSelectable = true;
            this.txtDestinoEntrada.CustomButton.Visible = false;
            this.txtDestinoEntrada.Lines = new string[0];
            this.txtDestinoEntrada.Location = new System.Drawing.Point(13, 280);
            this.txtDestinoEntrada.MaxLength = 32767;
            this.txtDestinoEntrada.Name = "txtDestinoEntrada";
            this.txtDestinoEntrada.PasswordChar = '\0';
            this.txtDestinoEntrada.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtDestinoEntrada.SelectedText = "";
            this.txtDestinoEntrada.SelectionLength = 0;
            this.txtDestinoEntrada.SelectionStart = 0;
            this.txtDestinoEntrada.ShortcutsEnabled = true;
            this.txtDestinoEntrada.Size = new System.Drawing.Size(280, 23);
            this.txtDestinoEntrada.TabIndex = 18;
            this.txtDestinoEntrada.UseSelectable = true;
            this.txtDestinoEntrada.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtDestinoEntrada.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblProcedenciaEntrada
            // 
            this.lblProcedenciaEntrada.AutoSize = true;
            this.lblProcedenciaEntrada.Location = new System.Drawing.Point(303, 257);
            this.lblProcedenciaEntrada.Name = "lblProcedenciaEntrada";
            this.lblProcedenciaEntrada.Size = new System.Drawing.Size(84, 19);
            this.lblProcedenciaEntrada.TabIndex = 19;
            this.lblProcedenciaEntrada.Text = "Procedencia:";
            // 
            // txtProcedenciaEntrada
            // 
            // 
            // 
            // 
            this.txtProcedenciaEntrada.CustomButton.Image = null;
            this.txtProcedenciaEntrada.CustomButton.Location = new System.Drawing.Point(255, 1);
            this.txtProcedenciaEntrada.CustomButton.Name = "";
            this.txtProcedenciaEntrada.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtProcedenciaEntrada.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtProcedenciaEntrada.CustomButton.TabIndex = 1;
            this.txtProcedenciaEntrada.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtProcedenciaEntrada.CustomButton.UseSelectable = true;
            this.txtProcedenciaEntrada.CustomButton.Visible = false;
            this.txtProcedenciaEntrada.Lines = new string[0];
            this.txtProcedenciaEntrada.Location = new System.Drawing.Point(303, 280);
            this.txtProcedenciaEntrada.MaxLength = 32767;
            this.txtProcedenciaEntrada.Name = "txtProcedenciaEntrada";
            this.txtProcedenciaEntrada.PasswordChar = '\0';
            this.txtProcedenciaEntrada.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtProcedenciaEntrada.SelectedText = "";
            this.txtProcedenciaEntrada.SelectionLength = 0;
            this.txtProcedenciaEntrada.SelectionStart = 0;
            this.txtProcedenciaEntrada.ShortcutsEnabled = true;
            this.txtProcedenciaEntrada.Size = new System.Drawing.Size(277, 23);
            this.txtProcedenciaEntrada.TabIndex = 20;
            this.txtProcedenciaEntrada.UseSelectable = true;
            this.txtProcedenciaEntrada.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtProcedenciaEntrada.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblCantidadEntrada
            // 
            this.lblCantidadEntrada.AutoSize = true;
            this.lblCantidadEntrada.Location = new System.Drawing.Point(13, 314);
            this.lblCantidadEntrada.Name = "lblCantidadEntrada";
            this.lblCantidadEntrada.Size = new System.Drawing.Size(65, 19);
            this.lblCantidadEntrada.TabIndex = 21;
            this.lblCantidadEntrada.Text = "Cantidad:";
            // 
            // nudCantidadEntrada
            // 
            this.nudCantidadEntrada.Location = new System.Drawing.Point(13, 336);
            this.nudCantidadEntrada.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.nudCantidadEntrada.Name = "nudCantidadEntrada";
            this.nudCantidadEntrada.Size = new System.Drawing.Size(120, 20);
            this.nudCantidadEntrada.TabIndex = 22;
            // 
            // lblObservacionesEntrada
            // 
            this.lblObservacionesEntrada.AutoSize = true;
            this.lblObservacionesEntrada.Location = new System.Drawing.Point(150, 314);
            this.lblObservacionesEntrada.Name = "lblObservacionesEntrada";
            this.lblObservacionesEntrada.Size = new System.Drawing.Size(98, 19);
            this.lblObservacionesEntrada.TabIndex = 23;
            this.lblObservacionesEntrada.Text = "Observaciones:";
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
            this.txtObservacionesEntrada.Location = new System.Drawing.Point(150, 336);
            this.txtObservacionesEntrada.MaxLength = 32767;
            this.txtObservacionesEntrada.Name = "txtObservacionesEntrada";
            this.txtObservacionesEntrada.PasswordChar = '\0';
            this.txtObservacionesEntrada.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtObservacionesEntrada.SelectedText = "";
            this.txtObservacionesEntrada.SelectionLength = 0;
            this.txtObservacionesEntrada.SelectionStart = 0;
            this.txtObservacionesEntrada.ShortcutsEnabled = true;
            this.txtObservacionesEntrada.Size = new System.Drawing.Size(430, 23);
            this.txtObservacionesEntrada.TabIndex = 24;
            this.txtObservacionesEntrada.UseSelectable = true;
            this.txtObservacionesEntrada.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtObservacionesEntrada.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btnRegistrarEntrada
            // 
            this.btnRegistrarEntrada.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnRegistrarEntrada.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrarEntrada.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegistrarEntrada.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarEntrada.Location = new System.Drawing.Point(13, 403);
            this.btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            this.btnRegistrarEntrada.Size = new System.Drawing.Size(570, 45);
            this.btnRegistrarEntrada.TabIndex = 25;
            this.btnRegistrarEntrada.Text = "✅ REGISTRAR ENTRADA";
            this.btnRegistrarEntrada.UseVisualStyleBackColor = false;
            this.btnRegistrarEntrada.Click += new System.EventHandler(this.btnRegistrarEntrada_Click);
            // 
            // InventarioCajonesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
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
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;

        private MetroFramework.Controls.MetroGrid gridMovimientos;
        private MetroFramework.Controls.MetroGrid gridEntradasDisponibles;

        // Controles ENTRADA
        private MetroFramework.Controls.MetroLabel lblTituloEntrada;
        private MetroFramework.Controls.MetroLabel lblFechaEntrada;
        private System.Windows.Forms.DateTimePicker dtpFechaEntrada;
        private MetroFramework.Controls.MetroLabel lblFolioEntrada;
        private MetroFramework.Controls.MetroTextBox txtFolioEntrada;
        private MetroFramework.Controls.MetroLabel lblProductorEntrada;
        private MetroFramework.Controls.MetroComboBox cmbProductorEntrada;
        private MetroFramework.Controls.MetroLabel lblTipoEntrada;
        private MetroFramework.Controls.MetroComboBox cmbTipoEntrada;
        private MetroFramework.Controls.MetroLabel lblAlmacenamientoEntrada;
        private MetroFramework.Controls.MetroComboBox cmbAlmacenamientoEntrada;
        private MetroFramework.Controls.MetroLabel lblLogoEntrada;
        private MetroFramework.Controls.MetroTextBox txtLogoEntrada;
        private MetroFramework.Controls.MetroLabel lblVariedadEntrada;
        private MetroFramework.Controls.MetroComboBox cmbVariedadEntrada;
        private MetroFramework.Controls.MetroLabel lblChoferEntrada;
        private MetroFramework.Controls.MetroComboBox cmbChoferEntrada;
        private MetroFramework.Controls.MetroLabel lblDestinoEntrada;
        private MetroFramework.Controls.MetroTextBox txtDestinoEntrada;
        private MetroFramework.Controls.MetroLabel lblProcedenciaEntrada;
        private MetroFramework.Controls.MetroTextBox txtProcedenciaEntrada;
        private MetroFramework.Controls.MetroLabel lblObservacionesEntrada;
        private MetroFramework.Controls.MetroTextBox txtObservacionesEntrada;
        private MetroFramework.Controls.MetroLabel lblCantidadEntrada;
        private System.Windows.Forms.NumericUpDown nudCantidadEntrada;
        private System.Windows.Forms.Button btnRegistrarEntrada;

        // Controles SALIDA
        private MetroFramework.Controls.MetroLabel lblTituloSalida;
        private MetroFramework.Controls.MetroLabel lblFolioSalida;
        private MetroFramework.Controls.MetroTextBox txtFolioSalida;
        private MetroFramework.Controls.MetroLabel lblEntradasDisponibles;
        private MetroFramework.Controls.MetroLabel lblEntradaSeleccionada;
        private System.Windows.Forms.Button btnSeleccionarEntrada;
        private MetroFramework.Controls.MetroLabel lblChoferSalida;
        private MetroFramework.Controls.MetroComboBox cmbChoferSalida;
        private MetroFramework.Controls.MetroLabel lblDestinoSalida;
        private MetroFramework.Controls.MetroTextBox txtDestinoSalida;
        private MetroFramework.Controls.MetroLabel lblProcedenciaSalida;
        private MetroFramework.Controls.MetroTextBox txtProcedenciaSalida;
        private MetroFramework.Controls.MetroLabel lblObservacionesSalida;
        private MetroFramework.Controls.MetroTextBox txtObservacionesSalida;
        private MetroFramework.Controls.MetroLabel lblCantidadSalida;
        private System.Windows.Forms.NumericUpDown nudCantidadSalida;
        private System.Windows.Forms.Button btnRegistrarSalida;
    }
}