namespace adventofcode._2021;

public class Day01 : Day {

    public override void GetFirstPart() {
        string[] lines = File.ReadAllLines(InputPath);
        int result = 0;

        for (int i = 1; i < lines.Length; i++) {
            int prevNum = int.Parse(lines[i - 1]);
            int num = int.Parse(lines[i]);

            if (prevNum < num) result += 1;
        }
        Console.WriteLine(result);
    }

    public override void GetSecondPart() {
        throw new NotImplementedException();
    }
}
