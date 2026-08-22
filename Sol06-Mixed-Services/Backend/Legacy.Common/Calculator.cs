namespace Legacy.Common
{
    /// <summary>Trivial sample logic used to exercise the legacy (non-SDK) net48 build path.</summary>
    public class Calculator
    {
        public int Add(int a, int b) => a + b;

        public string Describe() => "Legacy.Common (net48, legacy non-SDK csproj)";
    }
}
