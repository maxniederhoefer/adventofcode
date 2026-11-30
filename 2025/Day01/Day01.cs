namespace adventofcode._2025;

public class Day01 : Day {
    public override void GetFirstPart() {
        string[] rotations = File.ReadAllLines(InputPath);

        int position = 50;
        int count = 0;

        foreach (string rotation in rotations) {
            char direction = rotation[0];
            int point = int.Parse(rotation[1..]);

            if (direction == 'L') {
                position = (position - point) % 100;
                if (position < 0) position += 100;
            } else if (direction == 'R') {
                position = (position + point) % 100;
            }

            if (position == 0) count++;
        }

        Console.WriteLine("Part 1: " + count);
    }

    public override void GetSecondPart() {
        string[] rotations = File.ReadAllLines(InputPath);

        int position = 50;
        int count = 0;

        foreach (string rotation in rotations) {
            char direction = rotation[0];
            int point = int.Parse(rotation[1..]);

            int dir = direction == 'L' ? -1 : 1;

            for (int i = 1; i <= point; i++) {
                position = (position + dir) % 100;
                if (position < 0) position += 100;

                if (position == 0) count++;
            }
        }

        Console.WriteLine("Part 2: " + count);
    }
}

