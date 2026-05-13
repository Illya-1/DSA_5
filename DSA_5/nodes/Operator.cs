namespace DSA_5.nodes;

public abstract class Operator : Node
{
    public Operator(string str, Node left, Node right) : base(str, left, right)
    {
    }

    public override double Calculate(CalculationContext context)
    {
        double res = OperatorCalculate(context, Left ?? throw new InvalidOperationException(), Right ?? throw new InvalidOperationException());;
        Console.WriteLine($"{GetFullEquation()} = {res}");
        return res;
    }

    protected abstract double OperatorCalculate(CalculationContext context,  Node left, Node right);
}