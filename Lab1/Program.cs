namespace LAB1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 
            Console.WriteLine("Enter length");
            int length = int.Parse(Console.ReadLine());
            int area = length * length;
            Console.WriteLine(area);
            #endregion


            #region Q2
            Console.WriteLine("Enter Number");
            int num = int.Parse(Console.ReadLine());
            if (num % 2 == 0)
            {
                Console.WriteLine("Even");

            }
            else
            {
                Console.WriteLine("Odd");
            }
            #endregion


            #region Q3
            int[] grades = { 5, 3, 2, 9, 10 };
            int sum=0;
            for(int i = 0; i < grades.Length; i++)
            {
                 sum += grades[i];
               
            }
            Console.WriteLine(sum);

            #endregion


            #region Q4
             int[] arr=new int[10];
            int evennumbers = 0;
            int oddnumbers = 0;
            Console.WriteLine("Enter 10 numbers");
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i]=int.Parse(Console.ReadLine());
                if(arr[i] % 2 == 0)
                {
                    evennumbers += arr[i];

                }
                else
                {
                    oddnumbers+= arr[i];
                }
               
            }
            Console.WriteLine(evennumbers);
            Console.WriteLine(oddnumbers);
            #endregion


            #region Q5
            Console.WriteLine("Enter number");
            int n=int.Parse(Console.ReadLine());

            string[] result = new string[n+1];
            for (int i = 1;i <= n; i++)
            if(i %5==0 && i % 3== 0)
            {
                    result[i]= "FizzBuzz";
            }
            else if(i% 3 == 0)
                {
                    result[i] = "Fizz";
                }
            else if (i % 5 == 0)
                {
                    result[i] = "Buzz";
                }
            else {
                    result[i] = i.ToString() ;
                    }


            for (int i = 1; i < result.Length; i++)
            {
                Console.WriteLine(result[i]);
            }
            #endregion
            // Parse , Covert
            //convert :بحول اى داتا تايب لااى داتا تايب تانى 
            //Parse : بحول من string to int just

        }
    }
}

