using MetroFramework;
using MetroFramework.Controls;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Almacen
{
    public partial class EntradaVaciosPicolargoEditForm : MetroForm
    {
        // ================================================================
        // VARIABLES PRIVADAS
        // ================================================================
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;

        // 0 = nuevo, >0 = edición
        private int idEntradaEdit = 0;

        private DataTable dtDetalle;
        private DataTable dtLogosDisponibles;

        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public EntradaVaciosPicolargoEditForm(
            int idUsuario, string nombreUsuario, string connString,
            int idEntrada = 0)
        {
            InitializeComponent();

            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);
            this.idEntradaEdit = idEntrada;

            ConfigurarGridDetalle();
            CargarCatalogos();
            InicializarDetalle();

            if (idEntradaEdit > 0)
            {
                this.Text = $"Editar Entrada #{idEntradaEdit}";
                CargarEntrada();
            }
            else
            {
                this.Text = "Nueva Entrada de Vacíos Picolargo";
            }
        }

        // ================================================================
        // CONFIGURACIÓN DEL GRID DEL DETALLE
        // ================================================================
        private void ConfigurarGridDetalle()
        {
            gridDetalle.AutoGenerateColumns = false;
            gridDetalle.AllowUserToAddRows = false;
            gridDetalle.AllowUserToDeleteRows = false;
            gridDetalle.RowHeadersVisible = false;
            gridDetalle.SelectionMode = DataGridViewSelectionMode.CellSelect;
            gridDetalle.EditMode = DataGridViewEditMode.EditOnEnter;
            gridDetalle.MultiSelect = false;
            gridDetalle.ColumnHeadersHeight = 35;

            // Columna LOGO (ComboBox)
            var colLogo = new DataGridViewComboBoxColumn
            {
                Name = "logo",
                HeaderText = "Logo",
                DataPropertyName = "logo",
                FlatStyle = FlatStyle.Flat,
                DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton,
                DisplayStyleForCurrentCellOnly = false,
                Width = 400
            };
            gridDetalle.Columns.Add(colLogo);

            // Columna CANTIDAD
            var colCant = new DataGridViewTextBoxColumn
            {
                Name = "cantidad_cajones",
                HeaderText = "Cantidad de Cajones",
                DataPropertyName = "cantidad_cajones",
                Width = 200
            };
            colCant.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCant.DefaultCellStyle.Format = "N0";
            gridDetalle.Columns.Add(colCant);

            // Columna oculta id_cajon_vacio
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "id_cajon_vacio",
                DataPropertyName = "id_cajon_vacio",
                Visible = false
            });

            // Eventos
            gridDetalle.CellValidating += GridDetalle_CellValidating;
            gridDetalle.DataError += GridDetalle_DataError;
            gridDetalle.CellEndEdit += GridDetalle_CellEndEdit;
        }

        // ================================================================
        // CARGA DE CATÁLOGOS
        // ================================================================
        private void CargarCatalogos()
        {
            try
            {
                // Productores
                string qProd = @"SELECT id_productor, nombre FROM cat_productores
                                 WHERE activo = true ORDER BY nombre";
                DataTable dtProd = dbHelper.ExecuteSelectQuery(qProd);
                cbProductor.DataSource = dtProd;
                cbProductor.DisplayMember = "nombre";
                cbProductor.ValueMember = "id_productor";
                cbProductor.SelectedIndex = -1;

                // Procedencias
                string qProc = @"SELECT id_procedencia, nombre FROM cat_procedencias
                                 WHERE activo = true ORDER BY nombre";
                DataTable dtProc = dbHelper.ExecuteSelectQuery(qProc);
                cmbProcedencia.DataSource = dtProc;
                cmbProcedencia.DisplayMember = "nombre";
                cmbProcedencia.ValueMember = "id_procedencia";
                cmbProcedencia.SelectedIndex = -1;

                // Choferes
                string qChof = @"SELECT id_chofer, nombre FROM cat_choferes
                                 WHERE activo = true ORDER BY nombre";
                DataTable dtChof = dbHelper.ExecuteSelectQuery(qChof);
                cmbChofer.DataSource = dtChof;
                cmbChofer.DisplayMember = "nombre";
                cmbChofer.ValueMember = "id_chofer";
                cmbChofer.SelectedIndex = -1;

                // Logos disponibles (solo Picolargo)
                string qLogos = @"SELECT id_cajon_vacio, logo
                                  FROM inventario_cajones_vacios_picolargo
                                  WHERE activo = true AND logo ILIKE '%PICOLARGO%'
                                  ORDER BY logo";
                dtLogosDisponibles = dbHelper.ExecuteSelectQuery(qLogos);

                var colLogo = (DataGridViewComboBoxColumn)gridDetalle.Columns["logo"];
                colLogo.DataSource = dtLogosDisponibles;
                colLogo.DisplayMember = "logo";
                colLogo.ValueMember = "logo";
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar catálogos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // INICIALIZAR DETALLE
        // ================================================================
        private void InicializarDetalle()
        {
            dtDetalle = new DataTable();
            dtDetalle.Columns.Add("id_cajon_vacio", typeof(int));
            dtDetalle.Columns.Add("logo", typeof(string));
            dtDetalle.Columns.Add("cantidad_cajones", typeof(int));

            gridDetalle.DataSource = dtDetalle;

            // Agregar un renglón vacío inicial
            AgregarRenglonAlDetalle();
        }

        private void AgregarRenglonAlDetalle()
        {
            DataRow dr = dtDetalle.NewRow();
            dr["id_cajon_vacio"] = 0;
            dr["logo"] = "";
            dr["cantidad_cajones"] = 0;
            dtDetalle.Rows.Add(dr);
            gridDetalle.Refresh();
        }

        // ================================================================
        // EVENTOS DEL GRID
        // ================================================================
        private void GridDetalle_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = gridDetalle.Columns[e.ColumnIndex].Name;

            // Validar CANTIDAD
            if (colName == "cantidad_cajones")
            {
                string valStr = e.FormattedValue?.ToString() ?? "";
                if (string.IsNullOrWhiteSpace(valStr)) return; // permitir vacío temporal

                if (!int.TryParse(valStr, out int val) || val < 0)
                {
                    MetroMessageBox.Show(this,
                        "La cantidad debe ser un número entero mayor o igual a 0.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                    return;
                }
            }

            // Validar LOGO
            if (colName == "logo")
            {
                string logo = e.FormattedValue?.ToString();
                if (string.IsNullOrWhiteSpace(logo)) return;

                DataRow[] match = dtLogosDisponibles.Select(
                    $"logo = '{logo.Replace("'", "''")}'");
                if (match.Length == 0)
                {
                    MetroMessageBox.Show(this,
                        $"El logo '{logo}' no existe en el inventario.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                    return;
                }
            }
        }

        private void GridDetalle_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.RowIndex >= dtDetalle.Rows.Count) return;

            string colName = gridDetalle.Columns[e.ColumnIndex].Name;

            // Sincronizar id_cajon_vacio al elegir logo
            if (colName == "logo")
            {
                string logo = dtDetalle.Rows[e.RowIndex]["logo"]?.ToString() ?? "";
                if (!string.IsNullOrWhiteSpace(logo))
                {
                    DataRow[] match = dtLogosDisponibles.Select(
                        $"logo = '{logo.Replace("'", "''")}'");
                    if (match.Length > 0)
                    {
                        dtDetalle.Rows[e.RowIndex]["id_cajon_vacio"] =
                            Convert.ToInt32(match[0]["id_cajon_vacio"]);
                    }
                }
                else
                {
                    dtDetalle.Rows[e.RowIndex]["id_cajon_vacio"] = 0;
                }
            }
        }

        private void GridDetalle_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // Silenciar errores de conversión del ComboBox
            e.ThrowException = false;
        }

        // ================================================================
        // BOTONES DEL DETALLE
        // ================================================================
        private void BtnAgregarRenglon_Click(object sender, EventArgs e)
        {
            AgregarRenglonAlDetalle();
        }

        private void BtnEliminarRenglon_Click(object sender, EventArgs e)
        {
            if (gridDetalle.CurrentRow == null)
            {
                MetroMessageBox.Show(this, "Seleccione un renglón para eliminar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idx = gridDetalle.CurrentRow.Index;
            if (idx < 0 || idx >= dtDetalle.Rows.Count) return;

            dtDetalle.Rows.RemoveAt(idx);
            gridDetalle.Refresh();
        }

        // ================================================================
        // CARGA (MODO EDICIÓN)
        // ================================================================
        private void CargarEntrada()
        {
            try
            {
                string qCab = @"
                    SELECT folio, fecha_entrada, id_productor, id_procedencia,
                           procedencia, id_chofer, nombre_chofer, observaciones
                    FROM entradas_vacios_picolargo
                    WHERE id_entrada = @id";
                DataTable dtCab = dbHelper.ExecuteSelectQuery(qCab,
                    new[] { new NpgsqlParameter("@id", idEntradaEdit) });

                if (dtCab == null || dtCab.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this, "No se encontró la entrada.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                    return;
                }

                DataRow r = dtCab.Rows[0];
                txtFolio.Text = r["folio"].ToString();
                dtpFecha.Value = Convert.ToDateTime(r["fecha_entrada"]);

                if (r["id_productor"] != DBNull.Value)
                    cbProductor.SelectedValue = Convert.ToInt32(r["id_productor"]);

                if (r["id_procedencia"] != DBNull.Value)
                    cmbProcedencia.SelectedValue = Convert.ToInt32(r["id_procedencia"]);
                else
                    cmbProcedencia.Text = r["procedencia"]?.ToString() ?? "";

                if (r["id_chofer"] != DBNull.Value)
                    cmbChofer.SelectedValue = Convert.ToInt32(r["id_chofer"]);
                else
                    cmbChofer.Text = r["nombre_chofer"]?.ToString() ?? "";

                txtObservaciones.Text = r["observaciones"]?.ToString() ?? "";

                // Detalle
                string qDet = @"
                    SELECT id_cajon_vacio, logo, cantidad_cajones
                    FROM entradas_vacios_picolargo_detalle
                    WHERE id_entrada = @id
                    ORDER BY id_detalle";
                DataTable dtDet = dbHelper.ExecuteSelectQuery(qDet,
                    new[] { new NpgsqlParameter("@id", idEntradaEdit) });

                dtDetalle.Rows.Clear();
                if (dtDet != null)
                {
                    foreach (DataRow dr in dtDet.Rows)
                    {
                        DataRow nr = dtDetalle.NewRow();
                        nr["id_cajon_vacio"] = dr["id_cajon_vacio"];
                        nr["logo"] = dr["logo"];
                        nr["cantidad_cajones"] = dr["cantidad_cajones"];
                        dtDetalle.Rows.Add(nr);
                    }
                }

                if (dtDetalle.Rows.Count == 0)
                    AgregarRenglonAlDetalle();

                gridDetalle.Refresh();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // VALIDACIÓN DEL FORMULARIO
        // ================================================================
        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtFolio.Text))
            {
                MetroMessageBox.Show(this, "El folio es obligatorio.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFolio.Focus();
                return false;
            }

            if (cbProductor.SelectedIndex < 0)
            {
                MetroMessageBox.Show(this, "Seleccione un productor.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbProductor.Focus();
                return false;
            }

            if (cmbProcedencia.SelectedIndex < 0)
            {
                MetroMessageBox.Show(this, "Seleccione una procedencia.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProcedencia.Focus();
                return false;
            }

            if (cmbChofer.SelectedIndex < 0)
            {
                MetroMessageBox.Show(this, "Seleccione un chofer.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbChofer.Focus();
                return false;
            }

            // Detalle
            bool hayFilas = false;
            foreach (DataRow dr in dtDetalle.Rows)
            {
                string logo = dr["logo"]?.ToString() ?? "";
                if (string.IsNullOrWhiteSpace(logo)) continue;
                hayFilas = true;

                int cant = dr["cantidad_cajones"] == DBNull.Value ? 0 : Convert.ToInt32(dr["cantidad_cajones"]);
                int idCajon = dr["id_cajon_vacio"] == DBNull.Value ? 0 : Convert.ToInt32(dr["id_cajon_vacio"]);

                if (idCajon <= 0)
                {
                    MetroMessageBox.Show(this,
                        $"El logo '{logo}' no es válido.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (cant <= 0)
                {
                    MetroMessageBox.Show(this,
                        $"La cantidad para '{logo}' debe ser mayor a 0.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            if (!hayFilas)
            {
                MetroMessageBox.Show(this, "Debe agregar al menos un logo con cantidad.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // ================================================================
        // GUARDAR
        // ================================================================
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;

            try
            {
                if (idEntradaEdit > 0)
                    Actualizar();
                else
                    Insertar();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // INSERTAR
        // ================================================================
        private void Insertar()
        {
            int idProductor = Convert.ToInt32(cbProductor.SelectedValue);
            int? idProcedencia = cmbProcedencia.SelectedIndex >= 0
                ? (int?)Convert.ToInt32(cmbProcedencia.SelectedValue) : null;
            int? idChofer = cmbChofer.SelectedIndex >= 0
                ? (int?)Convert.ToInt32(cmbChofer.SelectedValue) : null;

            // Verificar folio único
            string qCheck = "SELECT COUNT(*) FROM entradas_vacios_picolargo WHERE folio = @folio";
            int existe = dbHelper.ExecuteScalarInt(qCheck,
                new[] { new NpgsqlParameter("@folio", txtFolio.Text.Trim()) });
            if (existe > 0)
            {
                MetroMessageBox.Show(this,
                    $"El folio '{txtFolio.Text.Trim()}' ya existe. Use otro.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // 1) Insertar cabecera
                        string qCab = @"
                            INSERT INTO entradas_vacios_picolargo (
                                folio, fecha_entrada, id_productor, productor_nombre,
                                id_procedencia, procedencia, id_chofer, nombre_chofer,
                                observaciones, id_usuario_registro, nombre_usuario, created_by
                            ) VALUES (
                                @folio, @fecha, @idProd, @prod,
                                @idProc, @proc, @idChof, @chof,
                                @obs, @usr, @nomUsr, @usr
                            ) RETURNING id_entrada";

                        int idNuevo;
                        using (var cmd = new NpgsqlCommand(qCab, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@folio", txtFolio.Text.Trim());
                            cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value.Date);
                            cmd.Parameters.AddWithValue("@idProd", idProductor);
                            cmd.Parameters.AddWithValue("@prod", cbProductor.Text);
                            cmd.Parameters.AddWithValue("@idProc", (object)idProcedencia ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@proc", string.IsNullOrEmpty(cmbProcedencia.Text)
                                ? (object)DBNull.Value : cmbProcedencia.Text);
                            cmd.Parameters.AddWithValue("@idChof", (object)idChofer ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@chof", string.IsNullOrEmpty(cmbChofer.Text)
                                ? (object)DBNull.Value : cmbChofer.Text);
                            cmd.Parameters.AddWithValue("@obs", string.IsNullOrEmpty(txtObservaciones.Text)
                                ? (object)DBNull.Value : txtObservaciones.Text.Trim());
                            cmd.Parameters.AddWithValue("@usr", idUsuarioActual);
                            cmd.Parameters.AddWithValue("@nomUsr", string.IsNullOrEmpty(nombreUsuarioActual)
                                ? (object)DBNull.Value : nombreUsuarioActual);

                            idNuevo = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2) Insertar detalle (el trigger suma al stock)
                        foreach (DataRow dr in dtDetalle.Rows)
                        {
                            string logo = dr["logo"]?.ToString() ?? "";
                            if (string.IsNullOrWhiteSpace(logo)) continue;

                            string qDet = @"
                                INSERT INTO entradas_vacios_picolargo_detalle
                                    (id_entrada, id_cajon_vacio, logo, cantidad_cajones)
                                VALUES (@idEnt, @idCajon, @logo, @cant)";
                            using (var cmd = new NpgsqlCommand(qDet, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@idEnt", idNuevo);
                                cmd.Parameters.AddWithValue("@idCajon", Convert.ToInt32(dr["id_cajon_vacio"]));
                                cmd.Parameters.AddWithValue("@logo", logo);
                                cmd.Parameters.AddWithValue("@cant", Convert.ToInt32(dr["cantidad_cajones"]));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();

                        MetroMessageBox.Show(this, "✅ Entrada registrada correctamente.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // ================================================================
        // ACTUALIZAR
        // ================================================================
        private void Actualizar()
        {
            int idProductor = Convert.ToInt32(cbProductor.SelectedValue);
            int? idProcedencia = cmbProcedencia.SelectedIndex >= 0
                ? (int?)Convert.ToInt32(cmbProcedencia.SelectedValue) : null;
            int? idChofer = cmbChofer.SelectedIndex >= 0
                ? (int?)Convert.ToInt32(cmbChofer.SelectedValue) : null;

            // Verificar folio único (excluyendo el propio)
            string qCheck = @"SELECT COUNT(*) FROM entradas_vacios_picolargo
                              WHERE folio = @folio AND id_entrada <> @id";
            int existe = dbHelper.ExecuteScalarInt(qCheck, new[]
            {
                new NpgsqlParameter("@folio", txtFolio.Text.Trim()),
                new NpgsqlParameter("@id", idEntradaEdit)
            });
            if (existe > 0)
            {
                MetroMessageBox.Show(this,
                    $"El folio '{txtFolio.Text.Trim()}' ya lo usa otra entrada.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // 1) UPDATE cabecera
                        string qCab = @"
                            UPDATE entradas_vacios_picolargo SET
                                folio = @folio,
                                fecha_entrada = @fecha,
                                id_productor = @idProd,
                                productor_nombre = @prod,
                                id_procedencia = @idProc,
                                procedencia = @proc,
                                id_chofer = @idChof,
                                nombre_chofer = @chof,
                                observaciones = @obs,
                                editado_por = @usr,
                                fecha_edicion = NOW()
                            WHERE id_entrada = @id";

                        using (var cmd = new NpgsqlCommand(qCab, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@folio", txtFolio.Text.Trim());
                            cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value.Date);
                            cmd.Parameters.AddWithValue("@idProd", idProductor);
                            cmd.Parameters.AddWithValue("@prod", cbProductor.Text);
                            cmd.Parameters.AddWithValue("@idProc", (object)idProcedencia ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@proc", string.IsNullOrEmpty(cmbProcedencia.Text)
                                ? (object)DBNull.Value : cmbProcedencia.Text);
                            cmd.Parameters.AddWithValue("@idChof", (object)idChofer ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@chof", string.IsNullOrEmpty(cmbChofer.Text)
                                ? (object)DBNull.Value : cmbChofer.Text);
                            cmd.Parameters.AddWithValue("@obs", string.IsNullOrEmpty(txtObservaciones.Text)
                                ? (object)DBNull.Value : txtObservaciones.Text.Trim());
                            cmd.Parameters.AddWithValue("@usr", idUsuarioActual);
                            cmd.Parameters.AddWithValue("@id", idEntradaEdit);
                            cmd.ExecuteNonQuery();
                        }

                        // 2) DELETE detalle viejo (el trigger resta del stock)
                        string qDelDet = "DELETE FROM entradas_vacios_picolargo_detalle WHERE id_entrada = @id";
                        using (var cmd = new NpgsqlCommand(qDelDet, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", idEntradaEdit);
                            cmd.ExecuteNonQuery();
                        }

                        // 3) INSERT detalle nuevo (el trigger suma al stock)
                        foreach (DataRow dr in dtDetalle.Rows)
                        {
                            string logo = dr["logo"]?.ToString() ?? "";
                            if (string.IsNullOrWhiteSpace(logo)) continue;

                            string qDet = @"
                                INSERT INTO entradas_vacios_picolargo_detalle
                                    (id_entrada, id_cajon_vacio, logo, cantidad_cajones)
                                VALUES (@idEnt, @idCajon, @logo, @cant)";
                            using (var cmd = new NpgsqlCommand(qDet, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@idEnt", idEntradaEdit);
                                cmd.Parameters.AddWithValue("@idCajon", Convert.ToInt32(dr["id_cajon_vacio"]));
                                cmd.Parameters.AddWithValue("@logo", logo);
                                cmd.Parameters.AddWithValue("@cant", Convert.ToInt32(dr["cantidad_cajones"]));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();

                        MetroMessageBox.Show(this, "✅ Entrada actualizada correctamente.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // ================================================================
        // CANCELAR
        // ================================================================
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            var confirm = MetroMessageBox.Show(this,
                "¿Cancelar la operación? Se perderán los cambios no guardados.",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }
    }
}