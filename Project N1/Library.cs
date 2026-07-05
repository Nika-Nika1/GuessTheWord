using System;

namespace Project_N1;

public class Library
{
    public Book[] Books { get; set; } = new Book[776];
    private int counter = 0;

    public void AddBook(string title, string author)
    {
        if (counter > 775)
        {
            Console.WriteLine("Library is full!");
        }
        Books[counter] = new Book(title, author);
        counter++;
  
    }

    public void ShowAllBooks()
    {
        int counter = 0;
        foreach (var book in Books)
        {
            if (book != null)
            {
                counter++;
            }
        }
        Console.WriteLine($"Currently in Library there is {counter} books");
        foreach (var book in Books)
        {
            if (book != null)
            {
                Console.WriteLine(book.Title+" By "+book.Author);
            }
            
            
        }
        
    }

    public void SearchBook()
    {
        string filterWord = Console.ReadLine();
        bool found = false;
        if (string.IsNullOrWhiteSpace(filterWord) == false && filterWord != " ")
        {
            foreach (var book in Books)
            {
                if (book != null)
                {
                
                
                    if (book.Title.ToLower().Contains(filterWord.ToLower()))
                    {
                        found = true;
                        Console.WriteLine(book.Title);
                    }
                
               
                }
           
            }
            if(!found){
                Console.WriteLine("book not found");
                
            }
        }
        else
        {
            Console.WriteLine("Please enter a search term");
        }
        
    }



    public void BorrowBook(string title)
    {
        foreach (var book in Books)
        {
            if (book != null)
            {
                if (book.IsAbleToBorrow == true && book.Title == title)
                {
                    Console.WriteLine("Borrowed " + book.Title);
                    book.IsAbleToBorrow = false;
                }
                else if(book.IsAbleToBorrow == false && book.Title == title)
                {
                    Console.WriteLine(  book.Title+" book is arleady borrowed by someone");
                }
            }
        }
        
    }


    public void ReturnBook(string title)
    {
        foreach (var book in Books)
        {
            if (book != null)
            {
                if (book.IsAbleToBorrow == false && book.Title == title)
                {
                    Console.WriteLine("Returned " + book.Title);
                    book.IsAbleToBorrow = true;
                }
                else if(book.IsAbleToBorrow == true && book.Title == title)
                {
                    Console.WriteLine(  "You have not taked anything from us, what are you returning?");
                }
            }
        }
    }
}

