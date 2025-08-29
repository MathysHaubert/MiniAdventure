namespace MiniAdventure.Interfaces;

public interface IItem
{
    string itemKey { get; }
    
    int weight { get; }
    
}