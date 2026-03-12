using System;
using System.Collections.Generic;
using System.Text;

namespace Project.Payments
{
    public class CashPayment : Payment
    {
        public override void Pay()
        {
            Console.WriteLine($"Cash payment: {Amount}");
        }
    }
}
