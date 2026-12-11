namespace MyTrackingApp.Components.Pages;

public partial class Tasks
{
    private readonly StudyTask[] tasks =
    {
        new StudyTask("Review C# notes", 25),
        new StudyTask("Practise SQL joins", 40),
        new StudyTask("Build the study timer", 75)
    };

    private record StudyTask(string Name, int EstimatedMinutes);
}