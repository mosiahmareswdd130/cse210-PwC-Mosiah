using System;

public class Rectangle : Shape
{
    private double _lenght;
    private double _weight;

    public Rectangle(string color, double lenght, double weight) : base(color)
    {
        _lenght = lenght;
        _weight = weight;
    }

    public override double GetArea()
    {
        return _lenght * _weight;
    }
}