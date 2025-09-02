using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using recuperacion.Models;
namespace recuperacion
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //=================================================================================================================================

            //Mostrar Persona

            //List<Persona> personas = new List<Persona>();  



            //personas.Add(new Persona(1, "Juan", "Pérez", 30, 123456789));

            //personas.Add(new Persona(2, "María", "Gómez", 25, null));

            //personas.Add(new Persona(3, "Carlos", "López", 40, 987654321));

            //foreach (var persona in personas)
            //{
            //    persona.MostrarInformacion();
            //}

            //=================================================================================================================================

            //Mostrar Rectangulo
            //String continuar = "s";

            //while (continuar.ToLower() == "s")
            //{
            //    Rectangulo rectangulo = new Rectangulo(0, 0);
            //    rectangulo.IngresarDatos();
            //    rectangulo.CalcularArea();
            //    Console.WriteLine("¿Desea calcular el área de otro rectángulo? (s/n)");
            //    continuar = Console.ReadLine();
            //}

            //=================================================================================================================================

            //banco
            //Banco.Bancos.Add(new Banco(1, "Banco A", "Calle 123", 123456789, 1000));
            //Banco.Bancos.Add(new Banco(2, "Banco B", "Avenida 456", 987654321, 2000));
            //Banco.Bancos.Add(new Banco(3, "Banco C", "Boulevard 789", 555555555, 3000));

            //bool salir = false;

            //while (!salir)
            //{
            //    Console.WriteLine("========== Bienvenido al banco =============");
            //    Console.WriteLine("Ingrese la operación a realizar:");
            //    Console.WriteLine("1. Retirar");
            //    Console.WriteLine("2. Depositar");
            //    Console.WriteLine("3. Mostrar información de las cuentas");
            //    Console.WriteLine("4. Salir");

            //    int operacion = int.Parse(Console.ReadLine());

            //    if (operacion == 1) // Retirar
            //    {
            //        // Puedes usar cualquier instancia, todas acceden a la misma lista
            //        Banco.Bancos[0].Retirar();
            //    }
            //    else if (operacion == 2) // Depositar
            //    {
            //        Banco.Bancos[0].Depositar();
            //    }
            //    else if (operacion == 3) // Mostrar información
            //    {
            //        foreach (var banco in Banco.Bancos)
            //        {
            //            banco.MostrarInformacion();
            //        }
            //    }
            //    else if (operacion == 4) // Salir
            //    {
            //        salir = true;
            //        Console.WriteLine("¡Gracias por usar nuestro banco!");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Opción inválida");
            //    }

            //    Console.WriteLine("\nPresione Enter para continuar...");
            //    Console.ReadLine();
            //    Console.Clear();
            //}


            //=================================================================================================================================

            //obajeto producto 
            //producto producto1 = new producto("laptop", 1500.00, 5);   //asi se crea un objeto de la clase producto
            //producto producto2 = new producto("smartphone", 800.00, 10);

            // crear objeto con inicializador (sin constructor)
            //producto producto3 = new producto
            //{
            //    id = 3,
            //    nombre = "teclado",                          //asi se crea un objeto de la clase producto sin usar el constructor
            //    precio = 45.75m,
            //    stock = 50
            //};

            //producto1.mostrarinformacion();
            //producto2.mostrarinformacion();


            //console.writeline($"información del producto 1: {producto1.nombre}; ");  //asi se accede a las propiedades undividuales 
            //console.writeline($"información del producto 2: {producto2.nombre}; ");


            //=================================================================================================================================


            //estudiante

            //Estifuante estudiante1 = new Estifuante(1, "Ana", "Martínez", "10º Grado");
            //Estifuante estudiante2 = new Estifuante(2, "Luis", "Rodríguez", "11º Grado");

            
            //estudiante1.aprobar();
        }

    }
}
