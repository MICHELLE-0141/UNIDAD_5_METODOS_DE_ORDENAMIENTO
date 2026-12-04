/*5.1.3 ShellSort
Programa 6. Organización de números de matrícula
Ordenar números de matrícula (enteros) utilizando ShellSort.
Requerimientos:
Capturar al menos 15 matrículas numéricas.
Ordenarlas ascendentemente con ShellSort.
Mostrar las matrículas ordenadas.
Permitir repetir el proceso con otra secuencia de datos.
Propósito: Implementar ShellSort sobre datos que representan identificadores numéricos.
*/
using System;

namespace PROGRAMA6_ShellSortMatriculas
{
    class Program
    {
        static void Main(string[] args)
        {
            bool repetir;

            do
            {
                Console.Clear();
                Console.WriteLine("=== PROGRAMA 6: ORGANIZACIÓN DE MATRÍCULAS CON SHELLSORT ===");

                // Requerimiento: capturar al menos 15 matrículas numéricas
                int cantidad = LeerEntero("Ingrese la cantidad de matrículas a registrar (mínimo 15): ", 15, 500);
                int[] matriculas = new int[cantidad];

                CapturarMatriculas(matriculas);

                Console.WriteLine("\n--- MATRÍCULAS ORIGINALES (SIN ORDENAR) ---");
                MostrarMatriculas(matriculas);

                // Ejecutar ordenamiento ShellSort
                OrdenarShellSort(matriculas, out int comparaciones, out int movimientos);

                Console.WriteLine("\n--- MATRÍCULAS ORDENADAS ASCENDENTEMENTE ---");
                MostrarMatriculas(matriculas);

                Console.WriteLine("\n--- ESTADÍSTICAS DE EJECUCIÓN ---");
                Console.WriteLine($"- Total de matrículas procesadas: {cantidad}");
                Console.WriteLine($"- Comparaciones realizadas:       {comparaciones}");
                Console.WriteLine($"- Movimientos realizados:         {movimientos}");

                // Requerimiento: permitir repetir el proceso con otra secuencia de datos
                Console.Write("\n¿Desea repetir el proceso con otra secuencia de matrículas? (S/N): ");
                string respuesta = Console.ReadLine().Trim().ToUpper();
                repetir = (respuesta == "S" || respuesta == "SI" || respuesta == "SÍ");

            } while (repetir);

            Console.WriteLine("\nPrograma finalizado. Presione cualquier tecla para salir...");
            Console.ReadKey();
        }

        // Método modular para capturar y validar matrículas enteras positivas
        static void CapturarMatriculas(int[] arreglo)
        {
            Console.WriteLine("\nIngrese los números de matrícula (solo dígitos enteros positivos):");
            for (int i = 0; i < arreglo.Length; i++)
            {
                arreglo[i] = LeerEntero($"Matrícula #{i + 1,2}: ", 1, int.MaxValue);
            }
        }

        // Implementación manual del algoritmo ShellSort con secuencia de intervalos (gap = n/2)
        static void OrdenarShellSort(int[] arreglo, out int comparaciones, out int movimientos)
        {
            comparaciones = 0;
            movimientos = 0;
            int n = arreglo.Length;

            // Se inicia con un salto (gap) igual a la mitad del arreglo y se reduce a la mitad en cada pasada
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                // Ordenamiento por inserción con saltos de tamaño 'gap'
                for (int i = gap; i < n; i++)
                {
                    int temp = arreglo[i];
                    int j = i;

                    while (j >= gap)
                    {
                        comparaciones++;
                        if (arreglo[j - gap] > temp)
                        {
                            arreglo[j] = arreglo[j - gap];
                            movimientos++;
                            j -= gap;
                        }
                        else
                        {
                            break;
                        }
                    }

                    arreglo[j] = temp;
                    if (j != i) movimientos++;
                }
            }
        }

        // Método para mostrar las matrículas formateadas en columnas limpias
        static void MostrarMatriculas(int[] arreglo)
        {
            for (int i = 0; i < arreglo.Length; i++)
            {
                Console.Write($"[{i + 1,2}]: {arreglo[i],-10} ");
                if ((i + 1) % 4 == 0 || i == arreglo.Length - 1)
                {
                    Console.WriteLine();
                }
            }
        }

        // Validación robusta de entrada entera
        static int LeerEntero(string mensaje, int min, int max)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out valor) && valor >= min && valor <= max)
                {
                    return valor;
                }
                Console.WriteLine($"Error: Ingrese un número entero válido entre {min} y {max}.");
            }
        }
    }
}
