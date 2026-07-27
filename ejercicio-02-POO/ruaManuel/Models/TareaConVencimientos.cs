using System;
using ruaManuel.Enums;

namespace ruaManuel.Models
{
    public class TareaConVencimiento : Tarea
    {
        public DateTime FechaVencimiento { get; set; }

        public override void MostrarInfo()
        {
            base.MostrarInfo(); // Muestra la info de la clase base
            Console.WriteLine($"Fecha de vencimiento: {FechaVencimiento.ToString("yyyy-MM-dd")}");
        }

        public override string Exportar()
        {
            return base.Exportar() + $"|{FechaVencimiento}";
        }
    }
}