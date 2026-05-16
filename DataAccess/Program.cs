using DaataaAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student obj= new Student();
            Console.WriteLine("Student id is "+obj.id);
            Console.WriteLine("Student name is "+obj.name);
            Console.WriteLine("Student age is "+obj.age);
            obj.display();
        }
    }
}
