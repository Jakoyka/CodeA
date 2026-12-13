//int[] Positive(ref int[] array)
//{
//    for (int i = 0; i < array.Length; i++)
//    {
//        if (array[i] < 0)
//            array[i] *= -1;
//    }
//    return array;
//}
//int[] array = [1, -2, 3, -4, 5, -6, 7, -8, 9];
//Positive(ref array);
//foreach (int num in array)
//{
//    Console.WriteLine(num);
//}



//string Repeat(string word, int count = 1)
//{
//    string result = "";
//    for (int i = 0; i < count; i++)
//    {
//        result += word;
//    }
//    return result;
//}
//Console.WriteLine(Repeat("Ha!"));
//Console.WriteLine(Repeat("Ha!", 2));
//Console.WriteLine(Repeat("Ha!", 3));



//char[] RemoveRepeated(string text)
//{
//    char[] distinct = text.Distinct().ToArray();
//    return distinct;
//}
//Console.WriteLine(RemoveRepeated("HHHelllo Wooorllld"));



//void PrintWords(string text)
//{
//    string[] words = text.Split(' ');
//    foreach (string word in words)
//    {
//        Console.WriteLine(word);
//    }
//}
//Console.Write("Enter text: ");
//PrintWords(Console.ReadLine());



//string FirstFour(string text)
//{
//    if (text.Length < 4)
//        return text;
//    return text.Substring(0, 4);
//}
//Console.Write("Enter text: ");
//Console.WriteLine(FirstFour(Console.ReadLine()));



//string GetDomain(string email)
//{
//    int index = email.IndexOf('@');
//    return email.Substring(index + 1);
//}
//Console.Write("Enter email: ");
//Console.WriteLine(GetDomain(Console.ReadLine()));



//bool IsOnlyLetters(string text)
//{
//    return text.All(char.IsLetter);
//}
//Console.Write("Enter text: ");
//Console.WriteLine(IsOnlyLetters(Console.ReadLine()));



//string CapitalizeFirst(string text)
//{
//    return char.ToUpper(text[0]).ToString() + text.Substring(1).ToLower();
//}
//Console.Write("Enter text: ");
//Console.WriteLine(CapitalizeFirst(Console.ReadLine()));



//string[] fullnames = ["Charlie Kirk", "Benjamin Netanyahu", "Donald Trump"];
//string[] GetNames(string[] fullnames)
//{
//    string[] names = new string[fullnames.Length];
//    for (int i = 0; i < fullnames.Length; i++)
//    {
//        names[i] = fullnames[i].Split(' ')[0];
//    }
//    return names;
//}
//foreach (string name in GetNames(fullnames))
//{
//    Console.WriteLine(name);
//}



//Console.Write("Enter some text: ");
//string text = Console.ReadLine();
//Console.WriteLine(text.ToUpper());
//Console.WriteLine(text.ToLower());



//Console.Write("Enter some text: ");
//string text = Console.ReadLine();
//Console.WriteLine(word.Length);



//Console.Write("Enter some text: ");
//string text = Console.ReadLine();
//Console.WriteLine(text.Trim());



//Console.Write("Enter a sentence: ");
//string sentence = Console.ReadLine();
//Console.Write("Enter a word: ");
//string word = Console.ReadLine();
//if (sentence.Contains(word))
//    Console.WriteLine("Found");
//else
//    Console.WriteLine("Not found");



//Console.Write("Enter an email: ");
//string email = Console.ReadLine();
//if (email.EndsWith("gmail.com"))
//    Console.WriteLine("Ends with gmail.com");
//else
//    Console.WriteLine("Does not end with gmail.com");



//Console.Write("Enter a sentence: ");
//string sentence = Console.ReadLine();
//Console.WriteLine(sentence.Replace("Java", "C#"));



//Console.Write("Enter a word: ");
//string word = Console.ReadLine();
//Console.WriteLine(word[0]);



//Console.Write("Enter a word: ");
//string word = Console.ReadLine();
//Console.Write("Enter a character: ");
//char symbol = char.Parse(Console.ReadLine());
//int index = word.IndexOf(symbol);
//if (index == -1)
//    Console.WriteLine("Not found");
//else
//    Console.WriteLine(index);



//Console.Write("Enter a character: ");
//char c = char.Parse(Console.ReadLine());
//Console.WriteLine(c);



//Console.Write("Enter a character: ");
//char c = char.Parse(Console.ReadLine());
//Console.WriteLine((int)c);



//Console.Write("Enter a lowercase letter: ");
//char c = char.Parse(Console.ReadLine());
//Console.WriteLine(char.ToUpper(c));



//Console.Write("Enter an uppercase letter: ");
//char c = char.Parse(Console.ReadLine());
//Console.WriteLine(char.ToLower(c));



//Console.Write("Enter a character: ");
//char c = char.Parse(Console.ReadLine());
//if (char.IsLetter(c))
//    Console.WriteLine("Letter");
//else if (char.IsDigit(c))
//    Console.WriteLine("Digit");
//else
//    Console.WriteLine("Other symbol");



//Console.Write("Enter a letter: ");
//char c = char.Parse(Console.ReadLine());
//string vowels = "AaEeIiOoUu";
//if (vowels.Contains(c))
//    Console.WriteLine("Vowel");
//else
//    Console.WriteLine("Consonant");



//Console.Write("Enter a character: ");
//char c = char.Parse(Console.ReadLine());
//if (char.IsDigit(c))
//    Console.WriteLine("Digit");
//else
//    Console.WriteLine("Not Digit");



//Console.Write("Enter first character: ");
//char c1 = char.Parse(Console.ReadLine());
//Console.Write("Enter second character: ");
//char c2 = char.Parse(Console.ReadLine());
//if (c1 == c2)
//    Console.WriteLine("Same");
//else
//    Console.WriteLine("Not same");



//Console.Write("Enter a lowercase letter: ");
//char c = char.Parse(Console.ReadLine());
//string alphabet = "abcdefghijklmnopqrstuvwxyz";
//int position = alphabet.IndexOf(c) + 1;
//Console.WriteLine(position);
