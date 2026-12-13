//int[] array = [1, 2, 3, 4, 5, 4, 3, 2, 1];
//int sum = 0;
//for (int i = 0; i < array.Length; i++)
//{
//    sum += array[i];
//}
//Console.WriteLine("Sum of all elements is " + sum);



//int[] array = [1, 2, 3, 4, 5, 4, 3, 2, 1];
//int max = 0;
//for (int i = 0; i < array.Length; i++)
//{
//    if (array[i] > max)
//    {
//        max = array[i];
//    }
//}
//Console.WriteLine("Max element is " + max);



//int[] array = [1, 2, 3, 4, 5, 4, 3, 2, 1];
//int sum = array[0] + array[array.Length - 1];
//Console.WriteLine("Sum of first and last elements is " + sum);



//Console.Write("Enter a number ");
//int num = int.Parse(Console.ReadLine());
//int power = 1;
//while (power < num)
//{
//    power *= 2;
//}
//if (power == num)
//{
//    Console.WriteLine(num + " is a power of 2");
//}
//else
//{
//    Console.WriteLine(num + " is not a power of 2");
//}



//Console.Write("Enter a number ");
//int num = int.Parse(Console.ReadLine());
//int digits = 1;
//for (int i = 1; i < num / 10; i *= 10)
//    digits++;
//Console.WriteLine(num + " has " + digits + " digits");



//int[] array = [10, 20, 30, 40, 50, 60, 70, 80, 90];
//Console.Write("Enter a number to search for ");
//int num = int.Parse(Console.ReadLine());
//for (int i = 0; i < array.Length; i++)
//{
//    if (array[i] == num)
//    {
//        Console.WriteLine(num + " found at index " + i);
//        break;
//    }
//    if (i == array.Length - 1)
//    {
//        Console.WriteLine("-1");
//    }
//}



//int[] array = [10, -20, 30, -40, 50, -60, 70, -80, 90];
//for (int i = 0; i < array.Length; i++)
//{
//    if (array[i] >= 0)
//    {
//        array[i] += 2;
//    }
//}
//Console.Write("Added 2 to all positive numbers ");
//foreach (int num in array)
//{
//    Console.Write(num + " ");
//}



//int[] array = [1, 1, 1, 1, 1, 2, 2, 2, 2, 3, 3, 3, 4, 4 ,5];
//Console.Write("Enter a number to search for ");
//int num = int.Parse(Console.ReadLine());
//int count = 0;
//for (int i = 0; i < array.Length; i++)
//{
//    if (array[i] == num)
//    {
//        count++;
//    }
//}
//Console.WriteLine("Searched for " + num + " found " + count + " times");



//int[] array = [10, 20, 30, 40, 50];
//Array.Reverse(array);
//foreach (int num in array)
//{
//    Console.Write(num + " ");
//}



//int[] array = [4, 5, 6, 7, 2, 3];
//int min = array[0];
//for (int i = 0; i < array.Length; i++)
//{
//    if (array[i] < min)
//    {
//        min = array[i];
//    }
//}
//Console.WriteLine("Min element is " + min);