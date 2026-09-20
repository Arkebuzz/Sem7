public class Main {
    public static void main(String[] args) {
        Calculator c = new Calculator();
        System.out.println("2 + 3 = " + c.add(2, 3));
        System.out.println("5!    = " + c.factorial(5));

        Stack s = new Stack(3);
        s.push(10);
        s.push(20);
        s.push(30);
        System.out.println("top = " + s.top() + ", size = " + s.size());
        System.out.println("pop = " + s.pop());
        System.out.println("pop = " + s.pop());
        System.out.println("pop = " + s.pop());
        System.out.println("empty = " + (s.empty() ? "true" : "false"));
    }
}