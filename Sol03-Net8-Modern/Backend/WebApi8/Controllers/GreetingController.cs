using Data8;
using Microsoft.AspNetCore.Mvc;

namespace WebApi8.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GreetingController : ControllerBase
{
    private readonly GreetingRepository _repository = new();

    [HttpGet("{name}")]
    public ActionResult<string> Get(string name) => _repository.GreetAndRemember(name);

    [HttpGet("history")]
    public ActionResult<IReadOnlyList<string>> History() => Ok(_repository.History);
}
