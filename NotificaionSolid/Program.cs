using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NotificaionSolid.Class;

namespace NotificaionSolid
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Seleccione el tipo notificación:");
            Console.WriteLine("1. Email");
            Console.WriteLine("2. SMS");
            string opcion = Console.ReadLine();

            if (opcion == "1")
            {
               EnviarCorreo enviarCorreo = new EnviarCorreo();
               Registro registro1 = new Registro();
               Console.WriteLine("\nIngrese el destino (email):");
               var destino = Console.ReadLine();
               Console.WriteLine("\nIngrese el mensaje: Bienvenido a nuestro servicio");
               var mensaje = Console.ReadLine();
               enviarCorreo.Enviar(destino, mensaje);
               registro1.Guardar();
            }
            else if (opcion == "2")
            {
               EnviarSMS enviarSMS = new EnviarSMS();
               Registro registro2 = new Registro();
               Console.WriteLine("\nIngrese el destino (número de teléfono):");
               var destino = Console.ReadLine();
               Console.WriteLine("\nIngrese el mensaje: Bienvenido a nuestro servicio");
               var mensaje = Console.ReadLine();
               enviarSMS.Enviar(destino, mensaje);
               registro2.Guardar();
            }
            else
            {
                Console.WriteLine("Opción no válida.");
                return;
            }
        }
    }
}
