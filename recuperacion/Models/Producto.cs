using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace recuperacion.Models
{
    public class Producto
    {
        public string Nombre { get; set; }

        public double Precio { get; set; }

        public int Cantidad { get; set; }

        public Producto(string nombre, double precio, int cantidad)
        {
            Nombre = nombre;
            Precio = precio;
            Cantidad = cantidad;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"Nombre: {Nombre}, Precio: {Precio}, Cantidad: {Cantidad}");
        }


    }
}
