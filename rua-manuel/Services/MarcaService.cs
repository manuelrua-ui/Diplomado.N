namespace rua_manuel.Services
{
    public class MarcaService
    {
        public string IdentificarMarca(string numero)
        {
            if (numero.StartsWith("4") &&
                (numero.Length == 13 || numero.Length == 16))
            {
                return "Visa";
            }

            if ((numero.StartsWith("51") ||
                 numero.StartsWith("52") ||
                 numero.StartsWith("53") ||
                 numero.StartsWith("54") ||
                 numero.StartsWith("55")) &&
                 numero.Length == 16)
            {
                return "Mastercard";
            }

            if ((numero.StartsWith("34") ||
                 numero.StartsWith("37")) &&
                 numero.Length == 15)
            {
                return "American Express";
            }

            if ((numero.StartsWith("6011") ||
                 numero.StartsWith("65") ||
                 numero.StartsWith("644") ||
                 numero.StartsWith("645") ||
                 numero.StartsWith("646") ||
                 numero.StartsWith("647") ||
                 numero.StartsWith("648") ||
                 numero.StartsWith("649")) &&
                 numero.Length >= 16 &&
                 numero.Length <= 19)
            {
                return "Discover";
            }

            return "Desconocida";
        }
    }
}