using System;
using System.ServiceProcess;
using System.Timers;
using Core.Legacy;

namespace WindowsService.Legacy
{
    /// <summary>Classic System.ServiceProcess Windows Service (net48, non-SDK csproj).</summary>
    public partial class WorkerService : ServiceBase
    {
        private readonly Timer _timer = new Timer(30000);
        private readonly Greeter _greeter = new Greeter();

        public WorkerService()
        {
            ServiceName = "WindowsService.Legacy";
            _timer.Elapsed += OnElapsed;
        }

        protected override void OnStart(string[] args)
        {
            _timer.Start();
        }

        protected override void OnStop()
        {
            _timer.Stop();
        }

        private void OnElapsed(object sender, ElapsedEventArgs e)
        {
            Console.WriteLine(_greeter.Greet("WindowsService.Legacy") + " tick @ " + DateTime.UtcNow.ToString("O"));
        }
    }
}
