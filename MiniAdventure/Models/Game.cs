namespace MiniAdventure.Models;

public class Game
{
    private Player _player;
    
    public void Start()
    {
        Prompter.StartAdventure(_player);
    }

    public void Init()
    {
        _player = new Player(Prompter.AskPlayerName());
    }
}