namespace SharedLib
{
    /// <summary>Multi-targeted (net48;net10.0) shared library consumed by the WebAPI and all three test frameworks.</summary>
    public class Greeter
    {
        public string Greet(string name) => $"Hello, {name}! (from SharedLib, multi-targeted net48/net10.0)";
    }
}
