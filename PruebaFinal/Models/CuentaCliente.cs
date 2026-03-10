using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PruebaFinal.Models
{
    public class CuentaCliente
    {

        public int ClienteId { get; set; }
        public string Identificacion { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }



        public int CuentaId { get; set; }
        public string NumeroCuenta { get; set; }
        public decimal Saldo { get; set; }
    }
}