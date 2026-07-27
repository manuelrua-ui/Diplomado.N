using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ruaManuel.Enums;
using ruaManuel.Models;

namespace ruaManuel.Services
{
    public class GestorTareas
    {
        private List<Tarea> tareas;

        public GestorTareas()
        {
            tareas = new List<Tarea>();
        }

        public void Agregar(Tarea tarea)
        {
            tareas.Add(tarea);
        }

        public List<Tarea> ObtenerTodas()
        {
            return tareas;
        }

        public void Completar(int id)
        {
            Tarea tarea = tareas.Find(t => t.Id == id);

            if (tarea != null)
            {
                tarea.Completada = true;
            }
        }

        public List<Tarea> ListarPorCategoria(string categoria)
        {
            return tareas
                .Where(t => t.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Tarea> ListarPorPrioridad(Prioridad prioridad)
        {
            return tareas
                .Where(t => t.Prioridad == prioridad)
                .ToList();
        }

        public List<Tarea> ObtenerVencidas()
        {
            List<Tarea> vencidas = new List<Tarea>();

            foreach (Tarea tarea in tareas)
            {
                if (tarea is TareaConVencimiento tv)
                {
                    if (tv.FechaVencimiento < DateTime.Now && !tv.Completada)
                    {
                        vencidas.Add(tv);
                    }
                }
            }

            return vencidas;
        }

        public void Eliminar(int id)
        {
            Tarea tarea = tareas.Find(t => t.Id == id);

            if (tarea != null)
            {
                tareas.Remove(tarea);
            }
        }

        public void GuardarEnJSON(string archivo)
        {
            JsonSerializerOptions opciones = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(tareas, opciones);

            File.WriteAllText(archivo, json);
        }

        public void CargarDeJSON(string archivo)
        {
            try
            {
                if (!File.Exists(archivo))
                {
                    return;
                }

                string json = File.ReadAllText(archivo);

                List<Tarea>? datos = JsonSerializer.Deserialize<List<Tarea>>(json);

                if (datos != null)
                {
                    tareas = datos;
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Error al cargar el archivo JSON.");
            }
        }
    }
}