namespace Contracts
{
    /// <summary>Multi-targeted (net48;net8.0) shared contract consumed by both the legacy and modern WebAPI projects.</summary>
    public class GreetingContract
    {
        public string Greet(string name) => $"Hello, {name}! (from Contracts, multi-targeted net48/net8.0)";
    }
}
