namespace Lab3 {
    internal class Program {
        static void Main(string[] args) {
            IStack stack = new Stack(3);
            stack.Push(1);
            stack.Push(2);
            Console.WriteLine($"Top = {stack.Top()}, Size = {stack.Size()}");

            ICalculator calc = new Calculator();
            Console.WriteLine($"2 + 3 = {calc.Add(2, 3)}");
            Console.WriteLine($"5! = {calc.Factorial(5)}");
        }
    }
}