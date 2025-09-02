using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace recuperacion.Models
{
    public class Estifuante
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Apellido { get; set; }
        public string Grado { get; set; }

        public Estifuante(int id, string nombre, string apellido, string grado)
        {
            Id = id;
            Nombre = nombre;
            Apellido = apellido;
            Grado = grado;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Apellido: {Apellido}");
            Console.WriteLine($"Grado: {Grado}");
        } 
        public void aprobar()
        {
            double sumaNotas = 0;
            double nota;

            for (int i = 0; i < 3; i++) 
            {
                Console.WriteLine($"Ingrese la nota {i + 1} del estudiante (ej; 3.5)");
                nota = double.Parse(Console.ReadLine());
                sumaNotas += nota;
            }
            double promedio = sumaNotas / 3;

            Console.WriteLine($"\nSuma total de notas: {sumaNotas}");

            if (promedio >= 3.5) 
            {
                Console.WriteLine($" El estudiante aprobo la materia con {promedio} ");
            }
            else
            {
                Console.WriteLine($"El estudiante reprobo la materia con {promedio}");
            }


        }



    }
}

