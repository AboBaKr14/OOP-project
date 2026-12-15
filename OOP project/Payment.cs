using System;
using System.Collections.Generic;
using System.Text;

namespace Abo_Daqa_restaurant
{
    /// <summary>
    /// الكلاس الأساسي لكل طرق الدفع (Cash, Card).
    /// بياخد الأوردر، يقرأ إجماليه، ويجبر الأولاد إنهم يكتبوا دالة Pay().
    /// </summary>
    abstract class Payment
    {
        private double amount;   // المبلغ المطلوب، بيتثبت لحظة إنشاء عملية الدفع
        protected Order order;   // protected:عشان الكلاسات الأولاد يقدروا يوصلوا للأوردر.

        // للقراءة فقط.
        public double Amount
        {
            get { return amount; }
        }

        public Payment(Order order)
        {
            this.order = order;
            this.amount = order.GetTotalPrice();
        }

        // بتتكتب في الكلاسات الأولاد.
        public abstract void Pay();
    }
}
