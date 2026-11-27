interface IFigure
{
    void MoveHorizontal(int distance);
    void MoveVertical(int distance);
    void ChangeColor(string color);
    bool IsVisible();
    void Print();
}
abstract class Figure : IFigure
{
    protected string Color;
    protected bool Visible;
    public Figure(string color)
    {
        Color = color;
        Visible = true;
    }
    public virtual void ChangeColor(string color)
    {
        Color = color;
    }
    public virtual void SetVisible(bool visible)
    {
        Visible = visible;
    }
    public bool IsVisible()
    {
        return Visible;
    }
    public abstract void MoveHorizontal(int distance);
    public abstract void MoveVertical(int distance);
    public virtual void Print()
    {
        Console.WriteLine("Цвет: " + Color);
        Console.WriteLine("Видимость: " + (Visible ? "видимая" : "невидимая"));
    }
}
class Point : Figure
{
    protected int X;
    protected int Y;
    public Point(int x, int y, string color) : base(color)
    {
        X = x;
        Y = y;
    }
    public Point(int x, int y) : this(x, y, "Черный")
    {
    }
    public override void MoveHorizontal(int distance)
    {
        X += distance;
    }
    public override void MoveVertical(int distance)
    {
        Y += distance;
    }
    public override void Print()
    {
        Console.WriteLine("Точка:");
        Console.WriteLine("X: " + X);
        Console.WriteLine("Y: " + Y);
        base.Print();
    }
}
class Circle : Point
{
    protected double Radius;
    public Circle(int x, int y, double radius, string color) : base(x, y, color)
    {
        Radius = radius;
    }
    public Circle(int x, int y, double radius) : base(x, y)
    {
        Radius = radius;
    }
    public double GetArea()
    {
        return Math.PI * Radius * Radius;
    }
    public override void Print()
    {
        Console.WriteLine("Окружность:");
        Console.WriteLine("Радиус: " + Radius);
        base.Print();
        Console.WriteLine("Площадь: " + GetArea());
    }
}
class Rectangle : Point
{
    protected double Width;
    protected double Height;
    public Rectangle(int x, int y, double width, double height, string color) : base(x, y, color)
    {
        Width = width;
        Height = height;
    }
    public Rectangle(int x, int y, double width, double height) : base(x, y)
    {
        Width = width;
        Height = height;
    }
    public double GetArea()
    {
        return Width * Height;
    }
    public override void Print()
    {
        Console.WriteLine("Прямоугольник:");
        Console.WriteLine("Ширина: " + Width);
        Console.WriteLine("Высота: " + Height);
        base.Print();
        Console.WriteLine("Площадь: " + GetArea());
    }
}
class Program
{
    static void Main()
    {
        Point point = new Point(2, 3, "Красный");
        Circle circle = new Circle(5, 6, 4, "Синий");
        Rectangle rectangle = new Rectangle(1, 2, 5, 3, "Зеленый");
        point.MoveHorizontal(2);
        point.MoveVertical(3);
        circle.MoveHorizontal(-1);
        rectangle.ChangeColor("Желтый");
        point.Print();
        Console.WriteLine();
        circle.Print();
        Console.WriteLine();
        rectangle.Print();
        rectangle.SetVisible(false);
        Console.WriteLine("Прямоугольник видим? " + rectangle.IsVisible());
    }
}
