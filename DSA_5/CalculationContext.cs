namespace DSA_5;

public sealed class CalculationContext
{
    private readonly Dictionary<string, double> _variables;

    public CalculationContext(Dictionary<string, double> variables)
    {
        _variables = variables;
    }

    public double GetVar(string key)
    {
        return _variables[key];
    }

    public void PrintContext()
    {
        Console.WriteLine("Context:");
        Console.WriteLine(string.Join("\n", _variables.Select(kvp => $"{kvp.Key} = {kvp.Value}")));
        Console.WriteLine();
    }
}