namespace Project_N2;

public abstract class Item
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price{ get; set; }

    public abstract void showInfo();
}