using System;

namespace AdventureGame;

public class MapCommand : ICommand
{
    public string Verb => ICommand.MAP;

    public bool HasValidArguments(string[] words, out string message)
    {
        if (words.Length != 1)
        {
            message = "Use MAP without arguments.";
            return false;
        }

        message = string.Empty;
        return true;
    }

    public void Execute(Player player, string target)
    {
        Console.WriteLine();
        Console.WriteLine("========== DUNGEON MAP ==========");
        Console.WriteLine();
        Console.WriteLine("              [Archive]");
        Console.WriteLine("                  |");
        Console.WriteLine("                  |       [Workshop]---[Inner Hall]");
        Console.WriteLine("                  |           :");
        Console.WriteLine("[Entrance]---[Gallery]---[Storage]");
        Console.WriteLine();
        Console.WriteLine("Current location: " + player.CurrentRoom.Name);
        Console.WriteLine();
        Console.WriteLine("=================================");
    }

    public string DescribeInterruptedAttempt()
    {
        return "You attempt to read the map.";
    }
}