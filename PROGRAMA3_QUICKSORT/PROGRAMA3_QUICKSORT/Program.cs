using System;

namespace PROGRAMA3_QUICKSORT
{
    class Program
    {
        // Variables globales para llevar el conteo solicitado en los requerimientos
        static int comparaciones = 0;
        static int llamadasRecursivas = 0;

        static void Main(string[] args)
        {
            Console.Title = "Programa 3 - Clasificación de números con Quicksort";
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("============================================================");
                Console.WriteLine("       5.1.2 QUICKSORT - PROGRAMA 3: CLASIFICACIÓN");
                Console.WriteLine("============================================================\n");

                // Reiniciar contadores para cada ejecución
                comparaciones = 0;
                llamadasRecursivas = 0;
                const int TAMANO = 20;

                // 1. CAPTURA / GENERACIÓN DE DATOS
                int[] numeros = ObtenerDatos(TAMANO);

                // 2. PRESENTACIÓN DE DATOS ORIGINALES
                Console.WriteLine("\n--- ARREGLO ORIGINAL (20 números) ---");
                MostrarArreglo(numeros);

                // 3. PROCESAMIENTO (ORDENAMIENTO QUICKSORT)
                QuickSort(numeros, 0, numeros.Length - 1);

                // 4. PRESENTACIÓN DE DATOS ORDENADOS Y ESTADÍSTICAS
                Console.WriteLine("\n--- ARREGLO ORDENADO (ASCENDENTE) ---");
                MostrarArreglo(numeros);

                Console.WriteLine("\n--- MÉTRICAS DEL ALGORITMO ---");
                Console.WriteLine($"Total de comparaciones realizadas: {comparaciones}");
                Console.WriteLine($"Total de llamadas recursivas:      {llamadasRecursivas}");

                Console.WriteLine("\n============================================================");
                Console.Write("¿Deseas realizar otro ordenamiento? (S/N): ");
                string respuesta = Console.ReadLine().Trim().ToUpper();
                continuar = (respuesta == "S");
            }
        }

        /// <summary>
        /// Módulo de captura: Permite al usuario elegir entre ingresar los 20 números
        /// manualmente (con validación) o generarlos de forma aleatoria.
        /// </summary>
        static int[] ObtenerDatos(int cantidad)
        {
            int[] arreglo = new int[cantidad];
            int opcion = 0;

            Console.WriteLine("Seleccione cómo desea obtener los 20 números enteros:");
            Console.WriteLine("  1. Capturar manualmente");
            Console.WriteLine("  2. Generar automáticamente (aleatorios del 1 al 100)");

            while (true)
            {
                Console.Write("\nOpción (1 o 2): ");
                if (int.TryParse(Console.ReadLine(), out opcion) && (opcion == 1 || opcion == 2))
                {
                    break;
                }
                Console.WriteLine("Entrada no válida. Por favor ingrese 1 o 2.");
            }

            if (opcion == 1)
            {
                Console.WriteLine($"\nIngrese los {cantidad} números enteros:");
                for (int i = 0; i < cantidad; i++)
                {
                    while (true)
                    {
                        Console.Write($"Número [{i + 1}/{cantidad}]: ");
                        if (int.TryParse(Console.ReadLine(), out arreglo[i]))
                        {
                            break;
                        }
                        Console.WriteLine("Error: Debe ingresar un número entero válido.");
                    }
                }
            }
            else
            {
                Random rnd = new Random();
                for (int i = 0; i < cantidad; i++)
                {
                    arreglo[i] = rnd.Next(1, 101); // Números entre 1 y 100
                }
                Console.WriteLine("\nSe han generado 20 números aleatorios correctamente.");
            }

            return arreglo;
        }

        /// <summary>
        /// Método principal recursivo de Quicksort (Estrategia Divide y Vencerás).
        /// </summary>
        static void QuickSort(int[] arr, int izquierda, int derecha)
        {
            // Cada vez que se invoca este método, incrementamos el contador de llamadas recursivas
            llamadasRecursivas++;

            if (izquierda < derecha)
            {
                // Se obtiene el índice donde queda ubicado definitivamente el pivote
                int indicePivote = Particionar(arr, izquierda, derecha);

                // Ordenar recursivamente la sublista izquierda (menores al pivote)
                QuickSort(arr, izquierda, indicePivote - 1);

                // Ordenar recursivamente la sublista derecha (mayores al pivote)
                QuickSort(arr, indicePivote + 1, derecha);
            }
        }

        /// <summary>
        /// Reorganiza los elementos tomando el último elemento como pivote.
        /// Coloca los menores o iguales a su izquierda y los mayores a su derecha.
        /// </summary>
        static int Particionar(int[] arr, int izquierda, int derecha)
        {
            int pivote = arr[derecha]; // Elegimos el último elemento como pivote
            int i = izquierda - 1;     // Índice del elemento más pequeño

            for (int j = izquierda; j < derecha; j++)
            {
                // Contabilizamos la comparación entre el elemento actual y el pivote
                comparaciones++;

                if (arr[j] <= pivote)
                {
                    i++;
                    Intercambiar(arr, i, j);
                }
            }

            // Colocar el pivote en su posición final correcta
            Intercambiar(arr, i + 1, derecha);
            return i + 1;
        }

        /// <summary>
        /// Método auxiliar para intercambiar dos posiciones en el arreglo.
        /// </summary>
        static void Intercambiar(int[] arr, int a, int b)
        {
            int temp = arr[a];
            arr[a] = arr[b];
            arr[b] = temp;
        }

        /// <summary>
        /// Módulo de presentación: Imprime el contenido del arreglo en consola.
        /// </summary>
        static void MostrarArreglo(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"[{arr[i],3}] ");
                // Salto de línea cada 10 elementos para que se vea ordenado en pantalla
                if ((i + 1) % 10 == 0)
                {
                    Console.WriteLine();
                }
            }
        }
    }
}