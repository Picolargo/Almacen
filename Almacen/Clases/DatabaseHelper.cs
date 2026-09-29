using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Telerik.WinControls.UI;

namespace Almacen
{
    class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // Método para probar la conexión
        public bool TestConnection()
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error de conexión: " + ex.Message);
                    return false;
                }
            }
        }
        /// <summary>
        /// Ejecuta una consulta que devuelve un escalar (object)
        /// </summary>
        public object ExecuteScalar(string query, NpgsqlParameter[] parameters = null)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        return command.ExecuteScalar();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en ExecuteScalar: " + ex.Message);
                    return null;
                }
            }
        }
        // Método auxiliar para detectar errores de red - SOLO para el login
        private bool IsNetworkError(Exception ex)
        {
            string errorMessage = ex.Message.ToLower();
            return errorMessage.Contains("network") ||
                   errorMessage.Contains("connection") ||
                   errorMessage.Contains("timeout") ||
                   errorMessage.Contains("host") ||
                   errorMessage.Contains("unable to connect") ||
                   errorMessage.Contains("no such host") ||
                   errorMessage.Contains("connection refused");
        }
        // Ejecutar consulta SELECT
        public DataTable ExecuteSelectQuery(string query, NpgsqlParameter[] parameters = null)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Tipo de Eror: " + ex.Message+ ", Favor de verificar su conexión a Internet","Error de Red",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    return null;
                }
            }
        }
        /// <summary>
        /// Ejecuta una consulta SELECT y devuelve un resultado con información de error
        /// </summary>
        public DataTable ExecuteSelectQueryWithUserFriendlyError(string query, out string errorMessage, NpgsqlParameter[] parameters = null)
        {
            errorMessage = null;

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
                catch (PostgresException ex)
                {
                    errorMessage = ObtenerMensajeAmigablePostgresError(ex);
                    return null;
                }
                catch (Exception ex)
                {
                    errorMessage = ObtenerMensajeAmigableError(ex);
                    return null;
                }
            }
        }
        /// <summary>
        /// Ejecuta una consulta que devuelve un escalar y captura errores
        /// </summary>
        public int ExecuteScalarIntWithError(string query, out string errorMessage, NpgsqlParameter[] parameters = null)
        {
            errorMessage = null;

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        object result = command.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : -1;
                    }
                }
                catch (PostgresException ex)
                {
                    errorMessage = ObtenerMensajeAmigablePostgresError(ex);
                    return -1;
                }
                catch (Exception ex)
                {
                    errorMessage = ObtenerMensajeAmigableError(ex);
                    return -1;
                }
            }
        }

        /// <summary>
        /// Convierte errores de PostgreSQL en mensajes entendibles para el usuario
        /// </summary>
        private string ObtenerMensajeAmigablePostgresError(PostgresException ex)
        {
            string mensaje = "";

            switch (ex.SqlState)
            {
                case "23505": // Unique violation
                    if (ex.ConstraintName?.Contains("uq_cajon_op_lote") == true)
                    {
                        mensaje = "❌ No se puede registrar el cajón porque YA EXISTE un cajón con el mismo número de cajón, OP y Lote.\n\n" +
                                  "Verifique los datos e intente nuevamente.";
                    }
                    else
                    {
                        mensaje = $"❌ Error de datos duplicados: {ex.MessageText}\n\n" +
                                  "Ya existe un registro con estos valores. Verifique la información.";
                    }
                    break;

                case "23503": // Foreign key violation
                    if (ex.ConstraintName?.Contains("id_usuario") == true || ex.ConstraintName?.Contains("id_estado") == true)
                    {
                        mensaje = "❌ Error de referencia: El valor seleccionado no existe en los catálogos del sistema.\n\n" +
                                  "Por favor, verifique que el estado, ubicación o usuario sean válidos.";
                    }
                    else
                    {
                        mensaje = $"❌ Error de referencia: {ex.MessageText}\n\n" +
                                  "Uno de los valores seleccionados no existe en el sistema.";
                    }
                    break;

                case "23502": // Not null violation
                    mensaje = "❌ Error: Hay campos obligatorios que no fueron completados.\n\n" +
                              "Por favor, verifique que todos los campos requeridos estén llenos.";
                    break;

                case "22P02": // Invalid text representation
                    mensaje = "❌ Error: El formato de los datos no es válido.\n\n" +
                              "Verifique que los números sean correctos (use punto decimal, no coma).";
                    break;

                default:
                    mensaje = $"❌ Error en la base de datos: {ex.MessageText}\n\n" +
                              $"Código de error: {ex.SqlState}\n\n" +
                              "Contacte al administrador del sistema si el problema persiste.";
                    break;
            }

            return mensaje;
        }

        /// <summary>
        /// Convierte errores generales en mensajes entendibles
        /// </summary>
        private string ObtenerMensajeAmigableError(Exception ex)
        {
            string mensajeError = ex.Message.ToLower();

            if (mensajeError.Contains("connection") || mensajeError.Contains("network") || mensajeError.Contains("timeout"))
            {
                return "⚠️ Error de conexión con la base de datos.\n\n" +
                       "Verifique su conexión a internet y que el servidor esté disponible.\n\n" +
                       $"Detalle técnico: {ex.Message}";
            }
            else if (mensajeError.Contains("unique") || mensajeError.Contains("uq_cajon_op_lote"))
            {
                return "❌ No se puede registrar el cajón porque YA EXISTE un cajón con el mismo número de cajón, OP y Lote.\n\n" +
                       "Cada cajón debe tener una combinación única de número, OP y lote.";
            }
            else if (mensajeError.Contains("foreign key") || mensajeError.Contains("fk_"))
            {
                return "❌ Error de referencia: El valor seleccionado no existe en el sistema.\n\n" +
                       "Verifique que el estado, ubicación o usuario sean correctos.";
            }
            else
            {
                return $"❌ Error inesperado: {ex.Message}\n\n" +
                       "Contacte al administrador del sistema si el problema persiste.";
            }
        }

        // Agrega estos métodos a tu clase DatabaseHelper
        public int ExecuteScalarInt(string query, NpgsqlParameter[] parameters = null)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        object result = command.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en ExecuteScalar: " + ex.Message);
                    return -1;
                }
            }
        }

        // Ejecutar INSERT, UPDATE, DELETE
        public int ExecuteNonQuery(string query, NpgsqlParameter[] parameters = null)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        return command.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en operación: " + ex.Message);
                    return -1;
                }
            }
        }

        // Cargar DataGridView
        public void LoadDataIntoDataGridView(string query, DataGridView dataGridView, NpgsqlParameter[] parameters = null)
        {
            try
            {
                DataTable dataTable = ExecuteSelectQuery(query, parameters);
                if (dataTable != null)
                {
                    dataGridView.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        // Cargar RadGridView
        public void LoadDataIntoDataGridViewTelerik(string query, RadGridView radGridView, NpgsqlParameter[] parameters = null)
        {
            try
            {
                DataTable dataTable = ExecuteSelectQuery(query, parameters);
                if (dataTable != null)
                {
                    radGridView.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }
        // Validación de usuario corregida para PostgreSQL - acepta Usuario o No_Empleado
        public bool ValidateUser(string identificador, string password)
        {
            return ValidateUser(identificador, password, out _);
        }

        // Nueva versión con manejo de error de conexión
        public bool ValidateUser(string identificador, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Consulta que acepta tanto Usuario como No_Empleado
            string query = @"SELECT COUNT(1) FROM public.""Usuarios"" 
           WHERE (""Usuario"" ILIKE @identificador OR ""No_Empleado"" = @identificador) 
           AND ""Password"" = @password";

            NpgsqlParameter[] parameters = new NpgsqlParameter[]
            {
        new NpgsqlParameter("@identificador", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = identificador },
        new NpgsqlParameter("@password", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = password }
            };

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddRange(parameters);

                        object result = command.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) > 0 : false;
                    }
                }
            }
            catch (Exception ex)
            {
                if (IsNetworkError(ex))
                {
                    errorMessage = "CONNECTION_ERROR";
                }
                else
                {
                    errorMessage = ex.Message;
                }
                return false;
            }
        }
        public DataRow GetUserInfo(string identificador)
        {
            return GetUserInfo(identificador, out _);
        }

        // Nueva versión con manejo de error de conexión
        public DataRow GetUserInfo(string identificador, out string errorMessage)
        {
            errorMessage = string.Empty;

            string query = @"SELECT ""ID_User"", ""Usuario"", ""No_Empleado"", ""Nivel"" FROM public.""Usuarios"" 
           WHERE ""Usuario"" ILIKE @identificador OR ""No_Empleado"" = @identificador";

            NpgsqlParameter[] parameters = new NpgsqlParameter[]
            {
        new NpgsqlParameter("@identificador", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = identificador },
            };

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddRange(parameters);

                        using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);

                            if (dataTable.Rows.Count > 0)
                            {
                                return dataTable.Rows[0];
                            }
                            return null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (IsNetworkError(ex))
                {
                    errorMessage = "CONNECTION_ERROR";
                }
                else
                {
                    errorMessage = ex.Message;
                }
                return null;
            }
        }
        // Versión más genérica para cualquier cantidad de columnas
        public void LoadDataIntoMultiColumnComboBox(string query, RadMultiColumnComboBox multiColumnCombo,
            string[] columnNames, string[] columnHeaders, bool[] columnVisibility, NpgsqlParameter[] parameters = null)
        {
            try
            {
                DataTable dataTable = ExecuteSelectQuery(query, parameters);

                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    // Asignar el DataSource
                    multiColumnCombo.DataSource = dataTable;

                    // Configurar el editor (GridView)
                    var gridView = multiColumnCombo.EditorControl as RadGridView;
                    if (gridView != null)
                    {
                        // Limpiar columnas existentes
                        gridView.Columns.Clear();

                        // Agregar columnas según la configuración
                        for (int i = 0; i < columnNames.Length; i++)
                        {
                            if (i >= columnNames.Length) break;

                            GridViewTextBoxColumn column = new GridViewTextBoxColumn(columnNames[i]);
                            column.FieldName = columnNames[i];
                            column.HeaderText = (columnHeaders != null && i < columnHeaders.Length)
                                ? columnHeaders[i]
                                : columnNames[i];
                            column.IsVisible = (columnVisibility != null && i < columnVisibility.Length)
                                ? columnVisibility[i]
                                : true;
                            column.HeaderTextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
                            column.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;

                            gridView.Columns.Add(column);
                        }

                        // Configurar opciones de visualización
                       // gridView.AutoSizeColumnsMode = GridViewAutoSizeColumnsMode.Fill;
                        gridView.EnableFiltering = true;
                        gridView.ShowHeaderCellButtons = true;
                        gridView.ReadOnly = true;
                    }

                    // Configurar propiedades del combobox
                    if (columnNames.Length > 0)
                    {
                        multiColumnCombo.DisplayMember = columnNames[1]; // La segunda columna como display (Lote)
                        multiColumnCombo.ValueMember = columnNames[0]; // La primera columna como valor (ID)
                    }

                    multiColumnCombo.DropDownMaxSize = new Size(400, 300);
                    multiColumnCombo.DropDownSizingMode = Telerik.WinControls.UI.SizingMode.RightBottom;
                    multiColumnCombo.AutoFilter = true;
                    multiColumnCombo.AutoSizeDropDownToBestFit = true;
                }
                else
                {
                    multiColumnCombo.DataSource = null;
                    multiColumnCombo.Text = "No hay datos disponibles";

                    var gridView = multiColumnCombo.EditorControl as RadGridView;
                    gridView?.Columns.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar RadMultiColumnComboBox: {ex.Message}");
            }
        }
        // Método principal que acepta array de parámetros
        public void LoadDataIntoComboBox(string query, ComboBox comboBox, string displayMember, string valueMember, NpgsqlParameter[] parameters = null)
        {
            try
            {
                DataTable dataTable = ExecuteSelectQuery(query, parameters);

                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    comboBox.DataSource = dataTable;
                    comboBox.DisplayMember = displayMember;
                    comboBox.ValueMember = valueMember;
                    comboBox.SelectedIndex = -1;
                }
                else
                {
                    comboBox.DataSource = null;
                    comboBox.Items.Clear();
                    comboBox.Text = "No hay datos disponibles";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ComboBox: {ex.Message}");
            }
        }

        // Método auxiliar para determinar tipos de datos
        private NpgsqlTypes.NpgsqlDbType GetNpgsqlDbType(object value)
        {
            if (value == null) return NpgsqlTypes.NpgsqlDbType.Varchar;

            Type valueType = value.GetType();

            switch (Type.GetTypeCode(valueType))
            {
                case TypeCode.Int32: return NpgsqlTypes.NpgsqlDbType.Integer;
                case TypeCode.String: return NpgsqlTypes.NpgsqlDbType.Varchar;
                case TypeCode.Decimal: return NpgsqlTypes.NpgsqlDbType.Numeric;
                case TypeCode.Double: return NpgsqlTypes.NpgsqlDbType.Double;
                case TypeCode.Single: return NpgsqlTypes.NpgsqlDbType.Real;
                case TypeCode.Boolean: return NpgsqlTypes.NpgsqlDbType.Boolean;
                case TypeCode.Int64: return NpgsqlTypes.NpgsqlDbType.Bigint;
                case TypeCode.DateTime: return NpgsqlTypes.NpgsqlDbType.Date;
                default: return NpgsqlTypes.NpgsqlDbType.Varchar;
            }
        }

        // Método sobrecargado para un solo parámetro
        public void LoadDataIntoComboBox(string query, ComboBox comboBox, string displayMember, string valueMember, string paramName, object paramValue)
        {
            NpgsqlParameter[] parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter(paramName, GetNpgsqlDbType(paramValue)) { Value = paramValue }
            };

            LoadDataIntoComboBox(query, comboBox, displayMember, valueMember, parameters);
        }
        /// <summary>
        /// Ejecuta múltiples comandos SQL dentro de una sola transacción.
        /// Si cualquiera falla, se hace rollback de todos.
        /// </summary>
        /// <param name="commands">Lista de tuplas (query, parámetros)</param>
        /// <param name="errorMessage">Mensaje de error amigable si falla</param>
        /// <returns>True si todos los comandos se ejecutaron correctamente</returns>
        public bool ExecuteInTransaction(
            List<(string query, NpgsqlParameter[] parameters)> commands,
            out string errorMessage)
        {
            errorMessage = null;

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (NpgsqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (var (query, parameters) in commands)
                        {
                            using (NpgsqlCommand command = new NpgsqlCommand(query, connection, transaction))
                            {
                                if (parameters != null)
                                {
                                    command.Parameters.AddRange(parameters);
                                }
                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (PostgresException ex)
                    {
                        transaction.Rollback();
                        errorMessage = ObtenerMensajeAmigablePostgresError(ex);
                        return false;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        errorMessage = ObtenerMensajeAmigableError(ex);
                        return false;
                    }
                }
            }
        }
        /// <summary>
        /// Ejecuta la función public.recalcular_inventario_saldos() en PostgreSQL.
        /// Reconstruye toda la tabla inventario_saldos desde cero, basándose en inventario_cajones.
        /// </summary>
        /// <returns>Mensaje de resultado de la función</returns>
        public string RecalcularInventarioSaldos()
        {
            try
            {
                object resultado = ExecuteScalar("SELECT public.recalcular_inventario_saldos()");
                return resultado?.ToString() ?? "Sin resultado";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al recalcular inventario_saldos: {ex.Message}");
                return $"Error: {ex.Message}";
            }
        }
    }
}