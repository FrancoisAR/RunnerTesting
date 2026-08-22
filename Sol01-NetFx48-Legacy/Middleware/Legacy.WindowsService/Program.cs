using System.ServiceProcess;

namespace Legacy.WindowsService
{
    public static class Program
    {
        static void Main()
        {
            ServiceBase.Run(new ServiceBase[] { new WorkerService() });
        }
    }
}
