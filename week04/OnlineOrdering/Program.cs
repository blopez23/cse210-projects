using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("742 Evergreen Terrace", "Springfield", "OR", "USA");
        Customer customer1 = new Customer("Hanna Miller", address1);
        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Wireless Mouse", "VM-101", 24.99, 1));
        order1.AddProduct(new Product("USB-C Charging Cable", "UC-204", 9.50,2));
        order1.AddProduct(new Product("Laptop Stand", "LS-305", 32.00, 1));

        Address address2 = new Address("Av.Luis Donaldo Colosio", "Hermosillo", "Sonora", "Mexico");
        Customer customer2 = new Customer("Carlos Mendoza", address2);
        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Stainless Steel Water Bottle", "WB-421", 18.00, 2));
        order2.AddProduct(new Product("Canvas Backpack", "BC-764", 45.00, 1));
        

        Console.WriteLine("==================================");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine();
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine();
        Console.WriteLine($"Total Price: ${order1.CalculateTotalPrice():F2}");
        Console.WriteLine("==================================");

        Console.WriteLine("==================================");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine();
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine();
        Console.WriteLine($"Total Price: ${order2.CalculateTotalPrice():F2}");
        Console.WriteLine("==================================");
    }
}