using System;
using Project_N2;

bool StillWorking = true;

while (StillWorking)
{
    Console.WriteLine("1. Add Product");
    Console.WriteLine("2. Remove Product");
    Console.WriteLine("3. Show All Products");
    Console.WriteLine("4. Search Product");
    Console.WriteLine("5. Increase Stock");
    Console.WriteLine("6. Decrease Stock");
    Console.WriteLine("7. Find Most Expensive Product");
    Console.WriteLine("8. Find Cheapest Product");
    Console.WriteLine("9. Calculate Average Price");
    Console.WriteLine("10. Find Product By Id");
    Console.WriteLine("11. Find Product By Name");
    Console.WriteLine("12. Exit");

    bool choiceIsValid = int.TryParse(Console.ReadLine(), out int choice);
    if (choiceIsValid)
    {
        switch (choice)
        {
            case 1:
                Console.WriteLine("Enter Name:");
                string name = Console.ReadLine();
                Console.WriteLine("Enter Price:");
                bool IsValidPrice = int.TryParse(Console.ReadLine(), out int price);
                Console.WriteLine("Enter Quantity:");
                bool IsValidQuantity = int.TryParse(Console.ReadLine(), out int quantity);
                Console.WriteLine("Enter Id:");
                bool IsValidId = int.TryParse(Console.ReadLine(), out int idForAdd);
                var product = new Product(name, price, quantity, idForAdd);
                if (IsValidPrice && IsValidQuantity && IsValidId) Warehouse.AddProduct(product);
                else Console.WriteLine("some information of yours is Invalid");
                break;
            case 2:
                Console.WriteLine("Enter Id:");
                bool IdISValid = int.TryParse(Console.ReadLine(), out int idForRemove);
                if (IdISValid) Warehouse.RemoveProduct(idForRemove);
                break;
            case 3:
                Console.WriteLine("Here Are All Products:");
                Warehouse.ShowProucts();
                break;
            case 4:
                Console.WriteLine("Search:");
                string search = Console.ReadLine();
                Warehouse.SearchProduct(search);
                break;
            case 5:
                Console.WriteLine("Enter Id of that Prouct you want to increase stock");
                bool isIdValidForId = int.TryParse(Console.ReadLine(), out int idForI);
                Console.WriteLine("by how much do you want to increase stock?");
                bool isValidQuantityForI = int.TryParse(Console.ReadLine(), out int idForincrease);
                if (isIdValidForId && isValidQuantityForI) Warehouse.IncreaseStock(idForI, idForincrease);
                break;
            case 6:
                Console.WriteLine("Enter Id of that Prouct you want to dicrease stock");
                bool isIdValid = int.TryParse(Console.ReadLine(), out int idForI2);
                Console.WriteLine("by how much do you want to dicrease stock?");
                bool isValidQuantity = int.TryParse(Console.ReadLine(), out int idFordicrease);
                if (isIdValid && isValidQuantity) Warehouse.DicreaseStock(idForI2, idFordicrease);
                break;
            
            case 7:
                Warehouse.GetMostExpensiveProuct();
                break;
            case 8:
                Warehouse.GetMostCheapestProuct();
                break;
            case 9:
                Warehouse.GetAveragePrice();
                break;
            case 10:
                Console.WriteLine("Enter Product's Id");
                bool idIsValid = int.TryParse(Console.ReadLine(), out int idforFinding);
                if(idIsValid) Warehouse.FindProuctById(idforFinding);
                break;
            case 11:
                Console.WriteLine("Enter Product's name:");
                Warehouse.FindProductByName(Console.ReadLine());    
                break;
            case 12:
                return;
            
        }
    }
}
