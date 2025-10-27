using System;

class Program
{  
    public static void IsPalindrome()
    {
        Console.WriteLine("Enter number:");
        int num = Convert.ToInt32(Console.ReadLine());
        int original = num;
        int rem, reverse = 0;

        while (num > 0)
        {
            rem = num % 10;
            reverse = reverse * 10 + rem;
            num = num / 10;
        }

        if (original == reverse)
        {
            Console.WriteLine("It is a palindrome");
        }
        else
        {
            Console.WriteLine("Not a palindrome");
        }
    }
    static void Main()
    
    {
        IsPalindrome();
    }
}
