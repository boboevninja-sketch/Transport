using System;
using System.Collections.Generic;
using System.Text;

namespace Project.Animals
{
    public class Cow : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine($"{Name}: Moo");
        }
    }
}