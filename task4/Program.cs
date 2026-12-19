using System;
using System.Diagnostics;

namespace HelloWorld
{
    class Student
    {
        string name;
        int age;
        double grade;
        public const string universityName = "Yarmouk University";
        public static int studentCount = 0;

        public Student(string name,int age, double grade)
        {
            studentCount++;
        }
        public void DisplayInfo() {

            Console.WriteLine("student information : " +name +"   "+age+"  "+grade+"   "+universityName);     
            

        }
        public void UpdateGrade(double newGrade) { 
         
            grade= newGrade;
            Console.WriteLine(grade);
        }
        public bool IsPassed (double grade) {

            return grade >= 50;
        }
        

    }
    class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("Taqwa", 23, 99.999D);
           /* s1.name = "Taqwa";
            s1.age = 23;
            s1.grade = 99.999D;*/

            s1.DisplayInfo();
            s1.UpdateGrade(70);
            Console.WriteLine(s1.IsPassed(75));




            Console.WriteLine(Student.studentCount);




        }
    }
    
}