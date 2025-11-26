using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Sistema.Entidades;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Datos
{
    public class DCategoria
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
                SqlCommand Comando = new SqlCommand("categoria_listar", SqlCon);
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
                if(SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }

        }
        public DataTable Seleccionar()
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
                SqlCommand Comando = new SqlCommand("categoria_seleccionar", SqlCon);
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
                SqlCommand Comando = new SqlCommand("categoria_buscar", SqlCon);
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
                SqlCommand Comando = new SqlCommand("categoria_existe", SqlCon);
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
        public string Insertar(Categoria Objeto)//Objeto tiene  (Nombre y Descripcion)
        {
            string Rpta = "";
            //Genero mi variable de conexion
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar mi Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("categoria_insertar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = Objeto.Nombre;
                Comando.Parameters.Add("@descripcion", SqlDbType.VarChar).Value = Objeto.Descripcion;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecuto mi procedimiento Operador ternario completo
                Rpta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se pudo ingresar la categoria";
            }
            catch (Exception ex)
            {
                //throw ex;
                Rpta = ex.Message;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return Rpta;
        }
        public string Actualizar(Categoria Objeto)
        {
            string Rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("categoria_actualizar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@idcategoria", SqlDbType.Int).Value = Objeto.IdCategoria;
                Comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = Objeto.Nombre;
                Comando.Parameters.Add("@descripcion", SqlDbType.VarChar).Value = Objeto.Descripcion;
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
        public string Eliminar(int IdCategoria)
        {
            string Rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("categoria_eliminar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@idcategoria", SqlDbType.Int).Value = IdCategoria;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecuto mi procedimiento Operador ternario completo
                Rpta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se elimino, la categoria";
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
        public string Activar(int IdCategoria)
        {
            string Rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("categoria_activar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@idcategoria", SqlDbType.Int).Value = IdCategoria;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecuto mi procedimiento Operador ternario completo
                Rpta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se pudo activar, la categoria";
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
        public string Desactivar(int IdCategoria)
        {
            string Rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Instanciar Conexion
                SqlCon = Conexion.getInstancia().CrearConexion();
                //Indico mi Procedimiento Almacenado y la conexion
                SqlCommand Comando = new SqlCommand("categoria_desactivar", SqlCon);
                //Indico que es un procedimiento Almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //Agrego parametro de entrada
                Comando.Parameters.Add("@idcategoria", SqlDbType.Int).Value = IdCategoria;
                //Abrimos la conexion
                SqlCon.Open();
                //Ejecuto mi procedimiento Operador ternario completo
                Rpta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se desactivo, la categoria";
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
