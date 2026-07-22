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

            try
            {
                // ✅ 1. Crear y mostrar el login como diálogo modal
                using (login loginForm = new login())
                {
                    // ✅ 2. Mostrar login y esperar resultado
                    DialogResult result = loginForm.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        // ✅ 3. Obtener datos del login (usando propiedades públicas)
                        string noEmpleado = loginForm.NoEmpleado;
                        string nomEmpleado = loginForm.NomEmpleado;
                        int idUser = loginForm.IdUser;
                        string nivel = loginForm.Nivel;
                        string connString = loginForm.ConnectionString;
                        string connEmpleadoString = loginForm.ConnectionEmpleadoString;

                        // ✅ 4. Crear y ejecutar el formulario principal
                        Form1 principal = new Form1(
                            noEmpleado,
                            nomEmpleado,
                            idUser,
                            nivel,
                            connString,
                            connEmpleadoString
                        );

                        // ✅ 5. EJECUTAR la aplicación con el formulario principal
                        Application.Run(principal);
                    }
                    // Si DialogResult != OK, el using se encarga de cerrar el login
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