namespace Telyatnikova_ISP_231_8lab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Console.WriteLine("1 задание");
            var car = new Car { Brand = "Mitsubisi", Model = "Galant 8", Year = 2001, Mileage = 200 };
            var car1 = new Car { Brand = "Skoda", Model = "Kodiaq", Year = 2020, Mileage = 300 };
            car.PrintInfo();
            car1.PrintInfo();
            //2
            Console.WriteLine("2 задание");
            User user = new User { Name = "Liza", Email = "ttelatnikova1@yandex.ru", IsActive = true };
            Console.WriteLine($"Имя: {user.Name}\nЭлектронная почта: {user.Email}\nВ сети?: {user.IsActive}");
            //3
            Console.WriteLine("3 задание");
            ValueChecker valueChecker = new ValueChecker();
            valueChecker.CheckType(5);
            valueChecker.CheckType("Hello");
            //4
            Console.WriteLine("4 задание");
            global::System.Console.WriteLine("Hello"); // Ошибка возникает из-за того что разные пространства имён. Пока не добавим global не будет работатать
            //5
            Console.WriteLine("5 задание");
            Rectangle rectangle = new Rectangle(20, 15, new Point(10, 10));
            Console.WriteLine($"Прямоугольник: позиция ({rectangle.Position.X},{rectangle.Position.Y}), ширина {rectangle.Width}, высота {rectangle.Height}");
            Console.WriteLine($"Площадь: {rectangle.CalculateArea()}");
            Console.WriteLine($"Периметр: {rectangle.CalculatePerimeter()}");
            Point[] points = {
            new Point(15, 15),
            new Point(5, 5),
            new Point(25, 20)};
            foreach (var point in points)
            {
                Console.WriteLine($"Точка ({point.X},{point.Y}) внутри прямоугольника: {rectangle.ContainsPoint(point)}");
            }
        }
    }
    struct Point
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

    }
    struct Rectangle
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public Point Position { get; set; }
        public Rectangle(int width, int height, Point position)
        {
            Width = width;
            Height = height;
            Position = position;
        }
        public int CalculateArea()
        {
            return Width * Height;
        }
        public int CalculatePerimeter()
        {
            return 2 * (Width + Height);
        }
        public bool ContainsPoint(Point point)
        {
            return point.X >= Position.X &&
                   point.X <= Position.X + Width &&
                   point.Y >= Position.Y &&
                   point.Y <= Position.Y + Height;
        }
    }


}
namespace Syst
{
    class System
    {
        public void Print()
        {
            Console.WriteLine("Это метод из класса System");
        }
    }
}