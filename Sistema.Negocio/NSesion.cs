using Sistema.Datos;
using Sistema.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Negocio
{
    public class NSesion
    {
        public static DataTable Listar()
        {
            DSesion Datos = new DSesion();
            return Datos.Listar();
        }
        public static string Insertar(int IdUsuario, string Nombre, int IdRol, string Rol, DateTime FechaIngreso, DateTime FechaSalida)
        {
            DSesion Datos = new DSesion();
            //Usuario validamos por el Email
            string Existe = Datos.Existe(Nombre);
            if (Existe.Equals("1"))
            {
                //La Usuario Existe
                return "DUPLICIDAD: El nombre ya se encuentra registrado";
            }
            else
            {
                //La Usuario NO existe
                Sesion Obj = new Sesion();
                Obj.IdUsuario = IdUsuario;
                Obj.Nombre = Nombre;
                Obj.IdRol = IdRol;
                Obj.Rol = Rol;
                Obj.FechaIngreso = FechaIngreso;
                Obj.FechaSalida = FechaSalida;

                return Datos.Insertar(Obj);
            }
        }
        public static int ObtenerId()
        {
            DSesion datos = new DSesion();
            return datos.ObtenerId();
        }
        //public static string Actualizar(int IdSesion, int IdUsuario, string NombreAnt, string Nombre, int IdRol, string Rol, DateTime FechaIngreso, DateTime FechaSalida)
        public static string Actualizar(int IdSesion, DateTime FechaSalida)
        {
            DSesion Datos = new DSesion();
            Sesion obj = new Sesion();
            obj.IdSesion = IdSesion;
            obj.FechaSalida = FechaSalida;
            return Datos.Actualizar(obj);
        /*public static string Actualizar(Sesion obj)
        {
            DSesion Datos = new DSesion();
            //Sesion obj = new Sesion();
            obj.IdSesion = obj.IdSesion;
            obj.FechaSalida = obj.FechaSalida;
            return Datos.Actualizar(obj);*/
            //Verificar si el nombre Anterior es igual nombre Actual
            /*if (NombreAnt.Equals(Nombre))
            {
                obj.IdSesion = IdSesion;
                obj.IdUsuario = IdUsuario;
                obj.Nombre = Nombre;
                obj.IdRol = IdRol;
                obj.Rol = Rol;
                obj.FechaIngreso = FechaIngreso;
                obj.FechaSalida = FechaSalida;
                return Datos.Actualizar(obj);
            }
            else
            {
                //Si el nombreAnt es diferente al nombre Actual
                string Existe = Datos.Existe(Nombre);
                if (Existe.Equals("1"))
                {
                    return "La Categoria que desea actualizar ya existe";
                }
                else
                {
                    obj.IdSesion = IdSesion;
                    obj.IdUsuario = IdUsuario;
                    obj.Nombre = Nombre;
                    obj.IdRol = IdRol;
                    obj.Rol = Rol;
                    obj.FechaIngreso = FechaIngreso;
                    obj.FechaSalida = FechaSalida;
                    return Datos.Actualizar(obj);
                }*/
        }
            /*public static Sesion LoginUsuario(string email, string clave)
            {
                DSesion datosSesion = new DSesion();
                DataTable dt = datosSesion.Login(email, clave);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow fila = dt.Rows[0];
                    Sesion sesion = new Sesion
                    {
                        IdUsuario = Convert.ToInt32(fila["IdUsuario"]),
                        Nombre = fila["Nombre"].ToString(),
                        IdRol = Convert.ToInt32(fila["IdRol"]),
                        Rol = fila["Rol"].ToString(),
                        FechaIngreso = DateTime.Now,
                        FechaSalida = DateTime.MinValue
                    };
                    return sesion;
                }
                else
                {
                    return null; // Login fallido o usuario no encontrado
                }
            }*/
        }
}
