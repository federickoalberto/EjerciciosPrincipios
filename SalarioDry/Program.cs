using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SalarioDry.Helpers;

namespace SalarioDry
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\nSeleccione el tipo de empleado (1:Tiempo completo, 2:Medio tiempo)");
            int tipoEmpleado = int.Parse(Console.ReadLine());

            decimal salarioNeto = 0;

            Payroll payroll = new Payroll();

            if (tipoEmpleado == 1)
            {
                Console.WriteLine("\nIngrese el salario base:");
                decimal salarioBruto = decimal.Parse(Console.ReadLine());
                salarioNeto = payroll.CalcularTiempoCompleto(salarioBruto);

            }
            else if (tipoEmpleado == 2)
            {
                Console.WriteLine("\nIngrese el pago por hora:");
                decimal pagoHora = decimal.Parse(Console.ReadLine());
                Console.WriteLine("\nIngrese las horas trabajadas al mes:");
                int horasTrabajadas = int.Parse(Console.ReadLine());
                salarioNeto = payroll.CalcularMedioTiempo(pagoHora, horasTrabajadas);
            }
            else
            {
                Console.WriteLine("\nTipo de empleado no válido.");
                return;
            }

            Console.WriteLine($"\nSalario neto después de impuestos y bono: {salarioNeto:F2}");
        }
    }
}
