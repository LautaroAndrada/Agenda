using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace agenda
{
    internal class Agenda
    {
        private List<Contacto> listaContactos;

        public Agenda()
        {
            listaContactos = new List<Contacto>();
        }
        public void AgregarContacto(Contacto nuevoContacto)
        {
            listaContactos.Add(nuevoContacto);
            Console.WriteLine($"Contacto: {nuevoContacto.Nombre} agregado con exito");
        }

        public void MostrarContacto()
        {
            if (listaContactos.Count == 0)
            {
                Console.WriteLine("La agenda esta vacia: ");
                return;
            }
            Console.WriteLine("Lista de contactos");
            for (int i = 0; i < listaContactos.Count; i++)
            {
                Console.WriteLine($"{i + 1}.{listaContactos[i]}");
            }
            Console.WriteLine("-----------------");
        }
        public void BuscarContacto(string nombreBusqueda)
        {
            Console.WriteLine($"Buscando contactos con el nombre: {nombreBusqueda}....");
            var resultados = listaContactos.FindAll(c => c.Nombre.ToLower().Contains(nombreBusqueda.ToLower()));

            if (resultados.Count == 0)
            {
                Console.WriteLine("No se encontraron contactos con ese nombre.");
            }
            else
            {
                Console.WriteLine($"Se encontraron {resultados.Count} resultado(s)");
                foreach (var contacto in resultados)
                {
                    Console.WriteLine($"->{contacto}");
                }
            }
        }
    }
}
