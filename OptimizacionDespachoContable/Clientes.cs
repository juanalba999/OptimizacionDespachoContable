using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimizacionDespachoContable
{
    public class Cliente
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string RFC { get; set; }
        public string CURP { get; set; }
        public double IngresosMensuales { get; set; }
        public double GastosMensuales { get; set; }
        public string TipoNegocio { get; set; }
        public bool TieneFirma { get; set; }
        public System.DateTime FechaRegistro { get; set; }
    }
}