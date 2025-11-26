using Sistema.Datos;
using Sistema.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Negocio
{
    public class NCategoria
    {
        public static DataTable Listar() 
        {
            DCategoria Datos = new DCategoria();
            return Datos.Listar();
        }
        public static DataTable Seleccionar()
        {
            DCategoria Datos = new DCategoria();
            return Datos.Seleccionar();
        }
        public static DataTable Buscar(string valor)
        {
            DCategoria Datos = new DCategoria();
            return Datos.Buscar(valor);
        }
        public static string Insertar(string Nombre, string Descripcion)
        {
            DCategoria Datos = new DCategoria();
            string Existe = Datos.Existe(Nombre);
            if (Existe.Equals("1"))
            {
                //La categoria Existe
                return "La Categoria ya existe";
            }
            else 
            {
                //La categoria NO existe
                Categoria Obj = new Categoria();
                Obj.Nombre = Nombre;
                Obj.Descripcion = Descripcion;
                return Datos.Insertar(Obj);
            }
        }
        public static string Actualizar(int IdCategoria, string nombreAnt, string Nombre, string Descripcion)
        {
            DCategoria Datos = new DCategoria();
            Categoria obj = new Categoria();
            //Verificar si el nombre Anterior es igual nombre Actual
            if (nombreAnt.Equals(Nombre))
            {
                obj.IdCategoria = IdCategoria;
                obj.Nombre = Nombre;
                obj.Descripcion = Descripcion;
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
                    obj.IdCategoria = IdCategoria;
                    obj.Nombre = Nombre;
                    obj.Descripcion = Descripcion;
                    return Datos.Actualizar(obj);
                }
            }
            /*DCategoria Datos = new DCategoria();
            string Existe = Datos.Existe(Nombre);
            if (Existe.Equals("1"))
            {
                //La categoria Existe
                return "La Categoria que desea actualizar ya existe";
            }
            else
            {
                //La categoria NO existe
                Categoria Obj = new Categoria();
                Obj.IdCategoria = IdCategoria;
                Obj.Nombre = Nombre;
                Obj.Descripcion = Descripcion;
                return Datos.Actualizar(Obj);
            }*/
        }
        public static string Eliminar(int IdCategoria)
        {
            DCategoria Datos = new DCategoria();
            return Datos.Eliminar(IdCategoria);
        }
        public static string Activar(int IdCategoria)
        {
            DCategoria Datos = new DCategoria();
            return Datos.Activar(IdCategoria);
        }
        public static string Desactivar(int IdCategoria)
        {
            DCategoria Datos = new DCategoria();
            return Datos.Desactivar(IdCategoria);
        }
    }
}
