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

                    //CREAR LAS TABLAS
                    string sqlEstructura = @"
                        CREATE TABLE Clientes (
                            Id_Cliente INTEGER PRIMARY KEY AUTOINCREMENT,
                            NombreCompleto TEXT NOT NULL,
                            RFC TEXT NOT NULL UNIQUE,
                            CURP TEXT,
                            TipoNegocio TEXT,
                            TieneRegimenPrevio INTEGER DEFAULT 0,
                            RegimenActual TEXT,
                            TieneFirma INTEGER NOT NULL,
                            VencimientoFirma DATETIME,
                            FechaRegistro DATETIME
                        );

                        CREATE TABLE RegistrosMensuales (
                            Id_Registro INTEGER PRIMARY KEY AUTOINCREMENT,
                            Id_Cliente INTEGER NOT NULL,
                            Mes INTEGER NOT NULL,
                            Anio INTEGER NOT NULL,
                            IngresosSubtotal REAL NOT NULL,
                            GastosSubtotal REAL NOT NULL,
                            ISR_Pagar REAL NOT NULL,
                            IVA_Pagar REAL NOT NULL,
                            FechaCalculo DATETIME DEFAULT CURRENT_TIMESTAMP,
                            FOREIGN KEY (Id_Cliente) REFERENCES Clientes(Id_Cliente)
                        );

                        CREATE TABLE TarifasPFAE (
                            Id_Tarifa INTEGER PRIMARY KEY AUTOINCREMENT,
                            AnioVigencia INTEGER NOT NULL,
                            LimiteInferior REAL NOT NULL,
                            LimiteSuperior REAL NOT NULL,
                            CuotaFija REAL NOT NULL,
                            PorcentajeExcedente REAL NOT NULL
                        );

                        CREATE TABLE TasasRESICO (
                            Id_Tasa INTEGER PRIMARY KEY AUTOINCREMENT,
                            AnioVigencia INTEGER NOT NULL,
                            LimiteIngresos REAL NOT NULL,
                            TasaAplicable REAL NOT NULL
                        );";

                    using (var command = new SQLiteCommand(sqlEstructura, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    //(CATÁLOGOS 2026)
                    string sqlDatos = @"
                        INSERT INTO TasasRESICO (AnioVigencia, LimiteIngresos, TasaAplicable) VALUES 
                        (2026, 25000.00, 0.01),
                        (2026, 50000.00, 0.011),
                        (2026, 83333.33, 0.015),
                        (2026, 208333.33, 0.02),
                        (2026, 3500000.00, 0.025);

                        INSERT INTO TarifasPFAE (AnioVigencia, LimiteInferior, LimiteSuperior, CuotaFija, PorcentajeExcedente) VALUES 
                        (2026, 0.01, 844.59, 0.00, 0.0192),
                        (2026, 844.60, 7168.51, 16.22, 0.064),
                        (2026, 7168.52, 12598.02, 421.12, 0.1088),
                        (2026, 12598.03, 14644.64, 1012.33, 0.16),
                        (2026, 14644.65, 17533.64, 1339.78, 0.1792),
                        (2026, 17533.65, 35361.34, 1856.84, 0.2136),
                        (2026, 35361.35, 55803.96, 5664.83, 0.2352),
                        (2026, 55803.97, 106575.44, 10472.96, 0.30),
                        (2026, 106575.45, 141668.46, 25704.40, 0.32),
                        (2026, 141668.47, 425005.38, 36953.97, 0.34),
                        (2026, 425005.39, 999999999.00, 133288.52, 0.35);";

                    using (var command = new SQLiteCommand(sqlDatos, connection))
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
                    string sql = "SELECT RFC, NombreCompleto, RegimenActual, FechaRegistro FROM Clientes ORDER BY FechaRegistro DESC";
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
                MessageBox.Show($"Error al recuperar los clientes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        // CRUD Actualizado para coincidir con la nueva estructura
        public static void GuardarCliente(string nombre, string rfc, string curp, string tipoNegocio, bool tieneRegimenPrevio, string regimenActual, bool tieneFirma, DateTime vencimientoFirma)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"
                INSERT INTO Clientes (NombreCompleto, RFC, CURP, TipoNegocio, TieneRegimenPrevio, RegimenActual, TieneFirma, VencimientoFirma, FechaRegistro)
                VALUES (@nombre, @rfc, @curp, @tipoNegocio, @tieneRegimenPrevio, @regimenActual, @tieneFirma, @vencimientoFirma, @fechaRegistro)";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@nombre", nombre);
                        command.Parameters.AddWithValue("@rfc", rfc);
                        command.Parameters.AddWithValue("@curp", curp);
                        command.Parameters.AddWithValue("@tipoNegocio", tipoNegocio);
                        command.Parameters.AddWithValue("@tieneRegimenPrevio", tieneRegimenPrevio ? 1 : 0);
                        command.Parameters.AddWithValue("@regimenActual", regimenActual);
                        command.Parameters.AddWithValue("@tieneFirma", tieneFirma ? 1 : 0);
                        command.Parameters.AddWithValue("@vencimientoFirma", vencimientoFirma);
                        command.Parameters.AddWithValue("@fechaRegistro", DateTime.Now);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el cliente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string sql = "SELECT * FROM Clientes WHERE RFC = @rfc";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@rfc", rfc);

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cliente = new Cliente
                                {
                                    Id_Cliente = Convert.ToInt32(reader["Id_Cliente"]),
                                    NombreCompleto = reader["NombreCompleto"].ToString(),
                                    RFC = reader["RFC"].ToString(),
                                    CURP = reader["CURP"].ToString(),
                                    TipoNegocio = reader["TipoNegocio"].ToString(),
                                    TieneRegimenPrevio = Convert.ToInt32(reader["TieneRegimenPrevio"]) == 1,
                                    RegimenActual = reader["RegimenActual"].ToString(),
                                    TieneFirma = Convert.ToInt32(reader["TieneFirma"]) == 1,
                                    VencimientoFirma = reader["VencimientoFirma"] != DBNull.Value ? Convert.ToDateTime(reader["VencimientoFirma"]) : DateTime.MinValue,
                                    FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar el cliente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return cliente;
        }

        public static void ActualizarCliente(string rfcOriginal, string nombre, string rfcNuevo, string curp, string tipoNegocio, bool tieneRegimenPrevio, string regimenActual, bool tieneFirma, DateTime vencimientoFirma)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"
                UPDATE Clientes 
                SET NombreCompleto = @nombre, 
                    RFC = @rfcNuevo, 
                    CURP = @curp, 
                    TipoNegocio = @tipoNegocio, 
                    TieneRegimenPrevio = @tieneRegimenPrevio,
                    RegimenActual = @regimenActual,
                    TieneFirma = @tieneFirma,
                    VencimientoFirma = @vencimientoFirma
                WHERE RFC = @rfcOriginal";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@nombre", nombre);
                        command.Parameters.AddWithValue("@rfcNuevo", rfcNuevo);
                        command.Parameters.AddWithValue("@curp", curp);
                        command.Parameters.AddWithValue("@tipoNegocio", tipoNegocio);
                        command.Parameters.AddWithValue("@tieneRegimenPrevio", tieneRegimenPrevio ? 1 : 0);
                        command.Parameters.AddWithValue("@regimenActual", regimenActual);
                        command.Parameters.AddWithValue("@tieneFirma", tieneFirma ? 1 : 0);
                        command.Parameters.AddWithValue("@vencimientoFirma", vencimientoFirma);
                        command.Parameters.AddWithValue("@rfcOriginal", rfcOriginal);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void EliminarCliente(string rfc)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = "DELETE FROM Clientes WHERE RFC = @rfc";
                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@rfc", rfc);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}