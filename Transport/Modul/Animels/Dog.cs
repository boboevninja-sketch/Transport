using System;
using System.Collections.Generic;
using System.Text;

namespace Project.Animals
{
    public class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine($"{Name}: Vov Vov");
        }
    }
}