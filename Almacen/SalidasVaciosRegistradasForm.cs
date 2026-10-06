using MetroFramework;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Almacen
{
    public partial class SalidasVaciosRegistradasForm : MetroForm
    {
        private readonly DatabaseHelper dbHelper;
        private readonly int idUsuarioActual;
        private readonly string nombreUsuarioActual;
        private DataTable dtSalidas;

        public SalidasVaciosRegistradasForm(int idUsuario, string nombreUsuario, string connString)
        {
            InitializeComponent();

            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.dbHelper = new DatabaseHelper(connString);

            ConfigurarColumnas();
            ConfigurarEventos();

            CargarSalidas();
        }

        private void ConfigurarEventos()
        {
            cmbTipo.SelectedIndexChanged += (s, e) => CargarSalidas();
        }

        private void ConfigurarColumnas()
        {
            // Mapear DataPropertyName (los Name ya están en el Designer)
            colId.DataPropertyName = "id_salida";
            colTipo.DataPropertyName = "tipo_salida";
            colFolio.DataPropertyName = "folio";
            colFecha.DataPropertyName = "fecha_salida";
            colProductor.DataPropertyName = "productor_nombre";
            colLogo.DataPropertyName = "logo";
            colCantidad.DataPropertyName = "cantidad_cajones";
            colEntregadoA.DataPropertyName = "entregado_a";
            colObservaciones.DataPropertyName = "observaciones";

            // Formatos
            colFecha.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            colFecha.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colCantidad.DefaultCellStyle.Format = "N0";
            colCantidad.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colFolio.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTipo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colLogo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Colores por tipo
            grid.CellFormatting += Grid_CellFormatting;
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (grid.Columns[e.ColumnIndex].Name == "colTipo" &&
                e.Value != null && e.Value != DBNull.Value)
            {
                string tipo = e.Value.ToString();
                if (tipo == "VACÍOS AJENOS")
                {
                    e.CellStyle.BackColor = Color.FromArgb(240, 255, 240);
                    e.CellStyle.ForeColor = Color.DarkGreen;
                    e.CellStyle.Font = new Font(grid.Font, FontStyle.Bold);
                }
                else if (tipo == "VACÍOS PICOLARGO")
                {
                    e.CellStyle.BackColor = Color.FromArgb(255, 240, 240);
                    e.CellStyle.ForeColor = Color.DarkRed;
                    e.CellStyle.Font = new Font(grid.Font, FontStyle.Bold);
                }
            }
        }

        private void CargarSalidas()
        {
            try
            {
                string filtroTipo = cmbTipo.SelectedItem?.ToString() ?? "Todas";
                string where = "";

                if (filtroTipo == "Vacíos Ajenos")
                    where = "WHERE tipo_salida = 'VACÍOS AJENOS'";
                else if (filtroTipo == "Vacíos Picolargo")
                    where = "WHERE tipo_salida = 'VACÍOS PICOLARGO'";

                string query = $@"
                    SELECT id_salida, tipo_salida, folio, fecha_salida,
                           productor_nombre, logo, cantidad_cajones,
                           entregado_a, observaciones, nombre_usuario
                    FROM (
                        SELECT id_salida, 'VACÍOS AJENOS' AS tipo_salida, folio, fecha_salida,
                               productor_nombre, logo, cantidad_cajones,
                               entregado_a, observaciones, nombre_usuario
                        FROM salidas_vacios_industrial
                        WHERE activo = true

                        UNION ALL

                        SELECT id_prestamo AS id_salida,
                               'VACÍOS PICOLARGO' AS tipo_salida,
                               folio, fecha_prestamo AS fecha_salida,
                               productor_nombre, logo, cantidad_cajones,
                               NULL AS entregado_a, observaciones, nombre_usuario
                        FROM prestamos_cajones_picolargo
                        WHERE activo = true
                    ) AS t
                    {where}
                    ORDER BY fecha_salida DESC, id_salida DESC";

                dtSalidas = dbHelper.ExecuteSelectQuery(query);
                grid.DataSource = dtSalidas;
                ActualizarContador();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarContador()
        {
            int total = dtSalidas?.DefaultView?.Count ?? 0;
            lblInfo.Text = $"📊 Total: {total} salidas";
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            if (dtSalidas == null) return;

            string f = txtBuscar.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(f))
            {
                dtSalidas.DefaultView.RowFilter = "";
            }
            else
            {
                dtSalidas.DefaultView.RowFilter =
                    $"productor_nombre LIKE '%{f}%' OR folio LIKE '%{f}%' OR logo LIKE '%{f}%'";
            }
            grid.DataSource = dtSalidas.DefaultView;
            ActualizarContador();
        }

        private void BtnRefrescar_Click(object sender, EventArgs e)
        {
            CargarSalidas();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MetroMessageBox.Show(this, "Seleccione una salida para editar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = (DataRowView)grid.SelectedRows[0].DataBoundItem;
            int id = Convert.ToInt32(row["id_salida"]);
            string tipo = row["tipo_salida"].ToString();
            TipoSalidaVacios tipoEnum = tipo == "VACÍOS AJENOS"
                ? TipoSalidaVacios.Ajenos
                : TipoSalidaVacios.Picolargo;

            using (var frm = new EditarSalidaVaciosForm(
                idUsuarioActual, nombreUsuarioActual,
                dbHelper.GetConnectionString(), id, tipoEnum))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    CargarSalidas();
                }
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MetroMessageBox.Show(this, "Seleccione una salida para eliminar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = (DataRowView)grid.SelectedRows[0].DataBoundItem;
            int id = Convert.ToInt32(row["id_salida"]);
            string tipo = row["tipo_salida"].ToString();
            string folio = row["folio"].ToString();
            int cantidad = Convert.ToInt32(row["cantidad_cajones"]);
            string logo = row["logo"].ToString();
            int idProductor = 0;

            try
            {
                string q = tipo == "VACÍOS AJENOS"
                    ? "SELECT id_productor FROM salidas_vacios_industrial WHERE id_salida = @id"
                    : "SELECT id_productor FROM prestamos_cajones_picolargo WHERE id_prestamo = @id";

                DataTable dt = dbHelper.ExecuteSelectQuery(q, new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = id }
                });

                if (dt != null && dt.Rows.Count > 0)
                    idProductor = Convert.ToInt32(dt.Rows[0]["id_productor"]);
            }
            catch { }

            var confirm = MetroMessageBox.Show(this,
                $"¿Eliminar la salida?\n\n" +
                $"Tipo: {tipo}\nFolio: {folio}\nCantidad: {cantidad:N0}\n\n" +
                "El inventario se ajustará automáticamente (se devolverán los cajones al stock).",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                List<(string, NpgsqlParameter[])> cmds = new List<(string, NpgsqlParameter[])>();

                if (tipo == "VACÍOS AJENOS")
                {
                    cmds.Add((
                        @"UPDATE salidas_vacios_industrial
                          SET activo = false
                          WHERE id_salida = @id",
                        new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = id }
                        }));

                    cmds.Add((
                        @"UPDATE saldos_vacios_industrial
                          SET cajones_disponibles = cajones_disponibles + @cant,
                              total_entregas      = GREATEST(total_entregas - @cant, 0),
                              fecha_actualizacion = NOW()
                          WHERE id_productor = @idp AND logo = @logo",
                        new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@cant", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad },
                            new NpgsqlParameter("@idp", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProductor },
                            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo }
                        }));
                }
                else // PICOLARGO
                {
                    cmds.Add((
                        @"UPDATE prestamos_cajones_picolargo
                          SET activo = false
                          WHERE id_prestamo = @id",
                        new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = id }
                        }));

                    cmds.Add((
                        @"UPDATE inventario_cajones_vacios_picolargo
                          SET cantidad = cantidad + @cant,
                              fecha_actualizacion = NOW(),
                              actualizado_por = @usr
                          WHERE UPPER(logo) = UPPER(@logo) AND activo = true",
                        new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@cant", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidad },
                            new NpgsqlParameter("@usr", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logo }
                        }));
                }

                if (!dbHelper.ExecuteInTransaction(cmds, out string errorTx))
                {
                    MetroMessageBox.Show(this, $"Error al eliminar: {errorTx}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MetroMessageBox.Show(this, "✅ Salida eliminada y stock restaurado.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarSalidas();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al eliminar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}