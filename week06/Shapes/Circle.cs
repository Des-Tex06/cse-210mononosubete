public class Circle : Shape
{
    private double _radius;

    public Circle(string color, string name, double radius) : base(color, name)
    {
        _radius = radius;
    }

    public override double GetArea()
    {
        return 3.14*_radius*_radius; //The built-in Math.PI can also be used in this formula.
    }
}