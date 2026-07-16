using RGP_Game;

Console.WriteLine("Hello, World!");

bool isWorking = true;


while (isWorking)
{
    Console.WriteLine("1. Create a Hero");
    Console.WriteLine("2. Create a Monster");
    Console.WriteLine("3. Fight the Monster");
    Console.WriteLine("4. See Character stats");
    Console.WriteLine("5. Find the Strongest Character");
    Console.WriteLine("7. See All Characters");
    Console.WriteLine("8. Exit");

    bool ChoiceIsValid =  int.TryParse(Console.ReadLine(), out int choice);
    if (ChoiceIsValid)
    {
        switch (choice)
        {
        case 1:
            Console.WriteLine("Enter Hero Name:");
        string Name = Console.ReadLine();
            Console.WriteLine("Enter Hero Health:");
        bool HealthIsValid = int.TryParse(Console.ReadLine(), out int Health);
            Console.WriteLine("Enter Hero Strength:");
        bool StrenghtIsValid = int.TryParse(Console.ReadLine(), out int Strenght);
        if (((Name == "Warrior") || (Name == "Archer") || (Name == "Mage")) && (HealthIsValid && Health > 0) &&
            (StrenghtIsValid))
        {
            Character character = new Hero(Name, Health, Strenght);
            Game.AddCharacter(character);
        }
        else
        {
            Console.WriteLine("Invalid Input");
        }
            break;
        
        case 2:
            Console.WriteLine("Enter Monster Name:");
            string NameM = Console.ReadLine();
            Console.WriteLine("Enter Monster Health:");
            bool HealthIsValidM = int.TryParse(Console.ReadLine(), out int HealthM);
            Console.WriteLine("Enter Monster Strength:");
            bool StrenghtIsValidM = int.TryParse(Console.ReadLine(), out int StrenghtM);
            if (((NameM == "Goblin") || (NameM == "Orc") || (NameM == "Dragon")) && (HealthIsValidM && HealthM > 0) &&
                (StrenghtIsValidM))
            {
                Character character = new Monster(NameM, HealthM, StrenghtM);
                Game.AddCharacter(character);
            }
            else
            {
                Console.WriteLine("Invalid Input");
            }
            break;
        case 3:
            Console.WriteLine("Enter Monster Name:");
            string nameS =Console.ReadLine();
            Console.WriteLine("Enter Hero Name:");
            string nameH = Console.ReadLine();
            Game.FightTheMonster(nameH,nameS);
            break;
        case 4:
            Console.WriteLine("Enter Character Name:");
            string name = Console.ReadLine();
            Game.SeeCharacterStats(name);
            break;
        case 5:
            Game.FindTheStrongestCharacter();
            break;
        case 7 :
            Game.SeeAllCharacters();
            break;
        
        case 8 :
        return;
        }
  


    }
    else
    {
        Console.WriteLine("Invalid Input");
    }
    
}