using System;

namespace MyTrackingApp.Components.Pages;

public partial class History
{
    private readonly Activity[] activities =
    {
        new Activity(
            "C# notes",
            new DateOnly(2026, 12, 9),
            25,
            30,
            "To print a message in C#, use Console.WriteLine(\"Hello World!\");"),

        new Activity(
            "Learning Git",
            new DateOnly(2026, 12, 8),
            40,
            35,
            "Practised creating a branch and making a commit.")
    };

    private record Activity(
        string Name,
        DateOnly CompletedOn,
        int EstimatedMinutes,
        int ActualMinutes,
        string Notes);
}