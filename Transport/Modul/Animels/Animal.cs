using System;
using System.Collections.Generic;
using System.Text;

namespace Project.Animals
{
    public class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public virtual void MakeSound()
        {
            Console.WriteLine("Animal sound");
        }
    }
}