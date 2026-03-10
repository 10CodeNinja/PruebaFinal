using PruebaFinal.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
namespace PruebaFinal.Controllers
{
    public class BancoController : Controller
    {

        public ActionResult GestionarCliente(string accion, int? clienteId = null, string identificador = null, string nombres = null, string apellidos = null, string correo = null, string telefono = null)
        {
            try
            {
                using(SqlConnection con = ConexionDb.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("GestionarCliente", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Accion", accion);
                    cmd.Parameters.AddWithValue("@ClienteId", clienteId);
                    cmd.Parameters.AddWithValue("@Identificacion", identificador);
                    cmd.Parameters.AddWithValue("@Nombres", nombres);
                    cmd.Parameters.AddWithValue("@Apellidos", apellidos);
                    cmd.Parameters.AddWithValue("@Correo", correo);
                    cmd.Parameters.AddWithValue("@Telefono", telefono);

                    con.Open();

                    if(accion =="C" || accion ==  "U" || accion == "D")
                    {
                        var resultado = cmd.ExecuteScalar();
                        var respuesta = Convert.ToInt32(resultado);

                        return Json(new
                        {
                            success = true,
                            resultado = respuesta,
                        }, JsonRequestBehavior.AllowGet);

                    }


                    if(accion == "R")
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            Cliente cliente = new Cliente();
                            cliente.ClienteId = Convert.ToInt32(reader["ClienteId"]);
                            cliente.Nombres = reader["Nombres"].ToString();
                            cliente.Apellidos = reader["Apellidos"].ToString();
                            cliente.Correo = reader["Correo"].ToString();
                            cliente.Telefono = reader["Telefono"].ToString();


                            return Json(new
                            {
                                success = true,
                                cliente = cliente,

                            }, JsonRequestBehavior.AllowGet);
                        }

                        return Json(new
                        {
                            success = false,
                            mensaje =" No existe ese cliente"

                        }, JsonRequestBehavior.AllowGet);

                    }

                    if (accion == "R")
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<Cliente> listClientes = new List<Cliente>();
                        while(reader.Read())
                        {
                            Cliente cliente = new Cliente();
                            cliente.ClienteId = Convert.ToInt32(reader["ClienteId"]);
                            cliente.Nombres = reader["Nombres"].ToString();
                            cliente.Apellidos = reader["Apellidos"].ToString();
                            cliente.Correo = reader["Correo"].ToString();
                            cliente.Telefono = reader["Telefono"].ToString();


                            listClientes.Add(cliente);
                        }

                        return Json(new
                        {
                            success = true,
                            lista = listClientes,

                        }, JsonRequestBehavior.AllowGet);


                    }


                    return Json(new
                    {
                        success = false,
                        mensaje = "error "
                    }, JsonRequestBehavior.AllowGet);

                }
            }catch(Exception ex)
            {
                return Json(new
                {
                    success = false,
                    mensaje  = ex.Message,

                }, JsonRequestBehavior.AllowGet);
            }
        }



        public ActionResult ObtenerClientePorIdentificacion(string identificacion)
        {
            try
            {
                using(SqlConnection con = ConexionDb.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("ObtenerClientePorIdentificacion", con);
                    cmd.CommandType = CommandType.StoredProcedure;


                    cmd.Parameters.AddWithValue("@Identificacion", identificacion);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        CuentaCliente cuentaCliente = new CuentaCliente();

                        cuentaCliente.ClienteId = Convert.ToInt32(reader["ClienteId"]);
                        cuentaCliente.Identificacion = reader["Identificacion"].ToString();
                        cuentaCliente.Nombres = reader["Nombres"].ToString();
                        cuentaCliente.Apellidos = reader["Apellidos"].ToString();
                        cuentaCliente.NumeroCuenta = reader["NumeroCuenta"].ToString();
                        cuentaCliente.Correo = reader["Correo"].ToString();
                        cuentaCliente.Telefono = reader["Telefono"].ToString();
                        cuentaCliente.CuentaId = Convert.ToInt32(reader["CuentaId"]);
                        cuentaCliente.Saldo = Convert.ToDecimal(reader["Saldo"]);

                        return Json(new
                        {
                            success = true,
                            cliente = cuentaCliente,
                        }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new
                    {
                        success = false,
                        mensaje = "No existe el cliente"
                    }, JsonRequestBehavior.AllowGet);
                }
            }catch(Exception ex)
            {
                return Json(new
                {
                    success = false,
                    mensaje = ex.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult InsertarTransaccion(int cuentaId, string tipoTransaccion, decimal monto, string descripcion)
        {
            try
            {
                using(SqlConnection con = ConexionDb.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("InsertarTransaccion", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CuentaId", cuentaId);
                    cmd.Parameters.AddWithValue("@TipoTransaccion", tipoTransaccion);
                    cmd.Parameters.AddWithValue("@Monto", monto);
                    cmd.Parameters.AddWithValue("@Descripcion", descripcion);

                    con.Open();


                    SqlDataReader reader = cmd.ExecuteReader();

                    if(reader.Read())
                    {
                        var saldoAnterior = Convert.ToInt32(reader["SaldoAnterior"]);
                        var saldoActual = Convert.ToInt32(reader["SaldoNuevo"]);

                        return Json(new
                        {
                            success = true,
                            saldoActual = saldoActual,
                            saldoAnterior = saldoAnterior,
                        }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new
                    {
                        success = false,
                        mensaje = "No se realizao la operacion"
                    }, JsonRequestBehavior.AllowGet);
                }
            }catch(Exception ex)
            {
                return Json(new
                {
                    success = false,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult ObtenerTransaccionesPorCuenta(int cuentaId)
        {
            try
            {
                using (SqlConnection con = ConexionDb.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    TransaccionId,
                    TipoTransaccion,
                    Monto,
                    SaldoAnterior,
                    SaldoNuevo,
                    Descripcion,
                    FechaTransaccion
                FROM Transaccion
                WHERE CuentaId = @CuentaId
                ORDER BY FechaTransaccion DESC
            ", con);

                    cmd.Parameters.AddWithValue("@CuentaId", cuentaId);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    List<object> lista = new List<object>();

                    while (reader.Read())
                    {
                        lista.Add(new
                        {
                            TransaccionId = Convert.ToInt32(reader["TransaccionId"]),
                            Tipo = reader["TipoTransaccion"].ToString(),
                            Monto = Convert.ToDecimal(reader["Monto"]),
                            SaldoAnterior = Convert.ToDecimal(reader["SaldoAnterior"]),
                            SaldoNuevo = Convert.ToDecimal(reader["SaldoNuevo"]),
                            Descripcion = reader["Descripcion"].ToString(),
                            Fecha = Convert.ToDateTime(reader["FechaTransaccion"])
                        });
                    }

                    return Json(new
                    {
                        success = true,
                        transacciones = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    mensaje = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}