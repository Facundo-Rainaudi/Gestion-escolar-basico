using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IEFI
{
    internal class GestorBD
    {
        private SqlConnection conexion;
        private static string server = "MSI";
        private static string database = "IEFI";

        public static SqlConnection conectar()
        {
                SqlConnection conexion = new SqlConnection($"Server={server} ; Database={database} ; Integrated security = true");
                conexion.Open();
                Console.WriteLine("Se abrió la conexión con el servidor SQL Server");
                return conexion;
        } 
    }
}