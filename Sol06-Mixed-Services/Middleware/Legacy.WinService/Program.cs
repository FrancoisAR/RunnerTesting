using System.ServiceProcess;

namespace Legacy.WinService
{
    public static class Program
    {
        static void Main()
        {
            ServiceBase.Run(new ServiceBase[] { new WorkerService() });
        }
    }
}
