using System;

class Program
{
    static void Main(string[] args)
    {
        Address addresscust1 = new Address("1234 Poughskeepie St", "Walla Walla", "Washington", "USA");
        Customer cust1 = new Customer("Larry Howell", addresscust1);
        cust1.DisplayCustomer();
        Product prod1 = new Product("Flippy Flops", "FLP119");
        Product prod2 = new Product("Checkerboard Handkerchief", "ACH001");
        Order order = new Order();
        order._products.Add(prod1);
        order._products.Add(prod2);
        order.ReturnPackingLabel();
    
    }
}