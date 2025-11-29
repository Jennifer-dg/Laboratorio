using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio.Models
{
    public class Acceso
    {
        public int IdTrabajador { get; set; }
        public string Zona { get; set; }
        public string Hora { get; set; }

        public Acceso(int id, string zona, string hora)
        {
            IdTrabajador = id;
            Zona = zona;
            Hora = hora;
        }

        public override string ToString()
        {
            return $"[{IdTrabajador}, {Zona}, {Hora}]";
        }
    }
}