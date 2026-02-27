#region passing by value and reference
//int number = 10;
//Console.WriteLine("Before calling method: " + number);

//ChangeByValue(number);
//Console.WriteLine("After ChangeByValue: " + number);

//ChangeByReference(ref number);
//Console.WriteLine("After ChangeByReference: " + number);
//static void ChangeByValue(int x)
//{
//    x = 50;  // This changes only the copy
//}
//static void ChangeByReference(ref int x)
//{
//    x = 50;  // This changes the original variable
//}
//Console.ReadLine();
#endregion

#region Function that accept 4 parameters
//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("Enter 4 numbers:");

//        int Num1 = int.Parse(Console.ReadLine());
//        int Num2 = int.Parse(Console.ReadLine());
//        int Num3 = int.Parse(Console.ReadLine());
//        int Num4 = int.Parse(Console.ReadLine());

//        Console.WriteLine(Calculate(Num1, Num2, Num3, Num4));
//        Console.ReadLine();

//        Calculate(Num1, Num2, Num3, Num4
//            , out int mul, out int div);

//        Console.WriteLine("Sum of first two numbers: " + mul);
//        Console.WriteLine("Subtraction of last two numbers: " + div);


//    }

//        static string Calculate(int a, int b, int c, int d)
//        {
//            int sum = a + b;
//            int subtract = c - d;

//        return "Sum of first two numbers: " + sum + " , Subtract of last two numbers: " + subtract;
//        }

//       static void Calculate(int a, int b, int c, int d
//                             ,out int multible, out int divid)
//        {
//            multible = a * b;
//            divid = c / d;
//        }
//} 
#endregion

#region calculate the sum of the individual digits
//class program
//{
//    static void Main()
//    {
//        Console.Write("Enter a number: ");
//        int number = int.Parse(Console.ReadLine());

//        int result = SumOfDigits(number);
//        Console.WriteLine("The sum of the digits of the number "
//                         + number + " is: " + result);

//    }
//    static int SumOfDigits(int n)
//    {
//        int sum = 0;
//        while (n != 0)
//        {
//            sum += n % 10;
//            n /= 10;
//        }

//        return sum;
//    }
//} 
#endregion

#region retuns true if it is prime
//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter a number: ");
//        int number = int.Parse(Console.ReadLine());

//        if (IsPrime(number))
//            Console.WriteLine("The number is Prime.");
//        else
//            Console.WriteLine("The number is NOT Prime.");
//    }


//    static bool IsPrime(int n)
//    {
//        if (n <= 1)
//            return false;

//        for (int i = 2; i <= n; i++)
//        {
//            if (n % i == 0)
//                return false;
//        }

//        return true;
//    }
//} 
#endregion

#region MinMaxArray
//class Program
//{
//    static void Main()
//    {
//        int[] numbers = { 5, 2, 9, 1, 7 };

//        int min, max;

//        MinMaxArray(numbers, out min, out max);

//        Console.WriteLine("Minimum value: " + min);
//        Console.WriteLine("Maximum value: " + max);
//    }
//    static void MinMaxArray(int[] arr, out int min, out int max)
//    {
//        min = arr[0];
//        max = arr[0];
//        for (int i = 1; i < arr.Length; i++)
//        {
//            if (arr[i] < min)
//                min = arr[i];
//            if (arr[i] > max)
//                max = arr[i];
//        }
//    }
//}  
#endregion

#region calculate the factorial
//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter a number: ");
//        int number = int.Parse(Console.ReadLine());
//        long result = Factorial(number);
//        Console.WriteLine("Factorial of " + number + " is: " + result);
//        Console.ReadLine();
//    }
//    static long Factorial(int n)
//    {
//        if (n < 0)
//        {
//            Console.WriteLine("Factorial is not defined for negative numbers.");
//            return -1;
//        }


//        long result = 1;

//        for (int i = 1; i <= n; i++)
//        {
//            result *= i;
//        }

//        return result;
//    }
//} 
#endregion

#region ChangeChar
//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter text: ");
//        string TEXT = Console.ReadLine();

//        Console.Write("Enter index: ");
//        int index = int.Parse(Console.ReadLine());

//        Console.Write("Enter new character: ");
//        char newChar = char.Parse(Console.ReadLine());

//        string result = changeChar(TEXT, index, newChar);

//        Console.WriteLine("Modified string: " + result);

//        if (index >= 0 && index < TEXT.Length)
//        {
//            Console.WriteLine("The character at position " + index + " is now: " + result[index]);
//        }

//        Console.ReadLine();
//    }
//    static string changeChar(string text, int index, char newChar)
//    {
//        if (index < 0 || index >= text.Length)
//        {
//            Console.WriteLine("Index is out of range.");
//            return text;
//        }
//        char[] charArray = text.ToCharArray();
//        charArray[index] = newChar;
//        return new string(charArray);
//    }
//}
#endregion