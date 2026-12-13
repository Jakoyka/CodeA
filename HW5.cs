#region Part 1
//void Divisible(int num)
//{
//    if (num % 3 == 0 && num % 7 == 0)
//    {
//        Console.WriteLine(num + " is divisible by 3 and 7");
//        return;
//    }
//    Console.WriteLine(num + " is not divisible by 3 and 7");
//}
//Divisible(int.Parse(Console.ReadLine()));



//int Singles(int num1, int num2)
//{
//    int count = 0;
//    while (num1 < num2)
//    {
//        if (num1 % 2 == 1)
//        {
//            count++;
//        }
//        num1++;
//    }
//    return count;
//}
//Console.WriteLine(Singles(int.Parse(Console.ReadLine()), int.Parse(Console.ReadLine())));



//int SinglesSum(int num1, int num2)
//{
//    int sum = 0;
//    while (num1 < num2)
//    {
//        if (num1 % 2 == 1)
//        {
//            sum+=num1;
//        }
//        num1++;
//    }
//    return sum;
//}
//Console.WriteLine(SinglesSum(int.Parse(Console.ReadLine()), int.Parse(Console.ReadLine())));



//string Primes(int num)
//{
//    int check = 0;
//    for (int i = 1; i <= num; i++)
//        if (num % i == 0)
//            check++;
//    if (check <= 2 && check > 0)
//        return "Is Prime";
//    else
//        return "Not Prime";
//}
//Console.Write(Primes(int.Parse(Console.ReadLine())));



//int[] array = [1, 2, 3, 4, 5, 6, 7, 8, 9];
//int SumOfEvens(int[] array)
//{
//    int sum = 0;
//    for (int i = 0; i < array.Length; i++)
//    {
//        if (array[i] % 2 == 0)
//        {
//            sum += array[i];
//        }
//    }
//    return sum;
//}
//Console.WriteLine(SumOfEvens(array));
#endregion

#region Part 2
//void Square(int num)
//{
//    int square = num * num;
//    Console.WriteLine("The square of " + num + " is " + square);
//}
//Square(int.Parse(Console.ReadLine()));



//void Square(int num) { Console.WriteLine("The square of " + num + " is " + (num * num)); }
//Square(int.Parse(Console.ReadLine()));



//int[] array = [1, 2, 3, 4, 5, 6, 7, 8, 9];
//int[] SquareArray(int[] array)
//{
//    for (int i = 0; i < array.Length; i++)
//    {
//        array[i] *= array[i];
//    }
//    return array;
//}
//foreach (int num in SquareArray(array))
//{
//    Console.Write(num + " ");
//}



//string SpaceRemover(string word)
//{
//    string result = "";
//    for (int i = 0; i < word.Length; i++)
//    {
//        if (word[i] != ' ')
//        {
//            result += word[i];
//        }
//    }
//    return result;
//}
//Console.WriteLine("Text without spaces " + SpaceRemover(Console.ReadLine()));



//int[] nums = [1, 5, 7];
//int[] Append(int[] nums, int num)
//{
//    int[] newArray = new int[nums.Length + 1];
//    for (int i = 0; i < nums.Length; i++)
//    {
//        newArray[i] = nums[i];
//    }
//    newArray[newArray.Length - 1] = num;
//    return newArray;
//}
//nums = Append(nums, 3);
//Console.WriteLine("Updated array");
//foreach (int num in nums)
//{
//    Console.Write(num + " ");
//}
#endregion

#region Part 3
//int[] array = [4, 5, 6, 7, 2, 3];
//void FactorArray(int[] array)
//{
//    int factor = 1;
//    int itter = 1;
//    for (int i = 0; i < array.Length; i++)
//    {
//        while (itter <= array[i])
//        {
//            factor *= itter;
//            itter++;
//        }
//        array[i] = factor;
//        factor = 1;
//        itter = 1;
//    }
//}
//FactorArray(array);
//Console.Write("Array with all elements factored ");
//foreach (int num in array)
//{
//    Console.Write(num + " ");
//}



//List<int> nums = new List<int> { 4, 5, 6, 7, 2, 3 };
//void RemoveSmallest(List<int> nums)
//{
//    int min = nums[0];
//    for (int i = 0; i < nums.Count - 1; i++)
//    {
//        if (nums[i] < nums[i + 1])
//        {
//            min = nums[i];
//        }
//    }
//    nums.Remove(min);
//}
//RemoveSmallest(nums);
//Console.Write("List with smallest element removed ");
//foreach (int num in nums)
//{
//    Console.Write(num + " ");
//}



//string word = Console.ReadLine();
//char FirstNonRepeated(string word)
//{
//    char noRepeated = ' ';
//    bool isFound = false;
//    for (int i = 0; i < word.Length; i++)
//    {
//        for (int j = 0; j < word.Length; j++)
//        {
//            if (word[i] == word[j] && i != j)
//            {
//                break;
//            }
//            if (j == word.Length - 1)
//            {
//                noRepeated = word[i];
//                isFound = true;
//                break;
//            }
//        }
//        if (isFound)
//            break;
//    }
//    return noRepeated;
//}
//Console.Write("First non-repeated letter is " + FirstNonRepeated(word) + " ");



//Console.Write("Enter Starting Number ");
//int num1 = int.Parse(Console.ReadLine());
//Console.Write("Enter Ending Number ");
//int num2 = int.Parse(Console.ReadLine());
//void Palindrome(int num1, int num2)
//{
//    string check = "";
//    string reversed = "";
//    for (int i = num1; i <= num2; i++)
//    {
//        check = i.ToString();
//        char[] charArray = check.ToCharArray();
//        Array.Reverse(charArray);
//        reversed = new string(charArray);
//        if (check == reversed)
//            Console.WriteLine(i + " Is Palindrome");
//    }
//}
//Palindrome(num1, num2);



//string word = Console.ReadLine();
//char mostRepeated = ' ';
//int maxCount = 0;
//void MostRepeated(string word)
//{
//    char mostRepeated = ' ';
//    int maxCount = 0;
//    for (int i = 0; i < word.Length; i++)
//    {
//        int currentCount = 0;
//        for (int j = 0; j < word.Length; j++)
//        {
//            if (word[i] == word[j])
//            {
//                currentCount++;
//            }
//        }
//        if (currentCount > maxCount)
//        {
//            maxCount = currentCount;
//            mostRepeated = word[i];
//        }
//    }
//    Console.Write("Most repeated character is " + mostRepeated + ", found " + maxCount + " times");
//}
//MostRepeated(word);



//string RemoveSpaces(string word)
//{
//    string result = "";
//    for (int i = 0; i < word.Length; i++)
//    {
//        if (word[i] != ' ')
//        {
//            result += word[i];
//        }
//    }
//    return result;
//}
//Console.WriteLine("Text without spaces " + RemoveSpaces(Console.ReadLine()));



//string[] names = ["Charlie", "Benjamin", "Donald", "Jeffrey", "George"];
//char search = char.Parse(Console.ReadLine());
//int CountInNames(string[] names, char search)
//{
//    int count = 0;
//    for (int i = 0; i < names.Length; i++)
//    {
//        string current = names[i];
//        for (int j = 0; j < current.Length; j++)
//        {
//            if (current[j] == search)
//            {
//                count++;
//            }
//        }
//    }
//    return count;
//}
//Console.WriteLine("Searched for " + search + ", found " + CountInNames(names, search) + " times");



//string RemoveBeginningSpaces(string word)
//{
//    string result = "";
//    bool removed = false;
//    for (int i = 0; i < word.Length; i++)
//    {
//        if (word[i] != ' ' || removed)
//        {
//            result += word[i];
//            removed = true;
//        }
//    }
//    return result;
//}
//Console.WriteLine("Text with only spaces at the beginning removed " + RemoveBeginningSpaces(Console.ReadLine()));



//int Calculate(int num1, char op, int num2)
//{
//    int result = 0;
//    switch (op)
//    {
//        case '+':
//            result = num1 + num2;
//            break;
//        case '-':
//            result = num1 - num2;
//            break;
//        case '*':
//            result = num1 * num2;
//            break;
//        case '/':
//            result = num1 / num2;
//            break;
//    }
//    return result;
//}
//void Calculator()
//{
//    int num1 = int.Parse(Console.ReadLine());
//    char op = char.Parse(Console.ReadLine());
//    while (op != '+' && op != '-' && op != '*' && op != '/')
//    {
//        Console.Write("Invalid operator, only +, -,*, and / are allowed ");
//        op = char.Parse(Console.ReadLine());
//    }
//    int num2 = int.Parse(Console.ReadLine());
//    Console.WriteLine("=");
//    Console.WriteLine(Calculate(num1, op, num2));
//}
//Calculator();



//int CountLetter(string word, char letter)
//{
//    int check = 0;
//    for (int i = 0; i < word.Length; i++)
//    {
//        if (word[i] == letter)
//        {
//            check++;
//        }
//    }
//    return check;
//}
//int check = CountLetter(Console.ReadLine(), 'A');
//if (check > 0) Console.WriteLine("Searched for A, found " + check + " times");
//else Console.WriteLine("Searched for A, not found");



//int Square(int num)
//{
//    return num * num;
//}
//void EvenNumber()
//{
//    int num = int.Parse(Console.ReadLine());
//    while (num < 0 || num % 2 == 1)
//    {
//        Console.WriteLine("Invalid number, must be positive and even ");
//        num = int.Parse(Console.ReadLine());
//    }
//    Console.WriteLine("Number squared is " + Square(num));
//}
//EvenNumber();



//string GetHours(string word)
//{
//    switch (word)
//    {
//        case "Prog":
//            return "400 hours";
//        case "Design":
//            return "250 hours";
//        case "System":
//            return "200 hours";
//        default:
//            return "Wrong input";
//    }
//}
//Console.WriteLine(GetHours(Console.ReadLine()));
#endregion