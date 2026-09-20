public class Calculator {
    public double add(double a, double b) { return a + b; }
    public double sub(double a, double b) { return a - b; }
    public double mul(double a, double b) { return a * b; }

    public double div(double a, double b) {
        if (b == 0.0)
            throw new IllegalArgumentException("Division by zero");
        return a / b;
    }

    public long factorial(int n) {
        if (n < 0)
            throw new IllegalArgumentException("Negative argument");
        long r = 1;
        for (int i = 2; i <= n; ++i)
            r *= i;
        return r;
    }
}