using System.Net.Sockets;
string[] words = ["gela","computer","human","animal","programming","youtube","instagram","house", "smile", "planet", "bridge", "orange", "forest", "rocket", "computer", "elephant", "keyboard", "mountain", "adventure"];
var random = new Random().Next(0,words.Length-1);
string word = words[random];
int countTryes = 6;
for (var i = 0; i < word.Length; i++)
{
    Console.Write("_");
}
Console.WriteLine();
while (countTryes > 0)
{
    
    string guess = Console.ReadLine();
    Console.WriteLine("--------------");
    for (var i = 0; i < guess.Length; i++)
    {
        if (guess.Length == word.Length)
        {
            
            char letter= guess[i];
            if (word[i] == letter)
            {
                Console.Write(letter);
            }
            else
            {
                Console.Write("_");
            }
        }
        
        
            
        

    }

    if (guess.Length != word.Length)
    {
        Console.Write($"GUESS WORD MUST CONTAIN {word.Length} CHARACTERS");
    }
    Console.WriteLine();
    if (word == guess)
    {
        Console.WriteLine("You won");
        return;
    }
    
    
    countTryes--;
    
}
if (countTryes == 0)
{
    Console.WriteLine("You Failed");
    Console.WriteLine($"The word was {word}");
}



/*bool guessIsvalid = char.TryParse(Console.ReadLine(), out char guess);
if (guessIsvalid)
{
    for (var i = 0; i < word.Length; i++)
    {
        
            
        if (word[i] == guess)
        {
            Console.Write(guess);
        }
        else
        {
            Console.Write("_");
        }
    }
    Console.WriteLine();
    
    
    
    countTryes--;
}*/