namespace UsingDependencies.Services
{
    public class CalcService
    {
        public double Add(double a, double b) => a + b;
        public double Subtract(double a, double b) => a - b;
        public double Multiply(double a, double b) => a * b;
        public double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Ділення на нуль неможливе!");
            }
            return a / b;
        }
    }
}
