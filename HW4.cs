//int[] array = [4, 5, 6, 7, 2, 3];
//int factor = 1;
//int itter = 1;
//for (int i = 0; i < array.Length; i++)
//{
//    while (itter <= array[i])
//    {
//        factor *= itter;
//        itter++;
//    }
//    array[i] = factor;
//    factor = 1;
//    itter = 1;
//}
//Console.Write("Array with all elements factored ");
//foreach (int num in array)
//{
//    Console.Write(num + " ");
//}



//List<int> nums = new List<int> { 4, 5, 6, 7, 2, 3 };
//int min = nums[0];
//for (int i = 0; i < nums.Count - 1; i++)
//{
//    if (nums[i] < nums[i + 1])
//    {
//        min = nums[i];
//    }
//}
//nums.Remove(min);
//Console.Write("List with smallest element removed ");
//foreach (int num in nums)
//{
//    Console.Write(num + " ");
//}



//string word = Console.ReadLine();
//char noRepeated = ' ';
//bool isFound = false;
//for (int i = 0; i < word.Length; i++)
//{
//    for (int j = 0; j < word.Length; j++)
//    {
//        if (word[i] == word[j] && i != j)
//        {
//            break;
//        }
//        if (j == word.Length - 1)
//        {
//            noRepeated = word[i];
//            isFound = true;
//            break;
//        }
//    }
//    if (isFound)
//        break;
//}
//Console.Write("First non-repeated letter is " + noRepeated + " ");



//Console.Write("Enter Starting Number ");
//int num1 = int.Parse(Console.ReadLine());
//Console.Write("Enter Ending Number ");
//int num2 = int.Parse(Console.ReadLine());
//string check = "";
//string reversed = "";
//for (int i = num1; i <= num2; i++)
//{
//    check = i.ToString();
//    char[] charArray = check.ToCharArray();
//    Array.Reverse(charArray);
//    reversed = new string(charArray);
//    if (check == reversed)
//        Console.WriteLine(i + " Is Palindrome");
//}



//string word = Console.ReadLine();
//char mostRepeated = ' ';
//int maxCount = 0;
//for (int i = 0; i < word.Length; i++)
//{
//    int currentCount = 0;
//    for (int j = 0; j < word.Length; j++)
//    {
//        if (word[i] == word[j])
//        {
//            currentCount++;
//        }
//    }
//    if (currentCount > maxCount)
//    {
//        maxCount = currentCount;
//        mostRepeated = word[i];
//    }
//}
//Console.Write("Most repeated character is " + mostRepeated + ", found " + maxCount + " times");



//string word = Console.ReadLine();
//string result = "";
//for (int i = 0; i < word.Length; i++)
//{
//    if (word[i] != ' ')
//    {
//        result += word[i];
//    }
//}
//Console.WriteLine("Text without spaces " + result);



//string[] names = ["Charlie", "Benjamin", "Donald", "Jeffrey", "George"];
//char search = char.Parse(Console.ReadLine());
//int count = 0;
//for (int i = 0; i < names.Length; i++)
//{
//    string current = names[i];
//    for (int j = 0; j < current.Length; j++)
//    {
//        if (current[j] == search)
//        {
//            count++;
//        }
//    }
//}
//Console.WriteLine("Searched for " + search + ", found " + count + " times");



//string word = Console.ReadLine();
//string result = "";
//bool removed = false;
//for (int i = 0; i < word.Length; i++)
//{
//    if (word[i] != ' ' || removed)
//    {
//        result += word[i];
//        removed = true;
//    }
//}
//Console.WriteLine("Text with only spaces at the beginning removed " + result);



//int num1 = int.Parse(Console.ReadLine());
//char op = char.Parse(Console.ReadLine());
//while (op != '+' && op != '-' && op != '*' && op != '/')
//{
//    Console.Write("Invalid operator, only +, -,*, and / are allowed ");
//    op = char.Parse(Console.ReadLine());
//}
//int num2 = int.Parse(Console.ReadLine());
//Console.WriteLine("=");
//switch (op)
//{
//    case '+':
//        Console.WriteLine(num1 + num2);
//        break;
//    case '-':
//        Console.WriteLine(num1 - num2);
//        break;
//    case '*':
//        Console.WriteLine(num1 * num2);
//        break;
//    case '/':
//        Console.WriteLine(num1 / num2);
//        break;
//}



//string word = Console.ReadLine();
//char search = 'A';
//int check = 0;
//for (int i = 0; i < word.Length; i++)
//{
//    if (word[i] == search)
//    {
//        check++;
//    }
//}
//if (check > 0) Console.WriteLine("Searched for " + search + ", found " + check + " times");
//else Console.WriteLine("Searched for " + search + ", not found");



//int num = int.Parse(Console.ReadLine());
//while (num < 0 || num % 2 == 1)
//{
//    Console.WriteLine("Invalid number, must be positive and even ");
//    num = int.Parse(Console.ReadLine());
//}
//Console.WriteLine("Number squared is " + num * num);



//string word = Console.ReadLine();
//switch (word)
//{
//    case "Prog":
//        Console.WriteLine("400 hours");
//        break;
//    case "Design":
//        Console.WriteLine("250 hours");
//        break;
//    case "System":
//        Console.WriteLine("200 hours");
//        break;
//    default:
//        Console.WriteLine("Wrong input");
//        break;
//}