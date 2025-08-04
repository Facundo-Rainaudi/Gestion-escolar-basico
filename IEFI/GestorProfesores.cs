using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IEFI
{
    internal class GestorProfesores
    {
        //Creamos las listas a utilizar en nuestros metodos.
        private List<Profesores> A = new List<Profesores>();
        private List<Profesores> B = new List<Profesores>();

        public void ListarProfesores()
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("----------");
            Console.WriteLine("PROFESORES");
            Console.WriteLine("----------");
            Console.WriteLine("");

            //Hacemos la conexion a la base de datos.
            SqlConnection conexion = GestorBD.conectar();

            //Realizamos la funcion "select" para buscar en la tabla "Profesores" el nombre ingresado.
            string cadena = "select * from Profesores order by Id";
            //Creamos un objeto llamado "comando1" y le pasamos como referencia la conexion.
            SqlCommand comando = new SqlCommand(cadena, conexion);
            //Llamamos al metodo "ExecuteReader()" para q recuperar los datos de nuestra base de datos.
            SqlDataReader registros = comando.ExecuteReader();

            while (registros.Read()) //Creamos un ciclo "while" para recorrer y registrar q existen los datos.
            {
                int id = int.Parse(registros["Id"].ToString()); //Buscamos en la base de datos el "Id" y lo guardamos en una variable.
                string nombre = registros["Nombre"].ToString();

                //Enviamos las variables creadas y instanciamos los atributos de nuestro objeto "Profesores".
                Profesores profesores = new Profesores(id, nombre);
                A.Add(profesores); //Añadimos los datos a la lista creada "A".
            }
            conexion.Close(); //Cerramos la conexion.

            foreach (Profesores item in A) //Recorremos todos los datos guardados en la lista "A".
            {
                //Mostramos los datos que tiene nuestra lista "A".
                Console.WriteLine("----------------------------------------------------------");
                Console.WriteLine($"Id: {item.Id}");
                Console.WriteLine($"Nombre: {item.Nombre}");
                Console.WriteLine("----------------------------------------------------------");
            }
            Console.WriteLine("");
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadKey();
        }//Metodo para mostrar todos los Profesores de la base de datos.
        public void ListarUnProfesor(string msj)
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("------------------");
            Console.WriteLine("LISTAR UN PROFESOR");
            Console.WriteLine("------------------");
            Console.WriteLine("");

            bool ciclo1 = false; //Creamos una variable booleana para registrar algun error en el ciclo.
            while (!ciclo1)
            {
                Console.Write(msj); //Recibimos el "msj" desde el archivo "Program.cs"
                string n = Console.ReadLine(); //Guardamos el dato pedido en el "msj" en una variable.

                //Hacemos la conexion a la base de datos.
                SqlConnection conexion = GestorBD.conectar();

                //Realizamos la funcion "select" para buscar en la tabla "Profesores" el nombre que queremos ver.
                string cadena = $"select * from Profesores where Nombre like '%{n}%'";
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

                        //Enviamos las variables creadas y instanciamos los atributos de nuestro objeto "Profesores".
                        Profesores Profesores = new Profesores(id, nombre);
                        B.Add(Profesores); //Añadimos los datos a la lista creada "B".

                        ciclo1 = true; //Si se registraron los datos, cambia de estado la variable.
                    }
                    conexion.Close(); //Cerramos la conexion.
                    if (flag == false) //Si "flag", no cambia de estado entra y nos muestra el mensaje.
                    {
                        throw new Exception("No se encontro el profesor solicitado");
                    }
                }
                //En el caso de haber un error en el procedimiento anterior, se genera una exepcion y mostramos los mensajes de error.
                catch (Exception ex)
                {
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine(ex.ToString());
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("-----------------------------------");
                }
            }

            foreach (Profesores item in B) //Recorremos y mostramos los valores solicitados anteriormente.
            {
                Console.WriteLine("----------------------");
                Console.WriteLine($"Id: {item.Id}");
                Console.WriteLine($"Profesor: {item.Nombre}");
                Console.WriteLine("----------------------");
            }

            bool ciclo2 = false; //Creamos una variable booleana para registrar algun error en el ciclo.
            while (!ciclo2)
            {
                Console.Write("Ingrese el id del profesor para mostrar todos sus datos: ");
                int i = int.Parse(Console.ReadLine());

                Console.Clear(); //Limpiamos la terminal.
                B.Clear(); //Limpiamos la lista "B".

                //Generamos la conexion con la base de datos.
                SqlConnection conexion1 = GestorBD.conectar();

                //Realizamos la funcion "select" para buscar en la tabla "Profesores" el id del alumno.
                string cadena1 = $"select * from Profesores where Id = {i};";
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

                        Profesores Profesores = new Profesores(id, nombre);
                        B.Add(Profesores);

                        Console.WriteLine("------------------------------");
                        Console.WriteLine($"Id: {id}");
                        Console.WriteLine($"Profesor: {nombre}");
                        Console.WriteLine("------------------------------");

                        ciclo2 = true;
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
            }
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadKey();
        }//Metodo para buscar un profesor en especifico y mostrarlo.
        public void AgregarProfesor()
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("---------------------------------------");
            Console.WriteLine("AGREGAR UN PROFESOR CON TODOS SUS DATOS");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("");

            bool ciclo = false;
            while (!ciclo)
            {
                try
                {

                    //Ingresados los datos.
                    Console.Write("Ingrese el nombre del profesor: ");
                    string nom = Console.ReadLine();

                    ciclo = true;

                    //Hacemos la conexion a la base de datos.
                    SqlConnection conexion = GestorBD.conectar();

                    //Realizamos la funcion "insert", donde vamos a ingresar los datos almacenamos anteriormente
                    //y los registramos en la tabla "Profesores" de la base de datos.
                    string cadena = "insert into Profesores(Nombre) values('" + nom + "')";
                    SqlCommand comando = new SqlCommand(cadena, conexion);
                    comando.ExecuteNonQuery();

                    Console.WriteLine("------------------------------------");
                    Console.WriteLine("Los datos se guardaron correctamente");
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine("");
                    conexion.Close(); //Cerramos la conexion.
                }
                catch (Exception ex)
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
        }//Metodo para agregar un profesor nuevo a la base de datos.
        public void ModificarProfesor(string msj)
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("--------------------");
            Console.WriteLine("MODIFICAR PROFESORES");
            Console.WriteLine("--------------------");
            Console.WriteLine("");

            bool ciclo = false;
            while (!ciclo)
            {
                try
                {
                    ListarUnProfesor(msj); //Recibimos el "msj" desde el archivo "Program.cs" 
                    int i = B[0].Id; //Obtenemos el "id" de la lista "B" y lo guardamos en una variable.

                    Console.Write("Ingrese que campo desea modificar: ");
                    string c = Console.ReadLine();
                    Console.Write($"Ingrese el nuevo {c}: ");
                    string m = Console.ReadLine();

                        //Hacemos la conexion a la base de datos.
                        SqlConnection conexion = GestorBD.conectar();

                        string cadena = $"update Profesores set {c} = '{m}' where Id = {i}";
                        SqlCommand comando = new SqlCommand(cadena, conexion);

                        int cant;
                        cant = comando.ExecuteNonQuery(); //Llamamos al metodo "ExecuteNonQuery()" para q ejecute el "comando".
                        if (cant == 1)
                        {
                            Console.WriteLine("-------------------------------------");
                            Console.WriteLine("Se modificaron los datos del profesor");
                            Console.WriteLine($"{c}");
                            Console.WriteLine($"{m}");
                            Console.WriteLine("-------------------------------------");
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
                catch (Exception ex)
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
        }//Metodo para modificar a un profesor. Lo buscamos a traves de su id.
        public void EliminarProfesor(string msj)
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("-------------------");
            Console.WriteLine("ELIMINAR PROFESORES");
            Console.WriteLine("-------------------");
            Console.WriteLine("");

            bool ciclo = false;
            while (!ciclo)
            {
                try
                {
                    ListarUnProfesor(msj); //Llamamos al metodo para buscar el alumno.
                    int i = (B[0].Id); //Obtenemos el "id" de la lista "B" y lo guardamos en una variable.

                    //Hacemos la conexion a la base de datos.
                    SqlConnection conexion = GestorBD.conectar();

                    //Realizamos la funcion "delete" para borrar el "id" de la tabla "Profesores" de la base de datos.
                    string cadena = $"delete from Profesores where Id = {i}";
                    //Creamos un objeto llamado "comando2" y le pasamos como referencia la conexion.
                    SqlCommand comando = new SqlCommand(cadena, conexion);

                    int cant;
                    cant =comando.ExecuteNonQuery(); //Llamamos al metodo "ExecuteNonQuery()" para q ejecute el "comando2".
                    if (cant == 1)
                    {
                        Console.WriteLine("----------------------");
                        Console.WriteLine("Se elimino el profesor");
                        Console.WriteLine("----------------------");
                    }
                    conexion.Close(); //Cerramos la conexcion con la base de datos.
                }
                catch (Exception ex)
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
        }//Metodo para eliminar un profesor de la base de datos.
    }
}
