using System;
using System.Data;
using System.IO;
using System.Net.Mail;
using System.Windows.Forms;
using OfficeOpenXml;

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
            servidor_smtp = Properties.Settings.Default.ServerSMTP;
            puerto_smtp = Properties.Settings.Default.PuertoSMTP;
            remitente_email = Properties.Settings.Default.RemitenteEMail;
            password_email = Properties.Settings.Default.PasswordEmail;
            destinatarios_email = Properties.Settings.Default.DestinatariosEmail;
            ssl_check = Properties.Settings.Default.SSLCheck;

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
        public bool EnviarExcelPorCorreo(DataTable dtInventarioCajones, DataTable dtCajonesDisponibles, DateTime fecha)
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
                bool hayCajones = dtInventarioCajones != null && dtInventarioCajones.Rows.Count > 0;
                bool hayDisponibles = dtCajonesDisponibles != null && dtCajonesDisponibles.Rows.Count > 0;

                LogMessage($"[INFO] hayCajones={hayCajones} ({dtInventarioCajones?.Rows.Count ?? 0} filas), hayDisponibles={hayDisponibles} ({dtCajonesDisponibles?.Rows.Count ?? 0} filas)");

                if (!hayCajones && !hayDisponibles)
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

                if (hayCajones)
                {
                    LogMessage("[INFO] Generando Excel de Refrigeración Rentada...");
                    excelCajones = GenerarExcelCajonesEnMemoria(dtInventarioCajones, fecha);
                    LogMessage($"[OK] Excel de Refrigeración generado: {(excelCajones?.Length ?? 0) / 1024} KB");
                }

                if (hayDisponibles)
                {
                    LogMessage("[INFO] Generando Excel de Cajones Disponibles...");
                    excelDisponibles = GenerarExcelDisponiblesEnMemoria(dtDisponiblesFiltrado, fecha);
                    LogMessage($"[OK] Excel de Disponibles generado: {(excelDisponibles?.Length ?? 0) / 1024} KB");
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
        <li>📦 <b>Inventario de Cajones de Refrigeración Rentada</b> - {(hayCajones ? dtInventarioCajones.Rows.Count : 0)} movimientos</li>
        <li>📋 <b>Cajones Disponibles por Productor</b> - {(hayDisponibles ? (dtDisponiblesFiltrado?.Rows.Count ?? 0) : 0)} registros</li>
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
                    Attachment attachment2 = new Attachment(msDisponibles, $"Cajones_Disponibles_{fecha:yyyyMMdd_HHmmss}.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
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

        private byte[] GenerarExcelCajonesEnMemoria(DataTable dt, DateTime fecha)
        {
            ExcelPackage.License.SetNonCommercialPersonal("AlmacenInventario");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("INVENTARIO");

                worksheet.Cells["A1"].Value = $"📦 INVENTARIO DE CAJONES DE REFRIGERACIÓN RENTADA";
                worksheet.Cells["A1:O1"].Merge = true;
                worksheet.Cells["A1"].Style.Font.Size = 16;
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["A1"].Style.Font.Color.SetColor(System.Drawing.Color.White);
                worksheet.Cells["A1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 83, 141));
                worksheet.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Height = 35;

                worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                worksheet.Cells["A2:O2"].Merge = true;
                worksheet.Cells["A2"].Style.Font.Size = 10;
                worksheet.Cells["A2"].Style.Font.Italic = true;
                worksheet.Row(2).Height = 20;

                string[] headers = {
                    "Fecha", "Folio", "Productor", "Logo", "Tipo",
                    "Tipo Carga", "Movimiento", "Cantidad", "Tipo Cajón",
                    "Destino", "Procedencia", "Chofer", "Observaciones", "Registro"
                };

                string[] properties = {
                    "fecha", "folio", "productor", "logo", "tipo_almacenamiento",
                    "tipo_carga", "movimiento_descripcion", "cantidad", "tipo_cajon",
                    "destino", "procedencia", "chofer", "observaciones", "fecha_registro"
                };

                int rowHeader = 4;
                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = worksheet.Cells[rowHeader, i + 1];
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.Size = 10;
                    cell.Style.Font.Color.SetColor(System.Drawing.Color.White);
                    cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 102, 178));
                    cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    cell.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    cell.Style.WrapText = true;
                }
                worksheet.Row(rowHeader).Height = 30;

                int rowData = rowHeader + 1;
                if (dt != null && dt.Columns.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        for (int i = 0; i < properties.Length; i++)
                        {
                            var cell = worksheet.Cells[rowData, i + 1];
                            object value = row[properties[i]];

                            if (value != null && value != DBNull.Value)
                            {
                                if (i == 0 && value is DateTime)
                                {
                                    cell.Value = Convert.ToDateTime(value);
                                    cell.Style.Numberformat.Format = "dd/MM/yyyy";
                                    cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                }
                                else if (i == 13 && value is DateTime)
                                {
                                    cell.Value = Convert.ToDateTime(value);
                                    cell.Style.Numberformat.Format = "dd/MM/yyyy HH:mm";
                                    cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                }
                                else if (i == 7 && (value is int || value is decimal || value is double))
                                {
                                    cell.Value = Convert.ToDecimal(value);
                                    cell.Style.Numberformat.Format = "#,##0";
                                    cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                }
                                else
                                {
                                    cell.Value = value.ToString();
                                }
                            }
                            cell.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                        }
                        rowData++;
                    }
                }

                worksheet.Cells.AutoFitColumns();
                worksheet.View.FreezePanes(rowHeader + 1, 1);

                return package.GetAsByteArray();
            }
        }

        // ================================================================
        // ✅ GENERAR EXCEL DE CAJONES DISPONIBLES
        // ================================================================

        private byte[] GenerarExcelDisponiblesEnMemoria(DataTable dt, DateTime fecha)
        {
            ExcelPackage.License.SetNonCommercialPersonal("AlmacenInventario");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Cajones Disponibles");

                worksheet.Cells["A1"].Value = $"📦 CAJONES DISPONIBLES POR PRODUCTOR";
                worksheet.Cells["A1:F1"].Merge = true;
                worksheet.Cells["A1"].Style.Font.Size = 16;
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["A1"].Style.Font.Color.SetColor(System.Drawing.Color.White);
                worksheet.Cells["A1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 83, 141));
                worksheet.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Height = 35;

                worksheet.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                worksheet.Cells["A2:F2"].Merge = true;
                worksheet.Cells["A2"].Style.Font.Size = 10;
                worksheet.Cells["A2"].Style.Font.Italic = true;
                worksheet.Row(2).Height = 20;

                int rowHeader = 4;
                string[] headers = { "Productor", "Lote", "Cajones Disponibles", "Semáforo", "Recomendación de Uso", "Fecha Entrada" };
                string[] columnNames = { "productor", "lote", "restante", "semaforo", "sugerencia_produccion", "fecha_entrada" };

                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = worksheet.Cells[rowHeader, i + 1];
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.Size = 10;
                    cell.Style.Font.Color.SetColor(System.Drawing.Color.White);
                    cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 102, 178));
                    cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    cell.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                }
                worksheet.Row(rowHeader).Height = 30;

                int rowData = rowHeader + 1;
                int totalRestante = 0;

                if (dt != null && dt.Columns.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        string productor = row["productor"]?.ToString() ?? "";
                        if (productor.Contains("📭 Sin cajones disponibles") || string.IsNullOrEmpty(productor))
                            continue;

                        for (int i = 0; i < columnNames.Length; i++)
                        {
                            var cell = worksheet.Cells[rowData, i + 1];
                            object value = row[columnNames[i]];

                            if (columnNames[i] == "fecha_entrada")
                            {
                                if (value != DBNull.Value && value != null)
                                {
                                    if (DateTime.TryParse(value.ToString(), out DateTime fechaRow))
                                    {
                                        cell.Value = fechaRow;
                                        cell.Style.Numberformat.Format = "dd/MM/yyyy";
                                    }
                                    else
                                    {
                                        cell.Value = value.ToString();
                                    }
                                }
                                cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            }
                            else if (columnNames[i] == "restante")
                            {
                                if (value != DBNull.Value && value != null)
                                {
                                    int cajones = Convert.ToInt32(value);
                                    cell.Value = cajones;
                                    cell.Style.Numberformat.Format = "#,##0";
                                    cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                    cell.Style.Font.Bold = true;
                                    totalRestante += cajones;
                                }
                            }
                            else if (columnNames[i] == "semaforo")
                            {
                                string semaforo = value?.ToString()?.ToUpper() ?? "";
                                cell.Value = value?.ToString() ?? "";
                                cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                                if (semaforo.Contains("ROJO"))
                                {
                                    cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                    cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(255, 200, 200));
                                    cell.Style.Font.Color.SetColor(System.Drawing.Color.DarkRed);
                                    cell.Style.Font.Bold = true;
                                }
                                else if (semaforo.Contains("NARANJA"))
                                {
                                    cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                    cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(255, 230, 200));
                                    cell.Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(200, 100, 0));
                                    cell.Style.Font.Bold = true;
                                }
                                else if (semaforo.Contains("AMARILLO"))
                                {
                                    cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                    cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(255, 255, 200));
                                    cell.Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(184, 134, 11));
                                }
                                else if (semaforo.Contains("EN ESPERA") || semaforo.Contains("ESPERA"))
                                {
                                    cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                    cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(200, 200, 255));
                                    cell.Style.Font.Color.SetColor(System.Drawing.Color.DarkBlue);
                                    cell.Style.Font.Italic = true;
                                }
                                else
                                {
                                    cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                    cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(200, 255, 200));
                                    cell.Style.Font.Color.SetColor(System.Drawing.Color.DarkGreen);
                                    cell.Style.Font.Bold = true;
                                }
                            }
                            else
                            {
                                cell.Value = value?.ToString() ?? "";
                                cell.Style.HorizontalAlignment = (i == 2) ? OfficeOpenXml.Style.ExcelHorizontalAlignment.Center : OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                            }

                            cell.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                        }
                        rowData++;
                    }
                }

                int rowFooter = rowData + 2;
                if (totalRestante > 0)
                {
                    worksheet.Cells[$"A{rowFooter}"].Value = "📊 RESUMEN GENERAL";
                    worksheet.Cells[$"A{rowFooter}:F{rowFooter}"].Merge = true;
                    worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;
                    worksheet.Cells[$"A{rowFooter}"].Style.Font.Size = 14;
                    worksheet.Cells[$"A{rowFooter}"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    worksheet.Cells[$"A{rowFooter}"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(255, 235, 156));

                    rowFooter++;
                    worksheet.Cells[$"A{rowFooter}"].Value = $"Total cajones disponibles: {totalRestante:N0}";
                    worksheet.Cells[$"A{rowFooter}:F{rowFooter}"].Merge = true;
                    worksheet.Cells[$"A{rowFooter}"].Style.Font.Bold = true;
                    worksheet.Cells[$"A{rowFooter}"].Style.Font.Size = 12;
                    worksheet.Cells[$"A{rowFooter}"].Style.Font.Color.SetColor(System.Drawing.Color.DarkGreen);
                }

                worksheet.Cells.AutoFitColumns();
                worksheet.View.FreezePanes(rowHeader + 1, 1);

                return package.GetAsByteArray();
            }
        }
    }
}