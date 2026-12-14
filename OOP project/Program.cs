using System.Security.Cryptography.X509Certificates;

namespace Abo_Daqa_restaurant
{
    abstract class MenuItem
    {
        private static int lastId = 0;// لكل عنصر رقم تعريف فريد لعدم التكرار
        private string name;
        private double price;
        private int id;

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
        public int Id { get; } // Read-only property for Id


        public MenuItem(string name, double price)
        {
            this.name = name;
            this.price = price;
            this.Id = ++lastId;
        }
        public abstract double CalculatePrice(double itemTotal);



    }
    class Maincourse : MenuItem
    {

        public override double CalculatePrice(double itemTotal)
        {

            double discount = 0.1; // 10% discount
            double finalPrice = itemTotal - (itemTotal * discount);
            return finalPrice;
        }
        public Maincourse(string name, double price) : base(name, price)
        {

        }
    }
    class Dessert : MenuItem
    {
        public override double CalculatePrice(double itemTotal)
        {
            double discount = 0.2; // 20% discount
            double finalPrice = itemTotal - (itemTotal * discount);
            return finalPrice;
        }
        public Dessert(string name, double price) : base(name, price)
        {
        }
    }
    class Drink : MenuItem
    {
        public override double CalculatePrice(double itemTotal)
        {
            double discount = 0.05; // 5% discount
            double finalPrice = itemTotal - (itemTotal * discount);
            return finalPrice;
        }
        public Drink(string name, double price) : base(name, price)
        {
        }
    }
    class Customer
    {
        private string name;
        private string contact;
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
    class Order
    {
        public List<MenuItem> ordereditems = new List<MenuItem>();
        public List<int> quantities = new List<int>();
        private string orderStatus = "Pending";

        public string OrderStatus
        {
            get { return orderStatus; }
        }

        public void AddItem(MenuItem item, int quantity)
        {



            ordereditems.Add(item);
            quantities.Add(quantity);


            Console.WriteLine($"-> Added {quantity}x {item.Name} to your order.");
        }
        public double GetTotalPrice()
        {
            double totalPrice = 0;
            for (int i = 0; i < ordereditems.Count; i++)
            {
                double itemTotal = ordereditems[i].Price * quantities[i];
                totalPrice += ordereditems[i].CalculatePrice(itemTotal);
            }
            return totalPrice;
        }
        public void MarkAsPaid()
        {
            orderStatus = "Paid";
        }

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
                double itemTotal = 0;
                itemTotal = item.Price * quantity;
                totalPrice += item.CalculatePrice(itemTotal);
                Console.WriteLine($"{item.Name} - {quantity} x {item.Price:F2} = {itemTotal:F2}");
                Console.WriteLine($"After Discount: {item.CalculatePrice(itemTotal):F2}");
            }

            Console.WriteLine("   ================================   ");
            Console.WriteLine($"Total Price: {totalPrice:F2}");
            Console.WriteLine("   ================================   ");
            Console.WriteLine("Thanks for your visit");

        }

    }

    abstract class Payment
    {
        private double amount;
        protected Order order;

        public double Amount
        {
            get { return amount; }
        }

        public Payment(Order order)
        {
            this.order = order;
            this.amount = order.GetTotalPrice();
        }

        public abstract void Pay();
    }
    class CashPayment : Payment
    {
        private double cashGiven;
        public double CashGiven
        {
            get { return cashGiven; }
            set
            {
                if (value < Amount)
                {
                    throw new ArgumentException("Cash given must be greater than or equal to the total amount.");
                }
            }
        }
        public CashPayment(Order order, double cashGiven) : base(order)
        {
            this.cashGiven = cashGiven;
        }
        public override void Pay()
        {
            double change = cashGiven - Amount;
            Console.WriteLine($"Payment successful. Change: {change:F2}");
            order.MarkAsPaid();
        }
    }
    class CardPayment : Payment
    {
        private string cardNumber;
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
            this.CardNumber = cardNumber;
        }
        public override void Pay()
        {
            Console.WriteLine($"Payment successful using card ending with {CardNumber.Substring(CardNumber.Length - 4)}.");
            order.MarkAsPaid();
        }

    }
    internal class Program
    {

        static void Main(string[] args)
        {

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
            List<MenuItem> allItems = new List<MenuItem>();
            allItems.AddRange(maincourse);
            allItems.AddRange(desserts);
            allItems.AddRange(drinks);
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

            Order Myorder = new Order();
            Console.WriteLine("Enter your name: ");
            string custname = Console.ReadLine();
            Console.WriteLine($"Welcome, {custname}");
            Console.WriteLine("Enter your phone number: ");
            string custphone = Console.ReadLine();
            Customer customer = new Customer(custname, custphone);
            Console.WriteLine("What would you like to order?");

            while (true)
            {
                Console.WriteLine("Enter the item ID to order (or type '0' to finish):");
                int input = int.Parse(Console.ReadLine());
                while (input == 0)
                {
                    Console.WriteLine("Your order must include at least one item.");
                    input = int.Parse(Console.ReadLine());
                }
                while (input != 0)
                {
                    Console.WriteLine("Enter the quantity:");
                    int quantity = int.Parse(Console.ReadLine());
                    while (quantity <= 0)
                    {
                        Console.WriteLine("Quantity must be at least 1!");
                        quantity = int.Parse(Console.ReadLine());
                    }
                    MenuItem selectedItem = allItems.FirstOrDefault(item => item.Id == input);
                    if (selectedItem != null)
                    {
                        Myorder.AddItem(selectedItem, quantity);
                    }
                    else
                    {
                        Console.WriteLine("Invalid item ID. Please try again.");
                    }
                    Console.WriteLine("Enter the item ID to order (or type '0' to finish):");
                    input = int.Parse(Console.ReadLine());
                }
                if (input == 0)
                {

                    Myorder.PrintBill(customer);

                    break;
                }
                bool isvalidpayment = false;
                while (!isvalidpayment)
                {
                    try
                    {
                        Console.WriteLine("Choose payment method: 1 for Cash, 2 for Card");
                        int paymentMethod = int.Parse(Console.ReadLine());

                        Payment payment; 

                        if (paymentMethod == 1)
                        {
                            Console.WriteLine($"Total amount to pay: {Myorder.GetTotalPrice():F2}");
                            Console.WriteLine("Enter cash given:");
                            double cashGiven = double.Parse(Console.ReadLine());
                            payment = new CashPayment(Myorder, cashGiven);
                        }
                        else if (paymentMethod == 2)
                        {
                            Console.WriteLine($"Total amount to pay: {Myorder.GetTotalPrice():F2}");
                            Console.WriteLine("Enter card number (16 digits):");
                            string cardNumber = Console.ReadLine();
                            payment = new CardPayment(Myorder, cardNumber);
                        }
                        else
                        {
                            Console.WriteLine("Invalid payment method. Please try again.");
                            continue;
                        }

                        payment.Pay(); 
                        isvalidpayment = true;
                    }   
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }


            }
        }
    }
}