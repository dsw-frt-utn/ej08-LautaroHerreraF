using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    internal partial class ProductHelper
    {

        private long code;
        private string description;
        private decimal price;

        public string ObtenerEtiquetaProducto(long code, string description, decimal price)
        {
            string precioformato = FormatearPrecio(price);
            return $"[ {code} ] {description} - {precioformato} ";



        }
    }
}
