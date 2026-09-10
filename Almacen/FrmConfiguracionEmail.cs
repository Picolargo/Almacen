using System;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Almacen.Helpers;  // ← AGREGAR ESTA REFERENCIA

namespace Almacen
{
    public partial class FrmConfiguracionEmail : Form
    {
        // Variables para usar en el envío de correos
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

        /// <summary>
        /// Carga la configuración desde el archivo fijo (no desde Settings)
        /// </summary>
        private void CargarConfiguracion()
        {
            // ✅ CARGAR DESDE ConfiguracionEmail (archivo fijo en ProgramData)
            Txt_server_Smtp.Text = ConfiguracionEmail.ServerSMTP;
            Txt_Remitente.Text = ConfiguracionEmail.RemitenteEmail;
            Txt_Password_SMTP.Text = ConfiguracionEmail.PasswordEmail;
            TxtPuerto.Text = ConfiguracionEmail.PuertoSMTP > 0 ? ConfiguracionEmail.PuertoSMTP.ToString() : "";
            Check_ssl.Checked = ConfiguracionEmail.SSLCheck;
            Txt_Destinatarios.Text = ConfiguracionEmail.DestinatariosEmail;

            email_varibles();
        }

        /// <summary>
        /// Actualiza las variables locales con los valores de configuración
        /// </summary>
        private void email_varibles()
        {
            servidor_smtp = ConfiguracionEmail.ServerSMTP;
            RemitenteEMail = ConfiguracionEmail.RemitenteEmail;
            PasswordEmail = ConfiguracionEmail.PasswordEmail;
            PuertoSMTP = ConfiguracionEmail.PuertoSMTP;
            SSLCheck = ConfiguracionEmail.SSLCheck;
            DestinatariosEmail = ConfiguracionEmail.DestinatariosEmail;
        }

        // ================================================================
        // VALIDACIONES
        // ================================================================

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

        // ================================================================
        // PRUEBA DE CORREO
        // ================================================================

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

        // ================================================================
        // BOTÓN GUARDAR
        // ================================================================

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

            // ✅ GUARDAR EN EL ARCHIVO FIJO (NO EN Settings)
            ConfiguracionEmail.ServerSMTP = Txt_server_Smtp.Text;
            ConfiguracionEmail.RemitenteEmail = Txt_Remitente.Text;
            ConfiguracionEmail.PasswordEmail = Txt_Password_SMTP.Text;
            ConfiguracionEmail.PuertoSMTP = Convert.ToInt32(TxtPuerto.Text);
            ConfiguracionEmail.SSLCheck = Check_ssl.Checked;
            ConfiguracionEmail.DestinatariosEmail = Txt_Destinatarios.Text;

            // ✅ ACTUALIZAR VARIABLES LOCALES
            email_varibles();

            // ✅ PROBAR CORREO
            test_correo();

            // ✅ MOSTRAR MENSAJE DE CONFIRMACIÓN
            MessageBox.Show("✅ Configuración guardada correctamente en:\n" +
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) +
                "\\Picolargo\\Almacen\\email.config",
                "Configuración guardada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // ✅ CERRAR EL FORMULARIO
            this.Close();
        }

        // ================================================================
        // BOTÓN PRUEBA
        // ================================================================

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