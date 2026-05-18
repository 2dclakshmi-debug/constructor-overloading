using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace constructor_overloading
{
    class Student
    {
        int sid;
        string sname;
        int age;
        public Student()
        {
            sid = 1;
            sname = "Ravi";
            age = 20;
        }
        public Student(int Sid, string Sname,int Age)
        {
            sid = Sid;
            sname= Sname;
            age = Age;

        }
        public Student (int Sid)
        {
            sid= Sid;
        }
     //shows error because mbiguity problem
        public Student(int Age)
        {
           age= Age;
        }
        public void displayStudent()
        {
            Console.WriteLine("Student id :" + sid);
            Console.WriteLine("Student name is :" + sname);
            Console.WriteLine("Student Age is :" + age);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            student.displayStudent();
            Student st = new Student(11);
            st.displayStudent();
            Student std= new Student(12,"Rahul",23);
            std.displayStudent();
        }
    }
}
