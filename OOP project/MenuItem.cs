using System;
using System.Collections.Generic;
using System.Text;

namespace Abo_Daqa_restaurant
{
    /// <summary>
    /// الكلاس الأساسي لأي صنف في المنيو (Maincourse, Dessert, Drink).
    /// هو abstract: يعني ما ينفعش تعمل منه object مباشرة، لازم تعمل من الأولاد بتوعه.
    /// </summary>
    abstract class MenuItem
    {
        // متغير static: مشترك بين كل الأصناف.
        // بيزيد 1 كل ما يتعمل صنف جديد، فكل صنف بياخد رقم فريد.
        private static int lastId = 0;

        private string name;   // اسم الصنف
        private double price;  // سعر الوحدة

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double Price
        {
            get { return price; }
            set { price = value; }
        }

        // للقراءة فقط: بتتحدد مرة واحدة في الـ constructor وما بتتغيرش بعد كده.
        public int Id { get; }

        public MenuItem(string name, double price)
        {
            this.name = name;
            this.price = price;
            this.Id = ++lastId; // أول صنف = 1، التاني = 2، وهكذا
        }

        // كل كلاس ابن لازم يكتب الدالة دي بالخصم بتاعه.
        // itemTotal = سعر الوحدة × الكمية. الدالة بترجع الإجمالي بعد الخصم.
        public abstract double CalculatePrice(double itemTotal);
    }
}
