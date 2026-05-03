using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    internal class Problema5
    {
        public decimal ObtenerImporteFinal(Sale sale)
        {
            return sale.CalcularTotal();
        }
    }


    internal class Sale
    {
        public decimal precio;

        public Sale(decimal precio)
        {
            this.precio = precio;
        }
        public virtual decimal CalcularTotal()
        {
            return 0;
        }

    }


   internal class RetailSale : Sale
    {
        public RetailSale(decimal precio ) : base(precio) { }
        public override decimal CalcularTotal()
        {
            return precio;
        }
    }


    internal class WholesaleSale : Sale
    {
        public WholesaleSale(decimal precio) : base(precio) { }
        public override decimal CalcularTotal()
        {
            return precio * 0.9m;
        }

    }





}
