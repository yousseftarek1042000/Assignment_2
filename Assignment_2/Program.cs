using System.Security.Cryptography;

namespace Assignment_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Question 1

            //Console.WriteLine("Enter your number: ");
            //int number = Convert.ToInt32(Console.ReadLine());
            //if(number % 3 == 0 && number % 4 == 0)
            //{
            //    Console.WriteLine("Yes");
            //}
            //else
            //{
            //    Console.WriteLine("No");
            //}


            // Question 2

            //Console.WriteLine("Enter your number: ");
            //int number = Convert.ToInt32(Console.ReadLine());

            //if(number < 0)
            //{
            //    Console.WriteLine("Negative");
            //}
            //else
            //{
            //    Console.WriteLine("Positive");
            //}


            //Question 3

            //Console.WriteLine("Enter first nimber");
            //int num1 = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Enter second number");
            //int num2 = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Enter therd number");
            //int num3 = Convert.ToInt32(Console.ReadLine());

            //int max = Math.Max(num1,Math.Max(num2,num3));
            //int min = Math.Min(num1,Math.Min(num2,num3));

            //Console.WriteLine("Max element: " + max);
            //Console.WriteLine("Min element: " + min);


            //Question 4

            //Console.WriteLine("Enter your number: ");
            //int number = Convert.ToInt32(Console.ReadLine());

            //if (number %2 == 0) 
            //{
            //    Console.WriteLine("Number is even");
            //}
            //else
            //{
            //    Console.WriteLine("Number is odd");
            //}

            //Question 5

            //Console.WriteLine("Enter your letter: ");
            //string letter = Console.ReadLine();

            //if(letter == "e" || letter == "a" || letter == "I" 
            //    || letter == "o" || letter == "u")
            //{
            //    Console.WriteLine("Vowel");
            //}
            //else
            //{
            //    Console.WriteLine("Consonant");
            //}

            //Question 6

            //Console.WriteLine("Enter your number");
            //int number = Convert.ToInt32(Console.ReadLine());

            //for (int i = 0; i <= number; i++)
            //{
            //    Console.WriteLine(i);
            //}

            //Question 7

            //Console.WriteLine("Enter Your number: ");
            //int number = Convert.ToInt32(Console.ReadLine());

            //for(int i = 0; i < 12; i ++)
            //{

            //    Console.WriteLine(number * i);

            //}

            //Question 8

            //Console.WriteLine("Enter your number: ");
            //int number = Convert.ToInt32(Console.ReadLine());

            //for(int i = 0; i < number; i++)
            //{
            //    if( i % 2 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }

            //}


            //Question 9

            //Console.WriteLine("Enter your Base number: ");
            //int BaseNum = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter your power number: ");
            //int PowerNum = Convert.ToInt32(Console.ReadLine());

            //double Result = Math.Pow(BaseNum, PowerNum);
            //Console.WriteLine(Result);

            //Question 10

            //int[] marks = new int [5];
            //int total = 0;

            //for(int i = 0; i < marks.Length; i++) 
            //{
            //    Console.WriteLine("Enter Marks of five subjects: ");
            //    marks[i] = Convert.ToInt32(Console.ReadLine());
            //    total += marks[i];
            //}

            //double AVG = total / 5;
            //double percentage = (total / 500) * 100;

            //Console.WriteLine("Total marks: " + total);
            //Console.WriteLine("Average Marks: " + AVG);
            //Console.WriteLine("Percentage: " + percentage);

            //Question 11

            //Console.WriteLine("Enter month number: ");
            //int month = Convert.ToInt32(Console.ReadLine());

            //int days;

            //switch(month) 
            //{
            //    case 1:
            //    case 3:
            //    case 5:
            //    case 7:
            //    case 8:
            //    case 10:
            //    case 12:
            //        days = 31;
            //        break;

            //    case 4:
            //    case 6:
            //    case 9:
            //    case 11:
            //        days = 30;
            //        break;

            //    case 2:
            //        days = 28;
            //        break;

            //    default:
            //        Console.WriteLine("Invalid month number!");
            //        return;


            //}

            //Console.WriteLine("Number of days = " + days);

            //Question 12

            //Console.WriteLine("Enter first number: ");
            //int num1 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter second number: ");
            //int num2 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter operator (+, -, *, /)");
            //char op = Convert.ToChar(Console.ReadLine());

            //double result;

            //switch(op) 
            //{
            //    case '+':
            //        result = num1 + num2;   
            //        Console.WriteLine("Result: " + result); 
            //        break;

            //    case '-':
            //        result = num1 - num2;
            //        Console.WriteLine("Result: " + result);
            //        break;

            //        case '*':
            //        result = num1 * num2;
            //        Console.WriteLine("Result: " + result);
            //        break;

            //        case '/':

            //        if(num2 != 0)
            //        {
            //            result = num1 / num2;
            //            Console.WriteLine("Result: " + result);
            //        }
            //        else
            //        {
            //            Console.WriteLine("Error: Division by zero is not allowed!");
            //        }
            //        break;

            //    default:
            //        Console.WriteLine("Invalid operator!");
            //        break;

            //}

            //Question 13

            //Console.Write("Enter a string: ");
            //string input = Console.ReadLine();

            //char[] charArray = input.ToCharArray();
            //Array.Reverse(charArray);
            //string reversed = new string(charArray);

            //Console.WriteLine("Reversed string: " + reversed);

            //Question 14

            //Console.Write("Enter an integer: ");
            //int number = Convert.ToInt32(Console.ReadLine());

            //int reversed = 0;
            //while (number != 0)
            //{
            //    int digit = number % 10;      
            //    reversed = reversed * 10 + digit; 
            //    number /= 10;                 
            //}

            //Console.WriteLine("Reversed number = " + reversed);

            //Question 15


            //Console.Write("Input starting number of range: ");
            //int start = Convert.ToInt32(Console.ReadLine());

            //Console.Write("Input ending number of range: ");
            //int end = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("The prime numbers between {0} and {1} are:", start, end);

            //for (int num = start; num <= end; num++)
            //{
            //    if (IsPrime(num))
            //    {
            //        Console.Write(num + " ");
            //    }
            //}

            //Console.WriteLine();


            //Question 16

            //Console.Write("Enter a number to convert: ");
            //int number = Convert.ToInt32(Console.ReadLine());

            //string binary = "";

            //int n = number;
            //while (n > 0)
            //{
            //    int remainder = n % 2;
            //    binary = remainder + binary; 
            //    n /= 2;
            //}

            //Console.WriteLine("The Binary of {0} is {1}", number, binary);

            //Question 17

            //Console.Write("Enter x1: ");
            //double x1 = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter y1: ");
            //double y1 = Convert.ToDouble(Console.ReadLine());

            //Console.Write("Enter x2: ");
            //double x2 = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter y2: ");
            //double y2 = Convert.ToDouble(Console.ReadLine());

            //Console.Write("Enter x3: ");
            //double x3 = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter y3: ");
            //double y3 = Convert.ToDouble(Console.ReadLine());


            //if ((x2 - x1) * (y3 - y1) == (x3 - x1) * (y2 - y1))
            //{
            //    Console.WriteLine("The points lie on a single straight line.");
            //}
            //else
            //{
            //    Console.WriteLine("The points do NOT lie on a single straight line.");

            //}


            //Question 18

            //Console.Write("Enter time taken by the worker (in hours): ");
            //double hours = Convert.ToDouble(Console.ReadLine());

            //if (hours >= 2 && hours <= 3)
            //{
            //    Console.WriteLine("The worker is highly efficient.");
            //}
            //else if (hours > 3 && hours <= 4)
            //{
            //    Console.WriteLine("The worker is instructed to increase their speed.");
            //}
            //else if (hours > 4 && hours <= 5)
            //{
            //    Console.WriteLine("The worker is provided with training to enhance their speed.");
            //}
            //else if (hours > 5)
            //{
            //    Console.WriteLine("The worker is required to leave the company.");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input. Time should be 2 hours or more.");
            //}


            //Question 19


            //Console.Write("Enter the size of the identity matrix (n): ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //for (int i = 0; i < n; i++)  
            //{
            //    for (int j = 0; j < n; j++)  
            //    {
            //        if (i == j)
            //            Console.Write("1 ");
            //        else
            //            Console.Write("0 ");
            //    }
            //    Console.WriteLine(); 
            //}

            //Question 20

            //Console.Write("Enter number of elements in the array: ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr = new int[n];
            //int sum = 0;

            //Console.WriteLine("Enter the elements:");

            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write("Element[{0}]: ", i);
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //    sum += arr[i];
            //}

            //Console.WriteLine("\nThe sum of all elements of the array is: " + sum);

            //Question 21

            //Console.Write("Enter the size of the arrays: ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr1 = new int[n];
            //int[] arr2 = new int[n];
            //int[] merged = new int[2 * n];

            //Console.WriteLine("\nEnter elements of first array:");
            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write("arr1[{0}] = ", i);
            //    arr1[i] = Convert.ToInt32(Console.ReadLine());
            //    merged[i] = arr1[i];
            //}

            //Console.WriteLine("\nEnter elements of second array:");
            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write("arr2[{0}] = ", i);
            //    arr2[i] = Convert.ToInt32(Console.ReadLine());
            //    merged[n + i] = arr2[i];
            //}


            //Array.Sort(merged);

            //Console.WriteLine("\nMerged array in ascending order:");
            //foreach (int val in merged)
            //{
            //    Console.Write(val + " ");
            //}
            //Console.WriteLine();


            //Question 22

            //Console.Write("Enter number of elements in the array: ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr = new int[n];
            //bool[] visited = new bool[n];  

            //Console.WriteLine("\nEnter the elements:");
            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write("Element[{0}]: ", i);
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //    visited[i] = false;
            //}

            //Console.WriteLine("\nFrequency of each element:");
            //for (int i = 0; i < n; i++)
            //{
            //    if (visited[i]) continue;  

            //    int count = 1;
            //    for (int j = i + 1; j < n; j++)
            //    {
            //        if (arr[i] == arr[j])
            //        {
            //            count++;
            //            visited[j] = true; 
            //        }
            //    }
            //    Console.WriteLine(arr[i] + " occurs " + count + " time(s).");
            //}


            //Question 23

            //Console.Write("Enter number of elements in the array: ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr = new int[n];

            //Console.WriteLine("\nEnter the elements:");
            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write("Element[{0}]: ", i);
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //int max = arr[0];
            //int min = arr[0];

            //for (int i = 1; i < n; i++)
            //{
            //    if (arr[i] > max)
            //        max = arr[i];
            //    if (arr[i] < min)
            //        min = arr[i];
            //}

            //Console.WriteLine("\nMaximum element = " + max);
            //Console.WriteLine("Minimum element = " + min);

            //Question 24

            //Console.Write("Enter the number of elements in the array: ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr = new int[n];

            //Console.WriteLine("Enter the elements of the array:");
            //for (int i = 0; i < n; i++)
            //{
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //if (n < 2)
            //{
            //    Console.WriteLine("Array must have at least two elements.");
            //    return;
            //}

            //int first = int.MinValue;
            //int second = int.MinValue;

            //for (int i = 0; i < n; i++)
            //{
            //    if (arr[i] > first)
            //    {
            //        second = first;
            //        first = arr[i];
            //    }
            //    else if (arr[i] > second && arr[i] != first)
            //    {
            //        second = arr[i];
            //    }
            //}

            //if (second == int.MinValue)
            //{
            //    Console.WriteLine("There is no second largest element (all elements may be equal).");
            //}
            //else
            //{
            //    Console.WriteLine("The second largest element is: " + second);
            //}

            //Question 25

            //Console.Write("Enter the size of the array (N): ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr = new int[n];

            //Console.WriteLine("Enter the elements of the array:");
            //for (int i = 0; i < n; i++)
            //{
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //}


            //Dictionary<int, int> firstIndex = new Dictionary<int, int>();
            //int maxDistance = -1;
            //int valueWithMaxDistance = -1;

            //for (int i = 0; i < n; i++)
            //{
            //    if (!firstIndex.ContainsKey(arr[i]))
            //    {

            //        firstIndex[arr[i]] = i;
            //    }
            //    else
            //    {

            //        int distance = i - firstIndex[arr[i]] - 1;

            //        if (distance > maxDistance)
            //        {
            //            maxDistance = distance;
            //            valueWithMaxDistance = arr[i];
            //        }
            //    }
            //}

            //if (maxDistance == -1)
            //{
            //    Console.WriteLine("No two equal elements found.");
            //}
            //else
            //{
            //    Console.WriteLine($"The longest distance is {maxDistance} cells between two '{valueWithMaxDistance}' values.");
            //}

            //Question 26

            //Console.Write("Enter a sentence: ");
            //string input = Console.ReadLine();

            //Console.WriteLine(string.Join(" ", input.Split(' ').Reverse()));

            //Question 27

            //Console.Write("Enter the size of the array: ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr = new int[n];

            //Console.WriteLine("Enter the elements of the array:");
            //for (int i = 0; i < n; i++)
            //{
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //Console.WriteLine("Array in Reverse Order:");
            //for (int i = n - 1; i >= 0; i--)
            //{
            //    Console.Write(arr[i] + " ");
            //}


        }

        static bool IsPrime(int number)
        {
            if (number < 2)
                return false;

            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }
    }
}
