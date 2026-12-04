/*5.1.4 Radix
Programa 8. Ordenamiento de registros de ventas por folio
Ordenar folios numéricos de ventas mediante Radix Sort.
Requerimientos:
 Generar folios numéricos de ventas y asociar una cantidad o descripción.
 Ordenar por folio mediante Radix Sort.
 Conservar la asociación entre folio y registro.
 Mostrar el orden resultante.
Propósito didáctico: Aplicar Radix a registros con una clave numérica, considerando sus limitaciones para
claves negativas o no numéricas.*/
using System;

class Venta
{
    // Datos que pertenecen a cada registro de venta
    public int Folio;
    public string Descripcion;
    public double Cantidad;
}

class Program
{
    // Método para encontrar el folio mayor
    static int ObtenerMayor(Venta[] ventas)
    {
        int mayor = ventas[0].Folio;

        for (int i = 1; i < ventas.Length; i++)
        {
            if (ventas[i].Folio > mayor)
            {
                mayor = ventas[i].Folio;
            }
        }

        return mayor;
    }

    // Ordenamiento auxiliar por cada dígito
    static void CountingSort(Venta[] ventas, int exponente)
    {
        int n = ventas.Length;

        Venta[] auxiliar = new Venta[n];
        int[] contador = new int[10];

        // Contar las apariciones de cada dígito
        for (int i = 0; i < n; i++)
        {
            int digito = (ventas[i].Folio / exponente) % 10;
            contador[digito]++;
        }

        // Calcular las posiciones acumuladas
        for (int i = 1; i < 10; i++)
        {
            contador[i] += contador[i - 1];
        }

        // Distribuir los registros conservando sus datos
        for (int i = n - 1; i >= 0; i--)
        {
            int digito = (ventas[i].Folio / exponente) % 10;

            auxiliar[contador[digito] - 1] = ventas[i];

            contador[digito]--;
        }

        // Regresar los registros ordenados al arreglo original
        for (int i = 0; i < n; i++)
        {
            ventas[i] = auxiliar[i];
        }
    }

    // Método principal de Radix Sort
    static void RadixSort(Venta[] ventas)
    {
        int mayor = ObtenerMayor(ventas);

        // Procesar unidades, decenas, centenas, etc.
        for (int exponente = 1; mayor / exponente > 0; exponente *= 10)
        {
            CountingSort(ventas, exponente);
        }
    }

    static void Main()
    {
        string respuesta;

        do
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine("   REGISTROS DE VENTAS POR FOLIO");
            Console.WriteLine("             RADIX SORT");
            Console.WriteLine("======================================");

            int cantidad;

            // Solicitar la cantidad de ventas
            do
            {
                Console.Write("\n¿Cuantas ventas deseas registrar?: ");

                if (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
                {
                    Console.WriteLine("Ingresa una cantidad valida.");
                    cantidad = 0;
                }

            } while (cantidad <= 0);

            Venta[] ventas = new Venta[cantidad];

            // Capturar los registros de ventas
            for (int i = 0; i < cantidad; i++)
            {
                ventas[i] = new Venta();

                Console.WriteLine("\nVenta " + (i + 1));

                // Capturar folio no negativo
                do
                {
                    Console.Write("Folio numerico: ");

                    if (!int.TryParse(Console.ReadLine(), out ventas[i].Folio)
                        || ventas[i].Folio < 0)
                    {
                        Console.WriteLine("El folio debe ser un entero no negativo.");
                        ventas[i].Folio = -1;
                    }

                } while (ventas[i].Folio < 0);

                Console.Write("Descripcion: ");
                ventas[i].Descripcion = Console.ReadLine();

                // Capturar cantidad de la venta
                do
                {
                    Console.Write("Cantidad de venta: ");

                    if (!double.TryParse(Console.ReadLine(), out ventas[i].Cantidad)
                        || ventas[i].Cantidad < 0)
                    {
                        Console.WriteLine("Ingresa una cantidad valida.");
                        ventas[i].Cantidad = -1;
                    }

                } while (ventas[i].Cantidad < 0);
            }

            // Mostrar registros originales
            Console.WriteLine("\n========== VENTAS ORIGINALES ==========");

            MostrarVentas(ventas);

            // Ordenar los registros por folio
            RadixSort(ventas);

            // Mostrar registros ordenados
            Console.WriteLine("\n========== VENTAS ORDENADAS ==========");

            MostrarVentas(ventas);

            // Preguntar si desea repetir el proceso
            Console.WriteLine("\n¿Deseas registrar otras ventas? (S/N)");
            respuesta = Console.ReadLine().ToUpper();

        } while (respuesta == "S");

        Console.WriteLine("\nPrograma finalizado.");
        Console.ReadKey();
    }

    // Método para mostrar los registros
    static void MostrarVentas(Venta[] ventas)
    {
        Console.WriteLine("----------------------------------------------");
        Console.WriteLine("FOLIO\tDESCRIPCION\t\tCANTIDAD");
        Console.WriteLine("----------------------------------------------");

        foreach (Venta venta in ventas)
        {
            Console.WriteLine(
                venta.Folio + "\t" +
                venta.Descripcion + "\t\t" +
                venta.Cantidad.ToString("F2"));
        }
    }
}
