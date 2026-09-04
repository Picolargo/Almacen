namespace Almacen
{
    partial class FrmConfiguracionEmail
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblServidor;
        private System.Windows.Forms.TextBox Txt_server_Smtp;
        private System.Windows.Forms.Label lblRemitente;
        private System.Windows.Forms.TextBox Txt_Remitente;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox Txt_Password_SMTP;
        private System.Windows.Forms.Label lblPuerto;
        private System.Windows.Forms.TextBox TxtPuerto;
        private System.Windows.Forms.CheckBox Check_ssl;
        private System.Windows.Forms.Label lblDestinatarios;
        private System.Windows.Forms.TextBox Txt_Destinatarios;
        private System.Windows.Forms.Button btn_save_settings_email;
        private System.Windows.Forms.Button btn_prueba;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label lblInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblServidor = new System.Windows.Forms.Label();
            this.Txt_server_Smtp = new System.Windows.Forms.TextBox();
            this.lblRemitente = new System.Windows.Forms.Label();
            this.Txt_Remitente = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.Txt_Password_SMTP = new System.Windows.Forms.TextBox();
            this.lblPuerto = new System.Windows.Forms.Label();
            this.TxtPuerto = new System.Windows.Forms.TextBox();
            this.Check_ssl = new System.Windows.Forms.CheckBox();
            this.lblDestinatarios = new System.Windows.Forms.Label();
            this.Txt_Destinatarios = new System.Windows.Forms.TextBox();
            this.btn_save_settings_email = new System.Windows.Forms.Button();
            this.btn_prueba = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblServidor
            // 
            this.lblServidor.AutoSize = true;
            this.lblServidor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblServidor.Location = new System.Drawing.Point(23, 60);
            this.lblServidor.Name = "lblServidor";
            this.lblServidor.Size = new System.Drawing.Size(83, 15);
            this.lblServidor.TabIndex = 0;
            this.lblServidor.Text = "Servidor SMTP:";
            // 
            // Txt_server_Smtp
            // 
            this.Txt_server_Smtp.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_server_Smtp.Location = new System.Drawing.Point(23, 78);
            this.Txt_server_Smtp.Name = "Txt_server_Smtp";
            this.Txt_server_Smtp.Size = new System.Drawing.Size(350, 21);
            this.Txt_server_Smtp.TabIndex = 1;
            // 
            // lblRemitente
            // 
            this.lblRemitente.AutoSize = true;
            this.lblRemitente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemitente.Location = new System.Drawing.Point(23, 110);
            this.lblRemitente.Name = "lblRemitente";
            this.lblRemitente.Size = new System.Drawing.Size(64, 15);
            this.lblRemitente.TabIndex = 2;
            this.lblRemitente.Text = "Remitente:";
            // 
            // Txt_Remitente
            // 
            this.Txt_Remitente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_Remitente.Location = new System.Drawing.Point(23, 128);
            this.Txt_Remitente.Name = "Txt_Remitente";
            this.Txt_Remitente.Size = new System.Drawing.Size(350, 21);
            this.Txt_Remitente.TabIndex = 3;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.Location = new System.Drawing.Point(23, 160);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(69, 15);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Contraseña:";
            // 
            // Txt_Password_SMTP
            // 
            this.Txt_Password_SMTP.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_Password_SMTP.Location = new System.Drawing.Point(23, 178);
            this.Txt_Password_SMTP.Name = "Txt_Password_SMTP";
            this.Txt_Password_SMTP.PasswordChar = '*';
            this.Txt_Password_SMTP.Size = new System.Drawing.Size(350, 21);
            this.Txt_Password_SMTP.TabIndex = 5;
            // 
            // lblPuerto
            // 
            this.lblPuerto.AutoSize = true;
            this.lblPuerto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPuerto.Location = new System.Drawing.Point(23, 210);
            this.lblPuerto.Name = "lblPuerto";
            this.lblPuerto.Size = new System.Drawing.Size(47, 15);
            this.lblPuerto.TabIndex = 6;
            this.lblPuerto.Text = "Puerto:";
            // 
            // TxtPuerto
            // 
            this.TxtPuerto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtPuerto.Location = new System.Drawing.Point(23, 228);
            this.TxtPuerto.Name = "TxtPuerto";
            this.TxtPuerto.Size = new System.Drawing.Size(100, 21);
            this.TxtPuerto.TabIndex = 7;
            // 
            // Check_ssl
            // 
            this.Check_ssl.AutoSize = true;
            this.Check_ssl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Check_ssl.Location = new System.Drawing.Point(23, 258);
            this.Check_ssl.Name = "Check_ssl";
            this.Check_ssl.Size = new System.Drawing.Size(89, 19);
            this.Check_ssl.TabIndex = 8;
            this.Check_ssl.Text = "Habilitar SSL";
            this.Check_ssl.UseVisualStyleBackColor = true;
            // 
            // lblDestinatarios
            // 
            this.lblDestinatarios.AutoSize = true;
            this.lblDestinatarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestinatarios.Location = new System.Drawing.Point(23, 290);
            this.lblDestinatarios.Name = "lblDestinatarios";
            this.lblDestinatarios.Size = new System.Drawing.Size(93, 15);
            this.lblDestinatarios.TabIndex = 9;
            this.lblDestinatarios.Text = "Correos Destino:";
            // 
            // Txt_Destinatarios
            // 
            this.Txt_Destinatarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_Destinatarios.Location = new System.Drawing.Point(23, 308);
            this.Txt_Destinatarios.Multiline = true;
            this.Txt_Destinatarios.Name = "Txt_Destinatarios";
            this.Txt_Destinatarios.Size = new System.Drawing.Size(350, 60);
            this.Txt_Destinatarios.TabIndex = 10;
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblInfo.Location = new System.Drawing.Point(23, 372);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(188, 13);
            this.lblInfo.TabIndex = 11;
            this.lblInfo.Text = "Destinatarios separados por comas (,)";
            // 
            // btn_save_settings_email
            // 
            this.btn_save_settings_email.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btn_save_settings_email.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_save_settings_email.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save_settings_email.ForeColor = System.Drawing.Color.White;
            this.btn_save_settings_email.Location = new System.Drawing.Point(23, 400);
            this.btn_save_settings_email.Name = "btn_save_settings_email";
            this.btn_save_settings_email.Size = new System.Drawing.Size(150, 30);
            this.btn_save_settings_email.TabIndex = 12;
            this.btn_save_settings_email.Text = "GUARDAR";
            this.btn_save_settings_email.UseVisualStyleBackColor = false;
            this.btn_save_settings_email.Click += new System.EventHandler(this.btn_save_settings_email_Click);
            // 
            // btn_prueba
            // 
            this.btn_prueba.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btn_prueba.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_prueba.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_prueba.ForeColor = System.Drawing.Color.White;
            this.btn_prueba.Location = new System.Drawing.Point(180, 400);
            this.btn_prueba.Name = "btn_prueba";
            this.btn_prueba.Size = new System.Drawing.Size(100, 30);
            this.btn_prueba.TabIndex = 13;
            this.btn_prueba.Text = "PRUEBA";
            this.btn_prueba.UseVisualStyleBackColor = false;
            this.btn_prueba.Click += new System.EventHandler(this.btn_prueba_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // FrmConfiguracionEmail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(400, 460);
            this.Controls.Add(this.btn_prueba);
            this.Controls.Add(this.btn_save_settings_email);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.Txt_Destinatarios);
            this.Controls.Add(this.lblDestinatarios);
            this.Controls.Add(this.Check_ssl);
            this.Controls.Add(this.TxtPuerto);
            this.Controls.Add(this.lblPuerto);
            this.Controls.Add(this.Txt_Password_SMTP);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.Txt_Remitente);
            this.Controls.Add(this.lblRemitente);
            this.Controls.Add(this.Txt_server_Smtp);
            this.Controls.Add(this.lblServidor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmConfiguracionEmail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Configuración de Correo Electrónico";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}