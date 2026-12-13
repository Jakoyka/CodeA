//Console.WriteLine("Enter 5 numbers for array");
//int[] array = new int[5];
//int sum = 0;
//int max = 0;

//for (int i = 0; i < array.Length; i++)
//{
//    array[i] = int.Parse(Console.ReadLine());
//}

//Console.Write("Array elements are ");
//foreach (var item in array)
//{
//    Console.Write(item + " ");
//}
//Console.WriteLine();

//for (int i = 0; i < array.Length; i++)
//{
//    sum += array[i];
//    if (array[i] > max)
//    {
//        max = array[i];
//    }
//}
//Console.WriteLine("Sum of all is " + sum);
//Console.WriteLine("Max num is " + max);


//Console.WriteLine("Enter numbers for array");
//int[] array = new int[10];
//int oddCount = 0;
//int evenCount = 0;

//for (int i = 0; i < array.Length; i++)
//{
//    array[i] = int.Parse(Console.ReadLine());
//}

//Console.Write("Even array elements are ");
//foreach (var item in array)
//{
//    if (item % 2 == 0)
//    {
//        Console.Write(item + " ");
//        evenCount++;
//    }
//}
//Console.WriteLine("Count of even elements is " + evenCount);

//Console.Write("Odd array elements are ");
//foreach (var item in array)
//{
//    if (item % 2 == 1)
//    {
//        Console.Write(item + " ");
//        oddCount++;
//    }
//}
//Console.WriteLine("Count of odd elements is " + oddCount);



//Console.WriteLine("Enter your name and surname");
//string name = Console.ReadLine();

//Console.WriteLine(name.ToUpper());
//Console.WriteLine(name.ToLower());
//Console.WriteLine(name.Trim());
//Console.WriteLine(name.Length);



//Console.WriteLine("Enter your text");
//string text = Console.ReadLine();
//Console.WriteLine("What are you searching for?");
//string search = Console.ReadLine();

//bool found = text.Contains(search);
//Console.WriteLine(found ? "Found" : "No such thing");

//Console.WriteLine("Starts at " + text.IndexOf(search));

//Console.WriteLine("Wanna replace it? y/n");
//string replace = Console.ReadLine();
//if (replace == "y")
//{
//    Console.WriteLine("What do you want to replace it with?");
//    string replacement = Console.ReadLine();
//    text = text.Replace(search, replacement);
//    Console.WriteLine("New text is -> " + text);
//}
//else
//{
//    Console.WriteLine("No changes made");
//}



//int Calculate(int a)
//{
//    return a * a;
//}
//Console.WriteLine("Enter a number to calculate");
//int number = int.Parse(Console.ReadLine());
//Console.WriteLine("Square of the number is " + Calculate(number));



//void PrintInfo(string text1 = null, string text2 = null)
//{
//    if (text1 == null)
//    {
//        Console.WriteLine("Hello");
//    }
//    else if (text2 == null)
//    {
//        Console.WriteLine(text1);
//    }
//    else
//    {
//        Console.WriteLine(text1 + " " + text2);
//    }
//}
//PrintInfo();
//PrintInfo("Javad");
//PrintInfo("Javad", "Gurbanov");



//var a = 5;
//Console.WriteLine("a =  " + a);     //We have a variable a with value 5
//var b = a;
//Console.WriteLine("b =  a");        //We have a variable b with value of a
//b = 10;
//Console.WriteLine("b =  " + b);     //we changed b to 10
//Console.WriteLine("a =  " + a);     //a didn't change because a and b are value types, not reference types



//Console.WriteLine("Initial: ");
//int[] array = [1, 2, 3, 4, 5];  //We have an array
//foreach (var item in array)
//{
//    Console.Write(item + " ");
//}
//Console.WriteLine("");
//var a = array;                  //We have a reference to the same array
//a[1] = 10;                      //We change the second element of a to 10
//Console.WriteLine("");
//Console.WriteLine("After change:");
//Console.Write("a: ");
//foreach (var item in a)         //We print the elements of a
//{
//    Console.Write(item + " ");
//}
//Console.Write("/ array: ");
//foreach (var item in array)     //We print the elements of array, they are the same because a is a reference, not a separate value
//{
//    Console.Write(item + " ");
//}



//Console.WriteLine("How many numbers do you want to enter?");
//int i = int.Parse(Console.ReadLine());

//Console.WriteLine("Enter the numbers ");
//int[] array = new int[i];
//for (int j = 0; j < array.Length; j++)
//{
//    array[j] = int.Parse(Console.ReadLine());
//}

//int Sum(params int[] array)
//{
//    int sum = 0;
//    for (int i = 0; i < array.Length; i++)
//    {
//        sum += array[i];
//    }
//    return sum;
//}
//Console.WriteLine("Sum is " + Sum(array));



//int Increase(ref int a)
//{
//    a *= 10;
//    return a;
//}
//int num1 = 12;
//Console.WriteLine("Before Increase  num1 = " + num1);
//Increase(ref num1);
//Console.WriteLine("After Increase   num1 = " + num1);

//Console.WriteLine();

//int GetNumber(out int a)
//{
//    a = 10;
//    a *= 2;
//    return a;
//}
//Console.WriteLine("Before GetNumber num2 doesn't exist");
//GetNumber(out int num2);
//Console.WriteLine("After GetNumber  num2 = " + num2);



//Console.WriteLine("Enter your text");
//string text = Console.ReadLine();

//string[] words = text.Split(' ');
//Console.WriteLine("Words in the text are " + words.Length);

//string longestWord = words.OrderByDescending(word => word.Length).First();
//Console.WriteLine("Longest word is -> " + longestWord);

//string withoutSpaces = text.Replace(" ", "");
//Console.WriteLine("Text without spaces is -> " + withoutSpaces);

//string reversedText = new string(text.Reverse().ToArray());
//Console.WriteLine("Text reversed is -> " + reversedText);



//bool IsPalindrome(string text)          //??? how is that possible
//{
//    string reversedText = new string(text.Reverse().ToArray());
//    return text.ToLower() == reversedText.ToLower();
//}
//Console.WriteLine(IsPalindrome(Console.ReadLine()));



//void Swap(ref int num1, ref int num2)
//{
//    int temp = num1;
//    num1 = num2;
//    num2 = temp;
//}
//int num1 = 12;
//int num2 = 24;
//Swap(ref num1, ref num2);
//Console.WriteLine(num1.ToString() + " " + num2.ToString());