namespace Almacen
{
    partial class EditarOrdenSalidaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblFolioInfo = new MetroFramework.Controls.MetroLabel();
            this.lblFolio = new MetroFramework.Controls.MetroLabel();
            this.txtFolio = new MetroFramework.Controls.MetroTextBox();
            this.lblFechaSalida = new MetroFramework.Controls.MetroLabel();
            this.dtpFechaSalida = new System.Windows.Forms.DateTimePicker();
            this.lblEntregadoA = new MetroFramework.Controls.MetroLabel();
            this.txtEntregadoA = new MetroFramework.Controls.MetroTextBox();
            this.lblAreaDestino = new MetroFramework.Controls.MetroLabel();
            this.cmbAreaDestino = new MetroFramework.Controls.MetroComboBox();
            this.lblVendidoA = new MetroFramework.Controls.MetroLabel();
            this.txtVendidoA = new MetroFramework.Controls.MetroTextBox();
            this.lblPesoBruto = new MetroFramework.Controls.MetroLabel();
            this.txtPesoBruto = new MetroFramework.Controls.MetroTextBox();
            this.lblPesoTaraUnidad = new MetroFramework.Controls.MetroLabel();
            this.nudPesoTaraUnidad = new System.Windows.Forms.NumericUpDown();
            this.lblObservaciones = new MetroFramework.Controls.MetroLabel();
            this.txtObservaciones = new MetroFramework.Controls.MetroTextBox();
            this.lblTotalCajones = new MetroFramework.Controls.MetroLabel();
            this.lblTotalPeso = new MetroFramework.Controls.MetroLabel();
            this.lblPesoTaraTotal = new MetroFramework.Controls.MetroLabel();
            this.lblPesoNeto = new MetroFramework.Controls.MetroLabel();
            this.gridEntradasDisponibles = new MetroFramework.Controls.MetroGrid();
            this.gridDetalleOrden = new MetroFramework.Controls.MetroGrid();
            this.btnAgregarLote = new MetroFramework.Controls.MetroButton();
            this.btnEliminarLote = new MetroFramework.Controls.MetroButton();
            this.btnGuardar = new MetroFramework.Controls.MetroButton();
            this.btnCancelar = new MetroFramework.Controls.MetroButton();
            this.lblLotesDisponibles = new MetroFramework.Controls.MetroLabel();
            this.lblDetalle = new MetroFramework.Controls.MetroLabel();
            this.lblBuscarLote = new MetroFramework.Controls.MetroLabel();
            this.txtBuscarLote = new MetroFramework.Controls.MetroTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudPesoTaraUnidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridEntradasDisponibles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalleOrden)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFolioInfo
            // 
            this.lblFolioInfo.AutoSize = true;
            this.lblFolioInfo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblFolioInfo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblFolioInfo.Location = new System.Drawing.Point(20, 60);
            this.lblFolioInfo.Name = "lblFolioInfo";
            this.lblFolioInfo.Size = new System.Drawing.Size(189, 25);
            this.lblFolioInfo.TabIndex = 0;
            this.lblFolioInfo.Text = "Folio: ---   |   Tipo: ---";
            // 
            // lblFolio
            // 
            this.lblFolio.AutoSize = true;
            this.lblFolio.Location = new System.Drawing.Point(20, 100);
            this.lblFolio.Name = "lblFolio";
            this.lblFolio.Size = new System.Drawing.Size(41, 19);
            this.lblFolio.TabIndex = 1;
            this.lblFolio.Text = "Folio:";
            // 
            // txtFolio
            // 
            // 
            // 
            // 
            this.txtFolio.CustomButton.Image = null;
            this.txtFolio.CustomButton.Location = new System.Drawing.Point(128, 1);
            this.txtFolio.CustomButton.Name = "";
            this.txtFolio.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtFolio.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFolio.CustomButton.TabIndex = 1;
            this.txtFolio.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFolio.CustomButton.UseSelectable = true;
            this.txtFolio.CustomButton.Visible = false;
            this.txtFolio.Lines = new string[0];
            this.txtFolio.Location = new System.Drawing.Point(120, 98);
            this.txtFolio.MaxLength = 32767;
            this.txtFolio.Name = "txtFolio";
            this.txtFolio.PasswordChar = '\0';
            this.txtFolio.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFolio.SelectedText = "";
            this.txtFolio.SelectionLength = 0;
            this.txtFolio.SelectionStart = 0;
            this.txtFolio.ShortcutsEnabled = true;
            this.txtFolio.Size = new System.Drawing.Size(150, 23);
            this.txtFolio.TabIndex = 2;
            this.txtFolio.UseSelectable = true;
            this.txtFolio.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFolio.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblFechaSalida
            // 
            this.lblFechaSalida.AutoSize = true;
            this.lblFechaSalida.Location = new System.Drawing.Point(300, 100);
            this.lblFechaSalida.Name = "lblFechaSalida";
            this.lblFechaSalida.Size = new System.Drawing.Size(80, 19);
            this.lblFechaSalida.TabIndex = 3;
            this.lblFechaSalida.Text = "Fecha/Hora:";
            // 
            // dtpFechaSalida
            // 
            this.dtpFechaSalida.Location = new System.Drawing.Point(420, 98);
            this.dtpFechaSalida.Name = "dtpFechaSalida";
            this.dtpFechaSalida.Size = new System.Drawing.Size(160, 20);
            this.dtpFechaSalida.TabIndex = 4;
            // 
            // lblEntregadoA
            // 
            this.lblEntregadoA.AutoSize = true;
            this.lblEntregadoA.Location = new System.Drawing.Point(20, 140);
            this.lblEntregadoA.Name = "lblEntregadoA";
            this.lblEntregadoA.Size = new System.Drawing.Size(84, 19);
            this.lblEntregadoA.TabIndex = 5;
            this.lblEntregadoA.Text = "Entregado a:";
            // 
            // txtEntregadoA
            // 
            // 
            // 
            // 
            this.txtEntregadoA.CustomButton.Image = null;
            this.txtEntregadoA.CustomButton.Location = new System.Drawing.Point(128, 1);
            this.txtEntregadoA.CustomButton.Name = "";
            this.txtEntregadoA.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtEntregadoA.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtEntregadoA.CustomButton.TabIndex = 1;
            this.txtEntregadoA.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtEntregadoA.CustomButton.UseSelectable = true;
            this.txtEntregadoA.CustomButton.Visible = false;
            this.txtEntregadoA.Lines = new string[0];
            this.txtEntregadoA.Location = new System.Drawing.Point(120, 138);
            this.txtEntregadoA.MaxLength = 32767;
            this.txtEntregadoA.Name = "txtEntregadoA";
            this.txtEntregadoA.PasswordChar = '\0';
            this.txtEntregadoA.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtEntregadoA.SelectedText = "";
            this.txtEntregadoA.SelectionLength = 0;
            this.txtEntregadoA.SelectionStart = 0;
            this.txtEntregadoA.ShortcutsEnabled = true;
            this.txtEntregadoA.Size = new System.Drawing.Size(150, 23);
            this.txtEntregadoA.TabIndex = 6;
            this.txtEntregadoA.UseSelectable = true;
            this.txtEntregadoA.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtEntregadoA.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblAreaDestino
            // 
            this.lblAreaDestino.AutoSize = true;
            this.lblAreaDestino.Location = new System.Drawing.Point(300, 140);
            this.lblAreaDestino.Name = "lblAreaDestino";
            this.lblAreaDestino.Size = new System.Drawing.Size(86, 19);
            this.lblAreaDestino.TabIndex = 7;
            this.lblAreaDestino.Text = "Área destino:";
            // 
            // cmbAreaDestino
            // 
            this.cmbAreaDestino.ItemHeight = 23;
            this.cmbAreaDestino.Location = new System.Drawing.Point(420, 138);
            this.cmbAreaDestino.Name = "cmbAreaDestino";
            this.cmbAreaDestino.Size = new System.Drawing.Size(160, 29);
            this.cmbAreaDestino.TabIndex = 8;
            this.cmbAreaDestino.UseSelectable = true;
            // 
            // lblVendidoA
            // 
            this.lblVendidoA.AutoSize = true;
            this.lblVendidoA.Location = new System.Drawing.Point(20, 140);
            this.lblVendidoA.Name = "lblVendidoA";
            this.lblVendidoA.Size = new System.Drawing.Size(71, 19);
            this.lblVendidoA.TabIndex = 9;
            this.lblVendidoA.Text = "Vendido a:";
            // 
            // txtVendidoA
            // 
            // 
            // 
            // 
            this.txtVendidoA.CustomButton.Image = null;
            this.txtVendidoA.CustomButton.Location = new System.Drawing.Point(128, 1);
            this.txtVendidoA.CustomButton.Name = "";
            this.txtVendidoA.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtVendidoA.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtVendidoA.CustomButton.TabIndex = 1;
            this.txtVendidoA.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtVendidoA.CustomButton.UseSelectable = true;
            this.txtVendidoA.CustomButton.Visible = false;
            this.txtVendidoA.Lines = new string[0];
            this.txtVendidoA.Location = new System.Drawing.Point(120, 138);
            this.txtVendidoA.MaxLength = 32767;
            this.txtVendidoA.Name = "txtVendidoA";
            this.txtVendidoA.PasswordChar = '\0';
            this.txtVendidoA.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtVendidoA.SelectedText = "";
            this.txtVendidoA.SelectionLength = 0;
            this.txtVendidoA.SelectionStart = 0;
            this.txtVendidoA.ShortcutsEnabled = true;
            this.txtVendidoA.Size = new System.Drawing.Size(150, 23);
            this.txtVendidoA.TabIndex = 10;
            this.txtVendidoA.UseSelectable = true;
            this.txtVendidoA.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtVendidoA.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblPesoBruto
            // 
            this.lblPesoBruto.AutoSize = true;
            this.lblPesoBruto.Location = new System.Drawing.Point(300, 140);
            this.lblPesoBruto.Name = "lblPesoBruto";
            this.lblPesoBruto.Size = new System.Drawing.Size(75, 19);
            this.lblPesoBruto.TabIndex = 11;
            this.lblPesoBruto.Text = "Peso Bruto:";
            // 
            // txtPesoBruto
            // 
            // 
            // 
            // 
            this.txtPesoBruto.CustomButton.Image = null;
            this.txtPesoBruto.CustomButton.Location = new System.Drawing.Point(138, 1);
            this.txtPesoBruto.CustomButton.Name = "";
            this.txtPesoBruto.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtPesoBruto.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtPesoBruto.CustomButton.TabIndex = 1;
            this.txtPesoBruto.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtPesoBruto.CustomButton.UseSelectable = true;
            this.txtPesoBruto.CustomButton.Visible = false;
            this.txtPesoBruto.Lines = new string[0];
            this.txtPesoBruto.Location = new System.Drawing.Point(420, 138);
            this.txtPesoBruto.MaxLength = 32767;
            this.txtPesoBruto.Name = "txtPesoBruto";
            this.txtPesoBruto.PasswordChar = '\0';
            this.txtPesoBruto.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPesoBruto.SelectedText = "";
            this.txtPesoBruto.SelectionLength = 0;
            this.txtPesoBruto.SelectionStart = 0;
            this.txtPesoBruto.ShortcutsEnabled = true;
            this.txtPesoBruto.Size = new System.Drawing.Size(160, 23);
            this.txtPesoBruto.TabIndex = 12;
            this.txtPesoBruto.UseSelectable = true;
            this.txtPesoBruto.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtPesoBruto.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtPesoBruto.TextChanged += new System.EventHandler(this.txtPesoBruto_TextChanged);
            // 
            // lblPesoTaraUnidad
            // 
            this.lblPesoTaraUnidad.AutoSize = true;
            this.lblPesoTaraUnidad.Location = new System.Drawing.Point(586, 104);
            this.lblPesoTaraUnidad.Name = "lblPesoTaraUnidad";
            this.lblPesoTaraUnidad.Size = new System.Drawing.Size(106, 19);
            this.lblPesoTaraUnidad.TabIndex = 13;
            this.lblPesoTaraUnidad.Text = "Tara unidad (kg):";
            // 
            // nudPesoTaraUnidad
            // 
            this.nudPesoTaraUnidad.DecimalPlaces = 2;
            this.nudPesoTaraUnidad.Location = new System.Drawing.Point(706, 102);
            this.nudPesoTaraUnidad.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.nudPesoTaraUnidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPesoTaraUnidad.Name = "nudPesoTaraUnidad";
            this.nudPesoTaraUnidad.Size = new System.Drawing.Size(80, 20);
            this.nudPesoTaraUnidad.TabIndex = 14;
            this.nudPesoTaraUnidad.Value = new decimal(new int[] {
            70,
            0,
            0,
            0});
            this.nudPesoTaraUnidad.ValueChanged += new System.EventHandler(this.nudPesoTaraUnidad_ValueChanged);
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(20, 180);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(98, 19);
            this.lblObservaciones.TabIndex = 15;
            this.lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            // 
            // 
            // 
            this.txtObservaciones.CustomButton.Image = null;
            this.txtObservaciones.CustomButton.Location = new System.Drawing.Point(402, 2);
            this.txtObservaciones.CustomButton.Name = "";
            this.txtObservaciones.CustomButton.Size = new System.Drawing.Size(55, 55);
            this.txtObservaciones.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtObservaciones.CustomButton.TabIndex = 1;
            this.txtObservaciones.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtObservaciones.CustomButton.UseSelectable = true;
            this.txtObservaciones.CustomButton.Visible = false;
            this.txtObservaciones.Lines = new string[0];
            this.txtObservaciones.Location = new System.Drawing.Point(120, 178);
            this.txtObservaciones.MaxLength = 32767;
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.PasswordChar = '\0';
            this.txtObservaciones.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtObservaciones.SelectedText = "";
            this.txtObservaciones.SelectionLength = 0;
            this.txtObservaciones.SelectionStart = 0;
            this.txtObservaciones.ShortcutsEnabled = true;
            this.txtObservaciones.Size = new System.Drawing.Size(460, 60);
            this.txtObservaciones.TabIndex = 16;
            this.txtObservaciones.UseSelectable = true;
            this.txtObservaciones.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtObservaciones.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblTotalCajones
            // 
            this.lblTotalCajones.AutoSize = true;
            this.lblTotalCajones.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTotalCajones.Location = new System.Drawing.Point(586, 144);
            this.lblTotalCajones.Name = "lblTotalCajones";
            this.lblTotalCajones.Size = new System.Drawing.Size(112, 19);
            this.lblTotalCajones.TabIndex = 17;
            this.lblTotalCajones.Text = "Total: 0 cajones";
            // 
            // lblTotalPeso
            // 
            this.lblTotalPeso.AutoSize = true;
            this.lblTotalPeso.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTotalPeso.Location = new System.Drawing.Point(586, 169);
            this.lblTotalPeso.Name = "lblTotalPeso";
            this.lblTotalPeso.Size = new System.Drawing.Size(163, 19);
            this.lblTotalPeso.TabIndex = 18;
            this.lblTotalPeso.Text = "Peso Estimado: 0.00 kg";
            // 
            // lblPesoTaraTotal
            // 
            this.lblPesoTaraTotal.AutoSize = true;
            this.lblPesoTaraTotal.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblPesoTaraTotal.Location = new System.Drawing.Point(586, 194);
            this.lblPesoTaraTotal.Name = "lblPesoTaraTotal";
            this.lblPesoTaraTotal.Size = new System.Drawing.Size(132, 19);
            this.lblPesoTaraTotal.TabIndex = 19;
            this.lblPesoTaraTotal.Text = "Tara Total: 0.00 kg";
            // 
            // lblPesoNeto
            // 
            this.lblPesoNeto.AutoSize = true;
            this.lblPesoNeto.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblPesoNeto.Location = new System.Drawing.Point(586, 219);
            this.lblPesoNeto.Name = "lblPesoNeto";
            this.lblPesoNeto.Size = new System.Drawing.Size(135, 19);
            this.lblPesoNeto.TabIndex = 20;
            this.lblPesoNeto.Text = "Peso Neto: 0.00 kg";
            // 
            // gridEntradasDisponibles
            // 
            this.gridEntradasDisponibles.AllowUserToAddRows = false;
            this.gridEntradasDisponibles.AllowUserToDeleteRows = false;
            this.gridEntradasDisponibles.AllowUserToResizeRows = false;
            this.gridEntradasDisponibles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridEntradasDisponibles.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridEntradasDisponibles.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridEntradasDisponibles.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridEntradasDisponibles.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEntradasDisponibles.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridEntradasDisponibles.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridEntradasDisponibles.EnableHeadersVisualStyles = false;
            this.gridEntradasDisponibles.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridEntradasDisponibles.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridEntradasDisponibles.Location = new System.Drawing.Point(20, 307);
            this.gridEntradasDisponibles.Name = "gridEntradasDisponibles";
            this.gridEntradasDisponibles.ReadOnly = true;
            this.gridEntradasDisponibles.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEntradasDisponibles.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridEntradasDisponibles.RowHeadersVisible = false;
            this.gridEntradasDisponibles.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridEntradasDisponibles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridEntradasDisponibles.Size = new System.Drawing.Size(780, 109);
            this.gridEntradasDisponibles.TabIndex = 22;
            // 
            // gridDetalleOrden
            // 
            this.gridDetalleOrden.AllowUserToAddRows = false;
            this.gridDetalleOrden.AllowUserToDeleteRows = false;
            this.gridDetalleOrden.AllowUserToResizeRows = false;
            this.gridDetalleOrden.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridDetalleOrden.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridDetalleOrden.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridDetalleOrden.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridDetalleOrden.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridDetalleOrden.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridDetalleOrden.DefaultCellStyle = dataGridViewCellStyle5;
            this.gridDetalleOrden.EnableHeadersVisualStyles = false;
            this.gridDetalleOrden.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridDetalleOrden.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridDetalleOrden.Location = new System.Drawing.Point(20, 444);
            this.gridDetalleOrden.Name = "gridDetalleOrden";
            this.gridDetalleOrden.ReadOnly = true;
            this.gridDetalleOrden.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridDetalleOrden.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.gridDetalleOrden.RowHeadersVisible = false;
            this.gridDetalleOrden.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridDetalleOrden.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDetalleOrden.Size = new System.Drawing.Size(780, 143);
            this.gridDetalleOrden.TabIndex = 25;
            // 
            // btnAgregarLote
            // 
            this.btnAgregarLote.Location = new System.Drawing.Point(806, 260);
            this.btnAgregarLote.Name = "btnAgregarLote";
            this.btnAgregarLote.Size = new System.Drawing.Size(100, 35);
            this.btnAgregarLote.TabIndex = 23;
            this.btnAgregarLote.Text = "⬇️ Agregar";
            this.btnAgregarLote.UseSelectable = true;
            this.btnAgregarLote.Click += new System.EventHandler(this.btnAgregarLote_Click);
            // 
            // btnEliminarLote
            // 
            this.btnEliminarLote.Location = new System.Drawing.Point(806, 444);
            this.btnEliminarLote.Name = "btnEliminarLote";
            this.btnEliminarLote.Size = new System.Drawing.Size(100, 35);
            this.btnEliminarLote.TabIndex = 26;
            this.btnEliminarLote.Text = "🗑️ Quitar";
            this.btnEliminarLote.UseSelectable = true;
            this.btnEliminarLote.Click += new System.EventHandler(this.btnEliminarLote_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(536, 593);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(120, 40);
            this.btnGuardar.Style = MetroFramework.MetroColorStyle.Green;
            this.btnGuardar.TabIndex = 27;
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.UseSelectable = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(666, 593);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(120, 40);
            this.btnCancelar.Style = MetroFramework.MetroColorStyle.Red;
            this.btnCancelar.TabIndex = 28;
            this.btnCancelar.Text = "❌ Cancelar";
            this.btnCancelar.UseSelectable = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // lblLotesDisponibles
            // 
            this.lblLotesDisponibles.AutoSize = true;
            this.lblLotesDisponibles.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblLotesDisponibles.Location = new System.Drawing.Point(20, 282);
            this.lblLotesDisponibles.Name = "lblLotesDisponibles";
            this.lblLotesDisponibles.Size = new System.Drawing.Size(222, 19);
            this.lblLotesDisponibles.TabIndex = 21;
            this.lblLotesDisponibles.Text = "Lotes disponibles para agregar:";
            // 
            // lblDetalle
            // 
            this.lblDetalle.AutoSize = true;
            this.lblDetalle.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblDetalle.Location = new System.Drawing.Point(20, 419);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(141, 19);
            this.lblDetalle.TabIndex = 24;
            this.lblDetalle.Text = "Detalle de la orden:";
            // 
            // lblBuscarLote
            // 
            this.lblBuscarLote.AutoSize = true;
            this.lblBuscarLote.Location = new System.Drawing.Point(603, 260);
            this.lblBuscarLote.Name = "lblBuscarLote";
            this.lblBuscarLote.Size = new System.Drawing.Size(41, 19);
            this.lblBuscarLote.TabIndex = 29;
            this.lblBuscarLote.Text = "Folio:";
            // 
            // txtBuscarLote
            // 
            // 
            // 
            // 
            this.txtBuscarLote.CustomButton.Image = null;
            this.txtBuscarLote.CustomButton.Location = new System.Drawing.Point(128, 1);
            this.txtBuscarLote.CustomButton.Name = "";
            this.txtBuscarLote.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtBuscarLote.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtBuscarLote.CustomButton.TabIndex = 1;
            this.txtBuscarLote.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtBuscarLote.CustomButton.UseSelectable = true;
            this.txtBuscarLote.CustomButton.Visible = false;
            this.txtBuscarLote.Lines = new string[0];
            this.txtBuscarLote.Location = new System.Drawing.Point(650, 260);
            this.txtBuscarLote.MaxLength = 32767;
            this.txtBuscarLote.Name = "txtBuscarLote";
            this.txtBuscarLote.PasswordChar = '\0';
            this.txtBuscarLote.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBuscarLote.SelectedText = "";
            this.txtBuscarLote.SelectionLength = 0;
            this.txtBuscarLote.SelectionStart = 0;
            this.txtBuscarLote.ShortcutsEnabled = true;
            this.txtBuscarLote.Size = new System.Drawing.Size(150, 23);
            this.txtBuscarLote.TabIndex = 30;
            this.txtBuscarLote.UseSelectable = true;
            this.txtBuscarLote.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtBuscarLote.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtBuscarLote.TextChanged += new System.EventHandler(this.txtBuscarLote_TextChanged);
            // 
            // EditarOrdenSalidaForm
            // 
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(945, 666);
            this.Controls.Add(this.lblBuscarLote);
            this.Controls.Add(this.txtBuscarLote);
            this.Controls.Add(this.lblFolioInfo);
            this.Controls.Add(this.lblFolio);
            this.Controls.Add(this.txtFolio);
            this.Controls.Add(this.lblFechaSalida);
            this.Controls.Add(this.dtpFechaSalida);
            this.Controls.Add(this.lblEntregadoA);
            this.Controls.Add(this.txtEntregadoA);
            this.Controls.Add(this.lblAreaDestino);
            this.Controls.Add(this.cmbAreaDestino);
            this.Controls.Add(this.lblVendidoA);
            this.Controls.Add(this.txtVendidoA);
            this.Controls.Add(this.lblPesoBruto);
            this.Controls.Add(this.txtPesoBruto);
            this.Controls.Add(this.lblPesoTaraUnidad);
            this.Controls.Add(this.nudPesoTaraUnidad);
            this.Controls.Add(this.lblObservaciones);
            this.Controls.Add(this.txtObservaciones);
            this.Controls.Add(this.lblTotalCajones);
            this.Controls.Add(this.lblTotalPeso);
            this.Controls.Add(this.lblPesoTaraTotal);
            this.Controls.Add(this.lblPesoNeto);
            this.Controls.Add(this.lblLotesDisponibles);
            this.Controls.Add(this.gridEntradasDisponibles);
            this.Controls.Add(this.btnAgregarLote);
            this.Controls.Add(this.lblDetalle);
            this.Controls.Add(this.gridDetalleOrden);
            this.Controls.Add(this.btnEliminarLote);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnCancelar);
            this.Name = "EditarOrdenSalidaForm";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "✏️ Editar Orden de Salida";
            this.Load += new System.EventHandler(this.EditarOrdenSalidaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudPesoTaraUnidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridEntradasDisponibles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalleOrden)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private MetroFramework.Controls.MetroLabel lblFolioInfo;
        private MetroFramework.Controls.MetroLabel lblFolio;
        private MetroFramework.Controls.MetroTextBox txtFolio;
        private MetroFramework.Controls.MetroLabel lblFechaSalida;
        private System.Windows.Forms.DateTimePicker dtpFechaSalida;
        private MetroFramework.Controls.MetroLabel lblEntregadoA;
        private MetroFramework.Controls.MetroTextBox txtEntregadoA;
        private MetroFramework.Controls.MetroLabel lblAreaDestino;
        private MetroFramework.Controls.MetroComboBox cmbAreaDestino;
        private MetroFramework.Controls.MetroLabel lblVendidoA;
        private MetroFramework.Controls.MetroTextBox txtVendidoA;
        private MetroFramework.Controls.MetroLabel lblPesoBruto;
        private MetroFramework.Controls.MetroTextBox txtPesoBruto;
        private MetroFramework.Controls.MetroLabel lblPesoTaraUnidad;
        private System.Windows.Forms.NumericUpDown nudPesoTaraUnidad;
        private MetroFramework.Controls.MetroLabel lblObservaciones;
        private MetroFramework.Controls.MetroTextBox txtObservaciones;
        private MetroFramework.Controls.MetroLabel lblTotalCajones;
        private MetroFramework.Controls.MetroLabel lblTotalPeso;
        private MetroFramework.Controls.MetroLabel lblPesoTaraTotal;
        private MetroFramework.Controls.MetroLabel lblPesoNeto;
        private MetroFramework.Controls.MetroGrid gridEntradasDisponibles;
        private MetroFramework.Controls.MetroGrid gridDetalleOrden;
        private MetroFramework.Controls.MetroButton btnAgregarLote;
        private MetroFramework.Controls.MetroButton btnEliminarLote;
        private MetroFramework.Controls.MetroButton btnGuardar;
        private MetroFramework.Controls.MetroButton btnCancelar;
        private MetroFramework.Controls.MetroLabel lblLotesDisponibles;
        private MetroFramework.Controls.MetroLabel lblDetalle;
        private MetroFramework.Controls.MetroLabel lblBuscarLote;
        private MetroFramework.Controls.MetroTextBox txtBuscarLote;
    }
}