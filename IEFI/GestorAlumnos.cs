using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IEFI
{
    internal class GestorAlumnos
    {
        //Creamos las listas a utilizar en nuestros metodos.
        private List<Alumnos> A = new List<Alumnos>();
        private List<Alumnos> B = new List<Alumnos>();  

        //Metodos.
        public void ListarAlumnos()
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("-------");
            Console.WriteLine("ALUMNOS");
            Console.WriteLine("-------");
            Console.WriteLine("");

            //Hacemos la conexion a la base de datos.
            SqlConnection conexion = GestorBD.conectar();

            //Realizamos la funcion "select" para buscar en la tabla "Alumnos" el nombre ingresado.
            string cadena = "select * from Alumnos order by Id";
            //Creamos un objeto llamado "comando1" y le pasamos como referencia la conexion.
            SqlCommand comando = new SqlCommand(cadena, conexion);
            //Llamamos al metodo "ExecuteReader()" para q recuperar los datos de nuestra base de datos.
            SqlDataReader registros = comando.ExecuteReader();

            while (registros.Read()) //Creamos un ciclo "while" para recorrer y registrar q existen los datos.
            {
                int id = int.Parse(registros["Id"].ToString()); //Buscamos en la base de datos el "Id" y lo guardamos en una variable.
                string nombre = registros["Nombre"].ToString();
                string FN = registros["FechaDeNacimiento"].ToString();
                int edad = int.Parse(registros["Edad"].ToString());
                string legajo = registros["Legajo"].ToString();
                string PC = registros["TienePC"].ToString();
                string hijos = registros["Hijos"].ToString();
                int cursado = int.Parse(registros["AnoCursado"].ToString());

                //Enviamos las variables creadas y instanciamos los atributos de nuestro objeto "Alumnos".
                Alumnos alumnos = new Alumnos(id, nombre, FN, edad, legajo, PC, hijos, cursado); 
                A.Add(alumnos); //Añadimos los datos a la lista creada "A".
            }
            conexion.Close(); //Cerramos la conexion.

            foreach (Alumnos item in A) //Recorremos todos los datos guardados en la lista "A".
            {
                //Mostramos los datos que tiene nuestra lista "A".
                Console.WriteLine("----------------------------------------------------------");
                Console.WriteLine($"Id: {item.Id}");
                Console.WriteLine($"Legajo: {item.Legajo}");
                Console.WriteLine($"Nombre: {item.Nombre}");
                Console.WriteLine($"F.Nacimiento: {item.FechaDeNacimiento} - Edad: {item.Edad}");
                Console.WriteLine($"Año en Curso: {item.AnoDeCursado}");
                Console.WriteLine($"Tiene Pc: {item.PC}");
                Console.WriteLine($"Tiene Hijos: {item.Hijos}");
                Console.WriteLine("----------------------------------------------------------");
            }
            Console.WriteLine("");
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadKey();
        }//Metodo para mostrar todos los alumnos de la base de datos.
        public void ListarUnAlumno(string msj)
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("----------------");
            Console.WriteLine("LISTAR UN ALUMNO");
            Console.WriteLine("----------------");
            Console.WriteLine("");

            bool ciclo1 = false; //Creamos una variable booleana para registrar algun error en el ciclo.
            while(!ciclo1)
            {
                Console.Write(msj); //Recibimos el "msj" desde el archivo "Program.cs"
                string n = Console.ReadLine(); //Guardamos el dato pedido en el "msj" en una variable.

                //Hacemos la conexion a la base de datos.
                SqlConnection conexion = GestorBD.conectar();

                //Realizamos la funcion "select" para buscar en la tabla "Alumnos" el nombre que queremos ver.
                string cadena = $"select * from Alumnos where Nombre like '%{n}%'";
                //Creamos un objeto llamado "comando" y le pasamos como referencia la conexion.
                SqlCommand comando = new SqlCommand(cadena, conexion);
                //Llamamos al metodo "ExecuteReader()" para q recuperar los datos de nuestra base de datos.
                SqlDataReader registros = comando.ExecuteReader();

                bool flag = false; //Creamos esta variable booleana donde la utilizamos en la exepcion.
                try
                {
                    while (registros.Read()) //Creamos un ciclo "while" para recorrer y registrar q existen los datos.
                    {
                        flag = true; //Si pudo leer, cambia de estado la variable.

                        int id = int.Parse(registros["Id"].ToString());
                        string nombre = registros["Nombre"].ToString();
                        string FN = registros["FechaDeNacimiento"].ToString();
                        int edad = int.Parse(registros["Edad"].ToString());
                        string legajo = registros["Legajo"].ToString();
                        string PC = registros["TienePC"].ToString();
                        string hijos = registros["Hijos"].ToString();
                        int cursado = int.Parse(registros["AnoCursado"].ToString());

                        //Enviamos las variables creadas y instanciamos los atributos de nuestro objeto "Alumnos".
                        Alumnos alumnos = new Alumnos(id, nombre, FN, edad, legajo, PC, hijos, cursado);
                        B.Add(alumnos); //Añadimos los datos a la lista creada "B".

                        ciclo1 = true; //Si se registraron los datos, cambia de estado la variable.
                    }
                    conexion.Close(); //Cerramos la conexion.
                    if (flag == false) //Si "flag", no cambia de estado entra y nos muestra el mensaje.
                    {
                        throw new Exception("No se encontro el alumno solicitado");
                    }
                }
                //En el caso de haber un error en el procedimiento anterior, se genera una exepcion y mostramos los mensajes de error.
                catch (Exception ex) 
                {
                    Console.WriteLine(  "-----------------------------------");
                    Console.WriteLine(ex.ToString());
                    Console.WriteLine(ex.Message);
                    Console.WriteLine(  "-----------------------------------");
                }
            }

            foreach (Alumnos item in B) //Recorremos y mostramos los valores solicitados anteriormente.
            {
                Console.WriteLine("----------------------");
                Console.WriteLine($"Id: {item.Id}");
                Console.WriteLine($"Alumno: {item.Nombre}");
                Console.WriteLine("----------------------");
            }

            bool ciclo2 = false; //Creamos una variable booleana para registrar algun error en el ciclo.
            while (!ciclo2) 
            { 
                Console.Write("Ingrese el id del alumno para mostrar todos sus datos: ");
                int i = int.Parse(Console.ReadLine());

                Console.Clear(); //Limpiamos la terminal.
                B.Clear(); //Limpiamos la lista "B".

                //Generamos la conexion con la base de datos.
                SqlConnection conexion1 = GestorBD.conectar();

                //Realizamos la funcion "select" para buscar en la tabla "Alumnos" el id del alumno.
                string cadena1 = $"select * from Alumnos where Id = {i};";
                SqlCommand comando1 = new SqlCommand(cadena1, conexion1);
                SqlDataReader registros1 = comando1.ExecuteReader();

                bool flag1 = false;
                try
                {
                    if (registros1.Read()) //Verifica si los registros solicitados existen.
                    {
                        flag1 = true;

                        int id = int.Parse(registros1["Id"].ToString());
                        string nombre = registros1["Nombre"].ToString();
                        string FN = registros1["FechaDeNacimiento"].ToString();
                        int edad = int.Parse(registros1["Edad"].ToString());
                        string legajo = registros1["Legajo"].ToString();
                        string PC = registros1["TienePC"].ToString();
                        string hijos = registros1["Hijos"].ToString();
                        int cursado = int.Parse(registros1["AnoCursado"].ToString());

                        Alumnos alumnos = new Alumnos(id, nombre, FN, edad, legajo, PC, hijos, cursado);
                        B.Add(alumnos); 

                        Console.WriteLine("------------------------------");
                        Console.WriteLine($"Id: {id}");
                        Console.WriteLine($"Legajo: {legajo}");
                        Console.WriteLine($"Alumno: {nombre}");
                        Console.WriteLine($"Edad: {edad}");
                        Console.WriteLine($"Fecha de Nacimiento: {FN}");
                        Console.WriteLine($"Tiene PC: {PC}");
                        Console.WriteLine($"Tiene hijos: {hijos}");
                        Console.WriteLine($"Año de cursado: {cursado}");
                        Console.WriteLine("------------------------------");
                        
                        
                    }
                    conexion1.Close(); //Cerramos la conexion.
                    //Console.ReadKey();
                    if (flag1 == false)
                    {
                        throw new Exception("El id ingresado es incorrecto");
                    }
                }
                catch (Exception ex) //Recorremos y mostramos los valores solicitados anteriormente.
                {
                    Console.WriteLine(ex.ToString());
                    Console.WriteLine(ex.Message);
                }
                ciclo2 = true;
            }
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadKey();
        }//Metodo para buscar un alumno en especifico y mostrarlo.
        public void AgregarAlumno()
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("-------------------------------------");
            Console.WriteLine("AGREGAR UN ALUMNO CON TODOS SUS DATOS");
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("");

            bool ciclo = false;
            while (!ciclo) 
            {
                try 
                { 
                
                    //Ingresados los datos.
                    Console.Write("Ingrese un Nombre: ");
                    string nom = Console.ReadLine();
                    Console.Write("Ingrese una Fecha de Nacimiento: ");
                    string FN = Console.ReadLine();
                    Console.Write("Ingrese una edad: ");
                    int edad = int.Parse(Console.ReadLine());
                    Console.Write("Ingrese el Legajo: ");
                    string legajo = Console.ReadLine();
                    Console.Write("Ingrese si tiene PC: ");
                    string PC = Console.ReadLine();
                    Console.Write("Ingrese si tiene Hijos: ");
                    string hijos = Console.ReadLine();
                    Console.Write("Ingrese el año de cursado: ");
                    string cursado = Console.ReadLine();

                    ciclo = true;

                    //Hacemos la conexion a la base de datos.
                    SqlConnection conexion = GestorBD.conectar();

                    //Realizamos la funcion "insert", donde vamos a ingresar los datos almacenamos anteriormente
                    //y los registramos en la tabla "Alumnos" de la base de datos.
                    string cadena = "insert into Alumnos(Nombre, FechaDeNacimiento, Edad, Legajo, TienePC, Hijos, AnoCursado) values('"+ nom + "','" + FN + "'," + edad + ",'" + legajo + "','" + PC + "','" + hijos + "'," + cursado + ")";
                    SqlCommand comando = new SqlCommand(cadena, conexion);
                    comando.ExecuteNonQuery();
                    
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine("Los datos se guardaron correctamente");
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine("");
                    conexion.Close(); //Cerramos la conexion.
                }
                catch(Exception ex)
                {
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine("Los datos ingresados son incorrectos");
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("------------------------------------");
                }
                Console.WriteLine("");
                Console.WriteLine("Presione cualquier tecla para continuar");
                Console.ReadKey();
            }
        }//Metodo para agregar un alumno nuevo a la base de datos.
        public void ModificarAlumno(string msj)
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("-----------------");
            Console.WriteLine("MODIFICAR ALUMNOS");
            Console.WriteLine("-----------------");
            Console.WriteLine("");

            bool ciclo = false;
            while (!ciclo)
            {
                try
                {
                ListarUnAlumno(msj); //Recibimos el "msj" desde el archivo "Program.cs" 
                int i = B[0].Id; //Obtenemos el "id" de la lista "B" y lo guardamos en una variable.

                Console.Write("Ingrese que campo desea modificar: ");
                string c = Console.ReadLine();
                Console.Write($"Ingrese el nuevo {c}: ");
                string m = Console.ReadLine();

                if(c == "AnoCursado") //Si el campo que desea modificar es "AnoCursado" lo cargamos en la base de datos como un entero.
                {
                    //Hacemos la conexion a la base de datos.
                    SqlConnection conexion = GestorBD.conectar();

                    //Realizamos la funcion "update" para modificar algun campo de la tabla "Alumno".
                    string cadena = $"update Alumnos set {c} = {m} where Id = {i}";
                    SqlCommand comando = new SqlCommand(cadena, conexion);

                    int cant;
                    cant = comando.ExecuteNonQuery();
                    if (cant == 1)
                    {
                        Console.WriteLine("-----------------------------------");
                        Console.WriteLine("Se modificaron los datos del alumno");
                        Console.WriteLine($"{c}: {m}");
                        Console.WriteLine("-----------------------------------");
                        ciclo = true;
                    }
                    else
                    {
                        Console.WriteLine("---------------------------");
                        Console.WriteLine("No existe el dato ingresado");
                        Console.WriteLine("---------------------------");
                    }
                    conexion.Close();
                }
                else //Si el campo que desea modificar es otro lo cargamos en la base de datos como un string.
                {
                    //Hacemos la conexion a la base de datos.
                    SqlConnection conexion = GestorBD.conectar();

                    string cadena = $"update Alumnos set {c} = '{m}' where Id = {i}";
                    SqlCommand comando = new SqlCommand(cadena, conexion);

                    int cant;
                    cant = comando.ExecuteNonQuery(); //Llamamos al metodo "ExecuteNonQuery()" para q ejecute el "comando".
                    if (cant == 1)
                    {
                        Console.WriteLine("-----------------------------------");
                        Console.WriteLine("Se modificaron los datos del alumno");
                        Console.WriteLine($"{c}: {m}");
                        Console.WriteLine("-----------------------------------");
                        ciclo = true;
                    }
                    else
                    {
                        Console.WriteLine("---------------------------");
                        Console.WriteLine("No existe el dato ingresado");
                        Console.WriteLine("---------------------------");
                    }
                    conexion.Close();
                }
                }catch (Exception ex)
                {
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine("Los datos ingresados son incorrectos");
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("------------------------------------");
                }
                Console.WriteLine("");
                Console.WriteLine("Presione cualquier tecla para continuar");
                Console.ReadKey();
            }
        }//Metodo para modificar a un alumno. Lo buscamos a traves de su id.
        public void EliminarAlumno(string msj)
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("----------------");
            Console.WriteLine("ELIMINAR ALUMNOS");
            Console.WriteLine("----------------");
            Console.WriteLine("");

            bool ciclo = false;
            while (!ciclo)
            {
                try
                {
                    ListarUnAlumno(msj); //Llamamos al metodo para buscar el alumno.
                    int i = (B[0].Id); //Obtenemos el "id" de la lista "B" y lo guardamos en una variable.

                    //Hacemos la conexion a la base de datos.
                    SqlConnection conexion = GestorBD.conectar();

                    //Realizamos la funcion "delete" para borrar el "id" de la tabla "Alumnos" de la base de datos.
                    string cadenaAlumno = $"delete from Alumnos where Id = {i}";
                    //Creamos un objeto llamado "comando2" y le pasamos como referencia la conexion.
                    SqlCommand comando2 = new SqlCommand(cadenaAlumno, conexion);

                    int cant;
                    cant = comando2.ExecuteNonQuery(); //Llamamos al metodo "ExecuteNonQuery()" para q ejecute el "comando2".
                    if (cant == 1)
                    {
                        Console.WriteLine("--------------------");
                        Console.WriteLine("Se elimino el alumno");
                        Console.WriteLine("--------------------");
                    }

                    conexion.Close(); //Cerramos la conexcion con la base de datos.
                }catch (Exception ex)
                {
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine("Los datos ingresados son incorrectos");
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("------------------------------------");
                }
                ciclo = true;
            }
            Console.WriteLine("");
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadKey();
        }//Metodo para eliminar un alumno de la base de datos.
    }
}
