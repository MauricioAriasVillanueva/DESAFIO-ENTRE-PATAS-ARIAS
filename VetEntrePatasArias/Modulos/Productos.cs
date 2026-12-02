using System;
using System.Collections.Generic;

partial class Program
{
    // Datos de los productos del Pet Shop.
    static List<int> codigosProductos = new List<int>();
    static List<string> nombresProductos = new List<string>();
    static List<decimal> preciosProductos = new List<decimal>();
    static List<int> stocksProductos = new List<int>();
    static List<int> codigosProductosVentas = new List<int>();

    // Lee un dato desde el teclado y evita que quede vacio.
    static string LeerPetShop(string mensaje)
    {
        string dato = "";

        while (dato == "")
        {
            Console.Write(mensaje);
            dato = Console.ReadLine();

            if (dato == null)
                dato = "";

            dato = dato.Trim();

            if (dato == "")
                Console.WriteLine("Datos vacios. Ingrese nuevamente.");
        }

        return dato;
    }

    // Comprueba si el usuario desea continuar.
    static bool ConfirmarPetShop(string mensaje)
    {
        string respuesta = LeerPetShop(mensaje).ToUpper();

        if (respuesta == "S" || respuesta == "SI")
            return true;

        return false;
    }

    // Genera el siguiente codigo disponible.
    static int CodigoPetShop(List<int> codigos, int minimo)
    {
        int mayor = minimo;

        for (int i = 0; i < codigos.Count; i++)
        {
            if (codigos[i] > mayor)
                mayor = codigos[i];
        }


        return mayor + 1;
    }

    // Busca un codigo recorriendo la lista desde la primera posicion.
    // Devuelve la posicion encontrada o -1 si no existe.
    static int BuscarEnListaPetShop(List<int> lista, int codigo)
    {
        for (int i = 0; i < lista.Count; i++)
        {
            if (lista[i] == codigo)
                return i;
        }

        return -1;
    }

    static int BuscarPosicionProducto(int codigo)
    {
        return BuscarEnListaPetShop(codigosProductos, codigo);
    }

    static int SiguienteCodigoProducto()
    {
        return CodigoPetShop(codigosProductos, 4000);
    }

    // Solicita el codigo y devuelve la posicion del producto.
    static int SolicitarProducto()
    {
        int codigo;

        if (!int.TryParse(LeerPetShop("Codigo de producto: "), out codigo) || codigo <= 0)
        {
            Console.WriteLine("Codigo invalido.");
            return -1;
        }

        int posicion = BuscarPosicionProducto(codigo);

        if (posicion == -1)
            Console.WriteLine("Producto no encontrado.");

        return posicion;
    }

    // Lee y valida los datos de un producto.
    static bool LeerDatosProducto(out string nombre, out decimal precio, out int stock)
    {
        nombre = LeerPetShop("Nombre del producto: ");
        precio = 0;
        stock = 0;

        if (nombre == "")
        {
            Console.WriteLine("El nombre es obligatorio.");
            return false;
        }

        if (!decimal.TryParse(LeerPetShop("Precio: "), out precio) || precio <= 0)
        {
            Console.WriteLine("Precio invalido. Debe ser mayor que cero.");
            return false;
        }

        if (!int.TryParse(LeerPetShop("Stock: "), out stock) || stock < 0)
        {
            Console.WriteLine("El stock debe ser un entero no negativo.");
            return false;
        }

        return true;
    }

    static void MostrarDatosProducto(int posicion)
    {
        Console.WriteLine();
        Console.WriteLine("Codigo: " + codigosProductos[posicion]);
        Console.WriteLine("Producto: " + nombresProductos[posicion]);
        Console.WriteLine("Precio: S/ " + preciosProductos[posicion]);
        Console.WriteLine("Stock: " + stocksProductos[posicion]);
    }

    static void RegistrarProducto()
    {
        Console.WriteLine("\n========== REGISTRAR PRODUCTO ==========");

        string nombre;
        decimal precio;
        int stock;

        if (!LeerDatosProducto(out nombre, out precio, out stock))
            return;

        int codigo = SiguienteCodigoProducto();


        Console.WriteLine("Producto: " + nombre);
        Console.WriteLine("Precio: S/ " + precio);
        Console.WriteLine("Stock: " + stock);

        if (!ConfirmarPetShop("Guardar producto? (S/N): "))
        {
            Console.WriteLine("Registro cancelado.");
            return;
        }

        codigosProductos.Add(codigo);
        nombresProductos.Add(nombre);
        preciosProductos.Add(precio);
        stocksProductos.Add(stock);

        Console.WriteLine("Producto registrado. Codigo: " + codigo);
    }

    static void BuscarProducto()
    {
        Console.WriteLine("\n1. Buscar por codigo");
        Console.WriteLine("2. Buscar por nombre");
        Console.WriteLine("0. Volver");
        Console.Write("Seleccione una opcion: ");

        int opcion = LeerOpcion();

        if (opcion == 0)
            return;

        if (opcion == 1)
        {
            int posicion = SolicitarProducto();

            if (posicion >= 0)
                MostrarDatosProducto(posicion);

            return;
        }

        if (opcion != 2)
        {
            Console.WriteLine("Opcion invalida.");
            return;
        }

        string nombre = LeerPetShop("Nombre a buscar: ");

        if (nombre == "")
        {
            Console.WriteLine("Ingrese un nombre.");
            return;
        }

        bool encontrado = false;
        string nombreMayuscula = nombre.ToUpper();

        for (int i = 0; i < nombresProductos.Count; i++)
        {
            string productoMayuscula = nombresProductos[i].ToUpper();

            if (productoMayuscula.IndexOf(nombreMayuscula) >= 0)
            {
                MostrarDatosProducto(i);
                encontrado = true;
            }
        }

        if (!encontrado)
            Console.WriteLine("No se encontraron productos.");
    }

    static void ModificarProducto()
    {
        int posicion = SolicitarProducto();

        if (posicion == -1)
            return;

        MostrarDatosProducto(posicion);

        string nombre;
        decimal precio;
        int stock;

        if (!LeerDatosProducto(out nombre, out precio, out stock))
            return;

        if (!ConfirmarPetShop("Confirmar modificacion? (S/N): "))
        {
            Console.WriteLine("Modificacion cancelada.");
            return;
        }

        nombresProductos[posicion] = nombre;
        preciosProductos[posicion] = precio;
        stocksProductos[posicion] = stock;

        Console.WriteLine("Producto modificado correctamente.");
    }

    static void EliminarProducto()
    {
        int posicion = SolicitarProducto();

        if (posicion == -1)
            return;

        int codigo = codigosProductos[posicion];

        if (BuscarEnListaPetShop(codigosProductosVentas, codigo) != -1 ||
            BuscarEnListaPetShop(codigosProductosVendidos, codigo) != -1)
        {
            Console.WriteLine("No se puede eliminar: el producto tiene ventas asociadas.");
            return;
        }

        MostrarDatosProducto(posicion);

        if (!ConfirmarPetShop("Confirmar eliminacion? (S/N): "))
        {
            Console.WriteLine("Eliminacion cancelada.");
            return;
        }

        codigosProductos.RemoveAt(posicion);
        nombresProductos.RemoveAt(posicion);
        preciosProductos.RemoveAt(posicion);
        stocksProductos.RemoveAt(posicion);

        Console.WriteLine("Producto eliminado correctamente.");
    }

    static void RegistrarMovimientoStock()
    {
        Console.WriteLine("\n1. Entrada de stock");
        Console.WriteLine("2. Salida de stock");
        Console.WriteLine("0. Volver");
        Console.Write("Seleccione una opcion: ");

        int opcion = LeerOpcion();

        if (opcion == 0)
            return;

        if (opcion != 1 && opcion != 2)
        {
            Console.WriteLine("Opcion invalida.");
            return;
        }

        int posicion = SolicitarProducto();

        if (posicion == -1)
            return;

        MostrarDatosProducto(posicion);

        int cantidad;

        if (!int.TryParse(LeerPetShop("Cantidad: "), out cantidad) || cantidad <= 0)
        {
            Console.WriteLine("La cantidad debe ser mayor que cero.");
            return;
        }

        if (opcion == 1)
        {
            stocksProductos[posicion] = stocksProductos[posicion] + cantidad;
        }
        else
        {
            if (cantidad > stocksProductos[posicion])
            {
                Console.WriteLine("Stock insuficiente.");
                return;
            }

            stocksProductos[posicion] = stocksProductos[posicion] - cantidad;
        }

        Console.WriteLine("Nuevo stock: " + stocksProductos[posicion]);
    }

    // Comprueba que los datos relacionados mantengan la misma cantidad de elementos.
    static bool ValidarIntegridadListasProductos()
    {
        int cantidad = codigosProductos.Count;
        List<int> codigosRevisados = new List<int>();

        if (nombresProductos.Count != cantidad || preciosProductos.Count != cantidad || stocksProductos.Count != cantidad)
            return false;

        for (int i = 0; i < cantidad; i++)
        {
            if (codigosProductos[i] < 4001 ||
                BuscarEnListaPetShop(codigosRevisados, codigosProductos[i]) != -1)
                return false;

            if (nombresProductos[i].Trim() == "" || preciosProductos[i] <= 0 || stocksProductos[i] < 0)
                return false;

            codigosRevisados.Add(codigosProductos[i]);
        }

        codigosRevisados.Clear();

        for (int i = 0; i < codigosProductosVentas.Count; i++)
        {
            int codigo = codigosProductosVentas[i];

            if (BuscarEnListaPetShop(codigosProductos, codigo) == -1 ||
                BuscarEnListaPetShop(codigosRevisados, codigo) != -1)
                return false;

            codigosRevisados.Add(codigo);
        }

        return true;
    }
}
