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
    public class DSesion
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
                SqlCommand Comando = new SqlCommand("sesion_listar", SqlCon);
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
        public int ObtenerId()
        {
            int ultimoId = 0;
            SqlConnection SqlCon = new SqlConnection();

            try
            {
                SqlCon = Conexion.getInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("sesion_obtenerId", SqlCon);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlCon.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    ultimoId = Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener el último IdSesion: " + ex.Message);
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }

            return ultimoId;

        }
        public string Insertar(Sesion Objeto)
        {
            string Rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("sesion_insertar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                //Comando.Parameters.Add("@idsesion", SqlDbType.Int).Value = Objeto.IdSesion;
                Comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = Objeto.IdUsuario;
                Comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = Objeto.Nombre;
                Comando.Parameters.Add("@idrol", SqlDbType.Int).Value = Objeto.IdRol;
                Comando.Parameters.Add("@rol", SqlDbType.VarChar).Value = Objeto.Rol;
                Comando.Parameters.Add("@FechaIngreso", SqlDbType.DateTime).Value = Objeto.FechaIngreso;
                Comando.Parameters.Add("@FechaSalida", SqlDbType.DateTime).Value = Objeto.FechaSalida;

                //Abrimos la conexion
                SqlCon.Open();
                //Ejecuto mi procedimiento Operador ternario completo
                Rpta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se inserto, la sesion";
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
        public string Existe(string Valor)
        {
            string Rpta = "";
            //Genero mi variable de conexion
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instacio mi conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                // Instancio mi objeto SP
                SqlCommand Comando = new SqlCommand("sesion_existe", SqlCon);
                //Que tipo de objeto estoy usando
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego los parametros VALOR String
                Comando.Parameters.Add("@valor", SqlDbType.VarChar).Value = Valor;
                // RECIBIR PARAMETRO DE SALIDA
                SqlParameter ParExiste = new SqlParameter();
                ParExiste.ParameterName = "@existe";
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
        public string Actualizar(Sesion Objeto)
        {
            string Rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("sesion_actualizar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@idsesion", SqlDbType.Int).Value = Objeto.IdSesion;
                /*Comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = Objeto.IdUsuario;
                Comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = Objeto.Nombre;
                Comando.Parameters.Add("@idrol", SqlDbType.Int).Value = Objeto.IdRol;
                Comando.Parameters.Add("@rol", SqlDbType.VarChar).Value = Objeto.Rol;
                Comando.Parameters.Add("@FechaIngreso", SqlDbType.DateTime).Value = Objeto.FechaIngreso;*/
                Comando.Parameters.Add("@FechaSalida", SqlDbType.DateTime).Value = Objeto.FechaSalida;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecuto mi procedimiento Operador ternario completo
                Rpta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se actualizo, la categoria";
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
