using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IEFI
{
    internal class GestorMaterias
    {
        //Creamos las listas a utilizar en nuestros metodos.
        private List<Materias> A = new List<Materias>();
        private List<Materias> B = new List<Materias>();

        //Metodos.
        public void ListarMaterias()
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("--------");
            Console.WriteLine("MATERIAS");
            Console.WriteLine("--------");
            Console.WriteLine("");

            //Hacemos la conexion a la base de datos.
            SqlConnection conexion = GestorBD.conectar();

            //Realizamos la funcion "select" para buscar en la tabla "Materias" el nombre ingresado.
            string cadena = "select * from Materias order by Id";
            //Creamos un objeto llamado "comando1" y le pasamos como referencia la conexion.
            SqlCommand comando = new SqlCommand(cadena, conexion);
            //Llamamos al metodo "ExecuteReader()" para q recuperar los datos de nuestra base de datos.
            SqlDataReader registros = comando.ExecuteReader();

            while (registros.Read()) //Creamos un ciclo "while" para recorrer y registrar q existen los datos.
            {
                int id = int.Parse(registros["Id"].ToString()); //Buscamos en la base de datos el "Id" y lo guardamos en una variable.
                string nombre = registros["Nombre"].ToString();

                //Enviamos las variables creadas y instanciamos los atributos de nuestro objeto "Materias".
                Materias Materias = new Materias(id, nombre);
                A.Add(Materias); //Añadimos los datos a la lista creada "A".
            }
            conexion.Close(); //Cerramos la conexion.

            foreach (Materias item in A) //Recorremos todos los datos guardados en la lista "A".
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
        }//Metodo para mostrar todos los Materias de la base de datos.
        public void ListarUnaMateria(string msj)
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("------------------");
            Console.WriteLine("LISTAR UNA MATERIA");
            Console.WriteLine("------------------");
            Console.WriteLine("");

            bool ciclo1 = false; //Creamos una variable booleana para registrar algun error en el ciclo.
            while (!ciclo1)
            {
                Console.Write(msj); //Recibimos el "msj" desde el archivo "Program.cs"
                string n = Console.ReadLine(); //Guardamos el dato pedido en el "msj" en una variable.

                //Hacemos la conexion a la base de datos.
                SqlConnection conexion = GestorBD.conectar();

                //Realizamos la funcion "select" para buscar en la tabla "Materias" el nombre que queremos ver.
                string cadena = $"select * from Materias where Nombre like '%{n}%'";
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

                        //Enviamos las variables creadas y instanciamos los atributos de nuestro objeto "Materias".
                        Materias Materias = new Materias(id, nombre);
                        B.Add(Materias); //Añadimos los datos a la lista creada "B".

                        ciclo1 = true; //Si se registraron los datos, cambia de estado la variable.
                    }
                    conexion.Close(); //Cerramos la conexion.
                    if (flag == false) //Si "flag", no cambia de estado entra y nos muestra el mensaje.
                    {
                        throw new Exception("No se encontro la materia solicitada");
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

            foreach (Materias item in B) //Recorremos y mostramos los valores solicitados anteriormente.
            {
                Console.WriteLine("----------------------");
                Console.WriteLine($"Id: {item.Id}");
                Console.WriteLine($"Materia: {item.Nombre}");
                Console.WriteLine("----------------------");
            }

            bool ciclo2 = false; //Creamos una variable booleana para registrar algun error en el ciclo.
            while (!ciclo2)
            {
                Console.Write("Ingrese el id de la materia para mostrar todos sus datos: ");
                int i = int.Parse(Console.ReadLine());

                Console.Clear(); //Limpiamos la terminal.
                B.Clear(); //Limpiamos la lista "B".

                //Generamos la conexion con la base de datos.
                SqlConnection conexion1 = GestorBD.conectar();

                //Realizamos la funcion "select" para buscar en la tabla "Materias" el id del alumno.
                string cadena1 = $"select * from Materias where Id = {i};";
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

                        Materias Materias = new Materias(id, nombre);
                        B.Add(Materias);

                        Console.WriteLine("------------------------------");
                        Console.WriteLine($"Id: {id}");
                        Console.WriteLine($"Materia: {nombre}");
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
        }//Metodo para buscar una materia en especifico y mostrarlo.
        public void AgregarMateria()
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("---------------------------------------");
            Console.WriteLine("AGREGAR UNA MATERIA CON TODOS SUS DATOS");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("");

            bool ciclo = false;
            while (!ciclo)
            {
                try
                {
                    //Ingresados los datos.
                    Console.Write("Ingrese el nombre de la materia que quiere agregar: ");
                    string nom = Console.ReadLine();
                    Console.Write("Ingrese el id del profesor que va a dar esa materia:");
                    int i = int.Parse(Console.ReadLine());

                    //Hacemos la conexion a la base de datos.
                    SqlConnection conexion = GestorBD.conectar();

                    //Realizamos la funcion "insert", donde vamos a ingresar los datos almacenamos anteriormente
                    //y los registramos en la tabla "Materias" de la base de datos.
                    string cadena = "insert into Materias values('" + nom + "'," + i + ");";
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
                ciclo = true;
                Console.WriteLine("");
            }
        }//Metodo para agregar una materia nueva a la base de datos.
        public void ModificarMateria(string msj)
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("------------------");
            Console.WriteLine("MODIFICAR MATERIAS");
            Console.WriteLine("------------------");
            Console.WriteLine("");

            bool ciclo = false;
            while (!ciclo)
            {
                try
                {
                    ListarUnaMateria(msj); //Recibimos el "msj" desde el archivo "Program.cs" 
                    int i = B[0].Id; //Obtenemos el "id" de la lista "B" y lo guardamos en una variable.

                    Console.Write("Ingrese que campo desea modificar: ");
                    string c = Console.ReadLine();
                    Console.Write($"Ingrese el nuevo {c}: ");
                    string m = Console.ReadLine();

                    //Hacemos la conexion a la base de datos.
                    SqlConnection conexion = GestorBD.conectar();

                    string cadena = $"update Materias set {c} = '{m}' where Id = {i}";
                    SqlCommand comando = new SqlCommand(cadena, conexion);

                    int cant; 
                    cant = comando.ExecuteNonQuery(); //Llamamos al metodo "ExecuteNonQuery()" para q ejecute el "comando".
                    if (cant == 1)
                    {
                        Console.WriteLine("--------------------------------------");
                        Console.WriteLine("Se modificaron los datos de la materia");
                        Console.WriteLine($"{c}: {m}");
                        Console.WriteLine("--------------------------------------");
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
        }//Metodo para modificar a una materia. La buscamos a traves de su id.
        public void EliminarMateria(string msj)
        {
            Console.Clear();
            B.Clear();

            Console.WriteLine("-----------------");
            Console.WriteLine("ELIMINAR MATERIAS");
            Console.WriteLine("-----------------");
            Console.WriteLine("");

            bool ciclo = false;
            while (!ciclo)
            {
                try
                {
                    ListarUnaMateria(msj); //Llamamos al metodo para buscar la materia.
                    int i = (B[0].Id); //Obtenemos el "id" de la lista "B" y lo guardamos en una variable.

                    //Hacemos la conexion a la base de datos.
                    SqlConnection conexion = GestorBD.conectar();

                    //Realizamos la funcion "delete" para borrar el "id" de la tabla "Materias" de la base de datos.
                    string cadenaAlumno = $"delete from Materias where Id = {i}";
                    //Creamos un objeto llamado "comando2" y le pasamos como referencia la conexion.
                    SqlCommand comando2 = new SqlCommand(cadenaAlumno, conexion);

                    int cant;
                    cant = comando2.ExecuteNonQuery(); //Llamamos al metodo "ExecuteNonQuery()" para q ejecute el "comando2".
                    if (cant == 1)
                    {
                        Console.WriteLine("----------------------");
                        Console.WriteLine("Se elimino la materia");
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
        }//Metodo para eliminar una materia de la base de datos.
    }
}
