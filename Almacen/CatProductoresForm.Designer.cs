namespace Almacen
{
    partial class CatProductoresForm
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
            this.panelCampos = new System.Windows.Forms.Panel();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.CbbProcedencia = new System.Windows.Forms.ComboBox();
            this.lblTituloDatos = new MetroFramework.Controls.MetroLabel();
            this.lblNombre = new MetroFramework.Controls.MetroLabel();
            this.txtNombre = new MetroFramework.Controls.MetroTextBox();
            this.lblProcedencia = new MetroFramework.Controls.MetroLabel();
            this.lblTelefono = new MetroFramework.Controls.MetroLabel();
            this.txtTelefono = new MetroFramework.Controls.MetroTextBox();
            this.lblContacto = new MetroFramework.Controls.MetroLabel();
            this.txtContacto = new MetroFramework.Controls.MetroTextBox();
            this.chkActivo = new MetroFramework.Controls.MetroCheckBox();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.btnExportarExcel = new System.Windows.Forms.Button();
            this.btnLimpiarFiltros = new System.Windows.Forms.Button();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.lblTituloFiltros = new MetroFramework.Controls.MetroLabel();
            this.lblBuscar = new MetroFramework.Controls.MetroLabel();
            this.txtBuscar = new MetroFramework.Controls.MetroTextBox();
            this.lblFiltroProcedencia = new MetroFramework.Controls.MetroLabel();
            this.cmbFiltroProcedencia = new MetroFramework.Controls.MetroComboBox();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.gridProductores = new MetroFramework.Controls.MetroGrid();
            this.lblTotalRegistros = new MetroFramework.Controls.MetroLabel();
            this.btnEditar = new MetroFramework.Controls.MetroButton();
            this.btnEliminar = new MetroFramework.Controls.MetroButton();
            this.btnRefrescar = new MetroFramework.Controls.MetroButton();
            this.panelPrincipal.SuspendLayout();
            this.panelCampos.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridProductores)).BeginInit();
            this.SuspendLayout();
            // 
            // panelPrincipal
            // 
            this.panelPrincipal.BackColor = System.Drawing.Color.White;
            this.panelPrincipal.Controls.Add(this.panelCampos);
            this.panelPrincipal.Controls.Add(this.panelBotones);
            this.panelPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPrincipal.Location = new System.Drawing.Point(20, 60);
            this.panelPrincipal.Name = "panelPrincipal";
            this.panelPrincipal.Padding = new System.Windows.Forms.Padding(10);
            this.panelPrincipal.Size = new System.Drawing.Size(1155, 725);
            this.panelPrincipal.TabIndex = 0;
            // 
            // panelCampos
            // 
            this.panelCampos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelCampos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCampos.Controls.Add(this.btnNuevo);
            this.panelCampos.Controls.Add(this.btnCancelar);
            this.panelCampos.Controls.Add(this.btnGuardar);
            this.panelCampos.Controls.Add(this.CbbProcedencia);
            this.panelCampos.Controls.Add(this.lblTituloDatos);
            this.panelCampos.Controls.Add(this.lblNombre);
            this.panelCampos.Controls.Add(this.txtNombre);
            this.panelCampos.Controls.Add(this.lblProcedencia);
            this.panelCampos.Controls.Add(this.lblTelefono);
            this.panelCampos.Controls.Add(this.txtTelefono);
            this.panelCampos.Controls.Add(this.lblContacto);
            this.panelCampos.Controls.Add(this.txtContacto);
            this.panelCampos.Controls.Add(this.chkActivo);
            this.panelCampos.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelCampos.Location = new System.Drawing.Point(10, 535);
            this.panelCampos.Name = "panelCampos";
            this.panelCampos.Padding = new System.Windows.Forms.Padding(10);
            this.panelCampos.Size = new System.Drawing.Size(1135, 170);
            this.panelCampos.TabIndex = 2;
            // 
            // btnNuevo
            // 
            this.btnNuevo.Image = global::Almacen.Properties.Resources.add_9055000__1_;
            this.btnNuevo.Location = new System.Drawing.Point(465, 110);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(38, 38);
            this.btnNuevo.TabIndex = 15;
            this.btnNuevo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancelar.Enabled = false;
            this.btnCancelar.Image = global::Almacen.Properties.Resources.forbidden_15617696;
            this.btnCancelar.Location = new System.Drawing.Point(677, 110);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(38, 38);
            this.btnCancelar.TabIndex = 14;
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnGuardar.Enabled = false;
            this.btnGuardar.Image = global::Almacen.Properties.Resources.check_9055077;
            this.btnGuardar.Location = new System.Drawing.Point(570, 110);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(38, 38);
            this.btnGuardar.TabIndex = 13;
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // CbbProcedencia
            // 
            this.CbbProcedencia.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CbbProcedencia.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CbbProcedencia.Enabled = false;
            this.CbbProcedencia.FormattingEnabled = true;
            this.CbbProcedencia.Items.AddRange(new object[] {
            "Cuauhtemoc",
            "Chihuahua",
            "Guerrero"});
            this.CbbProcedencia.Location = new System.Drawing.Point(465, 41);
            this.CbbProcedencia.Name = "CbbProcedencia";
            this.CbbProcedencia.Size = new System.Drawing.Size(250, 21);
            this.CbbProcedencia.TabIndex = 12;
            // 
            // lblTituloDatos
            // 
            this.lblTituloDatos.AutoSize = true;
            this.lblTituloDatos.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTituloDatos.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTituloDatos.Location = new System.Drawing.Point(10, 5);
            this.lblTituloDatos.Name = "lblTituloDatos";
            this.lblTituloDatos.Size = new System.Drawing.Size(213, 25);
            this.lblTituloDatos.TabIndex = 0;
            this.lblTituloDatos.Text = "📝 Datos del Productor";
            this.lblTituloDatos.UseCustomBackColor = true;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(10, 45);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(68, 19);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre:*";
            this.lblNombre.UseCustomBackColor = true;
            // 
            // txtNombre
            // 
            // 
            // 
            // 
            this.txtNombre.CustomButton.Image = null;
            this.txtNombre.CustomButton.Location = new System.Drawing.Point(228, 1);
            this.txtNombre.CustomButton.Name = "";
            this.txtNombre.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtNombre.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtNombre.CustomButton.TabIndex = 1;
            this.txtNombre.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtNombre.CustomButton.UseSelectable = true;
            this.txtNombre.CustomButton.Visible = false;
            this.txtNombre.Enabled = false;
            this.txtNombre.Lines = new string[0];
            this.txtNombre.Location = new System.Drawing.Point(100, 41);
            this.txtNombre.MaxLength = 32767;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.PasswordChar = '\0';
            this.txtNombre.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtNombre.SelectedText = "";
            this.txtNombre.SelectionLength = 0;
            this.txtNombre.SelectionStart = 0;
            this.txtNombre.ShortcutsEnabled = true;
            this.txtNombre.Size = new System.Drawing.Size(250, 23);
            this.txtNombre.TabIndex = 2;
            this.txtNombre.UseSelectable = true;
            this.txtNombre.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtNombre.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblProcedencia
            // 
            this.lblProcedencia.AutoSize = true;
            this.lblProcedencia.Location = new System.Drawing.Point(370, 45);
            this.lblProcedencia.Name = "lblProcedencia";
            this.lblProcedencia.Size = new System.Drawing.Size(90, 19);
            this.lblProcedencia.TabIndex = 3;
            this.lblProcedencia.Text = "Procedencia:*";
            this.lblProcedencia.UseCustomBackColor = true;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(10, 80);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(61, 19);
            this.lblTelefono.TabIndex = 5;
            this.lblTelefono.Text = "Teléfono:";
            this.lblTelefono.UseCustomBackColor = true;
            // 
            // txtTelefono
            // 
            // 
            // 
            // 
            this.txtTelefono.CustomButton.Image = null;
            this.txtTelefono.CustomButton.Location = new System.Drawing.Point(178, 1);
            this.txtTelefono.CustomButton.Name = "";
            this.txtTelefono.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtTelefono.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtTelefono.CustomButton.TabIndex = 1;
            this.txtTelefono.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtTelefono.CustomButton.UseSelectable = true;
            this.txtTelefono.CustomButton.Visible = false;
            this.txtTelefono.Enabled = false;
            this.txtTelefono.Lines = new string[0];
            this.txtTelefono.Location = new System.Drawing.Point(100, 76);
            this.txtTelefono.MaxLength = 32767;
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.PasswordChar = '\0';
            this.txtTelefono.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtTelefono.SelectedText = "";
            this.txtTelefono.SelectionLength = 0;
            this.txtTelefono.SelectionStart = 0;
            this.txtTelefono.ShortcutsEnabled = true;
            this.txtTelefono.Size = new System.Drawing.Size(200, 23);
            this.txtTelefono.TabIndex = 6;
            this.txtTelefono.UseSelectable = true;
            this.txtTelefono.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtTelefono.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblContacto
            // 
            this.lblContacto.AutoSize = true;
            this.lblContacto.Location = new System.Drawing.Point(370, 80);
            this.lblContacto.Name = "lblContacto";
            this.lblContacto.Size = new System.Drawing.Size(65, 19);
            this.lblContacto.TabIndex = 7;
            this.lblContacto.Text = "Contacto:";
            this.lblContacto.UseCustomBackColor = true;
            // 
            // txtContacto
            // 
            // 
            // 
            // 
            this.txtContacto.CustomButton.Image = null;
            this.txtContacto.CustomButton.Location = new System.Drawing.Point(228, 1);
            this.txtContacto.CustomButton.Name = "";
            this.txtContacto.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtContacto.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtContacto.CustomButton.TabIndex = 1;
            this.txtContacto.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtContacto.CustomButton.UseSelectable = true;
            this.txtContacto.CustomButton.Visible = false;
            this.txtContacto.Enabled = false;
            this.txtContacto.Lines = new string[0];
            this.txtContacto.Location = new System.Drawing.Point(465, 76);
            this.txtContacto.MaxLength = 32767;
            this.txtContacto.Name = "txtContacto";
            this.txtContacto.PasswordChar = '\0';
            this.txtContacto.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtContacto.SelectedText = "";
            this.txtContacto.SelectionLength = 0;
            this.txtContacto.SelectionStart = 0;
            this.txtContacto.ShortcutsEnabled = true;
            this.txtContacto.Size = new System.Drawing.Size(250, 23);
            this.txtContacto.TabIndex = 8;
            this.txtContacto.UseSelectable = true;
            this.txtContacto.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtContacto.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // chkActivo
            // 
            this.chkActivo.AutoSize = true;
            this.chkActivo.Checked = true;
            this.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActivo.Enabled = false;
            this.chkActivo.Location = new System.Drawing.Point(100, 110);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.Size = new System.Drawing.Size(57, 15);
            this.chkActivo.TabIndex = 9;
            this.chkActivo.Text = "Activo";
            this.chkActivo.UseCustomBackColor = true;
            this.chkActivo.UseSelectable = true;
            // 
            // panelBotones
            // 
            this.panelBotones.BackColor = System.Drawing.Color.White;
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotones.Location = new System.Drawing.Point(10, 705);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.Size = new System.Drawing.Size(1135, 10);
            this.panelBotones.TabIndex = 3;
            // 
            // panelFiltros
            // 
            this.panelFiltros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelFiltros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFiltros.Controls.Add(this.btnExportarExcel);
            this.panelFiltros.Controls.Add(this.btnLimpiarFiltros);
            this.panelFiltros.Controls.Add(this.btnFiltrar);
            this.panelFiltros.Controls.Add(this.lblTituloFiltros);
            this.panelFiltros.Controls.Add(this.lblBuscar);
            this.panelFiltros.Controls.Add(this.txtBuscar);
            this.panelFiltros.Controls.Add(this.lblFiltroProcedencia);
            this.panelFiltros.Controls.Add(this.cmbFiltroProcedencia);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(0, 5);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Padding = new System.Windows.Forms.Padding(10);
            this.panelFiltros.Size = new System.Drawing.Size(1155, 85);
            this.panelFiltros.TabIndex = 0;
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.Image = global::Almacen.Properties.Resources.file_14969617;
            this.btnExportarExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportarExcel.Location = new System.Drawing.Point(755, 32);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(137, 36);
            this.btnExportarExcel.TabIndex = 29;
            this.btnExportarExcel.Text = "EXPORTAR EXCEL";
            this.btnExportarExcel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportarExcel.UseVisualStyleBackColor = true;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            // 
            // btnLimpiarFiltros
            // 
            this.btnLimpiarFiltros.Image = global::Almacen.Properties.Resources.funnel_603183;
            this.btnLimpiarFiltros.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLimpiarFiltros.Location = new System.Drawing.Point(661, 32);
            this.btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            this.btnLimpiarFiltros.Size = new System.Drawing.Size(88, 36);
            this.btnLimpiarFiltros.TabIndex = 28;
            this.btnLimpiarFiltros.Text = "LIMPIAR";
            this.btnLimpiarFiltros.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLimpiarFiltros.UseVisualStyleBackColor = true;
            this.btnLimpiarFiltros.Click += new System.EventHandler(this.btnLimpiarFiltros_Click);
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.Image = global::Almacen.Properties.Resources.filter_17877208;
            this.btnFiltrar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFiltrar.Location = new System.Drawing.Point(567, 32);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(88, 38);
            this.btnFiltrar.TabIndex = 27;
            this.btnFiltrar.Text = "FILTRAR";
            this.btnFiltrar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnFiltrar.UseVisualStyleBackColor = true;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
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
            this.lblTituloFiltros.UseCustomBackColor = true;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(10, 45);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(51, 19);
            this.lblBuscar.TabIndex = 1;
            this.lblBuscar.Text = "Buscar:";
            this.lblBuscar.UseCustomBackColor = true;
            // 
            // txtBuscar
            // 
            // 
            // 
            // 
            this.txtBuscar.CustomButton.Image = null;
            this.txtBuscar.CustomButton.Location = new System.Drawing.Point(178, 1);
            this.txtBuscar.CustomButton.Name = "";
            this.txtBuscar.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtBuscar.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtBuscar.CustomButton.TabIndex = 1;
            this.txtBuscar.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtBuscar.CustomButton.UseSelectable = true;
            this.txtBuscar.CustomButton.Visible = false;
            this.txtBuscar.Lines = new string[0];
            this.txtBuscar.Location = new System.Drawing.Point(70, 41);
            this.txtBuscar.MaxLength = 32767;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.PasswordChar = '\0';
            this.txtBuscar.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBuscar.SelectedText = "";
            this.txtBuscar.SelectionLength = 0;
            this.txtBuscar.SelectionStart = 0;
            this.txtBuscar.ShortcutsEnabled = true;
            this.txtBuscar.Size = new System.Drawing.Size(200, 23);
            this.txtBuscar.TabIndex = 2;
            this.txtBuscar.UseSelectable = true;
            this.txtBuscar.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtBuscar.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtBuscar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBuscar_KeyPress);
            // 
            // lblFiltroProcedencia
            // 
            this.lblFiltroProcedencia.AutoSize = true;
            this.lblFiltroProcedencia.Location = new System.Drawing.Point(290, 45);
            this.lblFiltroProcedencia.Name = "lblFiltroProcedencia";
            this.lblFiltroProcedencia.Size = new System.Drawing.Size(84, 19);
            this.lblFiltroProcedencia.TabIndex = 3;
            this.lblFiltroProcedencia.Text = "Procedencia:";
            this.lblFiltroProcedencia.UseCustomBackColor = true;
            // 
            // cmbFiltroProcedencia
            // 
            this.cmbFiltroProcedencia.FormattingEnabled = true;
            this.cmbFiltroProcedencia.ItemHeight = 23;
            this.cmbFiltroProcedencia.Location = new System.Drawing.Point(380, 41);
            this.cmbFiltroProcedencia.Name = "cmbFiltroProcedencia";
            this.cmbFiltroProcedencia.Size = new System.Drawing.Size(150, 29);
            this.cmbFiltroProcedencia.TabIndex = 4;
            this.cmbFiltroProcedencia.UseSelectable = true;
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.gridProductores);
            this.panelGrid.Controls.Add(this.panelFiltros);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelGrid.Location = new System.Drawing.Point(20, 60);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.panelGrid.Size = new System.Drawing.Size(1155, 529);
            this.panelGrid.TabIndex = 1;
            // 
            // gridProductores
            // 
            this.gridProductores.AllowUserToAddRows = false;
            this.gridProductores.AllowUserToDeleteRows = false;
            this.gridProductores.AllowUserToResizeRows = false;
            this.gridProductores.BackgroundColor = System.Drawing.Color.White;
            this.gridProductores.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridProductores.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridProductores.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridProductores.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.gridProductores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridProductores.DefaultCellStyle = dataGridViewCellStyle5;
            this.gridProductores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridProductores.EnableHeadersVisualStyles = false;
            this.gridProductores.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridProductores.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.gridProductores.Location = new System.Drawing.Point(0, 90);
            this.gridProductores.Name = "gridProductores";
            this.gridProductores.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridProductores.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.gridProductores.RowHeadersVisible = false;
            this.gridProductores.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridProductores.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridProductores.Size = new System.Drawing.Size(1155, 434);
            this.gridProductores.TabIndex = 0;
            this.gridProductores.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridProductores_CellClick);
            this.gridProductores.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridProductores_CellDoubleClick);
            // 
            // lblTotalRegistros
            // 
            this.lblTotalRegistros.AutoSize = true;
            this.lblTotalRegistros.Location = new System.Drawing.Point(10, 5);
            this.lblTotalRegistros.Name = "lblTotalRegistros";
            this.lblTotalRegistros.Size = new System.Drawing.Size(112, 19);
            this.lblTotalRegistros.TabIndex = 1;
            this.lblTotalRegistros.Text = "Total: 0 registros";
            // 
            // btnEditar
            // 
            this.btnEditar.Location = new System.Drawing.Point(120, 260);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(100, 30);
            this.btnEditar.TabIndex = 3;
            this.btnEditar.Text = "✏️ Editar";
            this.btnEditar.UseSelectable = true;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(230, 260);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(100, 30);
            this.btnEliminar.TabIndex = 4;
            this.btnEliminar.Text = "🗑️ Eliminar";
            this.btnEliminar.UseSelectable = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(780, 260);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(60, 30);
            this.btnRefrescar.TabIndex = 6;
            this.btnRefrescar.Text = "🔄";
            this.btnRefrescar.UseSelectable = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // CatProductoresForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1195, 805);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelPrincipal);
            this.Name = "CatProductoresForm";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "🏷️ Catálogo de Productores";
            this.Load += new System.EventHandler(this.CatProductoresForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CatProductoresForm_KeyDown);
            this.panelPrincipal.ResumeLayout(false);
            this.panelCampos.ResumeLayout(false);
            this.panelCampos.PerformLayout();
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridProductores)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        // ================================================================
        // CONTROLES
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
        private MetroFramework.Controls.MetroLabel lblFiltroProcedencia;
        private MetroFramework.Controls.MetroComboBox cmbFiltroProcedencia;

        // Grid
        private MetroFramework.Controls.MetroGrid gridProductores;
        private MetroFramework.Controls.MetroLabel lblTotalRegistros;
        private MetroFramework.Controls.MetroButton btnEditar;
        private MetroFramework.Controls.MetroButton btnEliminar;
        private MetroFramework.Controls.MetroButton btnRefrescar;

        // Campos
        private MetroFramework.Controls.MetroLabel lblTituloDatos;
        private MetroFramework.Controls.MetroLabel lblNombre;
        private MetroFramework.Controls.MetroTextBox txtNombre;
        private MetroFramework.Controls.MetroLabel lblProcedencia;
        private MetroFramework.Controls.MetroLabel lblTelefono;
        private MetroFramework.Controls.MetroTextBox txtTelefono;
        private MetroFramework.Controls.MetroLabel lblContacto;
        private MetroFramework.Controls.MetroTextBox txtContacto;
        private MetroFramework.Controls.MetroCheckBox chkActivo;
        private System.Windows.Forms.ComboBox CbbProcedencia;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.Button btnLimpiarFiltros;
        private System.Windows.Forms.Button btnExportarExcel;
        private System.Windows.Forms.Button btnNuevo;
    }
}