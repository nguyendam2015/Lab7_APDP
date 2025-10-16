using SRPOCP.Log;
using SRPOCP.Payment;
using SRPOCP.Shape;

namespace SRPOCP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IShape shape = new Circle(5);
           Console.WriteLine($"Area of Circle with radius {5} is {shape.Area()}");
            IShape square = new Square(4);
            Console.WriteLine($"Area of Square with side {4} is {square.Area()}");

           Console.WriteLine("-----------------");
            ILogger fileLogger = new FileLogger();
            Logger Logger = new Logger(fileLogger);
            Logger.Log("This is a log message.");

            ILogger logger1 = new DatabaseLogger();
            Logger Logger2 = new Logger(logger1);
            Logger2.Log("This is a log message to database.");
             

            PayPalPayment payPalPayment = new PayPalPayment();
            MomoPayment momoPayment = new MomoPayment();
            PaymentGateway paymentGateway1 = new PaymentGateway(payPalPayment);
            paymentGateway1.MakePayment(100.00m);
            PaymentGateway paymentGateway2 = new PaymentGateway(momoPayment);
            paymentGateway2.MakePayment(200.00m);
            Console.WriteLine("------------------");  


        }
    }
}
