using MetroFramework;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Almacen
{
    public partial class EditarMovimientoCajonesForm : MetroForm
    {
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private int idMovimiento;

        // Datos del registro a editar
        private DataRowView registroActual;
        private bool esEntrada;
        private bool tieneSalidas;
        private string foliosSalidasAsociadas = "";
        private int cantidadEntradaOriginal;
        private int cantidadSalidaOriginal;

        private string logoOriginal = "";
        private string tipoCargaOriginal = "";

        public EditarMovimientoCajonesForm(int idUsuario, string connString, int idInventario)
        {
            InitializeComponent();
            this.idUsuarioActual = idUsuario;
            this.connectionString = connString;
            this.idMovimiento = idInventario;
            this.dbHelper = new DatabaseHelper(connectionString);

            this.StartPosition = FormStartPosition.CenterParent;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "✏️ Editar Movimiento de Cajones";
        }

        private void EditarMovimientoCajonesForm_Load(object sender, EventArgs e)
        {
            try
            {
                CargarCatalogos();
                CargarRegistro();

                if (esEntrada)
                {
                    VerificarSalidasAsociadas();
                }

                AplicarReglasEdicion();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar formulario: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        // ================================================================
        // CARGAR CATÁLOGOS
        // ================================================================
        private void CargarCatalogos()
        {
            // Productores
            string qProd = @"SELECT id_productor, nombre FROM cat_productores WHERE activo = true ORDER BY nombre";
            DataTable dtProd = dbHelper.ExecuteSelectQuery(qProd);
            cmbProductor.DataSource = dtProd;
            cmbProductor.DisplayMember = "nombre";
            cmbProductor.ValueMember = "id_productor";

            // Variedades
            string qVar = @"SELECT id_variedad, nombre FROM cat_variedades WHERE activo = true ORDER BY nombre";
            DataTable dtVar = dbHelper.ExecuteSelectQuery(qVar);
            cmbVariedad.DataSource = dtVar;
            cmbVariedad.DisplayMember = "nombre";
            cmbVariedad.ValueMember = "id_variedad";

            // Choferes
            string qCho = @"SELECT id_chofer, nombre FROM cat_choferes WHERE activo = true ORDER BY nombre";
            DataTable dtCho = dbHelper.ExecuteSelectQuery(qCho);
            cmbChofer.DataSource = dtCho;
            cmbChofer.DisplayMember = "nombre";
            cmbChofer.ValueMember = "id_chofer";

            //logos
            DatabaseHelper dbHelper2 = new DatabaseHelper(connectionString);

            string query2 = @"SELECT id_cajon_vacio, logo FROM public.inventario_cajones_vacios_picolargo ORDER BY id_cajon_vacio ASC";
            dbHelper2.LoadDataIntoComboBox(query2, CbLogoEntrada, "logo", "id_cajon_vacio");

            CbLogoEntrada.SelectedIndex = -1;
            CbLogoEntrada.Text = "";

            // Tipo de almacenamiento
            cmbTipoAlmacenamiento.Items.Clear();
            cmbTipoAlmacenamiento.Items.Add("ATMOSFERA");
            cmbTipoAlmacenamiento.Items.Add("CONVENCIONAL");

            // Tipo de carga
            cmbTipoCarga.Items.Clear();
            cmbTipoCarga.Items.Add("LLENOS");
            cmbTipoCarga.Items.Add("VACIOS");

            // Ubicaciones
            string queryUbicaciones = @"
                    SELECT u.id_ubicacion, u.nombre, u.tipo, tu.nombre AS tipo_nombre
                    FROM cat_ubicaciones u
                    JOIN cat_tipos_ubicacion tu ON u.tipo = tu.id_tipo_ubicacion
                    WHERE u.activo = true
                    ORDER BY u.nombre";

            DataTable dtUbicaciones = dbHelper.ExecuteSelectQuery(queryUbicaciones);
            cmbUbicacion.DataSource = dtUbicaciones;
            cmbUbicacion.DisplayMember = "nombre";
            cmbUbicacion.ValueMember = "id_ubicacion";
            cmbUbicacion.SelectedIndex = -1;
        }

        // ================================================================
        // CARGAR REGISTRO DESDE v_movimientos_cajones
        // ================================================================
        private void CargarRegistro()
        {
            string query = @"
        SELECT 
            mv.id_inventario, mv.fecha, mv.folio, mv.id_productor, mv.productor,
            mv.id_variedad, mv.variedad, mv.logo, mv.tipo_almacenamiento,
            mv.tipo_movimiento, mv.entrada, mv.salida, mv.tipo_carga,
            mv.destino, mv.procedencia, mv.chofer, mv.observaciones,
            mv.ubicacion, mv.id_entrada_origen, mv.es_prestamo,
            vc.id_cajon_vacio   -- ✅ NUEVO: buscar el id del logo en el catálogo de vacíos
        FROM v_movimientos_cajones mv
        LEFT JOIN inventario_cajones_vacios_picolargo vc 
               ON vc.logo = mv.logo
        WHERE mv.id_inventario = @id";

            NpgsqlParameter[] p = { new NpgsqlParameter("@id", idMovimiento) };
            DataTable dt = dbHelper.ExecuteSelectQuery(query, p);

            if (dt == null || dt.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "No se encontró el movimiento.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            DataRow dr = dt.Rows[0];
            registroActual = dt.DefaultView[0];

            esEntrada = dr["tipo_movimiento"].ToString() == "ENTRADA";
            cantidadEntradaOriginal = dr["entrada"] != DBNull.Value ? Convert.ToInt32(dr["entrada"]) : 0;
            cantidadSalidaOriginal = dr["salida"] != DBNull.Value ? Convert.ToInt32(dr["salida"]) : 0;

            logoOriginal = dr["logo"]?.ToString() ?? "";
            tipoCargaOriginal = dr["tipo_carga"]?.ToString() ?? "";

            // Poblar controles
            lblTitulo.Text = esEntrada ? "✏️ EDITAR ENTRADA" : "✏️ EDITAR SALIDA";
            lblTitulo.ForeColor = esEntrada ? Color.DarkGreen : Color.DarkRed;

            dtpFecha.Value = dr["fecha"] != DBNull.Value ? Convert.ToDateTime(dr["fecha"]) : DateTime.Now;
            txtFolio.Text = dr["folio"]?.ToString() ?? "";
            cmbProductor.SelectedValue = dr["id_productor"] != DBNull.Value ? Convert.ToInt32(dr["id_productor"]) : (object)null;
            if (dr["id_cajon_vacio"] != DBNull.Value)
            {
                CbLogoEntrada.SelectedValue = Convert.ToInt32(dr["id_cajon_vacio"]);
            }
            else
            {
                // No se encontró el logo en el catálogo de vacíos; mostrar el texto directamente
                CbLogoEntrada.SelectedIndex = -1;
                CbLogoEntrada.Text = dr["logo"]?.ToString() ?? "";
            }
            cmbTipoAlmacenamiento.SelectedItem = dr["tipo_almacenamiento"]?.ToString();
            cmbVariedad.SelectedValue = dr["id_variedad"] != DBNull.Value ? Convert.ToInt32(dr["id_variedad"]) : (object)null;
            cmbUbicacion.Text = dr["ubicacion"]?.ToString() ?? "";
            cmbChofer.Text = dr["chofer"]?.ToString() ?? "";
            txtDestino.Text = dr["destino"]?.ToString() ?? "";
            txtProcedencia.Text = dr["procedencia"]?.ToString() ?? "";
            cmbTipoCarga.SelectedItem = dr["tipo_carga"]?.ToString();
            txtObservaciones.Text = dr["observaciones"]?.ToString() ?? "";

            // Cantidades
            nudEntrada.Value = cantidadEntradaOriginal;
            nudSalida.Value = cantidadSalidaOriginal;

            // Mostrar solo el que corresponde
            nudEntrada.Visible = esEntrada;
            nudSalida.Visible = !esEntrada;
            lblCantidadEntrada.Visible = esEntrada;
            lblCantidadSalida.Visible = !esEntrada;
        }

        /// <summary>
        /// Ajusta el inventario de cajones vacíos de Picolargo cuando se edita una SALIDA VACIOS.
        /// Considera los casos:
        ///  - Solo cambia la cantidad (mismo logo).
        ///  - Cambia el logo (se regresa al viejo y se resta del nuevo).
        /// </summary>
        private void AjustarInventarioVaciosPicolargoSalida()
        {
            // Solo aplica si es SALIDA de tipo VACIOS
            if (esEntrada) return;
            if (tipoCargaOriginal != "VACIOS") return;

            string logoNuevo = CbLogoEntrada.Text?.Trim() ?? "";
            int cantidadNueva = (int)nudSalida.Value;
            int cantidadOriginal = cantidadSalidaOriginal;

            if (string.IsNullOrEmpty(logoNuevo))
            {
                MetroMessageBox.Show(this,
                    "No se puede ajustar el inventario porque el logo está vacío.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ================================================================
            // CASO 1: MISMO LOGO → Ajustar solo la diferencia
            // ================================================================
            if (string.Equals(logoNuevo, logoOriginal, StringComparison.OrdinalIgnoreCase))
            {
                int diferencia = cantidadNueva - cantidadOriginal;
                if (diferencia == 0) return; // Nada que ajustar

                // Obtener la cantidad disponible actual
                string qCheck = @"SELECT cantidad FROM inventario_cajones_vacios_picolargo WHERE logo = @logo";
                NpgsqlParameter[] pCheck = { new NpgsqlParameter("@logo", logoNuevo) };
                DataTable dt = dbHelper.ExecuteSelectQuery(qCheck, pCheck);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this,
                        $"⚠️ No se encontró el logo '{logoNuevo}' en el inventario de vacíos.",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int cantidadDisponible = Convert.ToInt32(dt.Rows[0]["cantidad"]);
                int nuevaCantidad = cantidadDisponible - diferencia;

                if (nuevaCantidad < 0)
                {
                    MetroMessageBox.Show(this,
                        $"❌ No hay suficientes cajones vacíos disponibles para aumentar la salida.\n\n" +
                        $"📦 Disponibles: {cantidadDisponible}\n" +
                        $"📋 Aumento solicitado: {diferencia}\n" +
                        $"📊 Faltante: {Math.Abs(nuevaCantidad)}",
                        "Inventario Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string qUpd = @"UPDATE inventario_cajones_vacios_picolargo 
                        SET cantidad = @cant, 
                            fecha_actualizacion = NOW(), 
                            actualizado_por = @usr
                        WHERE logo = @logo";

                NpgsqlParameter[] pUpd = {
            new NpgsqlParameter("@cant", NpgsqlTypes.NpgsqlDbType.Integer) { Value = nuevaCantidad },
            new NpgsqlParameter("@usr", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logoNuevo }
        };
                dbHelper.ExecuteNonQuery(qUpd, pUpd);
            }
            // ================================================================
            // CASO 2: CAMBIÓ EL LOGO
            //   - Regresar la cantidad original al logo viejo
            //   - Restar la cantidad nueva del logo nuevo
            // ================================================================
            else
            {
                // 2.a) Verificar que el logo nuevo tenga suficiente disponible
                string qCheckNuevo = @"SELECT cantidad FROM inventario_cajones_vacios_picolargo WHERE logo = @logo";
                NpgsqlParameter[] pCheckNuevo = { new NpgsqlParameter("@logo", logoNuevo) };
                DataTable dtNuevo = dbHelper.ExecuteSelectQuery(qCheckNuevo, pCheckNuevo);

                if (dtNuevo == null || dtNuevo.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this,
                        $"⚠️ El logo '{logoNuevo}' no existe en el inventario de cajones vacíos.\n\n" +
                        "Verifique que el logo sea correcto o regístrelo primero.",
                        "Logo no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int cantidadDisponibleNuevo = Convert.ToInt32(dtNuevo.Rows[0]["cantidad"]);
                if (cantidadDisponibleNuevo < cantidadNueva)
                {
                    MetroMessageBox.Show(this,
                        $"❌ No hay suficientes cajones vacíos del logo '{logoNuevo}'.\n\n" +
                        $"📦 Disponibles: {cantidadDisponibleNuevo}\n" +
                        $"📋 Solicitados: {cantidadNueva}",
                        "Inventario Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2.b) Regresar la cantidad original al logo viejo
                string qDevolver = @"
            UPDATE inventario_cajones_vacios_picolargo 
            SET cantidad = cantidad + @cant, 
                fecha_actualizacion = NOW(), 
                actualizado_por = @usr,
                observaciones = COALESCE(observaciones, '') || 
                                CASE WHEN observaciones IS NOT NULL THEN E'\n' ELSE '' END ||
                                'Ajuste por edición de salida. Logo cambiado de ' || @logoViejo || ' a ' || @logoNuevo
            WHERE logo = @logo";

                NpgsqlParameter[] pDevolver = {
            new NpgsqlParameter("@cant", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadOriginal },
            new NpgsqlParameter("@usr", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logoOriginal },
            new NpgsqlParameter("@logoViejo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logoOriginal },
            new NpgsqlParameter("@logoNuevo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logoNuevo }
        };
                dbHelper.ExecuteNonQuery(qDevolver, pDevolver);

                // 2.c) Restar la cantidad nueva del logo nuevo
                string qRestar = @"
            UPDATE inventario_cajones_vacios_picolargo 
            SET cantidad = cantidad - @cant, 
                fecha_actualizacion = NOW(), 
                actualizado_por = @usr,
                observaciones = COALESCE(observaciones, '') || 
                                CASE WHEN observaciones IS NOT NULL THEN E'\n' ELSE '' END ||
                                'Ajuste por edición de salida. Logo cambiado de ' || @logoViejo || ' a ' || @logoNuevo
            WHERE logo = @logo";

                NpgsqlParameter[] pRestar = {
            new NpgsqlParameter("@cant", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cantidadNueva },
            new NpgsqlParameter("@usr", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
            new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logoNuevo },
            new NpgsqlParameter("@logoViejo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logoOriginal },
            new NpgsqlParameter("@logoNuevo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = logoNuevo }
        };
                dbHelper.ExecuteNonQuery(qRestar, pRestar);
            }
        }

        // ================================================================
        // VERIFICAR SI LA ENTRADA TIENE SALIDAS
        // ================================================================
        private void VerificarSalidasAsociadas()
        {
            string query = @"
                SELECT 
                    EXISTS(SELECT 1 FROM inventario_cajones 
                           WHERE id_entrada_origen = @id AND tipo_movimiento = 'SALIDA') AS tiene,
                    COALESCE((SELECT string_agg(folio, ', ' ORDER BY folio)
                              FROM inventario_cajones
                              WHERE id_entrada_origen = @id AND tipo_movimiento = 'SALIDA'), '') AS folios";

            NpgsqlParameter[] p = { new NpgsqlParameter("@id", idMovimiento) };
            DataTable dt = dbHelper.ExecuteSelectQuery(query, p);

            if (dt != null && dt.Rows.Count > 0)
            {
                tieneSalidas = Convert.ToBoolean(dt.Rows[0]["tiene"]);
                foliosSalidasAsociadas = dt.Rows[0]["folios"].ToString();

                if (tieneSalidas)
                {
                    lblSalidasAsociadas.Text =
                        $"⚠️ Esta entrada tiene las siguientes salidas asociadas:\n" +
                        $"{foliosSalidasAsociadas}\n\n" +
                        "No podrá modificar la CANTIDAD. Si necesita cambiar la cantidad, " +
                        "elimine o edite primero esas salidas.";
                    lblSalidasAsociadas.ForeColor = Color.DarkOrange;
                    lblSalidasAsociadas.Visible = true;
                }
                else
                {
                    lblSalidasAsociadas.Visible = false;
                }
            }
        }

        // ================================================================
        // APLICAR REGLAS DE EDICIÓN
        // ================================================================
        private void AplicarReglasEdicion()
        {
            if (esEntrada)
            {
                // Solo bloquear cantidad si tiene salidas
                nudEntrada.Enabled = !tieneSalidas;

                // El folio de la entrada no se puede editar si tiene salidas
                // (porque se propaga a las salidas y podría duplicar)
                txtFolio.Enabled = !tieneSalidas;

                if (tieneSalidas)
                {
                    nudEntrada.BackColor = Color.LightGray;
                    txtFolio.BackColor = Color.LightGray;
                }
            }
            else
            {
                // Es una SALIDA
                // Si es salida VACIOS, ciertos campos no aplican
                string tipoCarga = cmbTipoCarga.SelectedItem?.ToString() ?? "";
                if (tipoCarga == "VACIOS")
                {
                    cmbVariedad.Enabled = false;
                    cmbTipoAlmacenamiento.Enabled = false;
                    cmbUbicacion.Enabled = false;
                }

                // La cantidad de salida siempre se puede editar
                // (aunque si tiene id_entrada_origen, hay que actualizar el saldo de la entrada origen)
            }
        }

        // ================================================================
        // GUARDAR
        // ================================================================
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones básicas
                if (string.IsNullOrWhiteSpace(txtFolio.Text))
                {
                    MetroMessageBox.Show(this, "El folio es obligatorio.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbProductor.SelectedIndex < 0)
                {
                    MetroMessageBox.Show(this, "Seleccione un productor.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validar cambio de cantidad en entrada con salidas
                if (esEntrada && tieneSalidas && (int)nudEntrada.Value != cantidadEntradaOriginal)
                {
                    MetroMessageBox.Show(this,
                        $"❌ No se puede modificar la cantidad de esta entrada.\n\n" +
                        $"Tiene las siguientes salidas asociadas:\n{foliosSalidasAsociadas}\n\n" +
                        $"Elimine o edite primero esas salidas para poder cambiar la cantidad.",
                        "Operación no permitida",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // ================================================================
                // ✅ VALIDACIÓN PREVIA: SALIDA VACIOS (verificar inventario suficiente)
                // ================================================================
                if (!esEntrada && tipoCargaOriginal == "VACIOS" && cmbTipoCarga.SelectedItem?.ToString() == "VACIOS")
                {
                    string logoNuevo = CbLogoEntrada.Text?.Trim() ?? "";
                    int cantidadNueva = (int)nudSalida.Value;

                    if (!string.IsNullOrEmpty(logoNuevo))
                    {
                        // Mismo logo: verificar que haya suficientes para el aumento
                        if (string.Equals(logoNuevo, logoOriginal, StringComparison.OrdinalIgnoreCase))
                        {
                            int diferencia = cantidadNueva - cantidadSalidaOriginal;
                            if (diferencia > 0)
                            {
                                string qCheck = @"SELECT cantidad FROM inventario_cajones_vacios_picolargo WHERE logo = @logo";
                                NpgsqlParameter[] pCheck = { new NpgsqlParameter("@logo", logoNuevo) };
                                DataTable dt = dbHelper.ExecuteSelectQuery(qCheck, pCheck);
                                int disponible = (dt != null && dt.Rows.Count > 0) ? Convert.ToInt32(dt.Rows[0]["cantidad"]) : 0;

                                if (disponible < diferencia)
                                {
                                    MetroMessageBox.Show(this,
                                        $"❌ No hay suficientes cajones vacíos disponibles para aumentar la salida.\n\n" +
                                        $"📦 Disponibles: {disponible}\n" +
                                        $"📋 Aumento solicitado: {diferencia}",
                                        "Inventario Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }
                        // Logo diferente: verificar el nuevo logo
                        else
                        {
                            string qCheck = @"SELECT cantidad FROM inventario_cajones_vacios_picolargo WHERE logo = @logo";
                            NpgsqlParameter[] pCheck = { new NpgsqlParameter("@logo", logoNuevo) };
                            DataTable dt = dbHelper.ExecuteSelectQuery(qCheck, pCheck);

                            if (dt == null || dt.Rows.Count == 0)
                            {
                                MetroMessageBox.Show(this,
                                    $"⚠️ El logo '{logoNuevo}' no existe en el inventario de cajones vacíos.\n\n" +
                                    "Verifique el logo o regístrelo primero.",
                                    "Logo no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            int disponible = Convert.ToInt32(dt.Rows[0]["cantidad"]);
                            if (disponible < cantidadNueva)
                            {
                                MetroMessageBox.Show(this,
                                    $"❌ No hay suficientes cajones vacíos del logo '{logoNuevo}'.\n\n" +
                                    $"📦 Disponibles: {disponible}\n" +
                                    $"📋 Solicitados: {cantidadNueva}",
                                    "Inventario Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                    }
                }
                // Confirmación
                var confirm = MetroMessageBox.Show(this,
                    "¿Está seguro de guardar los cambios?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                // ================================================================
                // LLAMAR A LA FUNCIÓN actualizar_inventario_cajones
                // ================================================================
                string query = @"
                    SELECT * FROM public.actualizar_inventario_cajones(
                        @id_inventario,
                        @fecha,
                        @folio,
                        @id_productor,
                        @logo,
                        @tipo_almacenamiento,
                        @id_variedad,
                        @id_chofer,
                        @nombre_chofer,
                        @destino,
                        @procedencia,
                        @observaciones,
                        @entrada,
                        @salida,
                        @tipo_carga,
                        @tipo_movimiento,
                        @registrado_por,
                        @es_prestamo,
                        @ubicacion
                    )";

                object idVariedad = cmbVariedad.SelectedValue ?? DBNull.Value;
                object idChofer = cmbChofer.SelectedValue ?? DBNull.Value;

                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_inventario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idMovimiento },
                    new NpgsqlParameter("@fecha", NpgsqlTypes.NpgsqlDbType.Date) { Value = dtpFecha.Value.Date },
                    new NpgsqlParameter("@folio", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = txtFolio.Text.Trim() },
                    new NpgsqlParameter("@id_productor", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Convert.ToInt32(cmbProductor.SelectedValue) },
                    new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrWhiteSpace(CbLogoEntrada.Text) ? (object)DBNull.Value : CbLogoEntrada.Text.Trim() },
                    new NpgsqlParameter("@tipo_almacenamiento", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = cmbTipoAlmacenamiento.SelectedItem?.ToString() ?? (object)DBNull.Value },
                    new NpgsqlParameter("@id_variedad", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idVariedad != null && idVariedad != DBNull.Value ? (object)Convert.ToInt32(idVariedad) : DBNull.Value },
                    new NpgsqlParameter("@id_chofer", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idChofer != null && idChofer != DBNull.Value ? (object)Convert.ToInt32(idChofer) : DBNull.Value },
                    new NpgsqlParameter("@nombre_chofer", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrWhiteSpace(cmbChofer.Text) ? (object)DBNull.Value : cmbChofer.Text.Trim() },
                    new NpgsqlParameter("@destino", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrWhiteSpace(txtDestino.Text) ? (object)DBNull.Value : txtDestino.Text.Trim() },
                    new NpgsqlParameter("@procedencia", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrWhiteSpace(txtProcedencia.Text) ? (object)DBNull.Value : txtProcedencia.Text.Trim() },
                    new NpgsqlParameter("@observaciones", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrWhiteSpace(txtObservaciones.Text) ? (object)DBNull.Value : txtObservaciones.Text.Trim() },
                    new NpgsqlParameter("@entrada", NpgsqlTypes.NpgsqlDbType.Integer) { Value = esEntrada ? (object)(int)nudEntrada.Value : DBNull.Value },
                    new NpgsqlParameter("@salida", NpgsqlTypes.NpgsqlDbType.Integer) { Value = !esEntrada ? (object)(int)nudSalida.Value : DBNull.Value },
                    new NpgsqlParameter("@tipo_carga", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = cmbTipoCarga.SelectedItem?.ToString() ?? (object)DBNull.Value },
                    new NpgsqlParameter("@tipo_movimiento", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = esEntrada ? "ENTRADA" : "SALIDA" },
                    new NpgsqlParameter("@registrado_por", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuarioActual },
                    new NpgsqlParameter("@es_prestamo", NpgsqlTypes.NpgsqlDbType.Boolean) { Value = !string.IsNullOrWhiteSpace(CbLogoEntrada.Text) && CbLogoEntrada.Text.ToUpper().Contains("PICOLARGO") },
                    new NpgsqlParameter("@ubicacion", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = string.IsNullOrWhiteSpace(cmbUbicacion.Text) ? (object)DBNull.Value : cmbUbicacion.Text.Trim() }
                };

                DataTable dtResult = dbHelper.ExecuteSelectQuery(query, parameters);

                if (dtResult != null && dtResult.Rows.Count > 0)
                {
                    int filasActualizadas = Convert.ToInt32(dtResult.Rows[0]["out_filas_actualizadas"]);

                    // Si es una SALIDA con id_entrada_origen, ajustar el saldo de la entrada origen
                    if (!esEntrada)
                    {
                        AjustarSaldoEntradaOrigen();

                        // ✅ NUEVO: Si es SALIDA VACIOS, ajustar inventario_cajones_vacios_picolargo
                        AjustarInventarioVaciosPicolargoSalida();
                    }

                    // Si es ENTRADA de tipo VACIOS, actualizar inventario_cajones_vacios_picolargo
                    if (esEntrada && cmbTipoCarga.SelectedItem?.ToString() == "VACIOS")
                    {
                        ActualizarInventarioVaciosPicolargo();
                    }

                    MetroMessageBox.Show(this,
                        $"✅ Movimiento actualizado correctamente.\n\n" +
                        $"Filas afectadas: {filasActualizadas}",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dbHelper.RecalcularInventarioSaldos();
                    if (this.Owner is Form1 form1)
                    {
                        form1.CargarResumenMovimientosCajones();
                        form1.CargarResumenCajones();
                        form1.CargarResumenStorageType();
                    }
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MetroMessageBox.Show(this, "No se pudo actualizar el movimiento.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MetroMessageBox.Show(this,
                    "❌ El folio ya existe. Verifique que no esté duplicado.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al guardar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // AJUSTAR SALDO DE LA ENTRADA ORIGEN (cuando se edita una SALIDA LLENOS)
        // ================================================================
        private void AjustarSaldoEntradaOrigen()
        {
            // Solo aplica si la salida tiene id_entrada_origen (LLENOS)
            object idOrigenObj = registroActual["id_entrada_origen"];
            if (idOrigenObj == null || idOrigenObj == DBNull.Value) return;

            int idEntradaOrigen = Convert.ToInt32(idOrigenObj);
            int cantidadNueva = (int)nudSalida.Value;
            int diferencia = cantidadNueva - cantidadSalidaOriginal;

            if (diferencia == 0) return; // No hubo cambio en la cantidad

            // La entrada origen tiene un campo "salida" que acumula las salidas asociadas.
            // Hay que ajustarlo con la diferencia.
            string query = @"
                UPDATE inventario_cajones 
                SET salida = salida + @diferencia
                WHERE id_inventario = @id_origen";

            NpgsqlParameter[] p = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@diferencia", NpgsqlTypes.NpgsqlDbType.Integer) { Value = diferencia },
                new NpgsqlParameter("@id_origen", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idEntradaOrigen }
            };

            dbHelper.ExecuteNonQuery(query, p);
        }

        // ================================================================
        // ACTUALIZAR inventario_cajones_vacios_picolargo (si es entrada VACIOS)
        // ================================================================
        private void ActualizarInventarioVaciosPicolargo()
        {
            int diferencia = (int)nudEntrada.Value - cantidadEntradaOriginal;
            if (diferencia == 0) return;

            string logo = CbLogoEntrada.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(logo)) return;

            // Verificar si existe
            string qCheck = @"SELECT cantidad FROM inventario_cajones_vacios_picolargo WHERE logo = @logo";
            NpgsqlParameter[] pCheck = { new NpgsqlParameter("@logo", logo) };
            DataTable dt = dbHelper.ExecuteSelectQuery(qCheck, pCheck);

            if (dt != null && dt.Rows.Count > 0)
            {
                int cantidadActual = Convert.ToInt32(dt.Rows[0]["cantidad"]);
                int nuevaCantidad = cantidadActual + diferencia;
                if (nuevaCantidad < 0) nuevaCantidad = 0;

                string qUpd = @"UPDATE inventario_cajones_vacios_picolargo 
                                SET cantidad = @cant, fecha_actualizacion = NOW(), actualizado_por = @usr
                                WHERE logo = @logo";
                NpgsqlParameter[] pUpd = {
                    new NpgsqlParameter("@cant", nuevaCantidad),
                    new NpgsqlParameter("@usr", idUsuarioActual),
                    new NpgsqlParameter("@logo", logo)
                };
                dbHelper.ExecuteNonQuery(qUpd, pUpd);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}