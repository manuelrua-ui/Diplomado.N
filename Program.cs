using rua_manuel.Models;
using rua_manuel.Services;
using rua_manuel.Utils;

namespace rua_manuel
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Directory.GetCurrentDirectory());

            Menu menu = new Menu();
            Validaciones validaciones = new Validaciones();
            LuhnService luhn = new LuhnService();
            MarcaService marca = new MarcaService();
            ArchivoService archivo = new ArchivoService();
            archivo.ValidarDesdeArchivo("Data/tarjetas.txt");
            GeneradorService generador = new GeneradorService();
            EstadisticasService estadisticas = new EstadisticasService();

            int opcion;

            do
            {
                Console.Clear();

                opcion = menu.MostrarMenu();

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el número de la tarjeta: ");
                        string numero = Console.ReadLine()!;

                        if (!validaciones.EsNumeroValido(numero))
                        {
                            Console.WriteLine("Número inválido.");
                            break;
                        }

                        bool esValida = luhn.ValidarTarjeta(numero);
                        string tipo = marca.IdentificarMarca(numero);

                        estadisticas.RegistrarResultado(esValida, tipo);

                        Console.WriteLine();
                        Console.WriteLine($"Número: {numero}");
                        Console.WriteLine($"Marca: {tipo}");
                        Console.WriteLine($"Estado: {(esValida ? " VÁLIDA" : " INVÁLIDA")}");
                        break;

                    case 2:
                        Console.Write("Ingrese la ruta del archivo: ");
                        string ruta = Console.ReadLine()!;

                        archivo.ValidarDesdeArchivo("rua-manuel/Data/tarjetas.txt");
                        break;

                    case 3:
                        string nuevaTarjeta = generador.GenerarNumeroValido();

                        Console.WriteLine();
                        Console.WriteLine($"Número generado: {nuevaTarjeta}");
                        Console.WriteLine($"Marca: {marca.IdentificarMarca(nuevaTarjeta)}");
                        break;

                    case 4:
                        estadisticas.MostrarEstadisticas();
                        break;

                    case 5:
                        Console.WriteLine("Hasta luego.");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

                if (opcion != 5)
                {
                    Console.WriteLine();
                    Console.WriteLine("Presione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 5);
        }
    }
}