//int Sum = 0;
//for (int i = 1; i <= 100; i++)
//    if (i % 2 == 0)
//        Sum += i;
//Console.Write(Sum);

//Console.Write("Enter Your Number ");
//int Num = Convert.ToInt32(Console.ReadLine());
//int Check = 0;
//for (int i = 1; i <= Num; i++)
//    if (Num % i == 0)
//        Check++;
//if (Check <= 2 && Check > 0)
//    Console.WriteLine("Is Prime");
//else
//    Console.WriteLine("Not Prime");

//Console.Write("Enter Your Number ");
//int Num = Convert.ToInt32(Console.ReadLine());
//int Place = 1;
//while (Place <= Num / 10)
//    Place *= 10;
//while (Place >= 1)
//{
//    int Digit = Num / Place;         
//    Console.WriteLine(Digit * Place);
//    Num %= Place;                    
//    Place /= 10;                     
//}

//Console.Write("Enter Your Number ");
//int Num = Convert.ToInt32(Console.ReadLine());
//int Check = 1;
//while (Check != Num && Check <= Num)
//    Check *= 2;
//if (Check == Num)
//    Console.Write("Is a Power of 2");
//else
//    Console.Write("Not a Power of 2");

//Console.Write("Enter Your Number ");
//int Num = Convert.ToInt32(Console.ReadLine());
//int Count = 0;
//for (int i = 1; i <= Num; i++)
//    if (i % 3 == 0)
//        Count++;
//Console.WriteLine(Count);

//Console.Write("Enter Your Number ");
//int Num = Convert.ToInt32(Console.ReadLine());
//for (int i = 1; i <= Num; i++)
//    if (Num % i == 0)
//        Console.WriteLine(i);

//Console.Write("Enter First Number ");
//int Num1 = Convert.ToInt32(Console.ReadLine());
//Console.Write("Enter Second Number ");
//int Num2 = Convert.ToInt32(Console.ReadLine());
//int Max = 0;
//for (int i = 0; i <= Num1; i++)
//    if (i % Num2 == 0)
//        Max = i;
//if (Max == 0)
//    Console.WriteLine("-1");
//else
//    Console.WriteLine(Max);

//Console.Write("Enter First Number ");
//int Num = Convert.ToInt32(Console.ReadLine());
//int Place = 1;
//int Multi = 1;
//while (Place <= Num / 10)
//    Place *= 10;
//while (Place >= 1)
//{
//    int Digit = Num / Place;
//    Multi *= Digit;
//    Num %= Place;
//    Place /= 10;
//}
//Console.Write(Multi);

//Console.Write("Enter First Number ");
//int Num1 = Convert.ToInt32(Console.ReadLine());
//Console.Write("Enter Second Number ");
//int Num2 = Convert.ToInt32(Console.ReadLine());
//Console.Write("Enter Third Number ");
//int Num3 = Convert.ToInt32(Console.ReadLine());
//int Min = 0;
//if (Num1 < Num2 && Num1 < Num3)
//    Min = Num1;
//else if (Num2 < Num1 && Num2 < Num3)
//    Min = Num2;
//else
//    Min = Num3;
//Console.Write(Num1 + Num2 + Num3 - Min);

//Console.Write("Enter First Number ");
//int Num1 = Convert.ToInt32(Console.ReadLine());
//Console.Write("Enter Second Number ");
//int Num2 = Convert.ToInt32(Console.ReadLine());
//Console.Write("Enter Third Number ");
//int Num3 = Convert.ToInt32(Console.ReadLine());
//int Min = 0;
//if (Num1 < Num2 && Num1 < Num3)
//    Min = Num1;
//else if (Num2 < Num1 && Num2 < Num3)
//    Min = Num2;
//else
//    Min = Num3;
//Console.Write(Min);