using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Entidades
{
    public class Sesion
    {
        public int IdSesion {get; set;}
        public int IdUsuario {get; set;}
        public string Nombre { get; set;}
        public int IdRol {get; set;}
        public string Rol {  get; set;}
        public DateTime FechaIngreso {get; set;}
        public DateTime FechaSalida { get; set; }
    }
}
