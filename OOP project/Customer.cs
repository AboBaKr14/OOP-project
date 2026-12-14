using System;
using System.Collections.Generic;
using System.Text;

namespace Abo_Daqa_restaurant
{
    /// <summary>
    /// بيحتفظ ببيانات العميل الأساسية، وبتتطبع في الفاتورة.
    /// </summary>
    class Customer
    {
        private string name;     // اسم العميل
        private string contact;  // رقم التليفون

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Contact
        {
            get { return contact; }
            set { contact = value; }
        }

        public Customer(string name, string contact)
        {
            this.name = name;
            this.contact = contact;
        }
    }
}
