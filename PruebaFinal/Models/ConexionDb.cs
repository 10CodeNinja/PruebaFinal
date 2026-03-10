using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PruebaFinal.Models
{
    public class ConexionDb
    {
        private static string cadena = ConfigurationManager.ConnectionStrings["Miconexion"].ConnectionString;


        public static SqlConnection ObtenerConexion()
        {
            SqlConnection con = new SqlConnection(cadena);
            return con;
        }

    }
}