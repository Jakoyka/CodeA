//Console.WriteLine("How many books do you want to create?");
//int num = int.Parse(Console.ReadLine());
//Book[] books = new Book[num];
//
//for (int i = 0; i < num; i++)
//{
//    Console.WriteLine($"Enter information for book {i + 1}:");
//    Console.Write("Name: ");
//    string name = Console.ReadLine();
//    Console.Write("Price: ");
//    int price = int.Parse(Console.ReadLine());
//    Console.Write("Count: ");
//    int count = int.Parse(Console.ReadLine());
//    Console.Write("Genre: ");
//    string genre = Console.ReadLine();
//
//    books[i] = new Book
//    {
//        Name = name,
//        Price = price,
//        Count = count,
//        Genre = genre
//    };
//}
//
//while (true)
//{
//    Console.WriteLine("Type your desired action");
//    Console.WriteLine("1.Kitablari qiymete gore filterle");
//    Console.WriteLine("2.Butun kitablari goster");
//    Console.WriteLine("0. Proqrami bagla");
//    int choice = int.Parse(Console.ReadLine());
//
//    switch (choice)
//    {
//        case 1:
//            foreach (Book book in books.OrderByDescending(b => b.Price))
//                Console.WriteLine(book.Detail());
//            break;
//        case 2:
//            foreach (Book book in books)
//                Console.WriteLine(book.Detail());
//            break;
//        case 0:
//            return;
//        default:
//            Console.WriteLine("Incorrect input");
//            break;
//    }
//}



//Shape shape1 = new Shape("Red");
//shape1.GetInfo();
//
//Circle circle1 = new Circle("Blue", 7);
//circle1.GetInfo();
//
//Rectangle rectangle1 = new Rectangle("Green", 5);
//rectangle1.GetInfo();



//public class Product
//{
//    public required string Name;
//    public required int Price;
//    public int Count;
//
//    public virtual string Detail()
//    {
//        return $"Name: {Name}, Price: {Price}, Count: {Count}";
//    }
//
//    public int Discount(int percent)
//    {
//        return Price - (Price * percent / 100);
//    }
//}

//public class Book : Product
//{
//    public required string Genre;
//
//    public override string Detail()
//    {
//        return base.Detail() + $", Genre: {Genre}";
//    }
//}



//public class Shape
//{
//    public string Color;
//    public double Area;
//
//    public Shape(string color)
//    {
//        Color = color;
//    }
//
//    public virtual void GetInfo()
//    {
//        Console.WriteLine(Color + " " + Area);
//    }
//}

//public class Circle : Shape
//{
//    public double Radius;
//
//    public Circle(string color, double radius) : base(color)
//    {
//        Radius = radius;
//        Area = 3.14 * Radius * Radius;
//    }
//
//    public override void GetInfo()
//    {
//        base.GetInfo();
//        Console.WriteLine("Radius: " + Radius);
//    }
//}

//public class Rectangle : Shape
//{
//    public double Length;
//
//    public Rectangle(string color, double length) : base(color)
//    {
//        Length = length;
//        Area = Length * Length;
//    }
//
//    public override void GetInfo()
//    {
//        base.GetInfo();
//        Console.WriteLine("Length: " + Length);
//    }
//}
