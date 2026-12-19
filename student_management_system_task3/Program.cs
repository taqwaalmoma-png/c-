using System;
using System.Linq;
using System.Reflection;
namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("please enter your name: ");
            List<string> names = new List <string> ();
            string student_name=Console.ReadLine();
            student_name.ToUpper().Trim();
            names.Add(student_name);


            Console.WriteLine("please enter your grade: ");
            List<string> grades_list = new List<string>();
            string grade = Console.ReadLine();
            grades_list.Add(grade);



            Console.WriteLine("what is the name you search about?   ");
            string name_to_search= Console.ReadLine();
            if (names.Contains(name_to_search))
            {
                Console.WriteLine("Student Found");
                Console.WriteLine(names);
                names.Remove(name_to_search);
                Console.WriteLine($"names after removing the{name_to_search} \n"+names);
            }
            else {
                Console.WriteLine("Student Not Found");
            }
            names.Sort();
            Console.WriteLine(string.Join(", ", names));

            List<string> skills = new List<string>();
            string skill = Console.ReadLine();
            
            foreach (string S in skills) {

                Console.WriteLine(skills+"\n");
            }
            

            int[,] grades_as_2d = new int[3, 3];
            Console.WriteLine("fill the elements of the array : ");

            for (int i = 0, i < 3,i++) {

                for (int j = 0, j < 3, j++) {

                   grades_as_2d[i,j]= Console.ReadLine();

                }
            }

            Console.WriteLine("printing full the elements of the  2D Array : ");
            for (int i = 0, i < 3,i++)
            {

                for (int j = 0, j < 3, j++)
                {

                    Console.WriteLine(grades_as_2d[i, j]);

                }
            }

            Console.WriteLine("modifying one grade manually: ");
            grades_as_2d[2, 2] = 20;
            Console.WriteLine(grades_as_2d[2, 2]);

            //=============================================================================================
            string passward = Console.ReadLine().ToUpper();
            if (passward == "ADMIN123") {
                Console.WriteLine("Access Granted ");
            }
            else {
                Console.WriteLine("Access Denied");
            }


        }
    }
}
