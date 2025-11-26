using Microsoft.SqlServer.Server;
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
    public class NPersona
    {
        public static DataTable Listar()
        {
            DPersona Datos = new DPersona();
            return Datos.Listar();
        }
        public static DataTable ListarProveedores()
        {
            DPersona Datos = new DPersona();
            return Datos.ListarProveedores();
        }
        public static DataTable ListarClientes()
        {
            DPersona Datos = new DPersona();
            return Datos.ListarClientes();
        }
        public static DataTable Buscar(string valor)
        {
            DPersona Datos = new DPersona();
            return Datos.Buscar(valor);
        }
        public static DataTable BuscarProveedores(string valor)
        {
            DPersona Datos = new DPersona();
            return Datos.BuscarProveedores(valor);
        }
        public static DataTable BuscarClientes(string valor)
        {
            DPersona Datos = new DPersona();
            return Datos.BuscarClientes(valor);
        }
        public static string Insertar(string TipoPersona, string Nombre, string TipoDocumento, string NumDocumento, string Direccion, string Telefono, string Email)
        {
            DPersona Datos = new DPersona();
            //Persona validamos por el Nombre
            string Existe = Datos.Existe(Nombre);
            if (Existe.Equals("1"))
            {
                //La Persona Existe
                return "DUPLICIDAD: El nombre ya se encuentra registrado";
            }
            else
            {
                //La Persona NO existe
                Persona Obj = new Persona();
                Obj.TipoPersona = TipoPersona;
                Obj.Nombre = Nombre;
                Obj.TipoDocumento = TipoDocumento;
                Obj.NumDocumento = NumDocumento;
                Obj.Direccion = Direccion;
                Obj.Telefono = Telefono;
                Obj.Email = Email;

                return Datos.Insertar(Obj);
            }
        }
        public static string Actualizar(int IdPersona, string TipoPersona, string NombreAnt, string Nombre, string TipoDocumento, string NumDocumento, string Direccion, string Telefono, string Email)
        {
            DPersona Datos = new DPersona();
            Persona Obj = new Persona();
            //Verificar si el nombre Anterior es igual nombre Actual
            if (NombreAnt.Equals(Nombre))
            {
                Obj.IdPersona = IdPersona;
                Obj.TipoPersona = TipoPersona;
                Obj.Nombre = Nombre;
                Obj.TipoDocumento = TipoDocumento;
                Obj.NumDocumento = NumDocumento;
                Obj.Direccion = Direccion;
                Obj.Telefono = Telefono;
                Obj.Email = Email;

                return Datos.Actualizar(Obj);
            }
            else
            {
                //Verificamos si el nombre anterior ya eciste en la tabla

                string Existe = Datos.Existe(Nombre);
                if (Existe.Equals("1"))
                {
                    //La Persona Si existe
                    return "La Persona que desea actualizar ya existe";
                }
                else
                {
                    //La Persona No existe
                    Obj.IdPersona = IdPersona;
                    Obj.TipoPersona = TipoPersona;
                    Obj.Nombre = Nombre;
                    Obj.TipoDocumento = TipoDocumento;
                    Obj.NumDocumento = NumDocumento;
                    Obj.Direccion = Direccion;
                    Obj.Telefono = Telefono;
                    Obj.Email = Email;
                    return Datos.Actualizar(Obj);
                }
            }
        }
        public static string Eliminar(int IdPersona)
        {
            DPersona Datos = new DPersona();
            return Datos.Eliminar(IdPersona);
        }
        public static string Activar(int IdPersona)
        {
            DPersona Datos = new DPersona();
            return Datos.Activar(IdPersona);
        }
        public static string Desactivar(int IdPersona)
        {
            DPersona Datos = new DPersona();
            return Datos.Desactivar(IdPersona);
        }
    }
}
