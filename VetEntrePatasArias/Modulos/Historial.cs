using System;

partial class Program
{
    static void HistorialClinico()
    {
        Console.WriteLine("\n========== HISTORIAL CLINICO ==========");

        if (codigosMascotas.Count == 0)
        {
            Console.WriteLine("No hay mascotas registradas.");
            return;
        }

        if (!ValidarIntegridadListasMascotas())
        {
            Console.WriteLine("Error: las listas de mascotas estan desincronizadas.");
            return;
        }

        int codigo;
        if (!int.TryParse(LeerPetShop("Codigo de mascota: "), out codigo) || codigo <= 0)
        {
            Console.WriteLine("Codigo invalido.");
            return;
        }

        int posicion = BuscarPosicionMascota(codigo);

        if (posicion == -1)
        {
            Console.WriteLine("Mascota no encontrada.");
            return;
        }

        MostrarDatosMascota(posicion);

        if (!ValidarIntegridadListasAtenciones() || !ValidarIntegridadListasServicios())
        {
            Console.WriteLine("Error: las listas clinicas estan desincronizadas.");
            return;
        }

        MostrarAtencionesHistorial(codigo);
        MostrarServiciosHistorial(codigo);

        Console.WriteLine("========== FIN DEL HISTORIAL ==========");
    }

    // Muestra todas las atenciones relacionadas con la mascota.
    static void MostrarAtencionesHistorial(int codigo)
    {
        Console.WriteLine("\n========== ATENCIONES MEDICAS ==========");
        int total = 0;

        for (int i = 0; i < codigosMascotasAtenciones.Count; i++)
        {
            if (codigosMascotasAtenciones[i] == codigo)
            {
                MostrarDatosAtencion(i);
                total++;
            }
        }

        if (total == 0)
            Console.WriteLine("Sin atenciones medicas registradas.");
        else
            Console.WriteLine("Total de atenciones: " + total);
    }

    // Muestra todos los servicios relacionados con la mascota.
    static void MostrarServiciosHistorial(int codigo)
    {
        Console.WriteLine("\n========== SERVICIOS VETERINARIOS ==========");
        int total = 0;

        for (int i = 0; i < codigosMascotasServicios.Count; i++)
        {
            if (codigosMascotasServicios[i] == codigo)
            {
                MostrarDatosServicio(i);
                total++;
            }
        }

        if (total == 0)
            Console.WriteLine("Sin servicios veterinarios registrados.");
        else
            Console.WriteLine("Total de servicios: " + total);
    }
}
