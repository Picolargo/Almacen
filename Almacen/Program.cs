using Almacen.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Almacen
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // ✅ CARGAR CONFIGURACIÓN DE CORREO AL INICIAR
            ConfiguracionEmail.Cargar();

            try
            {
                // ✅ LEER CONFIGURACIÓN PARA DETECTAR SI ES EL SERVIDOR
                string var_servidor = Properties.Settings.Default.Servidor;
                string var_password = Properties.Settings.Default.Contrasena;
                string var_usuario = Properties.Settings.Default.Usuario;
                string nombreEquipo = Environment.MachineName;

                // ✅ CASO 1: ES EL SERVIDOR Y HAY CONFIGURACIÓN
                if (!string.IsNullOrEmpty(var_servidor) &&
                    !string.IsNullOrEmpty(var_password) &&
                    !string.IsNullOrEmpty(var_usuario) &&
                    nombreEquipo.ToUpper() == var_servidor.ToUpper())
                //if (!string.IsNullOrEmpty(var_servidor) &&
                //    !string.IsNullOrEmpty(var_password) &&
                //    !string.IsNullOrEmpty(var_usuario) &&
                //    "LOCALHOST" == var_servidor.ToUpper())
                {
                    // ✅ INICIAR SOLO EL SERVICIO AUTOMÁTICO (SIN LOGIN, SIN FORM1)
                    string connectionString = $"Host={var_servidor};Port=5433;Username={var_usuario};Password={var_password};Database=Almacen";

                    // ✅ El servicio se ejecuta como formulario principal
                    // La aplicación NO se cierra porque el servicio tiene un NotifyIcon y Timer
                    Application.Run(new ServicioInventarioAutomatico(connectionString));
                }
                else
                {
                    // ✅ CASO 2: CLIENTE O SIN CONFIGURACIÓN → FLUJO NORMAL
                    using (login loginForm = new login())
                    {
                        DialogResult result = loginForm.ShowDialog();

                        if (result == DialogResult.OK)
                        {
                            // ✅ Obtener datos del login
                            string noEmpleado = loginForm.NoEmpleado;
                            string nomEmpleado = loginForm.NomEmpleado;
                            int idUser = loginForm.IdUser;
                            string nivel = loginForm.Nivel;
                            string connString = loginForm.ConnectionString;
                            string connEmpleadoString = loginForm.ConnectionEmpleadoString;


                            if (nivel == "NivelReportes")
                            {
                                Application.Run(new ReportesNivelForm(nomEmpleado, idUser, connString));
                            }
                            else
                            {
                                // ✅ Crear y ejecutar el formulario principal
                                Form1 principal = new Form1(
                                    noEmpleado,
                                    nomEmpleado,
                                    idUser,
                                    nivel,
                                    connString,
                                    connEmpleadoString
                                );

                                Application.Run(principal);
                            }
                            
                        }
                        // Si DialogResult != OK, el using se encarga de cerrar el login
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar la aplicación: {ex.Message}",
                    "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}