using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace OptimizacionDespachoContable
{
    public class DatabaseHelper
    {
        private static string dbFile = "ODC.sqlite";
        private static string connectionString = $"Data Source={dbFile};Version=3;";

        public static void InicializarBaseDeDatos()
        {
            if (!File.Exists(dbFile))
            {
                SQLiteConnection.CreateFile(dbFile);

                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"
                        CREATE TABLE Clientes (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            NombreCompleto TEXT NOT NULL,
                            RFC TEXT NOT NULL UNIQUE,
                            CURP TEXT,
                            IngresosMensuales REAL NOT NULL,
                            GastosMensuales REAL NOT NULL,
                            TipoNegocio TEXT,
                            TieneFirma INTEGER NOT NULL,
                            FechaRegistro DATETIME
                        )";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        public static DataTable ObtenerTodosLosClientes()
        {
            DataTable dt = new DataTable();
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT RFC, NombreCompleto, FechaRegistro FROM Clientes ORDER BY FechaRegistro DESC";
                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al recuperar los clientes: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public static void GuardarCliente(string nombre, string rfc, string curp, double ingresos, double gastos, string tipoNegocio, bool tieneFirma)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"
                INSERT INTO Clientes (NombreCompleto, RFC, CURP, IngresosMensuales, GastosMensuales, TipoNegocio, TieneFirma, FechaRegistro)
                VALUES (@nombre, @rfc, @curp, @ingresos, @gastos, @tipoNegocio, @tieneFirma, @fechaRegistro)";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@nombre", nombre);
                        command.Parameters.AddWithValue("@rfc", rfc);
                        command.Parameters.AddWithValue("@curp", curp);
                        command.Parameters.AddWithValue("@ingresos", ingresos);
                        command.Parameters.AddWithValue("@gastos", gastos);
                        command.Parameters.AddWithValue("@tipoNegocio", tipoNegocio);
                        command.Parameters.AddWithValue("@tieneFirma", tieneFirma ? 1 : 0);
                        command.Parameters.AddWithValue("@fechaRegistro", DateTime.Now);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el cliente: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static Cliente ObtenerClientePorRFC(string rfc)
        {
            Cliente cliente = null;

            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    // Seleccionamos TODAS las columnas de un cliente específico
                    string sql = "SELECT * FROM Clientes WHERE RFC = @rfc";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@rfc", rfc);

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read()) // Si encontramos un registro...
                            {
                                // Creamos el objeto Cliente y lo llenamos con los datos
                                cliente = new Cliente
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    NombreCompleto = reader["NombreCompleto"].ToString(),
                                    RFC = reader["RFC"].ToString(),
                                    CURP = reader["CURP"].ToString(),
                                    IngresosMensuales = Convert.ToDouble(reader["IngresosMensuales"]),
                                    GastosMensuales = Convert.ToDouble(reader["GastosMensuales"]),
                                    TipoNegocio = reader["TipoNegocio"].ToString(),
                                    TieneFirma = Convert.ToInt32(reader["TieneFirma"]) == 1,
                                    FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar el cliente: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return cliente;
        }
        public static void ActualizarCliente(string rfcOriginal, string nombre, string rfcNuevo, string curp, double ingresos, double gastos, string tipoNegocio, bool tieneFirma)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    // Esta es la sentencia SQL para ACTUALIZAR un registro existente
                    string sql = @"
                UPDATE Clientes 
                SET NombreCompleto = @nombre, 
                    RFC = @rfcNuevo, 
                    CURP = @curp, 
                    IngresosMensuales = @ingresos, 
                    GastosMensuales = @gastos, 
                    TipoNegocio = @tipoNegocio, 
                    TieneFirma = @tieneFirma,
                    FechaRegistro = @fechaRegistro
                WHERE RFC = @rfcOriginal";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        // Pasamos todos los valores, incluyendo el RFC original para el WHERE
                        command.Parameters.AddWithValue("@nombre", nombre);
                        command.Parameters.AddWithValue("@rfcNuevo", rfcNuevo);
                        command.Parameters.AddWithValue("@curp", curp);
                        command.Parameters.AddWithValue("@ingresos", ingresos);
                        command.Parameters.AddWithValue("@gastos", gastos);
                        command.Parameters.AddWithValue("@tipoNegocio", tipoNegocio);
                        command.Parameters.AddWithValue("@tieneFirma", tieneFirma ? 1 : 0);
                        command.Parameters.AddWithValue("@rfcOriginal", rfcOriginal);
                        command.Parameters.AddWithValue("@fechaRegistro", DateTime.Now);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar el cliente: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public static void EliminarCliente(string rfc)
        {
            try
            {
                // Usa el connectionString que ya tienes definido en tu clase
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    // Esta es la sentencia SQL para ELIMINAR un registro
                    string sql = "DELETE FROM Clientes WHERE RFC = @rfc";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@rfc", rfc);
                        command.ExecuteNonQuery(); // Ejecuta la eliminación
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar el cliente: {ex.Message}",
                                "Error de Base de Datos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}