using MetroFramework.Controls;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Almacen
{
    public partial class AlmacenForm : MetroForm
    {
        private DatabaseHelper dbHelper;
        private string connectionString = string.Empty;
        private string no_empledo;
        private string nom_empledo;
        private int ID_usuario_var;
        private string nivel_var;
        public AlmacenForm(string var_no_empledo, string var_nom_empledo, int ID_usuario, string nivel, string conexionstring_var)
        {
            InitializeComponent();
            no_empledo = var_no_empledo;
            nom_empledo = var_nom_empledo;
            ID_usuario_var = ID_usuario;
            nivel_var = nivel;
            connectionString = conexionstring_var;
            dbHelper = new DatabaseHelper(connectionString);
        }
    }
}
