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
    public class NAlumno
    {
        public static DataTable Listar()
        {
            DAlumno Datos = new DAlumno();
            return Datos.Listar();
        }
        public static DataTable Buscar(string Valor)
        {
            DAlumno Datos = new DAlumno();
            return Datos.Buscar(Valor);
        }
        public static string Insertar(string Paternno, string Materno, string Nombre, int Edad)
        {
            DAlumno Datos = new DAlumno();
            string Existe = Datos.Existe(Nombre);
            if (Existe.Equals("1"))
            {
                //La categoria Existe
                return "La Categoria ya existe";
            }
            else
            {
                //La categoria NO existe
                Alumno Obj = new Alumno();
                Obj.Paterno = Paternno;
                Obj.Materno = Materno;
                Obj.Nombre = Nombre;
                Obj.Edad = Edad;
                
                return Datos.Insertar(Obj);
            }
        }
        public static string Actualizar(int IdAlumno, string Paternno, string Materno, string NombreAnt, string Nombre, int Edad)
        {
            DAlumno Datos = new DAlumno();
            Alumno obj = new Alumno();
            //Verificar si el nombre Anterior es igual nombre Actual
            if (NombreAnt.Equals(Nombre))
            {
                obj.IdAlumno = IdAlumno;
                obj.Paterno = Paternno;
                obj.Materno = Materno;
                obj.Nombre = Nombre;
                obj.Edad = Edad;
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
                    obj.Nombre = NombreAnt;
                    obj.IdAlumno = IdAlumno;
                    obj.Paterno = Paternno;
                    obj.Materno = Materno;
                    obj.Nombre = Nombre;
                    obj.Edad = Edad;
                    return Datos.Actualizar(obj);
                }
            }
        }
        public static string Eliminar(int IdAlumno)
        {
            DAlumno Datos = new DAlumno();
            return Datos.Eliminar(IdAlumno);
        }
        public static string Activar(int IdAlumno)
        {
            DAlumno Datos = new DAlumno();
            return Datos.Activar(IdAlumno);
        }
        public static string Desactivar(int IdAlumno)
        {
            DAlumno Datos = new DAlumno();
            return Datos.Desactivar(IdAlumno);
        }
    }
}
