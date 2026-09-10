using System;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace Almacen.Helpers
{
    /// <summary>
    /// Clase para manejar la configuración de correo en una ubicación fija
    /// que NO se borra al reiniciar el servidor.
    /// </summary>
    public static class ConfiguracionEmail
    {
        // ✅ UBICACIÓN FIJA - NO SE BORRA AL REINICIAR
        // C:\ProgramData\Picolargo\Almacen\email.config
        private static readonly string ConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "Picolargo",
            "Almacen",
            "email.config"
        );

        private static XmlDocument _configDoc;

        /// <summary>
        /// Carga la configuración desde el archivo. Si no existe, crea una por defecto.
        /// </summary>
        public static void Cargar()
        {
            try
            {
                // Crear el directorio si no existe
                string directorio = Path.GetDirectoryName(ConfigPath);
                if (!Directory.Exists(directorio))
                {
                    Directory.CreateDirectory(directorio);
                }

                // Si el archivo no existe, crear uno por defecto
                if (!File.Exists(ConfigPath))
                {
                    CrearConfiguracionPorDefecto();
                    return;
                }

                // Cargar el archivo XML
                _configDoc = new XmlDocument();
                _configDoc.Load(ConfigPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar configuración de correo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CrearConfiguracionPorDefecto();
            }
        }

        /// <summary>
        /// Crea una configuración por defecto
        /// </summary>
        private static void CrearConfiguracionPorDefecto()
        {
            _configDoc = new XmlDocument();
            XmlDeclaration declaration = _configDoc.CreateXmlDeclaration("1.0", "utf-8", null);
            _configDoc.AppendChild(declaration);

            XmlElement root = _configDoc.CreateElement("Configuracion");
            _configDoc.AppendChild(root);

            // Crear nodos con valores por defecto
            CrearNodo("ServerSMTP", "smtp.gmail.com");
            CrearNodo("RemitenteEmail", "");
            CrearNodo("PasswordEmail", "");
            CrearNodo("PuertoSMTP", "587");
            CrearNodo("SSLCheck", "True");
            CrearNodo("DestinatariosEmail", "");

            _configDoc.Save(ConfigPath);
        }

        /// <summary>
        /// Crea un nodo en el XML
        /// </summary>
        private static void CrearNodo(string nombre, string valor)
        {
            XmlElement nodo = _configDoc.CreateElement(nombre);
            nodo.InnerText = valor;
            _configDoc.DocumentElement.AppendChild(nodo);
        }

        /// <summary>
        /// Lee un valor del archivo de configuración
        /// </summary>
        private static string Leer(string clave, string valorPorDefecto = "")
        {
            try
            {
                XmlNode nodo = _configDoc.SelectSingleNode($"//Configuracion/{clave}");
                if (nodo != null && !string.IsNullOrEmpty(nodo.InnerText))
                {
                    return nodo.InnerText;
                }
                return valorPorDefecto;
            }
            catch
            {
                return valorPorDefecto;
            }
        }

        /// <summary>
        /// Guarda un valor en el archivo de configuración
        /// </summary>
        private static void Guardar(string clave, string valor)
        {
            try
            {
                XmlNode nodo = _configDoc.SelectSingleNode($"//Configuracion/{clave}");
                if (nodo == null)
                {
                    CrearNodo(clave, valor);
                }
                else
                {
                    nodo.InnerText = valor;
                }
                _configDoc.Save(ConfigPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar configuración: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // PROPIEDADES
        // ================================================================

        public static string ServerSMTP
        {
            get { return Leer("ServerSMTP", "smtp.gmail.com"); }
            set { Guardar("ServerSMTP", value); }
        }

        public static string RemitenteEmail
        {
            get { return Leer("RemitenteEmail", ""); }
            set { Guardar("RemitenteEmail", value); }
        }

        public static string PasswordEmail
        {
            get { return Leer("PasswordEmail", ""); }
            set { Guardar("PasswordEmail", value); }
        }

        public static int PuertoSMTP
        {
            get
            {
                string valor = Leer("PuertoSMTP", "587");
                return int.TryParse(valor, out int puerto) ? puerto : 587;
            }
            set { Guardar("PuertoSMTP", value.ToString()); }
        }

        public static bool SSLCheck
        {
            get
            {
                string valor = Leer("SSLCheck", "True");
                return bool.TryParse(valor, out bool ssl) ? ssl : true;
            }
            set { Guardar("SSLCheck", value.ToString()); }
        }

        public static string DestinatariosEmail
        {
            get { return Leer("DestinatariosEmail", ""); }
            set { Guardar("DestinatariosEmail", value); }
        }
    }
}