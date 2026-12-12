using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class MapCommandTests
{
    [Fact]
    public void MapCommand_ValidatesArguments()
    {
        ICommand command = new MapCommand();

        Assert.Equal(ICommand.MAP, command.Verb);
        Assert.True(command.HasValidArguments(
            new[] { "MAP" }, out _));
        Assert.False(command.HasValidArguments(
            new[] { "MAP", "NORTH" }, out _));
    }

    [Fact]
    public void MapCommand_DisplaysDungeonAndCurrentLocation()
    {
        Room entrance = new Room("Entrance", "Starting room.");
        Room gallery = new Room("Gallery", "A gallery.");

        entrance.Connect(Room.EAST, gallery);

        Player player = new Player(entrance);
        ICommand command = new MapCommand();

        string before = Capture(() => command.Execute(player, ""));

        Assert.Contains("DUNGEON MAP", before);
        Assert.Contains("[Entrance]", before);
        Assert.Contains("[Gallery]", before);
        Assert.Contains("[Archive]", before);
        Assert.Contains("[Storage]", before);
        Assert.Contains("[Workshop]", before);
        Assert.Contains("[Inner Hall]", before);
        Assert.Contains("Current location: Entrance", before);

        Assert.True(player.TryMove(Room.EAST, out _));

        string after = Capture(() => command.Execute(player, ""));

        Assert.Contains("Current location: Gallery", after);
    }

    private static string Capture(Action action)
    {
        TextWriter original = Console.Out;
        using StringWriter output = new StringWriter();

        try
        {
            Console.SetOut(output);
            action();
        }
        finally
        {
            Console.SetOut(original);
        }

        return output.ToString();
    }
}