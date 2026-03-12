using System;
using System.Collections.Generic;
using System.Text;

namespace Project.Employees
{
    public class Employee
    {
        public string Name { get; set; }
        public double Salary { get; set; }

        public virtual double CalculateSalary()
        {
            return Salary;
        }
    }
}