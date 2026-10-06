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

        // ✅ Timeout por defecto de cada comando (en segundos)
        private const int DEFAULT_COMMAND_TIMEOUT_SECONDS = 30;

        // ✅ Cantidad máxima de reintentos automáticos ante errores de red
        private const int MAX_REINTENTOS = 2;

        // ✅ Delay base entre reintentos (ms)
        private const int DELAY_REINTENTO_MS = 1500;

        public DatabaseHelper(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // ================================================================
        // ===== DETECCIÓN DE SERVIDOR CAÍDO Y LIMPIEZA DE POOL =====
        // ================================================================

        /// <summary>
        /// Determina si una excepción corresponde a problemas de red o servidor caído.
        /// Se usa para diferenciar un error lógico (datos inválidos) de un error de infraestructura.
        /// </summary>
        private bool EsErrorDeServidorCaido(Exception ex)
        {
            if (ex == null) return false;

            // ✅ Caso más común: NpgsqlException con SocketException interna
            if (ex is NpgsqlException npgsqlEx)
            {
                if (npgsqlEx.InnerException is System.Net.Sockets.SocketException)
                    return true;

                string msg = ex.Message.ToLower();
                return msg.Contains("connection refused") ||
                       msg.Contains("connection reset") ||
                       msg.Contains("server closed the connection") ||
                       msg.Contains("timeout") ||
                       msg.Contains("no such host") ||
                       msg.Contains("could not connect") ||
                       msg.Contains("terminating connection") ||
                       msg.Contains("admin_shutdown") ||
                       msg.Contains("crash_shutdown") ||
                       msg.Contains("cannot_connect_now") ||
                       msg.Contains("57p01") ||
                       msg.Contains("57p02") ||
                       msg.Contains("57p03");
            }

            // ✅ Otros casos: SocketException directa (por ejemplo, al abrir conexión)
            if (ex is System.Net.Sockets.SocketException)
                return true;

            // ✅ Timeout de operación de red
            if (ex is TimeoutException)
                return true;

            string mensaje = ex.Message.ToLower();
            return mensaje.Contains("connection refused") ||
                   mensaje.Contains("no such host") ||
                   mensaje.Contains("network is unreachable") ||
                   mensaje.Contains("unable to connect") ||
                   mensaje.Contains("server closed the connection") ||
                   mensaje.Contains("terminating connection");
        }

        /// <summary>
        /// Limpia el pool de conexiones de Npgsql. Útil después de un apagón del servidor,
        /// porque las conexiones en el pool quedan "muertas" y Npgsql las descarta progresivamente.
        /// Llamándolo forzamos la limpieza inmediata.
        /// </summary>
        public void LimpiarPoolConexiones()
        {
            try
            {
                NpgsqlConnection.ClearAllPools();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al limpiar pool: {ex.Message}");
            }
        }

        /// <summary>
        /// Mensaje estándar para mostrar al usuario cuando el servidor no está disponible.
        /// </summary>
        private string MensajeServidorCaido()
        {
            return "⚠️ El servidor de base de datos no está disponible.\n\n" +
                   "Es posible que el servidor se haya apagado o reiniciado.\n\n" +
                   "Espere unos segundos e intente nuevamente.\n" +
                   "Si el problema persiste, contacte al administrador.";
        }

        /// <summary>
        /// Ejecuta una operación (función) con reintentos automáticos ante errores de red.
        /// Si la operación lanza un error lógico (datos, constraint, etc.), NO reintenta,
        /// simplemente propaga la excepción.
        /// </summary>
        /// <typeparam name="T">Tipo de retorno de la operación</typeparam>
        /// <param name="operacion">Función a ejecutar</param>
        /// <returns>Resultado de la operación</returns>
        private T EjecutarConReintentos<T>(Func<T> operacion)
        {
            Exception ultimoError = null;

            for (int intento = 1; intento <= MAX_REINTENTOS; intento++)
            {
                try
                {
                    return operacion();
                }
                catch (Exception ex) when (EsErrorDeServidorCaido(ex))
                {
                    ultimoError = ex;
                    System.Diagnostics.Debug.WriteLine($"⚠️ Intento {intento}/{MAX_REINTENTOS} falló por red: {ex.Message}");

                    // Limpiar el pool para descartar conexiones muertas
                    LimpiarPoolConexiones();

                    if (intento < MAX_REINTENTOS)
                    {
                        // Backoff lineal: 1.5s, 3s, etc.
                        System.Threading.Thread.Sleep(DELAY_REINTENTO_MS * intento);
                    }
                }
            }

            // Si llegamos aquí, se agotaron los reintentos
            throw new Exception(
                $"❌ No se pudo conectar al servidor después de {MAX_REINTENTOS} intentos.\n\n" +
                $"Detalle: {ultimoError?.Message}", ultimoError);
        }

        // ================================================================
        // ===== MÉTODOS CRUD PRINCIPALES =====
        // ================================================================

        // Método para probar la conexión
        public bool TestConnection()
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Ejecuta una consulta que devuelve un escalar (object).
        /// Maneja errores de red con reintentos automáticos y limpia el pool si es necesario.
        /// </summary>
        public object ExecuteScalar(string query, NpgsqlParameter[] parameters = null)
        {
            try
            {
                return EjecutarConReintentos(() =>
                {
                    using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                    {
                        connection.Open();
                        using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                        {
                            command.CommandTimeout = DEFAULT_COMMAND_TIMEOUT_SECONDS;
                            if (parameters != null)
                                command.Parameters.AddRange(parameters);
                            return command.ExecuteScalar();
                        }
                    }
                });
            }
            catch (Exception ex) when (EsErrorDeServidorCaido(ex))
            {
                MessageBox.Show(MensajeServidorCaido(), "Servidor no disponible",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en ExecuteScalar: " + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Ejecuta un SELECT y devuelve un DataTable.
        /// Maneja errores de red con reintentos automáticos.
        /// </summary>
        public DataTable ExecuteSelectQuery(string query, NpgsqlParameter[] parameters = null)
        {
            try
            {
                return EjecutarConReintentos(() =>
                {
                    using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                    {
                        connection.Open();
                        using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                        {
                            command.CommandTimeout = DEFAULT_COMMAND_TIMEOUT_SECONDS;
                            if (parameters != null)
                                command.Parameters.AddRange(parameters);

                            using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                            {
                                DataTable dataTable = new DataTable();
                                adapter.Fill(dataTable);
                                return dataTable;
                            }
                        }
                    }
                });
            }
            catch (Exception ex) when (EsErrorDeServidorCaido(ex))
            {
                MessageBox.Show(MensajeServidorCaido(), "Servidor no disponible",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tipo de Error: " + ex.Message + ", Favor de verificar su conexión a Internet",
                    "Error de Red", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// Ejecuta un INSERT, UPDATE o DELETE.
        /// Maneja errores de red con reintentos automáticos.
        /// ⚠️ ADVERTENCIA: Los reintentos automáticos SOLO son seguros si la operación
        /// es idempotente (por ejemplo, un UPDATE con WHERE específico, o un INSERT con ON CONFLICT).
        /// Si la operación NO es idempotente (por ejemplo, un INSERT ciego), el reintento podría
        /// duplicar datos. En esos casos usa ExecuteNonQuerySeguroSinReintentos.
        /// </summary>
        public int ExecuteNonQuery(string query, NpgsqlParameter[] parameters = null)
        {
            try
            {
                return EjecutarConReintentos(() =>
                {
                    using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                    {
                        connection.Open();
                        using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                        {
                            command.CommandTimeout = DEFAULT_COMMAND_TIMEOUT_SECONDS;
                            if (parameters != null)
                                command.Parameters.AddRange(parameters);
                            return command.ExecuteNonQuery();
                        }
                    }
                });
            }
            catch (Exception ex) when (EsErrorDeServidorCaido(ex))
            {
                MessageBox.Show(MensajeServidorCaido(), "Servidor no disponible",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en operación: " + ex.Message);
                return -1;
            }
        }

        /// <summary>
        /// Igual que ExecuteNonQuery pero SIN reintentos automáticos.
        /// Úsalo para INSERTs no idempotentes donde un reintento podría duplicar datos.
        /// </summary>
        public int ExecuteNonQuerySinReintentos(string query, NpgsqlParameter[] parameters = null)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.CommandTimeout = DEFAULT_COMMAND_TIMEOUT_SECONDS;
                        if (parameters != null)
                            command.Parameters.AddRange(parameters);
                        return command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) when (EsErrorDeServidorCaido(ex))
            {
                LimpiarPoolConexiones();
                MessageBox.Show(MensajeServidorCaido(), "Servidor no disponible",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en operación: " + ex.Message);
                return -1;
            }
        }

        /// <summary>
        /// Ejecuta un SELECT y devuelve un resultado con información de error.
        /// Usa el manejo de errores amigable.
        /// </summary>
        public DataTable ExecuteSelectQueryWithUserFriendlyError(string query, out string errorMessage, NpgsqlParameter[] parameters = null)
        {
            errorMessage = null;

            try
            {
                return EjecutarConReintentos(() =>
                {
                    using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                    {
                        connection.Open();
                        using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                        {
                            command.CommandTimeout = DEFAULT_COMMAND_TIMEOUT_SECONDS;
                            if (parameters != null)
                                command.Parameters.AddRange(parameters);

                            using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                            {
                                DataTable dataTable = new DataTable();
                                adapter.Fill(dataTable);
                                return dataTable;
                            }
                        }
                    }
                });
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

        /// <summary>
        /// Ejecuta un escalar con manejo amigable de errores.
        /// </summary>
        public int ExecuteScalarIntWithError(string query, out string errorMessage, NpgsqlParameter[] parameters = null)
        {
            errorMessage = null;

            try
            {
                return EjecutarConReintentos(() =>
                {
                    using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                    {
                        connection.Open();
                        using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                        {
                            command.CommandTimeout = DEFAULT_COMMAND_TIMEOUT_SECONDS;
                            if (parameters != null)
                                command.Parameters.AddRange(parameters);

                            object result = command.ExecuteScalar();
                            return result != null ? Convert.ToInt32(result) : -1;
                        }
                    }
                });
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

        /// <summary>
        /// Ejecuta un escalar entero.
        /// </summary>
        public int ExecuteScalarInt(string query, NpgsqlParameter[] parameters = null)
        {
            try
            {
                return EjecutarConReintentos(() =>
                {
                    using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                    {
                        connection.Open();
                        using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                        {
                            command.CommandTimeout = DEFAULT_COMMAND_TIMEOUT_SECONDS;
                            if (parameters != null)
                                command.Parameters.AddRange(parameters);

                            object result = command.ExecuteScalar();
                            return result != null ? Convert.ToInt32(result) : -1;
                        }
                    }
                });
            }
            catch (Exception ex) when (EsErrorDeServidorCaido(ex))
            {
                MessageBox.Show(MensajeServidorCaido(), "Servidor no disponible",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en ExecuteScalar: " + ex.Message);
                return -1;
            }
        }

        // ================================================================
        // ===== TRANSACCIONES ROBUSTAS =====
        // ================================================================

        /// <summary>
        /// Ejecuta múltiples comandos SQL dentro de una sola transacción.
        /// Si cualquiera falla, se hace rollback de todos.
        /// Maneja errores de servidor caído.
        /// </summary>
        /// <param name="commands">Lista de tuplas (query, parámetros)</param>
        /// <param name="errorMessage">Mensaje de error amigable si falla</param>
        /// <returns>True si todos los comandos se ejecutaron correctamente</returns>
        public bool ExecuteInTransaction(
            List<(string query, NpgsqlParameter[] parameters)> commands,
            out string errorMessage)
        {
            errorMessage = null;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    // ✅ Asegurar nivel de aislamiento estándar de PostgreSQL
                    using (NpgsqlTransaction transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                            foreach (var (query, parameters) in commands)
                            {
                                using (NpgsqlCommand command = new NpgsqlCommand(query, connection, transaction))
                                {
                                    command.CommandTimeout = DEFAULT_COMMAND_TIMEOUT_SECONDS;
                                    if (parameters != null)
                                        command.Parameters.AddRange(parameters);
                                    command.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch (PostgresException ex)
                        {
                            try { transaction.Rollback(); } catch { }
                            errorMessage = ObtenerMensajeAmigablePostgresError(ex);
                            return false;
                        }
                        catch (Exception ex)
                        {
                            try { transaction.Rollback(); } catch { }
                            errorMessage = ObtenerMensajeAmigableError(ex);
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex) when (EsErrorDeServidorCaido(ex))
            {
                // ✅ Error de red ANTES o DURANTE la transacción
                LimpiarPoolConexiones();
                errorMessage = MensajeServidorCaido();
                return false;
            }
        }

        // ================================================================
        // ===== MENSAJES AMIGABLES =====
        // ================================================================

        /// <summary>
        /// Convierte errores de PostgreSQL en mensajes entendibles para el usuario.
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

                //case "23502": // Not null violation
                //    mensaje = "❌ Error: Hay campos obligatorios que no fueron completados.\n\n" +
                //              "Por favor, verifique que todos los campos requeridos estén llenos.";
                //    break;

                case "22P02": // Invalid text representation
                    mensaje = "❌ Error: El formato de los datos no es válido.\n\n" +
                              "Verifique que los números sean correctos (use punto decimal, no coma).";
                    break;

                case "22001": // Value too long
                    mensaje = "❌ Error: Uno de los valores es demasiado largo para el campo.\n\n" +
                              "Verifique que no esté ingresando texto más largo de lo permitido.";
                    break;

                case "57014": // Query canceled (statement_timeout)
                    mensaje = "⏱️ La operación tardó demasiado y fue cancelada por el servidor.\n\n" +
                              "Intente nuevamente o divida la operación en partes más pequeñas.";
                    break;

                case "57P01": // admin_shutdown
                case "57P02": // crash_shutdown
                case "57P03": // cannot_connect_now
                    mensaje = MensajeServidorCaido();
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
        /// Convierte errores generales en mensajes entendibles.
        /// </summary>
        private string ObtenerMensajeAmigableError(Exception ex)
        {
            // ✅ Primero verificar si es un error de servidor caído
            if (EsErrorDeServidorCaido(ex))
                return MensajeServidorCaido();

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

        // ================================================================
        // ===== CARGA DE DATOS EN CONTROLES =====
        // ================================================================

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

        // Cargar RadMultiColumnComboBox
        public void LoadDataIntoMultiColumnComboBox(string query, RadMultiColumnComboBox multiColumnCombo,
            string[] columnNames, string[] columnHeaders, bool[] columnVisibility, NpgsqlParameter[] parameters = null)
        {
            try
            {
                DataTable dataTable = ExecuteSelectQuery(query, parameters);

                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    multiColumnCombo.DataSource = dataTable;

                    var gridView = multiColumnCombo.EditorControl as RadGridView;
                    if (gridView != null)
                    {
                        gridView.Columns.Clear();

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
                            column.HeaderTextAlignment = ContentAlignment.MiddleCenter;
                            column.TextAlignment = ContentAlignment.MiddleLeft;

                            gridView.Columns.Add(column);
                        }

                        gridView.EnableFiltering = true;
                        gridView.ShowHeaderCellButtons = true;
                        gridView.ReadOnly = true;
                    }

                    if (columnNames.Length > 0)
                    {
                        multiColumnCombo.DisplayMember = columnNames[1];
                        multiColumnCombo.ValueMember = columnNames[0];
                    }

                    multiColumnCombo.DropDownMaxSize = new Size(400, 300);
                    multiColumnCombo.DropDownSizingMode = SizingMode.RightBottom;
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

        // Cargar ComboBox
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

        // Sobrecarga para un solo parámetro
        public void LoadDataIntoComboBox(string query, ComboBox comboBox, string displayMember, string valueMember, string paramName, object paramValue)
        {
            NpgsqlParameter[] parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter(paramName, GetNpgsqlDbType(paramValue)) { Value = paramValue }
            };

            LoadDataIntoComboBox(query, comboBox, displayMember, valueMember, parameters);
        }

        // ================================================================
        // ===== HELPERS =====
        // ================================================================

        /// <summary>
        /// Determina el tipo de dato Npgsql según el tipo de objeto .NET.
        /// </summary>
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

        /// <summary>
        /// Detecta errores de red (mantenido por compatibilidad con el login).
        /// </summary>
        private bool IsNetworkError(Exception ex)
        {
            return EsErrorDeServidorCaido(ex) ||
                   ex.Message.ToLower().Contains("network") ||
                   ex.Message.ToLower().Contains("connection") ||
                   ex.Message.ToLower().Contains("timeout") ||
                   ex.Message.ToLower().Contains("host") ||
                   ex.Message.ToLower().Contains("unable to connect") ||
                   ex.Message.ToLower().Contains("no such host") ||
                   ex.Message.ToLower().Contains("connection refused");
        }

        // ================================================================
        // ===== AUTENTICACIÓN =====
        // ================================================================

        public bool ValidateUser(string identificador, string password)
        {
            return ValidateUser(identificador, password, out _);
        }

        public bool ValidateUser(string identificador, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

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
                        command.CommandTimeout = DEFAULT_COMMAND_TIMEOUT_SECONDS;
                        command.Parameters.AddRange(parameters);

                        object result = command.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) > 0 : false;
                    }
                }
            }
            catch (Exception ex)
            {
                if (IsNetworkError(ex))
                    errorMessage = "CONNECTION_ERROR";
                else
                    errorMessage = ex.Message;
                return false;
            }
        }

        public DataRow GetUserInfo(string identificador)
        {
            return GetUserInfo(identificador, out _);
        }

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
                        command.CommandTimeout = DEFAULT_COMMAND_TIMEOUT_SECONDS;
                        command.Parameters.AddRange(parameters);

                        using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);

                            if (dataTable.Rows.Count > 0)
                                return dataTable.Rows[0];

                            return null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (IsNetworkError(ex))
                    errorMessage = "CONNECTION_ERROR";
                else
                    errorMessage = ex.Message;
                return null;
            }
        }

        // ================================================================
        // ===== FUNCIONES DE NEGOCIO =====
        // ================================================================

        /// <summary>
        /// Ejecuta la función public.recalcular_inventario_saldos() en PostgreSQL.
        /// Reconstruye toda la tabla inventario_saldos desde cero, basándose en inventario_cajones.
        /// </summary>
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
        public string GetConnectionString()
        {
            return connectionString;
        }
    }
}