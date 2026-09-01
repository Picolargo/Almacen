using Almacen;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Almacen
{
    public partial class login : Form
    {
        // ================================================================
        // ✅ PROPIEDADES PÚBLICAS PARA PASAR DATOS AL FORMULARIO PRINCIPAL
        // ================================================================
        public string NoEmpleado { get; private set; }
        public string NomEmpleado { get; private set; }
        public int IdUser { get; private set; }
        public string Nivel { get; private set; }
        public string ConnectionString { get; private set; }
        public string ConnectionEmpleadoString { get; private set; }
        // Variables para la animación de imágenes
        private Image image1;
        private Image image2;
        private Image image3;
        private Timer animationTimer;
        private float transitionProgress = 0f;
        private const float TransitionSpeed = 0.1f;
        private bool isHovering = false;
        private bool showingImage3 = false;
        //variable para la conexión a la base de datos
        string connectionString = string.Empty;
        string connectionEmpleadoString = string.Empty;


        // seccion para activar el drag en el formulario
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        private bool mostrarPassword = false;

        public login()
        {
            InitializeComponent();
            // ✅ Establecer DialogResult por defecto
            this.DialogResult = DialogResult.None;
            InitializeAnimation();// Inicializa el temporizador de animación


            // Configuración para lbl_limpiar
            LabelAnimator.SetupLabel(
                lbl_limpiar,
                normalColor: Color.FromArgb(25, 118, 210),
                hoverColor: Color.FromArgb(129, 212, 250),
                clickColor: Color.FromArgb(33, 150, 243),
                originalSize: 9.75f,
                clickedSize: 8.75f);
            // Configuración para lbl_salir (mismos parámetros)
            LabelAnimator.SetupLabel(
                lbl_salir,
                normalColor: Color.FromArgb(25, 118, 210),
                hoverColor: Color.FromArgb(129, 212, 250),
                clickColor: Color.FromArgb(33, 150, 243),
                originalSize: 9.75f,
                clickedSize: 8.75f);

            // Asegúrate de cargar tus imágenes desde los recursos
            image1 = Almacen.Properties.Resources._5172968_disable_eye_hidden_hide_internet_icon; // Reemplaza con tus imágenes reales
            image2 = Almacen.Properties.Resources._5173015_eye_focus_internet_scan_security_icon;
            image3 = Almacen.Properties.Resources._5172950_business_eye_focus_internet_security_icon;

            this.FormBorderStyle = FormBorderStyle.None;
            this.MouseDown += (sender, e) => {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(this.Handle, 0x112, 0xf012, 0);
                }
            };
        }
        private void MigrarConfiguracion()
        {
            if (!Properties.Settings.Default.ConfiguracionMigrada)
            {
                try
                {
                    // Recuperar la configuración de la versión anterior
                    Properties.Settings.Default.Upgrade();

                    // Marcar que ya se realizó la migración
                    Properties.Settings.Default.ConfiguracionMigrada = true;

                    // Guardar la configuración migrada
                    Properties.Settings.Default.Save();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "No se pudo recuperar la configuración anterior.\n\n" +
                        ex.Message,
                        "Error de configuración",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }
        private void InitializeAnimation()
        {
            animationTimer = new Timer
            {
                Interval = 16 // ~60 FPS
            };
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if (isHovering)
            {
                transitionProgress += TransitionSpeed;
                if (transitionProgress > 1f) transitionProgress = 1f;
            }
            else
            {
                transitionProgress -= TransitionSpeed;
                if (transitionProgress < 0f) transitionProgress = 0f;
            }

            if (showingImage3)
            {
                // Animación entre imagen2 e imagen3
                if (transitionProgress > 0f && transitionProgress < 1f)
                {
                    pictureBox4.Image = BlendImages(image3, image2, transitionProgress);
                }
                else if (transitionProgress <= 0f)
                {
                    pictureBox4.Image = image3;
                }
                else if (transitionProgress >= 1f)
                {
                    pictureBox4.Image = image2;
                }
            }
            else
            {
                // Animación entre imagen1 e imagen2
                if (transitionProgress > 0f && transitionProgress < 1f)
                {
                    pictureBox4.Image = BlendImages(image1, image2, transitionProgress);
                }
                else if (transitionProgress <= 0f)
                {
                    pictureBox4.Image = image1;
                }
                else if (transitionProgress >= 1f)
                {
                    pictureBox4.Image = image2;
                }
            }
        }

        private Bitmap BlendImages(Image img1, Image img2, float blendFactor)
        {
            if (img1 == null || img2 == null) return null;

            Bitmap bmp = new Bitmap(img1.Width, img1.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                // Primero dibujar la imagen1 con opacidad decreciente
                ColorMatrix cm1 = new ColorMatrix();
                cm1.Matrix33 = 1 - blendFactor; // Opacidad
                ImageAttributes ia1 = new ImageAttributes();
                ia1.SetColorMatrix(cm1);

                g.DrawImage(img1,
                    new Rectangle(0, 0, img1.Width, img1.Height),
                    0, 0, img1.Width, img1.Height,
                    GraphicsUnit.Pixel, ia1);

                // Luego dibujar la imagen2 con opacidad creciente
                ColorMatrix cm2 = new ColorMatrix();
                cm2.Matrix33 = blendFactor; // Opacidad
                ImageAttributes ia2 = new ImageAttributes();
                ia2.SetColorMatrix(cm2);

                g.DrawImage(img2,
                    new Rectangle(0, 0, img2.Width, img2.Height),
                    0, 0, img2.Width, img2.Height,
                    GraphicsUnit.Pixel, ia2);
            }
            return bmp;
        }

        private void pictureBox4_MouseEnter(object sender, EventArgs e)
        {
            isHovering = true;
        }

        private void pictureBox4_MouseLeave(object sender, EventArgs e)
        {
            isHovering = false;
        }

        private void btn_iniciar_Click(object sender, EventArgs e)
        {
            string var_servidor = Almacen.Properties.Settings.Default.Servidor;
            string var_password = Almacen.Properties.Settings.Default.Contrasena;
            string var_usuario = Almacen.Properties.Settings.Default.Usuario;

            if (!string.IsNullOrEmpty(var_servidor) && !string.IsNullOrEmpty(var_password) && !string.IsNullOrEmpty(var_usuario))
            {
                connectionString = $"Host={var_servidor};Port=5433;Username={var_usuario};Password={var_password};Database=Almacen";
                connectionEmpleadoString = $"Host={var_servidor};Port=5433;Username={var_usuario};Password={var_password};Database=Empleados";
            }
            else
            {
                var frm = new Coneccion_Server();
                frm.Owner = this;
                frm.TopMost = true;
                frm.Show();
                this.Hide();
                return;
            }

            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionEmpleadoString);
                bool isValid = dbHelper.ValidateUser(txt_user_name.Text, txt_password.Text, out string errorMessage);

                if (errorMessage == "CONNECTION_ERROR")
                {
                    MetroFramework.MetroMessageBox.Show(this,
                        "No hay conexión a Internet. Por favor, verifique su conexión de red e intente nuevamente.",
                        "Error de Conexión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                if (isValid)
                {
                    DataRow userInfo = dbHelper.GetUserInfo(txt_user_name.Text, out string userInfoError);

                    if (userInfoError == "CONNECTION_ERROR")
                    {
                        MetroFramework.MetroMessageBox.Show(this,
                            "No hay conexión a Internet. Por favor, verifique su conexión de red e intente nuevamente.",
                            "Error de Conexión",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    if (userInfo != null)
                    {
                        int idUser = Convert.ToInt32(userInfo["ID_User"]);
                        string nivel = userInfo["Nivel"].ToString();
                        string noEmpleado = userInfo["No_Empleado"].ToString();
                        string nomEmpleado = userInfo["Usuario"].ToString();

                        // ================================================================
                        // ✅ GUARDAR DATOS EN PROPIEDADES PÚBLICAS
                        // ================================================================
                        this.IdUser = idUser;
                        this.Nivel = nivel;
                        this.NoEmpleado = noEmpleado;
                        this.NomEmpleado = nomEmpleado;
                        this.ConnectionString = connectionString;
                        this.ConnectionEmpleadoString = connectionEmpleadoString;

                        // ================================================================
                        // ✅ ESTABLECER RESULTADO EXITOSO Y CERRAR LOGIN
                        // ================================================================
                        this.DialogResult = DialogResult.OK;
                        this.Close();  // ← ¡CIERRA EL LOGIN! NO USES Hide()
                    }
                }
                else
                {
                    MetroFramework.MetroMessageBox.Show(this,
                        "El usuario y/o la contraseña son incorrectos. Por favor, verifique sus datos e intente nuevamente.",
                        "Advertencia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    limpiarCampos();
                    txt_user_name.Focus();
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this,
                    $"Error inesperado: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            // Alternar entre image1 e image3 con cada clic
            showingImage3 = !showingImage3;

            // Reiniciar la animación
            transitionProgress = 0f;

            // Forzar una actualización inmediata
            if (showingImage3 ||!(mostrarPassword))
            {
                pictureBox4.Image = image3;
                // Mostrar contraseña
                txt_password.PasswordChar = '\0'; // Esto quita el carácter de ocultamiento
                mostrarPassword = true;
            }
            else
            {
                pictureBox4.Image = image1;
                // Ocultar contraseña
                txt_password.PasswordChar = '*';
                mostrarPassword = false;
            }
        }

        private void lbl_limpiar_Click(object sender, EventArgs e)
        {
            limpiarCampos(); // Llama al método para limpiar los campos de texto
        }
        private void limpiarCampos()
        {
            txt_user_name.Clear();
            txt_password.Clear();
            txt_user_name.Focus(); // Enfoca el campo de usuario
        }

        private void lbl_salir_Click(object sender, EventArgs e)
        {
            // ✅ Establecer DialogResult = Cancel y cerrar
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txt_password_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_iniciar_Click(btn_iniciar, EventArgs.Empty);
                e.SuppressKeyPress = true; // evita el beep
            }
        }

        private void cambiar_servidor()
        {
            Almacen.Properties.Settings.Default.Servidor = string.Empty;
            Almacen.Properties.Settings.Default.Usuario = string.Empty;
            Almacen.Properties.Settings.Default.Contrasena = string.Empty;
            Almacen.Properties.Settings.Default.Save();
        }

        private void login_Shown(object sender, EventArgs e)
        {
            //cambiar_servidor();
            MigrarConfiguracion();
            string var_servidor = Almacen.Properties.Settings.Default.Servidor;
            string var_password = Almacen.Properties.Settings.Default.Contrasena;
            string var_usuario = Almacen.Properties.Settings.Default.Usuario;
            //MessageBox.Show(Almacen.Properties.Settings.Default.Servidor);

            if (!string.IsNullOrEmpty(var_servidor) && !string.IsNullOrEmpty(var_password) && !string.IsNullOrEmpty(var_usuario))
            {
                // ✅ CORREGIDO: Database=Almacen (NO Reporteo)
                connectionString = $"Host={var_servidor};Port=5433;Username={var_usuario};Password={var_password};Database=Almacen";
                connectionEmpleadoString = $"Host={var_servidor};Port=5433;Username={var_usuario};Password={var_password};Database=Empleados";

                TestearConexion();
            }
            else
            {
                AbrirFormularioConexion();
            }
        }

        private void TestearConexion()
        {
            DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
            if (dbHelper.TestConnection())
            {
                // Conexión exitosa, mostrar login normalmente
                this.Visible = true;
                this.BringToFront();
            }
            else
            {
                // Si falla la conexión, abrir formulario de configuración
                AbrirFormularioConexion();
            }
        }

        private void AbrirFormularioConexion()
        {
            var frm = new Coneccion_Server();
            frm.Owner = this;
            frm.StartPosition = FormStartPosition.CenterParent;

            // Ocultar el login mientras se configura
            this.Visible = false;

            // Mostrar el formulario de conexión como diálogo modal
            DialogResult result = frm.ShowDialog(this);

            // Después de cerrar el formulario de conexión
            if (result == DialogResult.OK)
            {
                // ✅ Si la conexión fue exitosa, mostrar el login
                this.Visible = true;
                

                // Recargar la configuración
                string var_servidor = Almacen.Properties.Settings.Default.Servidor;
                string var_password = Almacen.Properties.Settings.Default.Contrasena;
                string var_usuario = Almacen.Properties.Settings.Default.Usuario;

                if (!string.IsNullOrEmpty(var_servidor) && !string.IsNullOrEmpty(var_password) && !string.IsNullOrEmpty(var_usuario))
                {
                    connectionString = $"Host={var_servidor};Port=5433;Username={var_usuario};Password={var_password};Database=Almacen";
                    connectionEmpleadoString = $"Host={var_servidor};Port=5433;Username={var_usuario};Password={var_password};Database=Empleados";
                }
            }
            else
            {
                // ✅ Si el usuario canceló, cerrar la aplicación
                Application.Exit();
            }
        }
    }
}
