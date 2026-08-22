using Domain8;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorSite.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public string Greeting { get; private set; } = string.Empty;

    public void OnGet()
    {
        Greeting = new Greeter().Greet("RazorSite");
    }
}
