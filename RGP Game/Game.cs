namespace RGP_Game;

public class Game
{
    public static Character[] Characters = new Character[776];
    private static int counter;
    public static void AddCharacter(Character Character)
    {
        
        if (counter == 775)
        {
            Console.WriteLine("You have no space to Create one");
        }
        else
        {
            Characters[counter] = Character;
            counter++;
            Console.WriteLine("Character successfully Created");
        }
    }


    public static void FightTheMonster(string nameH,string nameS)
    {
;
        int HeroHealth = 0;
        int HeroStrength = 0;
        int MonsterHealth = 0;
        int MonsterStrength = 0;
        foreach (var character in Characters)
        {
            if (character != null && character.Name == nameH)
            {
                HeroHealth = character.Health;
                HeroStrength = character.Strength;
                Console.Write($"{nameH} VS");
            }
        }

        foreach ( var character in Characters)
        {
            if (character != null && character.Name == nameS)
            {
                MonsterHealth = character.Health;
                MonsterStrength = character.Strength;
                Console.Write($" {nameS}");
            }
        }
        
        bool isWorking = true;
        Console.WriteLine();

        while (isWorking)
        {
            if(MonsterHealth > 0)  MonsterHealth -= HeroStrength;
            else isWorking = false;
            if(HeroHealth > 0)  HeroHealth -= MonsterStrength;
            else isWorking = false;
        }

        if (MonsterHealth > 0)
        {
            Console.WriteLine($"{nameS} WON");
        }

        if (HeroHealth > 0)
        {
            Console.WriteLine($"{nameH} WON");
        }
        
    }

    public static void SeeCharacterStats(string CharacterName)
    {
        foreach (var character in Characters)
        {
            if (character != null && character.Name == CharacterName)
            {
                Console.WriteLine($"Character Name:{character.Name}, Health: {character.Health}, Strength: {character.Strength}");
            }
        }
    }

    public static void FindTheStrongestCharacter()
    {
        bool IsStrongest = false;
        string CharacterName = "";
        foreach (var character in Characters)
        {
            if(character == null) continue;
            int opponentCounter = 0;
            int count = 0;
            foreach (var opponent in Characters)
            {
                if(opponent == null) continue;
                opponentCounter++;
                if (character == opponent)
                {
                    continue;
                }
                
                
                    int CharacterHealth = character.Health;
                    int CharacerStrength = character.Strength;
                    int OponentHealth = opponent.Health;
                    int OponentStrength = opponent.Strength;
                
                
                while (CharacterHealth > 0 && OponentHealth > 0)
                {
                    CharacterHealth -= OponentStrength;
                    OponentHealth -= CharacerStrength;
                }
                if (CharacterHealth > 0) count++;
            }

            if (count == opponentCounter - 1)
            {
                IsStrongest = true;
                CharacterName = character.Name;
            }
            
            
            


        }
        
        
        if(IsStrongest) Console.WriteLine($"For now {CharacterName} is the Strogest of all");
        else Console.WriteLine($"There is no Strongest Player in Game....");
        
       
    }

    public static void SeeAllCharacters()
    {
        Console.WriteLine("Here are all characters:");
        foreach (var Character in Characters)
        {
            if (Character != null) Console.WriteLine($"Name: {Character.Name},  Health: {Character.Health}, Strength: {Character.Strength} ");
        }
    }
}