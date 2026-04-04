using System;
using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OptimizacionDespachoContable
{
    public class RegistroDAL
    {
        // Usamos la misma ruta de conexión que tienes en tu base de datos principal
        private static string connectionString = "Data Source=ODC.sqlite;Version=3;";

        // Método para guardar el cálculo de un mes en el historial
        public static void InsertarRegistro(RegistroMensual r)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"
                        INSERT INTO RegistrosMensuales (Id_Cliente, Mes, Anio, IngresosSubtotal, GastosSubtotal, ISR_Pagar, IVA_Pagar, FechaCalculo)
                        VALUES (@idCliente, @mes, @anio, @ingresos, @gastos, @isr, @iva, @fecha)";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@idCliente", r.Id_Cliente);
                        command.Parameters.AddWithValue("@mes", r.Mes);
                        command.Parameters.AddWithValue("@anio", r.Anio);
                        command.Parameters.AddWithValue("@ingresos", r.IngresosSubtotal);
                        command.Parameters.AddWithValue("@gastos", r.GastosSubtotal);
                        command.Parameters.AddWithValue("@isr", r.ISR_Pagar);
                        command.Parameters.AddWithValue("@iva", r.IVA_Pagar);
                        command.Parameters.AddWithValue("@fecha", DateTime.Now);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el registro mensual: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public static void ActualizarRegistro(RegistroMensual registro)
        {
            try
            {
                using (var connection = new System.Data.SQLite.SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE RegistrosMensuales 
                             SET IngresosSubtotal = @ingresos, 
                                 GastosSubtotal = @gastos, 
                                 ISR_Pagar = @isr, 
                                 IVA_Pagar = @iva,
                                 FechaCalculo = CURRENT_TIMESTAMP
                             WHERE Id_Registro = @idRegistro";

                    using (var command = new System.Data.SQLite.SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ingresos", registro.IngresosSubtotal);
                        command.Parameters.AddWithValue("@gastos", registro.GastosSubtotal);
                        command.Parameters.AddWithValue("@isr", registro.ISR_Pagar);
                        command.Parameters.AddWithValue("@iva", registro.IVA_Pagar);
                        command.Parameters.AddWithValue("@idRegistro", registro.Id_Registro);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al actualizar registro: {ex.Message}");
            }
        }
        public static DataTable ObtenerHistorialPorCliente(int idCliente)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT Id_Registro, Mes, Anio, IngresosSubtotal, GastosSubtotal, ISR_Pagar, IVA_Pagar, FechaCalculo 
                 FROM RegistrosMensuales 
                 WHERE Id_Cliente = @IdCliente 
                 ORDER BY Anio DESC, Mes DESC";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IdCliente", idCliente);
                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al consultar el historial: {ex.Message}", "Error de BD", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
            return dt;
        }

        public static double ObtenerAcumuladoAnual(int idCliente, int anio)
        {
            double acumulado = 0;
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT SUM(IngresosSubtotal) FROM RegistrosMensuales WHERE Id_Cliente = @idCliente AND Anio = @anio";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@idCliente", idCliente);
                        command.Parameters.AddWithValue("@anio", anio);

                        object result = command.ExecuteScalar();

                        if (result != DBNull.Value && result != null)
                        {
                            acumulado = Convert.ToDouble(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al consultar el historial: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return acumulado;
        }
        public static (double TotalIngresos, int MesesRegistrados) ObtenerEstadisticasAnuales(int idCliente, int anio)
        {
            double total = 0;
            int conteo = 0;
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT SUM(IngresosSubtotal), COUNT(Id_Registro) FROM RegistrosMensuales WHERE Id_Cliente = @id AND Anio = @anio";
                    using (var cmd = new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", idCliente);
                        cmd.Parameters.AddWithValue("@anio", anio);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                total = reader.IsDBNull(0) ? 0 : Convert.ToDouble(reader[0]);
                                conteo = reader.IsDBNull(1) ? 0 : Convert.ToInt32(reader[1]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al calcular estadísticas: {ex.Message}");
            }
            return (total, conteo);
        }
    }
}
