using System;
using Microsoft.Data.SqlClient;

namespace sistema_de_parqueo2.Datos
{
    public static class Conexion
    {
        private static string cadena =
            "Server=DESKTOP-GC29FM7\\SQLEXPRESS;Database=ParqueoCentral2;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection Abrir()
        {
            try
            {
                var conn = new SqlConnection(cadena);
                conn.Open();
                return conn;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al conectar con la base de datos: " + ex.Message);
            }
        }

        public static bool Probar()
        {
            try
            {
                using (var conn = Abrir())
                    return conn.State == System.Data.ConnectionState.Open;
            }
            catch { return false; }
        }
    }
}