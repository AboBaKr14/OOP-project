using System;
using System.Collections.Generic;
using System.Text;

namespace Abo_Daqa_restaurant
{
    /// <summary>
    /// الحلويات (أم علي، رز بلبن، ...). عليها خصم 20%.
    /// </summary>
    class Dessert : MenuItem
    {
        public Dessert(string name, double price) : base(name, price)
        {
        }

        public override double CalculatePrice(double itemTotal)
        {
            double discount = 0.2; // خصم 20%
            return itemTotal - (itemTotal * discount);
        }
    }
}
