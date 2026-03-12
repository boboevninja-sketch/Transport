

using System;
using System.Collections.Generic;
using System.Text;

namespace MyFirstApplication.Model.Transports
{
    public class Transport
    {
        public string Name { get; set; }
        public double Speed { get; set; }

        public virtual void Move()
        {
            Console.WriteLine($"{Name} is moving at {Speed} km/h.");
        }
    }
}
