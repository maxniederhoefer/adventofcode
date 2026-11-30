namespace adventofcode;

/// <summary>
/// Base class for all puzzle days. Program sets <see cref="InputPath"/> before running the parts.
/// </summary>
public abstract class Day {
    /// <summary>Full path to {year}/DayXX/input.txt</summary>
    public string InputPath { get; internal set; } = "";

    /// <summary>Whole input as text</summary>
    protected string Input => File.ReadAllText(InputPath);

    /// <summary>Input split into lines</summary>
    protected string[] Lines => File.ReadAllLines(InputPath);

    public abstract void GetFirstPart();
    public abstract void GetSecondPart();
}
