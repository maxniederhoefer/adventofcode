namespace adventofcode._2026;

public class Day02 : Day {
    public override void GetFirstPart() {
        string[] lines = Lines;

        var fields = "roygbv";
        var pos = 0;

        foreach (var line in lines) {
            foreach (var nextTarget in line) {
                while (true) {
                    pos++;

                    if (fields[pos % fields.Length] == nextTarget) {
                        break;
                    }
                }
            }
        }

        Console.WriteLine("Part 1: " + pos);
    }

    public override void GetSecondPart() {
        string[] lines = Lines;

        Console.WriteLine("Part 2: ");
    }
}
