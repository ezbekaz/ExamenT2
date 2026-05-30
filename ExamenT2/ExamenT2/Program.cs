using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenT2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Instanciamos la clase donde se encuentran nuestras funciones
            CalculoDeCompras objCalculoDeCompras = new CalculoDeCompras();

            //Variables Globales
            double totalAcumuladoSoles = 0;
            string productoMasVendido = "";
            int maxCantidad = 0;
            string productoMasCaro = "";
            double maxPrecioUnitario = 0;

            string continuar;
            Console.WriteLine("\n===== REGISTRO DE VENTAS ======");

            //Se utilizara la estructura Do While, Para repetir el ingreso hasta que el usuario decida no continuar.
            do
            {

                // Criterio 1. Ingreso de datos solicitados por el sistema
                Console.Write("Ingrese el nombre del producto: ");
                string nombre = Convert.ToString(Console.ReadLine());

                string textoCantidad;

                //Validaciones para el ingreso de Numeros enteros
                do
                {
                    Console.Write("Ingrese la cantidad comprada: ");
                    textoCantidad = Console.ReadLine();

                    if (!int.TryParse(textoCantidad, out int cantidadValidada))
                    {
                        Console.WriteLine("Error: Debe ingresar un número entero.");
                    }
                    else if (cantidadValidada <= 0)
                    {
                        Console.WriteLine("Error: La cantidad debe ser mayor que cero.");
                    }

                } while (!int.TryParse(textoCantidad, out int cantidadTemp) || cantidadTemp <= 0);

                int cantidad = int.Parse(textoCantidad);

                //Validación para precio valido
                string textoPrecio;
                do
                {
                    Console.Write("Ingrese el precio unitario (S/): ");
                    textoPrecio = Console.ReadLine();

                    if (!double.TryParse(textoPrecio, out double precioValidado))
                    {
                        Console.WriteLine("Error: Debe ingresar un número válido.");
                    }
                    else if (precioValidado <= 0)
                    {
                        Console.WriteLine("Error: El precio debe ser mayor que cero.");
                    }

                } while (!double.TryParse(textoPrecio, out double precioTemp) || precioTemp <= 0);

                double precio = double.Parse(textoPrecio);


                // Criterio 2: Acumular el total acumulado en soles
                totalAcumuladoSoles += CalculoDeCompras.CalcularSubtotal(cantidad,precio);

                // Evaluar el producto más vendido y caro para la estadísticas
                CalculoDeCompras.ActualizarEstadisticas(nombre, cantidad, precio,
                                       ref productoMasVendido, ref maxCantidad,
                                       ref productoMasCaro, ref maxPrecioUnitario);


                //Validación para el ingreso de otro producto
                do
                {
                    Console.Write("¿Desea ingresar otro producto? (si/no): ");
                    continuar = Convert.ToString(Console.ReadLine()).ToLower();

                    if (continuar != "si" && continuar != "no")
                    {
                        Console.WriteLine("Error: Debe ingresar 'si' o 'no'.");
                    }

                } while (continuar != "si" && continuar != "no");

                Console.WriteLine();

            } while (continuar == "si");

            // Criterio 2 y 3: Calcular el descuentos y la conversión a dólares
            double porcentajeDescuento =CalculoDeCompras.CalcularPorcentajeDescuento(totalAcumuladoSoles);
            double totalConDescuentoSoles = totalAcumuladoSoles * (1 - porcentajeDescuento);
            double totalDolares = CalculoDeCompras.ConvertirSolesADolares(totalConDescuentoSoles);

            // 4. Mostrar el reporte final
            CalculoDeCompras.MostrarResumen(totalAcumuladoSoles, totalConDescuentoSoles, totalDolares, productoMasVendido, productoMasCaro);
        }



    }
}

