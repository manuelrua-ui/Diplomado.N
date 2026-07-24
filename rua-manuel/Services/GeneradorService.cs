using System.Text;

namespace rua_manuel.Services
{
    public class GeneradorService
    {
        public string GenerarNumeroValido()
        {
            Random random = new Random();
            StringBuilder numero = new StringBuilder();

            numero.Append("4");

            for (int i = 1; i < 15; i++)
            {
                numero.Append(random.Next(0, 10));{}
            }
            string tarjeta = numero.ToString();

            for (int ultimo = 0; ultimo <= 9; ultimo++)
            {
                string intento = tarjeta + ultimo;

                LuhnService luhn = new LuhnService();

                if (luhn.ValidarTarjeta(intento))
                {
                    return intento;
                }
            }
            return"";
        }
    }
}