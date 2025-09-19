// See https://aka.ms/new-console-template for more information

/*Write a function that reverses a string. The input string is given as an array of characters s.

You must do this by modifying the input array in-place. (Problem 344 in leetcode)

Example 1:

Input: s = ["h", "e", "l", "l", "o"]

Output: ["o", "l", "l", "e", "h"]

Example 2:

Input: s = ["H", "a", "n", "n", "a", "h"]

Output: ["h", "a", "n", "n", "a", "H"]*/

// Practice Leet Code 344



public class StringReversal
{
    static void Main()

    {
        Console.WriteLine("Hello reversed is: ");
        char[] s1 = { 'h', 'e', 'l', 'l', 'o' };
        ReverseString(s1);
        Console.WriteLine(string.Join(",", s1)); // o,l,l,e,h

        Console.WriteLine("Hannah reversed is: ");
        char[] s2 = { 'H', 'a', 'n', 'n', 'a', 'h' };
        ReverseString(s2);
        Console.WriteLine(string.Join(",", s2)); // h,a,n,n,a,H
    }

    static void ReverseString(char[] s)
    {
        int left = 0;
        int right = s.Length - 1;

        while (left < right)
        {
            // Swap characters

            char temp = s[left];
            s[left] = s[right];
            s[right] = temp;

            left++;
            right--;
        }
    }
}