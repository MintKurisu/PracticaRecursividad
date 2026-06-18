using System;

namespace PracticaRecursividad
{
    public class Prob1_CalculoDepreciacion
    {
        // Caso base: t = 0 (retornar el valor original)
        // Caso recursivo: t > 0 -> V(t) = V(t-1) * r
        private static decimal CalcularValorResidual(decimal valorInicial, decimal factorRetencion, int anios)
        {
            if (anios == 0)
                return valorInicial;

            // Al llegar a t=0, se retorna el valor original, y luego se va multiplicando por r en cada paso hacia adelante
            return CalcularValorResidual(valorInicial, factorRetencion, anios - 1) * factorRetencion;
        }

        public static void Ejecutar()
        {
            Console.WriteLine("=== Depreciacion por Saldo Decreciente ===\n");

            Console.Write("Ingrese el valor de compra del activo ($): ");
            decimal valorCompra = decimal.Parse(Console.ReadLine());

            Console.Write("Ingrese la tasa de depreciacion anual (%): ");
            decimal tasaDepreciacion = decimal.Parse(Console.ReadLine());

            Console.Write("Ingrese los años de vida útil transcurridos: ");
            int anios = int.Parse(Console.ReadLine());

            // No negativos
            if (anios < 0)
            {
                Console.WriteLine("\nError: Los años no pueden ser negativos.");
                return;
            }

            decimal factorRetencion = 1 - (tasaDepreciacion / 100);
            decimal valorResidual = CalcularValorResidual(valorCompra, factorRetencion, anios);

            Console.WriteLine("\n--- Resultados ---");
            Console.WriteLine($"Valor inicial del activo : ${valorCompra:F2}");
            Console.WriteLine($"Tasa de depreciacion     : {tasaDepreciacion}%");
            Console.WriteLine($"Factor de retencion (r)  : {factorRetencion:F4}");
            Console.WriteLine($"Años transcurridos      : {anios}");
            Console.WriteLine($"Valor residual           : ${valorResidual:F2}");

            // Muestra el detalle año por año
            Console.WriteLine("\n--- Detalle por año ---");
            for (int i = 0; i <= anios; i++)
            {
                decimal valorAnio = CalcularValorResidual(valorCompra, factorRetencion, i);
                Console.WriteLine($"Año {i}: ${valorAnio:F2}");
            }
        }
    }
}