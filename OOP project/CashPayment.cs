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

        // تحقق: لو المبلغ اللي العميل دفعه أقل من إجمالي الفاتورة، يطلع خطأ.
        public double CashGiven
        {
            get { return cashGiven; }
            set
            {
                if (value < Amount)
                {
                    throw new ArgumentException("Cash given must be greater than or equal to the total amount.");
                }
                cashGiven = value; 
            }
        }

        public CashPayment(Order order, double cashGiven) : base(order)
        {
            
            CashGiven = cashGiven;
        }

        public override void Pay()
        {
            double change = cashGiven - Amount; // الباقي
            Console.WriteLine($"Payment successful. Change: {change:F2}");
            order.MarkAsPaid();
        }
    }
}
