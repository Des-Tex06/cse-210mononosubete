public class Order
{
    public List<Product> _products = new List<Product>();
    

    public void ReturnPackingLabel()
    {
        Console.WriteLine("Products purchased: ");
        foreach (Product product in _products)
        {
            product.DisplayProduct();
        }
    }

    public void ReturnShippingLabel()
    {
    
    }

    public void GetTotalPrice()
    {
        
    }
}