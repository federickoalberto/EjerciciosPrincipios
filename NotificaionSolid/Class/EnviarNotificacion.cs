using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificaionSolid.Class
{
    public interface EnviarNotificacion
    {
        void Enviar(string destino,string mensaje);
    }

    public class EnviarCorreo : EnviarNotificacion
    {
        public void Enviar(string destino, string mensaje)
        {
            Console.WriteLine($"Enviando Email: Bienvenido a nuestro servicio.");
        }
    }

    public class EnviarSMS : EnviarNotificacion
    {
        public void Enviar(string destino, string mensaje)
        {
            Console.WriteLine($"Enviando SMS: Bienvenido a nuestro servicio.");
        }
    }

    public class Registro
    {
        public void Guardar()
        {
            Console.WriteLine("Notificación registrada en logs");
        }
    }
}
