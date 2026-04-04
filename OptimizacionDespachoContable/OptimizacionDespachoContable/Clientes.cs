using System;

namespace OptimizacionDespachoContable
{
    public class Cliente
    {
        public int Id_Cliente { get; set; }
        public string NombreCompleto { get; set; }
        public string RFC { get; set; }
        public string CURP { get; set; }
        public string TipoNegocio { get; set; }
        public bool TieneRegimenPrevio { get; set; }
        public string RegimenActual { get; set; }
        public bool TieneFirma { get; set; }
        public DateTime VencimientoFirma { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}