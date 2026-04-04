using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OptimizacionDespachoContable
{
    public class CatalogosDAL
    {
        private static string connectionString = "Data Source=ODC.sqlite;Version=3;";

        public static TarifaPFAE ObtenerTarifaPFAE(double baseGravable, int anio)
        {
            TarifaPFAE tarifa = null;
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM TarifasPFAE WHERE AnioVigencia = @anio AND LimiteInferior <= @base AND LimiteSuperior >= @base";
                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@anio", anio);
                        command.Parameters.AddWithValue("@base", baseGravable);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                tarifa = new TarifaPFAE
                                {
                                    Id_Tarifa = Convert.ToInt32(reader["Id_Tarifa"]),
                                    AnioVigencia = Convert.ToInt32(reader["AnioVigencia"]),
                                    LimiteInferior = Convert.ToDouble(reader["LimiteInferior"]),
                                    LimiteSuperior = Convert.ToDouble(reader["LimiteSuperior"]),
                                    CuotaFija = Convert.ToDouble(reader["CuotaFija"]),
                                    PorcentajeExcedente = Convert.ToDouble(reader["PorcentajeExcedente"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al consultar Tarifa PFAE: {ex.Message}", "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return tarifa;
        }

        public static TasaRESICO ObtenerTasaRESICO(double ingresos, int anio)
        {
            TasaRESICO tasa = null;
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    // Seleccionamos el primer escalón que sea mayor o igual a los ingresos
                    string sql = "SELECT * FROM TasasRESICO WHERE AnioVigencia = @anio AND LimiteIngresos >= @ingresos ORDER BY LimiteIngresos ASC LIMIT 1";
                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@anio", anio);
                        command.Parameters.AddWithValue("@ingresos", ingresos);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                tasa = new TasaRESICO
                                {
                                    Id_Tasa = Convert.ToInt32(reader["Id_Tasa"]),
                                    AnioVigencia = Convert.ToInt32(reader["AnioVigencia"]),
                                    LimiteIngresos = Convert.ToDouble(reader["LimiteIngresos"]),
                                    TasaAplicable = Convert.ToDouble(reader["TasaAplicable"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al consultar Tasa RESICO: {ex.Message}", "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return tasa;
        }
    }
}