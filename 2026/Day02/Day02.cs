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

        var fields = "roygbv";
        var pos = 0;

        foreach (var line in lines) {
            var remaining = line.ToList();

            while (remaining.Count > 0) {
                char bestTarget = ' ';
                var bestDistance = -1;

                foreach (var target in remaining.Distinct()) {
                    var distance = 1;

                    while (fields[(pos + distance) % fields.Length] != target) {
                        distance++;
                    }

                    if (distance > bestDistance) {
                        bestDistance = distance;
                        bestTarget = target;
                    }
                }

                pos += bestDistance;

                remaining.Remove(bestTarget);
            }
        }

        Console.WriteLine("Part 2: " + pos);
    }
}
