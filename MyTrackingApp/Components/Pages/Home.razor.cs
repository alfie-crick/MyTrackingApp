using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace MyTrackingApp.Components.Pages
{


    public partial class Home : IDisposable
    {


        private readonly Stopwatch stopwatch = new();
        private readonly PeriodicTimer timer = new(TimeSpan.FromMilliseconds(200));

        private string TimerText
        {
            get
            {
                var totalSeconds = (long)stopwatch.Elapsed.TotalSeconds;
                return $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
            }
        }

        private void ToggleTimer()
        {
            if (stopwatch.IsRunning)
            {
                stopwatch.Stop();
            }
            else
            {
                stopwatch.Start();
            }
        }

        

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender)
            {
                return;
            }

            while (await timer.WaitForNextTickAsync())
            {
                if (stopwatch.IsRunning)
                {
                    StateHasChanged();
                }
            }
        }

        public void Dispose() => timer.Dispose();

    }
}