using System;
class VentasSemanales
{
    static void Main()
    {
        double[] ventas = new double[7];
        double total = 0;
        int diaMax = 0;

        Console.WriteLine("Registro de ventas semanales (7 días)");

        for (int i = 0; i < 7; i++)
        {
            Console.Write($"Ingrese ventas del día {i + 1}: ");
            ventas[i] = double.Parse(Console.ReadLine());
            total += ventas[i];

            if (ventas[i] > ventas[diaMax])
                diaMax = i;
        }

        double promedio = total / 7;

        Console.WriteLine("\nResultados:");
        Console.WriteLine("Total vendido en la semana: " + total);
        Console.WriteLine("Promedio diario: " + promedio);
        Console.WriteLine("Día con venta máxima: Día " + (diaMax + 1));
    }
}
