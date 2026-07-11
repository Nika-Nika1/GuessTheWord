namespace Project_N2;

public class Warehouse
{
    static Product[] products { get; set; } = new Product[776];

    private static int counter { get; set; }

    public static void  AddProduct(Product product)
    {
        if (counter > 775)
        {
            Console.WriteLine("Warehouse is full");
        }
        else
        {
            products[counter] = product;
            counter++;
        }

    }

    public static void RemoveProduct(int id)
    {
        for (var i = 0; i < products.Length; i++)
        {
            if (products[i] != null &&  products[i].Id == id)
            {
                Console.WriteLine("Removing product " + products[i].Name);
                products[i] = null;
            }else if(products[i] != null && products[i].Id != id) Console.WriteLine("There is no Product with id: " + id);
        }
        
    }

    public static void ShowProucts()
    {
        int counter = 0;
        foreach (var product in products)
        {
            if(product != null)
            {
                counter++;
                Console.WriteLine(product.Name);
            }
        }
        if(counter == 0) Console.WriteLine("There is no product to show..");
    }


    public static void SearchProduct(string search)
    {
        bool Contains = false;
        foreach (var product in products)
        {
            if (product != null)
            {
                if(product.Name.ToLower().Contains(search.ToLower())) Contains = true;
                
                if(Contains) Console.WriteLine(product.Name);
                else Console.WriteLine("There is no product named " + search);
            }
        }
    }


    public static void IncreaseStock(int id,int quantity)
    {
        foreach (var product in products)
        {
            if (product != null)
            {
                if (product.Id == id)
                {
                    product.Quantity += quantity;
                    Console.WriteLine($"For now {product.Name}'s quantity is {product.Quantity}");
                }else Console.WriteLine("There is no product with id: " + id);
                
                
            }
        }

       
    }
    
    
    
    public static void DicreaseStock(int id,int quantity)
    {
        foreach (var product in products)
        {
            if (product != null)
            {
                if (product.Id == id)
                {
                    if(product.Quantity > quantity) product.Quantity -= quantity;
                    Console.WriteLine($"For now {product.Name}'s quantity is {product.Quantity}");
                }else Console.WriteLine("There is no product with id: " + id);

                
            }
        }
    }

    public static void GetMostExpensiveProuct()
    {
        double sum = 0;
        int counter = 0;
        foreach (var product in products)
        {
            if (product != null)
            {
                counter++;
                if (product.Price > sum) sum = product.Price;
                
            }
        }

        if (counter > 0)
        {
            foreach (var product in products)
            {
                if(product != null && product.Price == sum) Console.WriteLine("For now " + product.Name + " is the Most expensive product ");
            }
        }else Console.WriteLine("There is no product..");
      
}
    
    
    public static void GetMostCheapestProuct()
    {
        double sum = double.MaxValue;
        int counter = 0;
        foreach (var product in products)
        {
            if (product != null)
            {
                counter++;
                if (product.Price < sum) sum = product.Price;
                
            }
        }

        if (counter > 0)
        {
            foreach (var product in products)
            {
                if(product != null && product.Price == sum) Console.WriteLine("For now " + product.Name + " is the Cheapest product ");
            }
        }else Console.WriteLine("There is no product..");
        
        
    }
    
    public static void GetAveragePrice()
    {
        int counter = 0;
        double sum = 0;
        foreach (var product in products)
        {
            
            if (product != null)
            {
                counter++;
                sum += product.Price;
            }
        }
        if(counter > 0) Console.WriteLine($"Avarage price for now is {sum}");
        else Console.WriteLine("There Is No Product To get Average Price");
    }


    public static void FindProuctById(int id)
    {
        foreach (var product in products)
        {
            if (product != null && product.Id == id) Console.WriteLine("Name: "+product.Name + ",Price: " +product.Price +",Quantity: "+product.Quantity);
            
                
            
        }
    }
    
    public static void FindProductByName(string name)
    {
        foreach (var product in products)
        {
            if (product != null && product.Name == name) Console.WriteLine("Name: "+product.Name + " Price: " +product.Price +" Quantity: "+product.Quantity);
            
                
            
        }
    }
}