using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestauranteKiss.Class
{
    public static class Restaurante
    {
        public static decimal CalcularTotal(decimal[] precios, decimal? propina = null)
        {
            decimal subtotal = precios.Sum();
            decimal porcientoPropina = propina ?? 10m;
            return subtotal + (subtotal * porcientoPropina/100);
        }
    } 
}   