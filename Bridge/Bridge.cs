interface IRenderer
{
    void Render(string shape);
}
class VectorRenderer : IRenderer
{
    public void Render(string shape)
    {
        Console.WriteLine($"Drawing {shape} as vector graphics");
    }
}
class RasterRenderer : IRenderer
{
    public void Render(string shape)
    {
        Console.WriteLine($"Drawing {shape} as pixels");
    }
}
abstract class Shape
{
    protected IRenderer renderer;

    public Shape(IRenderer renderer)
    {
        this.renderer = renderer;
    }

    public abstract void Draw();
}
class Circle : Shape
{
    public Circle(IRenderer renderer) : base(renderer) { }

    public override void Draw()
    {
        renderer.Render("Circle");
    }
}
class Square : Shape
{
    public Square(IRenderer renderer) : base(renderer) { }

    public override void Draw()
    {
        renderer.Render("Square");
    }
}
class Triangle : Shape
{
    public Triangle(IRenderer renderer) : base(renderer) { }

    public override void Draw()
    {
        renderer.Render("Triangle");
    }
}

class Bridge
{
    static void Main()
    {
        Shape circle = new Circle(new VectorRenderer());
        circle.Draw();
        Shape square = new Square(new RasterRenderer());
        square.Draw();
        Shape triangle = new Triangle(new RasterRenderer());
        triangle.Draw();

        Shape triangle2 = new Triangle(new VectorRenderer());
        triangle2.Draw();
    }
}