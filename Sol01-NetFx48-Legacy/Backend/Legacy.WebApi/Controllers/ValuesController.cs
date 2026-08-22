using System.Web.Http;
using Legacy.Data;

namespace Legacy.WebApi.Controllers
{
    /// <summary>Sample controller exercising the legacy System.Web / IIS Web API 2 stack (net48).</summary>
    public class ValuesController : ApiController
    {
        private readonly Repository _repository = new Repository();

        public string Get() => _repository.Describe();

        public int Get(int id) => _repository.AddAndDescribe(id, id);
    }
}
