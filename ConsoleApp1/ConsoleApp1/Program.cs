using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static double CalcularDescuento(double total)
        {
            double descuento = 0;

            if (total >= 150)
                descuento = 0.10;
            else if (total >= 100)
                descuento = 0.05;
            else
                descuento = 0.0;

            return descuento;
        }

        static void Main()
        {
            string nombreDelPlato, platoMasVendido = "", platoMasCaro = "";
            int cantidad, mayorCantidad = 0;
            double precio, totalSoles = 0, mayorPrecio = 0;
            string continuar = "S";
            double tipoCambio = 3.6; 

            while (continuar.ToUpper() == "S")
            {
                Console.WriteLine("Ingrese nombre del Plato: ");
                nombreDelPlato = Console.ReadLine();

                Console.WriteLine("Ingrese cantidad: ");
                cantidad = int.Parse(Console.ReadLine());

                Console.WriteLine("Ingrese precio unitario: ");
                precio = double.Parse(Console.ReadLine());

                totalSoles += cantidad * precio;

                if (cantidad > mayorCantidad)
                {
                    mayorCantidad = cantidad;
                    platoMasVendido = nombreDelPlato;
                }

                if (precio > mayorPrecio)
                {
                    mayorPrecio = precio;
                    platoMasCaro = nombreDelPlato;
                }

                Console.WriteLine("Ingresaras otro plato? (S/N): ");
                continuar = Console.ReadLine();
            }

            double descuento = CalcularDescuento(totalSoles);
            double montoDescuento = totalSoles * descuento;
            double totalConDescuento = totalSoles - montoDescuento;

            double totalDolares = totalSoles / tipoCambio;
            double montoDescuentoDolares = montoDescuento / tipoCambio;
            double totalConDescuentoDolares = totalConDescuento / tipoCambio;

            Console.WriteLine("\nBOLETA");
            Console.WriteLine($"Tipo de cambio: 1 USD = S/ {tipoCambio}");
            Console.WriteLine($"Total antes del descuento: S/" + totalSoles);
            Console.WriteLine($"Descuento aplicado:" + descuento * 100 + "%");
            Console.WriteLine($"Total después del descuento: S/" + totalConDescuento);
            Console.WriteLine($"Plato más vendido: {platoMasVendido}");
            Console.WriteLine($"Plato más caro: {platoMasCaro}");
            Console.WriteLine($"Pago final en dólares: $ {totalConDescuentoDolares:F2}");
        }
    }
}

