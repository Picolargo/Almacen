using MetroFramework;
using MetroFramework.Controls;
using MetroFramework.Forms;
using Npgsql;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Almacen
{
    public partial class CajonesVaciosPicolargoForm : MetroForm
    {
        // ================================================================
        // VARIABLES PRIVADAS
        // ================================================================
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private DataTable dtCajonesPicolargo;
        private DataTable dtCajonesAjenos;
        // Grid con la selección actual (gridCajonesVacios = PICOLARGO, gridCajonesAjenos = AJENOS)
        private MetroGrid gridActual;
        // Tabla del registro en edición: true = inventario_cajones_vacios_picolargo
        private bool editandoEsPicolargo = true;
        private bool isEditMode = false;
        private int idEditando = 0;
        private ToolTip toolTip = new ToolTip();
        private string connectionStringEmpleados;

        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public CajonesVaciosPicolargoForm(int idUsuario, string nombreUsuario, string connString, string connStringEmpl)
        {
            InitializeComponent();

            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.connectionStringEmpleados = connStringEmpl;
            this.dbHelper = new DatabaseHelper(connectionString);

            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.Resizable = false;

            ConfigurarEstilos();
            CargarDatos();
            LimpiarCampos();
            ConfigurarToolTips();
        }

        // ================================================================
        // CONFIGURACIÓN
        // ================================================================

        private void ConfigurarEstilos()
        {
            gridCajonesVacios.AutoGenerateColumns = false;
            gridCajonesVacios.AllowUserToAddRows = false;
            gridCajonesVacios.AllowUserToDeleteRows = false;
            gridCajonesVacios.ReadOnly = true;
            gridCajonesVacios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCajonesVacios.MultiSelect = false;
            gridCajonesVacios.RowHeadersVisible = false;
            gridCajonesVacios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            gridCajonesAjenos.AutoGenerateColumns = false;
            gridCajonesAjenos.AllowUserToAddRows = false;
            gridCajonesAjenos.AllowUserToDeleteRows = false;
            gridCajonesAjenos.ReadOnly = true;
            gridCajonesAjenos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCajonesAjenos.MultiSelect = false;
            gridCajonesAjenos.RowHeadersVisible = false;
            gridCajonesAjenos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            gridActual = gridCajonesVacios;
            nudCantidad.Value = 0;
        }

        private void ConfigurarToolTips()
        {
            toolTip.SetToolTip(btnNuevo, "Crear un nuevo registro de cajones vacíos");
            toolTip.SetToolTip(btnGuardar, "Guardar los cambios");
            toolTip.SetToolTip(btnEditar, "Editar el registro seleccionado");
            toolTip.SetToolTip(btnEliminar, "Eliminar el registro seleccionado");
            toolTip.SetToolTip(btnCancelar, "Cancelar la edición");
            toolTip.SetToolTip(btnExportarExcel, "Exportar a Excel");
            toolTip.SetToolTip(btn_movimientos, "Ver historial de movimientos de cajones vacíos");
            toolTip.SetToolTip(nudCantidad, "Cantidad de cajones vacíos disponibles");
        }

        // ================================================================
        // CARGA DE DATOS (VERSIÓN CORREGIDA - SIN TO_CHAR)
        // ================================================================

        private void CargarDatos()
        {
            try
            {
                // 🔹 Extraer el host de la cadena de conexión
                string host = "localhost"; // Valor por defecto
                string port = "5433";
                string dbname = "Empleados";
                string user = "postgres";
                string password = "Picolargo789";

                // Si tienes una cadena de conexión válida, extrae los valores
                if (!string.IsNullOrEmpty(connectionString))
                {
                    // Método para extraer valores de la cadena de conexión
                    var dict = ParseConnectionString(connectionStringEmpleados);
                    if (dict.ContainsKey("Host")) host = dict["Host"];
                    if (dict.ContainsKey("Port")) port = dict["Port"];
                    if (dict.ContainsKey("Database")) dbname = "Empleados"; // Siempre usar Empleados
                    if (dict.ContainsKey("Username")) user = dict["Username"];
                    if (dict.ContainsKey("Password")) password = dict["Password"];
                }

                // 🔹 Construir la cadena de conexión para dblink
                string dblinkConnString = $"host={host} port={port} dbname=Empleados user={user} password={password}";

                // ✅ QUERY CON DB_LINK DINÁMICO
                // ⭐ total_cajones (fórmula aprobada = Cantidad + salidas netas en otras tablas):
                //      suma de cantidad de TODAS las filas del mismo logo en
                //      inventario_cajones_vacios_picolargo (puede haber logos duplicados)
                //    + prestamos_cajones_picolargo (préstamos de vacíos de
                //      MateriaPrimaEntradaForm: salieron del saldo pero siguen siendo nuestros)
                //    + neto de inventario_cajones tipo_carga='VACIOS'
                //      (salidas − entradas de InventarioCajonesForm; las entradas ya
                //       sumaron a Cantidad, por eso se restan aqui para no doble-contear)
                //    Aplica a todos los logos (PICOLARGO y ajenos). El match por logo
                //    es UPPER(TRIM(...)) porque en las otras tablas el mismo logo
                //    puede venir con distinta capitalizacion/espacios.
                //    ⚠️ Logos AJENOS (sin "PICOLARGO"): el cajón es del productor;
                //    si entró VACÍO es porque ya está en la empresa (inventario
                //    positivo que le debemos) y se resta con cada salida hasta
                //    llegar a 0. Ahí el total en empresa ES la Cantidad actual,
                //    no se le suma lo salido (eso ya se entregó a su dueño).
                string query = $@"
            WITH usuarios AS (
                SELECT * 
                FROM dblink('{dblinkConnString}',
                           'SELECT ""ID_User"", ""Usuario"" FROM public.""Usuarios""')
                AS t(id_user integer, usuario text)
            ),
            stock_union AS (
                SELECT id_cajon_vacio, logo, cantidad, fecha_actualizacion,
                       actualizado_por, observaciones, activo, created_at, created_by,
                       'PICOLARGO' AS tabla
                FROM inventario_cajones_vacios_picolargo
                UNION ALL
                SELECT id_cajon_vacio, logo, cantidad, fecha_actualizacion,
                       actualizado_por, observaciones, activo, created_at, created_by,
                       'AJENOS' AS tabla
                FROM inventario_cajones_vacios_ajenos
            ),
            cantidad_por_logo AS (
                SELECT UPPER(TRIM(logo)) AS logo_key,
                       COALESCE(SUM(cantidad), 0) AS cantidad_logo
                FROM stock_union
                GROUP BY UPPER(TRIM(logo))
            ),
            prestamos_por_logo AS (
                SELECT UPPER(TRIM(logo)) AS logo_key,
                       COALESCE(SUM(cantidad_cajones), 0) AS total_prestamos
                FROM prestamos_cajones_picolargo
                WHERE COALESCE(activo, true) = true
                  AND logo IS NOT NULL
                GROUP BY UPPER(TRIM(logo))
            ),
            inventario_vacios_por_logo AS (
                SELECT UPPER(TRIM(logo)) AS logo_key,
                       COALESCE(SUM(
                           CASE WHEN tipo_movimiento = 'SALIDA' THEN COALESCE(salida, 0)
                                WHEN tipo_movimiento = 'ENTRADA' THEN -COALESCE(entrada, 0)
                                ELSE 0 END), 0) AS neto_fuera_vacios
                FROM inventario_cajones
                WHERE tipo_carga = 'VACIOS'
                  AND logo IS NOT NULL
                GROUP BY UPPER(TRIM(logo))
            )
            SELECT 
                icv.id_cajon_vacio,
                icv.logo,
                icv.cantidad,
                icv.tabla,
                CASE
                    WHEN UPPER(TRIM(icv.logo)) LIKE '%PICOLARGO%'
                        THEN COALESCE(cpl.cantidad_logo, 0)
                           + COALESCE(ppl.total_prestamos, 0)
                           + COALESCE(ipl.neto_fuera_vacios, 0)
                    ELSE COALESCE(cpl.cantidad_logo, 0)
                END AS total_cajones,
                icv.fecha_actualizacion,
                icv.observaciones,
                icv.activo,
                icv.created_at,
                icv.actualizado_por,
                icv.created_by,
                COALESCE(
                    (SELECT usuario FROM usuarios WHERE id_user = icv.actualizado_por),
                    'Sistema'
                ) AS actualizado_por_nombre,
                COALESCE(
                    (SELECT usuario FROM usuarios WHERE id_user = icv.created_by),
                    'Sistema'
                ) AS creado_por_nombre,
                TO_CHAR(icv.fecha_actualizacion, 'DD/MM/YYYY HH24:MI') AS fecha_actualizacion_str,
                TO_CHAR(icv.created_at, 'DD/MM/YYYY HH24:MI') AS fecha_creacion_str
            FROM stock_union icv
            LEFT JOIN cantidad_por_logo cpl
                   ON cpl.logo_key = UPPER(TRIM(icv.logo))
            LEFT JOIN prestamos_por_logo ppl
                   ON ppl.logo_key = UPPER(TRIM(icv.logo))
            LEFT JOIN inventario_vacios_por_logo ipl
                   ON ipl.logo_key = UPPER(TRIM(icv.logo))
            ORDER BY icv.logo";

                // Misma query base, separada por tabla de origen:
                // grid superior = PICOLARGO, grid inferior = AJENOS
                string queryPicolargo = query.Replace("ORDER BY icv.logo",
                    "WHERE icv.tabla = 'PICOLARGO' ORDER BY icv.logo");
                string queryAjenos = query.Replace("ORDER BY icv.logo",
                    "WHERE icv.tabla = 'AJENOS' ORDER BY icv.logo");

                dtCajonesPicolargo = dbHelper.ExecuteSelectQuery(queryPicolargo);
                dtCajonesAjenos = dbHelper.ExecuteSelectQuery(queryAjenos);

                int totalPicolargo = dtCajonesPicolargo?.Rows.Count ?? 0;
                int totalAjenos = dtCajonesAjenos?.Rows.Count ?? 0;

                gridCajonesVacios.DataSource = dtCajonesPicolargo;
                gridCajonesAjenos.DataSource = dtCajonesAjenos;
                gridActual = EsTabPicolargoSeleccionado() ? gridCajonesVacios : gridCajonesAjenos;

                ConfigurarColumnasGrid(gridCajonesVacios);
                ConfigurarColumnasGrid(gridCajonesAjenos);
                OcultarColumnaSiExiste(gridCajonesVacios, "id_cajon_vacio");
                OcultarColumnaSiExiste(gridCajonesVacios, "tabla");
                OcultarColumnaSiExiste(gridCajonesAjenos, "id_cajon_vacio");
                OcultarColumnaSiExiste(gridCajonesAjenos, "tabla");

                lblTotalRegistros.Text =
                    $"Total: {totalPicolargo + totalAjenos} registros ({totalPicolargo} Picolargo • {totalAjenos} Ajenos)";
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("no existe la relación") || ex.Message.Contains("42P01"))
                {
                    MetroMessageBox.Show(this,
                        "❌ Falta una tabla de cajones vacíos (picolargo/ajenos).\n\n" +
                        "Debe ejecutar el script ScriptsBD\\inventario_cajones_vacios_ajenos.sql en la BD Almacen.\n\n" +
                        "Contacte al administrador del sistema.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (ex.Message.Contains("dblink") || ex.Message.Contains("no existe la extensión"))
                {
                    MetroMessageBox.Show(this,
                        "❌ Error al conectar con la base de datos de Empleados.\n\n" +
                        "Verifique que:\n" +
                        "1. La extensión dblink esté instalada\n" +
                        "2. La conexión a la base de datos Empleados sea correcta\n" +
                        "3. La contraseña sea la correcta\n\n" +
                        $"Error: {ex.Message}",
                        "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MetroMessageBox.Show(this, $"Error al cargar datos: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 🔹 Método auxiliar para parsear la cadena de conexión
        private Dictionary<string, string> ParseConnectionString(string connString)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var parts = connString.Split(';');
            foreach (var part in parts)
            {
                var kv = part.Split('=');
                if (kv.Length == 2)
                {
                    dict[kv[0].Trim()] = kv[1].Trim();
                }
            }
            return dict;
        }

        private void OcultarColumnaSiExiste(MetroGrid grid, string columna)
        {
            if (grid.Columns.Contains(columna))
            {
                grid.Columns[columna].Visible = false;
            }
        }

        private void ConfigurarColumnasGrid(MetroGrid grid)
        {
            grid.Columns.Clear();

            var columns = new (string name, string header, string property, int fillWeight, bool visible)[]
            {
        ("id_cajon_vacio", "ID", "id_cajon_vacio", 20, false),
        ("tabla", "Tabla", "tabla", 0, false),
        ("logo", "Logo", "logo", 20, true),
        ("cantidad", "Disponible", "cantidad", 12, true),
        ("total_cajones", "Total de Cajones", "total_cajones", 14, true),
        ("fecha_actualizacion_str", "Última Actualización", "fecha_actualizacion_str", 15, true),
        ("observaciones", "Observaciones", "observaciones", 25, true),
        ("activo", "Activo", "activo", 8, true),
        ("fecha_creacion_str", "Fecha Creación", "fecha_creacion_str", 15, true),
        ("actualizado_por_nombre", "Actualizado Por", "actualizado_por_nombre", 20, true),
        ("creado_por_nombre", "Creado Por", "creado_por_nombre", 20, true)
            };

            foreach (var col in columns)
            {
                if (!col.visible)
                {
                    grid.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
                        Width = 50,
                        Visible = false
                    });
                }
                else
                {
                    var column = new DataGridViewTextBoxColumn
                    {
                        Name = col.name,
                        HeaderText = col.header,
                        DataPropertyName = col.property,
                        FillWeight = col.fillWeight
                    };

                    if (col.name == "cantidad" || col.name == "total_cajones")
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        column.DefaultCellStyle.Format = "N0";
                    }

                    if (col.name == "activo")
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    grid.Columns.Add(column);
                }
            }

            // ✅ ESTABLECER ALTURA DEL HEADER
            grid.ColumnHeadersHeight = 45; // Altura en píxeles
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
        }

        // ================================================================
        // ¿El logo ya está en uso? (tiene entradas/salidas en otras tablas)
        // Si lo está, no se puede cambiar el nombre en edición.
        // ================================================================
        private bool LogoEstaEnUso(string logo, int idCajonVacio, out int totalMovimientos)
        {
            totalMovimientos = 0;

            if (string.IsNullOrWhiteSpace(logo))
                return false;

            string query = @"
                SELECT
                    (SELECT COUNT(*) FROM inventario_cajones
                      WHERE UPPER(TRIM(logo)) = UPPER(TRIM(@logo)))
                  + (SELECT COUNT(*) FROM prestamos_cajones_picolargo
                      WHERE UPPER(TRIM(logo)) = UPPER(TRIM(@logo)))
                  + (SELECT COUNT(*) FROM retornos_ventas_picolargo
                      WHERE UPPER(TRIM(logo)) = UPPER(TRIM(@logo)))
                  + (SELECT COUNT(*) FROM ordenes_salida_detalle
                      WHERE UPPER(TRIM(logo)) = UPPER(TRIM(@logo)))
                  + (SELECT COUNT(*) FROM materia_prima_entrada
                      WHERE eliminado_por IS NULL
                        AND UPPER(TRIM(logo)) = UPPER(TRIM(@logo)))
                  + (SELECT COUNT(*) FROM entradas_vacios_picolargo_detalle
                      WHERE UPPER(TRIM(logo)) = UPPER(TRIM(@logo))
                         OR id_cajon_vacio = @id)
                  + (SELECT COUNT(*) FROM salidas_vacios_industrial
                      WHERE UPPER(TRIM(logo)) = UPPER(TRIM(@logo)))
                    AS total_usos";

            DataTable dt = dbHelper.ExecuteSelectQuery(query, new NpgsqlParameter[]
            {
                new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo.Trim() },
                new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idCajonVacio }
            });

            if (dt == null || dt.Rows.Count == 0 || dt.Rows[0]["total_usos"] == DBNull.Value)
                return false;

            totalMovimientos = Convert.ToInt32(dt.Rows[0]["total_usos"]);
            return totalMovimientos > 0;
        }

        // ================================================================
        // CRUD - GUARDAR
        // ================================================================

        private void Guardar()
        {
            try
            {
                if (!ValidarCampos())
                    return;

                string logo = txtLogo.Text.Trim();
                int cantidad = (int)nudCantidad.Value;
                string observaciones = txtObservaciones.Text.Trim();
                bool activo = chkActivo.Checked;

                if (isEditMode && idEditando > 0)
                {
                    // Tabla según el grid del que viene el registro en edición
                    string tablaStock = editandoEsPicolargo
                        ? "inventario_cajones_vacios_picolargo"
                        : "inventario_cajones_vacios_ajenos";

                    // ============================================================
                    // Estado actual EN BD (no fiarse solo de lo cargado en pantalla)
                    // ============================================================
                    DataTable dtActual = dbHelper.ExecuteSelectQuery($@"
                        SELECT logo, cantidad
                        FROM {tablaStock}
                        WHERE id_cajon_vacio = @id",
                        new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEditando }
                        });

                    if (dtActual == null || dtActual.Rows.Count == 0)
                    {
                        MetroMessageBox.Show(this,
                            "El registro ya no existe en la base de datos. Se recargará la lista.",
                            "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        CargarDatos();
                        LimpiarCampos();
                        HabilitarCampos(false);
                        return;
                    }

                    string logoActual = dtActual.Rows[0]["logo"]?.ToString() ?? "";
                    int cantidadActual = Convert.ToInt32(dtActual.Rows[0]["cantidad"]);
                    bool logoCambio = !string.Equals(logo.Trim(), logoActual.Trim(), StringComparison.OrdinalIgnoreCase);
                    int diferencia = cantidad - cantidadActual;

                    // ============================================================
                    // Si el logo ya está en uso (tiene entradas/salidas en otras
                    // tablas), NO se puede cambiar el nombre.
                    // ============================================================
                    if (logoCambio && LogoEstaEnUso(logoActual, idEditando, out int totalUsos))
                    {
                        MetroMessageBox.Show(this,
                            $"❌ No se puede cambiar el nombre del logo '{logoActual}' porque ya está en uso.\n\n" +
                            $"Tiene {totalUsos} registro(s) de entradas/salidas en otras tablas (inventario_cajones, préstamos, materia prima, órdenes de salida, etc.).\n\n" +
                            "Restaure el nombre original o cancele la edición.",
                            "Logo en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        nudCantidad.Focus();
                        return;
                    }

                    // ============================================================
                    // Si cambió la cantidad, pedir el motivo y registrar el
                    // movimiento en movimientos_cajones_vacios_picolargo.
                    // ============================================================
                    string motivo = null;
                    string tipoMovimientoHist = null;

                    if (diferencia != 0)
                    {
                        string mensaje = diferencia > 0
                            ? $"Se detectó que se AGREGARON {diferencia} cajones al logo '{logoActual}'.\n\nCantidad anterior: {cantidadActual}\nCantidad nueva: {cantidad}\n\nDescriba la razón:"
                            : $"Se detectó que se RESTARON {-diferencia} cajones al logo '{logoActual}'.\n\nCantidad anterior: {cantidadActual}\nCantidad nueva: {cantidad}\n\nDescriba la razón por la que se restan de los cajones disponibles (y por ende del total):";
                        string ejemplo = diferencia > 0
                            ? "Ej.: Se compraron más cajones"
                            : "Ej.: Se desechó un cajón porque ya no tenía reparación";

                        using (var frmMotivo = new FrmMotivoMovimiento(mensaje, ejemplo))
                        {
                            if (frmMotivo.ShowDialog(this) != DialogResult.OK)
                                return; // Canceló: no se guarda nada

                            motivo = frmMotivo.Motivo;
                        }

                        tipoMovimientoHist = diferencia > 0 ? "AJUSTE_AGREGADO" : "AJUSTE_RESTADO";
                    }
                    else if (logoCambio)
                    {
                        tipoMovimientoHist = "RENOMBRE";
                        motivo = "Renombre de logo sin uso previo";
                    }

                    // ============================================================
                    // UPDATE (+ INSERT en historial si aplica) en una transacción
                    // ============================================================
                    var commands = new List<(string, NpgsqlParameter[])>();

                    string query = $@"
                        UPDATE {tablaStock}
                        SET logo = @logo,
                            cantidad = @cantidad,
                            observaciones = @observaciones,
                            activo = @activo,
                            actualizado_por = @actualizado_por,
                            fecha_actualizacion = NOW()
                        WHERE id_cajon_vacio = @id";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo },
                        new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad },
                        new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones },
                        new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = activo },
                        new NpgsqlParameter("@actualizado_por", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                        new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEditando }
                    };

                    commands.Add((query, parameters));

                    if (tipoMovimientoHist != null)
                    {
                        string qHistorial = @"
                            INSERT INTO movimientos_cajones_vacios_picolargo (
                                id_cajon_vacio, logo, logo_anterior,
                                cantidad_anterior, cantidad_nueva, diferencia,
                                tipo_movimiento, motivo, id_usuario, nombre_usuario, tabla
                            ) VALUES (
                                @id_cajon_vacio, @logo, @logo_anterior,
                                @cantidad_anterior, @cantidad_nueva, @diferencia,
                                @tipo_movimiento, @motivo, @id_usuario, @nombre_usuario, @tabla
                            )";

                        NpgsqlParameter[] histParams = new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@id_cajon_vacio", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEditando },
                            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo },
                            new NpgsqlParameter("@logo_anterior", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logoCambio ? (object)logoActual : DBNull.Value },
                            new NpgsqlParameter("@cantidad_anterior", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadActual },
                            new NpgsqlParameter("@cantidad_nueva", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad },
                            new NpgsqlParameter("@diferencia", NpgsqlTypes.NpgsqlDbType.Integer) { Value = diferencia },
                            new NpgsqlParameter("@tipo_movimiento", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = tipoMovimientoHist },
                            new NpgsqlParameter("@motivo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = motivo },
                            new NpgsqlParameter("@id_usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                            new NpgsqlParameter("@nombre_usuario", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreUsuarioActual ?? "" },
                            new NpgsqlParameter("@tabla", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = editandoEsPicolargo ? "PICOLARGO" : "AJENOS" }
                        };

                        commands.Add((qHistorial, histParams));
                    }

                    if (!dbHelper.ExecuteInTransaction(commands, out string errorTx))
                    {
                        MetroMessageBox.Show(this,
                            $"No se pudo actualizar el registro.\n\n{errorTx}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "✅ Registro actualizado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarDatos();
                        LimpiarCampos();
                        HabilitarCampos(false);
                    }
                }
                else
                {
                    // INSERT: la tabla destino la define el TAB seleccionado
                    // (editandoEsPicolargo se fija desde el tab en LimpiarCampos/btnNuevo)
                    string tablaNueva = editandoEsPicolargo
                        ? "inventario_cajones_vacios_picolargo"
                        : "inventario_cajones_vacios_ajenos";

                    string query = $@"
                        INSERT INTO {tablaNueva} (
                            logo, cantidad, observaciones, activo, created_by
                        ) VALUES (
                            @logo, @cantidad, @observaciones, @activo, @created_by
                        )";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo },
                        new NpgsqlParameter("@cantidad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad },
                        new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones },
                        new NpgsqlParameter("@activo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = activo },
                        new NpgsqlParameter("@created_by", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual }
                    };

                    int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                    if (filasAfectadas > 0)
                    {
                        CargarDatos();
                        LimpiarCampos();
                        HabilitarCampos(false);
                    }
                    else
                    {
                        MetroMessageBox.Show(this, "No se pudo crear el registro.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MetroMessageBox.Show(this,
                    "❌ Ya existe un registro con este logo.\n\n" +
                    "Cada logo debe ser único.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // CRUD - ELIMINAR
        // ================================================================

        private void Eliminar()
        {
            try
            {
                if (idEditando <= 0)
                {
                    MetroMessageBox.Show(this, "Seleccione un registro para eliminar.",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MetroMessageBox.Show(this,
                    $"¿Está seguro de eliminar este registro?\n\n" +
                    $"📌 Logo: {txtLogo.Text}\n" +
                    $"📊 Cantidad: {nudCantidad.Value}\n\n" +
                    "Esta acción no se puede deshacer.",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;

                string tablaEliminar = editandoEsPicolargo
                    ? "inventario_cajones_vacios_picolargo"
                    : "inventario_cajones_vacios_ajenos";
                string query = $"DELETE FROM {tablaEliminar} WHERE id_cajon_vacio = @id";
                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEditando }
                };

                int filasAfectadas = dbHelper.ExecuteNonQuery(query, parameters);

                if (filasAfectadas > 0)
                {
                    MetroMessageBox.Show(this, "✅ Registro eliminado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                    LimpiarCampos();
                    HabilitarCampos(false);
                }
                else
                {
                    MetroMessageBox.Show(this, "No se pudo eliminar el registro.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // CRUD - CARGAR REGISTRO PARA EDICIÓN
        // ================================================================

        private void CargarRegistroEnCampos()
        {
            try
            {
                MetroGrid gridSel = gridActual ?? gridCajonesVacios;
                if (gridSel.SelectedRows.Count == 0)
                    return;

                DataGridViewRow row = gridSel.SelectedRows[0];
                if (row.DataBoundItem == null)
                    return;

                DataRowView drv = (DataRowView)row.DataBoundItem;

                idEditando = Convert.ToInt32(drv["id_cajon_vacio"]);
                editandoEsPicolargo = drv.Row.Table.Columns.Contains("tabla")
                    ? (drv["tabla"]?.ToString() ?? "PICOLARGO") == "PICOLARGO"
                    : !ReferenceEquals(gridSel, gridCajonesAjenos);
                ActualizarEtiquetaTabla(editandoEsPicolargo);
                txtLogo.Text = drv["logo"].ToString();
                nudCantidad.Value = Convert.ToInt32(drv["cantidad"]);
                txtObservaciones.Text = drv["observaciones"]?.ToString() ?? "";
                chkActivo.Checked = Convert.ToBoolean(drv["activo"]);

                isEditMode = true;
                HabilitarCampos(true);

                // Si el logo ya está en uso (entradas/salidas en otras tablas)
                // no se puede cambiar el nombre: se bloquea txtLogo.
                bool logoEnUso = false;
                try
                {
                    logoEnUso = LogoEstaEnUso(txtLogo.Text.Trim(), idEditando, out _);
                }
                catch (Exception exUso)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al verificar uso de logo: {exUso.Message}");
                }

                if (logoEnUso)
                {
                    txtLogo.Enabled = false;
                    toolTip.SetToolTip(txtLogo,
                        "Este logo ya está en uso (tiene entradas/salidas registradas); no se puede cambiar el nombre.");
                }
                else
                {
                    txtLogo.Enabled = true;
                    toolTip.SetToolTip(txtLogo, null);
                }

                btnGuardar.Text = "💾 Actualizar";
                btnNuevo.Text = "📋 Nuevo";
                btnEliminar.Enabled = true;
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar el registro: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // VALIDACIONES
        // ================================================================

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtLogo.Text))
            {
                MetroMessageBox.Show(this, "El logo es obligatorio.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLogo.Focus();
                return false;
            }

            if (nudCantidad.Value < 0)
            {
                MetroMessageBox.Show(this, "La cantidad no puede ser negativa.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudCantidad.Focus();
                return false;
            }

            return true;
        }

        // ================================================================
        // LIMPIAR CAMPOS
        // ================================================================

        private void LimpiarCampos()
        {
            txtLogo.Clear();
            nudCantidad.Value = 0;
            txtObservaciones.Clear();
            chkActivo.Checked = true;

            idEditando = 0;
            isEditMode = false;
            btnGuardar.Text = "💾 Guardar";
            btnNuevo.Text = "📋 Nuevo";
            btnEliminar.Enabled = false;

            gridCajonesVacios.ClearSelection();
            gridCajonesAjenos.ClearSelection();

            // CRUD según el tab seleccionado (PICOLARGO por defecto)
            bool esPicoTab = EsTabPicolargoSeleccionado();
            gridActual = esPicoTab ? gridCajonesVacios : gridCajonesAjenos;
            editandoEsPicolargo = esPicoTab;
            ActualizarEtiquetaTabla(esPicoTab);
        }

        // ================================================================
        // TABLA ACTUAL (tab seleccionado / registro en edición)
        // ================================================================

        private bool EsTabPicolargoSeleccionado()
        {
            return tabTablas == null || tabTablas.SelectedTab == tabPagePicolargo;
        }

        private void ActualizarEtiquetaTabla(bool esPicolargo)
        {
            if (lblTablaActual == null)
                return;

            if (esPicolargo)
            {
                lblTablaActual.Text = "📦 ESTÁ EN LA TABLA DE CAJONES PICOLARGO (Empresa)";
                lblTablaActual.BackColor = Color.FromArgb(52, 152, 219);
            }
            else
            {
                lblTablaActual.Text = "📦 ESTÁ EN CAJONES AJENOS (Productores)";
                lblTablaActual.BackColor = Color.FromArgb(243, 119, 53);
            }

            lblTablaActual.ForeColor = Color.White;
        }

        private void tabTablas_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool esPico = EsTabPicolargoSeleccionado();
            gridActual = esPico ? gridCajonesVacios : gridCajonesAjenos;

            if (isEditMode)
            {
                // Hay un registro cargado: el label indica su tabla de origen
                ActualizarEtiquetaTabla(editandoEsPicolargo);
            }
            else
            {
                // Sin edición: el CRUD (alta) va a la tabla del tab seleccionado
                editandoEsPicolargo = esPico;
                ActualizarEtiquetaTabla(esPico);
            }
        }

        private void HabilitarCampos(bool enabled)
        {
            txtLogo.Enabled = enabled;
            nudCantidad.Enabled = enabled;
            txtObservaciones.Enabled = enabled;
            chkActivo.Enabled = enabled;
            btnGuardar.Enabled = enabled;
            btnCancelar.Enabled = enabled;
        }

        // ================================================================
        // FILTRAR DATOS
        // ================================================================

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filtro))
            {
                CargarDatos();
                return;
            }

            int totalFiltrado = 0;

            if (dtCajonesPicolargo != null)
            {
                DataView dv = dtCajonesPicolargo.DefaultView;
                dv.RowFilter = $"logo LIKE '%{filtro}%' OR observaciones LIKE '%{filtro}%'";
                gridCajonesVacios.DataSource = dv;
                totalFiltrado += dv.Count;
            }

            if (dtCajonesAjenos != null)
            {
                DataView dv = dtCajonesAjenos.DefaultView;
                dv.RowFilter = $"logo LIKE '%{filtro}%' OR observaciones LIKE '%{filtro}%'";
                gridCajonesAjenos.DataSource = dv;
                totalFiltrado += dv.Count;
            }

            lblTotalRegistros.Text = $"Total: {totalFiltrado} registros (filtrado)";
        }

        // ================================================================
        // EXPORTAR A EXCEL
        // ================================================================

        private void ExportarExcel()
        {
            // Exporta el grid seleccionado (PICOLARGO o AJENOS)
            MetroGrid gridExportar = gridActual ?? gridCajonesVacios;

            if (gridExportar.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay datos para exportar.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Libro de Excel|*.xlsx";
                saveFileDialog.Title = "Exportar Cajones Vacíos Picolargo";
                saveFileDialog.FileName = $"CajonesVaciosPicolargo_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("CajonesVaciosPicolargo");

                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("Cajones Vacíos");

                        // Título
                        worksheet.Cells["A1"].Value = ReferenceEquals(gridExportar, gridCajonesAjenos)
                            ? "📦 CAJONES VACÍOS AJENOS (Productores)"
                            : "📦 CAJONES VACÍOS - PICOLARGO (Empresa)";
                        worksheet.Cells["A1:G1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 16;
                        worksheet.Cells["A1"].Style.Font.Bold = true;

                        // Subtítulo
                        worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                        worksheet.Cells["A2:G2"].Merge = true;

                        // Encabezados
                        string[] headers = { "Logo", "Cantidad", "Total de Cajones", "Última Actualización", "Observaciones", "Activo", "Fecha Creación" };
                        string[] properties = { "logo", "cantidad", "total_cajones", "fecha_actualizacion_str", "observaciones", "activo", "fecha_creacion_str" };

                        int rowHeader = 4;
                        for (int i = 0; i < headers.Length; i++)
                        {
                            var cell = worksheet.Cells[rowHeader, i + 1];
                            cell.Value = headers[i];
                            cell.Style.Font.Bold = true;
                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            cell.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        // Datos
                        int rowData = rowHeader + 1;
                        object dsExportar = gridExportar.DataSource;
                        DataTable dt = dsExportar as DataTable ?? (dsExportar as DataView)?.ToTable();

                        if (dt != null)
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                for (int i = 0; i < properties.Length; i++)
                                {
                                    var cell = worksheet.Cells[rowData, i + 1];
                                    object value = row[properties[i]];

                                    if (value != null && value != DBNull.Value)
                                    {
                                        if (value is int || value is decimal)
                                            cell.Value = value;
                                        else if (value is bool)
                                            cell.Value = (bool)value ? "Sí" : "No";
                                        else
                                            cell.Value = value.ToString();
                                    }
                                    cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                }
                                rowData++;
                            }
                        }

                        worksheet.Cells.AutoFitColumns();
                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MetroMessageBox.Show(this, "✅ Datos exportados correctamente a Excel.",
                        "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // EVENTOS DE BOTONES
        // ================================================================

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            HabilitarCampos(true);
            txtLogo.Focus();
            btnEliminar.Enabled = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if ((gridActual ?? gridCajonesVacios).SelectedRows.Count > 0)
            {
                CargarRegistroEnCampos();
                // Si el logo está en uso, txtLogo queda deshabilitado: enfocar cantidad
                if (txtLogo.Enabled)
                    txtLogo.Focus();
                else
                    nudCantidad.Focus();
            }
            else
            {
                MetroMessageBox.Show(this, "Seleccione un registro para editar.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Eliminar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            HabilitarCampos(false);
            btnEliminar.Enabled = false;
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            ExportarExcel();
        }

        // ================================================================
        // EVENTOS DE GRID
        // ================================================================

        private void SeleccionarRegistroDesdeGrid(MetroGrid grid, int rowIndex)
        {
            if (rowIndex < 0)
                return;

            gridActual = grid;
            grid.Rows[rowIndex].Selected = true;
            btnEditar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void gridCajonesVacios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SeleccionarRegistroDesdeGrid(gridCajonesVacios, e.RowIndex);
        }

        private void gridCajonesVacios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SeleccionarRegistroDesdeGrid(gridCajonesVacios, e.RowIndex);
                CargarRegistroEnCampos();
            }
        }

        private void gridCajonesAjenos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SeleccionarRegistroDesdeGrid(gridCajonesAjenos, e.RowIndex);
        }

        private void gridCajonesAjenos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SeleccionarRegistroDesdeGrid(gridCajonesAjenos, e.RowIndex);
                CargarRegistroEnCampos();
            }
        }

        // ================================================================
        // VALIDACIONES DE TECLADO - SOLO NÚMEROS
        // ================================================================

        private void nudCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btn_movimientos_Click(object sender, EventArgs e)
        {
            using (var frm = new HistorialMovimientosCajonesVaciosForm(
                idUsuarioActual, nombreUsuarioActual, connectionString))
            {
                frm.ShowDialog(this);
            }

            // Refrescar por si hubo ajustes mientras se consultaba el historial
            CargarDatos();
        }
    }
}