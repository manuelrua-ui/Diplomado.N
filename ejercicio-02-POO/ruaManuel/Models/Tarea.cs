using System;
using ruaManuel.Enums;
using ruaManuel.Interfaces;

namespace ruaManuel.Models 
{
    public class Tarea : IExportables
    {
        private static int contador = 1;

        public int Id { get; private set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public Prioridad Prioridad { get; set; }
        public string Categoria { get; set; }
        public bool Completada { get; set; }
        public DateTime FechaCreacion { get; set; }

        public Tarea()
        {
            Id = contador++;
            FechaCreacion = DateTime.Now;
            Completada = false;
        }

        public virtual void MostrarInfo()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Descripción: {Descripcion}");
            Console.WriteLine($"Prioridad: {Prioridad}");
            Console.WriteLine($"Categoría: {Categoria}");
            Console.WriteLine($"Completada: {Completada}");
            Console.WriteLine($"Fecha de creación: {FechaCreacion}");
        }

        public virtual string Exportar()
        {
            return $"{Id}|{Titulo}|{Prioridad}|{Completada}";
        }
    }
}