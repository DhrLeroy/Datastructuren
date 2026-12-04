using System;
using System.Collections.Generic;
using System.Text;

namespace Taak___Oefening_2
{
    internal class Product
    {
        public string Naam { get; set; }
        public float Prijs { get; set; }

        public Product(string naam, float prijs)
        {
            Naam = naam;
            Prijs = prijs;
        }
    }
}
