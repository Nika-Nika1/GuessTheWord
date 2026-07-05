using System;
using Project_N1;

bool isRunning = true;
var library = new Library();

while (isRunning)
{
    Console.WriteLine("Choose One Of Those");
    Console.WriteLine("1. Add Book");
    Console.WriteLine("2. Show All Books");
    Console.WriteLine("3. Search Book");
    Console.WriteLine("4. Borrow Book");
    Console.WriteLine("5. Return Book");
    Console.WriteLine("0. Exit");
    
    bool ChoiceIsValid = int.TryParse(Console.ReadLine(), out int choice);
    if (ChoiceIsValid)
    { 
        switch (choice)
        {
            case 0:
                return;
            case 1:
                Console.WriteLine("Enter Book Title and  Author");
                string Title = Console.ReadLine();
                string Author = Console.ReadLine();
                library.AddBook(Title,Author);
                break;
            case 2:
                library.ShowAllBooks();
                break;
            case 3:
                Console.WriteLine("Search Book");
                library.SearchBook();
                break;
            case 4:
                Console.WriteLine("Enter Book Title");
               string titleForBorrow = Console.ReadLine();
                library.BorrowBook(titleForBorrow);
                break;
            case 5:
                Console.WriteLine("Enter Book Title");
                string titleForReturn = Console.ReadLine();
                library.ReturnBook(titleForReturn);
                break;
           
                
     
            default:
                Console.WriteLine("Out Of Range");
                break;
        }
    }
    else
    {
        Console.WriteLine("Chose By Numbers >__<");
    }
}