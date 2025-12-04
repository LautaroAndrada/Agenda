using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace agenda
{
    internal class Contacto
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Mail { get; set; }

        public Contacto(string nombre, string telefono,string mail)
        {
            Nombre = nombre;
            Telefono = telefono;
            Mail = mail;
        }

        public override string ToString()
        {
            return $"Nombre: {Nombre}, Telefono: {Telefono}, Mail: {Mail}";
        }
    }
}
