using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Datos
{
    public class DRol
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
                SqlCommand Comando = new SqlCommand("rol_listar", SqlCon);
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
    }
}
