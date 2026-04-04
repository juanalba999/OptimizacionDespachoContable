namespace OptimizacionDespachoContable
{
    public class TarifaPFAE
    {
        public int Id_Tarifa { get; set; }
        public int AnioVigencia { get; set; }
        public double LimiteInferior { get; set; }
        public double LimiteSuperior { get; set; }
        public double CuotaFija { get; set; }
        public double PorcentajeExcedente { get; set; }
    }
}