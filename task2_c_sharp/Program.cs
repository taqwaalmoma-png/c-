using System;
using System.Linq;
namespace HelloWorldApplication
{
    class HelloWorld
    {
        static void Main(string[] args)
        {
            string[] fruits ={ "apple", "banana", "mango", "orange", "pineapple" };
            Console.WriteLine("fruit at index 0 : " + fruits[0]);
            Console.WriteLine("fruit at index 1 : " + fruits[1]);
            Console.WriteLine("fruit at index 2 : " + fruits[2]);
            Console.WriteLine("fruit at index 3 : " + fruits[3]);
            Console.WriteLine("fruit at index 4 : " + fruits[4]);
            Console.WriteLine(fruits.Length);


            //Q2 and Q4
            int [] array_of_numbers = new int [5];
            for (int i = 0; i < 5; i++) {

                Console.WriteLine("enter the value of array_of_numbers [ " + i + " ] " );
                array_of_numbers[i]= Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("the original values of array_of_numbers are : "+ array_of_numbers);
            Array.Reverse(array_of_numbers); // Reverses elements from index 1 to index 4
            Console.WriteLine(string.Join(", ", array_of_numbers));

            // Q4
            int count_array_of_numbers = array_of_numbers.Count();
            int sum_array_of_numbers = array_of_numbers.Sum();
            double avg_array_of_numbers = array_of_numbers.Average();
            int max_array_of_numbers = array_of_numbers.Max();
            int min_array_of_numbers = array_of_numbers.Min();

            Console.WriteLine("count_array_of_numbers =  "+ count_array_of_numbers);
            Console.WriteLine("sum_array_of_numbers =  " + sum_array_of_numbers);
            Console.WriteLine("avg_array_of_numbers =  " + avg_array_of_numbers);
            Console.WriteLine("max_array_of_numbers =  " + max_array_of_numbers);
            Console.WriteLine("min_array_of_numbers =  " + min_array_of_numbers);

            // Q3
            string[] colors = {"red","blue","green","rose","yellow","ruby" };
            int occ_num= colors.Count(c => c.StartsWith("R"));
            Console.WriteLine(occ_num);

        }
    }
}

