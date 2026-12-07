/*
Write a program in C# Sharp to count the frequency of each element of an array.
Test Data :
Input the number of elements to be stored in the array :3
Input 3 elements in the array :
element - 0 : 25
element - 1 : 12
element - 2 : 43
Expected Output :
Frequency of all elements of array :
25 occurs 1 times
12 occurs 1 times
43 occurs 1 times
*/
using System;

class Program
{
    static void Main()
    {
        Console.Write("Input the number of elements to be stored in the array: ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"element - {i} : ");
            arr[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Frequency of all elements of array :");
        for (int i = 0; i < n; i++)
        {
            int count = 0;
            for (int j = 0; j < n; j++)
            {
                if (arr[i] == arr[j])
                    count++;
            }
            bool isDuplicate = false;
            for (int k = 0; k < i; k++)
            {
                if (arr[i] == arr[k])
                {
                    isDuplicate = true;
                    break;
                }
            }
            if (!isDuplicate)
                Console.WriteLine($"{arr[i]} occurs {count} times");
        }
    }
}
