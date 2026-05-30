using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenT2
{
    public class CalculoDeCompras
    {

        // Calcular el subtotal de la compra del producto 
        public static double CalcularSubtotal(int cantidad, double precio)

        {
            return cantidad * precio;

        }

        //*******************************************************
        // Calcular el porcentaje del descuento
        public static double CalcularPorcentajeDescuento(double subtotalSoles)

        {
            if (subtotalSoles >= 500)

            {
                return 0.10;

            }
            else if(subtotalSoles >= 200)
            {
                return 0.05;

            }
            else
            {
                return 0;
            }

        }


        //******************************
        //Calcular el importe final de soles en dólares.
        public static double ConvertirSolesADolares(double solesTotal)
        {
            const double TIPO_CAMBIO = 3.50;
            return solesTotal / TIPO_CAMBIO;
        }

        // Método para evaluar y actualizar el producto más vendido y el más caro
        public static void ActualizarEstadisticas(string nombre, int cantidad, double precio,
                                                  ref string prodMasVendido, ref int maxCant,
                                                  ref string prodMasCaro, ref double maxPrecio)
        {
            if (cantidad > maxCant)
            {
                maxCant = cantidad;
                prodMasVendido = nombre;
            }

            if (precio > maxPrecio)
            {
                maxPrecio = precio;
                prodMasCaro = nombre;
            }
        }

        // Método para imprimir el reporte final
        public static void MostrarResumen(double totalAntes, double totalConDesc, double dolares, string masVendido, string masCaro)
        {
            Console.WriteLine("====== RESUMEN DE COMPRA =====");
            Console.WriteLine($"Total antes del descuento: S/ {totalAntes:F2}");
            Console.WriteLine($"Total con descuento: S/ {totalConDesc:F2}");
            Console.WriteLine($"Total en dólares: $ {dolares:F2}");
            Console.WriteLine($"Producto más vendido: {masVendido.ToUpper()}");
            Console.WriteLine($"Producto más caro: {masCaro.ToUpper()}");
            Console.WriteLine("\nGracias por su compra.");
        }




    }
}
