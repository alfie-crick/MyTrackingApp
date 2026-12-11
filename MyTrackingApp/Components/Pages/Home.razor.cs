using System;
using System.Threading;
using System.Threading.Tasks;

namespace MyTrackingApp.Components.Pages
{
    public partial class Home : IDisposable
    {
        private int elapsedSeconds;
        private readonly PeriodicTimer timer = new(TimeSpan.FromSeconds(1));

        private string TimerText =>
            $"{elapsedSeconds / 60:00}:{elapsedSeconds % 60:00}";

        private int nextTaskMinutesStudied = 0;
        private const int nextTaskEstimate = 75;

        private int nextTaskPercent => Math.Clamp(
            (int)Math.Round(100.0 * nextTaskMinutesStudied / nextTaskEstimate),
            0,
            100);

        protected override async Task OnInitializedAsync()
        {
            while (await timer.WaitForNextTickAsync())
            {
                elapsedSeconds++;
                StateHasChanged();
            }
        }

        public void Dispose() => timer.Dispose();
    }
}