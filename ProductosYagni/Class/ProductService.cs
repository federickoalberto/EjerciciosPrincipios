using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosYagni.Class
{
    public class ProductService
    {
        public void AddProduct(string name, decimal price)
        {
            Console.WriteLine($"Producto {name} con precio {price} agregado.");
        }
        public void DeleteProduct(int productId)
        {
            Console.WriteLine($"Producto {productId} eliminado.");
        }
    }
}
