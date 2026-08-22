namespace Legacy.Data
{
    /// <summary>Depends on Legacy.Core to demonstrate an internal (in-solution) project reference.</summary>
    public class Repository
    {
        private readonly Legacy.Core.Calculator _calculator = new Legacy.Core.Calculator();

        public int AddAndDescribe(int a, int b) => _calculator.Add(a, b);

        public string Describe() => "Legacy.Data (net48, legacy non-SDK csproj) -> " + _calculator.Describe();
    }
}
