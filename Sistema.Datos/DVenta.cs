using Sistema.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Datos
{
    public class DVenta
    {
        public DataTable Listar()
        {
            SqlDataReader Resultado;
            //Generamos la tabla temporal
            DataTable Tabla = new DataTable();
            //Genero mi variable de conexion
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("venta_listar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecuto mi procedimiento
                Resultado = Comando.ExecuteReader();
                //Ejecuto los registros en mi tabla temporal
                Tabla.Load(Resultado);

                return Tabla;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }

        }

        public DataTable Buscar(string Valor)
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("venta_buscar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@valor", SqlDbType.VarChar).Value = Valor;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecuto mi procedimiento
                Resultado = Comando.ExecuteReader();
                //Ejecuto los registros en mi tabla temporal
                Tabla.Load(Resultado);

                return Tabla;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
        }

        public DataTable ListarDetalle(int Id)
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("venta_listar_detalle", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@idventa", SqlDbType.Int).Value = Id;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecuto mi procedimiento
                Resultado = Comando.ExecuteReader();
                //Ejecuto los registros en mi tabla temporal
                Tabla.Load(Resultado);

                return Tabla;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
        }

        public string Insertar(Venta Objeto)
        {
            string Rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("venta_insertar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = Objeto.IdUsuario;
                Comando.Parameters.Add("@idcliente", SqlDbType.Int).Value = Objeto.IdCliente;
                Comando.Parameters.Add("@tipo_comprobante", SqlDbType.VarChar).Value = Objeto.TipoComprobante;
                Comando.Parameters.Add("@serie_comprobante", SqlDbType.VarChar).Value = Objeto.SerieComprobante;
                Comando.Parameters.Add("@num_comprobante", SqlDbType.VarChar).Value = Objeto.NumComprobante;
                Comando.Parameters.Add("@impuesto", SqlDbType.Decimal).Value = Objeto.Impuesto;
                Comando.Parameters.Add("@total", SqlDbType.Decimal).Value = Objeto.Total;
                Comando.Parameters.Add("@detalle", SqlDbType.Structured).Value = Objeto.Detalle;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecutamos el SP
                Comando.ExecuteNonQuery();
                Rpta = "OK";
                //Ejecuto mi procedimiento Operador ternario completo
                //Rpta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se inserto, el Ingreso";
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return Rpta;
        }

        public string Anular(int Id)
        {
            string Rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("venta_anular", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@idventa", SqlDbType.Int).Value = Id;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecutamos el SP
                Comando.ExecuteNonQuery();
                Rpta = "OK";
            }
            catch (Exception ex)
            {
                Rpta = ex.Message;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return Rpta;
        }
        /*public string UltimoNro(string TipoComprobante)
        {
            string Rpta = "";
            //Genero mi variable de conexion
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instacio mi conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                // Instancio mi objeto SP
                SqlCommand Comando = new SqlCommand("venta_ultimoNro", SqlCon);
                //Que tipo de objeto estoy usando
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego los parametros VALOR String
                Comando.Parameters.Add("@tipo_comprobante", SqlDbType.VarChar).Value = TipoComprobante;
                // RECIBIR PARAMETRO DE SALIDA
                SqlParameter ParExiste = new SqlParameter();
                ParExiste.ParameterName = "@ultimoNro";
                ParExiste.SqlDbType = SqlDbType.Int;
                ParExiste.Direction = ParameterDirection.Output;
                Comando.Parameters.Add(ParExiste);
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecutamos el SP
                Comando.ExecuteNonQuery();
                Rpta = Convert.ToString(ParExiste.Value);
            }
            catch (Exception ex)
            {
                Rpta = ex.Message;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return Rpta;
        }*/
        public string UltimoNro(string TipoComprobante)
        {
            string Rpta = "";
            //Genero mi variable de conexion
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instacio mi conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                // Instancio mi objeto SP
                SqlCommand Comando = new SqlCommand("venta_ultimoNro", SqlCon);
                //Que tipo de objeto estoy usando
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego los parametros VALOR String
                Comando.Parameters.Add("@tipo_comprobante", SqlDbType.VarChar).Value = TipoComprobante;
                // RECIBIR PARAMETRO DE SALIDA
                SqlParameter ParExiste = new SqlParameter();
                ParExiste.ParameterName = "@ultimoNro";
                ParExiste.SqlDbType = SqlDbType.Int;
                ParExiste.Direction = ParameterDirection.Output;
                Comando.Parameters.Add(ParExiste);
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecutamos el SP
                Comando.ExecuteNonQuery();
                Rpta = Convert.ToString(ParExiste.Value);
            }
            catch (Exception ex)
            {
                Rpta = ex.Message;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return Rpta;
        }
    }
}
