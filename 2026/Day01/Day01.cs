namespace adventofcode._2026;

public class Day01 : Day {
    public override void GetFirstPart() {
        string[] lines = Lines;

        var ids = lines.GroupBy(id => id)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Select(g => int.Parse(g.Key));

        int result = ids.Aggregate((a, b) => a * b);

        Console.WriteLine("Part 1: " + result);
    }

    public override void GetSecondPart() {
        string[] lines = Lines;

        var ids = lines.GroupBy(id => id)
            .OrderBy(g => g.Count())
            .Take(3)
            .Select(g => int.Parse(g.Key));

        int result = ids.Aggregate((a, b) => a * b);

        Console.WriteLine("Part 2: " + result);
    }
}
