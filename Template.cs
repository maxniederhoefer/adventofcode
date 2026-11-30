namespace adventofcode;

// Used by "dotnet run -- new <year> <day>" to create new days.
// Namespace and class name are replaced automatically.
public class Template : Day {
    public override void GetFirstPart() {
        string[] lines = Lines;

        Console.WriteLine("Part 1: ");
    }

    public override void GetSecondPart() {
        string[] lines = Lines;

        Console.WriteLine("Part 2: ");
    }
}
