using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Almacen
{
    public partial class ServicioInventarioAutomatico : Form
    {
        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private Timer checkTimer;
        private string logPath = Path.Combine(Application.StartupPath, "log_inventario_automatico.txt");
        private string estadoPath = Path.Combine(Application.StartupPath, "estado_inventario.json");
        private InventarioEstado estado;
        private DatabaseHelper dbHelper;
        private EmailService emailService;

        private ToolStripMenuItem inicioAutomaticoMenuItem;

        public ServicioInventarioAutomatico(string connectionString)
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;
            this.Load += ServicioInventarioAutomatico_Load;

            dbHelper = new DatabaseHelper(connectionString);
            emailService = new EmailService();
        }


        private void ServicioInventarioAutomatico_Load(object sender, EventArgs e)
        {
            // ✅ LOG DE ARRANQUE (Para saber qué versión se está ejecutando)
            try
            {
                string version = Application.ProductVersion;
                string ruta = Application.ExecutablePath;
                File.AppendAllText(logPath,
                    $"==================================================\n" +
                    $"[ARRANQUE] {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
                    $"Versión: {version}\n" +
                    $"Ruta:    {ruta}\n" +
                    $"==================================================\n");
            }
            catch { }

            CrearTrayIcon();
            CargarEstado();
            ConfigurarTimer();
            ConfigurarInicioAutomatico();

            if (!emailService.EstaConfigurado())
            {
                trayIcon.ShowBalloonTip(5000, "Configuración pendiente",
                    "⚠️ La configuración de correo no está completa.\n" +
                    "Haga clic derecho en el ícono y seleccione 'Configurar Email'.",
                    ToolTipIcon.Warning);
            }
            else
            {
                trayIcon.ShowBalloonTip(2000, "Servicio Automático - Inventario",
                    "Monitoreo de envío de inventario iniciado (6 PM)",
                    ToolTipIcon.Info);
            }
        }

        private void CrearTrayIcon()
        {
            try
            {
                Icon appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

                trayIcon = new NotifyIcon
                {
                    Icon = appIcon,
                    // ✅ Mostrar la versión en el tooltip
                    Text = $"Almacen v{Application.ProductVersion} - Envío Automático (8 PM)",
                    Visible = true
                };

                trayMenu = new ContextMenuStrip();
                trayMenu.Items.Add("Ejecutar envío ahora", null, (s, ev) => EjecutarEnvio("manual"));
                trayMenu.Items.Add("Ver log de ejecuciones", null, (s, ev) => VerLog());
                trayMenu.Items.Add("Reiniciar estado", null, (s, ev) => ReiniciarEstado());
                trayMenu.Items.Add("Configurar Email", null, (s, ev) => AbrirConfiguracionEmail());
                trayMenu.Items.Add("-");

                inicioAutomaticoMenuItem = new ToolStripMenuItem();
                ActualizarTextoInicioAutomatico();
                inicioAutomaticoMenuItem.Click += (s, ev) => ToggleInicioAutomatico();
                trayMenu.Items.Add(inicioAutomaticoMenuItem);

                trayMenu.Items.Add("-");
                trayMenu.Items.Add("Salir", null, (s, ev) => Salir());

                trayIcon.ContextMenuStrip = trayMenu;
                trayIcon.DoubleClick += (s, ev) => VerLog();
            }
            catch
            {
                trayIcon = new NotifyIcon
                {
                    Icon = SystemIcons.Application,
                    Text = "Almacen - Envío Automático de Inventario (8 PM)",
                    Visible = true
                };
            }
        }

        // ================================================================
        // ✅ INICIO AUTOMÁTICO CON WINDOWS
        // ================================================================

        private void ActualizarTextoInicioAutomatico()
        {
            bool estaHabilitado = VerificarInicioAutomatico();
            if (estaHabilitado)
            {
                inicioAutomaticoMenuItem.Text = "✓ Deshabilitar inicio automático";
                inicioAutomaticoMenuItem.ForeColor = Color.Green;
            }
            else
            {
                inicioAutomaticoMenuItem.Text = "Habilitar inicio automático";
                inicioAutomaticoMenuItem.ForeColor = Color.Black;
            }
        }

        private bool VerificarInicioAutomatico()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    if (key != null)
                    {
                        string valor = key.GetValue("AlmacenAutomatico") as string;
                        return !string.IsNullOrEmpty(valor);
                    }
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(logPath, $"[ERROR] Verificando inicio automático: {ex.Message}{Environment.NewLine}");
            }
            return false;
        }

        private void ToggleInicioAutomatico()
        {
            try
            {
                bool estaHabilitado = VerificarInicioAutomatico();

                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (key != null)
                    {
                        if (estaHabilitado)
                        {
                            key.DeleteValue("AlmacenAutomatico", false);
                            string mensaje = "Inicio automático deshabilitado. El programa no se iniciará con Windows.";
                            trayIcon.ShowBalloonTip(2000, "Configuración cambiada", mensaje, ToolTipIcon.Info);
                            File.AppendAllText(logPath, $"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - Inicio automático deshabilitado{Environment.NewLine}");
                        }
                        else
                        {
                            string appPath = Application.ExecutablePath;
                            key.SetValue("AlmacenAutomatico", appPath);
                            string mensaje = "Inicio automático habilitado. El programa se iniciará con Windows.";
                            trayIcon.ShowBalloonTip(2000, "Configuración cambiada", mensaje, ToolTipIcon.Info);
                            File.AppendAllText(logPath, $"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - Inicio automático habilitado{Environment.NewLine}");
                        }

                        ActualizarTextoInicioAutomatico();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cambiar inicio automático: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                File.AppendAllText(logPath, $"[ERROR] Cambiando inicio automático: {ex.Message}{Environment.NewLine}");
            }
        }

        private void ConfigurarInicioAutomatico()
        {
            bool estaHabilitado = VerificarInicioAutomatico();

            // ✅ SIEMPRE actualizamos la ruta en el registro a la ruta actual del ejecutable
            // Esto garantiza que si el usuario abrió la versión nueva manualmente,
            // el próximo reinicio de Windows apunte a esta misma versión nueva.
            if (estaHabilitado)
            {
                try
                {
                    using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                    {
                        if (key != null)
                        {
                            string appPath = Application.ExecutablePath;
                            string existingValue = key.GetValue("AlmacenAutomatico") as string;

                            // Si la ruta guardada es DIFERENTE a la ruta actual, la actualizamos
                            if (existingValue != appPath)
                            {
                                key.SetValue("AlmacenAutomatico", appPath);

                                // ✅ Registrar el cambio en el log para auditoría
                                File.AppendAllText(logPath,
                                    $"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - Ruta de inicio automático ACTUALIZADA.\n" +
                                    $"       Ruta anterior: {existingValue}\n" +
                                    $"       Ruta nueva:    {appPath}\n");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    File.AppendAllText(logPath, $"[ERROR] Configurando inicio automático: {ex.Message}{Environment.NewLine}");
                }
            }
        }

        // ================================================================
        // ✅ TIMER Y REVISIÓN DE HORA
        // ================================================================

        private void ConfigurarTimer()
        {
            checkTimer = new Timer();
            checkTimer.Interval = 60000; // Revisar cada minuto
            checkTimer.Tick += (s, ev) => RevisarYEjecutar();
            checkTimer.Start();

            RevisarYEjecutar();
        }

        private void RevisarYEjecutar()
        {
            try
            {
                DateTime ahora = DateTime.Now;
                string fechaHoy = ahora.ToString("yyyy-MM-dd");

                if (estado.EnviadoHoy && estado.FechaEnvio == fechaHoy)
                    return;

                // ✅ A PARTIR DE LAS 8 PM: reintentar cada minuto (el checkTimer ya
                // corre cada 60 seg) hasta que el envío tenga éxito o termine el día.
                // Esto cubre el caso en que el servidor pierde luz/energía justo
                // en el intento y tarda varios minutos en volver.
                bool esVentanaDeEnvio = ahora.Hour >= 20;

                if (esVentanaDeEnvio)
                {
                    File.AppendAllText(logPath,
                        $"[INTENTO] {ahora:yyyy-MM-dd HH:mm:ss} - Intentando envío automático (reintento programado)...{Environment.NewLine}");

                    EjecutarEnvio("automático");
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(logPath, $"[EXCEPCION] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {ex.Message}{Environment.NewLine}");
            }
        }

        // ================================================================
        // ✅ EJECUTAR ENVÍO (COMPLETO)
        // ================================================================

        private void EjecutarEnvio(string origen)
        {
            try
            {
                if (!emailService.EstaConfigurado())
                {
                    string mensaje = $"[ADVERTENCIA] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - Configuración de email incompleta.";
                    File.AppendAllText(logPath, mensaje + Environment.NewLine);

                    string fechaHoy = DateTime.Now.ToString("yyyy-MM-dd");
                    if (!estado.NotificacionMostradaHoy || estado.FechaNotificacion != fechaHoy)
                    {
                        trayIcon.ShowBalloonTip(5000, "Configuración pendiente",
                            "⚠️ La configuración de correo no está completa.\n" +
                            "Haga clic derecho en el ícono y seleccione 'Configurar Email'.",
                            ToolTipIcon.Warning);
                        estado.NotificacionMostradaHoy = true;
                        estado.FechaNotificacion = fechaHoy;
                        GuardarEstado();
                    }
                    return;
                }

                // ================================================================
                // 📊 REPORTE 1: ORDEN DE PRODUCTORES POR CÁMARAS Y ESTIBADO
                // ================================================================
                string queryCajones = @"
            SELECT
                COALESCE(NULLIF(TRIM(ve.ubicacion), ''), 'SIN UBICACIÓN') AS ubicacion,
                ve.productor,
                SUM(ve.saldo_disponible)::integer AS cajones,
                COALESCE(NULLIF(TRIM(ve.variedad), ''), 'N/A') AS variedad,
                COALESCE(NULLIF(TRIM(ve.tipo_almacenamiento), ''), 'CONVENCIONAL') AS tipo_refrigeracion,
                MIN(ve.fecha) AS fecha_inicio,
                MAX(ve.fecha) AS fecha_fin
            FROM v_entradas_disponibles ve
            WHERE ve.saldo_disponible > 0
            GROUP BY
                COALESCE(NULLIF(TRIM(ve.ubicacion), ''), 'SIN UBICACIÓN'),
                ve.productor,
                COALESCE(NULLIF(TRIM(ve.variedad), ''), 'N/A'),
                COALESCE(NULLIF(TRIM(ve.tipo_almacenamiento), ''), 'CONVENCIONAL')
            HAVING SUM(ve.saldo_disponible) > 0
            ORDER BY
                ubicacion ASC,
                ve.productor ASC,
                variedad ASC";

                DataTable dtCajones = dbHelper.ExecuteSelectQuery(queryCajones);

                if (dtCajones == null)
                {
                    File.AppendAllText(logPath, $"[ERROR] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - dtCajones es NULL{Environment.NewLine}");
                    return;
                }

                File.AppendAllText(logPath, $"[OK] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - dtCajones tiene {dtCajones.Rows.Count} filas{Environment.NewLine}");

                // ================================================================
                // 📊 REPORTE 2: DETALLE DE INVENTARIO INDUSTRIAL (MISMO DEL BOTÓN)
                // ================================================================
                int anio = DateTime.Now.Year;

                string queryDetalle = $@"
-- =============================================
-- 1. ENTRADAS DE MATERIA PRIMA (con saldo disponible)
-- =============================================
SELECT 
    'ENTRADA' AS tipo,
    (CURRENT_DATE - m.fecha_entrada) || ' días' AS tiempo_anaquel,
    m.lote,
    m.fecha_entrada AS fecha_movimiento,
    p.nombre AS productor,
    m.logo AS logo,
    m.entrada_cajones AS entrada_inicial,
    CASE WHEN m.tamanio = 'GRANDE' THEN vr.restante ELSE 0 END AS grande,
    CASE WHEN m.tamanio = 'MIXTA' THEN vr.restante ELSE 0 END AS mixta,
    CASE WHEN m.tamanio = 'CHICA' THEN vr.restante ELSE 0 END AS chica,
    CASE WHEN m.tamanio = 'CANICA' THEN vr.restante ELSE 0 END AS canica,
    COALESCE(
        (SELECT SUM(sm.cantidad_cajones) 
         FROM salidas_merma sm 
         WHERE sm.id_entrada_materia_prima = m.id_entrada 
           AND sm.activo = true), 0
    ) AS merma,
    m.semaforo,
    m.observaciones AS descripcion,
    m.sugerencia_produccion AS uso,
    m.costo,
    m.id_entrada AS id_referencia,
    vr.restante AS restante
FROM materia_prima_entrada m
LEFT JOIN cat_productores p ON m.id_productor = p.id_productor
INNER JOIN v_resumen_entradas_completo vr ON m.id_entrada = vr.id_entrada
WHERE EXTRACT(YEAR FROM m.fecha_entrada) = {anio}
  AND m.eliminado_por IS NULL
  AND m.entrada_cajones > 0
  AND vr.restante > 0
GROUP BY m.id_entrada, m.fecha_entrada, m.lote, p.nombre, m.semaforo, 
         m.observaciones, m.sugerencia_produccion, m.costo, m.tamanio, 
         vr.restante, m.logo, m.entrada_cajones

UNION ALL

-- =============================================
-- 2. SALIDAS (ÓRDENES DE SALIDA) - CON TAMAÑO
-- =============================================
SELECT 
    'SALIDA' AS tipo,
    COALESCE(osd.tiempo_planta_dias, 0) || ' días' AS tiempo_anaquel,
    osd.lote,
    os.fecha_salida AS fecha_movimiento,
    p.nombre AS productor,
    osd.logo AS logo,
    m.entrada_cajones AS entrada_inicial,
    CASE WHEN osd.tamanio_entrada = 'GRANDE' THEN osd.cantidad_cajones ELSE 0 END AS grande,
    CASE WHEN osd.tamanio_entrada = 'MIXTA' THEN osd.cantidad_cajones ELSE 0 END AS mixta,
    CASE WHEN osd.tamanio_entrada = 'CHICA' THEN osd.cantidad_cajones ELSE 0 END AS chica,
    CASE WHEN osd.tamanio_entrada = 'CANICA' THEN osd.cantidad_cajones ELSE 0 END AS canica,
    0 AS merma,
    COALESCE(osd.semaforo_entrada, 'SIN SEMAFORO') AS semaforo,
    os.observaciones AS descripcion,
    os.tipo_salida AS uso,
    COALESCE(osd.costo_entrada, 0) AS costo,
    os.id_orden_salida AS id_referencia,
    0 AS restante
FROM ordenes_salida os
INNER JOIN ordenes_salida_detalle osd ON os.id_orden_salida = osd.id_orden_salida
LEFT JOIN materia_prima_entrada m ON osd.id_entrada_materia_prima = m.id_entrada
LEFT JOIN cat_productores p ON m.id_productor = p.id_productor
WHERE EXTRACT(YEAR FROM os.fecha_salida) = {anio}
  AND os.activo = true
  AND os.eliminado_por IS NULL

UNION ALL

-- =============================================
-- 3. MERMA
-- =============================================
SELECT 
    'Salida a Merma' AS tipo,
    COALESCE(sm.tiempo_planta_dias, 0) || ' días' AS tiempo_anaquel,
    sm.lote,
    sm.fecha_salida AS fecha_movimiento,
    p.nombre AS productor,
    NULL AS logo,
    NULL AS entrada_inicial,
    0 AS grande,
    0 AS mixta,
    0 AS chica,
    0 AS canica,
    sm.cantidad_cajones AS merma,
    COALESCE(sm.semaforo_entrada, 'N/A') AS semaforo,
    sm.disposicion AS descripcion,
    'MERMA' AS uso,
    COALESCE(sm.costo_entrada, 0) AS costo,
    sm.id_salida_merma AS id_referencia,
    0 AS restante
FROM salidas_merma sm
LEFT JOIN materia_prima_entrada m ON sm.id_entrada_materia_prima = m.id_entrada
LEFT JOIN cat_productores p ON m.id_productor = p.id_productor
WHERE EXTRACT(YEAR FROM sm.fecha_salida) = {anio}
  AND sm.activo = true

ORDER BY fecha_movimiento DESC, tipo ASC";

                DataTable dtDisponibles = dbHelper.ExecuteSelectQuery(queryDetalle);

                if (dtDisponibles == null)
                {
                    File.AppendAllText(logPath, $"[ERROR] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - dtDisponibles es NULL{Environment.NewLine}");
                    return;
                }

                File.AppendAllText(logPath, $"[OK] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - dtDisponibles tiene {dtDisponibles.Rows.Count} filas{Environment.NewLine}");

                bool hayCajones = dtCajones.Rows.Count > 0;
                bool hayDisponibles = dtDisponibles.Rows.Count > 0;

                File.AppendAllText(logPath, $"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - hayCajones={hayCajones}, hayDisponibles={hayDisponibles}{Environment.NewLine}");

                if (!hayCajones && !hayDisponibles)
                {
                    File.AppendAllText(logPath, $"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - No hay datos para enviar{Environment.NewLine}");
                    trayIcon.ShowBalloonTip(3000, "Sin datos",
                        "No hay datos para enviar en el reporte.",
                        ToolTipIcon.Info);
                    return;
                }

                File.AppendAllText(logPath, $"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - Llamando a EnviarExcelPorCorreo{Environment.NewLine}");

                bool resultado = emailService.EnviarExcelPorCorreo(
                    dtCajones,
                    dtDisponibles,
                    DateTime.Now
                );

                File.AppendAllText(logPath, $"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - Resultado del envío: {resultado}{Environment.NewLine}");

                if (resultado)
                {
                    DateTime ahora = DateTime.Now;
                    string mensaje = $"[OK] Envío ejecutado el {ahora:yyyy-MM-dd HH:mm:ss} (origen: {origen}) - {dtCajones.Rows.Count} movimientos, {dtDisponibles.Rows.Count} disponibles";
                    File.AppendAllText(logPath, mensaje + Environment.NewLine);

                    estado.EnviadoHoy = true;
                    estado.FechaEnvio = ahora.ToString("yyyy-MM-dd");
                    estado.UltimaEjecucion = ahora;
                    GuardarEstado();

                    trayIcon.ShowBalloonTip(3000, "Reporte enviado",
                        $"✅ Reporte de inventario enviado correctamente a las {ahora:HH:mm:ss}\n" +
                        $"📦 {dtCajones.Rows.Count} movimientos\n" +
                        $"📋 {dtDisponibles.Rows.Count} disponibles",
                        ToolTipIcon.Info);
                }
                else
                {
                    string mensajeError = $"[ERROR] Falló el envío el {DateTime.Now:yyyy-MM-dd HH:mm:ss} (origen: {origen})";
                    File.AppendAllText(logPath, mensajeError + Environment.NewLine);

                    string emailLogPath = Path.Combine(Application.StartupPath, "log_email_error.txt");
                    if (File.Exists(emailLogPath))
                    {
                        File.AppendAllText(logPath, $"[INFO] Revisar {emailLogPath} para más detalles{Environment.NewLine}");
                        string[] lines = File.ReadAllLines(emailLogPath);
                        int count = Math.Min(lines.Length, 10);
                        for (int i = lines.Length - count; i < lines.Length; i++)
                        {
                            File.AppendAllText(logPath, $"[EMAIL-LOG] {lines[i]}{Environment.NewLine}");
                        }
                    }

                    trayIcon.ShowBalloonTip(3000, "Error de envío",
                        "❌ No se pudo enviar el reporte.\nRevise el archivo log_email_error.txt",
                        ToolTipIcon.Error);
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(logPath, $"[EXCEPCION] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {ex.Message}{Environment.NewLine}");
                File.AppendAllText(logPath, $"[EXCEPCION] StackTrace: {ex.StackTrace}{Environment.NewLine}");
                trayIcon.ShowBalloonTip(3000, "Error inesperado",
                    $"❌ Error: {ex.Message}",
                    ToolTipIcon.Error);
            }
        }

        // ================================================================
        // ✅ ESTADO
        // ================================================================

        private void CargarEstado()
        {
            if (File.Exists(estadoPath))
            {
                try
                {
                    string json = File.ReadAllText(estadoPath);
                    estado = JsonSerializer.Deserialize<InventarioEstado>(json) ?? new InventarioEstado();
                }
                catch
                {
                    estado = new InventarioEstado();
                }
            }
            else
            {
                estado = new InventarioEstado();
            }
        }

        private void GuardarEstado()
        {
            try
            {
                string json = JsonSerializer.Serialize(estado);
                File.WriteAllText(estadoPath, json);
            }
            catch (Exception ex)
            {
                File.AppendAllText(logPath, $"[ERROR] No se pudo guardar estado: {ex.Message}{Environment.NewLine}");
            }
        }

        private void ReiniciarEstado()
        {
            var resultado = MessageBox.Show("¿Reiniciar estado de envío? Esto permitirá enviar el reporte nuevamente hoy.",
                "Reiniciar Estado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                estado.EnviadoHoy = false;
                estado.FechaEnvio = "";
                estado.UltimaEjecucion = null;
                estado.NotificacionMostradaHoy = false;
                estado.FechaNotificacion = "";
                GuardarEstado();
                trayIcon.ShowBalloonTip(2000, "Estado reiniciado",
                    "El estado de envío ha sido reiniciado.",
                    ToolTipIcon.Info);
            }
        }

        // ================================================================
        // ✅ MÉTODOS AUXILIARES
        // ================================================================

        private void VerLog()
        {
            if (File.Exists(logPath))
                System.Diagnostics.Process.Start("notepad.exe", logPath);
            else
                MessageBox.Show("Aún no hay registros de ejecución.", "Log",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void AbrirConfiguracionEmail()
        {
            FrmConfiguracionEmail frm = new FrmConfiguracionEmail();
            frm.ShowDialog();

            emailService = new EmailService();

            if (emailService.EstaConfigurado())
            {
                trayIcon.ShowBalloonTip(2000, "Configuración completada",
                    "✅ La configuración de correo ha sido guardada correctamente.",
                    ToolTipIcon.Info);
            }
        }

        private void Salir()
        {
            trayIcon.Visible = false;
            Application.Exit();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            this.Hide();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
            else
            {
                base.OnFormClosing(e);
            }
        }
    }

    public class InventarioEstado
    {
        public bool EnviadoHoy { get; set; }
        public string FechaEnvio { get; set; } = "";
        public DateTime? UltimaEjecucion { get; set; }
        public bool NotificacionMostradaHoy { get; set; }
        public string FechaNotificacion { get; set; } = "";
    }
}