namespace RGP_Game;

public abstract class Character
{
    
    
    public string Name{get;set;} 
    public int Health{get;set;}
    public int Strength{get;set;}
    public Character(string name, int health, int strength)
    {
         Name =  name;
        Health = health;
        Strength = strength;
        
    }

    public Character()
    {
        
    }

    
}