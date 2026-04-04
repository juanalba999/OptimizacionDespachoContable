using System;

namespace OptimizacionDespachoContable
{
    public class EvaluadorAlertas
    {
        public static string GenerarProyeccionYAlerta(int idCliente, double ingresosMesActual)
        {
            int anioActual = DateTime.Now.Year;

            var stats = RegistroDAL.ObtenerEstadisticasAnuales(idCliente, anioActual);

            double ingresosAcumulados = stats.TotalIngresos + ingresosMesActual;
            int mesesParaPromedio = stats.MesesRegistrados + 1;

            double promedioMensual = ingresosAcumulados / mesesParaPromedio;
            double proyeccionAnual = promedioMensual * 12;

            string mensaje = $"--- PROYECCIÓN ANUAL ({anioActual}) ---\n";
            mensaje += $"► Acumulado real (con este mes): $ {ingresosAcumulados:N2}\n";
            mensaje += $"► Proyección de cierre de año:   $ {proyeccionAnual:N2}\n\n";

            double limiteResico = 3500000;

            if (ingresosAcumulados > limiteResico)
            {
                mensaje += "ⓧ ¡ALERTA! ⓧ\nEl cliente superó el límite de $3,500,000 MXN. Perderá los beneficios de RESICO de acuerdo con el Art. 113-E de la LISR";
            }
            else if (proyeccionAnual > limiteResico)
            {
                mensaje += "!!! ADVERTENCIA DE RIESGO !!!\nDe mantener este ritmo mensual de ingresos, el cliente superará el límite de $3.5 millones antes de terminar el año. Considere planificar estrategia fiscal.";
            }
            else
            {
                mensaje += "✓ ESTADO SALUDABLE ✓\nLa proyección indica que el cliente se mantendrá por debajo del límite de RESICO este año sin problemas.";
            }

            return mensaje;
        }
    }
    public class EstadisticasFiscales
    {
        public double MargenUtilidad { get; set; }
        public double PromedioIngresoMensual { get; set; }
        public double TotalImpuestosAnualProyectado { get; set; }

        public static EstadisticasFiscales Calcular(int idCliente, double ingresoActual)
        {
            var statsBD = RegistroDAL.ObtenerEstadisticasAnuales(idCliente, DateTime.Now.Year);
            double ingresosTotales = statsBD.TotalIngresos + ingresoActual;
            int meses = statsBD.MesesRegistrados + 1;

            return new EstadisticasFiscales
            {
                PromedioIngresoMensual = ingresosTotales / meses,
                MargenUtilidad = (ingresosTotales > 0) ? (ingresosTotales / meses) : 0
            };
        }
    }
}