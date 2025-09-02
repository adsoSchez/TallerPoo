using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace recuperacion.Models
{
    public class Banco
    {

        public static List<Banco> Bancos = new List<Banco>();
        public int Id { get; set; }


        private string _nombre { get; set; }

        public string Nombre
        {
            get { return _nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El nombre no puede estar vacío.");
                }
                _nombre = value;
            }
        }
        public string Direccion { get; set; }

        public int Telefono { get; set; }

        private int _saldo { get; set; }
        public int Saldo
        {
            get { return _saldo; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("El saldo no puede ser negativo.");
                }
                _saldo = value;
            }
        }
        public Banco(int id, string nombre, string direccion, int telefono, int saldo)
        {
            Id = id;
            Nombre = nombre;
            Direccion = direccion;
            Telefono = telefono;
            Saldo = saldo;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Dirección: {Direccion}");
            Console.WriteLine($"Teléfono: {Telefono}");
            Console.WriteLine($"Saldo: {Saldo}");
            Console.WriteLine("---------------------------");
        }

        public void Depositar()
        {
            Console.WriteLine("Ingrese el ID de la cuenta a depositar: ");
            int idCuenta = int.Parse(Console.ReadLine());

            // Buscar en la lista estática
            var cuenta = Bancos.FirstOrDefault(b => b.Id == idCuenta);
            if (cuenta != null)
            {
                Console.WriteLine("Ingrese el monto a depositar: ");
                int monto = int.Parse(Console.ReadLine());

                cuenta.Saldo += monto;
                Console.WriteLine($"Depósito exitoso. Nuevo saldo: {cuenta.Saldo}");
            }
            else
            {
                Console.WriteLine("ID de cuenta no encontrado.");
            }
        }


        public void Retirar()
        {
            Console.WriteLine("Ingrese el ID de la cuenta a retirar: ");
            int idCuenta = int.Parse(Console.ReadLine());

            // Buscar en la lista estática
            var cuenta = Bancos.FirstOrDefault(b => b.Id == idCuenta);
            if (cuenta != null)
            {
                Console.WriteLine("Ingrese el monto a retirar: ");
                int monto = int.Parse(Console.ReadLine());

                if (monto > cuenta.Saldo)
                {
                    Console.WriteLine("Fondos insuficientes.");
                }
                else
                {
                    cuenta.Saldo -= monto;
                    Console.WriteLine($"Retiro exitoso. Nuevo saldo: {cuenta.Saldo}");
                }
            }
            else
            {
                Console.WriteLine("ID de cuenta no encontrado.");
            }
        }
    }
}