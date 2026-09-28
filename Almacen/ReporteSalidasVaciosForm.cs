using MetroFramework;
using MetroFramework.Forms;
using Npgsql;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Almacen
{
    public partial class ReporteSalidasVaciosForm : MetroForm
    {
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;
        private DataTable dtMovimientos;

        public ReporteSalidasVaciosForm(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            this.StartPosition = FormStartPosition.CenterParent;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "📊 Reporte de Salidas de Cajones Vacíos";
        }

        private void ReporteSalidasVaciosForm_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Now.AddMonths(-1);
            dtpHasta.Value = DateTime.Now;
            CargarCombos();
            CargarMovimientos();
        }

        private void CargarCombos()
        {
            // Productores
            string qProd = @"SELECT DISTINCT id_productor, productor_nombre 
                             FROM salidas_vacios_industrial 
                             WHERE activo = true 
                             ORDER BY productor_nombre";
            DataTable dtProd = dbHelper.ExecuteSelectQuery(qProd);

            cmbProductorFiltro.Items.Clear();
            cmbProductorFiltro.Items.Add("(Todos)");
            if (dtProd != null)
                foreach (DataRow r in dtProd.Rows)
                    cmbProductorFiltro.Items.Add(r["productor_nombre"].ToString());
            cmbProductorFiltro.SelectedIndex = 0;

            // Logos
            string qLogo = @"SELECT DISTINCT logo 
                             FROM salidas_vacios_industrial 
                             WHERE activo = true 
                             ORDER BY logo";
            DataTable dtLogo = dbHelper.ExecuteSelectQuery(qLogo);

            cmbLogoFiltro.Items.Clear();
            cmbLogoFiltro.Items.Add("(Todos)");
            if (dtLogo != null)
                foreach (DataRow r in dtLogo.Rows)
                    cmbLogoFiltro.Items.Add(r["logo"].ToString());
            cmbLogoFiltro.SelectedIndex = 0;
        }

        private void CargarMovimientos()
        {
            try
            {
                string productor = cmbProductorFiltro.SelectedItem?.ToString() ?? "(Todos)";
                string logo = cmbLogoFiltro.SelectedItem?.ToString() ?? "(Todos)";
                DateTime desde = dtpDesde.Value.Date;
                DateTime hasta = dtpHasta.Value.Date.AddDays(1).AddSeconds(-1);

                string query = @"
                    SELECT 
                        id_salida,
                        folio,
                        fecha_salida,
                        id_productor,
                        productor_nombre AS productor,
                        logo,
                        cantidad_cajones,
                        entregado_a,
                        observaciones,
                        nombre_usuario,
                        created_at
                    FROM salidas_vacios_industrial
                    WHERE activo = true
                      AND fecha_salida >= @desde
                      AND fecha_salida <= @hasta";

                var lstParams = new System.Collections.Generic.List<NpgsqlParameter>
                {
                    new NpgsqlParameter("@desde", NpgsqlTypes.NpgsqlDbType.Timestamp) { Value = desde },
                    new NpgsqlParameter("@hasta", NpgsqlTypes.NpgsqlDbType.Timestamp) { Value = hasta }
                };

                if (productor != "(Todos)")
                {
                    query += " AND productor_nombre = @prod";
                    lstParams.Add(new NpgsqlParameter("@prod", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = productor });
                }

                if (logo != "(Todos)")
                {
                    query += " AND logo = @logo";
                    lstParams.Add(new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo });
                }

                query += " ORDER BY fecha_salida DESC, id_salida DESC";

                dtMovimientos = dbHelper.ExecuteSelectQuery(query, lstParams.ToArray());
                gridMovimientos.DataSource = dtMovimientos;
                ConfigurarColumnas();
                gridMovimientos.Columns[0].Visible = false;
                lblTotal.Text = $"Total registros: {dtMovimientos?.Rows.Count ?? 0}";
                int totalCajones = dtMovimientos?.Compute("SUM(cantidad_cajones)", "") is int t ? t : 0;
                lblTotalCajones.Text = $"Total cajones: {totalCajones:N0}";
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnas()
        {
            gridMovimientos.Columns.Clear();
            var cols = new (string name, string header, string prop, int weight, bool visible)[]
            {
                ("id_salida",     "ID",          "id_salida",     0,  false),
                ("id_productor",  "ID Prod",     "id_productor",  0,  false),
                ("folio",         "Folio",       "folio",         10, true),
                ("fecha_salida",  "Fecha Salida","fecha_salida",  15, true),
                ("productor",     "Productor",   "productor",     20, true),
                ("logo",          "Logo",        "logo",          15, true),
                ("cantidad_cajones","Cajones",   "cantidad_cajones", 10, true),
                ("entregado_a",   "Entregado a", "entregado_a",   15, true),
                ("nombre_usuario","Registró",    "nombre_usuario",15, true),
                ("observaciones", "Observaciones","observaciones",20, true)
            };

            foreach (var c in cols)
            {
                if (!c.visible)
                {
                    gridMovimientos.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = c.name,
                        DataPropertyName = c.prop,
                        Visible = false
                    });
                }
                else
                {
                    var col = new DataGridViewTextBoxColumn
                    {
                        Name = c.name,
                        HeaderText = c.header,
                        DataPropertyName = c.prop,
                        FillWeight = c.weight
                    };
                    if (c.name == "fecha_salida")
                    {
                        col.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    if (c.name == "cantidad_cajones")
                    {
                        col.DefaultCellStyle.Format = "N0";
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    gridMovimientos.Columns.Add(col);
                }
            }
            gridMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnFiltrar_Click(object sender, EventArgs e) => CargarMovimientos();

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cmbProductorFiltro.SelectedIndex = 0;
            cmbLogoFiltro.SelectedIndex = 0;
            dtpDesde.Value = DateTime.Now.AddMonths(-1);
            dtpHasta.Value = DateTime.Now;
            CargarMovimientos();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dtMovimientos == null || dtMovimientos.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No hay datos para exportar.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel|*.xlsx";
                sfd.FileName = $"Salidas_Vacios_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                ExcelPackage.License.SetNonCommercialPersonal("Reporte Salidas Vacíos");
                using (var pck = new ExcelPackage())
                {
                    var ws = pck.Workbook.Worksheets.Add("Salidas Vacíos");

                    ws.Cells["A1"].Value = "📦 REPORTE DE SALIDAS DE CAJONES VACÍOS";
                    ws.Cells["A1:J1"].Merge = true;
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 14;
                    ws.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    ws.Cells["A2"].Value = $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";
                    ws.Cells["A2:J2"].Merge = true;
                    ws.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    string[] headers = { "Folio", "Fecha Salida", "Productor", "Logo",
                                         "Cajones", "Entregado a", "Registró", "Observaciones" };
                    string[] props = { "folio", "fecha_salida", "productor", "logo",
                                         "cantidad_cajones", "entregado_a", "nombre_usuario", "observaciones" };

                    int rh = 4;
                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = ws.Cells[rh, i + 1];
                        cell.Value = headers[i];
                        cell.Style.Font.Bold = true;
                        cell.Style.Font.Color.SetColor(Color.White);
                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 102, 178));
                        cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    int rd = rh + 1;
                    foreach (DataRow r in dtMovimientos.Rows)
                    {
                        for (int i = 0; i < props.Length; i++)
                        {
                            var cell = ws.Cells[rd, i + 1];
                            object val = r[props[i]];
                            if (val != DBNull.Value && val != null)
                            {
                                if (i == 1 && val is DateTime dtv)
                                {
                                    cell.Value = dtv;
                                    cell.Style.Numberformat.Format = "dd/MM/yyyy HH:mm";
                                }
                                else if (i == 4)
                                {
                                    cell.Value = Convert.ToInt32(val);
                                    cell.Style.Numberformat.Format = "#,##0";
                                }
                                else
                                    cell.Value = val.ToString();
                            }
                        }
                        rd++;
                    }

                    ws.Cells.AutoFitColumns();
                    pck.SaveAs(new FileInfo(sfd.FileName));
                }

                MetroMessageBox.Show(this, "✅ Exportado correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e) => this.Close();
    }
}