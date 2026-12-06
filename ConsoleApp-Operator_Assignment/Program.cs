using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Operator_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // create two employee objects with the same employee id
            Employee emp1 = new Employee { EmployeeId = 1, FirstName = "John", LastName = "Doe" };
            Employee emp2 = new Employee { EmployeeId = 1, FirstName = "Jane", LastName = "Smith" };

            // compare the two employee objects using the overloaded == operator
            bool areEqual = emp1 == emp2;
            Console.WriteLine($"Are the employees equal? {areEqual}");

            // compare the two employee objects using the overloaded != operator
            bool areNotEqual = emp1 != emp2;
            Console.WriteLine($"Are the employees not equal? {areNotEqual}");
        }
    }
}
