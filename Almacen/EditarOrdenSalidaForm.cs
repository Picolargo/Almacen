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
    public partial class EditarOrdenSalidaForm : MetroForm
    {
        // ================================================================
        // VARIABLES
        // ================================================================
        private DatabaseHelper dbHelper;
        private string connectionString;
        private int idUsuarioActual;
        private string nombreUsuarioActual;

        private int idOrdenSalida;
        private string tipoSalidaOriginal;   // PRODUCCION | VENTAS
        private DataTable dtDetalleOrden;
        private DataTable dtEntradasDisponiblesOS;

        // Respaldo del saldo original de los lotes disponibles
        private DataTable dtEntradasDisponiblesOS_Original;

        // Snapshot para calcular reversiones al guardar
        private int totalCajonesOriginal = 0;
        private decimal pesoNetoOriginal = 0;
        private List<(string logo, int cantidad)> detalleOriginal = new List<(string, int)>();

        // ================================================================
        // CONSTRUCTOR
        // ================================================================
        public EditarOrdenSalidaForm(int idUsuario, string nombreUsuario, string connString, int idOrden)
        {
            InitializeComponent();
            this.idUsuarioActual = idUsuario;
            this.nombreUsuarioActual = nombreUsuario;
            this.connectionString = connString;
            this.dbHelper = new DatabaseHelper(connectionString);
            this.idOrdenSalida = idOrden;

            // ✅ Inicializar SIEMPRE antes de cualquier carga
            dtDetalleOrden = new DataTable();
            dtDetalleOrden.Columns.Add("id_entrada", typeof(int));
            dtDetalleOrden.Columns.Add("lote", typeof(string));
            dtDetalleOrden.Columns.Add("logo", typeof(string));
            dtDetalleOrden.Columns.Add("peso_promedio", typeof(decimal));
            dtDetalleOrden.Columns.Add("cantidad_cajones", typeof(int));
            dtDetalleOrden.Columns.Add("semaforo", typeof(string));
            dtDetalleOrden.Columns.Add("costo", typeof(decimal));
            dtDetalleOrden.Columns.Add("fecha_entrada", typeof(DateTime));
            dtDetalleOrden.Columns.Add("tamanio", typeof(string));

            this.StartPosition = FormStartPosition.CenterParent;
            ConfigurarEstilos();
            CargarOrden();
        }

        // ================================================================
        // CONFIGURACIÓN
        // ================================================================
        private void ConfigurarEstilos()
        {
            gridDetalleOrden.AutoGenerateColumns = false;
            gridDetalleOrden.AllowUserToAddRows = false;
            gridDetalleOrden.AllowUserToDeleteRows = false;
            gridDetalleOrden.ReadOnly = true;
            gridDetalleOrden.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDetalleOrden.RowHeadersVisible = false;
            gridDetalleOrden.MultiSelect = false;
            gridDetalleOrden.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            gridEntradasDisponibles.AutoGenerateColumns = false;
            gridEntradasDisponibles.AllowUserToAddRows = false;
            gridEntradasDisponibles.AllowUserToDeleteRows = false;
            gridEntradasDisponibles.ReadOnly = true;
            gridEntradasDisponibles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridEntradasDisponibles.RowHeadersVisible = false;
            gridEntradasDisponibles.MultiSelect = false;
            gridEntradasDisponibles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dtpFechaSalida.Format = DateTimePickerFormat.Custom;
            dtpFechaSalida.CustomFormat = "dd/MM/yyyy HH:mm";
        }

        // ================================================================
        // CARGA INICIAL
        // ================================================================
        private void CargarOrden()
        {
            try
            {
                // 1) Cabecera
                string qCab = @"
            SELECT id_orden_salida, tipo_salida, folio, fecha_salida,
                   entregado_a, area_destino, vendido_a,
                   peso_bruto, peso_tara_unidad, peso_tara_total, peso_neto,
                   observaciones
            FROM ordenes_salida
            WHERE id_orden_salida = @id";

                DataTable dtCab = dbHelper.ExecuteSelectQuery(qCab, new NpgsqlParameter[]
                {
            new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idOrdenSalida }
                });

                if (dtCab == null || dtCab.Rows.Count == 0)
                {
                    MetroMessageBox.Show(this, "No se encontró la orden de salida.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                DataRow dr = dtCab.Rows[0];
                tipoSalidaOriginal = dr["tipo_salida"].ToString();

                lblFolioInfo.Text = $"Folio: {dr["folio"]}   |   Tipo: {tipoSalidaOriginal}";
                txtFolio.Text = dr["folio"].ToString();
                dtpFechaSalida.Value = Convert.ToDateTime(dr["fecha_salida"]);
                txtObservaciones.Text = dr["observaciones"]?.ToString() ?? "";

                // 2) Cabecera: PRODUCCION vs VENTAS
                bool esVentas = tipoSalidaOriginal == "VENTAS";

                if (esVentas)
                {
                    txtEntregadoA.Visible = false; lblEntregadoA.Visible = false;
                    cmbAreaDestino.Visible = false; lblAreaDestino.Visible = false;

                    txtVendidoA.Visible = true; lblVendidoA.Visible = true;
                    txtVendidoA.Text = dr["vendido_a"]?.ToString() ?? "";

                    txtPesoBruto.Visible = true; lblPesoBruto.Visible = true;
                    txtPesoBruto.Text = dr["peso_bruto"] != DBNull.Value
                        ? Convert.ToDecimal(dr["peso_bruto"]).ToString("0.00") : "0";

                    nudPesoTaraUnidad.Visible = true; lblPesoTaraUnidad.Visible = true;
                    nudPesoTaraUnidad.Value = dr["peso_tara_unidad"] != DBNull.Value
                        ? Convert.ToDecimal(dr["peso_tara_unidad"]) : 70;
                }
                else
                {
                    txtVendidoA.Visible = false; lblVendidoA.Visible = false;
                    txtPesoBruto.Visible = false; lblPesoBruto.Visible = false;
                    nudPesoTaraUnidad.Visible = false; lblPesoTaraUnidad.Visible = false;

                    txtEntregadoA.Visible = true; lblEntregadoA.Visible = true;
                    txtEntregadoA.Text = dr["entregado_a"]?.ToString() ?? "";

                    cmbAreaDestino.Visible = true; lblAreaDestino.Visible = true;
                    CargarAreasDestino();
                    cmbAreaDestino.Text = dr["area_destino"]?.ToString() ?? "";
                }

                // ✅ 3) PRIMERO configurar columnas
                ConfigurarColumnasDetalle();
                ConfigurarColumnasDisponibles();

                // ✅ 4) LUEGO cargar datos
                CargarDetalleOrden();

                // 5) Snapshot de lo original
                totalCajonesOriginal = 0;
                detalleOriginal.Clear();
                foreach (DataRow r in dtDetalleOrden.Rows)
                {
                    string logo = r["logo"]?.ToString() ?? "";
                    int cant = Convert.ToInt32(r["cantidad_cajones"]);
                    totalCajonesOriginal += cant;
                    detalleOriginal.Add((logo, cant));
                }

                pesoNetoOriginal = dr["peso_neto"] != DBNull.Value
                    ? Convert.ToDecimal(dr["peso_neto"]) : 0;

                // 6) Lotes disponibles
                CargarEntradasDisponibles();

                // 7) Totales
                ActualizarTotales();
                RecalcularSaldosEnVivo();
            }
            catch (Exception ex)
            {
                MetroMessageBox.Show(this, $"Error al cargar la orden: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarAreasDestino()
        {
            try
            {
                string query = "SELECT id_area, nombre FROM cat_areas WHERE activo = true ORDER BY nombre";
                DataTable dt = dbHelper.ExecuteSelectQuery(query);
                cmbAreaDestino.DataSource = dt;
                cmbAreaDestino.DisplayMember = "nombre";
                cmbAreaDestino.ValueMember = "id_area";
                cmbAreaDestino.SelectedIndex = -1;
            }
            catch { }
        }

        private void CargarDetalleOrden()
        {
            string query = @"
        SELECT 
            osd.id_detalle,
            osd.id_entrada_materia_prima AS id_entrada,
            osd.lote,
            osd.logo,
            osd.peso_promedio,
            osd.cantidad_cajones,
            osd.semaforo_entrada AS semaforo,
            osd.costo_entrada AS costo,
            osd.fecha_entrada_origen AS fecha_entrada,
            osd.tamanio_entrada AS tamanio
        FROM ordenes_salida_detalle osd
        WHERE osd.id_orden_salida = @id
        ORDER BY osd.id_detalle";

            DataTable dt = dbHelper.ExecuteSelectQuery(query, new NpgsqlParameter[]
            {
        new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idOrdenSalida }
            });

            // ✅ Si no hay filas, mantener el DataTable con columnas (nunca null)
            if (dt == null)
            {
                dtDetalleOrden = new DataTable();
                dtDetalleOrden.Columns.Add("id_entrada", typeof(int));
                dtDetalleOrden.Columns.Add("lote", typeof(string));
                dtDetalleOrden.Columns.Add("logo", typeof(string));
                dtDetalleOrden.Columns.Add("peso_promedio", typeof(decimal));
                dtDetalleOrden.Columns.Add("cantidad_cajones", typeof(int));
                dtDetalleOrden.Columns.Add("semaforo", typeof(string));
                dtDetalleOrden.Columns.Add("costo", typeof(decimal));
                dtDetalleOrden.Columns.Add("fecha_entrada", typeof(DateTime));
                dtDetalleOrden.Columns.Add("tamanio", typeof(string));
            }
            else
            {
                // ✅ Eliminar la columna id_detalle (no la usamos)
                if (dt.Columns.Contains("id_detalle"))
                    dt.Columns.Remove("id_detalle");

                dtDetalleOrden = dt;
            }

            gridDetalleOrden.DataSource = dtDetalleOrden;
            ConfigurarColumnasDetalle();
        }

        private void ConfigurarColumnasDetalle()
        {
            gridDetalleOrden.Columns.Clear();

            var cols = new (string name, string header, string prop, int weight, bool num, bool visible)[]
            {
        ("id_entrada",       "ID",          "id_entrada",        1,  false, false),
        ("lote",             "Lote",        "lote",              10, false, true),
        ("logo",             "Logo",        "logo",              12, false, true),
        ("peso_promedio",    "Peso Prom.",  "peso_promedio",     10, true,  true),
        ("cantidad_cajones", "Cajones",     "cantidad_cajones",  10, true,  true),
        ("semaforo",         "Semáforo",    "semaforo",          12, false, true),
        ("costo",            "Costo",       "costo",             10, true,  true),
        ("fecha_entrada",    "F. Entrada",  "fecha_entrada",     12, false, true),
        ("tamanio",          "Tamaño",      "tamanio",           8,  false, true)
            };

            foreach (var c in cols)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    Name = c.name,
                    HeaderText = c.header,
                    DataPropertyName = c.prop,
                    FillWeight = c.weight,       // ← ya nunca es 0
                    Visible = c.visible
                };

                if (c.num)
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    col.DefaultCellStyle.Format = "N2";
                }

                gridDetalleOrden.Columns.Add(col);
            }

            if (gridDetalleOrden.Columns["fecha_entrada"] != null)
                gridDetalleOrden.Columns["fecha_entrada"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void CargarEntradasDisponibles()
        {
            string query = @"
                SELECT 
    m.id_entrada,
    m.fecha_entrada,
    m.lote,
    m.logo,
    m.peso_promedio,
    m.tamanio,
    m.sugerencia_produccion,
    m.ubicacion,
    p.nombre AS productor,
    v.nombre AS variedad,
    m.entrada_cajones AS total_cajones,   -- ✅ Total bruto de la entrada
    -- ✅ Saldo SIN considerar la orden actual (excluye @idOrdenSalida)
    (m.entrada_cajones 
     - COALESCE((SELECT SUM(rmpd.cantidad_cajones) 
                 FROM requisiciones_materia_prima_detalle rmpd 
                 WHERE rmpd.id_entrada_materia_prima = m.id_entrada), 0)
     - COALESCE((SELECT SUM(sm.cantidad_cajones) 
                 FROM salidas_merma sm 
                 WHERE sm.id_entrada_materia_prima = m.id_entrada AND sm.activo = true), 0)
     - COALESCE((SELECT SUM(osd.cantidad_cajones) 
                 FROM ordenes_salida_detalle osd 
                 WHERE osd.id_entrada_materia_prima = m.id_entrada 
                   AND osd.id_orden_salida <> @idOrdenSalida), 0)
    ) AS saldo_disponible,               -- ✅ Saldo excluyendo la orden actual
    m.semaforo,
    m.costo
FROM materia_prima_entrada m
LEFT JOIN cat_productores p ON m.id_productor = p.id_productor
LEFT JOIN cat_variedades v ON m.id_variedad = v.id_variedad
WHERE m.eliminado_por IS NULL
  AND m.entrada_cajones > 0
  AND (m.entrada_cajones 
       - COALESCE((SELECT SUM(rmpd.cantidad_cajones) 
                   FROM requisiciones_materia_prima_detalle rmpd 
                   WHERE rmpd.id_entrada_materia_prima = m.id_entrada), 0)
       - COALESCE((SELECT SUM(sm.cantidad_cajones) 
                   FROM salidas_merma sm 
                   WHERE sm.id_entrada_materia_prima = m.id_entrada AND sm.activo = true), 0)
       - COALESCE((SELECT SUM(osd.cantidad_cajones) 
                   FROM ordenes_salida_detalle osd 
                   WHERE osd.id_entrada_materia_prima = m.id_entrada 
                     AND osd.id_orden_salida <> @idOrdenSalida), 0)
      ) > 0
ORDER BY m.fecha_entrada DESC, m.lote";

            dtEntradasDisponiblesOS = dbHelper.ExecuteSelectQuery(query, new NpgsqlParameter[]
    {
        new NpgsqlParameter("@idOrdenSalida", NpgsqlTypes.NpgsqlDbType.Integer)
        {
            Value = idOrdenSalida
        }
    });

            gridEntradasDisponibles.DataSource = dtEntradasDisponiblesOS;
            ConfigurarColumnasDisponibles();
            gridEntradasDisponibles.Columns[0].Visible = false;

            if (dtEntradasDisponiblesOS != null)
                dtEntradasDisponiblesOS_Original = dtEntradasDisponiblesOS.Copy();
        }
        // ================================================================
        // RECALCULAR SALDOS EN VIVO
        // ================================================================
        /// <summary>
        /// Restaura los saldos originales y descuenta lo que está en el detalle.
        /// Se llama al agregar/eliminar lotes para que el usuario vea el saldo real.
        /// </summary>
        private void RecalcularSaldosEnVivo()
        {
            try
            {
                if (dtEntradasDisponiblesOS_Original == null || dtEntradasDisponiblesOS == null)
                    return;

                // 1) Crear diccionario id_entrada → saldo_disponible original
                var dictOriginal = new Dictionary<int, int>();
                foreach (DataRow row in dtEntradasDisponiblesOS_Original.Rows)
                {
                    int id = Convert.ToInt32(row["id_entrada"]);
                    int saldo = row["saldo_disponible"] != DBNull.Value
                        ? Convert.ToInt32(row["saldo_disponible"]) : 0;
                    dictOriginal[id] = saldo;
                }

                // 2) Acumular descuentos por id_entrada desde el detalle
                var descuentos = new Dictionary<int, int>();
                if (dtDetalleOrden != null)
                {
                    foreach (DataRow dr in dtDetalleOrden.Rows)
                    {
                        // Solo contar filas que tengan id_entrada (evita filas de vacíos, que no aplican aquí)
                        if (!dr.Table.Columns.Contains("id_entrada")) continue;
                        if (dr["id_entrada"] == DBNull.Value) continue;

                        int id = Convert.ToInt32(dr["id_entrada"]);
                        if (id <= 0) continue; // Los vacíos usan id_entrada = 0

                        int cant = dr["cantidad_cajones"] != DBNull.Value
                            ? Convert.ToInt32(dr["cantidad_cajones"]) : 0;

                        if (descuentos.ContainsKey(id))
                            descuentos[id] += cant;
                        else
                            descuentos[id] = cant;
                    }
                }

                // 3) Aplicar en una sola pasada
                foreach (DataRow row in dtEntradasDisponiblesOS.Rows)
                {
                    int id = Convert.ToInt32(row["id_entrada"]);
                    int original = dictOriginal.ContainsKey(id) ? dictOriginal[id] : 0;
                    int desc = descuentos.ContainsKey(id) ? descuentos[id] : 0;
                    row["saldo_disponible"] = Math.Max(0, original - desc);
                }

                // 4) Si hay filtro activo, re-aplicar el filtro para refrescar la vista
                if (!string.IsNullOrEmpty(txtBuscarLote?.Text?.Trim()))
                {
                    txtBuscarLote_TextChanged(null, EventArgs.Empty);
                }
                else
                {
                    gridEntradasDisponibles.Refresh();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al recalcular saldos en vivo: {ex.Message}");
            }
        }
        private void ConfigurarColumnasDisponibles()
        {
            gridEntradasDisponibles.Columns.Clear();

            var cols = new (string name, string header, int weight, bool visible)[]
            {
        ("id_entrada",        "ID",             1,  false),
        ("lote",              "Lote",          10, true),
        ("logo",              "Logo",          12, true),
        ("productor",         "Productor",     15, true),
        ("variedad",          "Variedad",      12, true),
        ("fecha_entrada",     "Fecha",         10, true),
        ("total_cajones",     "Total",          8, true),
        ("saldo_disponible",  "Disponible",     8, true),
        ("peso_promedio",     "Peso Prom.",    10, true),
        ("tamanio",           "Tamaño",         8, true)
            };

            foreach (var c in cols)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    Name = c.name,
                    HeaderText = c.header,
                    DataPropertyName = c.name,
                    FillWeight = c.weight,
                    Visible = c.visible
                };
                gridEntradasDisponibles.Columns.Add(col);
            }

            if (gridEntradasDisponibles.Columns["fecha_entrada"] != null)
                gridEntradasDisponibles.Columns["fecha_entrada"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        // ================================================================
        // ACCIONES SOBRE EL DETALLE
        // ================================================================
        private void btnAgregarLote_Click(object sender, EventArgs e)
        {
            if (gridEntradasDisponibles.SelectedRows.Count == 0)
            {
                MetroMessageBox.Show(this, "Seleccione un lote para agregar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var drv = (DataRowView)gridEntradasDisponibles.SelectedRows[0].DataBoundItem;
            int idEntrada = Convert.ToInt32(drv["id_entrada"]);
            int disponible = Convert.ToInt32(drv["saldo_disponible"]);

            if (disponible <= 0)
            {
                MetroMessageBox.Show(this, "No hay saldo disponible en ese lote.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string lote = drv["lote"].ToString();

            // ✅ Buscar si el lote ya está en el detalle
            DataRow filaExistente = null;
            foreach (DataRow r in dtDetalleOrden.Rows)
            {
                if (Convert.ToInt32(r["id_entrada"]) == idEntrada)
                {
                    filaExistente = r;
                    break;
                }
            }

            if (filaExistente != null)
            {
                // ✅ Ya existe: pedir cuánto sumar (máximo = disponible actual en el grid)
                int cantActual = Convert.ToInt32(filaExistente["cantidad_cajones"]);

                int cantidadASumar = PedirCantidad(
                    disponible,
                    $"{lote} (ya tiene {cantActual} en el detalle)",
                    "Cantidad a SUMAR");

                if (cantidadASumar <= 0) return;

                // Sumar al registro existente
                filaExistente["cantidad_cajones"] = cantActual + cantidadASumar;

                // Refrescar el grid del detalle
                gridDetalleOrden.DataSource = dtDetalleOrden;
                ActualizarTotales();
                RecalcularSaldosEnVivo();
                return;
            }

            // ✅ No existe: agregar nuevo renglón
            int cantidad = PedirCantidad(disponible, lote);
            if (cantidad <= 0) return;

            DataRow nr = dtDetalleOrden.NewRow();
            nr["id_entrada"] = idEntrada;
            nr["lote"] = drv["lote"].ToString();
            nr["logo"] = drv["logo"]?.ToString() ?? "";
            nr["peso_promedio"] = drv["peso_promedio"] != DBNull.Value ? Convert.ToDecimal(drv["peso_promedio"]) : 0;
            nr["cantidad_cajones"] = cantidad;
            nr["semaforo"] = drv["semaforo"]?.ToString() ?? "N/A";
            nr["costo"] = drv["costo"] != DBNull.Value ? Convert.ToDecimal(drv["costo"]) : 0;
            nr["fecha_entrada"] = drv["fecha_entrada"] != DBNull.Value ? Convert.ToDateTime(drv["fecha_entrada"]) : DateTime.Now;
            nr["tamanio"] = drv["tamanio"]?.ToString() ?? "";
            dtDetalleOrden.Rows.Add(nr);

            gridDetalleOrden.DataSource = dtDetalleOrden;
            ActualizarTotales();
            RecalcularSaldosEnVivo();
        }

        private void btnEliminarLote_Click(object sender, EventArgs e)
        {
            if (gridDetalleOrden.SelectedRows.Count == 0)
            {
                MetroMessageBox.Show(this, "Seleccione un lote del detalle.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MetroMessageBox.Show(this, "¿Eliminar este lote del detalle?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int idx = gridDetalleOrden.SelectedRows[0].Index;
            if (idx >= 0 && idx < dtDetalleOrden.Rows.Count)
            {
                dtDetalleOrden.Rows.RemoveAt(idx);
                ActualizarTotales();
                RecalcularSaldosEnVivo();
            }
        }

        private int PedirCantidad(int maximo, string lote)
        {
            return PedirCantidad(maximo, lote, "Cantidad de Cajones");
        }

        private int PedirCantidad(int maximo, string lote, string titulo)
        {
            using (var f = new MetroForm())
            {
                f.Text = titulo;
                f.Size = new Size(420, 240);
                f.StartPosition = FormStartPosition.CenterParent;
                f.Style = MetroFramework.MetroColorStyle.Orange;
                f.MaximizeBox = false; f.MinimizeBox = false;

                var lbl = new MetroLabel
                {
                    Text = $"Lote: {lote}\nMáximo disponible: {maximo:N0}",
                    Location = new Point(20, 60),
                    Size = new Size(360, 80),
                    FontSize = MetroLabelSize.Medium
                };
                f.Controls.Add(lbl);

                var nud = new NumericUpDown
                {
                    Location = new Point(20, 150),
                    Size = new Size(120, 25),
                    Minimum = 1,
                    Maximum = maximo,
                    Value = maximo,
                    ThousandsSeparator = true
                };
                f.Controls.Add(nud);

                var btnOk = new MetroButton
                { Text = "Aceptar", Location = new Point(200, 150), Size = new Size(90, 35), DialogResult = DialogResult.OK };
                var btnNo = new MetroButton
                { Text = "Cancelar", Location = new Point(300, 150), Size = new Size(90, 35), DialogResult = DialogResult.Cancel };
                f.Controls.Add(btnOk); f.Controls.Add(btnNo);
                f.AcceptButton = btnOk; f.CancelButton = btnNo;

                return f.ShowDialog() == DialogResult.OK ? (int)nud.Value : 0;
            }
        }

        // ================================================================
        // TOTALES
        // ================================================================
        private void ActualizarTotales()
        {
            if (dtDetalleOrden == null || dtDetalleOrden.Rows.Count == 0)
            {
                lblTotalCajones.Text = "Total: 0 cajones";
                lblTotalPeso.Text = "Peso Estimado: 0.00 kg";
                lblPesoTaraTotal.Visible = false;
                lblPesoNeto.Visible = false;
                return;
            }

            int total = 0;
            decimal pesoEstimado = 0;

            foreach (DataRow r in dtDetalleOrden.Rows)
            {
                int cant = r["cantidad_cajones"] != DBNull.Value ? Convert.ToInt32(r["cantidad_cajones"]) : 0;
                total += cant;

                decimal pp = r["peso_promedio"] != DBNull.Value ? Convert.ToDecimal(r["peso_promedio"]) : 0;
                pesoEstimado += pp * cant;
            }

            lblTotalCajones.Text = $"Total: {total:N0} cajones";
            lblTotalPeso.Text = $"Peso Estimado: {pesoEstimado:N2} kg";

            if (tipoSalidaOriginal == "VENTAS")
            {
                decimal taraUnidad = nudPesoTaraUnidad.Value;
                decimal taraTotal = taraUnidad * total;
                lblPesoTaraTotal.Text = $"Tara Total: {taraTotal:N2} kg";

                if (decimal.TryParse(txtPesoBruto.Text, out decimal bruto))
                    lblPesoNeto.Text = $"Peso Neto: {bruto - taraTotal:N2} kg";
                else
                    lblPesoNeto.Text = "Peso Neto: 0.00 kg";

                lblPesoTaraTotal.Visible = true;
                lblPesoNeto.Visible = true;
            }
            else
            {
                lblPesoTaraTotal.Visible = false;
                lblPesoNeto.Visible = false;
            }
        }

        private void txtPesoBruto_TextChanged(object sender, EventArgs e) => ActualizarTotales();
        private void nudPesoTaraUnidad_ValueChanged(object sender, EventArgs e) => ActualizarTotales();

        // ================================================================
        // GUARDAR
        // ================================================================
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (dtDetalleOrden.Rows.Count == 0)
            {
                MetroMessageBox.Show(this, "Debe haber al menos un lote en el detalle.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MetroMessageBox.Show(this, "¿Guardar cambios en la orden de salida?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                // Calcular totales nuevos
                int totalNuevo = 0;
                decimal pesoEstimadoNuevo = 0;
                foreach (DataRow r in dtDetalleOrden.Rows)
                {
                    int c = Convert.ToInt32(r["cantidad_cajones"]);
                    totalNuevo += c;
                    decimal pp = r["peso_promedio"] != DBNull.Value ? Convert.ToDecimal(r["peso_promedio"]) : 0;
                    pesoEstimadoNuevo += pp * c;
                }

                decimal pesoBruto = 0, taraUnidad = 70, taraTotal = 0, pesoNeto = 0;
                if (tipoSalidaOriginal == "VENTAS")
                {
                    taraUnidad = nudPesoTaraUnidad.Value;
                    taraTotal = taraUnidad * totalNuevo;
                    decimal.TryParse(txtPesoBruto.Text, out pesoBruto);
                    pesoNeto = pesoBruto - taraTotal;
                }
                else
                {
                    pesoNeto = pesoEstimadoNuevo;
                }

                List<(string, NpgsqlParameter[])> cmds = new List<(string, NpgsqlParameter[])>();

                // 1) UPDATE cabecera
                string qCab = @"
                    UPDATE ordenes_salida SET
                        folio = @folio,
                        fecha_salida = @fecha,
                        entregado_a = @entregado,
                        area_destino = @area,
                        vendido_a = @vendido,
                        peso_bruto = @pbruto,
                        peso_tara_unidad = @taraunidad,
                        peso_tara_total = @taratotal,
                        peso_neto = @pneto,
                        observaciones = @obs,
                        editado_por = @usr,
                        fecha_edicion = NOW()
                    WHERE id_orden_salida = @id";

                cmds.Add((qCab, new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@folio",     NpgsqlTypes.NpgsqlDbType.Varchar){ Value = txtFolio.Text.Trim() },
                    new NpgsqlParameter("@fecha",     NpgsqlTypes.NpgsqlDbType.Timestamp){ Value = dtpFechaSalida.Value },
                    new NpgsqlParameter("@entregado", NpgsqlTypes.NpgsqlDbType.Varchar){ Value = tipoSalidaOriginal=="PRODUCCION" && !string.IsNullOrWhiteSpace(txtEntregadoA.Text) ? (object)txtEntregadoA.Text.Trim() : DBNull.Value },
                    new NpgsqlParameter("@area",      NpgsqlTypes.NpgsqlDbType.Varchar){ Value = tipoSalidaOriginal=="PRODUCCION" && cmbAreaDestino.SelectedIndex>=0 ? (object)cmbAreaDestino.Text : DBNull.Value },
                    new NpgsqlParameter("@vendido",   NpgsqlTypes.NpgsqlDbType.Varchar){ Value = tipoSalidaOriginal=="VENTAS" && !string.IsNullOrWhiteSpace(txtVendidoA.Text) ? (object)txtVendidoA.Text.Trim() : DBNull.Value },
                    new NpgsqlParameter("@pbruto",    NpgsqlTypes.NpgsqlDbType.Numeric){ Value = tipoSalidaOriginal=="VENTAS" && pesoBruto>0 ? (object)pesoBruto : DBNull.Value },
                    new NpgsqlParameter("@taraunidad",NpgsqlTypes.NpgsqlDbType.Numeric){ Value = tipoSalidaOriginal=="VENTAS" ? (object)taraUnidad : DBNull.Value },
                    new NpgsqlParameter("@taratotal", NpgsqlTypes.NpgsqlDbType.Numeric){ Value = tipoSalidaOriginal=="VENTAS" && taraTotal>0 ? (object)taraTotal : DBNull.Value },
                    new NpgsqlParameter("@pneto",     NpgsqlTypes.NpgsqlDbType.Numeric){ Value = pesoNeto>0 ? (object)pesoNeto : DBNull.Value },
                    new NpgsqlParameter("@obs",       NpgsqlTypes.NpgsqlDbType.Text){ Value = string.IsNullOrWhiteSpace(txtObservaciones.Text) ? (object)DBNull.Value : txtObservaciones.Text.Trim() },
                    new NpgsqlParameter("@usr",       NpgsqlTypes.NpgsqlDbType.Integer){ Value = idUsuarioActual },
                    new NpgsqlParameter("@id",        NpgsqlTypes.NpgsqlDbType.Integer){ Value = idOrdenSalida }
                }));

                // 2) DELETE detalle actual + INSERT nuevo detalle
                string qDel = "DELETE FROM ordenes_salida_detalle WHERE id_orden_salida = @id";
                cmds.Add((qDel, new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idOrdenSalida }
                }));

                foreach (DataRow r in dtDetalleOrden.Rows)
                {
                    string qIns = @"
                        INSERT INTO ordenes_salida_detalle (
                            id_orden_salida, id_entrada_materia_prima, lote, logo,
                            peso_promedio, cantidad_cajones, semaforo_entrada,
                            costo_entrada, fecha_entrada_origen, tiempo_planta_dias, tamanio_entrada
                        ) VALUES (
                            @id_orden, @id_entrada, @lote, @logo,
                            @pp, @cant, @sem,
                            @costo, @fecha, @tiempo, @tam
                        )";

                    DateTime fechaEnt = r["fecha_entrada"] != DBNull.Value ? Convert.ToDateTime(r["fecha_entrada"]) : DateTime.Now;
                    int dias = (DateTime.Now.Date - fechaEnt.Date).Days;

                    cmds.Add((qIns, new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id_orden", NpgsqlTypes.NpgsqlDbType.Integer){ Value = idOrdenSalida },
                        new NpgsqlParameter("@id_entrada", NpgsqlTypes.NpgsqlDbType.Integer){ Value = Convert.ToInt32(r["id_entrada"]) },
                        new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar){ Value = r["lote"]?.ToString() ?? "" },
                        new NpgsqlParameter("@logo", NpgsqlTypes.NpgsqlDbType.Varchar){ Value = string.IsNullOrEmpty(r["logo"]?.ToString()) ? (object)DBNull.Value : r["logo"].ToString() },
                        new NpgsqlParameter("@pp", NpgsqlTypes.NpgsqlDbType.Numeric){ Value = r["peso_promedio"] != DBNull.Value ? (object)Convert.ToDecimal(r["peso_promedio"]) : DBNull.Value },
                        new NpgsqlParameter("@cant", NpgsqlTypes.NpgsqlDbType.Integer){ Value = Convert.ToInt32(r["cantidad_cajones"]) },
                        new NpgsqlParameter("@sem", NpgsqlTypes.NpgsqlDbType.Varchar){ Value = string.IsNullOrEmpty(r["semaforo"]?.ToString()) ? (object)DBNull.Value : r["semaforo"].ToString() },
                        new NpgsqlParameter("@costo", NpgsqlTypes.NpgsqlDbType.Numeric){ Value = r["costo"] != DBNull.Value ? (object)Convert.ToDecimal(r["costo"]) : DBNull.Value },
                        new NpgsqlParameter("@fecha", NpgsqlTypes.NpgsqlDbType.Date){ Value = fechaEnt },
                        new NpgsqlParameter("@tiempo", NpgsqlTypes.NpgsqlDbType.Integer){ Value = dias },
                        new NpgsqlParameter("@tam", NpgsqlTypes.NpgsqlDbType.Varchar){ Value = string.IsNullOrEmpty(r["tamanio"]?.ToString()) ? (object)DBNull.Value : r["tamanio"].ToString() }
                    }));
                }

                // 3) Si es PRODUCCION: reversar efecto anterior en inventario_cajones_vacios_picolargo
                //    y aplicar el nuevo efecto
                if (tipoSalidaOriginal == "PRODUCCION")
                {
                    // 3a) Reversar: restar lo original (solo Picolargo)
                    foreach (var (logo, cant) in detalleOriginal)
                    {
                        if (!string.IsNullOrEmpty(logo) && logo.ToUpper().Contains("PICOLARGO") && cant > 0)
                        {
                            AplicarAjusteInventarioPicolargo(cmds, logo, -cant);
                        }
                    }

                    // 3b) Aplicar nuevo
                    foreach (DataRow r in dtDetalleOrden.Rows)
                    {
                        string logo = r["logo"]?.ToString() ?? "";
                        int cant = Convert.ToInt32(r["cantidad_cajones"]);
                        if (!string.IsNullOrEmpty(logo) && logo.ToUpper().Contains("PICOLARGO") && cant > 0)
                        {
                            AplicarAjusteInventarioPicolargo(cmds, logo, +cant);
                        }
                    }
                }

                // 4) Ejecutar transacción
                if (!dbHelper.ExecuteInTransaction(cmds, out string errorTx))
                {
                    MetroMessageBox.Show(this, $"Error al guardar: {errorTx}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MetroMessageBox.Show(this, "✅ Orden actualizada correctamente.\n\n" +
                    "El inventario y los saldos se recalcularon.",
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

        /// <summary>
        /// Suma (delta > 0) o resta (delta < 0) cajones al inventario de vacíos Picolargo.
        /// Si el registro no existe y delta > 0, lo crea.
        /// </summary>
        private void AplicarAjusteInventarioPicolargo(
            List<(string, NpgsqlParameter[])> cmds, string logo, int delta)
        {
            // UPDATE atómico con CASE para evitar negativos:
            // Si cantidad + delta < 0, se deja en 0.
            string qUpd = @"
                UPDATE inventario_cajones_vacios_picolargo
                SET cantidad = GREATEST(cantidad + @delta, 0),
                    fecha_actualizacion = NOW(),
                    actualizado_por = @usr
                WHERE UPPER(logo) = UPPER(@logo) AND activo = true";

            cmds.Add((qUpd, new NpgsqlParameter[]
            {
                new NpgsqlParameter("@delta", NpgsqlTypes.NpgsqlDbType.Integer){ Value = delta },
                new NpgsqlParameter("@usr",   NpgsqlTypes.NpgsqlDbType.Integer){ Value = idUsuarioActual },
                new NpgsqlParameter("@logo",  NpgsqlTypes.NpgsqlDbType.Varchar){ Value = logo }
            }));

            // Si delta > 0 y no existía, insertarlo
            if (delta > 0)
            {
                string qIns = @"
                    INSERT INTO inventario_cajones_vacios_picolargo
                        (logo, cantidad, created_at, created_by, activo, actualizado_por)
                    SELECT @logo, @delta, NOW(), @usr, true, @usr
                    WHERE NOT EXISTS (
                        SELECT 1 FROM inventario_cajones_vacios_picolargo
                        WHERE UPPER(logo) = UPPER(@logo) AND activo = true
                    )";

                cmds.Add((qIns, new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@logo",  NpgsqlTypes.NpgsqlDbType.Varchar){ Value = logo },
                    new NpgsqlParameter("@delta", NpgsqlTypes.NpgsqlDbType.Integer){ Value = delta },
                    new NpgsqlParameter("@usr",   NpgsqlTypes.NpgsqlDbType.Integer){ Value = idUsuarioActual }
                }));
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void EditarOrdenSalidaForm_Load(object sender, EventArgs e)
        {
            gridEntradasDisponibles.Columns[0].Visible = false;
        }

        private void txtBuscarLote_TextChanged(object sender, EventArgs e)
        {
            if (dtEntradasDisponiblesOS == null) return;

            string filtro = txtBuscarLote.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                // Sin filtro: mostrar todo
                gridEntradasDisponibles.DataSource = dtEntradasDisponiblesOS;
            }
            else
            {
                // Escapar comillas simples para el RowFilter
                string filtroEscapado = filtro.Replace("'", "''");

                // Construir un RowFilter que busque en las columnas relevantes
                var condiciones = new List<string>
        {
            $"Convert(lote, 'System.String') LIKE '%{filtroEscapado}%'",
            $"Convert(logo, 'System.String') LIKE '%{filtroEscapado}%'",
            $"Convert(productor, 'System.String') LIKE '%{filtroEscapado}%'",
            $"Convert(variedad, 'System.String') LIKE '%{filtroEscapado}%'",
            $"Convert(tamanio, 'System.String') LIKE '%{filtroEscapado}%'",
            $"Convert(semaforo, 'System.String') LIKE '%{filtroEscapado}%'"
        };

                DataView dv = new DataView(dtEntradasDisponiblesOS)
                {
                    RowFilter = string.Join(" OR ", condiciones)
                };

                gridEntradasDisponibles.DataSource = dv;
                gridEntradasDisponibles.Columns[0].Visible = false;
            }

            // Reconfigurar columnas porque el DataSource cambió
            ConfigurarColumnasDisponibles();
        }
    }
}