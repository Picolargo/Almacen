namespace Almacen
{
    public class ReporteDefinicion
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Query { get; set; }

        public bool TieneFiltroFechas { get; set; }
        public bool TieneFiltroAnio { get; set; }
        public bool MostrarPanelResumen { get; set; }

        public string[] ColumnasOcultas { get; set; }
        public string[] ColumnasFiltrables { get; set; }

        /// <summary>
        /// Tipo de exportación especial:
        /// null → exportación genérica
        /// "E_S_GENERAL" → export_E_S_General (16 columnas con logo y entrada inicial)
        /// "E_S_LOTE_PRODUCTOR" → ExportarGridESLoteProductorExcel (9 columnas)
        /// </summary>
        public string TipoExportacionEspecial { get; set; }
    }

}