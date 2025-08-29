namespace MiniAdventure.Models;

public class Prompter
{
    public static string AskPlayerName()
    {
        Console.WriteLine("Quel est le nom du joueur ?\n> ");
        return Console.ReadLine() ?? "Bob";
    }

    public static void StartAdventure(Player player)
    {
        Console.WriteLine($"Bienvenue {player.Name}, votre voyage commence !");
    }
}