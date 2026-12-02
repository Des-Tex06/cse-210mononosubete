using System;
using System.Drawing;

class Program
{
    static void Main(string[] args)
    {
        Square sq = new Square("Orange", "Square", 8);
        //Console.WriteLine(sq.GetColor());
        //Console.WriteLine(sq.GetArea());
        Rectangle rect = new Rectangle("Blue", "Rectangle", 5, 3);
        //Console.WriteLine(rect.GetColor());
        //Console.WriteLine(rect.GetArea());
        Circle circ = new Circle("Red", "Circle", 3);
        //Console.WriteLine(circ.GetColor());
        //Console.WriteLine(circ.GetArea());

        List<Shape> shapes = new List<Shape>();
        shapes.Add(sq);
        shapes.Add(rect);
        shapes.Add(circ);

        Console.WriteLine("Here are the shapes!");
        Console.WriteLine();
        foreach (Shape shape in shapes)
        {
            Console.WriteLine(shape.GetName());
            Console.WriteLine($"Color: {shape.GetColor()}");
            Console.WriteLine($"Area: {shape.GetArea()}");
            Console.WriteLine();
        }


    }
}