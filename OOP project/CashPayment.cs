using System;
using System.Collections.Generic;
using System.Text;

namespace Abo_Daqa_restaurant
{
    /// <summary>
    /// الدفع كاش. العميل بيدفع مبلغ ويرجعله الباقي.
    /// </summary>
    class CashPayment : Payment
    {
        private double cashGiven; // المبلغ اللي العميل دفعه

        // تحقق: المبلغ لازم يغطي الإجمالي، وإلا بيرمي exception.
        // (Program.cs بيمسكه ويسأل العميل تاني.)
        public double CashGiven
        {
            get { return cashGiven; }
            set
            {
                if (value < Amount)
                {
                    throw new ArgumentException("Cash given must be greater than or equal to the total amount.");
                }
                cashGiven = value; // FIX: القيمة ماكانتش بتتخزن قبل كده
            }
        }

        public CashPayment(Order order, double cashGiven) : base(order)
        {
            // FIX: بنستخدم الـ property (مش الـ field) عشان التحقق يشتغل.
            this.CashGiven = cashGiven;
        }

        public override void Pay()
        {
            double change = cashGiven - Amount; // الباقي
            Console.WriteLine($"Payment successful. Change: {change:F2}");
            order.MarkAsPaid();
        }
    }
}
