using DSA_5.nodes;
using DSA_5.nodes.operators;

namespace DSA_5;

public static class Program
{
    public static void Main(string[] args)
    {
        Node a = new VariableNode("a");
        Node b = new VariableNode("b");
        Node c = new VariableNode("c");
        Node d = new VariableNode("d");

        CalculationContext context = new CalculationContext(new Dictionary<string, double>()
        {
            ["a"] = 1,
            ["b"] = 2,
            ["c"] = 3,
            ["d"] = 4
        });
        Node equation = new Multiplicator(new Divide(new Plus(a, b), c),d); 
        
        context.PrintContext();
        equation.Calculate(context);
    }
}