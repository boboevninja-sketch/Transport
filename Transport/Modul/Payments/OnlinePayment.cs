using System;
using System.Collections.Generic;
using System.Text;

namespace Project.Payments
{
    public class OnlinePayment : Payment
    {
        public override void Pay()
        {
            Console.WriteLine($"Online payment: {Amount}");
        }
    }
}