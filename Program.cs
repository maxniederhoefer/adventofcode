using System.Reflection;

namespace adventofcode;

internal class Program {
    /// <summary>
    /// Usage:
    ///   (no args)      -> runs the latest day of the latest year
    ///   2024 3         -> runs 2024/Day03
    ///   2024           -> runs the latest day of 2024
    /// </summary>
    static void Main(string[] args) {
        var day = GetDayInstance(args);
        day.GetFirstPart();
        day.GetSecondPart();
    }

    static Day GetDayInstance(string[] args) {
        var workingDir = Environment.CurrentDirectory;
        string projectDir = Directory.GetParent(workingDir)!.Parent!.Parent!.FullName;

        string year = args.Length > 0 && !string.IsNullOrWhiteSpace(args[0])
            ? args[0].Trim()
            : GetHighestYear(projectDir);

        string dayDirectory = args.Length > 1 && !string.IsNullOrWhiteSpace(args[1])
            ? $"Day{int.Parse(args[1].Trim()):00}"
            : GetHighestDay(projectDir, year);

        if (!Directory.Exists(Path.Combine(projectDir, year, dayDirectory))) {
            throw new Exception($"Directory {year}/{dayDirectory} not found");
        }

        Console.WriteLine($"Running {year}/{dayDirectory}");

        InputLoader.EnsureInput(projectDir, year, dayDirectory);

        // Match the full name, because class names like "Day01" exist in several years
        string fullName = $"adventofcode._{year}.{dayDirectory}";
        Type dayType = Assembly.GetExecutingAssembly().GetType(fullName)
            ?? throw new Exception($"Day class {fullName} not found in assembly");

        var day = (Day)Activator.CreateInstance(dayType)!;
        day.InputPath = Path.Combine(projectDir, year, dayDirectory, "input.txt");
        return day;
    }

    static string GetHighestYear(string projectDir) {
        return Directory.GetDirectories(projectDir)
            .Select(Path.GetFileName)
            .Where(name => int.TryParse(name, out _))
            .OrderByDescending(name => int.Parse(name!))
            .FirstOrDefault() ?? throw new Exception("No valid year directories found");
    }

    static string GetHighestDay(string projectDir, string year) {
        string yearDirectoryPath = Path.Combine(projectDir, year);
        if (!Directory.Exists(yearDirectoryPath)) {
            throw new Exception($"Year directory {year} not found");
        }

        return Directory.GetDirectories(yearDirectoryPath, "Day*")
            .Select(Path.GetFileName)
            .Where(name => int.TryParse(name![3..], out _))
            .OrderByDescending(name => int.Parse(name![3..]))
            .FirstOrDefault() ?? throw new Exception($"No valid Day directories found in {year}");
    }
}
