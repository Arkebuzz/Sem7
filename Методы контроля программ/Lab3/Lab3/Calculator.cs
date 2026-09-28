namespace Lab3 {
    public interface ICalculator {
        double Add(double a, double b);
        double Sub(double a, double b);
        double Mul(double a, double b);
        double Div(double a, double b);
        long Factorial(int n);
    }

    public class Calculator : ICalculator {
        public double Add(double a, double b) => a + b;
        public double Sub(double a, double b) => a - b;
        public double Mul(double a, double b) => a * b;

        public double Div(double a, double b) {
            if (b == 0.0)
                throw new ArgumentException("Division by zero");
            return a / b;
        }

        public long Factorial(int n) {
            if (n < 0)
                throw new ArgumentException("Negative argument");
            long r = 1;
            for (int i = 2; i <= n; ++i)
                r *= i;
            return r;
        }
    }
}