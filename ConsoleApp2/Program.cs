using System.Threading.Channels;
using System.Transactions;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Task 1\n");
            int[] arr = [4, 5, 0, 1, 6, 2, 0, 3, 0, 9];
            foreach (int num in arr)
            {
                Console.Write($"{num} ");
            }
            Console.WriteLine();

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == 0) arr[i] = -1;
            }

            Array.Sort(arr);
            Array.Reverse(arr);

            foreach (int num in arr)
            {
                Console.Write($"{num} ");
            }
            Console.WriteLine();
            Console.Write("\n> ");
            Console.ReadLine();
            Console.Clear();

            Console.WriteLine("Task 2\n");
            int[] arr2 = [2, -2, 4, 8, -14, -7, 0, 2, -1, 10];
            foreach (int num in arr2)
            {
                Console.Write($"{num} ");
            }
            Console.WriteLine();

            Array.Sort(arr2);

            foreach (int num in arr2)
            {
                Console.Write($"{num} ");
            }
            Console.WriteLine();
            Console.Write("\n> ");
            Console.ReadLine();
            Console.Clear();

            Console.WriteLine("Task 3\n");
            int[] arr3 = [12, 7, 5, 33, 12, 48, 5, 91, 7, 64, 5, 2, 73, 19, 12, 86, 40, 7, 55, 27];
            int arr3Counter = 0;

            Console.Write("Enter num: ");
            int input = Convert.ToInt32(Console.ReadLine());

            foreach (int num in arr3)
            {
                if (num == input) arr3Counter++;
            }

            Console.WriteLine($"Num({input}) count = {arr3Counter}");
            Console.Write("\n> ");
            Console.ReadLine();
            Console.Clear();

            Console.WriteLine("Task 4\n");
            int row = 4;
            int col = 4;
            int[,] array = {
            {1, 2, 3, 4},
            {5, 6, 7, 8},
            {9, 0, 1, 2},
            {3, 4, 5, 6} 
            };

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    Console.Write($"{array[i, j]} ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            Console.Write("Enter col1: ");
            int col1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter col2: ");
            int col2 = Convert.ToInt32(Console.ReadLine());
            col1--;
            col2--;
            Console.WriteLine();

            for (int i = 0; i < row; i++)
            {
                int temp = array[i, col1];
                array[i, col1] = array[i, col2];
                array[i, col2] = temp;
            }

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    Console.Write($"{array[i, j]} ");
                }
                Console.WriteLine();
            }
        }
    }
}