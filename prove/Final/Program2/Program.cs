using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address(
            "123 Main Street",
            "Rexburg",
            "Idaho",
            "USA"
        );

        Customer customer1 = new Customer("Alex Smith", address1);

        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Notebook", "N101", 4.50m, 2));
        order1.AddProduct(new Product("Pencils", "P202", 2.00m, 3));
        order1.AddProduct(new Product("Backpack", "B303", 25.00m, 1));


        Address address2 = new Address(
            "45 Maple Avenue",
            "Toronto",
            "Ontario",
            "Canada"
        );

        Customer customer2 = new Customer("Jamie Brown", address2);

        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Water Bottle", "W404", 12.00m, 2));
        order2.AddProduct(new Product("Lunch Box", "L505", 15.00m, 1));


        Console.WriteLine("========== ORDER 1 ==========");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order1.GetTotalCost():F2}");

        Console.WriteLine("\n========== ORDER 2 ==========");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order2.GetTotalCost():F2}");
    }
}
