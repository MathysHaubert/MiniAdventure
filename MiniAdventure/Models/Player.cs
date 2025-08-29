namespace MiniAdventure.Models;

public class Player
{
    public string Name { get; private set; }
    
    private Inventory _inventory { get; set; }

    public Player(string name)
    {
        Name = name;
        _inventory = new Inventory(this);
    }
}