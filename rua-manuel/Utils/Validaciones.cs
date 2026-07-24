namespace rua_manuel.Utils
{
    public class Validaciones
    {
        public bool EsNumeroValido(string numero)
        {
            if (string.IsNullOrWhiteSpace(numero))
            {
                return false;
            }

            foreach (char caracter in numero)
            {
                if (!char.IsDigit(caracter))
                {
                    return false;
                }
            }

            return true;
        }
    }
}