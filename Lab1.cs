//Console.Write("Enter your name: ");
//var name = Console.ReadLine();
//Console.Write("Enter your surname: ");
//var surname = Console.ReadLine();
//Console.WriteLine("Hi, " + name + " " + surname + " happy to see you");



//Console.Write("What year were you born: ");
//var year = Convert.ToInt16(Console.ReadLine());
//int age = 2026 - year;
//if (age >= 18)
//{
//    Console.WriteLine("You're " + age + ", an Adult");
//}
//else if (age >= 12)
//{
//    Console.WriteLine("You're " + age + ", a Teenager");
//}
//else if (age >= 0)
//{
//    Console.WriteLine("You're " + age + ", a Kid");
//}
//else
//{
//    Console.WriteLine("Do you even exist?");
//}



//Console.Write("What year were you born: ");
//var year = Convert.ToInt16(Console.ReadLine());
//var age = DateTime.Today.Year - year;
//Console.Write("What month were you born: ");
//var month = Convert.ToInt16(Console.ReadLine());
//Console.Write("What day were you born: ");
//var day = Convert.ToInt16(Console.ReadLine());
//if (month == DateTime.Today.Month && day == DateTime.Today.Day)
//{
//    Console.WriteLine("Happy Birthday, you're " + age);
//    Environment.Exit(0);
//}
//else if (month > DateTime.Today.Month || (month == DateTime.Today.Month && day > DateTime.Today.Day))
//{
//    age--;
//}
//Console.WriteLine("You're " + age)



//            Console.Write("Enter Number ");
//var number = Convert.ToInt16(Console.ReadLine());
//if (number == 0)
//{
//    Console.WriteLine("");
//}
//else if (number % 2 == 1)
//{
//    Console.WriteLine("Odd ");
//}
//else if (number % 2 == 0)
//{
//    Console.WriteLine("Even ");
//}
//switch (number)
//{
//    case < 0:
//        Console.WriteLine("Negative");
//        break;
//    case > 0:
//        Console.WriteLine("Positive");
//        break;
//    case 0:
//        Console.WriteLine("Zero");
//        break;
//}



//Console.Write("Enter Your Points ");
//var points = Convert.ToInt16(Console.ReadLine());
//switch (points)
//{
//    case >= 90:
//        Console.WriteLine("A");
//        break;
//    case >= 70:
//        Console.WriteLine("B");
//        break;
//    case >= 50:
//        Console.WriteLine("C");
//        break;
//    case >= 0:
//        Console.WriteLine("F");
//        break;
//    default:
//        Console.WriteLine("Negative Points");
//        break;
//}



//Console.Write("Enter First Number ");
//var Num1 = Convert.ToInt16(Console.ReadLine());
//Console.Write("Enter Operator ");
//var Op = Console.ReadLine();
//Console.Write("Enter Second Number ");
//var Num2 = Convert.ToInt16(Console.ReadLine());
//switch (Op)
//{
//    case "+":
//        Console.WriteLine(Num1 + Num2);
//        break;
//    case "-":
//        Console.WriteLine(Num1 - Num2);
//        break;
//    case "/":
//        if (Num2 == 0)
//        {
//            Console.WriteLine("No Zero");
//        }
//        else
//        {
//            Console.WriteLine(Num1 / Num2);
//        }
//        break;
//    case "x":
//        Console.WriteLine(Num1 * Num2);
//        break;
//}



//for (int i = 0; i <= 100; i++)
//{
//    Console.WriteLine(i + " ");
//}



//Console.Write("Enter First Number ");
//var Num1 = Convert.ToInt16(Console.ReadLine());
//Console.Write("Enter Second Number ");
//var Num2 = Convert.ToInt16(Console.ReadLine());
//var Sum = 0;
//for (int i = Num1; i <= Num2; i++)
//{
//    Sum += i;
//}
//Console.WriteLine(Sum);



//Console.Write("Enter First Number ");
//var Num1 = Convert.ToInt16(Console.ReadLine());
//Console.Write("Enter Second Number ");
//var Num2 = Convert.ToInt16(Console.ReadLine());
//Console.Write("Enter Third Number ");
//var Num3 = Convert.ToInt16(Console.ReadLine());
//if (Num1 > Num2 && Num1 > Num3)
//{
//    Console.WriteLine("Biggest Number is " + Num1);
//}
//else if (Num2 > Num1 && Num2 > Num3)
//{
//    Console.WriteLine("Biggest Number is " + Num2);
//}
//else
//{
//    Console.WriteLine("Biggest Number is " + Num3);
//}



//Console.Write("Enter Your Number ");
//var Num = Convert.ToInt16(Console.ReadLine());
//for (int MultBy = 0; MultBy <= 10; MultBy++)
//{
//    Console.WriteLine(Num + " x " + MultBy + " = " + (Num * MultBy) + " ");
//}



//for (int Num = 0; Num <= 10; Num++)
//{
//    for (int MultBy = 0; MultBy <= 10; MultBy++)
//    {
//        Console.WriteLine(Num + " x " + MultBy + " = " + (Num * MultBy) + " ");
//    }
//    Console.WriteLine("");
//}