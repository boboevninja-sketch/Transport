using System;
using System.Collections.Generic;
using System.Text;

namespace MyFirstApplication.Model.Transports
{
    class Airplane : Transport
    {
        public override void Move()
        {
            Console.WriteLine($"{Name} is flying at {Speed} km/h.");
        }
    }
}
