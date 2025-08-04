using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace IEFI
{
    internal class Alumnos
    {
        //Atributos
        public int Id;
        public string Nombre;
        public string FechaDeNacimiento;
        public int Edad;
        public string Legajo;
        public string PC;
        public string Hijos;
        public int AnoDeCursado;

        //Constructor
        public Alumnos(int Id, string Nombre, string FechaDeNacimiento, int Edad, string Legajo, string PC, string Hijos, int AnoDeCursado)
        {
            this.Id = Id;
            this.Nombre = Nombre;
            this.FechaDeNacimiento = FechaDeNacimiento;
            this.Edad = Edad;
            this.Legajo = Legajo;
            this.PC = PC;
            this.Hijos = Hijos;
            this.AnoDeCursado = AnoDeCursado;
        }
    }
}
