using System;

namespace OptimizacionDespachoContable
{
    public class RegistroMensual
    {
        public int Id_Registro { get; set; }
        public int Id_Cliente { get; set; }
        public int Mes { get; set; }
        public int Anio { get; set; }
        public double IngresosSubtotal { get; set; }
        public double GastosSubtotal { get; set; }
        public double ISR_Pagar { get; set; }
        public double IVA_Pagar { get; set; }
        public DateTime FechaCalculo { get; set; }
    }
}