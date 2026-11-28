using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address(
            "100 Main Street", "Boston", "MA", "USA");

        Customer customer1 = new Customer("John Smith", address1);

        Product product1 = new Product("Notebook", "P01", 10, 2);
        Product product2 = new Product("Pen", "P02", 3, 5);

        Order order1 = new Order(customer1);

        order1.AddProduct(product1);
        order1.AddProduct(product2);


        Address address2 = new Address(
            "200 Atlantic Avenue", "Rio de Janeiro", "RJ", "Brazil");

        Customer customer2 = new Customer("Maria Silva", address2);

        Product product3 = new Product("Backpack", "P03", 30, 1);
        Product product4 = new Product("Pencil", "P04", 2, 5);

        Order order2 = new Order(customer2);

        order2.AddProduct(product3);
        order2.AddProduct(product4);

                Console.WriteLine("ORDER 1");
        Console.WriteLine();

        Console.WriteLine("Packing Label:");
        Console.WriteLine(order1.GetPackingLabel());

        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order1.GetShippingLabel());

        Console.WriteLine($"Total Price: ${order1.GetTotalCost():F2}");

        Console.WriteLine();
        Console.WriteLine("------------------------------");
        Console.WriteLine();

        Console.WriteLine("ORDER 2");
        Console.WriteLine();

        Console.WriteLine("Packing Label:");
        Console.WriteLine(order2.GetPackingLabel());

        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order2.GetShippingLabel());

        Console.WriteLine($"Total Price: ${order2.GetTotalCost():F2}");
    }
}