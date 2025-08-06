// Implement the IShape interface in Circle class

namespace Shapes
{ 
    public class Circle : IShape
    {
        // Properties
        public double Radius { get; set; }

        // Methods
        // Constructor
        public Circle(double radius)
        {
            Radius = radius;
        }

        public double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Shape: Circle, Radius: {Radius}, Area: {CalculateArea()}");
        }
    }
}


