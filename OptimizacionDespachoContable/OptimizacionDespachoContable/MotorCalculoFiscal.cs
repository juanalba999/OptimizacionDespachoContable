using System;

namespace OptimizacionDespachoContable
{
    public class MotorCalculoFiscal
    {
        public static double CalcularIVA(double ingresos, double gastos, double retencionIVA)
        {
            double ivaCobrado = ingresos * 0.16;
            double ivaPagado = gastos * 0.16;
            double ivaAPagar = ivaCobrado - ivaPagado - retencionIVA;

            ivaAPagar = Math.Round(ivaAPagar, 0, MidpointRounding.AwayFromZero);
            return ivaAPagar > 0 ? ivaAPagar : 0;
        }

        public static double CalcularISR_RESICO(double ingresos, double retencionISR, int anioVigencia = 2026)
        {
            TasaRESICO tasaActual = CatalogosDAL.ObtenerTasaRESICO(ingresos, anioVigencia);

            // Si por alguna razón la BD está vacía
            if (tasaActual == null) return 0;

            double impuestoCausado = ingresos * tasaActual.TasaAplicable;
            double isrAPagar = impuestoCausado - retencionISR;

            return Math.Round(isrAPagar, 0, MidpointRounding.AwayFromZero);
        }

        public static double CalcularISR_PFAE(double ingresos, double gastos, double retencionISR, int anioVigencia = 2026)
        {
            double baseGravable = ingresos - gastos;
            if (baseGravable <= 0) return 0;

            // Consultamos el escalón fiscal correcto en la Base de Datos
            TarifaPFAE tarifaActual = CatalogosDAL.ObtenerTarifaPFAE(baseGravable, anioVigencia);

            if (tarifaActual == null) return 0;

            double excedente = baseGravable - tarifaActual.LimiteInferior;
            double impuestoMarginal = excedente * tarifaActual.PorcentajeExcedente;
            double isrCausado = impuestoMarginal + tarifaActual.CuotaFija;

            double isrAPagar = isrCausado - retencionISR;
            return Math.Round(isrAPagar, 0, MidpointRounding.AwayFromZero);
        }

        public static string SimularComparativa(double ingresos, double gastos, double retencionISR)
        {
            double isrResico = CalcularISR_RESICO(ingresos, retencionISR);
            double isrPfae = CalcularISR_PFAE(ingresos, gastos, retencionISR);

            string txtResico = isrResico < 0 ? $"Saldo a favor (${Math.Abs(isrResico)})" : $"${isrResico:N2}";
            string txtPfae = isrPfae < 0 ? $"Saldo a favor (${Math.Abs(isrPfae)})" : $"${isrPfae:N2}";

            string recomendacion = isrResico < isrPfae ? "RESICO" : "PFAE";

            return $"- PFAE:   {txtPfae}\n" +
                   $"- RESICO: {txtResico}\n\n" +
                   $"► RÉGIMEN RECOMENDADO: {recomendacion} ◄";
        }
        public static ResultadoCalculo GenerarDesgloseCompleto(double ingresos, double gastos, double retencionISR, double retencionIVA, int anio = 2026)
        {
            var res = new ResultadoCalculo();

            //DESGLOSE IVA
            res.IvaCobrado = ingresos * 0.16;
            res.IvaPagado = gastos * 0.16;
            res.IvaAPagar = Math.Round(res.IvaCobrado - res.IvaPagado - retencionIVA, 0, MidpointRounding.AwayFromZero);

            //DESGLOSE RESICO
            TasaRESICO tasa = CatalogosDAL.ObtenerTasaRESICO(ingresos, anio);
            if (tasa != null)
            {
                res.TasaRESICO = tasa.TasaAplicable;
                res.IsrCausadoRESICO = ingresos * res.TasaRESICO;
                res.IsrRESICO = Math.Round(res.IsrCausadoRESICO - retencionISR, 0, MidpointRounding.AwayFromZero);
            }

            //DESGLOSE PFAE
            res.BaseGravable = ingresos - gastos;
            if (res.BaseGravable > 0)
            {
                TarifaPFAE tarifa = CatalogosDAL.ObtenerTarifaPFAE(res.BaseGravable, anio);
                if (tarifa != null)
                {
                    res.LimiteInferior = tarifa.LimiteInferior;
                    res.Excedente = res.BaseGravable - tarifa.LimiteInferior;
                    res.TasaPFAE = tarifa.PorcentajeExcedente;
                    res.ImpuestoMarginal = res.Excedente * res.TasaPFAE;
                    res.CuotaFija = tarifa.CuotaFija;

                    double isrCausado = res.ImpuestoMarginal + res.CuotaFija;
                    res.IsrPFAE = Math.Round(isrCausado - retencionISR, 0, MidpointRounding.AwayFromZero);
                }
            }

            res.Recomendacion = res.IsrRESICO < res.IsrPFAE ? "RESICO" : "PFAE";
            return res;
        }
    }
    public class ResultadoCalculo
    {
        // IVA
        public double IvaCobrado { get; set; }
        public double IvaPagado { get; set; }
        public double IvaAPagar { get; set; }

        // PFAE
        public double BaseGravable { get; set; }
        public double LimiteInferior { get; set; }
        public double Excedente { get; set; }
        public double TasaPFAE { get; set; }
        public double ImpuestoMarginal { get; set; }
        public double CuotaFija { get; set; }
        public double IsrPFAE { get; set; }

        // RESICO
        public double TasaRESICO { get; set; }
        public double IsrCausadoRESICO { get; set; }
        public double IsrRESICO { get; set; }

        public string Recomendacion { get; set; }
    }
}