using System;
using System.Globalization;

namespace Programa5_ShellSort_Tiempos
{
    class Program
    {
        // Contadores de métricas solicitadas
        static int comparaciones = 0;
        static int movimientos = 0;

        static void Main(string[] args)
        {
            Console.Title = "Programa 5 - Ordenamiento de tiempos de ejecución con ShellSort";
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("=================================================================");
                Console.WriteLine("   5.1.3 SHELLSORT - PROGRAMA 5: TIEMPOS DE EJECUCIÓN (ms)");
                Console.WriteLine("=================================================================\n");

                comparaciones = 0;
                movimientos = 0;

                // 1. CAPTURA O GENERACIÓN DE MEDICIONES
                double[] tiempos = ObtenerTiemposEjecucion();

                // 2. MOSTRAR LISTA ORIGINAL
                Console.WriteLine("\n--- LISTA ORIGINAL DE TIEMPOS DE EJECUCIÓN ---");
                MostrarTiempos(tiempos);

                // 3. ORDENAR CON SHELLSORT (INTERVALOS DECRECIENTES)
                ShellSort(tiempos);

                // 4. MOSTRAR LISTA ORDENADA Y MÉTRICAS
                Console.WriteLine("\n--- LISTA ORDENADA (MENOR A MAYOR TIEMPO) ---");
                MostrarTiempos(tiempos);

                Console.WriteLine("\n--- MÉTRICAS DEL ALGORITMO ---");
                Console.WriteLine($"Total de comparaciones realizadas: {comparaciones}");
                Console.WriteLine($"Total de movimientos realizados:  {movimientos}");

                Console.WriteLine("\n=================================================================");
                Console.Write("¿Deseas realizar otra prueba? (S/N): ");
                string resp = (Console.ReadLine() ?? "").Trim().ToUpper();
                continuar = (resp == "S");
            }
        }

        /// <summary>
        /// Módulo de captura: Permite ingresar los tiempos manualmente o
        /// generarlos aleatoriamente en milisegundos (ms).
        /// </summary>
        static double[] ObtenerTiemposEjecucion()
        {
            int cantidad = 0;
            while (true)
            {
                Console.Write("¿Cuántas mediciones de tiempo deseas procesar? (mínimo 1): ");
                if (int.TryParse(Console.ReadLine(), out cantidad) && cantidad >= 1)
                {
                    break;
                }
                Console.WriteLine("Error: Ingrese un número entero mayor o igual a 1.");
            }

            int opcion = 0;
            Console.WriteLine("\nSeleccione el origen de los datos:");
            Console.WriteLine("  1. Capturar tiempos manualmente (en ms)");
            Console.WriteLine("  2. Generar tiempos aleatorios (entre 0.50 ms y 250.00 ms)");

            while (true)
            {
                Console.Write("\nOpción (1 o 2): ");
                if (int.TryParse(Console.ReadLine(), out opcion) && (opcion == 1 || opcion == 2))
                {
                    break;
                }
                Console.WriteLine("Error: Seleccione 1 o 2.");
            }

            double[] datos = new double[cantidad];

            if (opcion == 1)
            {
                Console.WriteLine($"\nIngrese los {cantidad} tiempos de ejecución (no negativos):");
                for (int i = 0; i < cantidad; i++)
                {
                    while (true)
                    {
                        Console.Write($"  Medición [{i + 1}/{cantidad}] (ms): ");
                        string entrada = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                        if (double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out double valor) && valor >= 0)
                        {
                            datos[i] = Math.Round(valor, 4);
                            break;
                        }
                        Console.WriteLine("  Error: Ingrese un número decimal válido mayor o igual a 0.");
                    }
                }
            }
            else
            {
                Random rnd = new Random();
                for (int i = 0; i < cantidad; i++)
                {
                    double aleatorio = 0.5 + rnd.NextDouble() * (250.0 - 0.5);
                    datos[i] = Math.Round(aleatorio, 2);
                }
                Console.WriteLine($"\nSe generaron {cantidad} tiempos aleatorios correctamente.");
            }

            return datos;
        }

        /// <summary>
        /// Implementa ShellSort con secuencia de intervalos (gap) decreciente (N/2, N/4, ..., 1).
        /// Registra comparaciones entre elementos y movimientos de valores en el arreglo.
        /// </summary>
        static void ShellSort(double[] arr)
        {
            int n = arr.Length;

            // El intervalo (gap) inicia en la mitad del arreglo y se reduce a la mitad en cada etapa
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    double temp = arr[i];
                    int j = i;

                    // Desplaza elementos separados por 'gap' que sean mayores que 'temp'
                    while (j >= gap)
                    {
                        comparaciones++;

                        if (arr[j - gap] > temp)
                        {
                            arr[j] = arr[j - gap];
                            movimientos++;
                            j -= gap;
                        }
                        else
                        {
                            break;
                        }
                    }

                    // Inserta el elemento temporal en su posición correspondiente dentro del subgrupo
                    if (j != i)
                    {
                        arr[j] = temp;
                        movimientos++;
                    }
                }
            }
        }

        /// <summary>
        /// Módulo de presentación: Imprime los tiempos de ejecución en consola.
        /// </summary>
        static void MostrarTiempos(double[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"  [{i + 1,2}] {arr[i],8:F2} ms");
            }
        }
    }
}
