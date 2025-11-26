
using System;
//Utilizar SQL CLient conectarme a SQL Server
using System.Data.SqlClient;


namespace Sistema.Datos
{
    internal class Conexion
    {
        //Creo mis variables
        private string Base;
        private string Servidor;
        private string Usuario;
        private string Clave;
        private bool Seguridad;
        //Creo mi objeto Conexion
        private static Conexion Con = null;

        private Conexion()
        {
            this.Base = "dbventas_cfh";
            this.Servidor = "DESKTOP-1EVH2JS\\SQLEXPRESS";
            this.Usuario = "sa";
            this.Clave = "123456";

            //this.Seguridad = false; //FALSO: Aunteticacion de SQL / TRUE: Auth WINDOWS
        }
        public SqlConnection CrearConexion()
        {
            SqlConnection Cadena = new SqlConnection();
            try
            {
                Cadena.ConnectionString =
                    "Server =" + this.Servidor + ";" +
                    "Database =" + this.Base + ";";
                if(this.Seguridad)
                {   
                    //TRUE Autenticacion de Windows
                    Cadena.ConnectionString = Cadena.ConnectionString +
                        "Integrated Security = SSPI";
                }
                else
                {
                    //FALSE Autenticacion de SQL Server
                    Cadena.ConnectionString = Cadena.ConnectionString +
                        "User Id =" + this.Usuario + ";"+
                        "Password =" + this.Clave + ";";
                }
            }
            catch(Exception ex)
            {
                //Cadena = null;
                throw ex;
            }
            return Cadena;
        }
        public static Conexion getInstancia()
        {
            if(Con == null)
            {
                Con = new Conexion();
            }
            return Con;
        }
        //Final
    }
}
