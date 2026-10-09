namespace Almacen
{
    partial class EntradaVaciosPicolargoEditForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelPrincipal = new System.Windows.Forms.Panel();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.gridDetalle = new MetroFramework.Controls.MetroGrid();
            this.panelBotonesDetalle = new System.Windows.Forms.Panel();
            this.lblDetalle = new MetroFramework.Controls.MetroLabel();
            this.cardCabecera = new MaterialSkin.Controls.MaterialCard();
            this.txtObservaciones = new MetroFramework.Controls.MetroTextBox();
            this.lblObservaciones = new MetroFramework.Controls.MetroLabel();
            this.cmbChofer = new System.Windows.Forms.ComboBox();
            this.lblChofer = new MetroFramework.Controls.MetroLabel();
            this.cmbProcedencia = new System.Windows.Forms.ComboBox();
            this.lblProcedencia = new MetroFramework.Controls.MetroLabel();
            this.cbProductor = new System.Windows.Forms.ComboBox();
            this.lblProductor = new MetroFramework.Controls.MetroLabel();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblFecha = new MetroFramework.Controls.MetroLabel();
            this.txtFolio = new MetroFramework.Controls.MetroTextBox();
            this.lblFolio = new MetroFramework.Controls.MetroLabel();
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEliminarRenglon = new System.Windows.Forms.Button();
            this.btnAgregarRenglon = new System.Windows.Forms.Button();
            this.panelPrincipal.SuspendLayout();
            this.panelBotones.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).BeginInit();
            this.panelBotonesDetalle.SuspendLayout();
            this.cardCabecera.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelPrincipal
            // 
            this.panelPrincipal.AutoScroll = true;
            this.panelPrincipal.BackColor = System.Drawing.Color.White;
            this.panelPrincipal.Controls.Add(this.panelBotones);
            this.panelPrincipal.Controls.Add(this.panelGrid);
            this.panelPrincipal.Controls.Add(this.panelBotonesDetalle);
            this.panelPrincipal.Controls.Add(this.lblDetalle);
            this.panelPrincipal.Controls.Add(this.cardCabecera);
            this.panelPrincipal.Controls.Add(this.lblTitulo);
            this.panelPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPrincipal.Location = new System.Drawing.Point(20, 60);
            this.panelPrincipal.Name = "panelPrincipal";
            this.panelPrincipal.Padding = new System.Windows.Forms.Padding(10, 10, 10, 15);
            this.panelPrincipal.Size = new System.Drawing.Size(860, 620);
            this.panelPrincipal.TabIndex = 0;
            // 
            // panelBotones
            // 
            this.panelBotones.Controls.Add(this.btnCancelar);
            this.panelBotones.Controls.Add(this.btnGuardar);
            this.panelBotones.Location = new System.Drawing.Point(15, 575);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.Size = new System.Drawing.Size(810, 45);
            this.panelBotones.TabIndex = 5;
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.gridDetalle);
            this.panelGrid.Location = new System.Drawing.Point(15, 300);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Size = new System.Drawing.Size(810, 220);
            this.panelGrid.TabIndex = 3;
            // 
            // gridDetalle
            // 
            this.gridDetalle.AllowUserToAddRows = false;
            this.gridDetalle.AllowUserToDeleteRows = false;
            this.gridDetalle.AllowUserToResizeRows = false;
            this.gridDetalle.BackgroundColor = System.Drawing.Color.White;
            this.gridDetalle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridDetalle.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridDetalle.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridDetalle.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.gridDetalle.ColumnHeadersHeight = 35;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridDetalle.DefaultCellStyle = dataGridViewCellStyle6;
            this.gridDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDetalle.EnableHeadersVisualStyles = false;
            this.gridDetalle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridDetalle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.gridDetalle.Location = new System.Drawing.Point(0, 0);
            this.gridDetalle.Name = "gridDetalle";
            this.gridDetalle.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridDetalle.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.gridDetalle.RowHeadersVisible = false;
            this.gridDetalle.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            this.gridDetalle.RowsDefaultCellStyle = dataGridViewCellStyle8;
            this.gridDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.gridDetalle.Size = new System.Drawing.Size(810, 220);
            this.gridDetalle.TabIndex = 0;
            // 
            // panelBotonesDetalle
            // 
            this.panelBotonesDetalle.Controls.Add(this.btnEliminarRenglon);
            this.panelBotonesDetalle.Controls.Add(this.btnAgregarRenglon);
            this.panelBotonesDetalle.Location = new System.Drawing.Point(15, 525);
            this.panelBotonesDetalle.Name = "panelBotonesDetalle";
            this.panelBotonesDetalle.Size = new System.Drawing.Size(810, 45);
            this.panelBotonesDetalle.TabIndex = 4;
            // 
            // lblDetalle
            // 
            this.lblDetalle.AutoSize = true;
            this.lblDetalle.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblDetalle.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblDetalle.Location = new System.Drawing.Point(15, 265);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(298, 25);
            this.lblDetalle.TabIndex = 2;
            this.lblDetalle.Text = "📦 Detalle de Logos y Cantidades";
            this.lblDetalle.UseCustomBackColor = true;
            // 
            // cardCabecera
            // 
            this.cardCabecera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardCabecera.Controls.Add(this.txtObservaciones);
            this.cardCabecera.Controls.Add(this.lblObservaciones);
            this.cardCabecera.Controls.Add(this.cmbChofer);
            this.cardCabecera.Controls.Add(this.lblChofer);
            this.cardCabecera.Controls.Add(this.cmbProcedencia);
            this.cardCabecera.Controls.Add(this.lblProcedencia);
            this.cardCabecera.Controls.Add(this.cbProductor);
            this.cardCabecera.Controls.Add(this.lblProductor);
            this.cardCabecera.Controls.Add(this.dtpFecha);
            this.cardCabecera.Controls.Add(this.lblFecha);
            this.cardCabecera.Controls.Add(this.txtFolio);
            this.cardCabecera.Controls.Add(this.lblFolio);
            this.cardCabecera.Depth = 0;
            this.cardCabecera.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cardCabecera.Location = new System.Drawing.Point(15, 45);
            this.cardCabecera.Margin = new System.Windows.Forms.Padding(14);
            this.cardCabecera.MouseState = MaterialSkin.MouseState.HOVER;
            this.cardCabecera.Name = "cardCabecera";
            this.cardCabecera.Padding = new System.Windows.Forms.Padding(14);
            this.cardCabecera.Size = new System.Drawing.Size(810, 200);
            this.cardCabecera.TabIndex = 1;
            // 
            // txtObservaciones
            // 
            // 
            // 
            // 
            this.txtObservaciones.CustomButton.Image = null;
            this.txtObservaciones.CustomButton.Location = new System.Drawing.Point(486, 1);
            this.txtObservaciones.CustomButton.Name = "";
            this.txtObservaciones.CustomButton.Size = new System.Drawing.Size(43, 43);
            this.txtObservaciones.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtObservaciones.CustomButton.TabIndex = 1;
            this.txtObservaciones.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtObservaciones.CustomButton.UseSelectable = true;
            this.txtObservaciones.CustomButton.Visible = false;
            this.txtObservaciones.Lines = new string[0];
            this.txtObservaciones.Location = new System.Drawing.Point(150, 129);
            this.txtObservaciones.MaxLength = 500;
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.PasswordChar = '\0';
            this.txtObservaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObservaciones.SelectedText = "";
            this.txtObservaciones.SelectionLength = 0;
            this.txtObservaciones.SelectionStart = 0;
            this.txtObservaciones.ShortcutsEnabled = true;
            this.txtObservaciones.Size = new System.Drawing.Size(530, 45);
            this.txtObservaciones.TabIndex = 11;
            this.txtObservaciones.UseSelectable = true;
            this.txtObservaciones.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtObservaciones.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(20, 130);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(98, 19);
            this.lblObservaciones.TabIndex = 10;
            this.lblObservaciones.Text = "Observaciones:";
            this.lblObservaciones.UseCustomBackColor = true;
            // 
            // cmbChofer
            // 
            this.cmbChofer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbChofer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbChofer.FormattingEnabled = true;
            this.cmbChofer.Location = new System.Drawing.Point(150, 94);
            this.cmbChofer.Name = "cmbChofer";
            this.cmbChofer.Size = new System.Drawing.Size(189, 21);
            this.cmbChofer.TabIndex = 9;
            // 
            // lblChofer
            // 
            this.lblChofer.AutoSize = true;
            this.lblChofer.Location = new System.Drawing.Point(20, 95);
            this.lblChofer.Name = "lblChofer";
            this.lblChofer.Size = new System.Drawing.Size(59, 19);
            this.lblChofer.TabIndex = 8;
            this.lblChofer.Text = "Chofer:*";
            this.lblChofer.UseCustomBackColor = true;
            // 
            // cmbProcedencia
            // 
            this.cmbProcedencia.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProcedencia.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProcedencia.FormattingEnabled = true;
            this.cmbProcedencia.Location = new System.Drawing.Point(500, 59);
            this.cmbProcedencia.Name = "cmbProcedencia";
            this.cmbProcedencia.Size = new System.Drawing.Size(180, 21);
            this.cmbProcedencia.TabIndex = 7;
            // 
            // lblProcedencia
            // 
            this.lblProcedencia.AutoSize = true;
            this.lblProcedencia.Location = new System.Drawing.Point(380, 60);
            this.lblProcedencia.Name = "lblProcedencia";
            this.lblProcedencia.Size = new System.Drawing.Size(90, 19);
            this.lblProcedencia.TabIndex = 6;
            this.lblProcedencia.Text = "Procedencia:*";
            this.lblProcedencia.UseCustomBackColor = true;
            // 
            // cbProductor
            // 
            this.cbProductor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbProductor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbProductor.FormattingEnabled = true;
            this.cbProductor.Location = new System.Drawing.Point(150, 59);
            this.cbProductor.Name = "cbProductor";
            this.cbProductor.Size = new System.Drawing.Size(189, 21);
            this.cbProductor.TabIndex = 5;
            // 
            // lblProductor
            // 
            this.lblProductor.AutoSize = true;
            this.lblProductor.Location = new System.Drawing.Point(20, 60);
            this.lblProductor.Name = "lblProductor";
            this.lblProductor.Size = new System.Drawing.Size(78, 19);
            this.lblProductor.TabIndex = 4;
            this.lblProductor.Text = "Productor:*";
            this.lblProductor.UseCustomBackColor = true;
            // 
            // dtpFecha
            // 
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(500, 24);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(180, 20);
            this.dtpFecha.TabIndex = 3;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(380, 25);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(52, 19);
            this.lblFecha.TabIndex = 2;
            this.lblFecha.Text = "Fecha:*";
            this.lblFecha.UseCustomBackColor = true;
            // 
            // txtFolio
            // 
            // 
            // 
            // 
            this.txtFolio.CustomButton.Image = null;
            this.txtFolio.CustomButton.Location = new System.Drawing.Point(167, 1);
            this.txtFolio.CustomButton.Name = "";
            this.txtFolio.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtFolio.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFolio.CustomButton.TabIndex = 1;
            this.txtFolio.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFolio.CustomButton.UseSelectable = true;
            this.txtFolio.CustomButton.Visible = false;
            this.txtFolio.Lines = new string[0];
            this.txtFolio.Location = new System.Drawing.Point(150, 22);
            this.txtFolio.MaxLength = 50;
            this.txtFolio.Name = "txtFolio";
            this.txtFolio.PasswordChar = '\0';
            this.txtFolio.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFolio.SelectedText = "";
            this.txtFolio.SelectionLength = 0;
            this.txtFolio.SelectionStart = 0;
            this.txtFolio.ShortcutsEnabled = true;
            this.txtFolio.Size = new System.Drawing.Size(189, 23);
            this.txtFolio.TabIndex = 1;
            this.txtFolio.UseSelectable = true;
            this.txtFolio.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFolio.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblFolio
            // 
            this.lblFolio.AutoSize = true;
            this.lblFolio.Location = new System.Drawing.Point(20, 25);
            this.lblFolio.Name = "lblFolio";
            this.lblFolio.Size = new System.Drawing.Size(47, 19);
            this.lblFolio.TabIndex = 0;
            this.lblFolio.Text = "Folio:*";
            this.lblFolio.UseCustomBackColor = true;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(15, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(379, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "📥 Datos de la Entrada de Vacíos Picolargo";
            this.lblTitulo.UseCustomBackColor = true;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.Image = global::Almacen.Properties.Resources.forbidden_15617696;
            this.btnCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelar.Location = new System.Drawing.Point(632, 0);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(100, 42);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "CANCELAR";
            this.btnCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuardar.Image = global::Almacen.Properties.Resources.check_9055077;
            this.btnGuardar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGuardar.Location = new System.Drawing.Point(520, 0);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(106, 42);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "GUARDAR";
            this.btnGuardar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // btnEliminarRenglon
            // 
            this.btnEliminarRenglon.Image = global::Almacen.Properties.Resources.trash_18292359__1_;
            this.btnEliminarRenglon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEliminarRenglon.Location = new System.Drawing.Point(157, 5);
            this.btnEliminarRenglon.Name = "btnEliminarRenglon";
            this.btnEliminarRenglon.Size = new System.Drawing.Size(152, 36);
            this.btnEliminarRenglon.TabIndex = 1;
            this.btnEliminarRenglon.Text = "ELIMINAR RENGLÓN";
            this.btnEliminarRenglon.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEliminarRenglon.UseVisualStyleBackColor = true;
            this.btnEliminarRenglon.Click += new System.EventHandler(this.BtnEliminarRenglon_Click);
            // 
            // btnAgregarRenglon
            // 
            this.btnAgregarRenglon.Image = global::Almacen.Properties.Resources.add_17719580;
            this.btnAgregarRenglon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAgregarRenglon.Location = new System.Drawing.Point(0, 5);
            this.btnAgregarRenglon.Name = "btnAgregarRenglon";
            this.btnAgregarRenglon.Size = new System.Drawing.Size(151, 36);
            this.btnAgregarRenglon.TabIndex = 0;
            this.btnAgregarRenglon.Text = "AGREGAR RENGLÓN";
            this.btnAgregarRenglon.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAgregarRenglon.UseVisualStyleBackColor = true;
            this.btnAgregarRenglon.Click += new System.EventHandler(this.BtnAgregarRenglon_Click);
            // 
            // EntradaVaciosPicolargoEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 700);
            this.Controls.Add(this.panelPrincipal);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(900, 700);
            this.Name = "EntradaVaciosPicolargoEditForm";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "📥 Entrada de Vacíos Picolargo";
            this.panelPrincipal.ResumeLayout(false);
            this.panelPrincipal.PerformLayout();
            this.panelBotones.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).EndInit();
            this.panelBotonesDetalle.ResumeLayout(false);
            this.cardCabecera.ResumeLayout(false);
            this.cardCabecera.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        // ================================================================
        // DECLARACIÓN DE CONTROLES
        // ================================================================
        private System.Windows.Forms.Panel panelPrincipal;
        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MaterialSkin.Controls.MaterialCard cardCabecera;

        // Cabecera
        private MetroFramework.Controls.MetroLabel lblFolio;
        private MetroFramework.Controls.MetroTextBox txtFolio;
        private MetroFramework.Controls.MetroLabel lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private MetroFramework.Controls.MetroLabel lblProductor;
        private System.Windows.Forms.ComboBox cbProductor;
        private MetroFramework.Controls.MetroLabel lblProcedencia;
        private System.Windows.Forms.ComboBox cmbProcedencia;
        private MetroFramework.Controls.MetroLabel lblChofer;
        private System.Windows.Forms.ComboBox cmbChofer;
        private MetroFramework.Controls.MetroLabel lblObservaciones;
        private MetroFramework.Controls.MetroTextBox txtObservaciones;

        // Detalle
        private MetroFramework.Controls.MetroLabel lblDetalle;
        private System.Windows.Forms.Panel panelGrid;
        private MetroFramework.Controls.MetroGrid gridDetalle;
        private System.Windows.Forms.Panel panelBotonesDetalle;
        private System.Windows.Forms.Button btnAgregarRenglon;
        private System.Windows.Forms.Button btnEliminarRenglon;

        // Botones finales
        private System.Windows.Forms.Panel panelBotones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
    }
}