using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core;

    public class Actividades
    {
        public int IdActividad { get; set; }
        public string descripcion { get; set; }
        public DateTime fecha { get; set; }

        public Actividades(int idActividad, string descripcion, DateTime fecha)
        {
            IdActividad = idActividad;
            this.descripcion = descripcion;
            this.fecha = fecha;
        }
    }