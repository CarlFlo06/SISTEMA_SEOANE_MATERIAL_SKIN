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
    public class NArticulo
    {
        //
        public static DataTable Listar()
        {
            DArticulo Datos = new DArticulo();
            return Datos.Listar();
        }
        public static DataTable Buscar(string valor)
        {
            DArticulo Datos = new DArticulo();
            return Datos.Buscar(valor);
        }
        public static DataTable BuscarCodigo(string valor)
        {
            DArticulo Datos = new DArticulo();
            return Datos.BuscarCodigo(valor);
        }
        public static DataTable BuscarCodigoVenta(string valor)
        {
            DArticulo Datos = new DArticulo();
            return Datos.BuscarCodigoVenta(valor);
        }
        public static DataTable BuscarVentaxNombre(string valor)
        {
            DArticulo Datos = new DArticulo();
            return Datos.BuscarVentaxNombre(valor);
        }
        public static string Insertar(int IdCategoria, string Codigo, string Nombre, decimal PrecioVenta, int Stock, string Descripcion, string Imagen)
        {
            DArticulo Datos = new DArticulo();
            string Existe = Datos.Existe(Nombre);
            if (Existe.Equals("1"))
            {
                //La categoria Existe
                return "El articulo ya existe";
            }
            else
            {
                //La articulo NO existe
                Articulo Obj = new Articulo();
                Obj.IdCategoria = IdCategoria;
                Obj.Codigo = Codigo;
                Obj.Nombre = Nombre;
                Obj.PrecioVenta = PrecioVenta;
                Obj.Stock = Stock;
                Obj.Descripcion = Descripcion;
                Obj.Imagen = Imagen;
                return Datos.Insertar(Obj);
            }
        }
        public static string Actualizar(int IdArticulo, int IdCategoria, string Codigo, string NombreAnt, string Nombre, decimal PrecioVenta, int Stock, string Descripcion, string Imagen)
        {
            DArticulo Datos = new DArticulo();
            Articulo Obj = new Articulo();
            
            if (NombreAnt.Equals(Nombre))
            {  
                //La categoria NO existe
                Obj.IdArticulo = IdArticulo;
                Obj.IdCategoria = IdCategoria;
                Obj.Codigo = Codigo;
                Obj.Nombre = Nombre;
                Obj.PrecioVenta = PrecioVenta;
                Obj.Stock = Stock;
                Obj.Descripcion = Descripcion;
                Obj.Imagen = Imagen;
                return Datos.Actualizar(Obj);

            }
            else
            {
                //La categoria Existe
                string Existe = Datos.Existe(Nombre);

                if (Existe.Equals("1"))
                {
                    return "el articulo que desea Actualizar ya existe";
                }
                else
                {
                    Obj.IdArticulo = IdArticulo;
                    Obj.IdCategoria = IdCategoria;
                    Obj.Codigo = Codigo;
                    Obj.Nombre = Nombre;
                    Obj.PrecioVenta = PrecioVenta;
                    Obj.Stock = Stock;
                    Obj.Descripcion = Descripcion;
                    Obj.Imagen = Imagen;
                    return Datos.Actualizar(Obj);

                }

            }
        }
        public static string Eliminar(int IdArticulo)
        {
            DArticulo Datos = new DArticulo();
            return Datos.Eliminar(IdArticulo);
        }
        public static string Activar(int IdArticulo)
        {
            DArticulo Datos = new DArticulo();
            return Datos.Activar(IdArticulo);
        }
        public static string Desactivar(int IdArticulo)
        {
            DArticulo Datos = new DArticulo();
            return Datos.Desactivar(IdArticulo);
        }
    }
}

