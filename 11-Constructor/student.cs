using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_Constructor
{
    public class student
    {
        public string firstname;
        public string lastname;

        public student()
        {
            firstname = "pankaj ";
            lastname = " more";

            Console.WriteLine("student() constructor called");
        }


        public student(string fn, string ln) //parameterized constructor
        {
            firstname = fn;
            lastname = ln;
            Console.WriteLine("student(string fn,string ln) constructor called");
        }


        public student(student s)
        {
            firstname = s.firstname;
            lastname = s.lastname;
        }

        //class method/member function
        public void print()
        {
            Console.WriteLine($"full name: {firstname}{lastname}");
        }
    }
}
