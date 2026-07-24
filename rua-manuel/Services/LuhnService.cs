namespace rua_manuel.Services
{
    public class LuhnService
    {
        public bool ValidarTarjeta(string numero)
        {
            int suma = 0;
            bool duplicar = false;

            for (int i = numero.Length - 1; i >= 0; i--)
            {
                if (!char.IsDigit(numero[i]))
                {
                    return false;
                }

                int digito = numero[i] - '0';

                if (duplicar)
                {
                    digito *= 2;

                    if (digito > 9)
                    {
                        digito -= 9;
                    }
                }

                suma += digito;
                duplicar = !duplicar;
            }

            return suma % 10 == 0;
        }
    }
}