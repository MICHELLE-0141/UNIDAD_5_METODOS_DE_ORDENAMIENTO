/*5.1.4 Radix
Programa 7. Ordenamiento de números de identificación
Ordenar números enteros no negativos mediante Radix Sort, procesando dígitos.
Requerimientos:
 Capturar o generar números no negativos.
 Implementar Radix Sort por dígitos usando una estructura auxiliar para distribución.
 Mostrar los números antes y después.
 Explicar en comentarios el procesamiento de unidades, decenas, centenas, etc.
Propósito didáctico: Comprender un ordenamiento por distribución que evita comparaciones directas entre
claves.*/
using System;

class Program
{
    // Método para encontrar el número mayor del arreglo
    static int ObtenerMayor(int[] numeros)
    {
        int mayor = numeros[0];

        for (int i = 1; i < numeros.Length; i++)
        {
            if (numeros[i] > mayor)
            {
                mayor = numeros[i];
            }
        }

        return mayor;
    }

    // Método auxiliar para ordenar según cada dígito
    static void CountingSort(int[] numeros, int exponente)
    {
        int n = numeros.Length;

        int[] resultado = new int[n];
        int[] contador = new int[10];

        // Inicializar los contadores en cero
        for (int i = 0; i < 10; i++)
        {
            contador[i] = 0;
        }

        // Contar cuántas veces aparece cada dígito
        for (int i = 0; i < n; i++)
        {
            int digito = (numeros[i] / exponente) % 10;
            contador[digito]++;
        }

        // Calcular las posiciones acumuladas
        for (int i = 1; i < 10; i++)
        {
            contador[i] += contador[i - 1];
        }

        // Distribuir los números en el arreglo auxiliar
        for (int i = n - 1; i >= 0; i--)
        {
            int digito = (numeros[i] / exponente) % 10;

            resultado[contador[digito] - 1] = numeros[i];

            contador[digito]--;
        }

        // Regresar los números ordenados al arreglo original
        for (int i = 0; i < n; i++)
        {
            numeros[i] = resultado[i];
        }
    }

    // Método principal del algoritmo Radix Sort
    static void RadixSort(int[] numeros)
    {
        int mayor = ObtenerMayor(numeros);

        // Procesar unidades, decenas, centenas, etc.
        for (int exponente = 1; mayor / exponente > 0; exponente *= 10)
        {
            CountingSort(numeros, exponente);
        }
    }

    static void Main()
    {
        string respuesta;

        do
        {
            Console.Clear();

            Console.WriteLine("==================================");
            Console.WriteLine(" ORDENAMIENTO DE IDENTIFICACIONES");
            Console.WriteLine("          RADIX SORT");
            Console.WriteLine("==================================");

            int cantidad;

            // Solicitar la cantidad de números
            do
            {
                Console.Write("\n¿Cuantos numeros deseas ingresar?: ");

                if (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
                {
                    Console.WriteLine("Ingresa una cantidad valida.");
                    cantidad = 0;
                }

            } while (cantidad <= 0);

            int[] numeros = new int[cantidad];

            // Capturar números no negativos
            for (int i = 0; i < cantidad; i++)
            {
                int numero;

                do
                {
                    Console.Write("Ingresa el numero " + (i + 1) + ": ");

                    if (!int.TryParse(Console.ReadLine(), out numero) || numero < 0)
                    {
                        Console.WriteLine("Solo se permiten numeros enteros no negativos.");
                        numero = -1;
                    }

                } while (numero < 0);

                numeros[i] = numero;
            }

            // Mostrar los números originales
            Console.WriteLine("\nNumeros antes del ordenamiento:");

            for (int i = 0; i < numeros.Length; i++)
            {
                Console.Write(numeros[i] + " ");
            }

            // Aplicar el algoritmo Radix Sort
            RadixSort(numeros);

            // Mostrar los números ordenados
            Console.WriteLine("\n\nNumeros despues del ordenamiento:");

            for (int i = 0; i < numeros.Length; i++)
            {
                Console.Write(numeros[i] + " ");
            }

            // Preguntar si desea repetir el proceso
            Console.WriteLine("\n\n¿Deseas ordenar otros numeros? (S/N)");
            respuesta = Console.ReadLine().ToUpper();

        } while (respuesta == "S");

        Console.WriteLine("\nPrograma finalizado.");
        Console.ReadKey();
    }
}
