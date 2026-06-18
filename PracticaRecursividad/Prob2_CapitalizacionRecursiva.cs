using System;

namespace PracticaRecursividad
{
    public class Prob2_CapitalizacionRecursiva
    {
        // Caso base: n = 0 (retornar el capital inicial)
        // Caso recursivo: n > 0 -> C(n) = C(n-1) * (1 + i)
        private static decimal CalcularMontoAcumulado(decimal capitalInicial, decimal factorCrecimiento, int anios)
        {
            if (anios == 0)
                return capitalInicial;

            return CalcularMontoAcumulado(capitalInicial, factorCrecimiento, anios - 1) * factorCrecimiento;
        }

        public static void Ejecutar()
        {
            Console.WriteLine("=== Capitalizacion Compuesta Recursiva ===\n");

            Console.Write("Ingrese el capital inicial ($): ");
            decimal capitalInicial = decimal.Parse(Console.ReadLine());

            Console.Write("Ingrese la tasa de interes anual (%): ");
            decimal tasaInteres = decimal.Parse(Console.ReadLine());

            Console.Write("Ingrese el tiempo de la inversion en años: ");
            int anios = int.Parse(Console.ReadLine());

            if (anios < 0)
            {
                Console.WriteLine("\nError: Los años no pueden ser negativos.");
                return;
            }

            // Convierte la tasa porcentual a su equivalente decimal (i = X / 100)
            decimal factorCrecimiento = 1 + (tasaInteres / 100);
            decimal montoFinal = CalcularMontoAcumulado(capitalInicial, factorCrecimiento, anios);

            Console.WriteLine("\n--- Resultados ---");
            Console.WriteLine($"Capital inicial          : ${capitalInicial:F2}");
            Console.WriteLine($"Tasa de interes anual    : {tasaInteres}%");
            Console.WriteLine($"Factor de crecimiento    : {factorCrecimiento:F4}");
            Console.WriteLine($"Años de inversion        : {anios}");
            Console.WriteLine($"Monto acumulado final    : ${montoFinal:F2}");

            // Detalle de crecimiento año por año
            Console.WriteLine("\n--- Detalle por años ---");
            for (int i = 0; i <= anios; i++)
            {
                decimal montoAnio = CalcularMontoAcumulado(capitalInicial, factorCrecimiento, i);
                Console.WriteLine($"Año {i}: ${montoAnio:F2}");
            }
        }
    }
}