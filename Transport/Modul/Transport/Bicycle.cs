
using System;
using System.Collections.Generic;
using System.Text;

namespace MyFirstApplication.Model.Transports
{
    public class Bicycle : Transport
    {
        public override void Move()
        {
            Console.WriteLine($"{Name} is pedaling at {Speed} km/h.");
        }
    }
}

