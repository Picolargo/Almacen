using System;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Almacen
{
    public partial class FrmConfiguracionEmail : Form
    {
        private string servidor_smtp = string.Empty;
        private string RemitenteEMail = string.Empty;
        private string PasswordEmail = string.Empty;
        private int PuertoSMTP = 0;
        private bool SSLCheck = false;
        private string DestinatariosEmail = string.Empty;

        public FrmConfiguracionEmail()
        {
            InitializeComponent();
            CargarConfiguracion();
        }

        private void CargarConfiguracion()
        {
            Txt_server_Smtp.Text = Properties.Settings.Default.ServerSMTP;
            Txt_Remitente.Text = Properties.Settings.Default.RemitenteEMail;
            Txt_Password_SMTP.Text = Properties.Settings.Default.PasswordEmail;
            TxtPuerto.Text = Properties.Settings.Default.PuertoSMTP > 0 ? Properties.Settings.Default.PuertoSMTP.ToString() : "";
            Check_ssl.Checked = Properties.Settings.Default.SSLCheck;
            Txt_Destinatarios.Text = Properties.Settings.Default.DestinatariosEmail;

            email_varibles();
        }

        private void email_varibles()
        {
            servidor_smtp = Properties.Settings.Default.ServerSMTP;
            RemitenteEMail = Properties.Settings.Default.RemitenteEMail;
            PasswordEmail = Properties.Settings.Default.PasswordEmail;
            PuertoSMTP = Properties.Settings.Default.PuertoSMTP;
            SSLCheck = Properties.Settings.Default.SSLCheck;
            DestinatariosEmail = Properties.Settings.Default.DestinatariosEmail;
        }

        private bool ValidarCorreoRemitente()
        {
            string email = Txt_Remitente.Text.Trim();
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (Regex.IsMatch(email, pattern))
            {
                errorProvider1.SetError(Txt_Remitente, "");
                return true;
            }
            else
            {
                errorProvider1.SetError(Txt_Remitente, "Ingrese un único correo válido.");
                return false;
            }
        }

        private void ValidarDestinatarios()
        {
            string input = Txt_Destinatarios.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                errorProvider1.SetError(Txt_Destinatarios, "Ingrese uno o varios correos.");
                return;
            }

            string[] correos = input.Split(',');
            string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            foreach (string correo in correos)
            {
                string c = correo.Trim();
                if (!Regex.IsMatch(c, patron))
                {
                    errorProvider1.SetError(Txt_Destinatarios, "Formato de correo inválido en la lista.");
                    return;
                }
            }

            errorProvider1.SetError(Txt_Destinatarios, "");
        }

        private void test_correo()
        {
            try
            {
                string cuerpoHtml = $@"
<html>
<body style='font-family: Arial; font-size: 14px; color: #333;'>
    <p>Este es un correo de prueba enviado desde el sistema <b>Almacen - Inventario de Cajones</b>.</p>
    <p>La conexión SMTP se ha verificado correctamente.</p>
    <br>
    <p style='color: #888;'>Mensaje generado automáticamente, favor de no responder.</p>
</body>
</html>";

                MailMessage correo = new MailMessage();
                correo.From = new MailAddress(RemitenteEMail);

                foreach (var mail in DestinatariosEmail.Split(','))
                {
                    correo.To.Add(mail.Trim());
                }

                correo.Subject = "Prueba de conexión SMTP - Sistema Almacen";
                correo.Body = cuerpoHtml;
                correo.IsBodyHtml = true;

                SmtpClient smtp = new SmtpClient(servidor_smtp, PuertoSMTP);
                smtp.Credentials = new System.Net.NetworkCredential(RemitenteEMail, PasswordEmail);
                smtp.EnableSsl = SSLCheck;

                smtp.Send(correo);

                MessageBox.Show("El correo de prueba se envió correctamente.",
                    "Prueba exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al enviar el correo de prueba:\n" + ex.Message + ".\nFavor de esperar 24 hrs para la sincronización con su correo o revisar con el administrador de correo electrónico.",
                    "Error SMTP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btn_save_settings_email_Click(object sender, EventArgs e)
        {
            if (!ValidarCorreoRemitente()) return;

            ValidarDestinatarios();
            if (!string.IsNullOrEmpty(errorProvider1.GetError(Txt_Destinatarios))) return;

            if (string.IsNullOrEmpty(Txt_server_Smtp.Text) ||
                string.IsNullOrEmpty(Txt_Password_SMTP.Text) ||
                string.IsNullOrEmpty(TxtPuerto.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos antes de guardar.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Properties.Settings.Default.ServerSMTP = Txt_server_Smtp.Text;
            Properties.Settings.Default.RemitenteEMail = Txt_Remitente.Text;
            Properties.Settings.Default.PasswordEmail = Txt_Password_SMTP.Text;
            Properties.Settings.Default.PuertoSMTP = Convert.ToInt32(TxtPuerto.Text);
            Properties.Settings.Default.SSLCheck = Check_ssl.Checked;
            Properties.Settings.Default.DestinatariosEmail = Txt_Destinatarios.Text;
            Properties.Settings.Default.Save();

            email_varibles();
            test_correo();

            // ✅ CERRAR EL FORMULARIO, NO LA APLICACIÓN
            this.Close();
        }

        private void btn_prueba_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(servidor_smtp) ||
                string.IsNullOrWhiteSpace(RemitenteEMail) ||
                string.IsNullOrWhiteSpace(PasswordEmail) ||
                PuertoSMTP == 0)
            {
                MessageBox.Show("SMTP sin configurar. Guarde la configuración primero.",
                    "SMTP pendiente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            test_correo();
        }
    }
}