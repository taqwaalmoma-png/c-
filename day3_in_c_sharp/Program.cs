using System;
using System.Collections.Generic;

class Geeks
{
    static void Main()
    {/*
        // Creating a list
        List<string> programming = new List<string>();

        programming.Add("Java");
        programming.Add("Python");
        programming.Add("DSA");
        programming.Insert(3, "C++");

        // Traversing the list
        foreach (string s in programming)
        {
            Console.WriteLine(s);
        }



        // Updating an element
        programming[1] = "SQL";



        // Accessing an element
        Console.WriteLine("Element: " + programming[0]);

        // Updating an element
        programming[1] = "C#";

        // Removing elements
        programming.Remove("Python");
        programming.RemoveAt(0);

        Console.WriteLine("List: " + string.Join(", ", programming));


        List<int> li = new List<int> { 10, 20, 30, 20 };

        Console.WriteLine(li.Contains(20));
        Console.WriteLine(li.IndexOf(20));
        Console.WriteLine(li.LastIndexOf(20));


        List<int> num_list = new List<int> { 30, 10, 40, 20 };
        
        // Sorting elements
        num_list.Sort();
        Console.WriteLine("Sorted: " + string.Join(", ", num_list));

        // Reversing elements
        num_list.Reverse();
        Console.WriteLine("Reversed: " + string.Join(", ", num_list));


        // Removing all elements from list
        num_list.Clear();*/
        /*
        //interpolation
        string firstName = "John";
        string lastName = "Doe";
        string name = $"My full name is: {firstName} {lastName}";
        Console.WriteLine(name);


        // concatination
        string firstName = "John ";
        string lastName = "Doe";
        string name = firstName + lastName;
        programming[1] = toupper(programming[i]);


        string product = "Laptop";
        int quantity = 2;
        double price = 499.99;

        string a = "Product: " + product
            + ", Qty: " + quantity;

        string b = $"Product: {product}, Qty: {quantity}";

        string total = $"Total: {quantity * price:C}";
        

        //string comparison
        string a = "Hello";
        string b = "hello";

        Console.WriteLine(a == b); // False

        bool same = string.Equals(
            a, b,
            StringComparison.OrdinalIgnoreCase
        );
        Console.WriteLine(same); // True

        int result = string.Compare("apple", "banana");
        // result < 0

        */



    
        string text = "  Hello Bayan  ";

        // ToUpper
        Console.WriteLine(text.ToUpper());

        // ToLower
        Console.WriteLine(text.ToLower());

        // Trim
        string cleanText = text.Trim();
        Console.WriteLine(cleanText);

        // Substring
        Console.WriteLine(cleanText.Substring(0, 5));

        // Contains
        Console.WriteLine(cleanText.Contains("Bayan"));

        // Split
        string names = "Bayan,Ahmad,Sara";

        string[] result = names.Split(',');

        foreach (string name in result)
        {
            Console.WriteLine(name);
        }
    }
}
