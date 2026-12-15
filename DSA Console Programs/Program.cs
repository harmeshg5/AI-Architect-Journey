using System;

class Program
{
    public static void Main
    (string[] args)
    {
        Console.WriteLine("Hello World!");

        int largest = FindLargest(10, 20);
        Console.WriteLine("The largest number is: " + largest);

        string numberType = CheckNumber(-5);
        Console.WriteLine("The number is: " + numberType);

        int square, cube;
        FindSquareAndCube(3, out square, out cube);

    }

    // 1. Find the largest of two numbers
    public static int FindLargest(int num1, int num2)
    {
        if (num1 > num2)
        {
            return num1;
        }
        else
        {
            return num2;
        }
    }

    // 2. Check whether a number is positive, negative or zero
    public static string CheckNumber(int num)
    {
        if (num == 0)
        {
            return "Zero";
        }
        else if (num > 0)
        {
            return "Positive";
        }
        else
        {
            return "Negative";
        }
    }

    // 3. Find the square and cube of a number
    public static int FindSquareAndCube(int num, out int square, out int cube)
    {
        if (num > 0)
        {
            square = num * num;
            cube = num * num * num;
            return num;
        }
        square = 0;
        cube = 0;
        return 0;
    }

    // 4. Swap two numbers
    public static void SwapNumbers(int num1, int num2)
    {
        int temp = num1;
        num1 = num2;
        num2 = temp;
        Console.WriteLine("After swapping: num1 = " + num1 + ", num2 = " + num2);
    }

    // 5. Calculate the average of three numbers
    public static double CalculateAverage(int num1, int num2, int num3)
    {
        return (num1 + num2 + num3) / 3.0;
    }

}