using System;
using System.ServiceProcess;
using System.Timers;
using Legacy.Core;

namespace Legacy.WindowsService
{
    /// <summary>Classic System.ServiceProcess Windows Service (net48, non-SDK csproj).</summary>
    public partial class WorkerService : ServiceBase
    {
        private readonly Timer _timer = new Timer(30000);
        private readonly Calculator _calculator = new Calculator();

        public WorkerService()
        {
            ServiceName = "Legacy.WindowsService";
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
            Console.WriteLine(_calculator.Describe() + " tick @ " + DateTime.UtcNow.ToString("O"));
        }
    }
}
