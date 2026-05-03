using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    internal class Problema2
    {
        public string CrearResumenVenta(long productCode, string productDescription, int quantity, decimal untiPrice)
        {
            decimal total;
            if(quantity <= 0) {
                total = 0;

            }
            else
            {
                total = quantity * untiPrice;
            }
            var venta = new {code = productCode, description = productDescription, quantity = quantity, total = total};
            return $"{venta.code} - {venta.description} - {venta.total}";
        }
    }
}
