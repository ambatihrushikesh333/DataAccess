using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DaataaAccess
{
    public class Student
    {
        public int id = 11;
        public string name = "john";
        public int age=20;

        public void display()
        {
            Console.WriteLine($"ID is {id} Name is {name} Age is {age}");
        }
    }
}
