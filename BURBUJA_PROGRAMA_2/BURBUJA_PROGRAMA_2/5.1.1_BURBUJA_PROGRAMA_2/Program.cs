// ============================================================================
// Subtema: 5.1.1 Burbuja
// Programa 2: Ordenamiento de inventario por precio
// Estructura de datos: Lista / Arreglo dinámico de registros (clase Producto)
// Nota: En Visual Studio puedes nombrar el proyecto como "BURBUJA_PROGRAMA_2"
// o "5.1.1 Burbuja". El 'namespace' se establece como BURBUJA_PROGRAMA_2
// siguiendo una convención válida de identificadores en C#.
// ============================================================================

using System;
using System.Collections.Generic;
using System.Globalization;

namespace BURBUJA_PROGRAMA_2
{
    /// <summary>
    /// Representa un registro de inventario que asocia el nombre de un producto
    /// con su precio. Al encapsular ambos campos en una clase, intercambiar dos
    /// elementos durante el ordenamiento garantiza que los datos asociados se
    /// muevan juntos sin perder su correspondencia.
    /// </summary>
    internal sealed class Producto
    {
        public string Nombre { get; set; }
        public double Precio { get; set; }

        public Producto(string nombre, double precio)
        {
            Nombre = nombre;
            Precio = precio;
        }

        public override string ToString()
        {
            return $"{Nombre,-30} | ${Precio,11:N2}";
        }
    }

    internal static class Program
    {
        // Requerimiento mínimo del enunciado: al menos 10 productos
        private const int MinimoProductos = 10;

        private static void Main(string[] args)
        {
            // Permite mostrar correctamente símbolos monetarios y caracteres en español
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            ImprimirEncabezado();

            // Estructura de datos principal: lista de registros Producto
            List<Producto> inventario = new List<Producto>();

            Console.WriteLine("Seleccione el modo de carga del inventario:");
            Console.WriteLine("  1. Capturar productos manualmente (mínimo 10)");
            Console.WriteLine("  2. Cargar 10 productos base (con opción de añadir más)");
            Console.Write("Opción (1 o 2): ");

            string opcion = (Console.ReadLine() ?? string.Empty).Trim();
            Console.WriteLine();

            if (opcion == "2")
            {
                CargarInventarioBase(inventario);
                Console.Write("¿Desea agregar productos adicionales al inventario? (s/n): ");
                if (EsRespuestaAfirmativa(Console.ReadLine()))
                {
                    Console.WriteLine();
                    CapturarProductos(inventario, cantidadMinimaTotal: 0);
                }
            }
            else
            {
                CapturarProductos(inventario, cantidadMinimaTotal: MinimoProductos);
            }

            if (inventario.Count < MinimoProductos)
            {
                Console.WriteLine($"\nNo se alcanzó el mínimo requerido de {MinimoProductos} productos. Programa finalizado.");
                return;
            }

            MostrarTablaProductos(inventario, "INVENTARIO ORIGINAL (SIN ORDENAR)");

            // Ordenamiento ascendente por precio mediante algoritmo Burbuja
            // y registro de métricas de desempeño (comparaciones e intercambios)
            EstadisticasBurbuja stats = OrdenarBurbujaAscendente(inventario);

            MostrarTablaProductos(inventario, "INVENTARIO ORDENADO POR PRECIO (ASCENDENTE)");
            MostrarMetricasOrdenamiento(stats);

            // Búsqueda del producto más barato y más caro sobre el inventario ya ordenado
            MostrarExtremosDePrecio(inventario);

            Console.WriteLine("\nPresione cualquier tecla para finalizar...");
            Console.ReadKey(intercept: true);
        }

        /// <summary>
        /// Muestra la identificación académica del programa y la estructura utilizada.
        /// </summary>
        private static void ImprimirEncabezado()
        {
            Console.WriteLine("========================================================================");
            Console.WriteLine(" Subtema: 5.1.1 Burbuja");
            Console.WriteLine(" Programa 2: Ordenamiento de inventario por precio");
            Console.WriteLine(" Estructura de datos: Lista / Arreglo dinámico de registros (Producto)");
            Console.WriteLine("========================================================================\n");
        }

        /// <summary>
        /// Carga 10 productos de prueba incluyendo un precio repetido (empate)
        /// para verificar que el ordenamiento y la detección de extremos funcionen bien.
        /// </summary>
        private static void CargarInventarioBase(List<Producto> inventario)
        {
            inventario.Add(new Producto("Teclado mecánico RGB", 1290.00));
            inventario.Add(new Producto("Mouse inalámbrico ergonómico", 495.50));
            inventario.Add(new Producto("Monitor IPS 24 pulgadas", 3599.00));
            inventario.Add(new Producto("Cable HDMI 2.1 certificado", 175.00));
            inventario.Add(new Producto("Unidad SSD NVMe 1TB", 1650.00));
            inventario.Add(new Producto("Audífonos circumaurales", 920.00));
            inventario.Add(new Producto("Tapete extendido XL", 240.00));
            inventario.Add(new Producto("Cámara web Full HD 1080p", 780.00));
            inventario.Add(new Producto("Adaptador Hub USB-C 7 en 1", 640.00));
            inventario.Add(new Producto("Memoria USB 128GB 3.2", 175.00));
        }

        /// <summary>
        /// Captura registros (nombre y precio) validando que el nombre no esté vacío
        /// y que el precio sea un número no negativo.
        /// </summary>
        private static void CapturarProductos(List<Producto> inventario, int cantidadMinimaTotal)
        {
            bool continuar = true;

            while (continuar)
            {
                int numeroRegistro = inventario.Count + 1;
                Console.WriteLine($"--- Registro de producto #{numeroRegistro} ---");

                string nombre = LeerNombreValido("Nombre del producto: ");
                double precio = LeerPrecioValido("Precio unitario ($): ");

                inventario.Add(new Producto(nombre, precio));

                if (inventario.Count < cantidadMinimaTotal)
                {
                    Console.WriteLine($"Registrados: {inventario.Count}/{cantidadMinimaTotal} mínimos.\n");
                }
                else
                {
                    Console.Write("¿Desea registrar otro producto? (s/n): ");
                    continuar = EsRespuestaAfirmativa(Console.ReadLine());
                    Console.WriteLine();
                }
            }
        }

        private static string LeerNombreValido(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string entrada = (Console.ReadLine() ?? string.Empty).Trim();
                if (!string.IsNullOrWhiteSpace(entrada))
                {
                    return entrada;
                }
                Console.WriteLine("Error: El nombre del producto no puede quedar vacío.");
            }
        }

        private static double LeerPrecioValido(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                // Acepta tanto punto como coma decimal según lo que escriba el usuario
                string entrada = (Console.ReadLine() ?? string.Empty).Trim().Replace(',', '.');

                if (double.TryParse(entrada, NumberStyles.Float, CultureInfo.InvariantCulture, out double precio)
                    && !double.IsNaN(precio)
                    && !double.IsInfinity(precio)
                    && precio >= 0.0)
                {
                    return precio;
                }

                Console.WriteLine("Error: Ingrese un precio numérico válido mayor o igual a 0.");
            }
        }

        private static bool EsRespuestaAfirmativa(string? respuesta)
        {
            string normalizada = (respuesta ?? string.Empty).Trim().ToLowerInvariant();
            return normalizada == "s" || normalizada == "si" || normalizada == "sí";
        }

        private sealed class EstadisticasBurbuja
        {
            public int Pasadas { get; set; }
            public long Comparaciones { get; set; }
            public long Intercambios { get; set; }
        }

        /// <summary>
        /// Ordena la lista de productos de menor a mayor precio usando el algoritmo
        /// de ordenamiento Burbuja (Bubble Sort).
        ///
        /// En cada pasada se comparan elementos adyacentes (j y j + 1) por su Precio.
        /// Si el elemento actual tiene mayor precio que el siguiente, se intercambian
        /// las referencias completas a los objetos Producto, manteniendo intacta la
        /// correspondencia entre nombre y precio.
        ///
        /// Complejidad temporal: O(n^2) en peor/caso promedio; O(n) en mejor caso
        /// gracias a la bandera de corte temprano cuando no hay intercambios.
        /// Complejidad espacial: O(1) auxiliar (ordenamiento in-place).
        /// </summary>
        private static EstadisticasBurbuja OrdenarBurbujaAscendente(List<Producto> lista)
        {
            EstadisticasBurbuja stats = new EstadisticasBurbuja();
            int n = lista.Count;

            for (int i = 0; i < n - 1; i++)
            {
                stats.Pasadas++;
                bool huboIntercambio = false;

                // Los últimos 'i' elementos ya quedaron en su posición final tras pasadas previas
                for (int j = 0; j < n - 1 - i; j++)
                {
                    stats.Comparaciones++;

                    if (lista[j].Precio > lista[j + 1].Precio)
                    {
                        // Intercambio completo del objeto Producto (nombre + precio)
                        Producto auxiliar = lista[j];
                        lista[j] = lista[j + 1];
                        lista[j + 1] = auxiliar;

                        stats.Intercambios++;
                        huboIntercambio = true;
                    }
                }

                // Si una pasada completa no realizó intercambios, el arreglo ya está ordenado
                if (!huboIntercambio)
                {
                    break;
                }
            }

            return stats;
        }

        private static void MostrarTablaProductos(List<Producto> lista, string titulo)
        {
            Console.WriteLine("------------------------------------------------------------------------");
            Console.WriteLine($" {titulo}");
            Console.WriteLine("------------------------------------------------------------------------");
            Console.WriteLine($" {"#",-4} | {"Producto",-30} | {"Precio",11}");
            Console.WriteLine("------------------------------------------------------------------------");

            for (int i = 0; i < lista.Count; i++)
            {
                Console.WriteLine($" {i + 1,-4} | {lista[i]}");
            }

            Console.WriteLine("------------------------------------------------------------------------\n");
        }

        private static void MostrarMetricasOrdenamiento(EstadisticasBurbuja stats)
        {
            Console.WriteLine("=== MÉTRICAS DEL ALGORITMO BURBUJA ===");
            Console.WriteLine($"  Pasadas ejecutadas : {stats.Pasadas}");
            Console.WriteLine($"  Comparaciones      : {stats.Comparaciones}");
            Console.WriteLine($"  Intercambios       : {stats.Intercambios}\n");
        }

        /// <summary>
        /// Dado que la colección ya está ordenada ascendentemente por precio:
        /// - El precio mínimo se encuentra en el índice 0.
        /// - El precio máximo se encuentra en el último índice (Count - 1).
        /// Se recolectan todos los productos que empaten en el precio mínimo o máximo.
        /// </summary>
        private static void MostrarExtremosDePrecio(List<Producto> ordenados)
        {
            const double tolerancia = 1e-9;
            double precioMinimo = ordenados[0].Precio;
            double precioMaximo = ordenados[ordenados.Count - 1].Precio;

            List<Producto> masBaratos = new List<Producto>();
            List<Producto> masCaros = new List<Producto>();

            foreach (Producto item in ordenados)
            {
                if (Math.Abs(item.Precio - precioMinimo) <= tolerancia)
                {
                    masBaratos.Add(item);
                }

                if (Math.Abs(item.Precio - precioMaximo) <= tolerancia)
                {
                    masCaros.Add(item);
                }
            }

            Console.WriteLine("=== EXTREMOS DE PRECIO (POST-ORDENAMIENTO) ===");
            Console.WriteLine($"Producto(s) más barato(s) (${precioMinimo:N2}):");
            foreach (Producto barato in masBaratos)
            {
                Console.WriteLine($"  - {barato.Nombre} (${barato.Precio:N2})");
            }

            Console.WriteLine($"\nProducto(s) más caro(s) (${precioMaximo:N2}):");
            foreach (Producto caro in masCaros)
            {
                Console.WriteLine($"  - {caro.Nombre} (${caro.Precio:N2})");
            }
        }
    }
}