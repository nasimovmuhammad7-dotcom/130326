using System;

namespace task;

public class Circle
{
    public double _radius;
    public double _pi=3.14;
    public Circle(double r)
    {
        _radius = r;
    }
    public Circle()
    {
        _radius = 0.0;
    }
    public void SetRadius(double r)
    {
        _radius = r;
    }
    public double GetRadius()
    {
        return _radius;
    }
    public double GetArea()
    {
        return _pi * _radius * _radius;
    }
    public double GetDiameter()
    {
        return _radius * 2;
    }
    public double GetCircumference()
    {
        return 2 * _pi * _radius;
    }
}
