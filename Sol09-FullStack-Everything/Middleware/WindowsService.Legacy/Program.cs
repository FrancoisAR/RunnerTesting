using System.ServiceProcess;

namespace WindowsService.Legacy
{
    public static class Program
    {
        static void Main()
        {
            ServiceBase.Run(new ServiceBase[] { new WorkerService() });
        }
    }
}
