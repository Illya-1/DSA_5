namespace DSA_5.nodes;

public abstract class Node
{
    private readonly Node? _left;
    private readonly Node? _right;
    private readonly string _str;

    public Node(string str, Node? left, Node? right)
    {
        _str = str;
        _left = left;
        _right = right;
    }

    public string Str => _str;

    public Node? Left => _left;

    public Node? Right => _right;

    public abstract double Calculate(CalculationContext context);

    public string GetFullEquation()
    {
        if (_left is null && _right is null)
        {
            return Str;
        }
        else
        {
            return $"({_left?.GetFullEquation()} {Str} {_right?.GetFullEquation()})";
        }
    }
}