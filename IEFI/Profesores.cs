using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IEFI
{
    internal class Profesores
    {
        //Atributos
        public int Id;
        public string Nombre;

        //Constructor
        public Profesores(int Id, string Nombre)
        {
            this.Id = Id;
            this.Nombre = Nombre;
        }
    }
}
