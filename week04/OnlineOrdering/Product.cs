public class Product
{
    private string _productName;
    private string _productId;
    private int _price;
    private int _quantity;

    public Product(string productName, string productId)
    {
        _productName = productName;
        _productId = productId;
    }
    public string GetProductName()
    {
        return _productName;
    }
    public void SetProductName(string productName)
    {
        _productName = productName;
    }
    public string GetProductId()
    {
        return _productId;
    }
    public void SetProductId(string productId)
    {
        _productId = productId;
    }

    public int GetPrice()
    {
        return _price;
    }

    public void SetPrice(int price)
    {
        _price = price;
    }

    public int GetQuantity()
    {
        return _quantity;
    }

    public void SetQuantity(int quantity)
    {
        _quantity = quantity;
    }

    public int ReturnCost()
    {
        int cost = _price * _quantity;
        return cost;
    }

    public void DisplayProduct()
    {
        Console.WriteLine($"Product: {_productName}");
        Console.WriteLine($"ID: {_productId}");
    }
}