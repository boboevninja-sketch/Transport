using System;
using System.Collections.Generic;
using System.Text;

namespace Project.Employees
{
    public class Manager : Employee
    {
        public override double CalculateSalary()
        {
            return Salary + 2000;
        }
    }
}