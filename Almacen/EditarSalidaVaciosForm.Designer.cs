namespace Almacen
{
    partial class EditarSalidaVaciosForm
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
            this.lblInfo = new MetroFramework.Controls.MetroLabel();
            this.lblProductor = new MetroFramework.Controls.MetroLabel();
            this.txtProductor = new MetroFramework.Controls.MetroTextBox();
            this.lblLogo = new MetroFramework.Controls.MetroLabel();
            this.txtLogo = new MetroFramework.Controls.MetroTextBox();
            this.lblCantidadOriginal = new MetroFramework.Controls.MetroLabel();
            this.txtCantidadOriginal = new MetroFramework.Controls.MetroTextBox();
            this.lblCantidadNueva = new MetroFramework.Controls.MetroLabel();
            this.nudCantidadNueva = new System.Windows.Forms.NumericUpDown();
            this.lblEntregadoA = new MetroFramework.Controls.MetroLabel();
            this.txtEntregadoA = new MetroFramework.Controls.MetroTextBox();
            this.lblObservaciones = new MetroFramework.Controls.MetroLabel();
            this.txtObservaciones = new MetroFramework.Controls.MetroTextBox();
            this.btnGuardar = new MetroFramework.Controls.MetroButton();
            this.btnCancelar = new MetroFramework.Controls.MetroButton();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadNueva)).BeginInit();
            this.SuspendLayout();
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = false;
            this.lblInfo.FontSize = MetroFramework.MetroLabelSize.Medium;
            this.lblInfo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblInfo.Location = new System.Drawing.Point(25, 70);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(430, 45);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "Info";
            // 
            // lblProductor
            // 
            this.lblProductor.AutoSize = true;
            this.lblProductor.Location = new System.Drawing.Point(25, 130);
            this.lblProductor.Name = "lblProductor";
            this.lblProductor.Size = new System.Drawing.Size(75, 19);
            this.lblProductor.TabIndex = 1;
            this.lblProductor.Text = "Productor:";
            // 
            // txtProductor
            // 
            // 
            // 
            // 
            this.txtProductor.CustomButton.Image = null;
            this.txtProductor.CustomButton.Location = new System.Drawing.Point(258, 1);
            this.txtProductor.CustomButton.Name = "";
            this.txtProductor.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtProductor.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtProductor.CustomButton.TabIndex = 1;
            this.txtProductor.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtProductor.CustomButton.UseSelectable = true;
            this.txtProductor.CustomButton.Visible = false;
            this.txtProductor.Lines = new string[0];
            this.txtProductor.Location = new System.Drawing.Point(155, 128);
            this.txtProductor.MaxLength = 32767;
            this.txtProductor.Name = "txtProductor";
            this.txtProductor.PasswordChar = '\0';
            this.txtProductor.ReadOnly = true;
            this.txtProductor.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtProductor.SelectedText = "";
            this.txtProductor.SelectionLength = 0;
            this.txtProductor.SelectionStart = 0;
            this.txtProductor.ShortcutsEnabled = true;
            this.txtProductor.Size = new System.Drawing.Size(280, 23);
            this.txtProductor.TabIndex = 2;
            this.txtProductor.UseSelectable = true;
            this.txtProductor.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtProductor.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(25, 170);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(42, 19);
            this.lblLogo.TabIndex = 3;
            this.lblLogo.Text = "Logo:";
            // 
            // txtLogo
            // 
            // 
            // 
            // 
            this.txtLogo.CustomButton.Image = null;
            this.txtLogo.CustomButton.Location = new System.Drawing.Point(258, 1);
            this.txtLogo.CustomButton.Name = "";
            this.txtLogo.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtLogo.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtLogo.CustomButton.TabIndex = 1;
            this.txtLogo.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtLogo.CustomButton.UseSelectable = true;
            this.txtLogo.CustomButton.Visible = false;
            this.txtLogo.Lines = new string[0];
            this.txtLogo.Location = new System.Drawing.Point(155, 168);
            this.txtLogo.MaxLength = 32767;
            this.txtLogo.Name = "txtLogo";
            this.txtLogo.PasswordChar = '\0';
            this.txtLogo.ReadOnly = true;
            this.txtLogo.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtLogo.SelectedText = "";
            this.txtLogo.SelectionLength = 0;
            this.txtLogo.SelectionStart = 0;
            this.txtLogo.ShortcutsEnabled = true;
            this.txtLogo.Size = new System.Drawing.Size(280, 23);
            this.txtLogo.TabIndex = 4;
            this.txtLogo.UseSelectable = true;
            this.txtLogo.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtLogo.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblCantidadOriginal
            // 
            this.lblCantidadOriginal.AutoSize = true;
            this.lblCantidadOriginal.Location = new System.Drawing.Point(25, 210);
            this.lblCantidadOriginal.Name = "lblCantidadOriginal";
            this.lblCantidadOriginal.Size = new System.Drawing.Size(115, 19);
            this.lblCantidadOriginal.TabIndex = 5;
            this.lblCantidadOriginal.Text = "Cantidad original:";
            // 
            // txtCantidadOriginal
            // 
            // 
            // 
            // 
            this.txtCantidadOriginal.CustomButton.Image = null;
            this.txtCantidadOriginal.CustomButton.Location = new System.Drawing.Point(98, 1);
            this.txtCantidadOriginal.CustomButton.Name = "";
            this.txtCantidadOriginal.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtCantidadOriginal.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtCantidadOriginal.CustomButton.TabIndex = 1;
            this.txtCantidadOriginal.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtCantidadOriginal.CustomButton.UseSelectable = true;
            this.txtCantidadOriginal.CustomButton.Visible = false;
            this.txtCantidadOriginal.Lines = new string[0];
            this.txtCantidadOriginal.Location = new System.Drawing.Point(155, 208);
            this.txtCantidadOriginal.MaxLength = 32767;
            this.txtCantidadOriginal.Name = "txtCantidadOriginal";
            this.txtCantidadOriginal.PasswordChar = '\0';
            this.txtCantidadOriginal.ReadOnly = true;
            this.txtCantidadOriginal.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtCantidadOriginal.SelectedText = "";
            this.txtCantidadOriginal.SelectionLength = 0;
            this.txtCantidadOriginal.SelectionStart = 0;
            this.txtCantidadOriginal.ShortcutsEnabled = true;
            this.txtCantidadOriginal.Size = new System.Drawing.Size(120, 23);
            this.txtCantidadOriginal.TabIndex = 6;
            this.txtCantidadOriginal.UseSelectable = true;
            this.txtCantidadOriginal.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtCantidadOriginal.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblCantidadNueva
            // 
            this.lblCantidadNueva.AutoSize = true;
            this.lblCantidadNueva.Location = new System.Drawing.Point(25, 250);
            this.lblCantidadNueva.Name = "lblCantidadNueva";
            this.lblCantidadNueva.Size = new System.Drawing.Size(104, 19);
            this.lblCantidadNueva.TabIndex = 7;
            this.lblCantidadNueva.Text = "Cantidad nueva:";
            // 
            // nudCantidadNueva
            // 
            this.nudCantidadNueva.Location = new System.Drawing.Point(155, 248);
            this.nudCantidadNueva.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudCantidadNueva.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCantidadNueva.Name = "nudCantidadNueva";
            this.nudCantidadNueva.Size = new System.Drawing.Size(120, 22);
            this.nudCantidadNueva.TabIndex = 8;
            this.nudCantidadNueva.ThousandsSeparator = true;
            this.nudCantidadNueva.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblEntregadoA
            // 
            this.lblEntregadoA.AutoSize = true;
            this.lblEntregadoA.Location = new System.Drawing.Point(25, 290);
            this.lblEntregadoA.Name = "lblEntregadoA";
            this.lblEntregadoA.Size = new System.Drawing.Size(84, 19);
            this.lblEntregadoA.TabIndex = 9;
            this.lblEntregadoA.Text = "Entregado a:";
            // 
            // txtEntregadoA
            // 
            // 
            // 
            // 
            this.txtEntregadoA.CustomButton.Image = null;
            this.txtEntregadoA.CustomButton.Location = new System.Drawing.Point(258, 1);
            this.txtEntregadoA.CustomButton.Name = "";
            this.txtEntregadoA.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtEntregadoA.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtEntregadoA.CustomButton.TabIndex = 1;
            this.txtEntregadoA.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtEntregadoA.CustomButton.UseSelectable = true;
            this.txtEntregadoA.CustomButton.Visible = false;
            this.txtEntregadoA.Lines = new string[0];
            this.txtEntregadoA.Location = new System.Drawing.Point(155, 288);
            this.txtEntregadoA.MaxLength = 32767;
            this.txtEntregadoA.Name = "txtEntregadoA";
            this.txtEntregadoA.PasswordChar = '\0';
            this.txtEntregadoA.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtEntregadoA.SelectedText = "";
            this.txtEntregadoA.SelectionLength = 0;
            this.txtEntregadoA.SelectionStart = 0;
            this.txtEntregadoA.ShortcutsEnabled = true;
            this.txtEntregadoA.Size = new System.Drawing.Size(280, 23);
            this.txtEntregadoA.TabIndex = 10;
            this.txtEntregadoA.UseSelectable = true;
            this.txtEntregadoA.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtEntregadoA.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(25, 330);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(98, 19);
            this.lblObservaciones.TabIndex = 11;
            this.lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            // 
            // 
            // 
            this.txtObservaciones.CustomButton.Image = null;
            this.txtObservaciones.CustomButton.Location = new System.Drawing.Point(197, 2);
            this.txtObservaciones.CustomButton.Name = "";
            this.txtObservaciones.CustomButton.Size = new System.Drawing.Size(81, 81);
            this.txtObservaciones.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtObservaciones.CustomButton.TabIndex = 1;
            this.txtObservaciones.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtObservaciones.CustomButton.UseSelectable = true;
            this.txtObservaciones.CustomButton.Visible = false;
            this.txtObservaciones.Lines = new string[0];
            this.txtObservaciones.Location = new System.Drawing.Point(155, 328);
            this.txtObservaciones.MaxLength = 32767;
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.PasswordChar = '\0';
            this.txtObservaciones.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtObservaciones.SelectedText = "";
            this.txtObservaciones.SelectionLength = 0;
            this.txtObservaciones.SelectionStart = 0;
            this.txtObservaciones.ShortcutsEnabled = true;
            this.txtObservaciones.Size = new System.Drawing.Size(280, 85);
            this.txtObservaciones.TabIndex = 12;
            this.txtObservaciones.UseSelectable = true;
            this.txtObservaciones.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtObservaciones.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(245, 430);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(90, 32);
            this.btnGuardar.Style = MetroFramework.MetroColorStyle.Green;
            this.btnGuardar.TabIndex = 13;
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.UseSelectable = true;
            this.btnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(345, 430);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(90, 32);
            this.btnCancelar.Style = MetroFramework.MetroColorStyle.Red;
            this.btnCancelar.TabIndex = 14;
            this.btnCancelar.Text = "❌ Cancelar";
            this.btnCancelar.UseSelectable = true;
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // EditarSalidaVaciosForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 490);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtObservaciones);
            this.Controls.Add(this.lblObservaciones);
            this.Controls.Add(this.txtEntregadoA);
            this.Controls.Add(this.lblEntregadoA);
            this.Controls.Add(this.nudCantidadNueva);
            this.Controls.Add(this.lblCantidadNueva);
            this.Controls.Add(this.txtCantidadOriginal);
            this.Controls.Add(this.lblCantidadOriginal);
            this.Controls.Add(this.txtLogo);
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.txtProductor);
            this.Controls.Add(this.lblProductor);
            this.Controls.Add(this.lblInfo);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditarSalidaVaciosForm";
            this.Resizable = false;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "Editar Salida de Vacíos";
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadNueva)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private MetroFramework.Controls.MetroLabel lblInfo;
        private MetroFramework.Controls.MetroLabel lblProductor;
        private MetroFramework.Controls.MetroTextBox txtProductor;
        private MetroFramework.Controls.MetroLabel lblLogo;
        private MetroFramework.Controls.MetroTextBox txtLogo;
        private MetroFramework.Controls.MetroLabel lblCantidadOriginal;
        private MetroFramework.Controls.MetroTextBox txtCantidadOriginal;
        private MetroFramework.Controls.MetroLabel lblCantidadNueva;
        private System.Windows.Forms.NumericUpDown nudCantidadNueva;
        private MetroFramework.Controls.MetroLabel lblEntregadoA;
        private MetroFramework.Controls.MetroTextBox txtEntregadoA;
        private MetroFramework.Controls.MetroLabel lblObservaciones;
        private MetroFramework.Controls.MetroTextBox txtObservaciones;
        private MetroFramework.Controls.MetroButton btnGuardar;
        private MetroFramework.Controls.MetroButton btnCancelar;
    }
}