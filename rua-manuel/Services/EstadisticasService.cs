using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace rua_manuel.Services
{
    public class EstadisticasService
    {
        public int TotalValidas {get;  private set;}
        public int TotalInvalidas {get; private set;}

        public int TotalVisa {get; private set;}
        public int TotalMAstercard {get; private set;}
        public int TotalAmericanExpress {get; private set;}
        public int TotalDiscover {get; private set;}

        public void RegistrarResultado(bool esValida, string marca)
        {
            if (esValida)
                TotalValidas++;
            else
                TotalInvalidas++;

            switch (marca)
            {
                case "Visa":
                    TotalVisa++;
                    break;

                case "MAstercard":
                    TotalMAstercard++;
                    break;

                case "AmericanExpress":
                    TotalAmericanExpress++;
                    break;

                case "Discover":
                    TotalDiscover++;
                    break;
            }
        }
            public void MostrarEstadisticas()
            {
                Console.WriteLine("----ESTADISTICAS----");
                Console.WriteLine($"Tarjetas validas: {TotalValidas}");
                Console.WriteLine($"tarjetas invalidas: {TotalInvalidas}");
                Console.WriteLine();
                Console.WriteLine($"Visa: {TotalVisa}");
                Console.WriteLine($"Mastercard: TotalMAstercard");
                Console.WriteLine($"American Express: {TotalAmericanExpress}");
                Console.WriteLine($"Discover: {TotalDiscover}");
        }
    }
}