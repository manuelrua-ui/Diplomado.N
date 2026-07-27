using System;
using System.Collections.Generic;
using ruaManuel.Enums;
using ruaManuel.Models;
using ruaManuel.Services;

namespace ruaManuel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GestorTareas gestor = new GestorTareas();

            gestor.CargarDeJSON("Data/tareas.json");

            bool salir = false;

            while (!salir)
            {
                Console.Clear();

                Console.WriteLine("=== GESTOR DE TAREAS ===");
                Console.WriteLine("1. Agregar tarea");
                Console.WriteLine("2. Listar todas");
                Console.WriteLine("3. Listar por categoría");
                Console.WriteLine("4. Listar por prioridad");
                Console.WriteLine("5. Marcar como completada");
                Console.WriteLine("6. Mostrar tareas vencidas");
                Console.WriteLine("7. Eliminar tarea");
                Console.WriteLine("8. Exportar a JSON");
                Console.WriteLine("9. Salir");
                Console.Write("\nSeleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":

                        Console.Write("¿Tiene fecha de vencimiento? (S/N): ");
                        string respuesta = Console.ReadLine().ToUpper();

                        if (respuesta == "S")
                        {
                            TareaConVencimiento tarea = new TareaConVencimiento();

                            Console.Write("Título: ");
                            tarea.Titulo = Console.ReadLine();

                            Console.Write("Descripción: ");
                            tarea.Descripcion = Console.ReadLine();

                            Console.Write("Categoría: ");
                            tarea.Categoria = Console.ReadLine();

                            Console.WriteLine("Prioridad");
                            Console.WriteLine("0. Baja");
                            Console.WriteLine("1. Media");
                            Console.WriteLine("2. Alta");
                            Console.WriteLine("3. Crítica");

                            tarea.Prioridad = (Prioridad)int.Parse(Console.ReadLine());

                            Console.Write("Fecha de vencimiento (yyyy-MM-dd): ");
                            tarea.FechaVencimiento = DateTime.Parse(Console.ReadLine());

                            gestor.Agregar(tarea);
                        }
                        else
                        {
                            Tarea tarea = new Tarea();

                            Console.Write("Título: ");
                            tarea.Titulo = Console.ReadLine();

                            Console.Write("Descripción: ");
                            tarea.Descripcion = Console.ReadLine();

                            Console.Write("Categoría: ");
                            tarea.Categoria = Console.ReadLine();

                            Console.WriteLine("Prioridad");
                            Console.WriteLine("0. Baja");
                            Console.WriteLine("1. Media");
                            Console.WriteLine("2. Alta");
                            Console.WriteLine("3. Crítica");

                            tarea.Prioridad = (Prioridad)int.Parse(Console.ReadLine());

                            gestor.Agregar(tarea);
                        }

                        Console.WriteLine("\nTarea agregada correctamente.");
                        Console.ReadKey();
                        break;

                    case "2":

                        List<Tarea> lista = gestor.ObtenerTodas();

                        if (lista.Count == 0)
                        {
                            Console.WriteLine("No hay tareas.");
                        }
                        else
                        {
                            foreach (Tarea tarea in lista)
                            {
                                tarea.MostrarInfo();
                                Console.WriteLine();
                            }
                        }

                        Console.ReadKey();
                        break;

                    case "3":

                        Console.Write("Categoría: ");
                        string categoria = Console.ReadLine();

                        List<Tarea> categorias = gestor.ListarPorCategoria(categoria);

                        foreach (Tarea tarea in categorias)
                        {
                            tarea.MostrarInfo();
                            Console.WriteLine();
                        }

                        Console.ReadKey();
                        break;

                    case "4":

                        Console.WriteLine("0. Baja");
                        Console.WriteLine("1. Media");
                        Console.WriteLine("2. Alta");
                        Console.WriteLine("3. Crítica");

                        Prioridad prioridad = (Prioridad)int.Parse(Console.ReadLine());

                        List<Tarea> prioridades = gestor.ListarPorPrioridad(prioridad);

                        foreach (Tarea tarea in prioridades)
                        {
                            tarea.MostrarInfo();
                            Console.WriteLine();
                        }

                        Console.ReadKey();
                        break;

                    case "5":

                        Console.Write("ID de la tarea: ");
                        int id = int.Parse(Console.ReadLine());

                        gestor.Completar(id);

                        Console.WriteLine("Tarea completada.");
                        Console.ReadKey();
                        break;

                                        case "6":

                        List<Tarea> vencidas = gestor.ObtenerVencidas();

                        if (vencidas.Count == 0)
                        {
                            Console.WriteLine("No hay tareas vencidas.");
                        }
                        else
                        {
                            foreach (Tarea tarea in vencidas)
                            {
                                tarea.MostrarInfo();
                                Console.WriteLine();
                            }
                        }

                        Console.ReadKey();
                        break;

                    case "7":

                        Console.Write("ID de la tarea a eliminar: ");
                        int eliminar = int.Parse(Console.ReadLine());

                        gestor.Eliminar(eliminar);

                        Console.WriteLine("Tarea eliminada.");
                        Console.ReadKey();
                        break;

                    case "8":

                        gestor.GuardarEnJSON("Data/tareas.json");

                        Console.WriteLine("Datos exportados correctamente.");
                        Console.ReadKey();
                        break;

                    case "9":

                        gestor.GuardarEnJSON("Data/tareas.json");
                        salir = true;
                        break;

                    default:

                        Console.WriteLine("Opción inválida.");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}