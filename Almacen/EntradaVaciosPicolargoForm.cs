using MetroFramework;
using MetroFramework.Controls;
using MetroFramework.Forms;
using Npgsql;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Almacen
{
    public partial class EntradaVaciosPicolargoForm : MetroForm
    {
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private DataTable dtMovimientos;

        public EntradaVaciosPicolargoForm(
            int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();

            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            ConfigurarFormulario();
            CargarMovimientos();
        }

        // ================================================================
        // CONFIGURACIÓN
        // ================================================================
        private void ConfigurarFormulario()
        {
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "📥 Entrada de Cajones Vacíos Picolargo (Industrial)";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterParent;

            // Configurar grid
            gridMovimientos.AutoGenerateColumns = false;
            gridMovimientos.AllowUserToAddRows = false;
            gridMovimientos.AllowUserToDeleteRows = false;
            gridMovimientos.ReadOnly = true;
            gridMovimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridMovimientos.MultiSelect = false;
            gridMovimientos.RowHeadersVisible = false;
            gridMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridMovimientos.ColumnHeadersHeight = 40;

            ConfigurarColumnasGrid();
        }

        private void ConfigurarColumnasGrid()
        {
            gridMovimientos.Columns.Clear();

            var columns = new (string name, string header, string property, int fillWeight, bool visible)[]
            {
                ("id_entrada",        "ID",            "id_entrada",        1,  false),
                ("folio",             "Folio",         "folio",             8,  true),
                ("fecha_entrada",     "Fecha",         "fecha_entrada",     10, true),
                ("productor",         "Productor",     "productor",         20, true),
                ("procedencia",       "Procedencia",   "procedencia",       14, true),
                ("chofer",            "Chofer",        "chofer",            14, true),
                ("num_logos",         "Logos",         "num_logos",         7,  true),
                ("total_cajones",     "Total Cajones", "total_cajones",     10, true),
                ("logos",             "Detalle Logos", "logos",             25, true),
                ("observaciones",     "Observaciones", "observaciones",     20, true)
            };

            foreach (var col in columns)
            {
                var column = new DataGridViewTextBoxColumn
                {
                    Name = col.name,
                    HeaderText = col.header,
                    DataPropertyName = col.property,
                    FillWeight = col.fillWeight,
                    Visible = col.visible
                };

                if (col.name == "fecha_entrada")
                    column.DefaultCellStyle.Format = "dd/MM/yyyy";

                if (col.name == "total_cajones" || col.name == "num_logos")
                {
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    column.DefaultCellStyle.Format = "N0";
                }

                gridMovimientos.Columns.Add(column);
            }
        }

        // ================================================================
        // CARGA DE MOVIMIENTOS
        // ================================================================
        private void CargarMovimientos()
        {
            try
            {
                string query = @"
                    SELECT id_entrada, folio, fecha_entrada, productor,
                           procedencia, chofer, num_logos, total_cajones,
                           logos, observaciones
                    FROM v_entradas_vacios_picolargo
                    ORDER BY fecha_entrada DESC, id_entrada DESC";

                dtMovimientos = dbHelper.ExecuteSelectQuery(query);

                if (dtMovimientos != null)
                {
                    gridMovimientos.DataSource = dtMovimientos;
                }
                else
                {
                    gridMovimientos.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this,
                    $"Error al cargar movimientos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // NUEVO
        // ================================================================
        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            using (var frm = new EntradaVaciosPicolargoEditForm(
             idUsuarioActual, nombreUsuarioActual, connectionString, 0))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    CargarMovimientos();
                }
            }
        }

        // ================================================================
        // EDITAR
        // ================================================================
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (gridMovimientos.SelectedRows.Count == 0)
            {
                MetroMessageBox.Show(this, "Seleccione un movimiento para editar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var drv = (DataRowView)gridMovimientos.SelectedRows[0].DataBoundItem;
            int idEntrada = Convert.ToInt32(drv["id_entrada"]);

            using (var frm = new EntradaVaciosPicolargoEditForm(
                idUsuarioActual, nombreUsuarioActual, connectionString, idEntrada))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    CargarMovimientos();
                }
            }
        }

        // ================================================================
        // ELIMINAR (soft delete)
        // ================================================================
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (gridMovimientos.SelectedRows.Count == 0)
            {
                MetroMessageBox.Show(this, "Seleccione un movimiento para eliminar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var drv = (DataRowView)gridMovimientos.SelectedRows[0].DataBoundItem;
            int idEntrada = Convert.ToInt32(drv["id_entrada"]);
            string folio = drv["folio"].ToString();
            int totalCajones = Convert.ToInt32(drv["total_cajones"]);

            if (MetroMessageBox.Show(this,
                $"¿Eliminar el movimiento?\n\n" +
                $"Folio: {folio}\n" +
                $"Total cajones: {totalCajones:N0}\n\n" +
                "⚠️ Se descontarán del stock y se devolverá el adeudo al productor.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                // El trigger se encarga de restar del stock al borrar el detalle
                // (por CASCADE al borrar la cabecera). Pero como queremos soft delete,
                // primero restamos manualmente y luego marcamos inactivo.

                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    using (var tx = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1) Restar cantidades del stock (una por logo)
                            string qDet = @"
                                SELECT id_cajon_vacio, cantidad_cajones
                                FROM entradas_vacios_picolargo_detalle
                                WHERE id_entrada = @id";
                            using (var cmdDet = new NpgsqlCommand(qDet, conn, tx))
                            {
                                cmdDet.Parameters.AddWithValue("@id", idEntrada);
                                using (var reader = cmdDet.ExecuteReader())
                                {
                                    var lista = new List<(int idCajon, int cantidad)>();
                                    while (reader.Read())
                                    {
                                        lista.Add((
                                            reader.GetInt32(0),
                                            reader.GetInt32(1)
                                        ));
                                    }
                                    reader.Close();

                                    foreach (var (idCajon, cantidad) in lista)
                                    {
                                        string qUpd = @"
                                            UPDATE inventario_cajones_vacios_picolargo
                                            SET cantidad = GREATEST(cantidad - @cant, 0),
                                                fecha_actualizacion = NOW()
                                            WHERE id_cajon_vacio = @idCajon";
                                        using (var cmdUpd = new NpgsqlCommand(qUpd, conn, tx))
                                        {
                                            cmdUpd.Parameters.AddWithValue("@cant", cantidad);
                                            cmdUpd.Parameters.AddWithValue("@idCajon", idCajon);
                                            cmdUpd.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }

                            // 2) Soft delete cabecera
                            string qDelete = @"
                                UPDATE entradas_vacios_picolargo
                                SET activo = false,
                                    eliminado_por = @usr,
                                    fecha_eliminacion = NOW()
                                WHERE id_entrada = @id";
                            using (var cmd = new NpgsqlCommand(qDelete, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@usr", idUsuarioActual);
                                cmd.Parameters.AddWithValue("@id", idEntrada);
                                cmd.ExecuteNonQuery();
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                MetroMessageBox.Show(this, "✅ Movimiento eliminado correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarMovimientos();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // VER DETALLE
        // ================================================================
        private void BtnVerDetalle_Click(object sender, EventArgs e)
        {
            if (gridMovimientos.SelectedRows.Count == 0)
            {
                MetroMessageBox.Show(this, "Seleccione un movimiento.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var drv = (DataRowView)gridMovimientos.SelectedRows[0].DataBoundItem;
            int idEntrada = Convert.ToInt32(drv["id_entrada"]);
            string folio = drv["folio"].ToString();

            string qDet = @"
                SELECT d.logo, d.cantidad_cajones
                FROM entradas_vacios_picolargo_detalle d
                WHERE d.id_entrada = @id
                ORDER BY d.logo";

            DataTable dtDet = dbHelper.ExecuteSelectQuery(qDet,
                new[] { new NpgsqlParameter("@id", idEntrada) });

            if (dtDet == null || dtDet.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "El movimiento no tiene detalle.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string detalle = $"📋 Detalle del movimiento #{folio}\n\n";
            int total = 0;
            foreach (DataRow r in dtDet.Rows)
            {
                int cant = Convert.ToInt32(r["cantidad_cajones"]);
                total += cant;
                detalle += $"• {r["logo"]}: {cant:N0} cajones\n";
            }
            detalle += $"\n─────────────\nTotal: {total:N0} cajones";

            MessageBox.Show(detalle, "Detalle",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ================================================================
        // BUSCAR
        // ================================================================
        private void TxtBuscarGrid_TextChanged(object sender, EventArgs e)
        {
            if (dtMovimientos == null) return;

            string filtro = txtBuscarGrid.Text.Trim();
            if (string.IsNullOrEmpty(filtro))
            {
                dtMovimientos.DefaultView.RowFilter = "";
            }
            else
            {
                string f = filtro.Replace("'", "''");
                dtMovimientos.DefaultView.RowFilter =
                    $"folio LIKE '%{f}%' OR productor LIKE '%{f}%' OR " +
                    $"procedencia LIKE '%{f}%' OR chofer LIKE '%{f}%' OR " +
                    $"logos LIKE '%{f}%' OR observaciones LIKE '%{f}%'";
            }
            gridMovimientos.Refresh();
        }

        // ================================================================
        // LIMPIAR FILTROS
        // ================================================================
        private void BtnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            txtBuscarGrid.Text = "";
            if (dtMovimientos != null)
                dtMovimientos.DefaultView.RowFilter = "";
            gridMovimientos.Refresh();
        }

        // ================================================================
        // EXPORTAR EXCEL
        // ================================================================
        private void BtnExportarExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridMovimientos.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this, "No hay datos para exportar.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel|*.xlsx";
                    sfd.FileName = $"Entradas_Vacios_Picolargo_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    ExcelPackage.License.SetNonCommercialPersonal("AlmacenExport");

                    using (var pkg = new ExcelPackage())
                    {
                        var ws = pkg.Workbook.Worksheets.Add("Entradas Vacíos");

                        ws.Cells["A1"].Value = "📥 ENTRADAS DE CAJONES VACÍOS PICOLARGO";
                        ws.Cells["A1:J1"].Merge = true;
                        ws.Cells["A1"].Style.Font.Size = 16;
                        ws.Cells["A1"].Style.Font.Bold = true;
                        ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        ws.Row(1).Height = 30;

                        ws.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm} | Usuario: {nombreUsuarioActual}";
                        ws.Cells["A2:J2"].Merge = true;
                        ws.Cells["A2"].Style.Font.Italic = true;

                        string[] headers = { "Folio", "Fecha", "Productor", "Procedencia",
                                             "Chofer", "Logos", "Total Cajones",
                                             "Detalle Logos", "Observaciones" };

                        for (int i = 0; i < headers.Length; i++)
                        {
                            var cell = ws.Cells[4, i + 1];
                            cell.Value = headers[i];
                            cell.Style.Font.Bold = true;
                            cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 102, 178));
                            cell.Style.Font.Color.SetColor(Color.White);
                            cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        }

                        DataTable dt = (DataTable)gridMovimientos.DataSource;
                        int row = 5;
                        foreach (DataRow dr in dt.Rows)
                        {
                            ws.Cells[row, 1].Value = dr["folio"].ToString();
                            ws.Cells[row, 2].Value = Convert.ToDateTime(dr["fecha_entrada"]).ToString("dd/MM/yyyy");
                            ws.Cells[row, 3].Value = dr["productor"].ToString();
                            ws.Cells[row, 4].Value = dr["procedencia"]?.ToString() ?? "";
                            ws.Cells[row, 5].Value = dr["chofer"]?.ToString() ?? "";
                            ws.Cells[row, 6].Value = dr["num_logos"] != DBNull.Value ? Convert.ToInt32(dr["num_logos"]) : 0;
                            ws.Cells[row, 7].Value = dr["total_cajones"] != DBNull.Value ? Convert.ToInt32(dr["total_cajones"]) : 0;
                            ws.Cells[row, 8].Value = dr["logos"]?.ToString() ?? "";
                            ws.Cells[row, 9].Value = dr["observaciones"]?.ToString() ?? "";
                            row++;
                        }

                        ws.Cells.AutoFitColumns();
                        pkg.SaveAs(new FileInfo(sfd.FileName));
                    }

                    MetroMessageBox.Show(this, "✅ Exportado correctamente.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al exportar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}