namespace DSA_5.nodes;

public class VariableNode : Node
{
    public VariableNode(string str) : base(str, null, null)
    {
    }

    public override double Calculate(CalculationContext context)
    {
        return context.GetVar(Str);
    }
}