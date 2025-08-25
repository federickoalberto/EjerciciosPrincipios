using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductosYagni.Class;

namespace ProductosYagni
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\nSeleccione una opción:");
            Console.WriteLine("\n1. Agregar producto");
            Console.WriteLine("\n2. Eliminar producto");

            int opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("\nIngrese el nombre del producto:");
                    string nombre = Console.ReadLine();
                    Console.WriteLine("\nIngrese el precio:");
                    decimal precio = decimal.Parse(Console.ReadLine());
                    ProductService productService = new ProductService();
                    productService.AddProduct(nombre, precio);
                    break;
                case 2:
                    Console.WriteLine("\nIngrese el ID del producto a eliminar:");
                    int productId = int.Parse(Console.ReadLine());
                    ProductService productServiceDel = new ProductService();
                    productServiceDel.DeleteProduct(productId);
                    break;
                default:
                    Console.WriteLine("\nOpción no válida.");
                    break;
            }
        }
    }
}
