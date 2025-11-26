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
    public class DAlumno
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
                SqlCommand Comando = new SqlCommand("alumno_listar", SqlCon);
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
                SqlCommand Comando = new SqlCommand("alumno_buscar", SqlCon);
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

        public string Insertar(Alumno Objeto)
        {
            string Rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("alumno_insertar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@paterno", SqlDbType.VarChar).Value = Objeto.Paterno;
                Comando.Parameters.Add("@materno", SqlDbType.VarChar).Value = Objeto.Materno;
                Comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = Objeto.Nombre;
                Comando.Parameters.Add("@edad", SqlDbType.Int).Value = Objeto.Edad;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecuto mi procedimiento Operador ternario completo
                Rpta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se inserto, el alumno";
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

        public string Actualizar(Alumno Objeto)
        {
            string Rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("alumno_actualizar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@idalumno", SqlDbType.Int).Value = Objeto.IdAlumno;
                Comando.Parameters.Add("@paterno", SqlDbType.VarChar).Value = Objeto.Paterno;
                Comando.Parameters.Add("@materno", SqlDbType.VarChar).Value = Objeto.Materno;
                Comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = Objeto.Nombre;
                Comando.Parameters.Add("@edad", SqlDbType.Int).Value = Objeto.Edad;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecuto mi procedimiento Operador ternario completo
                Rpta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se actualizo, el alumno";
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
        public string Eliminar(int IdAlumno)
        {
            string Rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("alumno_eliminar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@idalumno", SqlDbType.Int).Value = IdAlumno;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecuto mi procedimiento Operador ternario completo
                Rpta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se elimino, el alumno";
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
        
        public string Activar(int IdAlumno)
        {
            string Rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("alumno_activar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@idalumno", SqlDbType.Int).Value = IdAlumno;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecuto mi procedimiento Operador ternario completo
                Rpta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se activo, el alumno";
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
        public string Desactivar(int IdAlumno)
        {
            string Rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("alumno_desactivar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@idalumno", SqlDbType.Int).Value = IdAlumno;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecuto mi procedimiento Operador ternario completo
                Rpta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se desactivo, el alumno";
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
                SqlCommand Comando = new SqlCommand("alumno_existe", SqlCon);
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
    }
}
