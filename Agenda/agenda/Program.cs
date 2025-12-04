using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace agenda
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Instanciar la agenda
            Agenda miAgenda = new Agenda();

            // Agregar algunos contactos de ejemplo
            Console.WriteLine("Inicializando la agenda...");
            miAgenda.AgregarContacto(new Contacto("Juan Perez", "1122334455", "juan.p@mail.com"));
            miAgenda.AgregarContacto(new Contacto("Ana Lopez", "9876543210", "ana.l@otro.net"));
            miAgenda.AgregarContacto(new Contacto("Carlos Gómez", "5551234567", "carlos.g@dominio.org"));

            // --- Mostrar la agenda ---
            miAgenda.MostrarContactos();

            // --- Buscar un contacto ---
            miAgenda.BuscarContacto("Ana");
            miAgenda.BuscarContacto("Maria");

            Console.WriteLine("\nPresiona cualquier tecla para finalizar...");
            Console.ReadKey();
        }

    }
}
