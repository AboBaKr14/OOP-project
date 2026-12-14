using System;
using System.Collections.Generic;
using System.Text;

namespace Abo_Daqa_restaurant
{
    /// <summary>
    /// بيمثل أوردر واحد للعميل: الأصناف وكمياتها،
    /// الإجمالي، الفاتورة، وحالة الدفع.
    /// </summary>
    class Order
    {
        // قائمتين متوازيتين: quantities[i] هي كمية ordereditems[i].
        // لازم الإضافة تتم في القائمتين مع بعض دايماً (شوف AddItem).
        public List<MenuItem> ordereditems = new List<MenuItem>();
        public List<int> quantities = new List<int>();

        private string orderStatus = "Pending"; // بتتحول لـ "Paid" بعد الدفع

        // للقراءة فقط من بره الكلاس. MarkAsPaid() بس هي اللي بتغيرها.
        public string OrderStatus
        {
            get { return orderStatus; }
        }

        // بتضيف صنف وكميته للأوردر.
        public void AddItem(MenuItem item, int quantity)
        {
            ordereditems.Add(item);
            quantities.Add(quantity);
            Console.WriteLine($"-> Added {quantity}x {item.Name} to your order.");
        }

        // بتحسب الإجمالي النهائي بعد خصم كل صنف.
        // بتتستخدم في الفاتورة وفي كلاسات الدفع.
        public double GetTotalPrice()
        {
            double totalPrice = 0;
            for (int i = 0; i < ordereditems.Count; i++)
            {
                double itemTotal = ordereditems[i].Price * quantities[i];
                // CalculatePrice بتطبق الخصم المناسب لكل نوع (Polymorphism).
                totalPrice += ordereditems[i].CalculatePrice(itemTotal);
            }
            return totalPrice;
        }

        // بتتنادى من كلاس الدفع لما الدفع ينجح.
        public void MarkAsPaid()
        {
            orderStatus = "Paid";
        }

        // بتطبع الفاتورة كاملة: بيانات العميل، كل صنف، والإجمالي.
        public void PrintBill(Customer customer)
        {
            double totalPrice = 0;

            Console.WriteLine("Order completed.\n\n");
            Console.WriteLine("      Abo Daqa Restaurant _ Bill      ");
            Console.WriteLine("   ================================   ");
            Console.WriteLine($"Customer name: {customer.Name} ");
            Console.WriteLine($"Customer contact: {customer.Contact} ");
            Console.WriteLine("   ================================   ");
            Console.WriteLine("Your order: ");

            for (int i = 0; i < ordereditems.Count; i++)
            {
                MenuItem item = ordereditems[i];
                int quantity = quantities[i];

                double itemTotal = item.Price * quantity;           // قبل الخصم
                double discounted = item.CalculatePrice(itemTotal); // بعد الخصم
                totalPrice += discounted;

                Console.WriteLine($"{item.Name} - {quantity} x {item.Price:F2} = {itemTotal:F2}");
                Console.WriteLine($"After Discount: {discounted:F2}");
            }

            Console.WriteLine("   ================================   ");
            Console.WriteLine($"Total Price: {totalPrice:F2}");
            Console.WriteLine("   ================================   ");
            Console.WriteLine("Thanks for your visit");
        }
    }
}
