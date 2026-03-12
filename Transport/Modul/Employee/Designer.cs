using System;
using System.Collections.Generic;
using System.Text;

namespace Project.Employees
{
    public class Designer : Employee
    {
        public override double CalculateSalary()
        {
            return Salary + 1000;
        }
    }
}