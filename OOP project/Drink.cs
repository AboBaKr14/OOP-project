using System;
using System.Collections.Generic;
using System.Text;

namespace Abo_Daqa_restaurant
{
    /// <summary>
    /// المشروبات. عليها خصم 5%.
    /// </summary>
    class Drink : MenuItem
    {
        public Drink(string name, double price) : base(name, price)
        {
        }

        public override double CalculatePrice(double itemTotal)
        {
            double discount = 0.05; // خصم 5%
            return itemTotal - (itemTotal * discount);
        }
    }
}
