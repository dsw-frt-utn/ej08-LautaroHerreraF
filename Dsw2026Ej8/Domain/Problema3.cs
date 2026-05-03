using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    internal class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int copia = originalValue;
            copia++;
            var cop = product;
            product.modificar("Nuevo texto");
            return $"{originalValue} - {copia} - {product.description}";
            
        }
    }


    internal class Product
    {
        public string description;

        public Product(string description)
        {
            this.description = description;

        }

        public void modificar(string nuevaDescription)
        {
            this.description = nuevaDescription;
        }



}






}





