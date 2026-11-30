using System.Reflection;

namespace adventofcode;

internal class Program {
    /// <summary>
    /// Usage:
    ///   (no args)        -> runs the latest day of the latest year
    ///   2024 3           -> runs 2024/Day03
    ///   2024             -> runs the latest day of 2024
    ///   new 2025 3       -> creates 2025/Day03/Day03.cs from Template.cs and downloads the input
    /// </summary>
    static void Main(string[] args) {
        string projectDir = GetProjectDir();

        if (args.Length > 0 && args[0] == "new") {
            CreateDay(projectDir, args[1..]);
            return;
        }

        var day = GetDayInstance(projectDir, args);
        day.GetFirstPart();
        day.GetSecondPart();
    }

    static string GetProjectDir() {
        return Directory.GetParent(Environment.CurrentDirectory)!.Parent!.Parent!.FullName;
    }

    static Day GetDayInstance(string projectDir, string[] args) {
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

    static void CreateDay(string projectDir, string[] args) {
        if (args.Length < 2 || string.IsNullOrWhiteSpace(args[0]) || string.IsNullOrWhiteSpace(args[1])) {
            throw new Exception("Usage: new <year> <day>");
        }

        string year = args[0].Trim();
        string dayName = $"Day{int.Parse(args[1].Trim()):00}";
        string dayDir = Path.Combine(projectDir, year, dayName);
        string dayFile = Path.Combine(dayDir, $"{dayName}.cs");

        if (File.Exists(dayFile)) {
            Console.WriteLine($"{dayFile} already exists");
        } else {
            string template = File.ReadAllText(Path.Combine(projectDir, "Template.cs"));
            string code = template
                .Replace("namespace adventofcode;", $"namespace adventofcode._{year};")
                .Replace("class Template", $"class {dayName}");
            // Drop the template's own comment lines
            code = string.Join('\n', code.Split('\n').Where(l => !l.TrimStart().StartsWith("//")));

            Directory.CreateDirectory(dayDir);
            File.WriteAllText(dayFile, code);
            Console.WriteLine($"Created {dayFile}");
        }

        try {
            InputLoader.EnsureInput(projectDir, year, dayName);
        } catch (Exception e) {
            Console.WriteLine(e.Message);
        }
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
