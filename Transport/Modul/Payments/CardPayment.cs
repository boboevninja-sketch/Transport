using System;
using System.Collections.Generic;
using System.Text;

namespace Project.Payments
{
    public class CardPayment : Payment
    {
        public override void Pay()
        {
            Console.WriteLine($"Card payment: {Amount}");
        }
    }
}
