using System;
using System.IO; // para poder leer y escribir archivos .txt

namespace LaTiendita_Wirkin
{
    class Program
    {
        // estos tres arreglos guardan la info de cada producto por posicion
        // ejemplo: nombres[0]="Agua", precios[0]=25, stock[0]=10
        static string[] nombres = new string[100];
        static double[] precios = new double[100];
        static int[]    stock   = new int[100];
        static int      total   = 0; // cuantos productos tengo guardados

        // estos dos arreglos son para armar la factura
        // facturaIndices guarda en que posicion esta el producto en el inventario
        static int[] facturaIndices    = new int[100];
        static int[] facturaCantidades = new int[100];
        static int   totalFactura      = 0;

        // nombre del archivo donde guardamos el inventario
        static string archivo = "inventario.txt";

        static void Main(string[] args)
        {
            CargarInventario(); // si ya habia productos guardados, los carga

            int opcion = 0;
            while (opcion != 7)
            {
                MostrarMenu();
                // TryParse evita que el programa explote si escriben letras
                if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = 0;

                if      (opcion == 1) RegistrarProducto();
                else if (opcion == 2) ListarProductos();
                else if (opcion == 3) ActualizarStock();
                else if (opcion == 4) EliminarProducto();
                else if (opcion == 5) GenerarFactura();
                else if (opcion == 6) BuscarProducto();
                else if (opcion == 7) Console.WriteLine("Cerrando sistema...");
                else                  Console.WriteLine("Opcion no valida.");
            }

            GuardarInventario(); // al salir guarda todo en el archivo
        }

        // lee el archivo linea por linea y llena los arreglos
        static void CargarInventario()
        {
            if (!File.Exists(archivo)) return; // si no existe el archivo no hace nada

            string[] lineas = File.ReadAllLines(archivo);
            foreach (string linea in lineas)
            {
                // cada linea tiene el formato: nombre,precio,stock
                string[] partes = linea.Split(',');
                if (partes.Length != 3) continue;

                nombres[total] = partes[0];
                precios[total] = double.Parse(partes[1]);
                stock[total]   = int.Parse(partes[2]);
                total++;
            }
            Console.WriteLine($"Inventario cargado. {total} producto(s) encontrado(s).");
        }

        // guarda cada producto en el archivo con formato: nombre,precio,stock
        static void GuardarInventario()
        {
            string[] lineas = new string[total];
            for (int i = 0; i < total; i++)
                lineas[i] = $"{nombres[i]},{precios[i]},{stock[i]}";

            File.WriteAllLines(archivo, lineas);
            Console.WriteLine("Inventario guardado correctamente.");
        }

        static void MostrarMenu()
        {
            Console.WriteLine("\n===== La Tiendita de Wirkin =====");
            Console.WriteLine("1. Registrar Producto");
            Console.WriteLine("2. Listar Productos");
            Console.WriteLine("3. Actualizar Stock");
            Console.WriteLine("4. Eliminar Producto");
            Console.WriteLine("5. Generar Factura");
            Console.WriteLine("6. Buscar Producto");
            Console.WriteLine("7. Salir");
            Console.Write("Opcion: ");
        }

        // muestra todos los productos, si el stock es menor a 5 avisa
        static void ListarProductos()
        {
            if (total == 0) { Console.WriteLine("No hay productos registrados."); return; }

            Console.WriteLine("\n#   Nombre          Precio    Stock");
            Console.WriteLine("─────────────────────────────────────");
            for (int i = 0; i < total; i++)
            {
                string alerta = stock[i] < 5 ? " STOCK BAJO" : "";
                Console.WriteLine($"{i + 1,-4}{nombres[i],-16}{precios[i],-10:C}{stock[i]}{alerta}");
            }
        }

        static void RegistrarProducto()
        {
            Console.Write("\nNombre del producto: ");
            string nombre = Console.ReadLine().Trim();
            // primera letra mayuscula y el resto minuscula
            nombre = char.ToUpper(nombre[0]) + nombre.Substring(1).ToLower();

            Console.Write("Precio: ");
            if (!double.TryParse(Console.ReadLine(), out double precio))
            { Console.WriteLine("Precio no valido."); return; }

            Console.Write("Cantidad en stock: ");
            if (!int.TryParse(Console.ReadLine(), out int cantidad))
            { Console.WriteLine("Cantidad no valida."); return; }

            // guarda el producto en los arreglos y aumenta el contador
            nombres[total] = nombre;
            precios[total] = precio;
            stock[total]   = cantidad;
            total++;

            Console.WriteLine($"Producto {nombre} registrado correctamente.");
            if (cantidad < 5) Console.WriteLine($"Advertencia: {nombre} tiene stock bajo.");
        }

        static void ActualizarStock()
        {
            if (total == 0) { Console.WriteLine("No hay productos registrados."); return; }

            ListarProductos();
            Console.Write("\nNumero de producto a actualizar: ");
            if (!int.TryParse(Console.ReadLine(), out int num) || num < 1 || num > total)
            { Console.WriteLine("Numero no valido."); return; }

            int indice = num - 1; // el arreglo empieza en 0, el menu en 1
            Console.Write($"Nuevo stock para {nombres[indice]}: ");
            if (!int.TryParse(Console.ReadLine(), out int nuevoStock))
            { Console.WriteLine("Cantidad no valida."); return; }

            stock[indice] = nuevoStock;
            Console.WriteLine($"Stock de {nombres[indice]} actualizado a {nuevoStock}.");
            if (nuevoStock < 5) Console.WriteLine($"Advertencia: {nombres[indice]} tiene stock bajo.");
        }

        static void EliminarProducto()
        {
            if (total == 0) { Console.WriteLine("No hay productos registrados."); return; }

            ListarProductos();
            Console.Write("\nNumero de producto a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int num) || num < 1 || num > total)
            { Console.WriteLine("Numero no valido."); return; }

            int indice = num - 1;
            string nombre = nombres[indice];

            // para eliminar corremos todos los productos una posicion hacia atras
            for (int i = indice; i < total - 1; i++)
            {
                nombres[i] = nombres[i + 1];
                precios[i] = precios[i + 1];
                stock[i]   = stock[i + 1];
            }
            total--;

            Console.WriteLine($"Producto {nombre} eliminado correctamente.");
        }

        // busca productos que contengan el texto que escribio el usuario
        static void BuscarProducto()
        {
            if (total == 0) { Console.WriteLine("No hay productos registrados."); return; }

            Console.Write("\nNombre a buscar: ");
            string busqueda = Console.ReadLine().Trim().ToLower();

            bool encontrado = false;
            Console.WriteLine("\n#   Nombre          Precio    Stock");
            Console.WriteLine("─────────────────────────────────────");

            for (int i = 0; i < total; i++)
            {
                // Contains busca si el nombre incluye lo que escribio el usuario
                if (nombres[i].ToLower().Contains(busqueda))
                {
                    string alerta = stock[i] < 5 ? " STOCK BAJO" : "";
                    Console.WriteLine($"{i + 1,-4}{nombres[i],-16}{precios[i],-10:C}{stock[i]}{alerta}");
                    encontrado = true;
                }
            }

            if (!encontrado) Console.WriteLine("No se encontro ningun producto con ese nombre.");
        }

        static void GenerarFactura()
        {
            if (total == 0) { Console.WriteLine("No hay productos registrados."); return; }

            totalFactura = 0;
            int opcion = 0;

            while (opcion != 3)
            {
                ListarProductos();
                Console.WriteLine("\n1. Agregar producto a la factura");
                Console.WriteLine("2. Quitar producto de la factura");
                Console.WriteLine("3. Finalizar y cobrar");
                Console.Write("Opcion: ");
                if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = 0;

                if      (opcion == 1) AgregarAFactura();
                else if (opcion == 2) QuitarDeFactura();
                else if (opcion != 3) Console.WriteLine("Opcion no valida.");
            }

            ImprimirFactura();
        }

        static void AgregarAFactura()
        {
            Console.Write("Numero de producto: ");
            if (!int.TryParse(Console.ReadLine(), out int num) || num < 1 || num > total)
            { Console.WriteLine("Numero no valido."); return; }

            int indice = num - 1;

            Console.Write($"Cantidad de {nombres[indice]}: ");
            if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0)
            { Console.WriteLine("Cantidad no valida."); return; }

            // no se puede vender mas de lo que hay en stock
            if (cantidad > stock[indice])
            { Console.WriteLine($"Stock insuficiente. Solo hay {stock[indice]} unidades."); return; }

            // si el producto ya esta en la factura solo suma la cantidad
            for (int i = 0; i < totalFactura; i++)
            {
                if (facturaIndices[i] == indice)
                {
                    facturaCantidades[i] += cantidad;
                    stock[indice] -= cantidad;
                    Console.WriteLine($"{nombres[indice]} actualizado en la factura.");
                    if (stock[indice] < 5) Console.WriteLine($"Advertencia: {nombres[indice]} tiene stock bajo.");
                    return;
                }
            }

            // si es nuevo lo agrega al final de la factura
            facturaIndices[totalFactura]    = indice;
            facturaCantidades[totalFactura] = cantidad;
            stock[indice] -= cantidad;
            totalFactura++;

            Console.WriteLine($"{nombres[indice]} agregado a la factura.");
            if (stock[indice] < 5) Console.WriteLine($"Advertencia: {nombres[indice]} tiene stock bajo.");
        }

        static void QuitarDeFactura()
        {
            if (totalFactura == 0) { Console.WriteLine("La factura esta vacia."); return; }

            Console.WriteLine("\nProductos en la factura:");
            for (int i = 0; i < totalFactura; i++)
                Console.WriteLine($"{i + 1}. {nombres[facturaIndices[i]]} x{facturaCantidades[i]}");

            Console.Write("Numero de producto a quitar: ");
            if (!int.TryParse(Console.ReadLine(), out int num) || num < 1 || num > totalFactura)
            { Console.WriteLine("Numero no valido."); return; }

            int pos = num - 1;

            // devuelve el stock al inventario antes de quitar de la factura
            stock[facturaIndices[pos]] += facturaCantidades[pos];
            Console.WriteLine($"{nombres[facturaIndices[pos]]} quitado de la factura.");

            for (int i = pos; i < totalFactura - 1; i++)
            {
                facturaIndices[i]    = facturaIndices[i + 1];
                facturaCantidades[i] = facturaCantidades[i + 1];
            }
            totalFactura--;
        }

        static void ImprimirFactura()
        {
            if (totalFactura == 0) { Console.WriteLine("No hay productos en la factura."); return; }

            double totalPagar = 0;

            Console.WriteLine("\n══════════════════════════════");
            Console.WriteLine("      La Tiendita de Wirkin   ");
            Console.WriteLine("══════════════════════════════");
            Console.WriteLine($"{"Producto",-16}{"Cant",-6}{"Total"}");
            Console.WriteLine("──────────────────────────────");

            for (int i = 0; i < totalFactura; i++)
            {
                int    idx      = facturaIndices[i];
                int    cant     = facturaCantidades[i];
                double subtotal = precios[idx] * cant; // precio por cantidad
                totalPagar     += subtotal;
                Console.WriteLine($"{nombres[idx],-16}{cant,-6}{subtotal:C}");
            }

            Console.WriteLine("──────────────────────────────");
            Console.WriteLine($"Total a pagar:       {totalPagar:C}");
            Console.WriteLine("══════════════════════════════");
            Console.WriteLine("   Gracias por su compra,    ");
            Console.WriteLine("       vuelva pronto!");
            Console.WriteLine("══════════════════════════════");

            totalFactura = 0; // limpia la factura para la proxima venta
        }
    }
}