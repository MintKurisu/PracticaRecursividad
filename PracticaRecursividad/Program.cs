using System;

namespace PracticaRecursividad
{
    class Program
    {
        static void Main(string[] args)
        {
            Prob1_CalculoDepreciacion.Ejecutar();
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();

            Prob2_CapitalizacionRecursiva.Ejecutar();
            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}