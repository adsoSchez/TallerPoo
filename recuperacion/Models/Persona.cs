using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace recuperacion.Models
{
    public class Persona
    {
        //privados encapsulados
        private int _id;

        private int _edad;        

        public int Id 
        { 
            get { return _id; }
            private set 
            { 
                if (value <= 0)
                    throw new ArgumentException("El ID debe ser mayor a 0");
                _id = value; 
            }
        } 
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Edad 
        { 
            get { return _edad; }
            set 
            { 
                if (value < 0 || value > 150)
                    throw new ArgumentException("La edad debe estar entre 0 y 150");
                _edad = value; 
            }
        }
        public int? Telefono { get; set; }

        public Persona(int id, string nombre, string apellido, int edad, int? telefono)
        {
            Id = id; // Usa la propiedad, no el campo directamente
            Nombre = nombre;s
            Apellido = apellido;
            Edad = edad; // Usa la propiedad, no el campo directamente
            Telefono = telefono;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"ID: {Id}, Nombre: {Nombre}, Apellido: {Apellido}, Edad: {Edad}, Teléfono: {(Telefono.HasValue ? Telefono.Value.ToString() : "N/A")}");
        }
    }
}