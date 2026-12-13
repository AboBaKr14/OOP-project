namespace Abo_Daqa_restaurant
{
    abstract class MenuItem
    {
        private static int lastId =0;// لكل عنصر رقم تعريف فريد لعدم التكرار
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
        public Maincourse(string name, double price) : base(name, price )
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
        public List<MenuItem> orderedmaincourse = new List<MenuItem>();
        public List<MenuItem> ordereddesserts = new List<MenuItem>();
        public List<MenuItem> ordereddrinks = new List<MenuItem>();
        public List<int> quantities = new List<int>();
        private string orderStatus = "Pending";

        public string OrderStatus
        {
            get { return orderStatus; }
        }
        
        public void AddItem(MenuItem item, int quantity)
        {
            if (quantity <= 0)
            {
                throw new Exception("Quantity must be at least 1!");
            }
            if (item is Maincourse)
            {
                orderedmaincourse.Add(item);
                quantities.Add(quantity);
            }
            else if (item is Dessert)
            {
                ordereddesserts.Add(item);
                quantities.Add(quantity);
            }
            else if (item is Drink)
            {
                ordereddrinks.Add(item);
                quantities.Add(quantity);
            }
            Console.WriteLine($"-> Added {quantity}x {item.Name} to your order.");
        }
        public void PrintBill(Customer customer)
        {
            double finalPrice1 = 0;
            double finalPrice2 = 0;
            double finalPrice3 = 0;
            Console.WriteLine("Order completed.\n\n");
            Console.WriteLine("      Abo Daqa Restaurant _ Bill      ");
            Console.WriteLine("   ================================   ");
            Console.WriteLine($"Customer name: {customer.Name} ");
            Console.WriteLine($"Customer contact: {customer.Contact} ");
            Console.WriteLine("   ================================   ");
            Console.WriteLine("Your order: ");
            foreach (Maincourse item in orderedmaincourse)
            {
                int index = orderedmaincourse.IndexOf(item);
                int quantity = quantities[index];
                double itemTotal = item.Price * quantity;
                finalPrice1 = item.CalculatePrice(itemTotal);
                Console.WriteLine($"{item.Name} - {quantity} x {item.Price:F2} = {itemTotal:F2}");
                Console.WriteLine($"After 10% Discount: {finalPrice1:F2}");
            }
            foreach (Dessert item in ordereddesserts)
            {
                int index = ordereddesserts.IndexOf(item);
                int quantity = quantities[index];
                double itemTotal = item.Price * quantity;
                finalPrice2 = item.CalculatePrice(itemTotal);
                Console.WriteLine($"{item.Name} - {quantity} x {item.Price:F2} = {itemTotal:F2}");
                Console.WriteLine($"After 20% Discount: {finalPrice2:F2}");
            }
            foreach (Drink item in ordereddrinks)
            {
                int index = ordereddrinks.IndexOf(item);
                int quantity = quantities[index];
                double itemTotal = item.Price * quantity;
                finalPrice3 = item.CalculatePrice(itemTotal);
                Console.WriteLine($"{item.Name} - {quantity} x {item.Price:F2} = {itemTotal:F2}");
                Console.WriteLine($"After 5% Discount: {finalPrice3:F2}");
            }
            Console.WriteLine("   ================================   ");
            Console.WriteLine($"Total Price: {finalPrice1 + finalPrice2 + finalPrice3:F2}");
            Console.WriteLine("   ================================   ");
            Console.WriteLine("Thanks for your visit");

        }

    }
    
    abstract class Payment
    {
    }
    class CashPayment : Payment
    {
    }
    class CardPayment : Payment
    {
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
            string name = Console.ReadLine();
            Console.WriteLine($"Welcome, {name}");
            Console.WriteLine("Enter your phone number: ");
            string phone = Console.ReadLine();
            Customer customer = new Customer(name, phone);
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
                if(input == 0)
                {
                    
                    Myorder.PrintBill(customer);

                    break;
                }


            }


        }
    }
}
