

using System;
using System.Collections.Generic;
using System.Text;

namespace MyFirstApplication.Model.Transports
{
    public class Car : Transport
    {
        public override void Move()
        {
            Console.WriteLine($"{Name} is driving at {Speed} km/h.");
        }

    }
}
