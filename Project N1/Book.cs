namespace Project_N1;

public class Book
{
    public Book( string Title, string Author)
    {
        
        this.Title = Title;
        this.Author = Author;
        
    }
    
    public Book(string title,bool  isAbleToBorrow)
    {
        Title = title;
        IsAbleToBorrow = isAbleToBorrow;
    }
    
    public int? Id { get; set; }
    public string? Title { get; set; }
    public string? Author { get; set; }
    public bool? IsAbleToBorrow { get; set; } = true;





}