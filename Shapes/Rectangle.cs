namespace Shapes
{
    public class Rectangle : IShape
    {
        //Properties
        public double Length { get; set; }
        public double Width { get; set; }

        //Methods
        // Constructor
        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;
        }

        public double CalculateArea()
        {
            return Length * Width;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Shape: Rectangle, Length: {Length}, Width: {Width}, Area: {CalculateArea()}");
        }
    }
}