using MetroFramework;
using MetroFramework.Controls;
using System;
using System.Windows.Forms;

namespace Almacen
{
    partial class CostosOPForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CostosOPForm));
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.pnlFiltros = new System.Windows.Forms.Panel();
            this.lblTipoFiltro = new MetroFramework.Controls.MetroLabel();
            this.cmbTipoFiltro = new MetroFramework.Controls.MetroComboBox();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.btnLimpiarFiltros = new System.Windows.Forms.Button();
            this.lblFiltroOP = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroOP = new MetroFramework.Controls.MetroTextBox();
            this.lblFechaDesde = new MetroFramework.Controls.MetroLabel();
            this.dtpFechaDesde = new MetroFramework.Controls.MetroDateTime();
            this.lblFechaHasta = new MetroFramework.Controls.MetroLabel();
            this.dtpFechaHasta = new MetroFramework.Controls.MetroDateTime();
            this.pnlFormularioDatos = new System.Windows.Forms.Panel();
            this.lblOP = new MetroFramework.Controls.MetroLabel();
            this.txtOP = new MetroFramework.Controls.MetroTextBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.lblCosto = new MetroFramework.Controls.MetroLabel();
            this.txtCosto = new MetroFramework.Controls.MetroTextBox();
            this.lblFechaInicio = new MetroFramework.Controls.MetroLabel();
            this.dtpFechaInicio = new MetroFramework.Controls.MetroDateTime();
            this.lblObservaciones = new MetroFramework.Controls.MetroLabel();
            this.txtObservaciones = new MetroFramework.Controls.MetroTextBox();
            this.lblInfo = new MetroFramework.Controls.MetroLabel();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.gridCostos = new MetroFramework.Controls.MetroGrid();
            this.metroPanel1 = new MetroFramework.Controls.MetroPanel();
            this.lblCostoVigente = new MetroFramework.Controls.MetroLabel();
            this.pnlBotonesInferior = new System.Windows.Forms.Panel();
            this.btnExportarExcel = new System.Windows.Forms.Button();
            this.pnlFiltros.SuspendLayout();
            this.pnlFormularioDatos.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCostos)).BeginInit();
            this.metroPanel1.SuspendLayout();
            this.pnlBotonesInferior.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(295, 25);
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "💰 GESTIÓN DE COSTOS POR OP";
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.pnlFiltros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFiltros.Controls.Add(this.lblTipoFiltro);
            this.pnlFiltros.Controls.Add(this.cmbTipoFiltro);
            this.pnlFiltros.Controls.Add(this.btnFiltrar);
            this.pnlFiltros.Controls.Add(this.btnLimpiarFiltros);
            this.pnlFiltros.Controls.Add(this.lblFiltroOP);
            this.pnlFiltros.Controls.Add(this.txtFiltroOP);
            this.pnlFiltros.Controls.Add(this.lblFechaDesde);
            this.pnlFiltros.Controls.Add(this.dtpFechaDesde);
            this.pnlFiltros.Controls.Add(this.lblFechaHasta);
            this.pnlFiltros.Controls.Add(this.dtpFechaHasta);
            this.pnlFiltros.Location = new System.Drawing.Point(20, 68);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Padding = new System.Windows.Forms.Padding(10);
            this.pnlFiltros.Size = new System.Drawing.Size(1036, 117);
            this.pnlFiltros.TabIndex = 3;
            // 
            // lblTipoFiltro
            // 
            this.lblTipoFiltro.AutoSize = true;
            this.lblTipoFiltro.Location = new System.Drawing.Point(15, 25);
            this.lblTipoFiltro.Name = "lblTipoFiltro";
            this.lblTipoFiltro.Size = new System.Drawing.Size(72, 19);
            this.lblTipoFiltro.TabIndex = 0;
            this.lblTipoFiltro.Text = "Filtrar por:";
            // 
            // cmbTipoFiltro
            // 
            this.cmbTipoFiltro.ItemHeight = 23;
            this.cmbTipoFiltro.Items.AddRange(new object[] {
            "Todos los registros",
            "Por OP",
            "Por rango de fechas",
            "Por OP y rango de fechas"});
            this.cmbTipoFiltro.Location = new System.Drawing.Point(105, 20);
            this.cmbTipoFiltro.Name = "cmbTipoFiltro";
            this.cmbTipoFiltro.Size = new System.Drawing.Size(150, 29);
            this.cmbTipoFiltro.TabIndex = 0;
            this.cmbTipoFiltro.UseSelectable = true;
            this.cmbTipoFiltro.SelectedIndexChanged += new System.EventHandler(this.cmbTipoFiltro_SelectedIndexChanged);
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.Font = new System.Drawing.Font("SansSerif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.btnFiltrar.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnFiltrar.Image = global::Almacen.Properties.Resources.search_18292229;
            this.btnFiltrar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFiltrar.Location = new System.Drawing.Point(15, 62);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(101, 40);
            this.btnFiltrar.TabIndex = 13;
            this.btnFiltrar.Text = "FILTRAR";
            this.btnFiltrar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnFiltrar.UseVisualStyleBackColor = true;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // btnLimpiarFiltros
            // 
            this.btnLimpiarFiltros.Font = new System.Drawing.Font("SansSerif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.btnLimpiarFiltros.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnLimpiarFiltros.Image = global::Almacen.Properties.Resources.funnel_603183;
            this.btnLimpiarFiltros.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLimpiarFiltros.Location = new System.Drawing.Point(122, 62);
            this.btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            this.btnLimpiarFiltros.Size = new System.Drawing.Size(142, 40);
            this.btnLimpiarFiltros.TabIndex = 12;
            this.btnLimpiarFiltros.Text = "LIMPIAR FILTROS";
            this.btnLimpiarFiltros.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLimpiarFiltros.UseVisualStyleBackColor = true;
            this.btnLimpiarFiltros.Click += new System.EventHandler(this.btnLimpiarFiltros_Click);
            // 
            // lblFiltroOP
            // 
            this.lblFiltroOP.AutoSize = true;
            this.lblFiltroOP.Location = new System.Drawing.Point(280, 25);
            this.lblFiltroOP.Name = "lblFiltroOP";
            this.lblFiltroOP.Size = new System.Drawing.Size(98, 19);
            this.lblFiltroOP.TabIndex = 1;
            this.lblFiltroOP.Text = "Buscar por OP:";
            // 
            // txtFiltroOP
            // 
            // 
            // 
            // 
            this.txtFiltroOP.CustomButton.Image = null;
            this.txtFiltroOP.CustomButton.Location = new System.Drawing.Point(126, 1);
            this.txtFiltroOP.CustomButton.Name = "";
            this.txtFiltroOP.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtFiltroOP.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroOP.CustomButton.TabIndex = 1;
            this.txtFiltroOP.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroOP.CustomButton.UseSelectable = true;
            this.txtFiltroOP.CustomButton.Visible = false;
            this.txtFiltroOP.Enabled = false;
            this.txtFiltroOP.Lines = new string[0];
            this.txtFiltroOP.Location = new System.Drawing.Point(395, 22);
            this.txtFiltroOP.MaxLength = 32767;
            this.txtFiltroOP.Name = "txtFiltroOP";
            this.txtFiltroOP.PasswordChar = '\0';
            this.txtFiltroOP.PromptText = "Ej: OP11, OP15...";
            this.txtFiltroOP.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroOP.SelectedText = "";
            this.txtFiltroOP.SelectionLength = 0;
            this.txtFiltroOP.SelectionStart = 0;
            this.txtFiltroOP.ShortcutsEnabled = true;
            this.txtFiltroOP.Size = new System.Drawing.Size(150, 25);
            this.txtFiltroOP.TabIndex = 1;
            this.txtFiltroOP.UseSelectable = true;
            this.txtFiltroOP.WaterMark = "Ej: OP11, OP15...";
            this.txtFiltroOP.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroOP.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblFechaDesde
            // 
            this.lblFechaDesde.AutoSize = true;
            this.lblFechaDesde.Location = new System.Drawing.Point(565, 25);
            this.lblFechaDesde.Name = "lblFechaDesde";
            this.lblFechaDesde.Size = new System.Drawing.Size(48, 19);
            this.lblFechaDesde.TabIndex = 2;
            this.lblFechaDesde.Text = "Desde:";
            // 
            // dtpFechaDesde
            // 
            this.dtpFechaDesde.Enabled = false;
            this.dtpFechaDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaDesde.Location = new System.Drawing.Point(625, 20);
            this.dtpFechaDesde.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtpFechaDesde.Name = "dtpFechaDesde";
            this.dtpFechaDesde.Size = new System.Drawing.Size(130, 29);
            this.dtpFechaDesde.TabIndex = 2;
            this.dtpFechaDesde.Value = new System.DateTime(2025, 6, 23, 15, 48, 20, 947);
            // 
            // lblFechaHasta
            // 
            this.lblFechaHasta.AutoSize = true;
            this.lblFechaHasta.Location = new System.Drawing.Point(765, 25);
            this.lblFechaHasta.Name = "lblFechaHasta";
            this.lblFechaHasta.Size = new System.Drawing.Size(44, 19);
            this.lblFechaHasta.TabIndex = 3;
            this.lblFechaHasta.Text = "Hasta:";
            // 
            // dtpFechaHasta
            // 
            this.dtpFechaHasta.Enabled = false;
            this.dtpFechaHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaHasta.Location = new System.Drawing.Point(825, 20);
            this.dtpFechaHasta.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtpFechaHasta.Name = "dtpFechaHasta";
            this.dtpFechaHasta.Size = new System.Drawing.Size(130, 29);
            this.dtpFechaHasta.TabIndex = 3;
            this.dtpFechaHasta.Value = new System.DateTime(2026, 6, 23, 15, 48, 20, 950);
            // 
            // pnlFormularioDatos
            // 
            this.pnlFormularioDatos.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlFormularioDatos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFormularioDatos.Controls.Add(this.lblOP);
            this.pnlFormularioDatos.Controls.Add(this.txtOP);
            this.pnlFormularioDatos.Controls.Add(this.btnCancelar);
            this.pnlFormularioDatos.Controls.Add(this.btnEliminar);
            this.pnlFormularioDatos.Controls.Add(this.btnGuardar);
            this.pnlFormularioDatos.Controls.Add(this.btnNuevo);
            this.pnlFormularioDatos.Controls.Add(this.lblCosto);
            this.pnlFormularioDatos.Controls.Add(this.txtCosto);
            this.pnlFormularioDatos.Controls.Add(this.lblFechaInicio);
            this.pnlFormularioDatos.Controls.Add(this.dtpFechaInicio);
            this.pnlFormularioDatos.Controls.Add(this.lblObservaciones);
            this.pnlFormularioDatos.Controls.Add(this.txtObservaciones);
            this.pnlFormularioDatos.Controls.Add(this.lblInfo);
            this.pnlFormularioDatos.Location = new System.Drawing.Point(20, 191);
            this.pnlFormularioDatos.Name = "pnlFormularioDatos";
            this.pnlFormularioDatos.Padding = new System.Windows.Forms.Padding(15);
            this.pnlFormularioDatos.Size = new System.Drawing.Size(380, 350);
            this.pnlFormularioDatos.TabIndex = 4;
            // 
            // lblOP
            // 
            this.lblOP.AutoSize = true;
            this.lblOP.Location = new System.Drawing.Point(15, 15);
            this.lblOP.Name = "lblOP";
            this.lblOP.Size = new System.Drawing.Size(120, 19);
            this.lblOP.TabIndex = 0;
            this.lblOP.Text = "Orden Producción:";
            // 
            // txtOP
            // 
            // 
            // 
            // 
            this.txtOP.CustomButton.Image = null;
            this.txtOP.CustomButton.Location = new System.Drawing.Point(196, 1);
            this.txtOP.CustomButton.Name = "";
            this.txtOP.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtOP.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtOP.CustomButton.TabIndex = 1;
            this.txtOP.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtOP.CustomButton.UseSelectable = true;
            this.txtOP.CustomButton.Visible = false;
            this.txtOP.Lines = new string[0];
            this.txtOP.Location = new System.Drawing.Point(15, 38);
            this.txtOP.MaxLength = 32767;
            this.txtOP.Name = "txtOP";
            this.txtOP.PasswordChar = '\0';
            this.txtOP.PromptText = "Ej: OP11, OP15, OP504";
            this.txtOP.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtOP.SelectedText = "";
            this.txtOP.SelectionLength = 0;
            this.txtOP.SelectionStart = 0;
            this.txtOP.ShortcutsEnabled = true;
            this.txtOP.Size = new System.Drawing.Size(220, 25);
            this.txtOP.TabIndex = 1;
            this.txtOP.UseSelectable = true;
            this.txtOP.WaterMark = "Ej: OP11, OP15, OP504";
            this.txtOP.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtOP.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Image = global::Almacen.Properties.Resources.forbidden_9055122;
            this.btnCancelar.Location = new System.Drawing.Point(192, 282);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(38, 38);
            this.btnCancelar.TabIndex = 10;
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Image = global::Almacen.Properties.Resources.trash_9054975;
            this.btnEliminar.Location = new System.Drawing.Point(134, 282);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(38, 38);
            this.btnEliminar.TabIndex = 9;
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Image = global::Almacen.Properties.Resources.check_9055077;
            this.btnGuardar.Location = new System.Drawing.Point(76, 282);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(38, 38);
            this.btnGuardar.TabIndex = 8;
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnNuevo
            // 
            this.btnNuevo.Image = global::Almacen.Properties.Resources.add_9055000;
            this.btnNuevo.Location = new System.Drawing.Point(18, 282);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(38, 38);
            this.btnNuevo.TabIndex = 7;
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // lblCosto
            // 
            this.lblCosto.AutoSize = true;
            this.lblCosto.Location = new System.Drawing.Point(15, 80);
            this.lblCosto.Name = "lblCosto";
            this.lblCosto.Size = new System.Drawing.Size(143, 19);
            this.lblCosto.TabIndex = 3;
            this.lblCosto.Text = "Costo por Kg ($ MXN):";
            // 
            // txtCosto
            // 
            // 
            // 
            // 
            this.txtCosto.CustomButton.Image = null;
            this.txtCosto.CustomButton.Location = new System.Drawing.Point(316, 1);
            this.txtCosto.CustomButton.Name = "";
            this.txtCosto.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtCosto.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtCosto.CustomButton.TabIndex = 1;
            this.txtCosto.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtCosto.CustomButton.UseSelectable = true;
            this.txtCosto.CustomButton.Visible = false;
            this.txtCosto.Lines = new string[0];
            this.txtCosto.Location = new System.Drawing.Point(15, 103);
            this.txtCosto.MaxLength = 32767;
            this.txtCosto.Name = "txtCosto";
            this.txtCosto.PasswordChar = '\0';
            this.txtCosto.PromptText = "0.00";
            this.txtCosto.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtCosto.SelectedText = "";
            this.txtCosto.SelectionLength = 0;
            this.txtCosto.SelectionStart = 0;
            this.txtCosto.ShortcutsEnabled = true;
            this.txtCosto.Size = new System.Drawing.Size(340, 25);
            this.txtCosto.TabIndex = 3;
            this.txtCosto.UseSelectable = true;
            this.txtCosto.WaterMark = "0.00";
            this.txtCosto.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtCosto.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtCosto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCosto_KeyPress);
            // 
            // lblFechaInicio
            // 
            this.lblFechaInicio.AutoSize = true;
            this.lblFechaInicio.Location = new System.Drawing.Point(15, 138);
            this.lblFechaInicio.Name = "lblFechaInicio";
            this.lblFechaInicio.Size = new System.Drawing.Size(46, 19);
            this.lblFechaInicio.TabIndex = 4;
            this.lblFechaInicio.Text = "Fecha:";
            // 
            // dtpFechaInicio
            // 
            this.dtpFechaInicio.Location = new System.Drawing.Point(15, 161);
            this.dtpFechaInicio.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtpFechaInicio.Name = "dtpFechaInicio";
            this.dtpFechaInicio.Size = new System.Drawing.Size(340, 29);
            this.dtpFechaInicio.TabIndex = 4;
            this.dtpFechaInicio.Value = new System.DateTime(2026, 6, 23, 15, 48, 20, 972);
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(15, 200);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(98, 19);
            this.lblObservaciones.TabIndex = 5;
            this.lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            // 
            // 
            // 
            this.txtObservaciones.CustomButton.Image = null;
            this.txtObservaciones.CustomButton.Location = new System.Drawing.Point(316, 1);
            this.txtObservaciones.CustomButton.Name = "";
            this.txtObservaciones.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtObservaciones.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtObservaciones.CustomButton.TabIndex = 1;
            this.txtObservaciones.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtObservaciones.CustomButton.UseSelectable = true;
            this.txtObservaciones.CustomButton.Visible = false;
            this.txtObservaciones.Lines = new string[0];
            this.txtObservaciones.Location = new System.Drawing.Point(15, 223);
            this.txtObservaciones.MaxLength = 32767;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.PasswordChar = '\0';
            this.txtObservaciones.PromptText = "Motivo del cambio o notas adicionales";
            this.txtObservaciones.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtObservaciones.SelectedText = "";
            this.txtObservaciones.SelectionLength = 0;
            this.txtObservaciones.SelectionStart = 0;
            this.txtObservaciones.ShortcutsEnabled = true;
            this.txtObservaciones.Size = new System.Drawing.Size(340, 25);
            this.txtObservaciones.TabIndex = 5;
            this.txtObservaciones.UseSelectable = true;
            this.txtObservaciones.WaterMark = "Motivo del cambio o notas adicionales";
            this.txtObservaciones.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtObservaciones.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.FontSize = MetroFramework.MetroLabelSize.Small;
            this.lblInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblInfo.Location = new System.Drawing.Point(15, 258);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(0, 0);
            this.lblInfo.TabIndex = 6;
            this.lblInfo.Visible = false;
            // 
            // pnlGrid
            // 
            this.pnlGrid.BackColor = System.Drawing.Color.White;
            this.pnlGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGrid.Controls.Add(this.gridCostos);
            this.pnlGrid.Location = new System.Drawing.Point(406, 191);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(5);
            this.pnlGrid.Size = new System.Drawing.Size(650, 350);
            this.pnlGrid.TabIndex = 5;
            // 
            // gridCostos
            // 
            this.gridCostos.AllowUserToAddRows = false;
            this.gridCostos.AllowUserToDeleteRows = false;
            this.gridCostos.AllowUserToResizeRows = false;
            this.gridCostos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridCostos.BackgroundColor = System.Drawing.Color.White;
            this.gridCostos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridCostos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridCostos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridCostos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridCostos.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridCostos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCostos.EnableHeadersVisualStyles = false;
            this.gridCostos.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridCostos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridCostos.Location = new System.Drawing.Point(5, 5);
            this.gridCostos.Name = "gridCostos";
            this.gridCostos.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridCostos.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridCostos.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridCostos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridCostos.Size = new System.Drawing.Size(638, 338);
            this.gridCostos.TabIndex = 0;
            this.gridCostos.SelectionChanged += new System.EventHandler(this.gridCostos_SelectionChanged);
            // 
            // metroPanel1
            // 
            this.metroPanel1.AutoScroll = true;
            this.metroPanel1.Controls.Add(this.lblCostoVigente);
            this.metroPanel1.Controls.Add(this.lblTitulo);
            this.metroPanel1.Controls.Add(this.pnlFiltros);
            this.metroPanel1.Controls.Add(this.pnlFormularioDatos);
            this.metroPanel1.Controls.Add(this.pnlGrid);
            this.metroPanel1.Controls.Add(this.pnlBotonesInferior);
            this.metroPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.metroPanel1.HorizontalScrollbar = true;
            this.metroPanel1.HorizontalScrollbarBarColor = true;
            this.metroPanel1.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel1.HorizontalScrollbarSize = 10;
            this.metroPanel1.Location = new System.Drawing.Point(10, 60);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Size = new System.Drawing.Size(1072, 630);
            this.metroPanel1.TabIndex = 0;
            this.metroPanel1.VerticalScrollbar = true;
            this.metroPanel1.VerticalScrollbarBarColor = true;
            this.metroPanel1.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel1.VerticalScrollbarSize = 10;
            // 
            // lblCostoVigente
            // 
            this.lblCostoVigente.AutoSize = true;
            this.lblCostoVigente.FontSize = MetroFramework.MetroLabelSize.Small;
            this.lblCostoVigente.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblCostoVigente.Location = new System.Drawing.Point(20, 50);
            this.lblCostoVigente.Name = "lblCostoVigente";
            this.lblCostoVigente.Size = new System.Drawing.Size(73, 15);
            this.lblCostoVigente.TabIndex = 0;
            this.lblCostoVigente.Text = "                      ";
            // 
            // pnlBotonesInferior
            // 
            this.pnlBotonesInferior.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlBotonesInferior.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBotonesInferior.Controls.Add(this.btnExportarExcel);
            this.pnlBotonesInferior.Location = new System.Drawing.Point(406, 547);
            this.pnlBotonesInferior.Name = "pnlBotonesInferior";
            this.pnlBotonesInferior.Padding = new System.Windows.Forms.Padding(10);
            this.pnlBotonesInferior.Size = new System.Drawing.Size(650, 56);
            this.pnlBotonesInferior.TabIndex = 6;
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.Font = new System.Drawing.Font("SansSerif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.btnExportarExcel.ForeColor = System.Drawing.Color.ForestGreen;
            this.btnExportarExcel.Image = global::Almacen.Properties.Resources.file_14969617;
            this.btnExportarExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportarExcel.Location = new System.Drawing.Point(498, 8);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(142, 40);
            this.btnExportarExcel.TabIndex = 11;
            this.btnExportarExcel.Text = "EXPORTAR EXCEL";
            this.btnExportarExcel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportarExcel.UseVisualStyleBackColor = true;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            // 
            // CostosOPForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1092, 700);
            this.Controls.Add(this.metroPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CostosOPForm";
            this.Padding = new System.Windows.Forms.Padding(10, 60, 10, 10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "💰 GESTIÓN DE COSTOS POR OP";
            this.Shown += new System.EventHandler(this.CostosOPForm_Shown);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlFormularioDatos.ResumeLayout(false);
            this.pnlFormularioDatos.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridCostos)).EndInit();
            this.metroPanel1.ResumeLayout(false);
            this.metroPanel1.PerformLayout();
            this.pnlBotonesInferior.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        // ==================== CONTROLES ====================
        private MetroPanel metroPanel1;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Panel pnlFormularioDatos;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.Panel pnlBotonesInferior;
        private MetroGrid gridCostos;
        private MetroLabel lblTitulo;
        private MetroLabel lblTipoFiltro;
        private MetroComboBox cmbTipoFiltro;
        private MetroLabel lblFiltroOP;
        private MetroTextBox txtFiltroOP;
        private MetroLabel lblFechaDesde;
        private MetroDateTime dtpFechaDesde;
        private MetroLabel lblFechaHasta;
        private MetroDateTime dtpFechaHasta;
        private MetroLabel lblOP;
        private MetroTextBox txtOP;
        private MetroLabel lblCosto;
        private MetroTextBox txtCosto;
        private MetroLabel lblFechaInicio;
        private MetroDateTime dtpFechaInicio;
        private MetroLabel lblObservaciones;
        private MetroTextBox txtObservaciones;
        private MetroLabel lblInfo;

        #endregion

        private MetroLabel lblCostoVigente;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnCancelar;
        private Button btnExportarExcel;
        private Button btnLimpiarFiltros;
        private Button btnFiltrar;
    }
}