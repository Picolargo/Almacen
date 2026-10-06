using MetroFramework;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Almacen
{
    public enum TipoSalidaVacios
    {
        Ajenos,      // salidas_vacios_industrial
        Picolargo    // prestamos_cajones_picolargo
    }

    public partial class EditarSalidaVaciosForm : MetroForm
    {
        private readonly int idSalida;
        private readonly TipoSalidaVacios tipo;
        private readonly DatabaseHelper dbHelper;
        private readonly int idUsuarioActual;
        private readonly string nombreUsuarioActual;

        // Datos originales
        private int cantidadOriginal = 0;
        private int idProductor = 0;
        private string logoOriginal = "";

        public EditarSalidaVaciosForm(int idUsuario, string nombreUsuario, string connString,
                                       int idSalida, TipoSalidaVacios tipo)
        {
            InitializeComponent();

            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.dbHelper = new DatabaseHelper(connString);
            this.idSalida = idSalida;
            this.tipo = tipo;

            this.Text = tipo == TipoSalidaVacios.Ajenos
                ? "✏️ Editar Salida de Vacíos Ajenos"
                : "✏️ Editar Salida de Vacíos Picolargo";

            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                string query;
                if (tipo == TipoSalidaVacios.Ajenos)
                {
                    query = @"
                        SELECT id_salida, folio, fecha_salida, id_productor, productor_nombre,
                               logo, cantidad_cajones, entregado_a, observaciones,
                               nombre_usuario
                        FROM salidas_vacios_industrial
                        WHERE id_salida = @id";
                }
                else
                {
                    query = @"
                        SELECT id_prestamo AS id_salida, folio, fecha_prestamo AS fecha_salida,
                               id_productor, productor_nombre, logo, cantidad_cajones,
                               NULL AS entregado_a, observaciones, nombre_usuario
                        FROM prestamos_cajones_picolargo
                        WHERE id_prestamo = @id";
                }

                NpgsqlParameter[] ps = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idSalida }
                };

                DataTable dt = dbHelper.ExecuteSelectQuery(query, ps);
                if (dt == null || dt.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this, "No se encontró la salida a editar.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                    return;
                }

                DataRow r = dt.Rows[0];
                idProductor = Convert.ToInt32(r["id_productor"]);
                cantidadOriginal = Convert.ToInt32(r["cantidad_cajones"]);
                logoOriginal = r["logo"].ToString();

                lblInfo.Text = $"Folio: {r["folio"]}   |   Fecha: {Convert.ToDateTime(r["fecha_salida"]):dd/MM/yyyy HH:mm}\n" +
                               $"Registró: {r["nombre_usuario"]}";

                txtProductor.Text = r["productor_nombre"].ToString();
                txtLogo.Text = logoOriginal;
                txtCantidadOriginal.Text = cantidadOriginal.ToString("N0");
                nudCantidadNueva.Value = cantidadOriginal;
                txtEntregadoA.Text = r["entregado_a"] == DBNull.Value ? "" : r["entregado_a"].ToString();
                txtObservaciones.Text = r["observaciones"] == DBNull.Value ? "" : r["observaciones"].ToString();

                // En Picolargo no aplica "entregado_a", lo dejamos deshabilitado
                if (tipo == TipoSalidaVacios.Picolargo)
                {
                    lblEntregadoA.Visible = false;
                    txtEntregadoA.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            int cantidadNueva = (int)nudCantidadNueva.Value;

            if (cantidadNueva == cantidadOriginal)
            {
                MetroMessageBox.Show(this, "No se detectaron cambios en la cantidad.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int diferencia = cantidadNueva - cantidadOriginal;   // >0 aumenta, <0 disminuye

            var confirm = MetroMessageBox.Show(this,
                $"¿Guardar cambios?\n\n" +
                $"Cantidad original: {cantidadOriginal:N0}\n" +
                $"Cantidad nueva:   {cantidadNueva:N0}\n" +
                $"Diferencia:       {diferencia:+#;-#;0}\n\n" +
                "El inventario se ajustará automáticamente.",
                "Confirmar edición", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                List<(string, NpgsqlParameter[])> cmds = new List<(string, NpgsqlParameter[])>();

                if (tipo == TipoSalidaVacios.Ajenos)
                {
                    // 1) Actualizar la salida
                    cmds.Add((
                        @"UPDATE salidas_vacios_industrial
                          SET cantidad_cajones = @cant,
                              entregado_a = @entregado,
                              observaciones = @obs
                          WHERE id_salida = @id",
                        new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@cant", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadNueva },
                            new NpgsqlParameter("@entregado", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrEmpty(txtEntregadoA.Text) ? (object)DBNull.Value : txtEntregadoA.Text.Trim() },
                            new NpgsqlParameter("@obs", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(txtObservaciones.Text) ? (object)DBNull.Value : txtObservaciones.Text.Trim() },
                            new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idSalida }
                        }));

                    // 2) Ajustar saldo
                    cmds.Add((
                        @"UPDATE saldos_vacios_industrial
                          SET cajones_disponibles = cajones_disponibles - @dif,
                              total_entregas      = total_entregas + @dif,
                              fecha_actualizacion = NOW()
                          WHERE id_productor = @idp AND logo = @logo",
                        new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@dif", NpgsqlTypes.NpgsqlDbType.Integer) { Value = diferencia },
                            new NpgsqlParameter("@idp", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idProductor },
                            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logoOriginal }
                        }));
                }
                else // Picolargo
                {
                    // 1) Actualizar el préstamo
                    cmds.Add((
                        @"UPDATE prestamos_cajones_picolargo
                          SET cantidad_cajones = @cant,
                              observaciones = @obs
                          WHERE id_prestamo = @id",
                        new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@cant", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadNueva },
                            new NpgsqlParameter("@obs", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrEmpty(txtObservaciones.Text) ? (object)DBNull.Value : txtObservaciones.Text.Trim() },
                            new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idSalida }
                        }));

                    // 2) Ajustar inventario Picolargo
                    cmds.Add((
                        @"UPDATE inventario_cajones_vacios_picolargo
                          SET cantidad = GREATEST(cantidad - @dif, 0),
                              fecha_actualizacion = NOW(),
                              actualizado_por = @usr
                          WHERE UPPER(logo) = UPPER(@logo) AND activo = true",
                        new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@dif", NpgsqlTypes.NpgsqlDbType.Integer) { Value = diferencia },
                            new NpgsqlParameter("@usr", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logoOriginal }
                        }));
                }

                if (!dbHelper.ExecuteInTransaction(cmds, out string errorTx))
                {
                    MetroMessageBox.Show(this, $"Error al guardar: {errorTx}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MetroMessageBox.Show(this, "✅ Salida actualizada correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}