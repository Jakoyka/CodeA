//Student student1 = new Student("Javad", "Gurbanov", 20, "Prog-101");
//student1.PrintInfo();
//
//Student student2 = new Student("Charlie", "Kirk", 25, "Prog-102");
//student2.PrintInfo();
//
//Student student3 = new Student("Benjamin", "Netanyahu", 22, "Des-101");
//student3.PrintInfo();



//Car car1 = new Car("Tesla", "Model 3", "Red", 2026, 250);
//car1.Start();
//car1.ShowInfo();
//car1.Stop();
//
//Car car2 = new Car("BMW", "M4", "Black", 2024, 290);
//car2.Start();
//car2.ShowInfo();
//car2.Stop();
//
//Car car3 = new Car("Toyota", "Corolla", "White", 2023, 180);
//car3.Start();
//car3.ShowInfo();
//car3.Stop();



//Rectangle rectangle1 = new Rectangle(5, 4);
//Console.WriteLine("Width: " + rectangle1.Width + ", Height: " + rectangle1.Height);
//Console.WriteLine("Area is " + rectangle1.CalculateArea());
//Console.WriteLine("Perimeter is " + rectangle1.CalculatePerimeter());
//
//Rectangle rectangle2 = new Rectangle(10, 3);
//Console.WriteLine("Width: " + rectangle2.Width + ", Height: " + rectangle2.Height);
//Console.WriteLine("Area is " + rectangle2.CalculateArea());
//Console.WriteLine("Perimeter is " + rectangle2.CalculatePerimeter());



//Book book1 = new Book();
//book1.Title = "Harry Potter";
//book1.ShowInfo();
//
//Book book2 = new Book("The Hobbit");
//book2.ShowInfo();
//
//Book book3 = new Book("1984", "George Orwell", 328, 25);
//book3.ShowInfo();



//Employee employee1 = new Employee(1, "Javad Gurbanov", 1200, "Programming");
//employee1.IncreaseSalary(200);
//employee1.ShowInfo();
//Console.WriteLine("Annual salary is " + employee1.CalculateAnnualSalary());
//
//Employee employee2 = new Employee(2, "Charlie Kirk", 1500, "Design");
//employee2.IncreaseSalary(300);
//employee2.ShowInfo();
//Console.WriteLine("Annual salary is " + employee2.CalculateAnnualSalary());
//
//Employee employee3 = new Employee(3, "Benjamin Netanyahu", 900, "System");
//employee3.IncreaseSalary(100);
//employee3.ShowInfo();
//Console.WriteLine("Annual salary is " + employee3.CalculateAnnualSalary());



//Circle circle1 = new Circle(7);
//circle1.ShowInfo();
//
//Circle circle2 = new Circle(14);
//circle2.ShowInfo();



//BankAccount account1 = new BankAccount("123456", "Javad Gurbanov", 1000);
//account1.Deposit(500);
//account1.Withdraw(300);
//account1.Withdraw(2000);
//account1.Deposit(-100);
//account1.ShowBalance();
//
//BankAccount account2 = new BankAccount("789010", "Charlie Kirk", 2500);
//account2.Deposit(1000);
//account2.Withdraw(500);
//account2.ShowBalance();



//Product product1 = new Product(1, "Laptop", 1200, 10);
//product1.Sell(2);
//product1.Restock(5);
//product1.Sell(100);
//product1.ShowInfo();
//Console.WriteLine("Total value is " + product1.CalculateTotalValue());
//
//Product product2 = new Product(2, "Mouse", 25, 50);
//product2.Sell(5);
//product2.ShowInfo();
//Console.WriteLine("Total value is " + product2.CalculateTotalValue());



//class Student
//{
//    public string FirstName;
//    public string LastName;
//    public int Age;
//    public string GroupName;
//
//    public Student(string firstName, string lastName, int age, string groupName)
//    {
//        FirstName = firstName;
//        LastName = lastName;
//        Age = age;
//        GroupName = groupName;
//    }
//
//    public void PrintInfo()
//    {
//        Console.WriteLine(FirstName + " " + LastName + " " + Age + " " + GroupName);
//    }
//}



//class Car
//{
//    public string Brand;
//    public string Model;
//    public string Color;
//    public int Year;
//    public int Speed;
//
//    public Car(string brand, string model, string color, int year, int speed)
//    {
//        Brand = brand;
//        Model = model;
//        Color = color;
//        Year = year;
//        Speed = speed;
//    }
//
//    public void Start()
//    {
//        Console.WriteLine("The car has started");
//    }
//    public void Stop()
//    {
//        Console.WriteLine("The car has stopped");
//    }
//    public void ShowInfo()
//    {
//        Console.WriteLine(Brand + " " + Model + " " + Color + " " + Year + " " + Speed);
//    }
//}



//class Rectangle
//{
//    public double Width;
//    public double Height;
//
//    public Rectangle(double width, double height)
//    {
//        Width = width;
//        Height = height;
//    }
//
//    public double CalculateArea()
//    {
//        return Width * Height;
//    }
//    public double CalculatePerimeter()
//    {
//        return (Width + Height) * 2;
//    }
//}



//class Book
//{
//    public string Title;
//    public string Author;
//    public int PageCount;
//    public double Price;
//
//    public Book()
//    {
//        Title = "";
//        Author = "";
//        PageCount = 0;
//        Price = 0;
//    }
//    public Book(string title)
//    {
//        Title = title;
//        Author = "Unknown";
//        PageCount = 0;
//        Price = 0;
//    }
//    public Book(string title, string author, int pageCount, double price)
//    {
//        Title = title;
//        Author = author;
//        PageCount = pageCount;
//        Price = price;
//    }
//
//    public void ShowInfo()
//    {
//        Console.WriteLine(Title + " " + Author + " " + PageCount + " " + Price);
//    }
//}



//class Employee
//{
//    public int Id;
//    public string FullName;
//    public decimal Salary;
//    public string Department;
//
//    public Employee(int id, string fullName, decimal salary, string department)
//    {
//        Id = id;
//        FullName = fullName;
//        Salary = salary;
//        Department = department;
//    }
//
//    public void IncreaseSalary(decimal amount)
//    {
//        if (amount > 0)
//        {
//            Salary += amount;
//        }
//        else
//        {
//            Console.WriteLine("Amount must be greater than 0");
//        }
//    }
//    public decimal CalculateAnnualSalary()
//    {
//        return Salary * 12;
//    }
//    public void ShowInfo()
//    {
//        Console.WriteLine(Id + " " + FullName + " " + Salary + " " + Department);
//    }
//}



//class Circle
//{
//    public double Radius;
//
//    public Circle(double radius)
//    {
//        Radius = radius;
//    }
//
//    public double CalculateArea()
//    {
//        return 3.14 * Radius * Radius;
//    }
//    public double CalculateCircumference()
//    {
//        return 2 * 3.14 * Radius;
//    }
//    public void ShowInfo()
//    {
//        Console.WriteLine("Radius: " + Radius + ", Area: " + CalculateArea() + ", Circumference: " + CalculateCircumference());
//    }
//}



//class BankAccount
//{
//    public string AccountNumber;
//    public string OwnerName;
//    public decimal Balance;
//
//    public BankAccount(string accountNumber, string ownerName, decimal balance)
//    {
//        AccountNumber = accountNumber;
//        OwnerName = ownerName;
//        if (balance < 0)
//        {
//            Console.WriteLine("Balance cannot be negative");
//            Balance = 0;
//        }
//        else
//        {
//            Balance = balance;
//        }
//    }
//
//    public void Deposit(decimal amount)
//    {
//        if (amount <= 0)
//        {
//            Console.WriteLine("Amount must be greater than 0");
//        }
//        else
//        {
//            Balance += amount;
//        }
//    }
//    public void Withdraw(decimal amount)
//    {
//        if (amount <= 0)
//        {
//            Console.WriteLine("Amount must be greater than 0");
//        }
//        else if (amount > Balance)
//        {
//            Console.WriteLine("Not enough balance");
//        }
//        else
//        {
//            Balance -= amount;
//        }
//    }
//    public void ShowBalance()
//    {
//        Console.WriteLine(AccountNumber + " " + OwnerName + " " + Balance);
//    }
//}



//class Product
//{
//    public int Id;
//    public string Name;
//    public double Price;
//    public int Stock;
//
//    public Product(int id, string name, double price, int stock)
//    {
//        Id = id;
//        Name = name;
//        if (price <= 0)
//        {
//            Console.WriteLine("Price must be greater than 0");
//            Price = 0;
//        }
//        else
//        {
//            Price = price;
//        }
//        if (stock < 0)
//        {
//            Console.WriteLine("Stock cannot be negative");
//            Stock = 0;
//        }
//        else
//        {
//            Stock = stock;
//        }
//    }
//
//    public void Sell(int quantity)
//    {
//        if (quantity <= 0)
//        {
//            Console.WriteLine("Quantity must be greater than 0");
//        }
//        else if (quantity > Stock)
//        {
//            Console.WriteLine("Not enough stock");
//        }
//        else
//        {
//            Stock -= quantity;
//        }
//    }
//    public void Restock(int quantity)
//    {
//        if (quantity <= 0)
//        {
//            Console.WriteLine("Quantity must be greater than 0");
//        }
//        else
//        {
//            Stock += quantity;
//        }
//    }
//    public double CalculateTotalValue()
//    {
//        return Price * Stock;
//    }
//    public void ShowInfo()
//    {
//        Console.WriteLine(Id + " " + Name + " " + Price + " " + Stock);
//    }
//}