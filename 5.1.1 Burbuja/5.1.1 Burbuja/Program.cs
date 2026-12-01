// ============================================================================
// Subtema: 5.1.1 Burbuja
// Programa 1: Ordenamiento y estadísticas de calificaciones
// Nota: En Visual Studio puedes nombrar el proyecto como "5.1.1 Burbuja".
// En C#, el 'namespace' no puede iniciar con números ni llevar espacios, por lo
// que se utiliza un nombre válido equivalente (Subtema_5_1_1_Burbuja).
// ============================================================================

using System;
using System.Globalization;

namespace Subtema_5_1_1_Burbuja
{
    internal class Program
    {
        private static readonly Random Rng = new Random();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            bool repetir;
            do
            {
                Console.Clear();
                Console.WriteLine("=== 5.1.1 BURBUJA - PROGRAMA 1: ORDENAMIENTO Y ESTADÍSTICAS DE CALIFICACIONES ===\n");

                int cantidad = LeerEnteroEnRango("¿Cuántos estudiantes desea procesar? (1 a 100): ", 1, 100);

                Console.WriteLine("\n¿Cómo desea obtener los datos?");
                Console.WriteLine("1. Capturar nombres y calificaciones manualmente");
                Console.WriteLine("2. Generar calificaciones aleatorias con nombres de ejemplo");
                int modoEntrada = LeerEnteroEnRango("Seleccione una opción (1 o 2): ", 1, 2);

                string[] nombresOriginales;
                double[] calificacionesOriginales;

                if (modoEntrada == 1)
                {
                    CapturarEstudiantes(cantidad, out nombresOriginales, out calificacionesOriginales);
                }
                else
                {
                    GenerarEstudiantes(cantidad, out nombresOriginales, out calificacionesOriginales);
                }

                Console.WriteLine("\n¿En qué orden desea ordenar?");
                Console.WriteLine("1. De menor a mayor (Ascendente)");
                Console.WriteLine("2. De mayor a menor (Descendente)");
                int opcionOrden = LeerEnteroEnRango("Seleccione una opción (1 o 2): ", 1, 2);
                bool ascendente = (opcionOrden == 1);

                // Se clonan los arreglos paralelos para conservar intacta la lista original
                string[] nombresOrdenados = (string[])nombresOriginales.Clone();
                double[] calificacionesOrdenadas = (double[])calificacionesOriginales.Clone();

                long comparaciones;
                long intercambios;

                OrdenarBurbuja(nombresOrdenados, calificacionesOrdenadas, ascendente, out comparaciones, out intercambios);

                Console.WriteLine("\n--- LISTA ORIGINAL ---");
                MostrarLista(nombresOriginales, calificacionesOriginales);

                string etiquetaOrden = ascendente ? "MENOR A MAYOR (ASCENDENTE)" : "MAYOR A MENOR (DESCENDENTE)";
                Console.WriteLine($"\n--- LISTA ORDENADA ({etiquetaOrden}) ---");
                MostrarLista(nombresOrdenados, calificacionesOrdenadas);

                Console.WriteLine("\n--- MÉTRICAS DEL ALGORITMO BURBUJA ---");
                Console.WriteLine($"Total de comparaciones : {comparaciones}");
                Console.WriteLine($"Total de intercambios  : {intercambios}");

                MostrarEstadisticas(calificacionesOrdenadas);

                repetir = LeerConfirmacion("\n¿Desea ejecutar otra prueba? (s/n): ");
            } while (repetir);

            Console.WriteLine("\nPrograma finalizado.");
        }

        // Captura de datos en arreglos paralelos
        private static void CapturarEstudiantes(int cantidad, out string[] nombres, out double[] calificaciones)
        {
            nombres = new string[cantidad];
            calificaciones = new double[cantidad];

            Console.WriteLine("\n--- CAPTURA DE ESTUDIANTES ---");
            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\nEstudiante #{i + 1}");
                nombres[i] = LeerNombreNoVacio("  Nombre: ");
                calificaciones[i] = LeerDoubleEnRango("  Calificación (0.0 a 100.0): ", 0.0, 100.0);
            }
        }

        // Generación automática de datos en arreglos paralelos
        private static void GenerarEstudiantes(int cantidad, out string[] nombres, out double[] calificaciones)
        {
            string[] nombresBase =
            {
                "Ana López", "Carlos Méndez", "Sofía Ramírez", "Diego Torres",
                "Valeria Cruz", "Luis Herrera", "Camila Vargas", "Mateo Flores",
                "Elena Morales", "Jorge Castillo", "Fernanda Reyes", "Daniel Ortiz"
            };

            nombres = new string[cantidad];
            calificaciones = new double[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                nombres[i] = i < nombresBase.Length ? nombresBase[i] : $"Alumno_{i + 1}";
                calificaciones[i] = Math.Round(50.0 + Rng.NextDouble() * 50.0, 1);
            }
        }

        // Algoritmo Burbuja sobre calificaciones manteniendo sincronizado el arreglo de nombres
        private static void OrdenarBurbuja(
            string[] nombres,
            double[] calificaciones,
            bool ascendente,
            out long comparaciones,
            out long intercambios)
        {
            comparaciones = 0;
            intercambios = 0;
            int n = calificaciones.Length;

            // Pasadas externas: cada pasada coloca el siguiente valor extremo al final
            for (int i = 0; i < n - 1; i++)
            {
                bool huboIntercambio = false;

                // Comparaciones adyacentes dentro de la sección aún no ordenada
                for (int j = 0; j < n - 1 - i; j++)
                {
                    comparaciones++;

                    bool debeIntercambiar = ascendente
                        ? calificaciones[j] > calificaciones[j + 1]
                        : calificaciones[j] < calificaciones[j + 1];

                    if (debeIntercambiar)
                    {
                        // Intercambio de calificación
                        double tempCalif = calificaciones[j];
                        calificaciones[j] = calificaciones[j + 1];
                        calificaciones[j + 1] = tempCalif;

                        // Intercambio simultáneo del nombre correspondiente
                        string tempNombre = nombres[j];
                        nombres[j] = nombres[j + 1];
                        nombres[j + 1] = tempNombre;

                        intercambios++;
                        huboIntercambio = true;
                    }
                }

                // Si no hubo intercambios en una pasada completa, el arreglo ya quedó ordenado
                if (!huboIntercambio)
                {
                    break;
                }
            }
        }

        // Muestra cada estudiante con su calificación
        private static void MostrarLista(string[] nombres, double[] calificaciones)
        {
            for (int i = 0; i < calificaciones.Length; i++)
            {
                Console.WriteLine($"  {i + 1,2}. {nombres[i],-22} | Calificación: {calificaciones[i],5:F1}");
            }
        }

        // Calcula y muestra promedio, calificación mínima y máxima
        private static void MostrarEstadisticas(double[] calificaciones)
        {
            if (calificaciones.Length == 0) return;

            double suma = 0;
            double min = calificaciones[0];
            double max = calificaciones[0];

            for (int i = 0; i < calificaciones.Length; i++)
            {
                double actual = calificaciones[i];
                suma += actual;
                if (actual < min) min = actual;
                if (actual > max) max = actual;
            }

            double promedio = suma / calificaciones.Length;

            Console.WriteLine("\n--- ESTADÍSTICAS DEL GRUPO ---");
            Console.WriteLine($"  Promedio general     : {promedio:F2}");
            Console.WriteLine($"  Calificación mínima  : {min:F1}");
            Console.WriteLine($"  Calificación máxima  : {max:F1}");
        }

        // Validaciones de entrada
        private static int LeerEnteroEnRango(string mensaje, int min, int max)
        {
            while (true)
            {
                Console.Write(mensaje);
                string? entrada = Console.ReadLine();

                if (int.TryParse(entrada, out int valor) && valor >= min && valor <= max)
                {
                    return valor;
                }

                Console.WriteLine($"  [Error] Ingrese un número entero válido entre {min} y {max}.");
            }
        }

        private static double LeerDoubleEnRango(string mensaje, double min, double max)
        {
            while (true)
            {
                Console.Write(mensaje);
                string? entrada = Console.ReadLine()?.Trim().Replace(',', '.');

                if (double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out double valor)
                    && !double.IsNaN(valor) && !double.IsInfinity(valor)
                    && valor >= min && valor <= max)
                {
                    return Math.Round(valor, 1);
                }

                Console.WriteLine($"  [Error] Ingrese una calificación numérica válida entre {min:F1} y {max:F1}.");
            }
        }

        private static string LeerNombreNoVacio(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string? nombre = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(nombre))
                {
                    return nombre;
                }

                Console.WriteLine("  [Error] El nombre no puede estar vacío.");
            }
        }

        private static bool LeerConfirmacion(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string? resp = Console.ReadLine()?.Trim().ToLowerInvariant();

                if (resp == "s" || resp == "si" || resp == "sí") return true;
                if (resp == "n" || resp == "no") return false;

                Console.WriteLine("  [Error] Responda con 's' para sí o 'n' para no.");
            }
        }
    }
}
