namespace adventofcode._2024;

public class Day11 : Day {

    public override void GetFirstPart() {
        string stones = new(File.ReadAllText(InputPath).Trim());
        int blinks = 25;

        for (int i = 0; i < blinks; i++) {
            stones = Blinks(stones);
        }

        Console.WriteLine("Part 1: " + stones.Split(' ').Length);
    }

    public override void GetSecondPart() {
        throw new NotImplementedException();
    }

    public string Blinks(string stones) {
        List<string> newStones = new();

        foreach (var stone in stones.Split(' ')) {
            if (stone == "0") {
                newStones.Add("1");
            } else if (stone.Length % 2 == 0) {
                int mid = stone.Length / 2;
                string left = stone.Substring(0, mid).TrimStart('0');
                string right = stone.Substring(mid).TrimStart('0');
                newStones.Add(string.IsNullOrWhiteSpace(left) ? "0" : left);
                newStones.Add(string.IsNullOrWhiteSpace(right) ? "0" : right);
            } else {
                long num = long.Parse(stone);
                newStones.Add((num * 2024).ToString());
            }
        }

        return string.Join(" ", newStones);
    }
}

