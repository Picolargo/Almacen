namespace Almacen
{
    partial class RegistrarRetornoVentasForm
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
            this.gridVentasPendientes = new MetroFramework.Controls.MetroGrid();
            this.lblTituloGrid = new MetroFramework.Controls.MetroLabel();
            this.btnActualizarVentas = new MetroFramework.Controls.MetroButton();
            this.panelFormulario = new System.Windows.Forms.Panel();
            this.materialCard1 = new MaterialSkin.Controls.MaterialCard();
            this.TxtLogo = new MetroFramework.Controls.MetroTextBox();
            this.lblTituloFormulario = new MetroFramework.Controls.MetroLabel();
            this.lblLogo = new MetroFramework.Controls.MetroLabel();
            this.lblFolioRetorno = new MetroFramework.Controls.MetroLabel();
            this.txtFolioRetorno = new MetroFramework.Controls.MetroTextBox();
            this.lblFolioVenta = new MetroFramework.Controls.MetroLabel();
            this.txtFolioVenta = new MetroFramework.Controls.MetroTextBox();
            this.lblFechaRetorno = new MetroFramework.Controls.MetroLabel();
            this.dtpFechaRetorno = new System.Windows.Forms.DateTimePicker();
            this.lblCantidad = new MetroFramework.Controls.MetroLabel();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.lblEntregadoPor = new MetroFramework.Controls.MetroLabel();
            this.txtEntregadoPor = new MetroFramework.Controls.MetroTextBox();
            this.lblObservaciones = new MetroFramework.Controls.MetroLabel();
            this.txtObservaciones = new MetroFramework.Controls.MetroTextBox();
            this.btnGuardar = new MetroFramework.Controls.MetroButton();
            this.btnCancelar = new MetroFramework.Controls.MetroButton();
            this.lbl_mesaje = new MetroFramework.Controls.MetroLabel();
            this.panelPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridVentasPendientes)).BeginInit();
            this.panelFormulario.SuspendLayout();
            this.materialCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.SuspendLayout();
            // 
            // panelPrincipal
            // 
            this.panelPrincipal.AutoScroll = true;
            this.panelPrincipal.BackColor = System.Drawing.Color.White;
            this.panelPrincipal.Controls.Add(this.gridVentasPendientes);
            this.panelPrincipal.Controls.Add(this.lblTituloGrid);
            this.panelPrincipal.Controls.Add(this.btnActualizarVentas);
            this.panelPrincipal.Controls.Add(this.panelFormulario);
            this.panelPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPrincipal.Location = new System.Drawing.Point(20, 60);
            this.panelPrincipal.Name = "panelPrincipal";
            this.panelPrincipal.Padding = new System.Windows.Forms.Padding(10);
            this.panelPrincipal.Size = new System.Drawing.Size(960, 620);
            this.panelPrincipal.TabIndex = 0;
            // 
            // gridVentasPendientes
            // 
            this.gridVentasPendientes.AllowUserToAddRows = false;
            this.gridVentasPendientes.AllowUserToDeleteRows = false;
            this.gridVentasPendientes.AllowUserToResizeRows = false;
            this.gridVentasPendientes.BackgroundColor = System.Drawing.Color.White;
            this.gridVentasPendientes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridVentasPendientes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridVentasPendientes.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridVentasPendientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridVentasPendientes.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridVentasPendientes.EnableHeadersVisualStyles = false;
            this.gridVentasPendientes.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridVentasPendientes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.gridVentasPendientes.Location = new System.Drawing.Point(14, 48);
            this.gridVentasPendientes.Name = "gridVentasPendientes";
            this.gridVentasPendientes.ReadOnly = true;
            this.gridVentasPendientes.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridVentasPendientes.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridVentasPendientes.RowHeadersVisible = false;
            this.gridVentasPendientes.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridVentasPendientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridVentasPendientes.Size = new System.Drawing.Size(930, 180);
            this.gridVentasPendientes.TabIndex = 2;
            this.gridVentasPendientes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridVentasPendientes_CellClick);
            // 
            // lblTituloGrid
            // 
            this.lblTituloGrid.AutoSize = true;
            this.lblTituloGrid.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTituloGrid.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTituloGrid.Location = new System.Drawing.Point(13, 10);
            this.lblTituloGrid.Name = "lblTituloGrid";
            this.lblTituloGrid.Size = new System.Drawing.Size(368, 25);
            this.lblTituloGrid.TabIndex = 0;
            this.lblTituloGrid.Text = "Ventas con cajones pendientes de retorno";
            // 
            // btnActualizarVentas
            // 
            this.btnActualizarVentas.Location = new System.Drawing.Point(780, 10);
            this.btnActualizarVentas.Name = "btnActualizarVentas";
            this.btnActualizarVentas.Size = new System.Drawing.Size(160, 28);
            this.btnActualizarVentas.TabIndex = 1;
            this.btnActualizarVentas.Text = "🔄 Actualizar lista";
            this.btnActualizarVentas.UseSelectable = true;
            this.btnActualizarVentas.Click += new System.EventHandler(this.btnActualizarVentas_Click);
            // 
            // panelFormulario
            // 
            this.panelFormulario.Controls.Add(this.materialCard1);
            this.panelFormulario.Location = new System.Drawing.Point(14, 234);
            this.panelFormulario.Name = "panelFormulario";
            this.panelFormulario.Size = new System.Drawing.Size(930, 350);
            this.panelFormulario.TabIndex = 3;
            // 
            // materialCard1
            // 
            this.materialCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard1.Controls.Add(this.lbl_mesaje);
            this.materialCard1.Controls.Add(this.TxtLogo);
            this.materialCard1.Controls.Add(this.lblTituloFormulario);
            this.materialCard1.Controls.Add(this.lblLogo);
            this.materialCard1.Controls.Add(this.lblFolioRetorno);
            this.materialCard1.Controls.Add(this.txtFolioRetorno);
            this.materialCard1.Controls.Add(this.lblFolioVenta);
            this.materialCard1.Controls.Add(this.txtFolioVenta);
            this.materialCard1.Controls.Add(this.lblFechaRetorno);
            this.materialCard1.Controls.Add(this.dtpFechaRetorno);
            this.materialCard1.Controls.Add(this.lblCantidad);
            this.materialCard1.Controls.Add(this.nudCantidad);
            this.materialCard1.Controls.Add(this.lblEntregadoPor);
            this.materialCard1.Controls.Add(this.txtEntregadoPor);
            this.materialCard1.Controls.Add(this.lblObservaciones);
            this.materialCard1.Controls.Add(this.txtObservaciones);
            this.materialCard1.Controls.Add(this.btnGuardar);
            this.materialCard1.Controls.Add(this.btnCancelar);
            this.materialCard1.Depth = 0;
            this.materialCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialCard1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard1.Location = new System.Drawing.Point(0, 0);
            this.materialCard1.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard1.Name = "materialCard1";
            this.materialCard1.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard1.Size = new System.Drawing.Size(930, 350);
            this.materialCard1.TabIndex = 0;
            // 
            // TxtLogo
            // 
            // 
            // 
            // 
            this.TxtLogo.CustomButton.Image = null;
            this.TxtLogo.CustomButton.Location = new System.Drawing.Point(286, 1);
            this.TxtLogo.CustomButton.Name = "";
            this.TxtLogo.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.TxtLogo.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.TxtLogo.CustomButton.TabIndex = 1;
            this.TxtLogo.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.TxtLogo.CustomButton.UseSelectable = true;
            this.TxtLogo.CustomButton.Visible = false;
            this.TxtLogo.Enabled = false;
            this.TxtLogo.Lines = new string[0];
            this.TxtLogo.Location = new System.Drawing.Point(160, 60);
            this.TxtLogo.MaxLength = 200;
            this.TxtLogo.Name = "TxtLogo";
            this.TxtLogo.PasswordChar = '\0';
            this.TxtLogo.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.TxtLogo.SelectedText = "";
            this.TxtLogo.SelectionLength = 0;
            this.TxtLogo.SelectionStart = 0;
            this.TxtLogo.ShortcutsEnabled = true;
            this.TxtLogo.Size = new System.Drawing.Size(308, 23);
            this.TxtLogo.TabIndex = 14;
            this.TxtLogo.UseSelectable = true;
            this.TxtLogo.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.TxtLogo.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblTituloFormulario
            // 
            this.lblTituloFormulario.AutoSize = true;
            this.lblTituloFormulario.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTituloFormulario.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTituloFormulario.Location = new System.Drawing.Point(17, 14);
            this.lblTituloFormulario.Name = "lblTituloFormulario";
            this.lblTituloFormulario.Size = new System.Drawing.Size(161, 25);
            this.lblTituloFormulario.TabIndex = 0;
            this.lblTituloFormulario.Text = "Datos del retorno";
            this.lblTituloFormulario.UseCustomBackColor = true;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(17, 60);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(108, 19);
            this.lblLogo.TabIndex = 1;
            this.lblLogo.Text = "Logo Picolargo:*";
            this.lblLogo.UseCustomBackColor = true;
            // 
            // lblFolioRetorno
            // 
            this.lblFolioRetorno.AutoSize = true;
            this.lblFolioRetorno.Location = new System.Drawing.Point(17, 100);
            this.lblFolioRetorno.Name = "lblFolioRetorno";
            this.lblFolioRetorno.Size = new System.Drawing.Size(117, 19);
            this.lblFolioRetorno.TabIndex = 3;
            this.lblFolioRetorno.Text = "Folio del retorno:*";
            this.lblFolioRetorno.UseCustomBackColor = true;
            // 
            // txtFolioRetorno
            // 
            // 
            // 
            // 
            this.txtFolioRetorno.CustomButton.Image = null;
            this.txtFolioRetorno.CustomButton.Location = new System.Drawing.Point(138, 1);
            this.txtFolioRetorno.CustomButton.Name = "";
            this.txtFolioRetorno.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtFolioRetorno.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFolioRetorno.CustomButton.TabIndex = 1;
            this.txtFolioRetorno.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFolioRetorno.CustomButton.UseSelectable = true;
            this.txtFolioRetorno.CustomButton.Visible = false;
            this.txtFolioRetorno.Lines = new string[0];
            this.txtFolioRetorno.Location = new System.Drawing.Point(160, 100);
            this.txtFolioRetorno.MaxLength = 50;
            this.txtFolioRetorno.Name = "txtFolioRetorno";
            this.txtFolioRetorno.PasswordChar = '\0';
            this.txtFolioRetorno.PromptText = "Ej: RTN-0001";
            this.txtFolioRetorno.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFolioRetorno.SelectedText = "";
            this.txtFolioRetorno.SelectionLength = 0;
            this.txtFolioRetorno.SelectionStart = 0;
            this.txtFolioRetorno.ShortcutsEnabled = true;
            this.txtFolioRetorno.Size = new System.Drawing.Size(160, 23);
            this.txtFolioRetorno.TabIndex = 2;
            this.txtFolioRetorno.UseSelectable = true;
            this.txtFolioRetorno.WaterMark = "Ej: RTN-0001";
            this.txtFolioRetorno.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFolioRetorno.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtFolioRetorno.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFolioRetorno_KeyPress);
            // 
            // lblFolioVenta
            // 
            this.lblFolioVenta.AutoSize = true;
            this.lblFolioVenta.Location = new System.Drawing.Point(350, 100);
            this.lblFolioVenta.Name = "lblFolioVenta";
            this.lblFolioVenta.Size = new System.Drawing.Size(118, 19);
            this.lblFolioVenta.TabIndex = 5;
            this.lblFolioVenta.Text = "Folio venta origen:";
            this.lblFolioVenta.UseCustomBackColor = true;
            // 
            // txtFolioVenta
            // 
            // 
            // 
            // 
            this.txtFolioVenta.CustomButton.Image = null;
            this.txtFolioVenta.CustomButton.Location = new System.Drawing.Point(138, 1);
            this.txtFolioVenta.CustomButton.Name = "";
            this.txtFolioVenta.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtFolioVenta.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFolioVenta.CustomButton.TabIndex = 1;
            this.txtFolioVenta.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFolioVenta.CustomButton.UseSelectable = true;
            this.txtFolioVenta.CustomButton.Visible = false;
            this.txtFolioVenta.Enabled = false;
            this.txtFolioVenta.Lines = new string[0];
            this.txtFolioVenta.Location = new System.Drawing.Point(490, 100);
            this.txtFolioVenta.MaxLength = 50;
            this.txtFolioVenta.Name = "txtFolioVenta";
            this.txtFolioVenta.PasswordChar = '\0';
            this.txtFolioVenta.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFolioVenta.SelectedText = "";
            this.txtFolioVenta.SelectionLength = 0;
            this.txtFolioVenta.SelectionStart = 0;
            this.txtFolioVenta.ShortcutsEnabled = true;
            this.txtFolioVenta.Size = new System.Drawing.Size(160, 23);
            this.txtFolioVenta.TabIndex = 3;
            this.txtFolioVenta.UseSelectable = true;
            this.txtFolioVenta.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFolioVenta.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblFechaRetorno
            // 
            this.lblFechaRetorno.AutoSize = true;
            this.lblFechaRetorno.Location = new System.Drawing.Point(17, 145);
            this.lblFechaRetorno.Name = "lblFechaRetorno";
            this.lblFechaRetorno.Size = new System.Drawing.Size(100, 19);
            this.lblFechaRetorno.TabIndex = 7;
            this.lblFechaRetorno.Text = "Fecha retorno:*";
            this.lblFechaRetorno.UseCustomBackColor = true;
            // 
            // dtpFechaRetorno
            // 
            this.dtpFechaRetorno.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaRetorno.Location = new System.Drawing.Point(160, 145);
            this.dtpFechaRetorno.Name = "dtpFechaRetorno";
            this.dtpFechaRetorno.Size = new System.Drawing.Size(160, 20);
            this.dtpFechaRetorno.TabIndex = 4;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(350, 145);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(128, 19);
            this.lblCantidad.TabIndex = 9;
            this.lblCantidad.Text = "Cajones a retornar:*";
            this.lblCantidad.UseCustomBackColor = true;
            // 
            // nudCantidad
            // 
            this.nudCantidad.BackColor = System.Drawing.Color.White;
            this.nudCantidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudCantidad.Location = new System.Drawing.Point(490, 145);
            this.nudCantidad.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(100, 20);
            this.nudCantidad.TabIndex = 5;
            this.nudCantidad.ThousandsSeparator = true;
            this.nudCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblEntregadoPor
            // 
            this.lblEntregadoPor.AutoSize = true;
            this.lblEntregadoPor.Location = new System.Drawing.Point(17, 185);
            this.lblEntregadoPor.Name = "lblEntregadoPor";
            this.lblEntregadoPor.Size = new System.Drawing.Size(99, 19);
            this.lblEntregadoPor.TabIndex = 11;
            this.lblEntregadoPor.Text = "Entregado por:";
            this.lblEntregadoPor.UseCustomBackColor = true;
            // 
            // txtEntregadoPor
            // 
            // 
            // 
            // 
            this.txtEntregadoPor.CustomButton.Image = null;
            this.txtEntregadoPor.CustomButton.Location = new System.Drawing.Point(238, 1);
            this.txtEntregadoPor.CustomButton.Name = "";
            this.txtEntregadoPor.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtEntregadoPor.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtEntregadoPor.CustomButton.TabIndex = 1;
            this.txtEntregadoPor.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtEntregadoPor.CustomButton.UseSelectable = true;
            this.txtEntregadoPor.CustomButton.Visible = false;
            this.txtEntregadoPor.Lines = new string[0];
            this.txtEntregadoPor.Location = new System.Drawing.Point(160, 185);
            this.txtEntregadoPor.MaxLength = 200;
            this.txtEntregadoPor.Name = "txtEntregadoPor";
            this.txtEntregadoPor.PasswordChar = '\0';
            this.txtEntregadoPor.PromptText = "Nombre de quien devuelve";
            this.txtEntregadoPor.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtEntregadoPor.SelectedText = "";
            this.txtEntregadoPor.SelectionLength = 0;
            this.txtEntregadoPor.SelectionStart = 0;
            this.txtEntregadoPor.ShortcutsEnabled = true;
            this.txtEntregadoPor.Size = new System.Drawing.Size(260, 23);
            this.txtEntregadoPor.TabIndex = 6;
            this.txtEntregadoPor.UseSelectable = true;
            this.txtEntregadoPor.WaterMark = "Nombre de quien devuelve";
            this.txtEntregadoPor.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtEntregadoPor.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(17, 225);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(98, 19);
            this.lblObservaciones.TabIndex = 13;
            this.lblObservaciones.Text = "Observaciones:";
            this.lblObservaciones.UseCustomBackColor = true;
            // 
            // txtObservaciones
            // 
            // 
            // 
            // 
            this.txtObservaciones.CustomButton.Image = null;
            this.txtObservaciones.CustomButton.Location = new System.Drawing.Point(352, 2);
            this.txtObservaciones.CustomButton.Name = "";
            this.txtObservaciones.CustomButton.Size = new System.Drawing.Size(55, 55);
            this.txtObservaciones.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtObservaciones.CustomButton.TabIndex = 1;
            this.txtObservaciones.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtObservaciones.CustomButton.UseSelectable = true;
            this.txtObservaciones.CustomButton.Visible = false;
            this.txtObservaciones.Lines = new string[0];
            this.txtObservaciones.Location = new System.Drawing.Point(160, 225);
            this.txtObservaciones.MaxLength = 500;
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.PasswordChar = '\0';
            this.txtObservaciones.PromptText = "Opcional";
            this.txtObservaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObservaciones.SelectedText = "";
            this.txtObservaciones.SelectionLength = 0;
            this.txtObservaciones.SelectionStart = 0;
            this.txtObservaciones.ShortcutsEnabled = true;
            this.txtObservaciones.Size = new System.Drawing.Size(410, 60);
            this.txtObservaciones.TabIndex = 7;
            this.txtObservaciones.UseSelectable = true;
            this.txtObservaciones.WaterMark = "Opcional";
            this.txtObservaciones.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtObservaciones.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(680, 296);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(120, 35);
            this.btnGuardar.TabIndex = 8;
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.UseSelectable = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(806, 296);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(100, 35);
            this.btnCancelar.TabIndex = 9;
            this.btnCancelar.Text = "❌ Cancelar";
            this.btnCancelar.UseSelectable = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // lbl_mesaje
            // 
            this.lbl_mesaje.AutoSize = true;
            this.lbl_mesaje.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lbl_mesaje.ForeColor = System.Drawing.Color.Red;
            this.lbl_mesaje.Location = new System.Drawing.Point(184, 14);
            this.lbl_mesaje.Name = "lbl_mesaje";
            this.lbl_mesaje.Size = new System.Drawing.Size(246, 25);
            this.lbl_mesaje.TabIndex = 15;
            this.lbl_mesaje.Text = "Favor de selecionar un renglón";
            this.lbl_mesaje.UseCustomBackColor = true;
            this.lbl_mesaje.UseCustomForeColor = true;
            // 
            // RegistrarRetornoVentasForm
            // 
            this.AcceptButton = this.btnGuardar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.panelPrincipal);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RegistrarRetornoVentasForm";
            this.Resizable = false;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "🔄 Registrar Retorno de Ventas";
            this.panelPrincipal.ResumeLayout(false);
            this.panelPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridVentasPendientes)).EndInit();
            this.panelFormulario.ResumeLayout(false);
            this.materialCard1.ResumeLayout(false);
            this.materialCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        // ================================================================
        // DECLARACIÓN DE CONTROLES
        // ================================================================
        private System.Windows.Forms.Panel panelPrincipal;
        private System.Windows.Forms.Panel panelFormulario;
        private MaterialSkin.Controls.MaterialCard materialCard1;
        private MetroFramework.Controls.MetroLabel lblTituloGrid;
        private MetroFramework.Controls.MetroButton btnActualizarVentas;
        private MetroFramework.Controls.MetroGrid gridVentasPendientes;
        private MetroFramework.Controls.MetroLabel lblTituloFormulario;
        private MetroFramework.Controls.MetroLabel lblLogo;
        private MetroFramework.Controls.MetroLabel lblFolioRetorno;
        private MetroFramework.Controls.MetroTextBox txtFolioRetorno;
        private MetroFramework.Controls.MetroLabel lblFolioVenta;
        private MetroFramework.Controls.MetroTextBox txtFolioVenta;
        private MetroFramework.Controls.MetroLabel lblFechaRetorno;
        private System.Windows.Forms.DateTimePicker dtpFechaRetorno;
        private MetroFramework.Controls.MetroLabel lblCantidad;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private MetroFramework.Controls.MetroLabel lblEntregadoPor;
        private MetroFramework.Controls.MetroTextBox txtEntregadoPor;
        private MetroFramework.Controls.MetroLabel lblObservaciones;
        private MetroFramework.Controls.MetroTextBox txtObservaciones;
        private MetroFramework.Controls.MetroButton btnGuardar;
        private MetroFramework.Controls.MetroButton btnCancelar;
        private MetroFramework.Controls.MetroTextBox TxtLogo;
        private MetroFramework.Controls.MetroLabel lbl_mesaje;
    }
}