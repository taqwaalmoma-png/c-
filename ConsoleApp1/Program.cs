// See https://aka.ms/new-console-template for more information
using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter username:");
            string userName = Console.ReadLine();
            Console.WriteLine("Username is: " + userName);


            int age = 23;
            double product_price = 9.99D;
            char grade = 'A';
            bool isloggedin = true;
            string address = "Jor, Amman";
            float temp = 35.5;

            Console.WriteLine(age);
            Console.WriteLine(product_price);
            Console.WriteLine(grade);
            Console.WriteLine(isloggedin);
            Console.WriteLine(address);
            Console.WriteLine(temp);


        }
    } 
    


}