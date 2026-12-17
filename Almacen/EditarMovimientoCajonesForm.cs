using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MetroFramework.Forms;
using Npgsql;
using NpgsqlTypes;

namespace Almacen
{
    /// <summary>
    /// Edición de un movimiento existente sin borrar registros.
    /// Trabaja en una sola transacción: registro, entrada origen, stock de vacíos y saldos.
    /// DialogResult.OK solamente se asigna después de Commit().
    /// </summary>
    public partial class EditarMovimientoCajonesForm : MetroForm
    {
        private readonly int _idUsuario;
        private readonly int _idMovimiento;
        private readonly string _cadenaConexion;
        private Movimiento _original;
        private bool _tieneSalidas;
        private bool _inicializando;

        private sealed class Movimiento
        {
            public int Id, Productor, Cantidad;
            public int? Variedad, Chofer, Origen;
            public DateTime Fecha;
            public string Folio, Logo, Almacenamiento, NombreChofer,
                Destino, Procedencia, Observaciones, TipoMovimiento, TipoCarga, Ubicacion;
            public int SalidaAcumulada;
        }

        public EditarMovimientoCajonesForm(int idUsuario, string cadenaConexion, int idMovimiento)
        {
            if (string.IsNullOrWhiteSpace(cadenaConexion))
                throw new ArgumentException("Falta la cadena de conexión.", nameof(cadenaConexion));
            if (idMovimiento <= 0) throw new ArgumentOutOfRangeException(nameof(idMovimiento));
            _idUsuario = idUsuario;
            _cadenaConexion = cadenaConexion;
            _idMovimiento = idMovimiento;
            InitializeComponent();
        }

        // Mantener alineados los botones al cambiar el tamaño del formulario.
        // El evento se asigna desde el Designer sin usar expresiones lambda.
        private void panelPie_Resize(object sender, EventArgs e)
        {
            btnCancelar.Left = panelPie.ClientSize.Width - btnCancelar.Width - 20;
            btnGuardar.Left = btnCancelar.Left - btnGuardar.Width - 12;
        }

        private void EditarMovimientoCajonesForm_Load(object sender, EventArgs e)
        {
            try
            {
                _inicializando = true;
                using (var cn = new NpgsqlConnection(_cadenaConexion))
                {
                    cn.Open();
                    _original = LeerMovimiento(cn, null, false);
                    if (_original == null) throw new InvalidOperationException("El movimiento ya no existe.");
                    if ((_original.TipoMovimiento != "ENTRADA" && _original.TipoMovimiento != "SALIDA") ||
                        (_original.TipoCarga != "LLENOS" && _original.TipoCarga != "VACIOS"))
                        throw new InvalidOperationException("Este registro no tiene un tipo de movimiento/carga válido para edición.");
                    _tieneSalidas = HaySalidas(cn, null, _idMovimiento);
                    CargarCatalogos(cn);
                    MostrarDatos();
                    CargarSalidasAsociadas(cn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudo cargar la edición: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BeginInvoke((Action)(() => { DialogResult = DialogResult.Cancel; Close(); }));
            }
            finally { _inicializando = false; }
        }

        private static object DbTexto(string texto)
        {
            return string.IsNullOrWhiteSpace(texto) ? (object)DBNull.Value : texto.Trim();
        }

        private static void P(NpgsqlCommand cmd, string nombre, NpgsqlDbType tipo, object valor)
        {
            cmd.Parameters.Add(new NpgsqlParameter(nombre, tipo)
            { Value = valor ?? DBNull.Value });
        }

        private Movimiento LeerMovimiento(NpgsqlConnection cn, NpgsqlTransaction tx, bool bloquear)
        {
            string sql = @"SELECT id_inventario, fecha, folio, id_productor, logo,
                    tipo_almacenamiento, id_variedad, id_chofer, nombre_chofer,
                    destino, procedencia, observaciones, tipo_movimiento,
                    tipo_carga, entrada, salida, id_entrada_origen, ubicacion
                FROM public.inventario_cajones
                WHERE id_inventario = @id" + (bloquear ? " FOR UPDATE" : "");
            using (var cmd = new NpgsqlCommand(sql, cn, tx))
            {
                P(cmd, "@id", NpgsqlDbType.Integer, _idMovimiento);
                using (var dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return null;
                    string S(string campo) { int i = dr.GetOrdinal(campo); return dr.IsDBNull(i) ? "" : Convert.ToString(dr.GetValue(i)); }
                    int I(string campo) { int i = dr.GetOrdinal(campo); return dr.IsDBNull(i) ? 0 : Convert.ToInt32(dr.GetValue(i)); }
                    int? NI(string campo) { int i = dr.GetOrdinal(campo); return dr.IsDBNull(i) ? (int?)null : Convert.ToInt32(dr.GetValue(i)); }
                    string tipo = S("tipo_movimiento");
                    return new Movimiento
                    {
                        Id = I("id_inventario"),
                        Fecha = dr.GetDateTime(dr.GetOrdinal("fecha")),
                        Folio = S("folio"),
                        Productor = I("id_productor"),
                        Logo = S("logo"),
                        Almacenamiento = S("tipo_almacenamiento"),
                        Variedad = NI("id_variedad"),
                        Chofer = NI("id_chofer"),
                        NombreChofer = S("nombre_chofer"),
                        Destino = S("destino"),
                        Procedencia = S("procedencia"),
                        Observaciones = S("observaciones"),
                        TipoMovimiento = tipo,
                        TipoCarga = S("tipo_carga"),
                        Origen = NI("id_entrada_origen"),
                        Ubicacion = S("ubicacion"),
                        SalidaAcumulada = I("salida"),
                        Cantidad = tipo == "ENTRADA" ? I("entrada") : I("salida")
                    };
                }
            }
        }

        private static bool HaySalidas(NpgsqlConnection cn, NpgsqlTransaction tx, int id)
        {
            using (var cmd = new NpgsqlCommand(@"SELECT EXISTS (
                SELECT 1 FROM public.inventario_cajones
                WHERE id_entrada_origen = @id AND tipo_movimiento = 'SALIDA')", cn, tx))
            {
                P(cmd, "@id", NpgsqlDbType.Integer, id);
                return Convert.ToBoolean(cmd.ExecuteScalar());
            }
        }

        private static DataTable Tabla(NpgsqlConnection cn, string sql, int actual)
        {
            using (var cmd = new NpgsqlCommand(sql, cn))
            {
                P(cmd, "@actual", NpgsqlDbType.Integer, actual);
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    var tabla = new DataTable();
                    da.Fill(tabla);
                    return tabla;
                }
            }
        }

        private static void Vincular(ComboBox combo, DataTable datos, string mostrar, string valor)
        {
            combo.DataSource = datos;
            combo.DisplayMember = mostrar;
            combo.ValueMember = valor;
            combo.SelectedIndex = -1;
        }

        private static void SeleccionarId(ComboBox combo, int? id)
        {
            if (id.HasValue && id.Value > 0) combo.SelectedValue = id.Value;
            else combo.SelectedIndex = -1;
        }

        private void CargarCatalogos(NpgsqlConnection cn)
        {
            Vincular(cmbProductor, Tabla(cn, @"SELECT id_productor, nombre FROM public.cat_productores
                WHERE activo = true OR id_productor = @actual ORDER BY nombre", _original.Productor), "nombre", "id_productor");
            Vincular(cmbVariedad, Tabla(cn, @"SELECT id_variedad, nombre FROM public.cat_variedades
                WHERE activo = true OR id_variedad = @actual ORDER BY nombre", _original.Variedad ?? -1), "nombre", "id_variedad");
            Vincular(cmbChofer, Tabla(cn, @"SELECT id_chofer, nombre FROM public.cat_choferes
                WHERE activo = true OR id_chofer = @actual ORDER BY nombre", _original.Chofer ?? -1), "nombre", "id_chofer");
            Vincular(cmbUbicacion, Tabla(cn, @"SELECT id_ubicacion, nombre FROM public.cat_ubicaciones
                WHERE activo = true ORDER BY nombre", -1), "nombre", "nombre");

            cmbAlmacenamiento.Items.Clear();
            cmbAlmacenamiento.Items.AddRange(new object[] { "CONVENCIONAL", "ATMOSFERA" });

            string sqlLogos = _original.TipoCarga == "VACIOS"
                ? @"SELECT DISTINCT logo FROM (
                        SELECT logo FROM public.inventario_cajones_vacios_picolargo
                        UNION ALL
                        SELECT logo FROM public.inventario_cajones_vacios_ajenos
                    ) logos_vacios
                    WHERE logo IS NOT NULL AND BTRIM(logo) <> '' ORDER BY logo"
                : @"SELECT DISTINCT logo FROM public.inventario_cajones
                    WHERE logo IS NOT NULL AND BTRIM(logo) <> '' ORDER BY logo";
            using (var cmd = new NpgsqlCommand(sqlLogos, cn))
            using (var reader = cmd.ExecuteReader())
                while (reader.Read()) cmbLogo.Items.Add(reader.GetString(0));
            if (!cmbLogo.Items.Contains(_original.Logo) && !string.IsNullOrWhiteSpace(_original.Logo))
                cmbLogo.Items.Add(_original.Logo);
        }

        private void MostrarDatos()
        {
            var m = _original;
            lblTitulo.Text = (m.TipoMovimiento == "ENTRADA" ? "EDITAR ENTRADA" : "EDITAR SALIDA");
            lblDescripcion.Text = "Movimiento #" + m.Id + "  •  " + m.TipoCarga +
                (m.Origen.HasValue ? "  •  Entrada origen #" + m.Origen.Value : "");
            dtpFecha.Value = m.Fecha;
            txtFolio.Text = m.Folio;
            SeleccionarId(cmbProductor, m.Productor);
            cmbLogo.Text = m.Logo;
            if (!string.IsNullOrWhiteSpace(m.Almacenamiento)) cmbAlmacenamiento.SelectedItem = m.Almacenamiento;
            SeleccionarId(cmbVariedad, m.Variedad);
            cmbUbicacion.DropDownStyle = ComboBoxStyle.DropDown;
            if (!string.IsNullOrWhiteSpace(m.Ubicacion)) cmbUbicacion.Text = m.Ubicacion;
            SeleccionarId(cmbChofer, m.Chofer);
            if (!m.Chofer.HasValue && !string.IsNullOrWhiteSpace(m.NombreChofer)) cmbChofer.Text = m.NombreChofer;
            txtTipo.Text = m.TipoMovimiento + " / " + m.TipoCarga;
            nudCantidad.Value = Math.Max(nudCantidad.Minimum, Math.Min(nudCantidad.Maximum, m.Cantidad));
            txtDestino.Text = m.Destino;
            txtProcedencia.Text = m.Procedencia;
            txtObservaciones.Text = m.Observaciones;

            bool vacios = m.TipoCarga == "VACIOS";
            bool salidaVinculada = m.TipoMovimiento == "SALIDA" && m.Origen.HasValue;
            cmbLogo.DropDownStyle = vacios ? ComboBoxStyle.DropDownList : ComboBoxStyle.DropDown;
            if (!vacios)
            {
                cmbLogo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cmbLogo.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
            cmbChofer.DropDownStyle = ComboBoxStyle.DropDown;
            cmbChofer.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbChofer.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbUbicacion.DropDownStyle = ComboBoxStyle.DropDown;
            cmbUbicacion.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbUbicacion.AutoCompleteSource = AutoCompleteSource.ListItems;

            cmbAlmacenamiento.Enabled = !vacios && !salidaVinculada;
            cmbVariedad.Enabled = !vacios && !salidaVinculada;
            // Ubicación siempre editable (también en VACÍOS y en salidas vinculadas):
            // al guardar se escribe cmbUbicacion.Text; en una ENTRADA LLENOS con
            // salidas asociadas el cambio se propaga igual que productor/logo.
            cmbUbicacion.Enabled = true;
            cmbProductor.Enabled = !salidaVinculada;
            cmbLogo.Enabled = !salidaVinculada;
            txtFolio.ReadOnly = m.TipoMovimiento == "ENTRADA" && _tieneSalidas;
            nudCantidad.Enabled = !(m.TipoMovimiento == "ENTRADA" && _tieneSalidas);

            if (_tieneSalidas && m.TipoMovimiento == "ENTRADA")
            {
                lblAviso.Text = "Entrada con salidas asociadas (ver abajo): cantidad y folio bloqueados. Desde la lista puedes editar o eliminar cada salida; al eliminar, sus cajones regresan a esta entrada.";
                lblAviso.ForeColor = Color.DarkOrange;
            }
            else if (salidaVinculada)
                lblAviso.Text = "Salida de LLENOS: origen, productor, logo y variedad están ligados a la entrada original. La ubicación sí se puede cambiar en esta salida.";
            else if (vacios)
                lblAviso.Text = "VACÍOS: cambiar cantidad o logo ajustará las existencias de cajones vacíos. La ubicación también se puede cambiar.";
            else
                lblAviso.Text = "Los cambios se aplican al movimiento seleccionado, no se crea una entrada nueva.";
        }

        // ================================================================
        // SALIDAS ASOCIADAS (solo visible en ENTRADA)
        // ================================================================

        private void CargarSalidasAsociadas(NpgsqlConnection cn)
        {
            bool mostrar = _original != null && _original.TipoMovimiento == "ENTRADA";
            pnlSalidasAsociadas.Visible = mostrar;
            if (!mostrar)
                return;

            string sql = @"
                SELECT
                    id_inventario,
                    folio,
                    TO_CHAR(fecha, 'DD/MM/YYYY') AS fecha,
                    logo,
                    tipo_carga,
                    salida AS cantidad,
                    nombre_chofer,
                    observaciones,
                    TO_CHAR(fecha_registro, 'DD/MM/YYYY HH24:MI') AS registro
                FROM public.inventario_cajones
                WHERE id_entrada_origen = @id AND tipo_movimiento = 'SALIDA'
                ORDER BY fecha_registro DESC, id_inventario DESC";

            using (var cmd = new NpgsqlCommand(sql, cn))
            {
                P(cmd, "@id", NpgsqlDbType.Integer, _idMovimiento);
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    gridSalidasAsociadas.DataSource = dt;
                }
            }

            ConfigurarColumnasSalidasAsociadas();

            if (_tieneSalidas)
            {
                lblTituloSalidas.Text = "Salidas asociadas a esta entrada (doble clic o botones para editar/eliminar):";
                btnEditarSalidaAsociada.Enabled = true;
                btnEliminarSalidaAsociada.Enabled = true;
            }
            else
            {
                lblTituloSalidas.Text = "Esta entrada no tiene salidas asociadas.";
                btnEditarSalidaAsociada.Enabled = false;
                btnEliminarSalidaAsociada.Enabled = false;
            }
        }

        private void ConfigurarColumnasSalidasAsociadas()
        {
            var encabezados = new Dictionary<string, string>
            {
                { "id_inventario", "ID" },
                { "folio", "Folio" },
                { "fecha", "Fecha" },
                { "logo", "Logo" },
                { "tipo_carga", "Carga" },
                { "cantidad", "Cajones" },
                { "nombre_chofer", "Chofer" },
                { "observaciones", "Observaciones" },
                { "registro", "Registro" }
            };

            foreach (DataGridViewColumn col in gridSalidasAsociadas.Columns)
            {
                if (encabezados.TryGetValue(col.Name, out string header))
                    col.HeaderText = header;

                if (col.Name == "cantidad" || col.Name == "fecha" || col.Name == "id_inventario" || col.Name == "folio" || col.Name == "tipo_carga")
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (col.Name == "id_inventario")
                    col.Visible = false;
            }
        }

        private int? IdSalidaAsociadaSeleccionada()
        {
            if (gridSalidasAsociadas.SelectedRows.Count == 0)
                return null;

            var drv = gridSalidasAsociadas.SelectedRows[0].DataBoundItem as DataRowView;
            if (drv == null || !drv.Row.Table.Columns.Contains("id_inventario") || drv["id_inventario"] == DBNull.Value)
                return null;

            return Convert.ToInt32(drv["id_inventario"]);
        }

        private void btnEditarSalidaAsociada_Click(object sender, EventArgs e)
        {
            int? idSalida = IdSalidaAsociadaSeleccionada();
            if (!idSalida.HasValue)
            {
                MessageBox.Show(this, "Seleccione una salida asociada para editar.", "Editar salida",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var frmSalida = new EditarMovimientoCajonesForm(_idUsuario, _cadenaConexion, idSalida.Value))
            {
                if (frmSalida.ShowDialog(this) == DialogResult.OK)
                {
                    // La edición ya impactó el acumulador de la entrada; refrescar lista.
                    RecargarSalidasAsociadas();
                }
            }
        }

        private void gridSalidasAsociadas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnEditarSalidaAsociada.PerformClick();
        }

        private void RecargarSalidasAsociadas()
        {
            try
            {
                using (var cn = new NpgsqlConnection(_cadenaConexion))
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        var actual = LeerMovimiento(cn, tx, false);
                        if (actual != null)
                        {
                            _original.SalidaAcumulada = actual.SalidaAcumulada;
                            _original.Cantidad = actual.Cantidad;
                        }
                        _tieneSalidas = HaySalidas(cn, tx, _idMovimiento);
                        tx.Commit();
                    }
                    CargarSalidasAsociadas(cn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudo refrescar la lista de salidas: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminarSalidaAsociada_Click(object sender, EventArgs e)
        {
            int? idSalidaSel = IdSalidaAsociadaSeleccionada();
            if (!idSalidaSel.HasValue)
            {
                MessageBox.Show(this, "Seleccione una salida asociada para eliminar.", "Eliminar salida",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idSalida = idSalidaSel.Value;
            int idEntrada = _idMovimiento;

            // Datos de la salida a eliminar (para reversar su efecto completo)
            string folioSalida = "";
            string logoSalida = "";
            string tipoCargaSalida = "";
            int cantidadSalida = 0;
            string tipoAlmacenamientoSalida = "";

            try
            {
                using (var cn = new NpgsqlConnection(_cadenaConexion))
                {
                    cn.Open();
                    using (var cmd = new NpgsqlCommand(@"
                        SELECT folio, logo, tipo_carga, salida, tipo_almacenamiento
                        FROM public.inventario_cajones
                        WHERE id_inventario = @id AND id_entrada_origen = @origen
                          AND tipo_movimiento = 'SALIDA'", cn))
                    {
                        P(cmd, "@id", NpgsqlDbType.Integer, idSalida);
                        P(cmd, "@origen", NpgsqlDbType.Integer, idEntrada);
                        using (var dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                MessageBox.Show(this, "La salida seleccionada ya no existe o no pertenece a esta entrada.",
                                    "Eliminar salida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                RecargarSalidasAsociadas();
                                return;
                            }
                            folioSalida = Convert.ToString(dr["folio"]);
                            logoSalida = Convert.ToString(dr["logo"]);
                            tipoCargaSalida = Convert.ToString(dr["tipo_carga"]);
                            cantidadSalida = Convert.ToInt32(dr["salida"]);
                            tipoAlmacenamientoSalida = dr.IsDBNull(dr.GetOrdinal("tipo_almacenamiento")) ? "" : Convert.ToString(dr["tipo_almacenamiento"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudo leer la salida: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show(this,
                $"¿Eliminar la salida folio '{folioSalida}' (logo '{logoSalida}', {cantidadSalida} cajones)?\n\n" +
                "Sus cajones regresarán a la entrada y se recalcularán los saldos.",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using (var cn = new NpgsqlConnection(_cadenaConexion))
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        // 1) Bloquear entrada origen y leer su acumulador actual
                        BloquearEntradaOrigen(cn, tx, idEntrada);

                        int acumuladaAntes;
                        using (var cmd = new NpgsqlCommand(@"
                            SELECT COALESCE(salida, 0) FROM public.inventario_cajones
                            WHERE id_inventario = @id AND tipo_movimiento = 'ENTRADA'", cn, tx))
                        {
                            P(cmd, "@id", NpgsqlDbType.Integer, idEntrada);
                            acumuladaAntes = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2) Revalidar la salida (puede haber cambiado en paralelo)
                        int cantidadActual;
                        string logoActual;
                        string cargaActual;
                        using (var cmd = new NpgsqlCommand(@"
                            SELECT salida, logo, tipo_carga FROM public.inventario_cajones
                            WHERE id_inventario = @id AND id_entrada_origen = @origen
                              AND tipo_movimiento = 'SALIDA' FOR UPDATE", cn, tx))
                        {
                            P(cmd, "@id", NpgsqlDbType.Integer, idSalida);
                            P(cmd, "@origen", NpgsqlDbType.Integer, idEntrada);
                            using (var dr = cmd.ExecuteReader())
                            {
                                if (!dr.Read())
                                    throw new InvalidOperationException("La salida ya no existe o ya no pertenece a esta entrada.");
                                cantidadActual = Convert.ToInt32(dr["salida"]);
                                logoActual = Convert.ToString(dr["logo"]);
                                cargaActual = Convert.ToString(dr["tipo_carga"]);
                            }
                        }

                        // 3) Regresar los cajones a la entrada origen
                        using (var cmd = new NpgsqlCommand(@"
                            UPDATE public.inventario_cajones
                            SET salida = salida - @cantidad
                            WHERE id_inventario = @origen AND tipo_movimiento = 'ENTRADA'
                              AND salida >= @cantidad", cn, tx))
                        {
                            P(cmd, "@cantidad", NpgsqlDbType.Integer, cantidadActual);
                            P(cmd, "@origen", NpgsqlDbType.Integer, idEntrada);
                            if (cmd.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("El acumulador de la entrada origen no coincide con la salida; no se aplicó ningún cambio.");
                        }

                        // 4) Borrar la salida
                        using (var cmd = new NpgsqlCommand(
                            "DELETE FROM public.inventario_cajones WHERE id_inventario = @id", cn, tx))
                        {
                            P(cmd, "@id", NpgsqlDbType.Integer, idSalida);
                            if (cmd.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("No se pudo eliminar la salida.");
                        }

                        // 5) Si era VACÍOS, devolver los cajones a existencias del logo
                        if (string.Equals(cargaActual, "VACIOS", StringComparison.OrdinalIgnoreCase))
                            AjustarSaldoVacios(cn, tx, logoActual, cantidadActual);

                        // 6) Recalcular saldos derivados (igual que al guardar)
                        using (var cmd = new NpgsqlCommand("SELECT public.recalcular_inventario_saldos()", cn, tx))
                            cmd.ExecuteScalar();

                        tx.Commit();

                        _original.SalidaAcumulada = Math.Max(0, acumuladaAntes - cantidadActual);
                        _tieneSalidas = true; // se recalcula abajo al recargar
                    }
                }

                MessageBox.Show(this,
                    $"✅ Salida folio '{folioSalida}' eliminada.\n\n" +
                    $"Se regresaron {cantidadSalida} cajones a la entrada y se recalcularon los saldos.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RecargarSalidasAsociadas();
                MostrarDatos();
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(this, "No se pudo eliminar la salida: " + ex.MessageText +
                    "\nCódigo PostgreSQL: " + ex.SqlState, "Error de base de datos",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se eliminó ningún cambio. " + ex.Message,
                    "Validación / eliminación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static int? IdSeleccionado(ComboBox combo)
        {
            if (combo.SelectedValue == null || combo.SelectedValue == DBNull.Value || combo.SelectedValue is DataRowView)
                return null;
            if (int.TryParse(Convert.ToString(combo.SelectedValue), out int resultado) && resultado > 0)
                return resultado;
            return null;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_inicializando || _original == null) return;
            if (string.IsNullOrWhiteSpace(txtFolio.Text) || txtFolio.Text.Trim().Length > 50)
            {
                MessageBox.Show(this, "El folio es obligatorio y admite hasta 50 caracteres.", "Validación");
                txtFolio.Focus(); return;
            }
            if (!IdSeleccionado(cmbProductor).HasValue)
            {
                MessageBox.Show(this, "Selecciona un productor válido.", "Validación");
                cmbProductor.Focus(); return;
            }
            if (string.IsNullOrWhiteSpace(cmbLogo.Text) || cmbLogo.Text.Trim().Length > 100 || nudCantidad.Value <= 0)
            {
                MessageBox.Show(this, "Selecciona un logo válido y una cantidad mayor a cero.", "Validación");
                return;
            }
            if (_original.TipoCarga == "LLENOS" &&
                _original.TipoMovimiento == "ENTRADA" &&
                (cmbAlmacenamiento.SelectedIndex < 0 || !IdSeleccionado(cmbVariedad).HasValue))
            {
                MessageBox.Show(this, "Selecciona almacenamiento y variedad para la entrada de llenos.", "Validación");
                return;
            }
            if (string.IsNullOrWhiteSpace(cmbChofer.Text))
            {
                MessageBox.Show(this, "Selecciona o escribe el chofer.", "Validación");
                return;
            }

            btnGuardar.Enabled = false;
            try
            {
                using (var cn = new NpgsqlConnection(_cadenaConexion))
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        // Evitar modificar otro movimiento por cambios concurrentes.
                        // Para salidas LLENOS se bloquea PRIMERO la entrada origen.
                        Movimiento vistaAntes = LeerMovimiento(cn, tx, false);
                        if (vistaAntes == null) throw new InvalidOperationException("El registro fue eliminado por otro usuario.");
                        if (vistaAntes.Origen.HasValue && vistaAntes.TipoMovimiento == "SALIDA")
                            BloquearEntradaOrigen(cn, tx, vistaAntes.Origen.Value);
                        Movimiento anterior = LeerMovimiento(cn, tx, true);
                        if (anterior.Origen != vistaAntes.Origen || anterior.TipoMovimiento != _original.TipoMovimiento ||
                            anterior.TipoCarga != _original.TipoCarga)
                            throw new InvalidOperationException("El tipo u origen del movimiento cambió. Abre nuevamente la edición.");
                        if (anterior.Cantidad != _original.Cantidad || anterior.Folio != _original.Folio ||
                            anterior.Logo != _original.Logo || anterior.Productor != _original.Productor ||
                            anterior.SalidaAcumulada != _original.SalidaAcumulada)
                            throw new InvalidOperationException("Otro usuario modificó este movimiento. Cierra la ventana y vuelve a abrirlo.");

                        int cantidadNueva = (int)nudCantidad.Value;
                        string logoNuevo = cmbLogo.Text.Trim();
                        int productorNuevo = IdSeleccionado(cmbProductor).Value;
                        bool esEntrada = anterior.TipoMovimiento == "ENTRADA";
                        bool esVacios = anterior.TipoCarga == "VACIOS";
                        bool vinculada = !esEntrada && anterior.Origen.HasValue;

                        bool vinculadasActualmente = esEntrada && HaySalidas(cn, tx, anterior.Id);
                        if (vinculadasActualmente &&
                            (anterior.Cantidad != cantidadNueva || anterior.Folio != txtFolio.Text.Trim()))
                            throw new InvalidOperationException("Esta entrada ya tiene salidas asociadas: no puedes cambiar folio ni cantidad.");
                        if (esEntrada && anterior.TipoCarga == "LLENOS" && cantidadNueva < anterior.SalidaAcumulada)
                            throw new InvalidOperationException("La cantidad de entrada no puede ser menor que las salidas ya registradas.");

                        if (vinculada)
                        {
                            // La identidad y origen de una salida LLENOS no se pueden cambiar individualmente.
                            if (productorNuevo != anterior.Productor || logoNuevo != anterior.Logo)
                                throw new InvalidOperationException("El productor y logo de esta salida dependen de la entrada de origen.");
                            int delta = cantidadNueva - anterior.Cantidad;
                            if (delta != 0)
                            {
                                using (var cmd = new NpgsqlCommand(@"UPDATE public.inventario_cajones
                                   SET salida = salida + @delta
                                   WHERE id_inventario = @origen AND tipo_movimiento = 'ENTRADA'
                                     AND entrada >= salida + @delta AND salida + @delta >= 0", cn, tx))
                                {
                                    P(cmd, "@delta", NpgsqlDbType.Integer, delta);
                                    P(cmd, "@origen", NpgsqlDbType.Integer, anterior.Origen.Value);
                                    if (cmd.ExecuteNonQuery() != 1)
                                        throw new InvalidOperationException("La nueva cantidad supera el disponible de la entrada de origen.");
                                }
                            }
                        }
                        else if (esVacios)
                        {
                            // Cada movimiento VACIOS afecta el inventario por logo.
                            // Revertimos cantidad anterior y aplicamos la nueva en la misma transacción.
                            int signo = esEntrada ? +1 : -1;
                            var cambios = new Dictionary<string, int>(StringComparer.Ordinal);
                            cambios[anterior.Logo] = -signo * anterior.Cantidad;
                            if (!cambios.ContainsKey(logoNuevo)) cambios[logoNuevo] = 0;
                            cambios[logoNuevo] += signo * cantidadNueva;
                            foreach (var cambio in cambios.Where(x => x.Value != 0).OrderBy(x => x.Key))
                                AjustarSaldoVacios(cn, tx, cambio.Key, cambio.Value);
                        }

                        using (var cmd = new NpgsqlCommand(@"UPDATE public.inventario_cajones SET
                                fecha=@fecha, folio=@folio, id_productor=@productor, logo=@logo,
                                tipo_almacenamiento=@almacenamiento, id_variedad=@variedad,
                                id_chofer=@chofer, nombre_chofer=@nombreChofer,
                                destino=@destino, procedencia=@procedencia, observaciones=@observaciones,
                                ubicacion=@ubicacion, es_prestamo=@prestamo,
                                entrada=@entrada, salida=@salida
                            WHERE id_inventario=@id", cn, tx))
                        {
                            P(cmd, "@fecha", NpgsqlDbType.Date, dtpFecha.Value.Date);
                            P(cmd, "@folio", NpgsqlDbType.Varchar, txtFolio.Text.Trim());
                            P(cmd, "@productor", NpgsqlDbType.Integer, vinculada ? anterior.Productor : productorNuevo);
                            P(cmd, "@logo", NpgsqlDbType.Varchar, vinculada ? anterior.Logo : logoNuevo);
                            P(cmd, "@almacenamiento", NpgsqlDbType.Varchar,
                                vinculada || esVacios ? DbTexto(anterior.Almacenamiento) : DbTexto(cmbAlmacenamiento.Text));
                            P(cmd, "@variedad", NpgsqlDbType.Integer,
                                vinculada || esVacios ? (anterior.Variedad.HasValue ? (object)anterior.Variedad.Value : DBNull.Value) :
                                (IdSeleccionado(cmbVariedad).HasValue ? (object)IdSeleccionado(cmbVariedad).Value : DBNull.Value));
                            P(cmd, "@chofer", NpgsqlDbType.Integer,
                                IdSeleccionado(cmbChofer).HasValue ? (object)IdSeleccionado(cmbChofer).Value : DBNull.Value);
                            P(cmd, "@nombreChofer", NpgsqlDbType.Varchar, DbTexto(cmbChofer.Text));
                            P(cmd, "@destino", NpgsqlDbType.Varchar, DbTexto(txtDestino.Text));
                            P(cmd, "@procedencia", NpgsqlDbType.Varchar, DbTexto(txtProcedencia.Text));
                            P(cmd, "@observaciones", NpgsqlDbType.Text, DbTexto(txtObservaciones.Text));
                            P(cmd, "@ubicacion", NpgsqlDbType.Varchar, DbTexto(cmbUbicacion.Text));
                            P(cmd, "@prestamo", NpgsqlDbType.Boolean,
                                (vinculada ? anterior.Logo : logoNuevo).IndexOf("PICOLARGO", StringComparison.OrdinalIgnoreCase) >= 0);
                            P(cmd, "@entrada", NpgsqlDbType.Integer, esEntrada ? cantidadNueva : 0);
                            P(cmd, "@salida", NpgsqlDbType.Integer, esEntrada ? anterior.SalidaAcumulada : cantidadNueva);
                            P(cmd, "@id", NpgsqlDbType.Integer, anterior.Id);
                            if (cmd.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("No se logró actualizar el movimiento.");
                        }

                        // Cambios de identidad en entrada LLENOS se reflejan en sus salidas,
                        // sin tocar el folio, fecha, chofer, destino ni cantidad propios de cada salida.
                        if (esEntrada && anterior.TipoCarga == "LLENOS" && vinculadasActualmente)
                        {
                            using (var cmd = new NpgsqlCommand(@"UPDATE public.inventario_cajones
                                SET id_productor=@productor, logo=@logo,
                                    tipo_almacenamiento=@almacenamiento,
                                    id_variedad=@variedad, ubicacion=@ubicacion, es_prestamo=@prestamo
                                WHERE id_entrada_origen=@origen AND tipo_movimiento='SALIDA'", cn, tx))
                            {
                                P(cmd, "@productor", NpgsqlDbType.Integer, productorNuevo);
                                P(cmd, "@logo", NpgsqlDbType.Varchar, logoNuevo);
                                P(cmd, "@almacenamiento", NpgsqlDbType.Varchar, DbTexto(cmbAlmacenamiento.Text));
                                P(cmd, "@variedad", NpgsqlDbType.Integer, IdSeleccionado(cmbVariedad).Value);
                                P(cmd, "@ubicacion", NpgsqlDbType.Varchar, DbTexto(cmbUbicacion.Text));
                                P(cmd, "@prestamo", NpgsqlDbType.Boolean, logoNuevo.IndexOf("PICOLARGO", StringComparison.OrdinalIgnoreCase) >= 0);
                                P(cmd, "@origen", NpgsqlDbType.Integer, anterior.Id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        // Igual que los movimientos nuevos: regenerar los saldos derivados.
                        using (var cmd = new NpgsqlCommand("SELECT public.recalcular_inventario_saldos()", cn, tx))
                            cmd.ExecuteScalar();
                        tx.Commit();
                    }
                }

                // Solo al terminar la transacción correctamente.
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(this, "No se pudo guardar: " + ex.MessageText + "\nCódigo PostgreSQL: " + ex.SqlState,
                    "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnGuardar.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se guardó ningún cambio. " + ex.Message,
                    "Validación / edición", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnGuardar.Enabled = true;
            }
        }

        private static void BloquearEntradaOrigen(NpgsqlConnection cn, NpgsqlTransaction tx, int idOrigen)
        {
            using (var cmd = new NpgsqlCommand(@"SELECT id_inventario FROM public.inventario_cajones
                WHERE id_inventario=@id AND tipo_movimiento='ENTRADA' FOR UPDATE", cn, tx))
            {
                P(cmd, "@id", NpgsqlDbType.Integer, idOrigen);
                if (cmd.ExecuteScalar() == null)
                    throw new InvalidOperationException("No se encontró la entrada de origen.");
            }
        }

        private void AjustarSaldoVacios(NpgsqlConnection cn, NpgsqlTransaction tx, string logo, int delta)
        {
            // La tabla de saldos depende del logo: PICOLARGO = empresa, resto = ajeno
            string tablaVacios = !string.IsNullOrEmpty(logo) && logo.ToUpper().Contains("PICOLARGO")
                ? "inventario_cajones_vacios_picolargo"
                : "inventario_cajones_vacios_ajenos";

            using (var cmd = new NpgsqlCommand($@"UPDATE public.{tablaVacios}
                SET cantidad=cantidad+@delta, actualizado_por=@usuario,
                    fecha_actualizacion=NOW()
                WHERE logo=@logo AND cantidad+@delta>=0", cn, tx))
            {
                P(cmd, "@delta", NpgsqlDbType.Integer, delta);
                P(cmd, "@logo", NpgsqlDbType.Varchar, logo);
                P(cmd, "@usuario", NpgsqlDbType.Integer, _idUsuario);
                int filas = cmd.ExecuteNonQuery();
                if (filas != 1)
                    throw new InvalidOperationException("No se pudo ajustar el inventario de vacíos del logo '" +
                        logo + "'. Verifica que exista una sola fila para ese logo y tenga saldo suficiente.");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
