using System;

namespace Programa4_RankingDeportivo
{
    // Estructura para representar a cada participante del torneo
    struct Participante
    {
        public string Nombre;
        public int Puntuacion;
    }

    class Program
    {
        // Contadores de métricas solicitadas
        static int comparaciones = 0;
        static int intercambios = 0;

        static void Main(string[] args)
        {
            Console.Title = "Programa 4 - Ranking deportivo con Quicksort";
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("============================================================");
                Console.WriteLine("       5.1.2 QUICKSORT - PROGRAMA 4: RANKING DEPORTIVO");
                Console.WriteLine("============================================================\n");

                // Reiniciar contadores en cada ejecución
                comparaciones = 0;
                intercambios = 0;

                // 1. CAPTURA DE PARTICIPANTES
                Participante[] participantes = CapturarParticipantes();

                // 2. MOSTRAR DATOS ORIGINALES
                Console.WriteLine("\n--- REGISTRO ORIGINAL DE PARTICIPANTES ---");
                MostrarListaOriginal(participantes);

                // 3. ORDENAR DE MAYOR A MENOR CON QUICKSORT
                if (participantes.Length > 1)
                {
                    QuickSortDescendente(participantes, 0, participantes.Length - 1);
                }

                // 4. MOSTRAR RANKING FINAL Y ESTADÍSTICAS
                Console.WriteLine("\n--- RANKING FINAL DEL TORNEO (MAYOR A MENOR) ---");
                MostrarRanking(participantes);

                Console.WriteLine("\n--- MÉTRICAS DEL ALGORITMO ---");
                Console.WriteLine($"Total de comparaciones: {comparaciones}");
                Console.WriteLine($"Total de intercambios:  {intercambios}");

                Console.WriteLine("\n============================================================");
                Console.Write("¿Deseas registrar otro torneo? (S/N): ");
                string resp = (Console.ReadLine() ?? "").Trim().ToUpper();
                continuar = (resp == "S");
            }
        }

        /// <summary>
        /// Módulo de captura: Solicita la cantidad de participantes y valida
        /// nombre y puntuación de cada uno.
        /// </summary>
        static Participante[] CapturarParticipantes()
        {
            int cantidad = 0;

            while (true)
            {
                Console.Write("Ingrese el número de participantes (mínimo 1): ");
                if (int.TryParse(Console.ReadLine(), out cantidad) && cantidad >= 1)
                {
                    break;
                }
                Console.WriteLine("Error: Ingrese un número entero mayor o igual a 1.");
            }

            Participante[] lista = new Participante[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\nParticipante #{i + 1}:");

                string nombre = "";
                while (true)
                {
                    Console.Write("  Nombre: ");
                    nombre = (Console.ReadLine() ?? "").Trim();
                    if (!string.IsNullOrWhiteSpace(nombre))
                    {
                        break;
                    }
                    Console.WriteLine("  Error: El nombre no puede estar vacío.");
                }

                int puntos = 0;
                while (true)
                {
                    Console.Write("  Puntuación (entero): ");
                    if (int.TryParse(Console.ReadLine(), out puntos))
                    {
                        break;
                    }
                    Console.WriteLine("  Error: Ingrese una puntuación entera válida.");
                }

                lista[i] = new Participante
                {
                    Nombre = nombre,
                    Puntuacion = puntos
                };
            }

            return lista;
        }

        /// <summary>
        /// Ordena el arreglo de participantes de mayor a menor puntuación
        /// utilizando la estrategia recursiva de Quicksort.
        /// </summary>
        static void QuickSortDescendente(Participante[] arr, int inicio, int fin)
        {
            if (inicio < fin)
            {
                int indicePivote = ParticionarDescendente(arr, inicio, fin);

                // Ordenar sublista izquierda (puntuaciones mayores al pivote)
                QuickSortDescendente(arr, inicio, indicePivote - 1);

                // Ordenar sublista derecha (puntuaciones menores al pivote)
                QuickSortDescendente(arr, indicePivote + 1, fin);
            }
        }

        /// <summary>
        /// Particiona los registros tomando el último elemento como pivote.
        /// Coloca puntuaciones mayores o iguales a la izquierda y menores a la derecha.
        /// </summary>
        static int ParticionarDescendente(Participante[] arr, int inicio, int fin)
        {
            int pivote = arr[fin].Puntuacion;
            int i = inicio - 1;

            for (int j = inicio; j < fin; j++)
            {
                // Se contabiliza cada comparación de puntuación contra el pivote
                comparaciones++;

                if (arr[j].Puntuacion >= pivote)
                {
                    i++;
                    if (i != j)
                    {
                        Intercambiar(arr, i, j);
                    }
                }
            }

            if (i + 1 != fin)
            {
                Intercambiar(arr, i + 1, fin);
            }

            return i + 1;
        }

        /// <summary>
        /// Intercambia dos registros completos para mantener unidos nombre y puntuación.
        /// </summary>
        static void Intercambiar(Participante[] arr, int a, int b)
        {
            Participante temp = arr[a];
            arr[a] = arr[b];
            arr[b] = temp;
            intercambios++;
        }

        /// <summary>
        /// Módulo de presentación: Muestra los participantes en el orden de captura.
        /// </summary>
        static void MostrarListaOriginal(Participante[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {arr[i].Nombre} -> {arr[i].Puntuacion} pts");
            }
        }

        /// <summary>
        /// Módulo de presentación: Muestra el ranking ordenado y asigna la posición.
        /// </summary>
        static void MostrarRanking(Participante[] arr)
        {
            Console.WriteLine("  Posición | Participante                  | Puntuación");
            Console.WriteLine("  ---------+-------------------------------+-----------");

            for (int i = 0; i < arr.Length; i++)
            {
                int posicion = i + 1;
                Console.WriteLine($"  #{posicion,-7} | {arr[i].Nombre,-29} | {arr[i].Puntuacion,6} pts");
            }
        }
    }
}
