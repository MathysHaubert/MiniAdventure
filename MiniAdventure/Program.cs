// See https://aka.ms/new-console-template for more information

using MiniAdventure.Models;

internal class Program
{
    static void Main(string[] args)
    {
        Game game = new Game();
        game.Init();
        game.Start();
    }
}