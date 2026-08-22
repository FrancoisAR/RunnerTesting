using System.Web.Http;
using Core.Legacy;

namespace WebApi.Legacy.Controllers
{
    /// <summary>Sample controller exercising the legacy System.Web / IIS Web API 2 stack (net48).</summary>
    public class ValuesController : ApiController
    {
        private readonly Greeter _greeter = new Greeter();

        public string Get(string name = "World") => _greeter.Greet(name);
    }
}
