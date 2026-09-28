namespace Almacen
{
    partial class EditarMovimientoCajonesForm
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
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblSalidasAsociadas = new MetroFramework.Controls.MetroLabel();
            this.lblFecha = new MetroFramework.Controls.MetroLabel();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblFolio = new MetroFramework.Controls.MetroLabel();
            this.txtFolio = new MetroFramework.Controls.MetroTextBox();
            this.lblProductor = new MetroFramework.Controls.MetroLabel();
            this.cmbProductor = new MetroFramework.Controls.MetroComboBox();
            this.lblTipoAlmacenamiento = new MetroFramework.Controls.MetroLabel();
            this.cmbTipoAlmacenamiento = new MetroFramework.Controls.MetroComboBox();
            this.lblLogo = new MetroFramework.Controls.MetroLabel();
            this.lblVariedad = new MetroFramework.Controls.MetroLabel();
            this.cmbVariedad = new MetroFramework.Controls.MetroComboBox();
            this.lblUbicacion = new MetroFramework.Controls.MetroLabel();
            this.txtUbicacion = new MetroFramework.Controls.MetroTextBox();
            this.lblChofer = new MetroFramework.Controls.MetroLabel();
            this.cmbChofer = new MetroFramework.Controls.MetroComboBox();
            this.lblDestino = new MetroFramework.Controls.MetroLabel();
            this.txtDestino = new MetroFramework.Controls.MetroTextBox();
            this.lblProcedencia = new MetroFramework.Controls.MetroLabel();
            this.txtProcedencia = new MetroFramework.Controls.MetroTextBox();
            this.lblTipoCarga = new MetroFramework.Controls.MetroLabel();
            this.cmbTipoCarga = new MetroFramework.Controls.MetroComboBox();
            this.lblCantidadEntrada = new MetroFramework.Controls.MetroLabel();
            this.nudEntrada = new System.Windows.Forms.NumericUpDown();
            this.lblCantidadSalida = new MetroFramework.Controls.MetroLabel();
            this.nudSalida = new System.Windows.Forms.NumericUpDown();
            this.lblObservaciones = new MetroFramework.Controls.MetroLabel();
            this.txtObservaciones = new MetroFramework.Controls.MetroTextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.CbLogoEntrada = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudEntrada)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalida)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(83)))), ((int)(((byte)(141)))));
            this.lblTitulo.Location = new System.Drawing.Point(23, 70);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(232, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "✏️ EDITAR MOVIMIENTO";
            this.lblTitulo.UseCustomBackColor = true;
            this.lblTitulo.UseCustomForeColor = true;
            this.lblTitulo.UseStyleColors = true;
            // 
            // lblSalidasAsociadas
            // 
            this.lblSalidasAsociadas.AutoSize = true;
            this.lblSalidasAsociadas.FontSize = MetroFramework.MetroLabelSize.Small;
            this.lblSalidasAsociadas.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblSalidasAsociadas.Location = new System.Drawing.Point(23, 105);
            this.lblSalidasAsociadas.MaximumSize = new System.Drawing.Size(700, 0);
            this.lblSalidasAsociadas.Name = "lblSalidasAsociadas";
            this.lblSalidasAsociadas.Size = new System.Drawing.Size(10, 15);
            this.lblSalidasAsociadas.TabIndex = 1;
            this.lblSalidasAsociadas.Text = " ";
            this.lblSalidasAsociadas.UseCustomBackColor = true;
            this.lblSalidasAsociadas.UseCustomForeColor = true;
            this.lblSalidasAsociadas.UseStyleColors = true;
            this.lblSalidasAsociadas.Visible = false;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(23, 179);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(46, 19);
            this.lblFecha.TabIndex = 2;
            this.lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(23, 201);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(140, 20);
            this.dtpFecha.TabIndex = 3;
            // 
            // lblFolio
            // 
            this.lblFolio.AutoSize = true;
            this.lblFolio.Location = new System.Drawing.Point(190, 179);
            this.lblFolio.Name = "lblFolio";
            this.lblFolio.Size = new System.Drawing.Size(41, 19);
            this.lblFolio.TabIndex = 4;
            this.lblFolio.Text = "Folio:";
            // 
            // txtFolio
            // 
            // 
            // 
            // 
            this.txtFolio.CustomButton.Image = null;
            this.txtFolio.CustomButton.Location = new System.Drawing.Point(178, 1);
            this.txtFolio.CustomButton.Name = "";
            this.txtFolio.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtFolio.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFolio.CustomButton.TabIndex = 1;
            this.txtFolio.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFolio.CustomButton.UseSelectable = true;
            this.txtFolio.CustomButton.Visible = false;
            this.txtFolio.Lines = new string[0];
            this.txtFolio.Location = new System.Drawing.Point(190, 201);
            this.txtFolio.MaxLength = 32767;
            this.txtFolio.Name = "txtFolio";
            this.txtFolio.PasswordChar = '\0';
            this.txtFolio.PromptText = "Folio";
            this.txtFolio.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFolio.SelectedText = "";
            this.txtFolio.SelectionLength = 0;
            this.txtFolio.SelectionStart = 0;
            this.txtFolio.ShortcutsEnabled = true;
            this.txtFolio.Size = new System.Drawing.Size(200, 23);
            this.txtFolio.TabIndex = 5;
            this.txtFolio.UseSelectable = true;
            this.txtFolio.WaterMark = "Folio";
            this.txtFolio.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFolio.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblProductor
            // 
            this.lblProductor.AutoSize = true;
            this.lblProductor.Location = new System.Drawing.Point(410, 179);
            this.lblProductor.Name = "lblProductor";
            this.lblProductor.Size = new System.Drawing.Size(72, 19);
            this.lblProductor.TabIndex = 6;
            this.lblProductor.Text = "Productor:";
            // 
            // cmbProductor
            // 
            this.cmbProductor.FormattingEnabled = true;
            this.cmbProductor.ItemHeight = 23;
            this.cmbProductor.Location = new System.Drawing.Point(410, 201);
            this.cmbProductor.Name = "cmbProductor";
            this.cmbProductor.PromptText = "Productor";
            this.cmbProductor.Size = new System.Drawing.Size(280, 29);
            this.cmbProductor.TabIndex = 7;
            this.cmbProductor.UseSelectable = true;
            // 
            // lblTipoAlmacenamiento
            // 
            this.lblTipoAlmacenamiento.AutoSize = true;
            this.lblTipoAlmacenamiento.Location = new System.Drawing.Point(23, 249);
            this.lblTipoAlmacenamiento.Name = "lblTipoAlmacenamiento";
            this.lblTipoAlmacenamiento.Size = new System.Drawing.Size(141, 19);
            this.lblTipoAlmacenamiento.TabIndex = 8;
            this.lblTipoAlmacenamiento.Text = "Tipo Almacenamiento:";
            // 
            // cmbTipoAlmacenamiento
            // 
            this.cmbTipoAlmacenamiento.FormattingEnabled = true;
            this.cmbTipoAlmacenamiento.ItemHeight = 23;
            this.cmbTipoAlmacenamiento.Items.AddRange(new object[] {
            "ATMOSFERA",
            "CONVENCIONAL"});
            this.cmbTipoAlmacenamiento.Location = new System.Drawing.Point(23, 271);
            this.cmbTipoAlmacenamiento.Name = "cmbTipoAlmacenamiento";
            this.cmbTipoAlmacenamiento.PromptText = "Tipo";
            this.cmbTipoAlmacenamiento.Size = new System.Drawing.Size(180, 29);
            this.cmbTipoAlmacenamiento.TabIndex = 9;
            this.cmbTipoAlmacenamiento.UseSelectable = true;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(220, 249);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(42, 19);
            this.lblLogo.TabIndex = 10;
            this.lblLogo.Text = "Logo:";
            // 
            // lblVariedad
            // 
            this.lblVariedad.AutoSize = true;
            this.lblVariedad.Location = new System.Drawing.Point(440, 249);
            this.lblVariedad.Name = "lblVariedad";
            this.lblVariedad.Size = new System.Drawing.Size(63, 19);
            this.lblVariedad.TabIndex = 12;
            this.lblVariedad.Text = "Variedad:";
            // 
            // cmbVariedad
            // 
            this.cmbVariedad.FormattingEnabled = true;
            this.cmbVariedad.ItemHeight = 23;
            this.cmbVariedad.Location = new System.Drawing.Point(440, 271);
            this.cmbVariedad.Name = "cmbVariedad";
            this.cmbVariedad.PromptText = "Variedad";
            this.cmbVariedad.Size = new System.Drawing.Size(250, 29);
            this.cmbVariedad.TabIndex = 13;
            this.cmbVariedad.UseSelectable = true;
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.AutoSize = true;
            this.lblUbicacion.Location = new System.Drawing.Point(23, 319);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(69, 19);
            this.lblUbicacion.TabIndex = 14;
            this.lblUbicacion.Text = "Ubicación:";
            // 
            // txtUbicacion
            // 
            // 
            // 
            // 
            this.txtUbicacion.CustomButton.Image = null;
            this.txtUbicacion.CustomButton.Location = new System.Drawing.Point(178, 1);
            this.txtUbicacion.CustomButton.Name = "";
            this.txtUbicacion.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtUbicacion.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtUbicacion.CustomButton.TabIndex = 1;
            this.txtUbicacion.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtUbicacion.CustomButton.UseSelectable = true;
            this.txtUbicacion.CustomButton.Visible = false;
            this.txtUbicacion.Lines = new string[0];
            this.txtUbicacion.Location = new System.Drawing.Point(23, 341);
            this.txtUbicacion.MaxLength = 32767;
            this.txtUbicacion.Name = "txtUbicacion";
            this.txtUbicacion.PasswordChar = '\0';
            this.txtUbicacion.PromptText = "Ubicación";
            this.txtUbicacion.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtUbicacion.SelectedText = "";
            this.txtUbicacion.SelectionLength = 0;
            this.txtUbicacion.SelectionStart = 0;
            this.txtUbicacion.ShortcutsEnabled = true;
            this.txtUbicacion.Size = new System.Drawing.Size(200, 23);
            this.txtUbicacion.TabIndex = 15;
            this.txtUbicacion.UseSelectable = true;
            this.txtUbicacion.WaterMark = "Ubicación";
            this.txtUbicacion.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtUbicacion.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblChofer
            // 
            this.lblChofer.AutoSize = true;
            this.lblChofer.Location = new System.Drawing.Point(240, 319);
            this.lblChofer.Name = "lblChofer";
            this.lblChofer.Size = new System.Drawing.Size(53, 19);
            this.lblChofer.TabIndex = 16;
            this.lblChofer.Text = "Chofer:";
            // 
            // cmbChofer
            // 
            this.cmbChofer.FormattingEnabled = true;
            this.cmbChofer.ItemHeight = 23;
            this.cmbChofer.Location = new System.Drawing.Point(240, 341);
            this.cmbChofer.Name = "cmbChofer";
            this.cmbChofer.PromptText = "Chofer";
            this.cmbChofer.Size = new System.Drawing.Size(220, 29);
            this.cmbChofer.TabIndex = 17;
            this.cmbChofer.UseSelectable = true;
            // 
            // lblDestino
            // 
            this.lblDestino.AutoSize = true;
            this.lblDestino.Location = new System.Drawing.Point(480, 319);
            this.lblDestino.Name = "lblDestino";
            this.lblDestino.Size = new System.Drawing.Size(55, 19);
            this.lblDestino.TabIndex = 18;
            this.lblDestino.Text = "Destino:";
            // 
            // txtDestino
            // 
            // 
            // 
            // 
            this.txtDestino.CustomButton.Image = null;
            this.txtDestino.CustomButton.Location = new System.Drawing.Point(188, 1);
            this.txtDestino.CustomButton.Name = "";
            this.txtDestino.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtDestino.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtDestino.CustomButton.TabIndex = 1;
            this.txtDestino.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtDestino.CustomButton.UseSelectable = true;
            this.txtDestino.CustomButton.Visible = false;
            this.txtDestino.Lines = new string[0];
            this.txtDestino.Location = new System.Drawing.Point(480, 341);
            this.txtDestino.MaxLength = 32767;
            this.txtDestino.Name = "txtDestino";
            this.txtDestino.PasswordChar = '\0';
            this.txtDestino.PromptText = "Destino";
            this.txtDestino.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtDestino.SelectedText = "";
            this.txtDestino.SelectionLength = 0;
            this.txtDestino.SelectionStart = 0;
            this.txtDestino.ShortcutsEnabled = true;
            this.txtDestino.Size = new System.Drawing.Size(210, 23);
            this.txtDestino.TabIndex = 19;
            this.txtDestino.UseSelectable = true;
            this.txtDestino.WaterMark = "Destino";
            this.txtDestino.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtDestino.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblProcedencia
            // 
            this.lblProcedencia.AutoSize = true;
            this.lblProcedencia.Location = new System.Drawing.Point(23, 389);
            this.lblProcedencia.Name = "lblProcedencia";
            this.lblProcedencia.Size = new System.Drawing.Size(84, 19);
            this.lblProcedencia.TabIndex = 20;
            this.lblProcedencia.Text = "Procedencia:";
            // 
            // txtProcedencia
            // 
            // 
            // 
            // 
            this.txtProcedencia.CustomButton.Image = null;
            this.txtProcedencia.CustomButton.Location = new System.Drawing.Point(268, 1);
            this.txtProcedencia.CustomButton.Name = "";
            this.txtProcedencia.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtProcedencia.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtProcedencia.CustomButton.TabIndex = 1;
            this.txtProcedencia.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtProcedencia.CustomButton.UseSelectable = true;
            this.txtProcedencia.CustomButton.Visible = false;
            this.txtProcedencia.Lines = new string[0];
            this.txtProcedencia.Location = new System.Drawing.Point(23, 411);
            this.txtProcedencia.MaxLength = 32767;
            this.txtProcedencia.Name = "txtProcedencia";
            this.txtProcedencia.PasswordChar = '\0';
            this.txtProcedencia.PromptText = "Procedencia";
            this.txtProcedencia.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtProcedencia.SelectedText = "";
            this.txtProcedencia.SelectionLength = 0;
            this.txtProcedencia.SelectionStart = 0;
            this.txtProcedencia.ShortcutsEnabled = true;
            this.txtProcedencia.Size = new System.Drawing.Size(290, 23);
            this.txtProcedencia.TabIndex = 21;
            this.txtProcedencia.UseSelectable = true;
            this.txtProcedencia.WaterMark = "Procedencia";
            this.txtProcedencia.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtProcedencia.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblTipoCarga
            // 
            this.lblTipoCarga.AutoSize = true;
            this.lblTipoCarga.Location = new System.Drawing.Point(330, 389);
            this.lblTipoCarga.Name = "lblTipoCarga";
            this.lblTipoCarga.Size = new System.Drawing.Size(78, 19);
            this.lblTipoCarga.TabIndex = 22;
            this.lblTipoCarga.Text = "Tipo Carga:";
            // 
            // cmbTipoCarga
            // 
            this.cmbTipoCarga.FormattingEnabled = true;
            this.cmbTipoCarga.ItemHeight = 23;
            this.cmbTipoCarga.Items.AddRange(new object[] {
            "LLENOS",
            "VACIOS"});
            this.cmbTipoCarga.Location = new System.Drawing.Point(330, 411);
            this.cmbTipoCarga.Name = "cmbTipoCarga";
            this.cmbTipoCarga.PromptText = "Tipo Carga";
            this.cmbTipoCarga.Size = new System.Drawing.Size(150, 29);
            this.cmbTipoCarga.TabIndex = 23;
            this.cmbTipoCarga.UseSelectable = true;
            // 
            // lblCantidadEntrada
            // 
            this.lblCantidadEntrada.AutoSize = true;
            this.lblCantidadEntrada.Location = new System.Drawing.Point(500, 389);
            this.lblCantidadEntrada.Name = "lblCantidadEntrada";
            this.lblCantidadEntrada.Size = new System.Drawing.Size(65, 19);
            this.lblCantidadEntrada.TabIndex = 24;
            this.lblCantidadEntrada.Text = "Cantidad:";
            // 
            // nudEntrada
            // 
            this.nudEntrada.Location = new System.Drawing.Point(500, 411);
            this.nudEntrada.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudEntrada.Name = "nudEntrada";
            this.nudEntrada.Size = new System.Drawing.Size(120, 20);
            this.nudEntrada.TabIndex = 25;
            // 
            // lblCantidadSalida
            // 
            this.lblCantidadSalida.AutoSize = true;
            this.lblCantidadSalida.Location = new System.Drawing.Point(500, 389);
            this.lblCantidadSalida.Name = "lblCantidadSalida";
            this.lblCantidadSalida.Size = new System.Drawing.Size(65, 19);
            this.lblCantidadSalida.TabIndex = 26;
            this.lblCantidadSalida.Text = "Cantidad:";
            // 
            // nudSalida
            // 
            this.nudSalida.Location = new System.Drawing.Point(500, 411);
            this.nudSalida.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudSalida.Name = "nudSalida";
            this.nudSalida.Size = new System.Drawing.Size(120, 20);
            this.nudSalida.TabIndex = 27;
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(23, 459);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(98, 19);
            this.lblObservaciones.TabIndex = 28;
            this.lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            // 
            // 
            // 
            this.txtObservaciones.CustomButton.Image = null;
            this.txtObservaciones.CustomButton.Location = new System.Drawing.Point(540, 2);
            this.txtObservaciones.CustomButton.Name = "";
            this.txtObservaciones.CustomButton.Size = new System.Drawing.Size(55, 55);
            this.txtObservaciones.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtObservaciones.CustomButton.TabIndex = 1;
            this.txtObservaciones.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtObservaciones.CustomButton.UseSelectable = true;
            this.txtObservaciones.CustomButton.Visible = false;
            this.txtObservaciones.Lines = new string[0];
            this.txtObservaciones.Location = new System.Drawing.Point(23, 481);
            this.txtObservaciones.MaxLength = 32767;
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.PasswordChar = '\0';
            this.txtObservaciones.PromptText = "Observaciones";
            this.txtObservaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObservaciones.SelectedText = "";
            this.txtObservaciones.SelectionLength = 0;
            this.txtObservaciones.SelectionStart = 0;
            this.txtObservaciones.ShortcutsEnabled = true;
            this.txtObservaciones.Size = new System.Drawing.Size(598, 60);
            this.txtObservaciones.TabIndex = 29;
            this.txtObservaciones.UseSelectable = true;
            this.txtObservaciones.WaterMark = "Observaciones";
            this.txtObservaciones.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtObservaciones.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(23, 559);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(300, 45);
            this.btnGuardar.TabIndex = 30;
            this.btnGuardar.Text = "✅ GUARDAR CAMBIOS";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(340, 559);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(281, 45);
            this.btnCancelar.TabIndex = 31;
            this.btnCancelar.Text = "❌ CANCELAR";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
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
            this.CbLogoEntrada.Location = new System.Drawing.Point(220, 271);
            this.CbLogoEntrada.Name = "CbLogoEntrada";
            this.CbLogoEntrada.Size = new System.Drawing.Size(200, 21);
            this.CbLogoEntrada.TabIndex = 32;
            // 
            // EditarMovimientoCajonesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(832, 667);
            this.Controls.Add(this.CbLogoEntrada);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtObservaciones);
            this.Controls.Add(this.lblObservaciones);
            this.Controls.Add(this.nudSalida);
            this.Controls.Add(this.lblCantidadSalida);
            this.Controls.Add(this.nudEntrada);
            this.Controls.Add(this.lblCantidadEntrada);
            this.Controls.Add(this.cmbTipoCarga);
            this.Controls.Add(this.lblTipoCarga);
            this.Controls.Add(this.txtProcedencia);
            this.Controls.Add(this.lblProcedencia);
            this.Controls.Add(this.txtDestino);
            this.Controls.Add(this.lblDestino);
            this.Controls.Add(this.cmbChofer);
            this.Controls.Add(this.lblChofer);
            this.Controls.Add(this.txtUbicacion);
            this.Controls.Add(this.lblUbicacion);
            this.Controls.Add(this.cmbVariedad);
            this.Controls.Add(this.lblVariedad);
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.cmbTipoAlmacenamiento);
            this.Controls.Add(this.lblTipoAlmacenamiento);
            this.Controls.Add(this.cmbProductor);
            this.Controls.Add(this.lblProductor);
            this.Controls.Add(this.txtFolio);
            this.Controls.Add(this.lblFolio);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.lblSalidasAsociadas);
            this.Controls.Add(this.lblTitulo);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditarMovimientoCajonesForm";
            this.Resizable = false;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "✏️ Editar Movimiento de Cajones";
            this.Load += new System.EventHandler(this.EditarMovimientoCajonesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudEntrada)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalida)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        // Declaración de controles
        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblSalidasAsociadas;
        private MetroFramework.Controls.MetroLabel lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private MetroFramework.Controls.MetroLabel lblFolio;
        private MetroFramework.Controls.MetroTextBox txtFolio;
        private MetroFramework.Controls.MetroLabel lblProductor;
        private MetroFramework.Controls.MetroComboBox cmbProductor;
        private MetroFramework.Controls.MetroLabel lblTipoAlmacenamiento;
        private MetroFramework.Controls.MetroComboBox cmbTipoAlmacenamiento;
        private MetroFramework.Controls.MetroLabel lblLogo;
        private MetroFramework.Controls.MetroLabel lblVariedad;
        private MetroFramework.Controls.MetroComboBox cmbVariedad;
        private MetroFramework.Controls.MetroLabel lblUbicacion;
        private MetroFramework.Controls.MetroTextBox txtUbicacion;
        private MetroFramework.Controls.MetroLabel lblChofer;
        private MetroFramework.Controls.MetroComboBox cmbChofer;
        private MetroFramework.Controls.MetroLabel lblDestino;
        private MetroFramework.Controls.MetroTextBox txtDestino;
        private MetroFramework.Controls.MetroLabel lblProcedencia;
        private MetroFramework.Controls.MetroTextBox txtProcedencia;
        private MetroFramework.Controls.MetroLabel lblTipoCarga;
        private MetroFramework.Controls.MetroComboBox cmbTipoCarga;
        private MetroFramework.Controls.MetroLabel lblCantidadEntrada;
        private System.Windows.Forms.NumericUpDown nudEntrada;
        private MetroFramework.Controls.MetroLabel lblCantidadSalida;
        private System.Windows.Forms.NumericUpDown nudSalida;
        private MetroFramework.Controls.MetroLabel lblObservaciones;
        private MetroFramework.Controls.MetroTextBox txtObservaciones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.ComboBox CbLogoEntrada;
    }
}