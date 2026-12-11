using MetroFramework;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Almacen
{
    /// <summary>
    /// Visor del historial de ajustes manuales de cajones vacíos
    /// (tabla movimientos_cajones_vacios_picolargo), con filtro por
    /// rango de fechas y texto libre (logo / motivo). Lo abre el
    /// botón btn_movimientos de CajonesVaciosPicolargoForm.
    /// </summary>
    public partial class HistorialMovimientosCajonesVaciosForm : MetroForm
    {
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;

        public HistorialMovimientosCajonesVaciosForm(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();

            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);

            this.Text = "Historial de Movimientos - Cajones Vacíos Picolargo";
            this.StartPosition = FormStartPosition.CenterParent;

            lblUsuario.Text = $"Usuario: {nombreUsuarioActual}";
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;

            gridHistorial.BringToFront();
            panelInferior.BringToFront();

            CargarHistorial();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarHistorial();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dtpDesde.Value = new DateTime(2000, 1, 1);
            dtpHasta.Value = DateTime.Today;
            txtFiltro.Clear();
            CargarHistorial();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtFiltro_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CargarHistorial();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void CargarHistorial()
        {
            try
            {
                if (dtpDesde.Value.Date > dtpHasta.Value.Date)
                {
                    MetroMessageBox.Show(this,
                        "La fecha 'desde' no puede ser mayor que la fecha 'hasta'.",
                        "Fechas inválidas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                this.Cursor = Cursors.WaitCursor;

                string query = @"
                    SELECT
                        id_movimiento,
                        TO_CHAR(fecha_movimiento, 'DD/MM/YYYY HH24:MI') AS fecha_movimiento,
                        logo,
                        logo_anterior,
                        cantidad_anterior,
                        cantidad_nueva,
                        diferencia,
                        tipo_movimiento,
                        motivo,
                        nombre_usuario
                    FROM movimientos_cajones_vacios_picolargo
                    WHERE fecha_movimiento >= @desde
                      AND fecha_movimiento < @hasta_exclusiva
                      AND (@filtro = ''
                           OR UPPER(logo) LIKE '%' || UPPER(@filtro) || '%'
                           OR UPPER(COALESCE(logo_anterior, '')) LIKE '%' || UPPER(@filtro) || '%'
                           OR UPPER(motivo) LIKE '%' || UPPER(@filtro) || '%')
                    ORDER BY fecha_movimiento DESC, id_movimiento DESC";

                var parametros = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@desde", NpgsqlTypes.NpgsqlDbType.Timestamp) { Value = dtpDesde.Value.Date },
                    new NpgsqlParameter("@hasta_exclusiva", NpgsqlTypes.NpgsqlDbType.Timestamp) { Value = dtpHasta.Value.Date.AddDays(1) },
                    new NpgsqlParameter("@filtro", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = txtFiltro.Text.Trim() }
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(query, parametros);

                gridHistorial.DataSource = dt;
                ConfigurarGrid();
                gridHistorial.Columns[0].Visible = false;

                int total = dt?.Rows.Count ?? 0;
                lblTotal.Text = $"Total: {total:N0} movimientos";
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this,
                    $"Error al cargar el historial:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void ConfigurarGrid()
        {
            var headers = new System.Collections.Generic.Dictionary<string, string>
            {
                { "id_movimiento", "ID" },
                { "fecha_movimiento", "Fecha" },
                { "logo", "Logo" },
                { "logo_anterior", "Logo Anterior" },
                { "cantidad_anterior", "Cant. Anterior" },
                { "cantidad_nueva", "Cant. Nueva" },
                { "diferencia", "Diferencia" },
                { "tipo_movimiento", "Tipo" },
                { "motivo", "Motivo" },
                { "nombre_usuario", "Usuario" }
            };

            foreach (DataGridViewColumn col in gridHistorial.Columns)
            {
                if (headers.TryGetValue(col.Name, out string header))
                    col.HeaderText = header;

                if (col.Name == "cantidad_anterior" || col.Name == "cantidad_nueva" || col.Name == "diferencia")
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.DefaultCellStyle.Format = "N0";
                }
                else if (col.Name == "fecha_movimiento" || col.Name == "id_movimiento")
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }
    }
}
