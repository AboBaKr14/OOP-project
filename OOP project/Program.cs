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
        public abstract double CalculatePrice(List<MenuItem> items);
        


    }
    class Maincourse : MenuItem
    {
        public override double CalculatePrice(List<MenuItem> items)
        {
            double total = 0;
            double discount = 0.1; // 10% discount
            foreach (MenuItem item in items)
            {
                total += item.Price;
            }
            double finalPrice = total - (total * discount);
            return finalPrice;
        }
        public Maincourse(string name, double price) : base(name, price )
        {

        }
    }
    class Dessert : MenuItem
    {
        public override double CalculatePrice(List<MenuItem> items)
        {
            double total = 0;
            double discount = 0.2; // 20% discount
            foreach (MenuItem item in items)
            {
                total += item.Price;
            }
            double finalPrice = total - (total * discount);
            return finalPrice;
        }
        public Dessert(string name, double price) : base(name, price)
        {
        }
    }
    class Drink : MenuItem
    {
        public override double CalculatePrice(List<MenuItem> items)
        {
            double total = 0;
            double discount = 0.05; // 5% discount
            foreach (MenuItem item in items)
            {
                total += item.Price;
            }
            double finalPrice = total - (total * discount);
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
        private List<MenuItem> orderedmaincourse = new List<MenuItem>();
        private List<MenuItem> ordereddesserts = new List<MenuItem>();
        private List<MenuItem> ordereddrinks = new List<MenuItem>();
        private List<MenuItem> quantity = new List<MenuItem>();
        private string orderStatus = "Pending";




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
            Console.WriteLine("Welcome to Abo Daqa Restaurant!");
            Console.WriteLine("Menu: ");
            Console.WriteLine(" ");
            Console.WriteLine("main courses");
            

            foreach (MenuItem item in maincourse)
            {
                Console.WriteLine($"{item.Id} - {item.Name} - {item.Price:F2}");
            }
            Console.WriteLine(" ");
            Console.WriteLine("desserts");
            foreach (MenuItem item in desserts)
            {
                Console.WriteLine($"{item.Id} - {item.Name} - {item.Price:F2}");
            }
            Console.WriteLine(" ");
            Console.WriteLine("drinks");
            foreach (MenuItem item in drinks)
            {
                Console.WriteLine($"{item.Id} - {item.Name} - {item.Price:F2}");
            }
            Console.WriteLine("What would you like to order?");
            while (true)
            {
                Console.WriteLine("Enter the item ID to order (or type 'done' to finish):");
                string input = Console.ReadLine();
                if (input.ToLower() == "done")
                {

                    break;
                }
                if (int.TryParse(input, out int itemId))
                {
                    MenuItem selectedItem = maincourse.Concat(desserts).Concat(drinks).FirstOrDefault(item => item.Id == itemId);
                    if (selectedItem != null)
                    {
                        Console.WriteLine($"You ordered: {selectedItem.Name} - {selectedItem.Price:F2}");
                    }
                    else
                    {
                        Console.WriteLine("Invalid item ID. Please try again.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid item ID or 'done'.");
                }
            }


        }
    }
}
