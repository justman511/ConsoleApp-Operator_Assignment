using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Operator_Assignment
{
    public class Employee
    {
        //create properties for employee class. employee id, employee firstName, employee lastName, 
        public int EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        //create an operator overload for the == operator to compare two employee objects based on their employee id
        public static bool operator ==(Employee emp1, Employee emp2)
        {
            //check if either of the employee objects is null
            if (emp1 is null || emp2 is null)
            {
                return false;
            }
            //compare the employee id of the two employee objects
            return emp1.EmployeeId == emp2.EmployeeId;
        }

        //create an operator overload for the != operator to compare two employee objects based on their employee id
        public static bool operator !=(Employee emp1, Employee emp2)
        {
            //use the overloaded == operator to compare the two employee objects
            return !(emp1 == emp2);
        }
    }
}
