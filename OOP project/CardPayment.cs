using System;
using System.Collections.Generic;
using System.Text;

namespace Abo_Daqa_restaurant
{
    /// <summary>
    /// الدفع بالكارت. رقم الكارت لازم يكون 16 خانة بالظبط.
    /// بيظهر آخر 4 أرقام بس على الشاشة (للأمان).
    /// </summary>
    class CardPayment : Payment
    {
        private string cardNumber; // رقم الكارت

        // تحقق: لو الرقم مش 16 خانة بيرمي exception.
        public string CardNumber
        {
            get { return cardNumber; }
            set
            {
                if (value.Length != 16)
                {
                    throw new ArgumentException("Card number must be 16 digits.");
                }
                cardNumber = value;
            }
        }

        public CardPayment(Order order, string cardNumber) : base(order)
        {
            this.CardNumber = cardNumber; // بيعدي على التحقق اللي فوق
        }

        public override void Pay()
        {
            // Substring(Length - 4) = آخر 4 حروف بس.
            Console.WriteLine($"Payment successful using card ending with {CardNumber.Substring(CardNumber.Length - 4)}.");
            order.MarkAsPaid();
        }
    }
}
