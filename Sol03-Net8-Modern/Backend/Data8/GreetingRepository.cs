using Core8;

namespace Data8;

/// <summary>Depends on Core8 to demonstrate an internal (in-solution) project reference.</summary>
public class GreetingRepository
{
    private readonly Greeter _greeter = new();
    private readonly List<string> _history = new();

    public string GreetAndRemember(string name)
    {
        var greeting = _greeter.Greet(name);
        _history.Add(greeting);
        return greeting;
    }

    public IReadOnlyList<string> History => _history;
}
