using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestauranteKiss.Class;

namespace RestauranteKiss
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese los precios de los platos (separados por comas):");
            var precios = Console.ReadLine()
                .Split(',')
                .Select(p => decimal.Parse(p.Trim()))
                .ToArray();

            Console.WriteLine("\nDesea agregar una propina personalizada? (s/n):");
            string respuesta = Console.ReadLine().Trim().ToLower();

            decimal? propina = null;

            if (respuesta.ToLower() == "s")
            {
                Console.WriteLine("\nIngrese el porcentaje de propina: ");
                propina = decimal.Parse(Console.ReadLine().Trim());
            }

            decimal total = Restaurante.CalcularTotal(precios, propina);
            Console.WriteLine($"\nEl total a pagar es: ${total:F2}");
        }
    }
}
