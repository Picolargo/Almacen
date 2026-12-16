using System;
using System.Drawing;
using System.Windows.Forms;

namespace Almacen
{
    partial class EditarMovimientoCajonesForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private Panel panelCabecera;
        private Panel panelPie;
        private Panel panelContenido;
        private TableLayoutPanel tabla;
        private Label lblTitulo;
        private Label lblDescripcion;
        private Label lblAviso;
        private Button btnGuardar;
        private Button btnCancelar;
        private Panel pnlFecha;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Panel pnlFolio;
        private Label lblFolio;
        private TextBox txtFolio;
        private Panel pnlProductor;
        private Label lblProductor;
        private ComboBox cmbProductor;
        private Panel pnlLogo;
        private Label lblLogo;
        private ComboBox cmbLogo;
        private Panel pnlAlmacenamiento;
        private Label lblAlmacenamiento;
        private ComboBox cmbAlmacenamiento;
        private Panel pnlVariedad;
        private Label lblVariedad;
        private ComboBox cmbVariedad;
        private Panel pnlUbicacion;
        private Label lblUbicacion;
        private ComboBox cmbUbicacion;
        private Panel pnlChofer;
        private Label lblChofer;
        private ComboBox cmbChofer;
        private Panel pnlCantidad;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Panel pnlTipo;
        private Label lblTipo;
        private TextBox txtTipo;
        private Panel pnlDestino;
        private Label lblDestino;
        private TextBox txtDestino;
        private Panel pnlProcedencia;
        private Label lblProcedencia;
        private TextBox txtProcedencia;
        private Panel pnlObservaciones;
        private Label lblObservaciones;
        private TextBox txtObservaciones;
        private Panel pnlSalidasAsociadas;
        private Label lblTituloSalidas;
        private DataGridView gridSalidasAsociadas;
        private Button btnEditarSalidaAsociada;
        private Button btnEliminarSalidaAsociada;

        private void InitializeComponent()
        {
            this.panelCabecera = new System.Windows.Forms.Panel();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelPie = new System.Windows.Forms.Panel();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.panelContenido = new System.Windows.Forms.Panel();
            this.tabla = new System.Windows.Forms.TableLayoutPanel();
            this.pnlFecha = new System.Windows.Forms.Panel();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblFecha = new System.Windows.Forms.Label();
            this.pnlFolio = new System.Windows.Forms.Panel();
            this.txtFolio = new System.Windows.Forms.TextBox();
            this.lblFolio = new System.Windows.Forms.Label();
            this.pnlProductor = new System.Windows.Forms.Panel();
            this.cmbProductor = new System.Windows.Forms.ComboBox();
            this.lblProductor = new System.Windows.Forms.Label();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.cmbLogo = new System.Windows.Forms.ComboBox();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlAlmacenamiento = new System.Windows.Forms.Panel();
            this.cmbAlmacenamiento = new System.Windows.Forms.ComboBox();
            this.lblAlmacenamiento = new System.Windows.Forms.Label();
            this.pnlVariedad = new System.Windows.Forms.Panel();
            this.cmbVariedad = new System.Windows.Forms.ComboBox();
            this.lblVariedad = new System.Windows.Forms.Label();
            this.pnlUbicacion = new System.Windows.Forms.Panel();
            this.cmbUbicacion = new System.Windows.Forms.ComboBox();
            this.lblUbicacion = new System.Windows.Forms.Label();
            this.pnlChofer = new System.Windows.Forms.Panel();
            this.cmbChofer = new System.Windows.Forms.ComboBox();
            this.lblChofer = new System.Windows.Forms.Label();
            this.pnlCantidad = new System.Windows.Forms.Panel();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.pnlTipo = new System.Windows.Forms.Panel();
            this.txtTipo = new System.Windows.Forms.TextBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.pnlDestino = new System.Windows.Forms.Panel();
            this.txtDestino = new System.Windows.Forms.TextBox();
            this.lblDestino = new System.Windows.Forms.Label();
            this.pnlProcedencia = new System.Windows.Forms.Panel();
            this.txtProcedencia = new System.Windows.Forms.TextBox();
            this.lblProcedencia = new System.Windows.Forms.Label();
            this.pnlObservaciones = new System.Windows.Forms.Panel();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.lblAviso = new System.Windows.Forms.Label();
            this.pnlSalidasAsociadas = new System.Windows.Forms.Panel();
            this.btnEliminarSalidaAsociada = new System.Windows.Forms.Button();
            this.btnEditarSalidaAsociada = new System.Windows.Forms.Button();
            this.gridSalidasAsociadas = new System.Windows.Forms.DataGridView();
            this.lblTituloSalidas = new System.Windows.Forms.Label();
            this.panelCabecera.SuspendLayout();
            this.panelPie.SuspendLayout();
            this.panelContenido.SuspendLayout();
            this.tabla.SuspendLayout();
            this.pnlFecha.SuspendLayout();
            this.pnlFolio.SuspendLayout();
            this.pnlProductor.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlAlmacenamiento.SuspendLayout();
            this.pnlVariedad.SuspendLayout();
            this.pnlUbicacion.SuspendLayout();
            this.pnlChofer.SuspendLayout();
            this.pnlCantidad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.pnlTipo.SuspendLayout();
            this.pnlDestino.SuspendLayout();
            this.pnlProcedencia.SuspendLayout();
            this.pnlObservaciones.SuspendLayout();
            this.pnlSalidasAsociadas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSalidasAsociadas)).BeginInit();
            this.SuspendLayout();
            // 
            // panelCabecera
            // 
            this.panelCabecera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(70)))), ((int)(((byte)(112)))));
            this.panelCabecera.Controls.Add(this.lblDescripcion);
            this.panelCabecera.Controls.Add(this.lblTitulo);
            this.panelCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCabecera.Location = new System.Drawing.Point(20, 60);
            this.panelCabecera.Name = "panelCabecera";
            this.panelCabecera.Padding = new System.Windows.Forms.Padding(22, 12, 20, 8);
            this.panelCabecera.Size = new System.Drawing.Size(910, 90);
            this.panelCabecera.TabIndex = 2;
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(235)))), ((int)(((byte)(245)))));
            this.lblDescripcion.Location = new System.Drawing.Point(22, 50);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(868, 32);
            this.lblDescripcion.TabIndex = 0;
            this.lblDescripcion.Text = "Modifica los datos y presiona Guardar cambios.";
            // 
            // lblTitulo
            // 
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(22, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(868, 38);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "EDITAR MOVIMIENTO";
            // 
            // panelPie
            // 
            this.panelPie.BackColor = System.Drawing.Color.White;
            this.panelPie.Controls.Add(this.btnGuardar);
            this.panelPie.Controls.Add(this.btnCancelar);
            this.panelPie.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelPie.Location = new System.Drawing.Point(20, 588);
            this.panelPie.Name = "panelPie";
            this.panelPie.Padding = new System.Windows.Forms.Padding(12);
            this.panelPie.Size = new System.Drawing.Size(910, 67);
            this.panelPie.TabIndex = 1;
            this.panelPie.Resize += new System.EventHandler(this.panelPie_Resize);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(1260, 14);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(176, 39);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "GUARDAR CAMBIOS";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCancelar.Location = new System.Drawing.Point(1441, 14);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(155, 39);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "CANCELAR";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // panelContenido
            // 
            this.panelContenido.AutoScroll = true;
            this.panelContenido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.panelContenido.Controls.Add(this.tabla);
            this.panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Location = new System.Drawing.Point(20, 150);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Padding = new System.Windows.Forms.Padding(15, 18, 15, 0);
            this.panelContenido.Size = new System.Drawing.Size(910, 438);
            this.panelContenido.TabIndex = 0;
            // 
            // tabla
            // 
            this.tabla.ColumnCount = 2;
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabla.Controls.Add(this.pnlFecha, 0, 0);
            this.tabla.Controls.Add(this.pnlFolio, 1, 0);
            this.tabla.Controls.Add(this.pnlProductor, 0, 1);
            this.tabla.Controls.Add(this.pnlLogo, 1, 1);
            this.tabla.Controls.Add(this.pnlAlmacenamiento, 0, 2);
            this.tabla.Controls.Add(this.pnlVariedad, 1, 2);
            this.tabla.Controls.Add(this.pnlUbicacion, 0, 3);
            this.tabla.Controls.Add(this.pnlChofer, 1, 3);
            this.tabla.Controls.Add(this.pnlCantidad, 0, 4);
            this.tabla.Controls.Add(this.pnlTipo, 1, 4);
            this.tabla.Controls.Add(this.pnlDestino, 0, 5);
            this.tabla.Controls.Add(this.pnlProcedencia, 1, 5);
            this.tabla.Controls.Add(this.pnlObservaciones, 0, 6);
            this.tabla.Controls.Add(this.lblAviso, 0, 7);
            this.tabla.Controls.Add(this.pnlSalidasAsociadas, 0, 8);
            this.tabla.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabla.Location = new System.Drawing.Point(15, 18);
            this.tabla.Name = "tabla";
            this.tabla.RowCount = 9;
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tabla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tabla.Size = new System.Drawing.Size(863, 640);
            this.tabla.TabIndex = 0;
            // 
            // pnlFecha
            // 
            this.pnlFecha.Controls.Add(this.dtpFecha);
            this.pnlFecha.Controls.Add(this.lblFecha);
            this.pnlFecha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFecha.Location = new System.Drawing.Point(0, 0);
            this.pnlFecha.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFecha.Name = "pnlFecha";
            this.pnlFecha.Padding = new System.Windows.Forms.Padding(7, 1, 14, 4);
            this.pnlFecha.Size = new System.Drawing.Size(431, 56);
            this.pnlFecha.TabIndex = 0;
            // 
            // dtpFecha
            // 
            this.dtpFecha.Dock = System.Windows.Forms.DockStyle.Top;
            this.dtpFecha.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(7, 20);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(410, 25);
            this.dtpFecha.TabIndex = 0;
            // 
            // lblFecha
            // 
            this.lblFecha.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblFecha.Location = new System.Drawing.Point(7, 1);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(410, 19);
            this.lblFecha.TabIndex = 1;
            this.lblFecha.Text = "Fecha";
            // 
            // pnlFolio
            // 
            this.pnlFolio.Controls.Add(this.txtFolio);
            this.pnlFolio.Controls.Add(this.lblFolio);
            this.pnlFolio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFolio.Location = new System.Drawing.Point(431, 0);
            this.pnlFolio.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFolio.Name = "pnlFolio";
            this.pnlFolio.Padding = new System.Windows.Forms.Padding(7, 1, 14, 4);
            this.pnlFolio.Size = new System.Drawing.Size(432, 56);
            this.pnlFolio.TabIndex = 1;
            // 
            // txtFolio
            // 
            this.txtFolio.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtFolio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFolio.Location = new System.Drawing.Point(7, 20);
            this.txtFolio.Name = "txtFolio";
            this.txtFolio.Size = new System.Drawing.Size(411, 25);
            this.txtFolio.TabIndex = 0;
            // 
            // lblFolio
            // 
            this.lblFolio.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFolio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFolio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblFolio.Location = new System.Drawing.Point(7, 1);
            this.lblFolio.Name = "lblFolio";
            this.lblFolio.Size = new System.Drawing.Size(411, 19);
            this.lblFolio.TabIndex = 1;
            this.lblFolio.Text = "Folio";
            // 
            // pnlProductor
            // 
            this.pnlProductor.Controls.Add(this.cmbProductor);
            this.pnlProductor.Controls.Add(this.lblProductor);
            this.pnlProductor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProductor.Location = new System.Drawing.Point(0, 56);
            this.pnlProductor.Margin = new System.Windows.Forms.Padding(0);
            this.pnlProductor.Name = "pnlProductor";
            this.pnlProductor.Padding = new System.Windows.Forms.Padding(7, 1, 14, 4);
            this.pnlProductor.Size = new System.Drawing.Size(431, 56);
            this.pnlProductor.TabIndex = 2;
            // 
            // cmbProductor
            // 
            this.cmbProductor.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbProductor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProductor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbProductor.Location = new System.Drawing.Point(7, 20);
            this.cmbProductor.Name = "cmbProductor";
            this.cmbProductor.Size = new System.Drawing.Size(410, 25);
            this.cmbProductor.TabIndex = 0;
            // 
            // lblProductor
            // 
            this.lblProductor.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblProductor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProductor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblProductor.Location = new System.Drawing.Point(7, 1);
            this.lblProductor.Name = "lblProductor";
            this.lblProductor.Size = new System.Drawing.Size(410, 19);
            this.lblProductor.TabIndex = 1;
            this.lblProductor.Text = "Productor";
            // 
            // pnlLogo
            // 
            this.pnlLogo.Controls.Add(this.cmbLogo);
            this.pnlLogo.Controls.Add(this.lblLogo);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLogo.Location = new System.Drawing.Point(431, 56);
            this.pnlLogo.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Padding = new System.Windows.Forms.Padding(7, 1, 14, 4);
            this.pnlLogo.Size = new System.Drawing.Size(432, 56);
            this.pnlLogo.TabIndex = 3;
            // 
            // cmbLogo
            // 
            this.cmbLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbLogo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLogo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbLogo.Location = new System.Drawing.Point(7, 20);
            this.cmbLogo.Name = "cmbLogo";
            this.cmbLogo.Size = new System.Drawing.Size(411, 25);
            this.cmbLogo.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblLogo.Location = new System.Drawing.Point(7, 1);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(411, 19);
            this.lblLogo.TabIndex = 1;
            this.lblLogo.Text = "Logo";
            // 
            // pnlAlmacenamiento
            // 
            this.pnlAlmacenamiento.Controls.Add(this.cmbAlmacenamiento);
            this.pnlAlmacenamiento.Controls.Add(this.lblAlmacenamiento);
            this.pnlAlmacenamiento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAlmacenamiento.Location = new System.Drawing.Point(0, 112);
            this.pnlAlmacenamiento.Margin = new System.Windows.Forms.Padding(0);
            this.pnlAlmacenamiento.Name = "pnlAlmacenamiento";
            this.pnlAlmacenamiento.Padding = new System.Windows.Forms.Padding(7, 1, 14, 4);
            this.pnlAlmacenamiento.Size = new System.Drawing.Size(431, 56);
            this.pnlAlmacenamiento.TabIndex = 4;
            // 
            // cmbAlmacenamiento
            // 
            this.cmbAlmacenamiento.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbAlmacenamiento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlmacenamiento.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbAlmacenamiento.Location = new System.Drawing.Point(7, 20);
            this.cmbAlmacenamiento.Name = "cmbAlmacenamiento";
            this.cmbAlmacenamiento.Size = new System.Drawing.Size(410, 25);
            this.cmbAlmacenamiento.TabIndex = 0;
            // 
            // lblAlmacenamiento
            // 
            this.lblAlmacenamiento.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAlmacenamiento.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAlmacenamiento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblAlmacenamiento.Location = new System.Drawing.Point(7, 1);
            this.lblAlmacenamiento.Name = "lblAlmacenamiento";
            this.lblAlmacenamiento.Size = new System.Drawing.Size(410, 19);
            this.lblAlmacenamiento.TabIndex = 1;
            this.lblAlmacenamiento.Text = "Tipo de almacenamiento";
            // 
            // pnlVariedad
            // 
            this.pnlVariedad.Controls.Add(this.cmbVariedad);
            this.pnlVariedad.Controls.Add(this.lblVariedad);
            this.pnlVariedad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlVariedad.Location = new System.Drawing.Point(431, 112);
            this.pnlVariedad.Margin = new System.Windows.Forms.Padding(0);
            this.pnlVariedad.Name = "pnlVariedad";
            this.pnlVariedad.Padding = new System.Windows.Forms.Padding(7, 1, 14, 4);
            this.pnlVariedad.Size = new System.Drawing.Size(432, 56);
            this.pnlVariedad.TabIndex = 5;
            // 
            // cmbVariedad
            // 
            this.cmbVariedad.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbVariedad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVariedad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbVariedad.Location = new System.Drawing.Point(7, 20);
            this.cmbVariedad.Name = "cmbVariedad";
            this.cmbVariedad.Size = new System.Drawing.Size(411, 25);
            this.cmbVariedad.TabIndex = 0;
            // 
            // lblVariedad
            // 
            this.lblVariedad.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblVariedad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVariedad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblVariedad.Location = new System.Drawing.Point(7, 1);
            this.lblVariedad.Name = "lblVariedad";
            this.lblVariedad.Size = new System.Drawing.Size(411, 19);
            this.lblVariedad.TabIndex = 1;
            this.lblVariedad.Text = "Variedad";
            // 
            // pnlUbicacion
            // 
            this.pnlUbicacion.Controls.Add(this.cmbUbicacion);
            this.pnlUbicacion.Controls.Add(this.lblUbicacion);
            this.pnlUbicacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlUbicacion.Location = new System.Drawing.Point(0, 168);
            this.pnlUbicacion.Margin = new System.Windows.Forms.Padding(0);
            this.pnlUbicacion.Name = "pnlUbicacion";
            this.pnlUbicacion.Padding = new System.Windows.Forms.Padding(7, 1, 14, 4);
            this.pnlUbicacion.Size = new System.Drawing.Size(431, 56);
            this.pnlUbicacion.TabIndex = 6;
            // 
            // cmbUbicacion
            // 
            this.cmbUbicacion.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbUbicacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUbicacion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbUbicacion.Location = new System.Drawing.Point(7, 20);
            this.cmbUbicacion.Name = "cmbUbicacion";
            this.cmbUbicacion.Size = new System.Drawing.Size(410, 25);
            this.cmbUbicacion.TabIndex = 0;
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUbicacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUbicacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblUbicacion.Location = new System.Drawing.Point(7, 1);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(410, 19);
            this.lblUbicacion.TabIndex = 1;
            this.lblUbicacion.Text = "Ubicación / cámara";
            // 
            // pnlChofer
            // 
            this.pnlChofer.Controls.Add(this.cmbChofer);
            this.pnlChofer.Controls.Add(this.lblChofer);
            this.pnlChofer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChofer.Location = new System.Drawing.Point(431, 168);
            this.pnlChofer.Margin = new System.Windows.Forms.Padding(0);
            this.pnlChofer.Name = "pnlChofer";
            this.pnlChofer.Padding = new System.Windows.Forms.Padding(7, 1, 14, 4);
            this.pnlChofer.Size = new System.Drawing.Size(432, 56);
            this.pnlChofer.TabIndex = 7;
            // 
            // cmbChofer
            // 
            this.cmbChofer.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbChofer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbChofer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbChofer.Location = new System.Drawing.Point(7, 20);
            this.cmbChofer.Name = "cmbChofer";
            this.cmbChofer.Size = new System.Drawing.Size(411, 25);
            this.cmbChofer.TabIndex = 0;
            // 
            // lblChofer
            // 
            this.lblChofer.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChofer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblChofer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblChofer.Location = new System.Drawing.Point(7, 1);
            this.lblChofer.Name = "lblChofer";
            this.lblChofer.Size = new System.Drawing.Size(411, 19);
            this.lblChofer.TabIndex = 1;
            this.lblChofer.Text = "Chofer";
            // 
            // pnlCantidad
            // 
            this.pnlCantidad.Controls.Add(this.nudCantidad);
            this.pnlCantidad.Controls.Add(this.lblCantidad);
            this.pnlCantidad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCantidad.Location = new System.Drawing.Point(0, 224);
            this.pnlCantidad.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCantidad.Name = "pnlCantidad";
            this.pnlCantidad.Padding = new System.Windows.Forms.Padding(7, 1, 14, 4);
            this.pnlCantidad.Size = new System.Drawing.Size(431, 56);
            this.pnlCantidad.TabIndex = 8;
            // 
            // nudCantidad
            // 
            this.nudCantidad.Dock = System.Windows.Forms.DockStyle.Top;
            this.nudCantidad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudCantidad.Location = new System.Drawing.Point(7, 20);
            this.nudCantidad.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(410, 25);
            this.nudCantidad.TabIndex = 0;
            this.nudCantidad.ThousandsSeparator = true;
            this.nudCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblCantidad
            // 
            this.lblCantidad.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCantidad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCantidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblCantidad.Location = new System.Drawing.Point(7, 1);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(410, 19);
            this.lblCantidad.TabIndex = 1;
            this.lblCantidad.Text = "Cantidad de cajones";
            // 
            // pnlTipo
            // 
            this.pnlTipo.Controls.Add(this.txtTipo);
            this.pnlTipo.Controls.Add(this.lblTipo);
            this.pnlTipo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTipo.Location = new System.Drawing.Point(431, 224);
            this.pnlTipo.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTipo.Name = "pnlTipo";
            this.pnlTipo.Padding = new System.Windows.Forms.Padding(7, 1, 14, 4);
            this.pnlTipo.Size = new System.Drawing.Size(432, 56);
            this.pnlTipo.TabIndex = 9;
            // 
            // txtTipo
            // 
            this.txtTipo.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtTipo.Enabled = false;
            this.txtTipo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTipo.Location = new System.Drawing.Point(7, 20);
            this.txtTipo.Name = "txtTipo";
            this.txtTipo.Size = new System.Drawing.Size(411, 25);
            this.txtTipo.TabIndex = 0;
            // 
            // lblTipo
            // 
            this.lblTipo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTipo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTipo.Location = new System.Drawing.Point(7, 1);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(411, 19);
            this.lblTipo.TabIndex = 1;
            this.lblTipo.Text = "Tipo de movimiento";
            // 
            // pnlDestino
            // 
            this.pnlDestino.Controls.Add(this.txtDestino);
            this.pnlDestino.Controls.Add(this.lblDestino);
            this.pnlDestino.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDestino.Location = new System.Drawing.Point(0, 280);
            this.pnlDestino.Margin = new System.Windows.Forms.Padding(0);
            this.pnlDestino.Name = "pnlDestino";
            this.pnlDestino.Padding = new System.Windows.Forms.Padding(7, 1, 14, 4);
            this.pnlDestino.Size = new System.Drawing.Size(431, 56);
            this.pnlDestino.TabIndex = 10;
            // 
            // txtDestino
            // 
            this.txtDestino.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtDestino.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDestino.Location = new System.Drawing.Point(7, 20);
            this.txtDestino.Name = "txtDestino";
            this.txtDestino.Size = new System.Drawing.Size(410, 25);
            this.txtDestino.TabIndex = 0;
            // 
            // lblDestino
            // 
            this.lblDestino.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDestino.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDestino.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDestino.Location = new System.Drawing.Point(7, 1);
            this.lblDestino.Name = "lblDestino";
            this.lblDestino.Size = new System.Drawing.Size(410, 19);
            this.lblDestino.TabIndex = 1;
            this.lblDestino.Text = "Destino";
            // 
            // pnlProcedencia
            // 
            this.pnlProcedencia.Controls.Add(this.txtProcedencia);
            this.pnlProcedencia.Controls.Add(this.lblProcedencia);
            this.pnlProcedencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProcedencia.Location = new System.Drawing.Point(431, 280);
            this.pnlProcedencia.Margin = new System.Windows.Forms.Padding(0);
            this.pnlProcedencia.Name = "pnlProcedencia";
            this.pnlProcedencia.Padding = new System.Windows.Forms.Padding(7, 1, 14, 4);
            this.pnlProcedencia.Size = new System.Drawing.Size(432, 56);
            this.pnlProcedencia.TabIndex = 11;
            // 
            // txtProcedencia
            // 
            this.txtProcedencia.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtProcedencia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtProcedencia.Location = new System.Drawing.Point(7, 20);
            this.txtProcedencia.Name = "txtProcedencia";
            this.txtProcedencia.Size = new System.Drawing.Size(411, 25);
            this.txtProcedencia.TabIndex = 0;
            // 
            // lblProcedencia
            // 
            this.lblProcedencia.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblProcedencia.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProcedencia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblProcedencia.Location = new System.Drawing.Point(7, 1);
            this.lblProcedencia.Name = "lblProcedencia";
            this.lblProcedencia.Size = new System.Drawing.Size(411, 19);
            this.lblProcedencia.TabIndex = 1;
            this.lblProcedencia.Text = "Procedencia";
            // 
            // pnlObservaciones
            // 
            this.tabla.SetColumnSpan(this.pnlObservaciones, 2);
            this.pnlObservaciones.Controls.Add(this.txtObservaciones);
            this.pnlObservaciones.Controls.Add(this.lblObservaciones);
            this.pnlObservaciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlObservaciones.Location = new System.Drawing.Point(0, 336);
            this.pnlObservaciones.Margin = new System.Windows.Forms.Padding(0);
            this.pnlObservaciones.Name = "pnlObservaciones";
            this.pnlObservaciones.Padding = new System.Windows.Forms.Padding(7, 1, 14, 4);
            this.pnlObservaciones.Size = new System.Drawing.Size(863, 80);
            this.pnlObservaciones.TabIndex = 12;
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtObservaciones.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtObservaciones.Location = new System.Drawing.Point(7, 20);
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObservaciones.Size = new System.Drawing.Size(842, 50);
            this.txtObservaciones.TabIndex = 0;
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblObservaciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblObservaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblObservaciones.Location = new System.Drawing.Point(7, 1);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(842, 19);
            this.lblObservaciones.TabIndex = 1;
            this.lblObservaciones.Text = "Observaciones";
            // 
            // lblAviso
            // 
            this.tabla.SetColumnSpan(this.lblAviso, 2);
            this.lblAviso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAviso.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAviso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(126)))), ((int)(((byte)(67)))), ((int)(((byte)(15)))));
            this.lblAviso.Location = new System.Drawing.Point(3, 416);
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.Padding = new System.Windows.Forms.Padding(8, 3, 5, 0);
            this.lblAviso.Size = new System.Drawing.Size(857, 34);
            this.lblAviso.TabIndex = 13;
            this.lblAviso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSalidasAsociadas
            // 
            this.pnlSalidasAsociadas.BackColor = System.Drawing.Color.White;
            this.pnlSalidasAsociadas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabla.SetColumnSpan(this.pnlSalidasAsociadas, 2);
            this.pnlSalidasAsociadas.Controls.Add(this.btnEliminarSalidaAsociada);
            this.pnlSalidasAsociadas.Controls.Add(this.btnEditarSalidaAsociada);
            this.pnlSalidasAsociadas.Controls.Add(this.gridSalidasAsociadas);
            this.pnlSalidasAsociadas.Controls.Add(this.lblTituloSalidas);
            this.pnlSalidasAsociadas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSalidasAsociadas.Location = new System.Drawing.Point(0, 450);
            this.pnlSalidasAsociadas.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSalidasAsociadas.Name = "pnlSalidasAsociadas";
            this.pnlSalidasAsociadas.Padding = new System.Windows.Forms.Padding(7, 1, 14, 4);
            this.pnlSalidasAsociadas.Size = new System.Drawing.Size(863, 190);
            this.pnlSalidasAsociadas.TabIndex = 14;
            // 
            // btnEliminarSalidaAsociada
            // 
            this.btnEliminarSalidaAsociada.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEliminarSalidaAsociada.Location = new System.Drawing.Point(580, 84);
            this.btnEliminarSalidaAsociada.Name = "btnEliminarSalidaAsociada";
            this.btnEliminarSalidaAsociada.Size = new System.Drawing.Size(260, 34);
            this.btnEliminarSalidaAsociada.TabIndex = 3;
            this.btnEliminarSalidaAsociada.Text = "Eliminar salida seleccionada";
            this.btnEliminarSalidaAsociada.UseVisualStyleBackColor = true;
            this.btnEliminarSalidaAsociada.Click += new System.EventHandler(this.btnEliminarSalidaAsociada_Click);
            // 
            // btnEditarSalidaAsociada
            // 
            this.btnEditarSalidaAsociada.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditarSalidaAsociada.Location = new System.Drawing.Point(580, 40);
            this.btnEditarSalidaAsociada.Name = "btnEditarSalidaAsociada";
            this.btnEditarSalidaAsociada.Size = new System.Drawing.Size(260, 34);
            this.btnEditarSalidaAsociada.TabIndex = 2;
            this.btnEditarSalidaAsociada.Text = "Editar salida seleccionada";
            this.btnEditarSalidaAsociada.UseVisualStyleBackColor = true;
            this.btnEditarSalidaAsociada.Click += new System.EventHandler(this.btnEditarSalidaAsociada_Click);
            // 
            // gridSalidasAsociadas
            // 
            this.gridSalidasAsociadas.AllowUserToAddRows = false;
            this.gridSalidasAsociadas.AllowUserToDeleteRows = false;
            this.gridSalidasAsociadas.AllowUserToResizeRows = false;
            this.gridSalidasAsociadas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridSalidasAsociadas.BackgroundColor = System.Drawing.Color.White;
            this.gridSalidasAsociadas.Location = new System.Drawing.Point(7, 24);
            this.gridSalidasAsociadas.MultiSelect = false;
            this.gridSalidasAsociadas.Name = "gridSalidasAsociadas";
            this.gridSalidasAsociadas.ReadOnly = true;
            this.gridSalidasAsociadas.RowHeadersVisible = false;
            this.gridSalidasAsociadas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridSalidasAsociadas.Size = new System.Drawing.Size(560, 148);
            this.gridSalidasAsociadas.TabIndex = 1;
            this.gridSalidasAsociadas.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridSalidasAsociadas_CellDoubleClick);
            // 
            // lblTituloSalidas
            // 
            this.lblTituloSalidas.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloSalidas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloSalidas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTituloSalidas.Location = new System.Drawing.Point(7, 1);
            this.lblTituloSalidas.Name = "lblTituloSalidas";
            this.lblTituloSalidas.Size = new System.Drawing.Size(840, 19);
            this.lblTituloSalidas.TabIndex = 0;
            this.lblTituloSalidas.Text = "Salidas asociadas a esta entrada";
            // 
            // EditarMovimientoCajonesForm
            // 
            this.AcceptButton = this.btnGuardar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(950, 675);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.panelPie);
            this.Controls.Add(this.panelCabecera);
            this.MinimumSize = new System.Drawing.Size(760, 590);
            this.Name = "EditarMovimientoCajonesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "Editar movimiento de cajones";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.EditarMovimientoCajonesForm_Load);
            this.panelCabecera.ResumeLayout(false);
            this.panelPie.ResumeLayout(false);
            this.panelContenido.ResumeLayout(false);
            this.tabla.ResumeLayout(false);
            this.pnlFecha.ResumeLayout(false);
            this.pnlFolio.ResumeLayout(false);
            this.pnlFolio.PerformLayout();
            this.pnlProductor.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlAlmacenamiento.ResumeLayout(false);
            this.pnlVariedad.ResumeLayout(false);
            this.pnlUbicacion.ResumeLayout(false);
            this.pnlChofer.ResumeLayout(false);
            this.pnlCantidad.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.pnlTipo.ResumeLayout(false);
            this.pnlTipo.PerformLayout();
            this.pnlDestino.ResumeLayout(false);
            this.pnlDestino.PerformLayout();
            this.pnlProcedencia.ResumeLayout(false);
            this.pnlProcedencia.PerformLayout();
            this.pnlObservaciones.ResumeLayout(false);
            this.pnlObservaciones.PerformLayout();
            this.pnlSalidasAsociadas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSalidasAsociadas)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
