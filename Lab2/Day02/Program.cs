using System.Drawing;

namespace Day02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 Value vs Reference
            int x = int.Parse(Console.ReadLine());
            int y = x;
            y = 100;
            Console.WriteLine(x);
            Console.WriteLine(y);

            Console.WriteLine("Enter 3 numbers");
            int[] arr1 = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int[] arr2 = arr1;
            arr2[0] = 100;
            Console.WriteLine(arr1[0]);
            Console.WriteLine(arr2[0]);


            #endregion

            #region  Q2 Strings Part1
            Console.WriteLine("Enter Product Name");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Price");
            double price = double.Parse(Console.ReadLine());
            //print four ways
            Console.WriteLine(name + price);
            Console.WriteLine($"product: {name} price :{price}");

            //Part2
            Console.WriteLine("Enter Word");
            string word = Console.ReadLine();
            int count = 0;
            foreach (char i in word)

            {
                char ch = char.ToLower(i);
                if (i == 'a' || i == 'e' || i == 'i' || i == 'o' || i == 'u')
                {
                    count++;
                }

            }
            Console.WriteLine(count);


            #endregion

            #region Q3 Value-Type Casting part1
            Console.WriteLine("Enter Number");
            double number = double.Parse(Console.ReadLine());
            Console.WriteLine(number);
            int number2 = (int)number;
            Console.WriteLine(number2);
            //part2
            int big = int.MaxValue;
            big++;
            Console.WriteLine(big);

            big = int.MaxValue;
            Console.WriteLine(checked(big + 1));

            #endregion

            #region Q4
            Console.WriteLine("Enter name and age");
            string name = Console.ReadLine();
            int age = int.Parse(Console.ReadLine());
            object age2 = (object)age;
            age = 21;
            Console.WriteLine(age);
            Console.WriteLine(age2);
            int age3 = (int)age2;
            Console.WriteLine(age3);

            object name2 = (object)name;

            var name3 = name2;
            Console.WriteLine(name3);
            string name4 = name2 as string;
            Console.WriteLine(name4);


            dynamic age2 = age;

            age2 = name;
            name2 = name;

            Console.WriteLine(age2);
            Console.WriteLine(name2);



            #endregion
            #region Q4 1-D Arrays

            int[] arr1 = Console.ReadLine().Split().Select(int.Parse).Take(5).ToArray();
            int max = 0;
            int min = int.MaxValue;
            int sum = 0;

            for (int i = 0; i < arr1.Length; i++)
            {
                if (arr1[i] > max)
                {
                    max = arr1[i];

                }
                if (arr1[i] < min)
                {
                    min = arr1[i];
                }

                sum = sum + arr1[i];


            }
            Console.WriteLine(max);
            Console.WriteLine(min);
            int sum2 = sum;
            double average = sum2 / 5.0;
            Console.WriteLine(average);
            Console.WriteLine(sum2);

            #region Q6 2-D Arrays part1

            int[,] matrix = new int[2, 3];
            int sum = 0;

            Console.WriteLine("Enter 6 numbers:");

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    matrix[i, j] = int.Parse(Console.ReadLine());
                    sum += matrix[i, j];
                }
            }

         
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("Sum = " + sum);

           
            //part2
           
            int[,] array2dim = new int[2, 3];
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"Enter element [{i},{j}]: ");
                    array2dim[i, j] = int.Parse(Console.ReadLine());
                    sum += array2dim[i, j];

                }
            }

                #endregion


            #region  Q7
            string? name = Console.ReadLine();
            if (name == null)
            {
                Console.WriteLine("Hello, Guest");
            }
            else
            {
                Console.WriteLine($"hello{name}");
            }

            Console.Write("Enter first number: ");
            string? input1 = Console.ReadLine();

            Console.Write("Enter second number: ");
            string? input2 = Console.ReadLine();

            if (int.TryParse(input1, out int num1) &&
                int.TryParse(input2, out int num2))
            {
                Console.WriteLine($"Sum = {num1 + num2}");
            }
            else
            {
                Console.WriteLine("Invalid input");
            }
             #endregion
        }
    }
}
