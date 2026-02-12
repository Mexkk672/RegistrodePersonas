using System;
using System.Collections.Generic;

namespace RegistroUsuarios
{
    class Program
    {
        static void Main(string[] args)
        {
            int cantidad = 0;

            while (true)
            {
                Console.Write("¿Cuántos registros desea ingresar?: ");
                if (int.TryParse(Console.ReadLine(), out cantidad) && cantidad > 0)
                    break;

                Console.WriteLine("Error: número inválido, intente nuevamente.");
            }

            List<(string Nombre, int Edad)> registros = new List<(string, int)>();

            for (int indice = 0; indice < cantidad; indice++)
            {
                Console.WriteLine($"\nRegistro {indice + 1}");

                Console.Write("Nombre: ");
                string nombreTemp = Console.ReadLine();

                int edadTemp;
                while (true)
                {
                    Console.Write("Edad: ");
                    if (int.TryParse(Console.ReadLine(), out edadTemp) && edadTemp >= 0)
                        break;

                    Console.WriteLine("Error: edad inválida, intente nuevamente.");
                }

                registros.Add((nombreTemp, edadTemp));
            }

            if (cantidad == 1)
            {
                var persona = registros[0];
                Console.WriteLine("\nResultado:");
                if (persona.Edad >= 18)
                    Console.WriteLine($"{persona.Nombre} tiene {persona.Edad} años y es mayor de edad.");
                else
                    Console.WriteLine($"{persona.Nombre} tiene {persona.Edad} años y es menor de edad.");
            }
            else
            {
                Console.WriteLine("\nListado completo:");
                foreach (var item in registros)
                    Console.WriteLine($"{item.Nombre} - {item.Edad} años");

                List<(string, int)> adultos = new List<(string, int)>();
                List<(string, int)> menores = new List<(string, int)>();

                foreach (var item in registros)
                {
                    if (item.Edad >= 18)
                        adultos.Add(item);
                    else
                        menores.Add(item);
                }

                if (adultos.Count > 0)
                {
                    Console.WriteLine("\nMayores de edad:");
                    foreach (var item in adultos)
                        Console.WriteLine($"{item.Item1} - {item.Item2} años");
                }

                if (menores.Count > 0)
                {
                    Console.WriteLine("\nMenores de edad:");
                    foreach (var item in menores)
                        Console.WriteLine($"{item.Item1} - {item.Item2} años");
                }
            }

            Console.ReadKey();
        }
    }
}
