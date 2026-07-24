using System.IO;
using rua_manuel.Services;

namespace rua_manuel.Services
{
    public class ArchivoService
    {
        public void ValidarDesdeArchivo(string ruta)
        {
            if (!File.Exists(ruta))
            {
                Console.WriteLine("El archivo no existe-");
                return;
            }
            string[] tarjetas = File.ReadAllLines(ruta);

            LuhnService luhn = new LuhnService();
             MarcaService marca = new MarcaService();

             foreach (string numero in tarjetas)
            {
                bool esValida = luhn.ValidarTarjeta(numero);

                Console.WriteLine($"numero: {numero}");
                Console.WriteLine($"Marca: {marca.IdentificarMarca(numero)}");
                Console.WriteLine($"Estado: {(esValida ? " VALIDA " : " INVALIDA ")}");
                Console.WriteLine();
            }
        }
    }
}