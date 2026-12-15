namespace Abo_Daqa_restaurant
{
    /// <summary>
    /// نقطة بداية البرنامج. الخطوات:
    /// 1) بناء المنيو  2) عرض المنيو  3) قراءة بيانات العميل
    /// 4) أخذ الأوردر  5) طباعة الفاتورة  6) الدفع
    /// </summary>
    internal class Program
    {

        static void Main(string[] args)
        {
            // ---------- 1) بناء المنيو ----------
            // الأرقام (IDs) بتتحدد أوتوماتيك (1, 2, 3, ...) حسب ترتيب الإنشاء.
            List<MenuItem> maincourse = new List<MenuItem>
            {
                new Maincourse("koshari", 49.99),
                new Maincourse("Tajin", 59.99),
                new Maincourse("Pizza", 79.99),
                new Maincourse("Hawawshi", 29.99)
            };
            List<MenuItem> desserts = new List<MenuItem>
            {
                new Dessert("Om Ali", 19.99),
                new Dessert("Rice pudding", 14.99),
                new Dessert("Rice pudding with nuts", 24.99)
            };
            List<MenuItem> drinks = new List<MenuItem>
            {
                new Drink("Maxi drinks", 11.99),
                new Drink("v7 drinks", 14.99)
            };

            // قائمة واحدة مجمعة عشان نقدر ندور على أي صنف بالـ ID.
            List<MenuItem> allItems = new List<MenuItem>();
            allItems.AddRange(maincourse);
            allItems.AddRange(desserts);
            allItems.AddRange(drinks);

            // ---------- 2) عرض المنيو ----------
            Console.WriteLine("    Welcome to Abo Daqa Restaurant!   ");
            Console.WriteLine("======================================");
            Console.WriteLine("                 Menu                 ");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Main courses:");
            Console.WriteLine("-------------");
            foreach (MenuItem item in maincourse)
            {
                Console.WriteLine($"{item.Id} - {item.Name} - {item.Price:F2}");
            }


            Console.WriteLine(" ");
            Console.WriteLine("Desserts:");
            Console.WriteLine("---------");
            foreach (MenuItem item in desserts)
            {
                Console.WriteLine($"{item.Id} - {item.Name} - {item.Price:F2}");
            }


            Console.WriteLine(" ");
            Console.WriteLine("Drinks:");
            Console.WriteLine("-------");
            foreach (MenuItem item in drinks)
            {
                Console.WriteLine($"{item.Id} - {item.Name} - {item.Price:F2}");
            }

            Console.WriteLine("--------------------------------------\n");

            // ---------- 3) بيانات العميل ----------
            Order Myorder = new Order();
            Console.WriteLine("Enter your name: ");
            string custname = Console.ReadLine();
            Console.WriteLine($"Welcome, {custname}");
            Console.WriteLine("Enter your phone number: ");
            string custphone = Console.ReadLine();
            Customer customer = new Customer(custname, custphone);
            Console.WriteLine("What would you like to order?");

            // ---------- 4) أخذ الأوردر ----------
            while (true)
            {
                Console.WriteLine("Enter the item ID to order (or type '0' to finish):");
                int input = int.Parse(Console.ReadLine());
                MenuItem selectedItem = allItems.FirstOrDefault(item => item.Id == input);
                // العميل كتب 0 قبل ما يضيف أي حاجة: نجبره يضيف صنف على الأقل.
                while (input == 0)
                {
                    Console.WriteLine("Your order must include at least one item.");
                    input = int.Parse(Console.ReadLine());
                }
                while(input != 0 && selectedItem == null)
                {
                    Console.WriteLine("Invalid item ID. Please try again.");
                    input = int.Parse(Console.ReadLine());
                    selectedItem = allItems.FirstOrDefault(item => item.Id == input);
                }

                // نفضل ناخد أصناف لحد ما العميل يكتب 0.
                while (input != 0)
                {
                    Console.WriteLine("Enter the quantity:");
                    int quantity = int.Parse(Console.ReadLine());

                    // الكمية لازم تكون 1 على الأقل.
                    while (quantity <= 0)
                    {
                        Console.WriteLine("Quantity must be at least 1!");
                        quantity = int.Parse(Console.ReadLine());
                    }

                    // دور على الصنف بالـ ID (بيرجع null لو الرقم مش موجود).

                    Myorder.AddItem(selectedItem, quantity);


                    Console.WriteLine("Enter the item ID to order (or type '0' to finish):");
                    input = int.Parse(Console.ReadLine());
                }

                // ---------- 5) العميل خلّص الطلب: اطبع الفاتورة ----------
                if (input == 0)
                {

                    Myorder.PrintBill(customer);

                    // ---------- 6) الدفع ----------
                    // FIX: البلوك ده كان بعد الـ "break" فمكانش بيشتغل أبداً.
                    // دلوقتي بيشتغل قبل الـ break.
                    bool isvalidpayment = false;
                    while (!isvalidpayment) // كرر لحد ما عملية دفع تنجح
                    {
                        try
                        {
                            Console.WriteLine("Choose payment method: 1 for Cash, 2 for Card");
                            int paymentMethod = int.Parse(Console.ReadLine());

                            // نوع الأب: ممكن يشيل CashPayment أو CardPayment (Polymorphism).
                            Payment payment;

                            if (paymentMethod == 1)
                            {
                                Console.WriteLine($"Total amount to pay: {Myorder.GetTotalPrice():F2}");
                                Console.WriteLine("Enter cash given:");
                                double cashGiven = double.Parse(Console.ReadLine());
                                payment = new CashPayment(Myorder, cashGiven); // بيرمي exception لو الكاش أقل من الإجمالي
                            }
                            else if (paymentMethod == 2)
                            {
                                Console.WriteLine($"Total amount to pay: {Myorder.GetTotalPrice():F2}");
                                Console.WriteLine("Enter card number (16 digits):");
                                string cardNumber = Console.ReadLine();
                                payment = new CardPayment(Myorder, cardNumber); // بيرمي exception لو مش 16 خانة
                            }
                            else
                            {
                                Console.WriteLine("Invalid payment method. Please try again.");
                                continue;
                            }

                            payment.Pay();           // بينفذ دالة Pay() الصح حسب النوع المختار
                            isvalidpayment = true;   // نجح: اخرج من حلقة الدفع
                        }
                        catch (Exception ex)
                        {
                            // أخطاء التحقق (كاش قليل، كارت غلط) أو إدخال غلط بتوصل هنا.
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                    }

                    Console.WriteLine($"Order status: {Myorder.OrderStatus}");
                    break; // خلصنا: اخرج من الحلقة الرئيسية وأنهي البرنامج
                }
            }
        }
    }
}