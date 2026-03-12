
namespace Project.Payments
{
    public class Payment
    {
        public double Amount { get; set; }

        public virtual void Pay()
        {
            Console.WriteLine("Payment done");
        }
    }
}
