using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace IEFI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GestorAlumnos gestorAlumnos = new GestorAlumnos();
            GestorProfesores gestorProfesores = new GestorProfesores();
            GestorMaterias gestorMaterias = new GestorMaterias();

            int opcionMenuPrincipal;
            int opcionMenuSecundario;
            do
            {
                opcionMenuPrincipal = IngresarOpcionMenuPrincipal();

                Console.WriteLine("");
                switch (opcionMenuPrincipal)
                {
                    //
                    case 1:
                        opcionMenuSecundario = IngresarOpcionMenuSecundario();
                        if (opcionMenuSecundario == 1) gestorAlumnos.ListarAlumnos();
                        if (opcionMenuSecundario == 2) gestorAlumnos.ListarUnAlumno("Ingrese el alumno que quiere mostrar: ");
                        if (opcionMenuSecundario == 3) gestorAlumnos.AgregarAlumno();
                        if (opcionMenuSecundario == 4) gestorAlumnos.ModificarAlumno("Ingrese el nombre del alumno que quiere modificar: ");
                        if (opcionMenuSecundario == 5) gestorAlumnos.EliminarAlumno("Ingrese el nombre del alumno que quiere eliminar: ");                        if (opcionMenuSecundario == 1) gestorAlumnos.ListarAlumnos();

                        break;
                    //
                    case 2:
                        opcionMenuSecundario = IngresarOpcionMenuSecundario();
                        if (opcionMenuSecundario == 1) gestorProfesores.ListarProfesores();
                        if (opcionMenuSecundario == 2) gestorProfesores.ListarUnProfesor("Ingrese el profesor que quiere mostrar: ");
                        if (opcionMenuSecundario == 3) gestorProfesores.AgregarProfesor();
                        if (opcionMenuSecundario == 4) gestorProfesores.ModificarProfesor("Ingrese el nombre del profesor que quiere modificar: ");
                        if (opcionMenuSecundario == 5) gestorProfesores.EliminarProfesor("Ingrese el nombre del profesor que quiere eliminar: ");
                        

                        break;
                    //
                    case 3:
                        opcionMenuSecundario = IngresarOpcionMenuSecundario();
                        if (opcionMenuSecundario == 1) gestorMaterias.ListarMaterias();
                        if (opcionMenuSecundario == 2) gestorMaterias.ListarUnaMateria("Ingrese la materia que quiere mostrar: ");
                        if (opcionMenuSecundario == 3) gestorMaterias.AgregarMateria();
                        if (opcionMenuSecundario == 4) gestorMaterias.ModificarMateria("Ingrese el nombre de la materia que quiere modificar: ");
                        if (opcionMenuSecundario == 5) gestorMaterias.EliminarMateria("Ingrese el nombre de la materia que quiere eliminar: ");


                        Console.WriteLine("");
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        break;
                    //
                    case 4:
                        if(opcionMenuPrincipal == 4)
                        {
                            Console.WriteLine(" ----------------------------------- ");
                            Console.WriteLine("- GRACIAS POR UTIILIZAR EL PROGRAMA -");
                            Console.WriteLine(" ----------------------------------- ");
                        }
                        break;
                    //
                }   
                Console.ReadKey();
            } while (opcionMenuPrincipal != 4);

            Console.WriteLine("");
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadKey();
        }
        static int IngresarOpcionMenuPrincipal()
        {
            //Declaramos variables.
            int opcion;
            bool ingresoCorrecto;

            do
            {
                Console.ResetColor(); //Reseteamos el color de nuestra terminal.
                Console.Clear(); //Limpiamos la terminal.

                //Console.WriteLine("-----------------------");
                Console.WriteLine("- Sistema Univeristario -");
                Console.WriteLine("");

                Console.WriteLine("-------------------------");
                Console.WriteLine("-         MENU          -");
                Console.WriteLine("-------------------------");

                //Mostramos las opciones para nuestro menu.
                Console.WriteLine("1 - Alumnos");
                Console.WriteLine("2 - Profesores");
                Console.WriteLine("3 - Materias");
                Console.WriteLine("4 - Salir");

                Console.WriteLine("");
                Console.Write("Ingrese la opcion que quiera realizar: ");
                //Metodo donde devolvemos un bool, siempre y cuando pueda convertir lo q ingresamos por consola.
                //Si lo logra convertir, guardamos la convercion.
                ingresoCorrecto = int.TryParse(Console.ReadLine(), out opcion);

                if (!ingresoCorrecto || opcion < 1 || opcion > 4)
                {
                    Console.ForegroundColor = ConsoleColor.Red; //Mostramos nuestro msj con un color (rojo).
                    Console.WriteLine("Para continuar debe ingresar una opcion valida");
                    Console.WriteLine("Presione cualquier tecla para continuar");
                    Console.ReadKey();
                }

            } while (!ingresoCorrecto || opcion < 1 || opcion > 4); //Permanecemos en el ciclo "do-while" hasta q una opcion sea distinta.

            return opcion; //Devolvemos el valor de opcion.
        }
        static int IngresarOpcionMenuSecundario()
        {
            bool ingresoCorrecto;
            int opcionSecundario;

            do
            {
                Console.ResetColor(); //Reseteamos el color de nuestra terminal.
                Console.Clear(); //Limpiamos la terminal.

                Console.WriteLine("-------------------------");
                //Mostramos las opciones para nuestro menu.
                Console.WriteLine("1 - Listar todos");
                Console.WriteLine("2 - Listar uno");
                Console.WriteLine("3 - Agregar");
                Console.WriteLine("4 - Modificar");
                Console.WriteLine("5 - Eliminar");
                Console.WriteLine("6 - Salir");
                Console.WriteLine("-------------------------");

                Console.WriteLine("");
                Console.Write("Ingrese la opcion que quiera realizar: ");
                //Metodo donde devolvemos un bool, siempre y cuando pueda convertir lo q ingresamos por consola.
                //Si lo logra convertir, guardamos la convercion.
                ingresoCorrecto = int.TryParse(Console.ReadLine(), out opcionSecundario);

                if (!ingresoCorrecto || opcionSecundario < 1 || opcionSecundario > 6)
                {
                    Console.ForegroundColor = ConsoleColor.Red; //Mostramos nuestro msj con un color (rojo).
                    Console.WriteLine("Para continuar debe ingresar una opcion valida");
                    Console.WriteLine("Presione cualquier tecla para continuar");
                    Console.ReadKey();
                }

            } while (!ingresoCorrecto || opcionSecundario < 1 || opcionSecundario > 6); //Permanecemos en el ciclo "do-while" hasta q una opcion sea distinta.

            return opcionSecundario; //Devolvemos el valor de opcion.
        }
    }
}