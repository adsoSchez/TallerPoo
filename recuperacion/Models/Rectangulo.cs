using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace recuperacion.Models
{
    public class Rectangulo
    {
        public int Altura { get; set; }
        public int Ancho { get; set; }

        public Rectangulo(int altura, int ancho)
        {
            Altura = altura;
            Ancho = ancho;
        }

        public void IngresarDatos()
        {
            Console.WriteLine("Ingrese la altura del rectángulo:");
            Altura = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el ancho del rectángulo:");
            Ancho = int.Parse(Console.ReadLine());
        }

        public void CalcularArea()
        {

            int area = Altura * Ancho;
            Console.WriteLine($"El área del rectángulo es: {area}");
        }


    }
}
