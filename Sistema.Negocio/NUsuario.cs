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
    public class NUsuario
    {
        public static DataTable Listar()
        {
            DUsuario Datos = new DUsuario();
            return Datos.Listar();
        }
        public static DataTable Seleccionar()
        {
            DUsuario Datos = new DUsuario();
            return Datos.Seleccionar();
        }
        public static DataTable Login(string Email, string Clave)
        {
            DUsuario Datos = new DUsuario();
            return Datos.Login(Email, Clave);
        }
        public static DataTable Buscar(string valor)
        {
            DUsuario Datos = new DUsuario();
            return Datos.Buscar(valor);
        }
        public static string Insertar(int IdRol, string Nombre, string TipoDocumento, string NumDocumento, string Direccion, string Telefono, string Email, string Clave)
        {
            DUsuario Datos = new DUsuario();
            //Usuario validamos por el Email
            string Existe = Datos.Existe(Email);
            if (Existe.Equals("1"))
            {
                //La Usuario Existe
                return "DUPLICIDAD: El email ya se encuentra registrado";
            }
            else
            {
                //La Usuario NO existe
                Usuario Obj = new Usuario();
                Obj.IdRol = IdRol;
                Obj.Nombre = Nombre;
                Obj.TipoDocumento = TipoDocumento;
                Obj.NumDocumento = NumDocumento;
                Obj.Direccion = Direccion;
                Obj.Telefono = Telefono;
                Obj.Email = Email;
                Obj.Clave = Clave;

                return Datos.Insertar(Obj);
            }
        }
        public static string Actualizar(int IdUsuario, int IdRol, string Nombre, string TipoDocumento, string NumDocumento, string Direccion, string Telefono, string EmailAnt, string Email, string Clave)
        {
            DUsuario Datos = new DUsuario();
            Usuario Obj = new Usuario();
            //Verificar si el email Anterior es igual email Actual
            if (EmailAnt.Equals(Email))
            {
                Obj.IdUsuario = IdUsuario;
                Obj.IdRol = IdRol;
                Obj.Nombre = Nombre;
                Obj.TipoDocumento = TipoDocumento;
                Obj.NumDocumento = NumDocumento;
                Obj.Direccion = Direccion;
                Obj.Telefono = Telefono;
                Obj.Email = Email;
                Obj.Clave = Clave;
                return Datos.Actualizar(Obj);
            }
            else
            {
                //Verificamos si el email anterior ya eciste en la tabla

                string Existe = Datos.Existe(Email);
                if (Existe.Equals("1"))
                {
                    //El usuario si existe
                    return "El Usuario que desea actualizar ya existe";
                }
                else
                {
                    //El usuario No existe
                    Obj.IdUsuario = IdUsuario;
                    Obj.IdRol = IdRol;
                    Obj.Nombre = Nombre;
                    Obj.TipoDocumento = TipoDocumento;
                    Obj.NumDocumento = NumDocumento;
                    Obj.Direccion = Direccion;
                    Obj.Telefono = Telefono;
                    Obj.Email = Email;
                    Obj.Clave = Clave;
                    return Datos.Actualizar(Obj);
                }
            }
        }
        public static string Eliminar(int IdUsuario)
        {
            DUsuario Datos = new DUsuario();
            return Datos.Eliminar(IdUsuario);
        }
        public static string Activar(int IdUsuario)
        {
            DUsuario Datos = new DUsuario();
            return Datos.Activar(IdUsuario);
        }
        public static string Desactivar(int IdUsuario)
        {
            DUsuario Datos = new DUsuario();
            return Datos.Desactivar(IdUsuario);
        }
    }
}
