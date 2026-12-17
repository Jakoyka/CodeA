//DoctorService service = new DoctorService();

//service.Doctors = new Doctor[]
//{
//    new Doctor("Charlie Johnson", 50, "charlie@mail.com", "Baku"),
//    new Doctor("Alice Smith", 30, "alice@mail.com", "Baku"),
//    new Doctor("Bob Brown", 40, "bob@mail.com", "Ganja")
//};

//Console.WriteLine("All doctors:");
//service.GetAll();

//Console.WriteLine("Search for Alice Smith:");
//service.SearchByFullName("Alice Smith");

//Console.WriteLine("Sorted by age:");
//service.SortByAge();

//Console.WriteLine("Average age:");
//service.GetAverageByAge();

//Console.WriteLine("Calculation:");
//Calculation calculation = new Calculation();

//Console.Write("Enter first number: ");
//double num1;
//while (!double.TryParse(Console.ReadLine(), out num1))
//{
//    Console.WriteLine("Invalid number");
//    Console.Write("Enter first number: ");
//}

//Console.Write("Enter operation (+, -, *, /): ");
//string operation = Console.ReadLine() ?? "";
//while (operation != "+" && operation != "-" && operation != "*" && operation != "/")
//{
//    Console.WriteLine("Invalid operation");
//    Console.Write("Enter operation (+, -, *, /): ");
//    operation = Console.ReadLine() ?? "";
//}

//Console.Write("Enter second number: ");
//double num2;
//while (!double.TryParse(Console.ReadLine(), out num2))
//{
//    Console.WriteLine("Invalid number");
//    Console.Write("Enter second number: ");
//}

//char op = operation[0];
//Console.WriteLine("Result is " + calculation.Calculator(num1, op, num2));

//Console.WriteLine("User:");
//User user1 = new User
//{
//    Username = "javad123",
//    Age = 20,
//    Password = "Password1"
//};
//Console.WriteLine(user1.Username + " " + user1.Age);

//try
//{
//    User user2 = new User
//    {
//        Username = "charlie123",
//        Age = -5,
//        Password = "Password1"
//    };
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//try
//{
//    User user3 = new User
//    {
//        Username = "benjamin123",
//        Age = 25,
//        Password = "weak"
//    };
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//public class Doctor
//{
//    public string FullName;
//    public int Age;
//    public string Email;
//    public string Address;

//    public Doctor(string fullName, int age, string email, string address)
//    {
//        FullName = fullName;
//        Age = age;
//        Email = email;
//        Address = address;
//    }
//}

//public class DoctorService
//{
//    public Doctor[] Doctors = [];

//    public void GetAll()
//    {
//        foreach (Doctor doctor in Doctors)
//        {
//            Console.WriteLine(doctor.FullName + " " + doctor.Age + " " + doctor.Email + " " + doctor.Address);
//        }
//    }

//    public void SearchByFullName(string name)
//    {
//        string search = name;
//        bool found = false;

//        foreach (Doctor doctor in Doctors)
//        {
//            if (doctor.FullName == search)
//            {
//                Console.WriteLine(doctor.FullName + " " + doctor.Age + " " + doctor.Email + " " + doctor.Address);
//                found = true;
//            }
//        }

//        if (!found)
//        {
//            Console.WriteLine(search + " not found");
//        }
//    }

//    public void SortByAge()
//    {
//        for (int i = 0; i < Doctors.Length - 1; i++)
//        {
//            for (int j = 0; j < Doctors.Length - 1; j++)
//            {
//                if (Doctors[j].Age > Doctors[j + 1].Age)
//                {
//                    Doctor temp = Doctors[j];
//                    Doctors[j] = Doctors[j + 1];
//                    Doctors[j + 1] = temp;
//                }
//            }
//        }

//        GetAll();
//    }

//    public void GetAverageByAge()
//    {
//        double sum = 0;

//        for (int i = 0; i < Doctors.Length; i++)
//        {
//            sum += Doctors[i].Age;
//        }

//        double average = sum / Doctors.Length;
//        Console.WriteLine("Average age is " + average);
//    }
//}

//public class Calculation
//{
//    public double Calculator(double num1, char op, double num2)
//    {
//        double result = 0;
//        switch (op)
//        {
//            case '+':
//                result = num1 + num2;
//                break;
//            case '-':
//                result = num1 - num2;
//                break;
//            case '*':
//                result = num1 * num2;
//                break;
//            case '/':
//                if (num2 == 0)
//                {
//                    Console.WriteLine("Cannot divide by zero");
//                }
//                else
//                {
//                    result = num1 / num2;
//                }
//                break;
//        }
//        return result;
//    }
//}

//public class User
//{
//    private string _username = "";
//    private string _password = "";
//    private int _age;

//    public required string Username
//    {
//        get { return _username; }
//        set { _username = value; }
//    }

//    public int Age
//    {
//        get { return _age; }
//        set
//        {
//            if (value < 0)
//            {
//                throw new ArgumentException("Age cannot be negative");
//            }
//            _age = value;
//        }
//    }

//    public required string Password
//    {
//        get { return _password; }
//        set
//        {
//            if (string.IsNullOrEmpty(value))
//            {
//                throw new ArgumentException("Password cannot be empty");
//            }
//            if (value.Length < 8)
//            {
//                throw new ArgumentException("Password length cannot be less than 8");
//            }
//            bool hasUpper = false;
//            bool hasDigit = false;
//            foreach (char c in value)
//            {
//                if (char.IsUpper(c))
//                {
//                    hasUpper = true;
//                }
//                if (char.IsDigit(c))
//                {
//                    hasDigit = true;
//                }
//            }
//            if (!hasUpper)
//            {
//                throw new ArgumentException("Password must contain at least one uppercase letter");
//            }
//            if (!hasDigit)
//            {
//                throw new ArgumentException("Password must contain at least one digit");
//            }
//            _password = value;
//        }
//    }
//}
