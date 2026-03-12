using System;
using System.Collections.Generic;
using System.Text;

namespace Project.Employees
{
    public class Developer : Employee
    {
        public override double CalculateSalary()
        {
            return Salary + 1500;
        }
    }
}