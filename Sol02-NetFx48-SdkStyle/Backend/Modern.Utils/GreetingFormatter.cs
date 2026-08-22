using Modern.Core;

namespace Modern.Utils
{
    /// <summary>Depends on Modern.Core to demonstrate an internal (in-solution) project reference.</summary>
    public class GreetingFormatter
    {
        private readonly Greeter _greeter = new Greeter();

        public string FormatShout(string name) => _greeter.Greet(name).ToUpperInvariant();
    }
}
