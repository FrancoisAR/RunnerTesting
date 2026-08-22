using System.Web.Http;
using Contracts;

namespace WebApi.Legacy.Controllers
{
    /// <summary>Sample controller exercising the legacy System.Web / IIS Web API 2 stack (net48) against the shared multi-targeted Contracts library.</summary>
    public class ValuesController : ApiController
    {
        private readonly GreetingContract _contract = new GreetingContract();

        public string Get(string name = "World") => _contract.Greet(name);
    }
}
