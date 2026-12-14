using System;
using System.Collections.Generic;
using System.Text;

namespace Abo_Daqa_restaurant
{
    /// <summary>
    /// الأطباق الرئيسية (كشري، بيتزا، ...). عليها خصم 10%.
    /// </summary>
    class Maincourse : MenuItem
    {
        public Maincourse(string name, double price) : base(name, price)
        {
        }

        public override double CalculatePrice(double itemTotal)
        {
            double discount = 0.1; // خصم 10%
            return itemTotal - (itemTotal * discount);
        }
    }
}