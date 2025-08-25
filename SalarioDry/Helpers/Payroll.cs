using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalarioDry.Helpers
{
    public class Payroll
    {
        private decimal CalcularSalarioNeto(decimal salarioBruto)
        {
            decimal impuesto = salarioBruto * 0.18m;
            decimal bono = salarioBruto * 0.05m;
            decimal salarioNeto = salarioBruto - impuesto + bono;
            return salarioNeto;
        }

        public decimal CalcularTiempoCompleto(decimal salarioBruto)
        {
            return CalcularSalarioNeto(salarioBruto);
        }

        public decimal CalcularMedioTiempo(decimal pagoHora, int horasTrabajadas)
        {
            decimal salarioBruto = pagoHora * horasTrabajadas;
            return CalcularSalarioNeto(salarioBruto);
        }
    }
}
