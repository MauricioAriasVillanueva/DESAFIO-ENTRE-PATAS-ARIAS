using System;
using System.Collections.Generic;

partial class Program
{
    // Cada posicion representa una venta y sus datos relacionados.
    static List<int> codigosVentas = new List<int>();
    static List<int> codigosProductosVendidos = new List<int>();
    static List<int> cantidadesVendidas = new List<int>();
    static List<decimal> totalesVentas = new List<decimal>();
    static List<string> nombresProductosVendidos = new List<string>();
    static List<decimal> preciosUnitariosVentas = new List<decimal>();
    static List<string> fechasVentas = new List<string>();
    static List<int> codigosPropietariosVentas = new List<int>();
    static List<int> codigosMascotasVentas = new List<int>();

    static int SiguienteCodigoVenta()
    {
        return CodigoPetShop(codigosVentas, 5000);
    }

    // Revisa que todas las listas tengan la misma cantidad de registros.
    static bool ValidarIntegridadListasVentas()
    {
        int cantidad = codigosVentas.Count;
        List<int> codigosRevisados = new List<int>();

        if (codigosProductosVendidos.Count != cantidad ||
            cantidadesVendidas.Count != cantidad ||
            totalesVentas.Count != cantidad ||
            nombresProductosVendidos.Count != cantidad ||
            preciosUnitariosVentas.Count != cantidad ||
            fechasVentas.Count != cantidad ||
            codigosPropietariosVentas.Count != cantidad ||
            codigosMascotasVentas.Count != cantidad)
        {
            return false;
        }

        for (int i = 0; i < cantidad; i++)
        {
            if (codigosVentas[i] < 5001 ||
                BuscarEnListaPetShop(codigosRevisados, codigosVentas[i]) != -1)
                return false;

            codigosRevisados.Add(codigosVentas[i]);

            if (codigosProductosVendidos[i] < 4001 || cantidadesVendidas[i] <= 0 ||
                preciosUnitariosVentas[i] <= 0 || totalesVentas[i] <= 0 ||
                nombresProductosVendidos[i].Trim() == "" ||
                codigosPropietariosVentas[i] < 0 || codigosMascotasVentas[i] < 0)
            {
                return false;
            }

            DateTime fecha;
            if (!DateTime.TryParse(fechasVentas[i], out fecha))
                return false;

            if (codigosPropietariosVentas[i] == 0 && codigosMascotasVentas[i] != 0)
                return false;

            if (BuscarEnListaPetShop(codigosProductos, codigosProductosVendidos[i]) == -1)
                return false;

            if (codigosPropietariosVentas[i] != 0 &&
                BuscarEnListaPetShop(codigosPropietarios, codigosPropietariosVentas[i]) == -1)
                return false;

            if (codigosMascotasVentas[i] != 0)
            {
                int posicionMascota = BuscarPosicionMascota(codigosMascotasVentas[i]);

                if (posicionMascota == -1 || posicionMascota >= codigosPropietariosMascotas.Count)
                    return false;

                if (codigosPropietariosMascotas[posicionMascota] != codigosPropietariosVentas[i])
                    return false;
            }

            decimal totalCalculado = preciosUnitariosVentas[i] * cantidadesVendidas[i];

            decimal diferencia = totalesVentas[i] - totalCalculado;

            if (diferencia < 0)
                diferencia = diferencia * -1;

            if (diferencia > 0.01m)
                return false;
        }

        return true;
    }

    // Permite registrar una venta libre o asociarla a un propietario y mascota.
    static bool SolicitarAsociacionVenta(out int codigoPropietario, out int codigoMascota)
    {
        codigoPropietario = 0;
        codigoMascota = 0;

        Console.Write("\nDesea asociar la venta a un propietario? (S/N): ");
        string respuesta = Console.ReadLine();
        if (respuesta == null)
            respuesta = "";
        respuesta = respuesta.Trim().ToUpper();

        if (respuesta == "N" || respuesta == "NO")
            return true;

        if (respuesta != "S" && respuesta != "SI")
        {
            Console.WriteLine("Respuesta invalida.");
            return false;
        }

        Console.Write("Ingrese el codigo del propietario: ");

        if (!int.TryParse(Console.ReadLine(), out codigoPropietario) || codigoPropietario <= 0)
        {
            Console.WriteLine("Codigo de propietario invalido.");
            return false;
        }

        int posicionPropietario = BuscarPosicionPropietario(codigoPropietario);

        if (posicionPropietario == -1)
        {
            Console.WriteLine("Propietario no encontrado.");
            return false;
        }

        Console.Write("Desea asociar tambien una mascota? (S/N): ");
        respuesta = Console.ReadLine();
        if (respuesta == null)
            respuesta = "";
        respuesta = respuesta.Trim().ToUpper();

        if (respuesta == "N" || respuesta == "NO")
            return true;

        if (respuesta != "S" && respuesta != "SI")
        {
            Console.WriteLine("Respuesta invalida.");
            return false;
        }

        Console.Write("Ingrese el codigo de la mascota: ");

        if (!int.TryParse(Console.ReadLine(), out codigoMascota) || codigoMascota <= 0)
        {
            Console.WriteLine("Codigo de mascota invalido.");
            return false;
        }

        int posicionMascota = BuscarPosicionMascota(codigoMascota);

        if (posicionMascota == -1)
        {
            Console.WriteLine("Mascota no encontrada.");
            return false;
        }

        if (codigosPropietariosMascotas[posicionMascota] != codigoPropietario)
        {
            Console.WriteLine("La mascota no pertenece al propietario indicado.");
            return false;
        }

        return true;
    }

    static void RegistrarVenta()
    {
        Console.WriteLine("\n========== REGISTRAR VENTA ==========");

        if (codigosProductos.Count == 0)
        {
            Console.WriteLine("No hay productos registrados.");
            return;
        }

        if (!ValidarIntegridadListasVentas() || !ValidarIntegridadListasProductos())
        {
            Console.WriteLine("Error: las listas de ventas o productos no estan integras.");
            return;
        }

        int codigoProducto;
        Console.Write("Ingrese el codigo del producto: ");

        if (!int.TryParse(Console.ReadLine(), out codigoProducto))
        {
            Console.WriteLine("Codigo de producto invalido.");
            return;
        }

        int posicion = BuscarPosicionProducto(codigoProducto);

        if (posicion == -1)
        {
            Console.WriteLine("Producto no encontrado.");
            return;
        }

        MostrarDatosProducto(posicion);

        int cantidad;
        Console.Write("\nIngrese la cantidad a vender: ");

        if (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
        {
            Console.WriteLine("La cantidad debe ser mayor que cero.");
            return;
        }

        if (cantidad > stocksProductos[posicion])
        {
            Console.WriteLine("Stock insuficiente para realizar la venta.");
            return;
        }

        decimal precioUnitario = preciosProductos[posicion];
        // Calcula el importe multiplicando el precio por la cantidad.
        decimal total = precioUnitario * cantidad;

        int codigoPropietario;
        int codigoMascota;

        if (!SolicitarAsociacionVenta(out codigoPropietario, out codigoMascota))
        {
            Console.WriteLine("No se registro la venta.");
            return;
        }

        Console.WriteLine("\n========== RESUMEN DE VENTA ==========");
        Console.WriteLine("Producto: " + nombresProductos[posicion]);
        Console.WriteLine("Cantidad: " + cantidad);
        Console.WriteLine("Precio unitario: S/ " + precioUnitario);
        Console.WriteLine("Total: S/ " + total);

        if (codigoPropietario == 0)
        {
            Console.WriteLine("Tipo de venta: Venta libre");
        }
        else
        {
            Console.WriteLine("Codigo de propietario: " + codigoPropietario);

            if (codigoMascota == 0)
                Console.WriteLine("Codigo de mascota: Sin asociar");
            else
                Console.WriteLine("Codigo de mascota: " + codigoMascota);
        }

        Console.Write("\nConfirmar venta? (S/N): ");
        string respuesta = Console.ReadLine();
        if (respuesta == null)
            respuesta = "";
        respuesta = respuesta.Trim().ToUpper();

        if (respuesta != "S" && respuesta != "SI")
        {
            Console.WriteLine("Venta cancelada.");
            return;
        }

        Console.Write("Ingrese la fecha de la venta (dd/mm/aaaa): ");
        string fechaVenta = Console.ReadLine();

        DateTime fechaValidada;
        while (!DateTime.TryParse(fechaVenta, out fechaValidada))
        {
            Console.Write("Fecha no valida. Ingrese nuevamente (dd/mm/aaaa): ");
            fechaVenta = Console.ReadLine();
        }

        int codigoVenta = SiguienteCodigoVenta();

        codigosVentas.Add(codigoVenta);
        codigosProductosVendidos.Add(codigoProducto);
        cantidadesVendidas.Add(cantidad);
        totalesVentas.Add(total);
        nombresProductosVendidos.Add(nombresProductos[posicion]);
        preciosUnitariosVentas.Add(precioUnitario);
        fechasVentas.Add(fechaVenta);
        codigosPropietariosVentas.Add(codigoPropietario);
        codigosMascotasVentas.Add(codigoMascota);

        stocksProductos[posicion] = stocksProductos[posicion] - cantidad;

        if (BuscarEnListaPetShop(codigosProductosVentas, codigoProducto) == -1)
            codigosProductosVentas.Add(codigoProducto);

        Console.WriteLine("\nVenta registrada correctamente.");
        Console.WriteLine("Codigo de venta: " + codigoVenta);
        Console.WriteLine("Stock restante: " + stocksProductos[posicion]);
    }

    static void ConsultarVentaPorCodigo()
    {
        Console.WriteLine("\n========== CONSULTAR VENTA ==========");

        if (codigosVentas.Count == 0)
        {
            Console.WriteLine("No existen ventas registradas.");
            return;
        }

        if (!ValidarIntegridadListasVentas() || !ValidarIntegridadListasProductos())
        {
            Console.WriteLine("Error: las listas de ventas o productos no estan integras.");
            return;
        }

        int codigo;
        Console.Write("Ingrese el codigo de la venta: ");

        if (!int.TryParse(Console.ReadLine(), out codigo))
        {
            Console.WriteLine("Codigo invalido.");
            return;
        }

        int posicion = BuscarEnListaPetShop(codigosVentas, codigo);

        if (posicion == -1)
        {
            Console.WriteLine("No se encontro la venta.");
            return;
        }

        MostrarDatosVenta(posicion);
    }

    static void MostrarDatosVenta(int posicion)
    {
        Console.WriteLine("\n========== DETALLE DE VENTA ==========");
        Console.WriteLine("Codigo de venta: " + codigosVentas[posicion]);
        Console.WriteLine("Fecha: " + fechasVentas[posicion]);
        Console.WriteLine("Codigo de producto: " + codigosProductosVendidos[posicion]);
        Console.WriteLine("Producto: " + nombresProductosVendidos[posicion]);
        Console.WriteLine("Cantidad vendida: " + cantidadesVendidas[posicion]);
        Console.WriteLine("Precio unitario: S/ " + preciosUnitariosVentas[posicion]);
        Console.WriteLine("Total de venta: S/ " + totalesVentas[posicion]);

        int codigoPropietario = codigosPropietariosVentas[posicion];
        int codigoMascota = codigosMascotasVentas[posicion];

        if (codigoPropietario == 0)
        {
            Console.WriteLine("Tipo de venta: Venta libre");
        }
        else
        {
            Console.WriteLine("Codigo de propietario: " + codigoPropietario);
            int posicionPropietario = BuscarPosicionPropietario(codigoPropietario);

            if (posicionPropietario != -1)
                MostrarDatosPropietario(posicionPropietario);

            if (codigoMascota != 0)
            {
                Console.WriteLine("Codigo de mascota: " + codigoMascota);
                int posicionMascota = BuscarPosicionMascota(codigoMascota);

                if (posicionMascota != -1)
                    MostrarDatosMascota(posicionMascota);
            }
            else
            {
                Console.WriteLine("Mascota: Sin asociar");
            }
        }
    }
}
