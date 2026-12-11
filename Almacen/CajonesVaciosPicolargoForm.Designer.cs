namespace Almacen
{
    partial class CajonesVaciosPicolargoForm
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
            this.panelGrid = new System.Windows.Forms.Panel();
            this.tabTablas = new MetroFramework.Controls.MetroTabControl();
            this.tabPagePicolargo = new System.Windows.Forms.TabPage();
            this.gridCajonesVacios = new MetroFramework.Controls.MetroGrid();
            this.tabPageAjenos = new System.Windows.Forms.TabPage();
            this.gridCajonesAjenos = new MetroFramework.Controls.MetroGrid();
            this.panelInferior = new System.Windows.Forms.Panel();
            this.panelDatos = new System.Windows.Forms.Panel();
            this.lblTablaActual = new System.Windows.Forms.Label();
            this.chkActivo = new MetroFramework.Controls.MetroCheckBox();
            this.lblLogo = new MetroFramework.Controls.MetroLabel();
            this.txtLogo = new MetroFramework.Controls.MetroTextBox();
            this.lblCantidad = new MetroFramework.Controls.MetroLabel();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.lblObservaciones = new MetroFramework.Controls.MetroLabel();
            this.txtObservaciones = new MetroFramework.Controls.MetroTextBox();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.btn_movimientos = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnExportarExcel = new MetroFramework.Controls.MetroButton();
            this.txtBuscar = new MetroFramework.Controls.MetroTextBox();
            this.lblTotalRegistros = new MetroFramework.Controls.MetroLabel();
            this.panelSuperior = new System.Windows.Forms.Panel();
            this.panelPrincipal.SuspendLayout();
            this.panelGrid.SuspendLayout();
            this.tabTablas.SuspendLayout();
            this.tabPagePicolargo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCajonesVacios)).BeginInit();
            this.tabPageAjenos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCajonesAjenos)).BeginInit();
            this.panelInferior.SuspendLayout();
            this.panelDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.panelBotones.SuspendLayout();
            this.panelSuperior.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelPrincipal
            // 
            this.panelPrincipal.Controls.Add(this.panelSuperior);
            this.panelPrincipal.Controls.Add(this.panelGrid);
            this.panelPrincipal.Controls.Add(this.panelInferior);
            this.panelPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPrincipal.Location = new System.Drawing.Point(20, 60);
            this.panelPrincipal.Name = "panelPrincipal";
            this.panelPrincipal.Padding = new System.Windows.Forms.Padding(10);
            this.panelPrincipal.Size = new System.Drawing.Size(960, 620);
            this.panelPrincipal.TabIndex = 0;
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.tabTablas);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(10, 10);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(5);
            this.panelGrid.Size = new System.Drawing.Size(940, 365);
            this.panelGrid.TabIndex = 1;
            // 
            // tabTablas
            // 
            this.tabTablas.Controls.Add(this.tabPagePicolargo);
            this.tabTablas.Controls.Add(this.tabPageAjenos);
            this.tabTablas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tabTablas.Location = new System.Drawing.Point(5, 51);
            this.tabTablas.Name = "tabTablas";
            this.tabTablas.SelectedIndex = 0;
            this.tabTablas.Size = new System.Drawing.Size(930, 309);
            this.tabTablas.TabIndex = 0;
            this.tabTablas.UseSelectable = true;
            this.tabTablas.SelectedIndexChanged += new System.EventHandler(this.tabTablas_SelectedIndexChanged);
            // 
            // tabPagePicolargo
            // 
            this.tabPagePicolargo.Controls.Add(this.gridCajonesVacios);
            this.tabPagePicolargo.Location = new System.Drawing.Point(4, 38);
            this.tabPagePicolargo.Name = "tabPagePicolargo";
            this.tabPagePicolargo.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagePicolargo.Size = new System.Drawing.Size(922, 267);
            this.tabPagePicolargo.TabIndex = 0;
            this.tabPagePicolargo.Text = "CAJONES VACÍOS PICOLARGO (Empresa)";
            this.tabPagePicolargo.UseVisualStyleBackColor = true;
            // 
            // gridCajonesVacios
            // 
            this.gridCajonesVacios.AllowUserToAddRows = false;
            this.gridCajonesVacios.AllowUserToDeleteRows = false;
            this.gridCajonesVacios.AllowUserToResizeRows = false;
            this.gridCajonesVacios.BackgroundColor = System.Drawing.Color.White;
            this.gridCajonesVacios.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridCajonesVacios.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridCajonesVacios.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridCajonesVacios.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridCajonesVacios.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridCajonesVacios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCajonesVacios.EnableHeadersVisualStyles = false;
            this.gridCajonesVacios.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridCajonesVacios.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.gridCajonesVacios.Location = new System.Drawing.Point(3, 3);
            this.gridCajonesVacios.Name = "gridCajonesVacios";
            this.gridCajonesVacios.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridCajonesVacios.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridCajonesVacios.RowHeadersVisible = false;
            this.gridCajonesVacios.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridCajonesVacios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridCajonesVacios.Size = new System.Drawing.Size(916, 261);
            this.gridCajonesVacios.TabIndex = 0;
            this.gridCajonesVacios.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridCajonesVacios_CellClick);
            this.gridCajonesVacios.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridCajonesVacios_CellDoubleClick);
            // 
            // tabPageAjenos
            // 
            this.tabPageAjenos.Controls.Add(this.gridCajonesAjenos);
            this.tabPageAjenos.Location = new System.Drawing.Point(4, 38);
            this.tabPageAjenos.Name = "tabPageAjenos";
            this.tabPageAjenos.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageAjenos.Size = new System.Drawing.Size(922, 313);
            this.tabPageAjenos.TabIndex = 1;
            this.tabPageAjenos.Text = "CAJONES VACÍOS AJENOS (Productores)";
            this.tabPageAjenos.UseVisualStyleBackColor = true;
            // 
            // gridCajonesAjenos
            // 
            this.gridCajonesAjenos.AllowUserToAddRows = false;
            this.gridCajonesAjenos.AllowUserToDeleteRows = false;
            this.gridCajonesAjenos.AllowUserToResizeRows = false;
            this.gridCajonesAjenos.BackgroundColor = System.Drawing.Color.White;
            this.gridCajonesAjenos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridCajonesAjenos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridCajonesAjenos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridCajonesAjenos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridCajonesAjenos.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridCajonesAjenos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCajonesAjenos.EnableHeadersVisualStyles = false;
            this.gridCajonesAjenos.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridCajonesAjenos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.gridCajonesAjenos.Location = new System.Drawing.Point(3, 3);
            this.gridCajonesAjenos.Name = "gridCajonesAjenos";
            this.gridCajonesAjenos.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridCajonesAjenos.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridCajonesAjenos.RowHeadersVisible = false;
            this.gridCajonesAjenos.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridCajonesAjenos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridCajonesAjenos.Size = new System.Drawing.Size(916, 307);
            this.gridCajonesAjenos.TabIndex = 0;
            this.gridCajonesAjenos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridCajonesAjenos_CellClick);
            this.gridCajonesAjenos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridCajonesAjenos_CellDoubleClick);
            // 
            // panelInferior
            // 
            this.panelInferior.Controls.Add(this.panelDatos);
            this.panelInferior.Controls.Add(this.panelBotones);
            this.panelInferior.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelInferior.Location = new System.Drawing.Point(10, 375);
            this.panelInferior.Name = "panelInferior";
            this.panelInferior.Padding = new System.Windows.Forms.Padding(5);
            this.panelInferior.Size = new System.Drawing.Size(940, 235);
            this.panelInferior.TabIndex = 2;
            // 
            // panelDatos
            // 
            this.panelDatos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelDatos.Controls.Add(this.lblTablaActual);
            this.panelDatos.Controls.Add(this.chkActivo);
            this.panelDatos.Controls.Add(this.lblLogo);
            this.panelDatos.Controls.Add(this.txtLogo);
            this.panelDatos.Controls.Add(this.lblCantidad);
            this.panelDatos.Controls.Add(this.nudCantidad);
            this.panelDatos.Controls.Add(this.lblObservaciones);
            this.panelDatos.Controls.Add(this.txtObservaciones);
            this.panelDatos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDatos.Location = new System.Drawing.Point(5, 5);
            this.panelDatos.Name = "panelDatos";
            this.panelDatos.Padding = new System.Windows.Forms.Padding(10);
            this.panelDatos.Size = new System.Drawing.Size(680, 225);
            this.panelDatos.TabIndex = 0;
            // 
            // lblTablaActual
            // 
            this.lblTablaActual.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.lblTablaActual.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTablaActual.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTablaActual.ForeColor = System.Drawing.Color.White;
            this.lblTablaActual.Location = new System.Drawing.Point(10, 10);
            this.lblTablaActual.Name = "lblTablaActual";
            this.lblTablaActual.Size = new System.Drawing.Size(660, 30);
            this.lblTablaActual.TabIndex = 11;
            this.lblTablaActual.Text = "📦 ESTÁ EN LA TABLA DE CAJONES PICOLARGO (Empresa)";
            this.lblTablaActual.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chkActivo
            // 
            this.chkActivo.AutoSize = true;
            this.chkActivo.Enabled = false;
            this.chkActivo.Location = new System.Drawing.Point(10, 161);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.Size = new System.Drawing.Size(57, 15);
            this.chkActivo.TabIndex = 10;
            this.chkActivo.Text = "Activo";
            this.chkActivo.UseSelectable = true;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(10, 55);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(42, 19);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "Logo:";
            // 
            // txtLogo
            // 
            // 
            // 
            // 
            this.txtLogo.CustomButton.Image = null;
            this.txtLogo.CustomButton.Location = new System.Drawing.Point(278, 1);
            this.txtLogo.CustomButton.Name = "";
            this.txtLogo.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtLogo.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtLogo.CustomButton.TabIndex = 1;
            this.txtLogo.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtLogo.CustomButton.UseSelectable = true;
            this.txtLogo.CustomButton.Visible = false;
            this.txtLogo.Enabled = false;
            this.txtLogo.Lines = new string[0];
            this.txtLogo.Location = new System.Drawing.Point(10, 77);
            this.txtLogo.MaxLength = 32767;
            this.txtLogo.Name = "txtLogo";
            this.txtLogo.PasswordChar = '\0';
            this.txtLogo.PromptText = "Ej: PICOLARGO ROJO";
            this.txtLogo.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtLogo.SelectedText = "";
            this.txtLogo.SelectionLength = 0;
            this.txtLogo.SelectionStart = 0;
            this.txtLogo.ShortcutsEnabled = true;
            this.txtLogo.Size = new System.Drawing.Size(300, 23);
            this.txtLogo.TabIndex = 1;
            this.txtLogo.UseSelectable = true;
            this.txtLogo.WaterMark = "Ej: PICOLARGO ROJO";
            this.txtLogo.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtLogo.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(316, 55);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(65, 19);
            this.lblCantidad.TabIndex = 2;
            this.lblCantidad.Text = "Cantidad:";
            // 
            // nudCantidad
            // 
            this.nudCantidad.Enabled = false;
            this.nudCantidad.Location = new System.Drawing.Point(316, 77);
            this.nudCantidad.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(120, 20);
            this.nudCantidad.TabIndex = 3;
            this.nudCantidad.ThousandsSeparator = true;
            this.nudCantidad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.nudCantidad_KeyPress);
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(10, 110);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(98, 19);
            this.lblObservaciones.TabIndex = 4;
            this.lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            // 
            // 
            // 
            this.txtObservaciones.CustomButton.Image = null;
            this.txtObservaciones.CustomButton.Location = new System.Drawing.Point(408, 1);
            this.txtObservaciones.CustomButton.Name = "";
            this.txtObservaciones.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtObservaciones.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtObservaciones.CustomButton.TabIndex = 1;
            this.txtObservaciones.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtObservaciones.CustomButton.UseSelectable = true;
            this.txtObservaciones.CustomButton.Visible = false;
            this.txtObservaciones.Enabled = false;
            this.txtObservaciones.Lines = new string[0];
            this.txtObservaciones.Location = new System.Drawing.Point(10, 132);
            this.txtObservaciones.MaxLength = 32767;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.PasswordChar = '\0';
            this.txtObservaciones.PromptText = "Observaciones adicionales...";
            this.txtObservaciones.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtObservaciones.SelectedText = "";
            this.txtObservaciones.SelectionLength = 0;
            this.txtObservaciones.SelectionStart = 0;
            this.txtObservaciones.ShortcutsEnabled = true;
            this.txtObservaciones.Size = new System.Drawing.Size(430, 23);
            this.txtObservaciones.TabIndex = 5;
            this.txtObservaciones.UseSelectable = true;
            this.txtObservaciones.WaterMark = "Observaciones adicionales...";
            this.txtObservaciones.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtObservaciones.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // panelBotones
            // 
            this.panelBotones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(240)))));
            this.panelBotones.Controls.Add(this.btn_movimientos);
            this.panelBotones.Controls.Add(this.btnNuevo);
            this.panelBotones.Controls.Add(this.btnGuardar);
            this.panelBotones.Controls.Add(this.btnEditar);
            this.panelBotones.Controls.Add(this.btnEliminar);
            this.panelBotones.Controls.Add(this.btnCancelar);
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelBotones.Location = new System.Drawing.Point(685, 5);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.Padding = new System.Windows.Forms.Padding(10);
            this.panelBotones.Size = new System.Drawing.Size(250, 225);
            this.panelBotones.TabIndex = 1;
            // 
            // btn_movimientos
            // 
            this.btn_movimientos.Location = new System.Drawing.Point(13, 186);
            this.btn_movimientos.Name = "btn_movimientos";
            this.btn_movimientos.Size = new System.Drawing.Size(220, 30);
            this.btn_movimientos.TabIndex = 5;
            this.btn_movimientos.Text = "Ver Movimientos";
            this.btn_movimientos.UseVisualStyleBackColor = true;
            this.btn_movimientos.Click += new System.EventHandler(this.btn_movimientos_Click);
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(10, 10);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(220, 30);
            this.btnNuevo.TabIndex = 0;
            this.btnNuevo.Text = "📋 Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Enabled = false;
            this.btnGuardar.Location = new System.Drawing.Point(10, 45);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(220, 30);
            this.btnGuardar.TabIndex = 1;
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Enabled = false;
            this.btnEditar.Location = new System.Drawing.Point(10, 80);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(220, 30);
            this.btnEditar.TabIndex = 2;
            this.btnEditar.Text = "✏️ Editar";
            this.btnEditar.UseVisualStyleBackColor = true;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Enabled = false;
            this.btnEliminar.Location = new System.Drawing.Point(10, 115);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(220, 30);
            this.btnEliminar.TabIndex = 3;
            this.btnEliminar.Text = "🗑️ Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Enabled = false;
            this.btnCancelar.Location = new System.Drawing.Point(10, 150);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(220, 30);
            this.btnCancelar.TabIndex = 4;
            this.btnCancelar.Text = "❌ Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.Location = new System.Drawing.Point(670, 6);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(100, 30);
            this.btnExportarExcel.TabIndex = 2;
            this.btnExportarExcel.Text = "📊 Excel";
            this.btnExportarExcel.UseSelectable = true;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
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
            this.txtBuscar.Location = new System.Drawing.Point(400, 8);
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
            // lblTotalRegistros
            // 
            this.lblTotalRegistros.AutoSize = true;
            this.lblTotalRegistros.Location = new System.Drawing.Point(15, 17);
            this.lblTotalRegistros.Name = "lblTotalRegistros";
            this.lblTotalRegistros.Size = new System.Drawing.Size(104, 19);
            this.lblTotalRegistros.TabIndex = 0;
            this.lblTotalRegistros.Text = "Total: 0 registros";
            // 
            // panelSuperior
            // 
            this.panelSuperior.Controls.Add(this.lblTotalRegistros);
            this.panelSuperior.Controls.Add(this.txtBuscar);
            this.panelSuperior.Controls.Add(this.btnExportarExcel);
            this.panelSuperior.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSuperior.Location = new System.Drawing.Point(10, 10);
            this.panelSuperior.Name = "panelSuperior";
            this.panelSuperior.Padding = new System.Windows.Forms.Padding(5);
            this.panelSuperior.Size = new System.Drawing.Size(940, 45);
            this.panelSuperior.TabIndex = 0;
            // 
            // CajonesVaciosPicolargoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.panelPrincipal);
            this.Name = "CajonesVaciosPicolargoForm";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "📦 Cajones Vacíos - Picolargo";
            this.panelPrincipal.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            this.tabTablas.ResumeLayout(false);
            this.tabPagePicolargo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridCajonesVacios)).EndInit();
            this.tabPageAjenos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridCajonesAjenos)).EndInit();
            this.panelInferior.ResumeLayout(false);
            this.panelDatos.ResumeLayout(false);
            this.panelDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.panelBotones.ResumeLayout(false);
            this.panelSuperior.ResumeLayout(false);
            this.panelSuperior.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        // ================================================================
        // DECLARACIÓN DE CONTROLES
        // ================================================================

        // Paneles
        private System.Windows.Forms.Panel panelPrincipal;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Panel panelInferior;
        private System.Windows.Forms.Panel panelDatos;
        private System.Windows.Forms.Panel panelBotones;

        // Grid
        private MetroFramework.Controls.MetroGrid gridCajonesVacios;
        private MetroFramework.Controls.MetroTabControl tabTablas;
        private System.Windows.Forms.TabPage tabPagePicolargo;
        private System.Windows.Forms.TabPage tabPageAjenos;
        private MetroFramework.Controls.MetroGrid gridCajonesAjenos;
        private System.Windows.Forms.Label lblTablaActual;

        // Campos de datos
        private MetroFramework.Controls.MetroLabel lblLogo;
        private MetroFramework.Controls.MetroTextBox txtLogo;
        private MetroFramework.Controls.MetroLabel lblCantidad;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private MetroFramework.Controls.MetroLabel lblObservaciones;
        private MetroFramework.Controls.MetroTextBox txtObservaciones;

        // Botones
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnCancelar;
        private MetroFramework.Controls.MetroCheckBox chkActivo;
        private System.Windows.Forms.Button btn_movimientos;
        private System.Windows.Forms.Panel panelSuperior;
        private MetroFramework.Controls.MetroLabel lblTotalRegistros;
        private MetroFramework.Controls.MetroTextBox txtBuscar;
        private MetroFramework.Controls.MetroButton btnExportarExcel;
    }
}