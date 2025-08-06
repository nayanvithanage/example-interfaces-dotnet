using Shapes;
namespace example_interfaces_dotnet
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            // Create instances of classes that implement IShape
            IShape circle = new Circle(5);
            IShape rectangle = new Rectangle(4, 6);

            // Call methods through the interface reference
            circle.DisplayShapeInfo();
            rectangle.DisplayShapeInfo();

        }
    }
}

