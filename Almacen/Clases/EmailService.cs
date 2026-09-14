using Almacen.Helpers;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Data;
using System.IO;
using System.Net.Mail;
using System.Windows.Forms;

namespace Almacen
{
    public class EmailService
    {
        private string servidor_smtp;
        private int puerto_smtp;
        private string remitente_email;
        private string password_email;
        private string destinatarios_email;
        private bool ssl_check;
        private string emailLogPath = Path.Combine(Application.StartupPath, "log_email_error.txt");

        public EmailService()
        {
            CargarConfiguracion();
        }

        private void CargarConfiguracion()
        {
            // ✅ CARGAR DESDE ConfiguracionEmail (archivo fijo en ProgramData)
            servidor_smtp = ConfiguracionEmail.ServerSMTP;
            puerto_smtp = ConfiguracionEmail.PuertoSMTP;
            remitente_email = ConfiguracionEmail.RemitenteEmail;
            password_email = ConfiguracionEmail.PasswordEmail;
            destinatarios_email = ConfiguracionEmail.DestinatariosEmail;
            ssl_check = ConfiguracionEmail.SSLCheck;

            LogMessage($"[CONFIG] Servidor: {servidor_smtp}, Puerto: {puerto_smtp}, SSL: {ssl_check}");
        }

        public bool EstaConfigurado()
        {
            return !string.IsNullOrEmpty(servidor_smtp) &&
                   !string.IsNullOrEmpty(remitente_email) &&
                   !string.IsNullOrEmpty(password_email) &&
                   puerto_smtp > 0 &&
                   !string.IsNullOrEmpty(destinatarios_email);
        }

        private void LogMessage(string mensaje)
        {
            try
            {
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {mensaje}{Environment.NewLine}";
                File.AppendAllText(emailLogPath, logEntry);
            }
            catch { }
        }


        /// <summary>
        /// Envía un correo con múltiples archivos Excel adjuntos
        /// </summary>
        public bool EnviarExcelPorCorreo(DataTable dtResumen, DataTable dtCajonesDisponibles, DateTime fecha)
        {
            LogMessage("========== INICIO DE ENVÍO ==========");

            if (!EstaConfigurado())
            {
                LogMessage("[ERROR] Configuración de correo incompleta");
                MessageBox.Show("La configuración de correo no está completa. Por favor, configúrela.",
                    "Configuración incompleta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Declarar los streams fuera del bloque using para mantenerlos abiertos
            MemoryStream msCajones = null;
            MemoryStream msDisponibles = null;

            try
            {
                // ================================================================
                // ✅ VERIFICAR DATOS
                // ================================================================
                bool hayResumen = dtResumen != null && dtResumen.Rows.Count > 0;
                bool hayDisponibles = dtCajonesDisponibles != null && dtCajonesDisponibles.Rows.Count > 0;

                LogMessage($"[INFO] hayResumen={hayResumen} ({dtResumen?.Rows.Count ?? 0} filas), hayDisponibles={hayDisponibles} ({dtCajonesDisponibles?.Rows.Count ?? 0} filas)");

                if (!hayResumen && !hayDisponibles)
                {
                    LogMessage("[WARN] No hay datos para generar reportes");
                    return false;
                }

                // ================================================================
                // ✅ LIMITAR FILAS PARA EVITAR EXCEL DEMASIADO GRANDE
                // ================================================================
                DataTable dtDisponiblesFiltrado = dtCajonesDisponibles;
                if (hayDisponibles && dtCajonesDisponibles.Rows.Count > 500)
                {
                    LogMessage($"[INFO] Limitando Disponibles de {dtCajonesDisponibles.Rows.Count} a 500 filas");
                    dtDisponiblesFiltrado = dtCajonesDisponibles.Clone();
                    for (int i = 0; i < 500; i++)
                    {
                        dtDisponiblesFiltrado.ImportRow(dtCajonesDisponibles.Rows[i]);
                    }
                    LogMessage($"[INFO] Disponibles limitados a {dtDisponiblesFiltrado.Rows.Count} filas");
                }

                // ================================================================
                // ✅ GENERAR EXCELES COMO BYTE ARRAY
                // ================================================================
                byte[] excelCajones = null;
                byte[] excelDisponibles = null;

                if (hayResumen)
                {
                    LogMessage("[INFO] Generando Excel de Resumen (Productor/Ubicación)...");
                    excelCajones = GenerarExcelResumenEnMemoria(dtResumen, fecha);
                    LogMessage($"[OK] Excel de Resumen generado: {(excelCajones?.Length ?? 0) / 1024} KB");
                }

                if (hayDisponibles)
                {
                    LogMessage("[INFO] Generando Excel de Inventario Industrial (formato completo)...");
                    excelDisponibles = GenerarExcelDisponiblesEnMemoria(dtDisponiblesFiltrado, fecha);
                    LogMessage($"[OK] Excel de Inventario Industrial generado: {(excelDisponibles?.Length ?? 0) / 1024} KB");
                }

                // ================================================================
                // ✅ CREAR CORREO
                // ================================================================
                LogMessage("[INFO] Creando correo...");
                MailMessage correo = new MailMessage();
                correo.From = new MailAddress(remitente_email);

                foreach (var mail in destinatarios_email.Split(','))
                {
                    correo.To.Add(mail.Trim());
                }

                correo.Subject = $"📦 Reporte de Inventario - {fecha:dd/MM/yyyy}";
                correo.IsBodyHtml = true;

                string body = $@"
<html>
<body style='font-family: Arial, sans-serif; font-size: 14px; color: #333;'>
    <h2 style='color: #2c3e50;'>📦 Reporte de Inventario</h2>
    <p><b>Fecha de generación:</b> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
    <hr>
    <p><b>📊 Reportes adjuntos:</b></p>
    <ul>
        <li>📋 <b>Resumen de Cajones por Productor y Ubicación</b> - {(hayResumen ? dtResumen.Rows.Count : 0)} registros</li>
        <li>📦 <b>Inventario Industrial de Cajones Disponibles</b> - {(hayDisponibles ? (dtDisponiblesFiltrado?.Rows.Count ?? 0) : 0)} registros</li>
    </ul>
    <hr>
    <p style='color: #888; font-size: 12px;'>
        Este es un reporte automático generado por el sistema.<br>
        Favor de no responder a este correo.
    </p>
</body>
</html>";
                correo.Body = body;

                // ================================================================
                // ✅ ADJUNTAR EXCELES (CON MEMORYSTREAM ABIERTO)
                // ================================================================
                // ¡IMPORTANTE! NO usar using para estos streams, se cerrarán después de enviar el correo
                if (excelCajones != null && excelCajones.Length > 0)
                {
                    LogMessage($"[INFO] Adjuntando Excel Refrigeración: {excelCajones.Length / 1024} KB");
                    msCajones = new MemoryStream(excelCajones);
                    Attachment attachment1 = new Attachment(msCajones, $"Inventario_Refrigeracion_Rentada_{fecha:yyyyMMdd_HHmmss}.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    correo.Attachments.Add(attachment1);
                }

                if (excelDisponibles != null && excelDisponibles.Length > 0)
                {
                    LogMessage($"[INFO] Adjuntando Excel Disponibles: {excelDisponibles.Length / 1024} KB");
                    msDisponibles = new MemoryStream(excelDisponibles);
                    Attachment attachment2 = new Attachment(msDisponibles, $"Inventario_Industrial_{fecha:yyyyMMdd_HHmmss}.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    correo.Attachments.Add(attachment2);
                }

                // ================================================================
                // ✅ CONFIGURAR SMTP
                // ================================================================
                LogMessage($"[INFO] Configurando SMTP: {servidor_smtp}:{puerto_smtp}, SSL={ssl_check}");

                SmtpClient smtp = new SmtpClient(servidor_smtp, puerto_smtp);
                smtp.Credentials = new System.Net.NetworkCredential(remitente_email, password_email);
                smtp.EnableSsl = ssl_check;
                smtp.Timeout = 120000; // 120 segundos
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                // ================================================================
                // ✅ ENVIAR CORREO
                // ================================================================
                LogMessage("[INFO] Enviando correo...");
                smtp.Send(correo);
                LogMessage("[OK] Correo enviado exitosamente");

                // Liberar recursos
                correo.Dispose();
                smtp.Dispose();

                return true;
            }
            catch (SmtpException smtpEx)
            {
                LogMessage($"[ERROR SMTP] StatusCode: {smtpEx.StatusCode}");
                LogMessage($"[ERROR SMTP] Message: {smtpEx.Message}");
                LogMessage($"[ERROR SMTP] StackTrace: {smtpEx.StackTrace}");

                if (smtpEx.InnerException != null)
                {
                    LogMessage($"[ERROR SMTP] InnerException: {smtpEx.InnerException.Message}");
                }

                string errorMsg = "Error SMTP al enviar el correo:\n\n";
                errorMsg += $"Código: {smtpEx.StatusCode}\n";
                errorMsg += $"Mensaje: {smtpEx.Message}\n\n";

                if (smtpEx.StatusCode == SmtpStatusCode.GeneralFailure)
                {
                    errorMsg += "Posibles causas:\n";
                    errorMsg += "• El tamaño de los adjuntos excede el límite del servidor\n";
                    errorMsg += "• El servidor SMTP rechazó la conexión\n";
                    errorMsg += "• Las credenciales son incorrectas\n";
                    errorMsg += "• El puerto o SSL están mal configurados\n";
                    errorMsg += "• El servidor SMTP requiere autenticación adicional\n\n";
                    errorMsg += "Revise el archivo log_email_error.txt para más detalles.";
                }

                MessageBox.Show(errorMsg, "Error SMTP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                LogMessage($"[ERROR GENERAL] {ex.Message}");
                LogMessage($"[ERROR GENERAL] StackTrace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    LogMessage($"[ERROR GENERAL] InnerException: {ex.InnerException.Message}");
                }

                MessageBox.Show($"Error al enviar el correo:\n{ex.Message}",
                    "Error de envío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                // ================================================================
                // ✅ CERRAR LOS STREAMS DESPUÉS DE ENVIAR EL CORREO
                // ================================================================
                if (msCajones != null)
                {
                    try { msCajones.Close(); msCajones.Dispose(); } catch { }
                }
                if (msDisponibles != null)
                {
                    try { msDisponibles.Close(); msDisponibles.Dispose(); } catch { }
                }
                LogMessage("[INFO] Recursos liberados");
            }
        }

        // ================================================================
        // ✅ GENERAR EXCEL DE REFRIGERACIÓN RENTADA
        // ================================================================

        // ================================================================
        // ✅ GENERAR EXCEL DE RESUMEN DE CAJONES POR PRODUCTOR Y UBICACIÓN
        // ================================================================
        private byte[] GenerarExcelResumenEnMemoria(DataTable dt, DateTime fecha)
        {
            ExcelPackage.License.SetNonCommercialPersonal("AlmacenInventario");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("RESUMEN");

                // ===== TÍTULO =====
                worksheet.Cells["A1"].Value = "📊 RESUMEN DE CAJONES POR PRODUCTOR Y UBICACIÓN";
                worksheet.Cells["A1:D1"].Merge = true;
                worksheet.Cells["A1"].Style.Font.Size = 16;
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["A1"].Style.Font.Color.SetColor(System.Drawing.Color.White);
                worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 83, 141));
                worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Height = 35;

                // ===== SUBTÍTULO =====
                worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Temporada {fecha.Year}";
                worksheet.Cells["A2:D2"].Merge = true;
                worksheet.Cells["A2"].Style.Font.Size = 10;
                worksheet.Cells["A2"].Style.Font.Italic = true;
                worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Row(2).Height = 20;

                // ===== ENCABEZADOS =====
                string[] headers = { "Productor", "Ubicación", "Cajones (Saldo Actual)", "Última Entrada" };
                int rowHeader = 4;

                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = worksheet.Cells[rowHeader, i + 1];
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.Size = 11;
                    cell.Style.Font.Color.SetColor(System.Drawing.Color.White);
                    cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 102, 178));
                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    cell.Style.WrapText = true;
                }
                worksheet.Row(rowHeader).Height = 30;

                // ===== DATOS =====
                int rowData = rowHeader + 1;
                int totalCajones = 0;

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        string productor = row["productor"]?.ToString() ?? "";
                        string ubicacion = row["ubicacion"]?.ToString() ?? "";
                        int cajones = row["cajones_totales"] != DBNull.Value ? Convert.ToInt32(row["cajones_totales"]) : 0;
                        DateTime? fechaUltima = row["fecha_ultima_entrada"] != DBNull.Value
                            ? Convert.ToDateTime(row["fecha_ultima_entrada"])
                            : (DateTime?)null;

                        totalCajones += cajones;

                        // Productor
                        worksheet.Cells[rowData, 1].Value = productor;
                        worksheet.Cells[rowData, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        // Ubicación
                        worksheet.Cells[rowData, 2].Value = ubicacion;
                        worksheet.Cells[rowData, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        // Cajones
                        worksheet.Cells[rowData, 3].Value = cajones;
                        worksheet.Cells[rowData, 3].Style.Numberformat.Format = "#,##0";
                        worksheet.Cells[rowData, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells[rowData, 3].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        // Última entrada
                        if (fechaUltima.HasValue)
                        {
                            worksheet.Cells[rowData, 4].Value = fechaUltima.Value;
                            worksheet.Cells[rowData, 4].Style.Numberformat.Format = "dd/MM/yyyy";
                            worksheet.Cells[rowData, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        }
                        else
                        {
                            worksheet.Cells[rowData, 4].Value = "N/A";
                            worksheet.Cells[rowData, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        }
                        worksheet.Cells[rowData, 4].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        rowData++;
                    }
                }

                // ===== FILA DE TOTALES =====
                rowData++;

                worksheet.Cells[rowData, 1].Value = "TOTAL";
                worksheet.Cells[rowData, 1].Style.Font.Bold = true;
                worksheet.Cells[rowData, 1].Style.Font.Size = 12;
                worksheet.Cells[rowData, 2].Value = $"Registros: {dt?.Rows.Count ?? 0}";
                worksheet.Cells[rowData, 2].Style.Font.Bold = true;
                worksheet.Cells[rowData, 3].Value = totalCajones;
                worksheet.Cells[rowData, 3].Style.Font.Bold = true;
                worksheet.Cells[rowData, 3].Style.Font.Size = 12;
                worksheet.Cells[rowData, 3].Style.Numberformat.Format = "#,##0";
                worksheet.Cells[rowData, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Cells[rowData, 3].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[rowData, 3].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(255, 255, 200));

                for (int col = 1; col <= 4; col++)
                {
                    worksheet.Cells[rowData, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                }

                // ===== AJUSTAR COLUMNAS =====
                worksheet.Column(1).Width = 35;
                worksheet.Column(2).Width = 25;
                worksheet.Column(3).Width = 22;
                worksheet.Column(4).Width = 18;

                // ===== CONGELAR ENCABEZADO =====
                worksheet.View.FreezePanes(rowHeader + 1, 1);

                return package.GetAsByteArray();
            }
        }

        // ================================================================
        // ✅ GENERAR EXCEL DE CAJONES INDUSTRIAL DISPONIBLES
        // ================================================================
        private byte[] GenerarExcelDisponiblesEnMemoria(DataTable dt, DateTime fecha)
        {
            ExcelPackage.License.SetNonCommercialPersonal("AlmacenInventario");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("RESUMEN");

                // ============================================================
                // 📌 TÍTULO PRINCIPAL
                // ============================================================
                worksheet.Cells["A1"].Value = "📦 INVENTARIO DE CAJONES INDUSTRIAL";
                worksheet.Cells["A1:P1"].Merge = true;
                worksheet.Cells["A1"].Style.Font.Size = 18;
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["A1"].Style.Font.Color.SetColor(System.Drawing.Color.White);
                worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 83, 141));
                worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Height = 35;

                worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Usuario: Sistema Automático | Temporada {fecha.Year}";
                worksheet.Cells["A2:P2"].Merge = true;
                worksheet.Cells["A2"].Style.Font.Size = 10;
                worksheet.Cells["A2"].Style.Font.Italic = true;
                worksheet.Row(2).Height = 20;

                // ============================================================
                // 📊 CALCULAR TOTALES DESDE EL DETALLE
                // ============================================================
                int totalPendiente = 0, totalRojo = 0, totalAmarillo = 0, totalVerde = 0, totalSinAnalisis = 0;
                int totalGrande = 0, totalMixta = 0, totalChica = 0, totalCanica = 0;
                int totalMerma = 0;
                int totalGeneral = 0;

                foreach (DataRow dr in dt.Rows)
                {
                    string tipo = dr["tipo"].ToString();

                    if (tipo == "ENTRADA")
                    {
                        string semaforo = dr["semaforo"]?.ToString()?.ToUpper() ?? "";
                        int grandeVal = dr["grande"] != DBNull.Value ? Convert.ToInt32(dr["grande"]) : 0;
                        int mixtaVal = dr["mixta"] != DBNull.Value ? Convert.ToInt32(dr["mixta"]) : 0;
                        int chicaVal = dr["chica"] != DBNull.Value ? Convert.ToInt32(dr["chica"]) : 0;
                        int canicaVal = dr["canica"] != DBNull.Value ? Convert.ToInt32(dr["canica"]) : 0;
                        int mermaVal = dr["merma"] != DBNull.Value ? Convert.ToInt32(dr["merma"]) : 0;

                        // Semáforos (usando los cajones restantes sumados)
                        int cajones = grandeVal + mixtaVal + chicaVal + canicaVal;

                        if (semaforo.Contains("ROJO")) totalRojo += cajones;
                        else if (semaforo.Contains("AMARILLO")) totalAmarillo += cajones;
                        else if (semaforo.Contains("VERDE")) totalVerde += cajones;
                        else if (semaforo.Contains("SIN ANÁLISIS") || semaforo.Contains("SIN ANALISIS")) totalSinAnalisis += cajones;
                        else totalPendiente += cajones;

                        totalGrande += grandeVal;
                        totalMixta += mixtaVal;
                        totalChica += chicaVal;
                        totalCanica += canicaVal;
                        totalMerma += mermaVal;
                    }
                    else if (tipo == "MERMA")
                    {
                        int mermaVal = dr["merma"] != DBNull.Value ? Convert.ToInt32(dr["merma"]) : 0;
                        totalMerma += mermaVal;
                    }
                }

                totalGeneral = totalGrande + totalMixta + totalChica + totalCanica + totalMerma;

                // ============================================================
                // 📊 SEMÁFOROS
                // ============================================================
                int rowResumen = 4;

                string[] semaforos = { "PENDIENTE", "ROJO", "AMARILLO", "VERDE", "SIN ANÁLISIS" };
                int[] valoresSemaforos = { totalPendiente, totalRojo, totalAmarillo, totalVerde, totalSinAnalisis };
                System.Drawing.Color[] coloresSemaforos = {
            System.Drawing.Color.FromArgb(255, 255, 200),
            System.Drawing.Color.FromArgb(255, 200, 200),
            System.Drawing.Color.FromArgb(255, 255, 180),
            System.Drawing.Color.FromArgb(200, 255, 200),
            System.Drawing.Color.FromArgb(220, 220, 220)
        };

                for (int i = 0; i < semaforos.Length; i++)
                {
                    int col = i + 1;
                    worksheet.Cells[rowResumen, col].Value = semaforos[i];
                    worksheet.Cells[rowResumen, col].Style.Font.Bold = true;
                    worksheet.Cells[rowResumen, col].Style.Font.Size = 10;
                    worksheet.Cells[rowResumen, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[rowResumen, col].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 174, 219));
                    worksheet.Cells[rowResumen, col].Style.Font.Color.SetColor(System.Drawing.Color.White);
                    worksheet.Cells[rowResumen, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[rowResumen, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    worksheet.Cells[rowResumen + 1, col].Value = valoresSemaforos[i];
                    worksheet.Cells[rowResumen + 1, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[rowResumen + 1, col].Style.Fill.BackgroundColor.SetColor(coloresSemaforos[i]);
                    worksheet.Cells[rowResumen + 1, col].Style.Font.Bold = true;
                    worksheet.Cells[rowResumen + 1, col].Style.Font.Size = 12;
                    worksheet.Cells[rowResumen + 1, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[rowResumen + 1, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    worksheet.Cells[rowResumen + 1, col].Style.Numberformat.Format = "#,##0";
                }

                // ============================================================
                // 📊 TAMAÑOS
                // ============================================================
                string[] tamanios = { "GRANDE", "MIXTA", "CHICA", "CANICA", "MERMA", "TOTAL" };
                int[] valoresTamanios = { totalGrande, totalMixta, totalChica, totalCanica, totalMerma, totalGeneral };

                for (int i = 0; i < tamanios.Length; i++)
                {
                    int col = i + 6;
                    worksheet.Cells[rowResumen, col].Value = tamanios[i];
                    worksheet.Cells[rowResumen, col].Style.Font.Bold = true;
                    worksheet.Cells[rowResumen, col].Style.Font.Size = 10;
                    worksheet.Cells[rowResumen, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[rowResumen, col].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 174, 219));
                    worksheet.Cells[rowResumen, col].Style.Font.Color.SetColor(System.Drawing.Color.White);
                    worksheet.Cells[rowResumen, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[rowResumen, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    worksheet.Cells[rowResumen + 1, col].Value = valoresTamanios[i];
                    worksheet.Cells[rowResumen + 1, col].Style.Font.Bold = true;
                    worksheet.Cells[rowResumen + 1, col].Style.Font.Size = 12;

                    if (tamanios[i] == "MERMA")
                        worksheet.Cells[rowResumen + 1, col].Style.Font.Color.SetColor(System.Drawing.Color.DarkRed);
                    else if (tamanios[i] == "TOTAL")
                        worksheet.Cells[rowResumen + 1, col].Style.Font.Color.SetColor(System.Drawing.Color.DarkBlue);

                    worksheet.Cells[rowResumen + 1, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[rowResumen + 1, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    worksheet.Cells[rowResumen + 1, col].Style.Numberformat.Format = "#,##0";
                }

                // ============================================================
                // 📋 TABLA DETALLADA
                // ============================================================
                int startRow = rowResumen + 4;

                string[] headers = { "Tipo", "Tiempo en Planta", "Lote", "Fecha Movimiento", "Productor",
            "Logo", "Entrada Inicial",
            "GRANDE", "MIXTA", "CHICA", "CANICA", "MERMA",
            "Semáforo", "Descripción", "Uso", "Costo" };

                for (int i = 0; i < headers.Length; i++)
                {
                    int col = i + 1;
                    worksheet.Cells[startRow, col].Value = headers[i];
                    worksheet.Cells[startRow, col].Style.Font.Bold = true;
                    worksheet.Cells[startRow, col].Style.Font.Size = 11;
                    worksheet.Cells[startRow, col].Style.Font.Color.SetColor(System.Drawing.Color.White);
                    worksheet.Cells[startRow, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[startRow, col].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 102, 178));
                    worksheet.Cells[startRow, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[startRow, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                }
                worksheet.Row(startRow).Height = 30;

                int row = startRow + 1;

                foreach (DataRow dr in dt.Rows)
                {
                    string tipo = dr["tipo"].ToString();
                    int entradaInicialVal = 0;
                    int grandeVal = 0, mixtaVal = 0, chicaVal = 0, canicaVal = 0, mermaValRow = 0;
                    decimal costoVal = 0;

                    if (tipo == "ENTRADA")
                    {
                        entradaInicialVal = dr["entrada_inicial"] != DBNull.Value ? Convert.ToInt32(dr["entrada_inicial"]) : 0;
                        grandeVal = dr["grande"] != DBNull.Value ? Convert.ToInt32(dr["grande"]) : 0;
                        mixtaVal = dr["mixta"] != DBNull.Value ? Convert.ToInt32(dr["mixta"]) : 0;
                        chicaVal = dr["chica"] != DBNull.Value ? Convert.ToInt32(dr["chica"]) : 0;
                        canicaVal = dr["canica"] != DBNull.Value ? Convert.ToInt32(dr["canica"]) : 0;
                        mermaValRow = dr["merma"] != DBNull.Value ? Convert.ToInt32(dr["merma"]) : 0;
                        costoVal = dr["costo"] != DBNull.Value ? Convert.ToDecimal(dr["costo"]) : 0;
                    }
                    else if (tipo == "SALIDA")
                    {
                        entradaInicialVal = dr["entrada_inicial"] != DBNull.Value ? Convert.ToInt32(dr["entrada_inicial"]) : 0;
                        grandeVal = dr["grande"] != DBNull.Value ? Convert.ToInt32(dr["grande"]) : 0;
                        mixtaVal = dr["mixta"] != DBNull.Value ? Convert.ToInt32(dr["mixta"]) : 0;
                        chicaVal = dr["chica"] != DBNull.Value ? Convert.ToInt32(dr["chica"]) : 0;
                        canicaVal = dr["canica"] != DBNull.Value ? Convert.ToInt32(dr["canica"]) : 0;
                        costoVal = dr["costo"] != DBNull.Value ? Convert.ToDecimal(dr["costo"]) : 0;
                    }
                    else if (tipo == "MERMA")
                    {
                        mermaValRow = dr["merma"] != DBNull.Value ? Convert.ToInt32(dr["merma"]) : 0;
                        costoVal = dr["costo"] != DBNull.Value ? Convert.ToDecimal(dr["costo"]) : 0;
                    }

                    // Columna 1: Tipo
                    worksheet.Cells[row, 1].Value = tipo;
                    worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[row, 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    // Columna 2: Tiempo en Planta
                    worksheet.Cells[row, 2].Value = dr["tiempo_anaquel"]?.ToString() ?? "";
                    worksheet.Cells[row, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    // Columna 3: Lote
                    string loteTexto = dr["lote"]?.ToString() ?? "";
                    if (int.TryParse(loteTexto, out int loteNumero))
                    {
                        worksheet.Cells[row, 3].Value = loteNumero;
                        worksheet.Cells[row, 3].Style.Numberformat.Format = "0";
                    }
                    else
                    {
                        worksheet.Cells[row, 3].Value = loteTexto;
                    }
                    worksheet.Cells[row, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[row, 3].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    // Columna 4: Fecha Movimiento
                    if (DateTime.TryParse(dr["fecha_movimiento"]?.ToString(), out DateTime fechaMovimiento))
                    {
                        worksheet.Cells[row, 4].Value = fechaMovimiento;
                        worksheet.Cells[row, 4].Style.Numberformat.Format = "dd/MM/yyyy";
                        worksheet.Cells[row, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }
                    else
                    {
                        worksheet.Cells[row, 4].Value = dr["fecha_movimiento"]?.ToString() ?? "";
                    }
                    worksheet.Cells[row, 4].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    // Columna 5: Productor
                    worksheet.Cells[row, 5].Value = dr["productor"]?.ToString() ?? "";
                    worksheet.Cells[row, 5].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    // Columna 6: Logo
                    worksheet.Cells[row, 6].Value = dr["logo"] != DBNull.Value ? dr["logo"].ToString() : "";
                    worksheet.Cells[row, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[row, 6].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    // Columna 7: Entrada Inicial
                    worksheet.Cells[row, 7].Value = entradaInicialVal;
                    worksheet.Cells[row, 7].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[row, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[row, 7].Style.Font.Bold = true;
                    worksheet.Cells[row, 7].Style.Font.Color.SetColor(System.Drawing.Color.DarkBlue);
                    worksheet.Cells[row, 7].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    // Columnas 8-12
                    int[] valores = { grandeVal, mixtaVal, chicaVal, canicaVal, mermaValRow };
                    for (int col = 8; col <= 12; col++)
                    {
                        int idx = col - 8;
                        worksheet.Cells[row, col].Value = valores[idx];
                        worksheet.Cells[row, col].Style.Numberformat.Format = "#,##0";
                        worksheet.Cells[row, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        if (col == 12 && valores[idx] > 0)
                        {
                            worksheet.Cells[row, col].Style.Font.Color.SetColor(System.Drawing.Color.DarkRed);
                            worksheet.Cells[row, col].Style.Font.Bold = true;
                        }
                    }

                    // Columna 13: Semáforo
                    worksheet.Cells[row, 13].Value = dr["semaforo"]?.ToString() ?? "";
                    worksheet.Cells[row, 13].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[row, 13].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    // Columna 14: Descripción
                    worksheet.Cells[row, 14].Value = dr["descripcion"] != DBNull.Value ? dr["descripcion"].ToString() : "";
                    worksheet.Cells[row, 14].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    // Columna 15: Uso
                    worksheet.Cells[row, 15].Value = dr["uso"] != DBNull.Value ? dr["uso"].ToString() : "";
                    worksheet.Cells[row, 15].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    // Columna 16: Costo
                    worksheet.Cells[row, 16].Value = costoVal;
                    worksheet.Cells[row, 16].Style.Numberformat.Format = "$#,##0.00";
                    worksheet.Cells[row, 16].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    worksheet.Cells[row, 16].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    row++;
                    
                }

                worksheet.Cells.AutoFitColumns();

                return package.GetAsByteArray();
            }
        }
    }
}