using System.Net;

namespace adventofcode;

/// <summary>
/// Downloads the puzzle input from adventofcode.com into {year}/DayXX/input.txt if it does not exist yet.
/// The session token is read from the AOC_SESSION environment variable or from the file ".aoc-session"
/// in the project root (gitignored).
/// </summary>
internal static class InputLoader {
    const string SessionFileName = ".aoc-session";

    public static void EnsureInput(string projectDir, string year, string dayDirectory) {
        string inputPath = Path.Combine(projectDir, year, dayDirectory, "input.txt");
        if (File.Exists(inputPath)) {
            return;
        }

        string? session = GetSessionToken(projectDir);
        if (string.IsNullOrWhiteSpace(session)) {
            Console.WriteLine($"No input.txt found and no session token available. " +
                $"Put your adventofcode.com session cookie into '{Path.Combine(projectDir, SessionFileName)}' " +
                $"or set the AOC_SESSION environment variable.");
            return;
        }

        int day = int.Parse(dayDirectory[3..]);
        string url = $"https://adventofcode.com/{year}/day/{day}/input";

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Cookie", $"session={session}");
        client.DefaultRequestHeaders.UserAgent.ParseAdd("adventofcode-csharp-input-loader");

        Console.WriteLine($"Downloading input from {url} ...");
        using var response = client.GetAsync(url).GetAwaiter().GetResult();

        if (!response.IsSuccessStatusCode) {
            string hint = response.StatusCode switch {
                HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized or HttpStatusCode.InternalServerError
                    => "Session token is probably invalid or expired.",
                HttpStatusCode.NotFound => "Puzzle is not unlocked yet.",
                _ => ""
            };
            throw new Exception($"Failed to download input ({(int)response.StatusCode} {response.StatusCode}). {hint}");
        }

        string content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        File.WriteAllText(inputPath, content);
        Console.WriteLine($"Saved input to {inputPath}");
    }

    static string? GetSessionToken(string projectDir) {
        string? env = Environment.GetEnvironmentVariable("AOC_SESSION");
        if (!string.IsNullOrWhiteSpace(env)) {
            return env.Trim();
        }

        string sessionFile = Path.Combine(projectDir, SessionFileName);
        return File.Exists(sessionFile) ? File.ReadAllText(sessionFile).Trim() : null;
    }
}
