using Microsoft.Owin.Hosting;
using Modern.WebApi;

const string baseAddress = "http://localhost:9000/";

using (WebApp.Start<Startup>(baseAddress))
{
    Console.WriteLine($"Modern.WebApi listening on {baseAddress}");
}
