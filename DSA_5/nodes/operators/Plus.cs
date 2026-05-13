namespace DSA_5.nodes.operators;

public class Plus : Operator
{
    public Plus(Node left, Node right) : base("+", left, right)
    {
    }

    protected override double OperatorCalculate(CalculationContext context, Node left, Node right)
    {
        return left.Calculate(context) + right.Calculate(context);
    }
}