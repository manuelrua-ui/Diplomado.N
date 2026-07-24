namespace rua_manuel.Utils
{
    public class Menu
    {
        public int MostrarMenu()
        {
            Console.WriteLine("==================================");
            Console.WriteLine("   VALIDADOR DE TARJETAS - LUHN");
            Console.WriteLine("==================================");
            Console.WriteLine("1. Validar una tarjeta");
            Console.WriteLine("2. Validar desde archivo");
            Console.WriteLine("3. Generar número válido");
            Console.WriteLine("4. Estadísticas");
            Console.WriteLine("5. Salir");
            Console.WriteLine("==================================");
            Console.Write("Seleccione una opción: ");

            int opcion;

            while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 5)
            {
                Console.Write("Opción inválida. Intente nuevamente: ");
            }

            return opcion;
        }
    }
}