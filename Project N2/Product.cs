namespace Project_N2;

public class Product : Item
{


    public Product(string name,double price,int quantity,int id)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
        Id = id;
    }
    public override void showInfo()
    {
        Console.WriteLine($"Name: {this.Name},Price: {this.Price},Id: {this.Id},Quantity: {this.Quantity}");
    }
    
    public int Quantity { get; set; }

    public void StockIncrease(int Id,int amount)
    {
        Quantity++;
    }

    public void DecreaseStock()
    {
        Quantity--;
    }
}