namespace adventofcode._2026;

public class Day03 : Day {
    public override void GetFirstPart() {
        string[] lines = Lines;

        var rows = lines.Length;
        var cols = lines[0].Length;

        List<(int row, int col)> trees = new();
        HashSet<string> squares = new();

        // Alle Bäume
        for (int row = 0; row < rows; row++) {
            for (int col = 0; col < cols; col++) {
                if (lines[row][col] == '#') {
                    trees.Add((row,col));
                }
            }
        }

        // Baum mit Baum vergleichen
        for (int i = 0; i < trees.Count; i++) {
            for (int j = i + 1; j < trees.Count; j++) {
                int row1 = trees[i].row;
                int col1 = trees[i].col;

                int row2 = trees[j].row;
                int col2 = trees[j].col;

                int rowDistance = row2 - row1;
                int colDistance = col2 - col1;

                if (rowDistance != colDistance) continue;

                int row3 = row1;
                int col3 = col2;

                int row4 = row2;
                int col4 = col1;

                if (trees.Contains((row3,col3)) && trees.Contains((row4,col4))) {
                    var ecken = new[] {
                        (row1, col1),
                        (row2, col2),
                        (row3, col3),
                        (row4, col4)
                    };

                    Array.Sort(ecken);
                    string square = "";

                    foreach (var ecke in ecken) {
                        square += $"{ecke.Item1},{ecke.Item2};";
                    }

                    squares.Add(square);
                }
            }
        }

        Console.WriteLine("Part 1: " + squares.Count);
    }

    public override void GetSecondPart() {
        string[] lines = Lines;

        Console.WriteLine("Part 2: ");
    }
}
