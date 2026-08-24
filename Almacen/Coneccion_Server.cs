using MetroFramework.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using Image = System.Drawing.Image;

namespace Almacen
{
    public partial class Coneccion_Server : MetroForm
    {
        private Image image1;
        private Image image2;
        private Image image3;
        string connectionString = string.Empty;
        private string connectionEmpleadoString = string.Empty;
        private bool showingImage3 = false;
        private float transitionProgress = 0f;
        private const float TransitionSpeed = 0.1f;
        private bool mostrarPassword = false;
        private bool isHovering = false;
        private Timer animationTimer;
       // private bool bandera_coneccion = false;
        public Coneccion_Server()
        {
            InitializeComponent();
            InitializeAnimation();// Inicializa el temporizador de animación
            // Asegúrate de cargar tus imágenes desde los recursos
            image1 = Properties.Resources._5172968_disable_eye_hidden_hide_internet_icon;
            image2 = Properties.Resources._5173015_eye_focus_internet_scan_security_icon;
            image3 = Properties.Resources._5172950_business_eye_focus_internet_security_icon;
            //configurar formulario
            this.StartPosition = FormStartPosition.CenterParent;
            //this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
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

        private void txt_contrasena_ButtonClick(object sender, EventArgs e)
        {
        }

        private void Coneccion_Server_Load(object sender, EventArgs e)
        {
            // Cargar configuración guardada si existe
            string var_servidor = Almacen.Properties.Settings.Default.Servidor;
            string var_usuario = Almacen.Properties.Settings.Default.Usuario;
            string var_password = Almacen.Properties.Settings.Default.Contrasena;

            if (!string.IsNullOrEmpty(var_servidor))
                txt_server.Text = var_servidor;
            if (!string.IsNullOrEmpty(var_usuario))
                txt_user.Text = var_usuario;
            if (!string.IsNullOrEmpty(var_password))
                txt_contrasena.Text = var_password;
            this.BringToFront();
            // Enfocar el primer campo
            txt_server.Focus();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            // Alternar entre image1 e image3 con cada clic
            showingImage3 = !showingImage3;

            // Reiniciar la animación
            transitionProgress = 0f;

            // Forzar una actualización inmediata
            if (showingImage3 || !(mostrarPassword))
            {
                pictureBox4.Image = image3;
                // Mostrar contraseña
                txt_contrasena.PasswordChar = '\0'; // Esto quita el carácter de ocultamiento
                mostrarPassword = true;
            }
            else
            {
                pictureBox4.Image = image1;
                // Ocultar contraseña
                txt_contrasena.PasswordChar = '*';
                mostrarPassword = false;
            }
        }

        private void pictureBox4_MouseEnter(object sender, EventArgs e)
        {
            isHovering = true;
        }

        private void pictureBox4_MouseLeave(object sender, EventArgs e)
        {
            isHovering = false;
        }

        private void txt_contrasena_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_save_Click(btn_save, EventArgs.Empty);
                e.SuppressKeyPress = true; // evita el beep
            }
        }
        //private void coneccion()
        //{
        //    DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
        //    // Instancia de la clase DatabaseHelper
        //    dbHelper = new DatabaseHelper(connectionString);

        //    // Llamar al método de prueba de conexión
        //    if (dbHelper.TestConnection())
        //    {
        //        bandera_coneccion = true;
        //        MetroFramework.MetroMessageBox.Show(this, "Conexión exitosa con la base de datos.", "Prueba de conexión", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    }
        //    else
        //    {
        //        bandera_coneccion = false;
        //        MetroFramework.MetroMessageBox.Show(this, "No se pudo establecer la conexión con la base de datos. Verifique los datos ingresados o su conexión de red.", "Prueba de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        private void btn_save_Click(object sender, EventArgs e)
        {
            // Validar campos
            if (string.IsNullOrEmpty(txt_server.Text) ||
                string.IsNullOrEmpty(txt_user.Text) ||
                string.IsNullOrEmpty(txt_contrasena.Text))
            {
                MetroFramework.MetroMessageBox.Show(this,
                    "Todos los campos son obligatorios.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Guardar configuración
            Almacen.Properties.Settings.Default.Servidor = txt_server.Text;
            Almacen.Properties.Settings.Default.Usuario = txt_user.Text;
            Almacen.Properties.Settings.Default.Contrasena = txt_contrasena.Text;
            Almacen.Properties.Settings.Default.Save();

            // Construir cadena de conexión
            string var_servidor = Almacen.Properties.Settings.Default.Servidor;
            string var_password = Almacen.Properties.Settings.Default.Contrasena;
            string var_usuario = Almacen.Properties.Settings.Default.Usuario;

            connectionString = $"Host={var_servidor};Port=5433;Username={var_usuario};Password={var_password};Database=Reporteo";
            connectionEmpleadoString = $"Host={var_servidor};Port=5433;Username={var_usuario};Password={var_password};Database=Empleados";

            // Probar conexión
            ProbarConexion();
        }

        private void ProbarConexion()
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);

                if (dbHelper.TestConnection())
                {
                    //bandera_coneccion = true;

                    MetroFramework.MetroMessageBox.Show(this,
                        "✅ Conexión exitosa con la base de datos.",
                        "Prueba de conexión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // ✅ Cerrar el formulario con resultado OK
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    //bandera_coneccion = false;

                    MetroFramework.MetroMessageBox.Show(this,
                        "❌ No se pudo establecer la conexión con la base de datos.\n\n" +
                        "Verifique los datos ingresados o su conexión de red.",
                        "Prueba de conexión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    // No cerrar el formulario, permitir que el usuario corrija
                    txt_server.Focus();
                    txt_server.SelectAll();
                }
            }
            catch (Exception ex)
            {
                //bandera_coneccion = false;
                MetroFramework.MetroMessageBox.Show(this,
                    $"⚠️ Error al conectar: {ex.Message}",
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            // ✅ Cerrar con resultado Cancel
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
