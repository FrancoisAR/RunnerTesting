using System.Web.Http;
using Modern.Core;

namespace Modern.WebApi.Controllers
{
    public class ValuesController : ApiController
    {
        private readonly Greeter _greeter = new Greeter();

        public string Get(string name = "World") => _greeter.Greet(name);
    }
}
